using System;
using System.Collections.Generic;
using System.Threading;

namespace Smart_Die_Test.Hardware.Composition
{
    internal enum UnloadStagePhase
    {
        Empty,
        Reserved,
        PlacementPending,
        SlotUpdatePending,
        PostCapturePending,
        FixtureServicePending,
        FixtureServiceRunning,
        ReadyToCommit,
        CommitPending,
        Halted,
        Completed // Outcome snapshot; the reusable decision returns to Empty.
    }

    internal enum UnloadStageResult
    {
        Completed,
        EmptyQueue,
        HeadMismatch,
        NoSlot,
        PrepareFailed,
        ResidualDetected,
        PostCaptureFailed,
        FixtureServiceFailed,
        UnsafeToRetry,
        Stopped
    }

    internal enum UnloadOutcomeStatus { Pending, Completed, Failed, Cancelled }

    internal sealed class UnloadOutcome
    {
        public UnloadOutcomeStatus Status { get; }
        public bool Completed => Status == UnloadOutcomeStatus.Completed;
        public Guid OperationId { get; }
        public string PartKey { get; }
        public int Index { get; }
        public int SlotNo { get; }
        public UnloadStagePhase Stage { get; }
        public string Reason { get; }

        internal UnloadOutcome(UnloadControlLease lease, UnloadOutcomeStatus status, string reason)
        {
            Status = status;
            OperationId = lease?.OperationId ?? Guid.Empty;
            PartKey = lease?.PartKey;
            Index = lease?.Index ?? -1;
            SlotNo = lease?.SlotNo ?? -1;
            Stage = lease?.Stage ?? UnloadStagePhase.Empty;
            Reason = reason;
        }
    }

    internal sealed class UnloadControlLease
    {
        public Guid OperationId { get; } = Guid.NewGuid();
        public string PartKey => SN;
        public int Index { get; private set; } = -1;
        public int SlotNo { get; private set; } = -1;
        public object ExpectedRef { get; private set; }
        private volatile UnloadStagePhase stage;
        public UnloadStagePhase Stage { get => stage; internal set => stage = value; }
        private string SN;
        private int stopRequested;
        internal bool Running;
        internal bool PickStarted;
        internal bool RunStarted;
        internal bool CanPick;
        internal bool Completed;
        internal bool StopRequested => Volatile.Read(ref stopRequested) != 0;

        internal void RequestStop() { Interlocked.Exchange(ref stopRequested, 1); }

        internal void Bind(object item, int index, string sn, int slotNo)
        {
            ExpectedRef = item;
            Index = index;
            SN = sn;
            SlotNo = slotNo;
        }

        internal bool Matches(object item, int index, string sn, int slotNo)
        {
            return ReferenceEquals(ExpectedRef, item) && Index == index && SN == sn && SlotNo == slotNo;
        }
    }

    // All transitions use short monitor sections; no monitor is held while an axis or Task runs.
    internal sealed class UnloadControl
    {
        internal object Sync { get; } = new object();
        private UnloadControlLease manual;
        private bool automatic;
        private bool manualRecovery;
        internal bool IsOwned => automatic || manual != null; // Read under Sync.

        internal bool TryEnterAutomatic()
        {
            lock (Sync)
            {
                if (IsOwned || manualRecovery) return false;
                automatic = true;
                return true;
            }
        }

        internal void ExitAutomatic() { lock (Sync) automatic = false; }

        internal bool TryAcquireManual<TItem, TSlot>(TItem expected, Queue<TItem> queue,
            UnloadStageDecision<TItem, TSlot> decision, Func<bool> quiescent, Func<bool> nozzleHasPart,
            Func<bool> trackedNozzleHasPart, Func<TItem, TSlot, bool> slotMatches,
            Func<TItem, int> index, Func<TItem, string> sn, Func<TItem, int> slotNo,
            out UnloadControlLease lease, out string reason) where TItem : class where TSlot : class
        {
            lock (Sync)
            {
                lease = null;
                reason = "Unload is already owned";
                if (IsOwned) return false;
                reason = "Automatic work or unload axes are not confirmed stopped";
                if (!quiescent()) return false;
                reason = "Unload phase requires physical reconciliation";
                if (decision.RequiresReconciliation) return false;
                var candidate = new UnloadControlLease();
                if (expected == null)
                {
                    reason = "An empty clear request cannot take over existing material";
                    if (decision.Phase != UnloadStagePhase.Empty || queue.Count != 0 || nozzleHasPart() || trackedNozzleHasPart()) return false;
                    candidate.CanPick = true;
                }
                else
                {
                    reason = "Requested part, reserved slot or nozzle state does not match";
                    if (queue.Count == 0 || !ReferenceEquals(queue.Peek(), expected) ||
                        !decision.ReservedSlotMatches(expected, slot => slotMatches(expected, slot)) ||
                        nozzleHasPart() != decision.ExpectsMaterialOnNozzle) return false;
                    candidate.Bind(expected, index(expected), sn(expected), slotNo(expected));
                }
                candidate.Stage = decision.Phase;
                manual = lease = candidate;
                reason = null;
                return true;
            }
        }

        internal bool TryStart(UnloadControlLease lease, Func<bool> validate)
        {
            lock (Sync)
            {
                if (lease == null || !ReferenceEquals(manual, lease) || lease.Running || lease.Completed ||
                    lease.StopRequested || !validate()) return false;
                lease.Running = true;
                return true;
            }
        }

        internal void End(UnloadControlLease lease) { lock (Sync) lease.Running = false; }

        internal bool TryRelease(UnloadControlLease lease, Func<bool> quiescent, Func<bool> hasInFlight)
        {
            lock (Sync)
            {
                if (lease == null || !ReferenceEquals(manual, lease) || lease.Running || !quiescent()) return false;
                manual = null;
                manualRecovery = hasInFlight();
                return true;
            }
        }
    }

    /// <summary>Executes one unload against the real FIFO; hardware is supplied by the caller.</summary>
    internal sealed class UnloadStageDecision<TItem, TSlot> where TItem : class where TSlot : class
    {
        private TItem item;
        private TSlot slot;
        private int itemIndex;
        public UnloadStagePhase Phase { get; private set; }
        internal bool IsReservedFor(TItem expected) => Phase == UnloadStagePhase.Empty || ReferenceEquals(item, expected);
        internal bool ReservedSlotMatches(TItem expected, Func<TSlot, bool> validate) =>
            Phase == UnloadStagePhase.Empty || (ReferenceEquals(item, expected) && validate(slot));
        internal bool ExpectsMaterialOnNozzle => Phase == UnloadStagePhase.Empty || Phase == UnloadStagePhase.Reserved;
        internal bool RequiresReconciliation => Phase == UnloadStagePhase.Halted || Phase == UnloadStagePhase.PlacementPending ||
            Phase == UnloadStagePhase.SlotUpdatePending || Phase == UnloadStagePhase.FixtureServiceRunning || Phase == UnloadStagePhase.CommitPending;

        private void Begin(TItem head, int index, TSlot selected)
        {
            item = head;
            itemIndex = index;
            slot = selected;
            Phase = UnloadStagePhase.Reserved;
        }

        private bool IsSameHead(Queue<TItem> queue, Func<TItem, int> getIndex)
        {
            return queue.Count != 0 && ReferenceEquals(queue.Peek(), item) && getIndex(item) == itemIndex;
        }

        // The station serializes calls. Reversible preparation can retry on the same slot;
        // once the release/commit callbacks have started, an exception is ambiguous and must not replay.
        public UnloadStageResult Advance(Queue<TItem> queue, Func<TItem, int> getIndex,
            Func<TItem, TSlot> selectSlot, Func<TItem, TSlot, bool> prepare,
            Func<TSlot, bool> releaseAndCheckResidual, Func<TItem, TSlot, bool> postCapture,
            Action<TSlot> markOccupied, Func<TSlot, bool> serviceFixture, Action<TItem, TSlot> commit,
            Func<bool> stopRequested = null, Action<UnloadStagePhase> phaseChanged = null)
        {
            if (RequiresReconciliation) return UnloadStageResult.UnsafeToRetry;
            if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;

            if (Phase == UnloadStagePhase.Empty)
            {
                if (queue.Count == 0) return UnloadStageResult.EmptyQueue;
                TItem head = queue.Peek();
                int index = getIndex(head);
                TSlot selected = selectSlot(head);
                if (selected == null) return UnloadStageResult.NoSlot;
                Begin(head, index, selected);
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;

            if (Phase == UnloadStagePhase.Reserved)
            {
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                if (!prepare(item, slot)) return UnloadStageResult.PrepareFailed;
                if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                Phase = UnloadStagePhase.PlacementPending;
                phaseChanged?.Invoke(Phase);
                if (releaseAndCheckResidual(slot))
                {
                    Phase = UnloadStagePhase.Halted;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.ResidualDetected;
                }
                if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
                Phase = UnloadStagePhase.SlotUpdatePending;
                phaseChanged?.Invoke(Phase);
                markOccupied(slot);
                Phase = UnloadStagePhase.PostCapturePending;
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (Phase == UnloadStagePhase.PostCapturePending)
            {
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                if (!postCapture(item, slot)) return UnloadStageResult.PostCaptureFailed;
                Phase = UnloadStagePhase.FixtureServicePending;
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (Phase == UnloadStagePhase.FixtureServicePending)
            {
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                Phase = UnloadStagePhase.FixtureServiceRunning;
                phaseChanged?.Invoke(Phase);
                if (!serviceFixture(slot))
                {
                    Phase = UnloadStagePhase.FixtureServicePending;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.FixtureServiceFailed;
                }
                Phase = UnloadStagePhase.ReadyToCommit;
                phaseChanged?.Invoke(Phase);
            }
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;

            Phase = UnloadStagePhase.CommitPending;
            phaseChanged?.Invoke(Phase);
            commit(item, slot);
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            queue.Dequeue();
            item = null;
            slot = null;
            Phase = UnloadStagePhase.Empty;
            return UnloadStageResult.Completed;
        }
    }
}
