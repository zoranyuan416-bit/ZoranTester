using System;
using System.Collections.Generic;
using System.Threading;

namespace Smart_Die_Test.Hardware.Composition
{
    internal enum UnloadStagePhase
    {
        Empty,
        Reserved,
        LocalizationUnconfirmed,
        PlacementPending,
        SlotUpdatePending,
        PostCapturePending,
        PostCaptureUnconfirmed,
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
        LocalizationUnconfirmed,
        ResidualDetected,
        PostCaptureFailed,
        PostCaptureUnconfirmed,
        FixtureServiceFailed,
        FixtureServiceUnconfirmed,
        CommitUnconfirmed,
        UnsafeToRetry,
        Stopped
    }

    // Refused is proof that no effect occurred. Submitted is not proof of a correlated result.
    internal enum UnloadEvidence { Refused, Confirmed, Submitted, Unknown }

    internal enum ProductionLogWriteResult { NotWritten, Confirmed, Unknown }

    internal sealed class ProductionLogWriteReceipt
    {
        internal ProductionLogWriteResult Result { get; private set; } = ProductionLogWriteResult.NotWritten;

        internal void Execute(Func<int> write)
        {
            // Once the provider is invoked, even an exception can mean a write that committed.
            Result = ProductionLogWriteResult.Unknown;
            if (write() == 1) Result = ProductionLogWriteResult.Confirmed;
        }
    }

    internal static class UnloadEvidenceRules
    {
        // The legacy bool does not distinguish a light-gate refusal from a failed/partial write.
        internal static UnloadEvidence LegacyCameraSend(bool accepted) =>
            accepted ? UnloadEvidence.Submitted : UnloadEvidence.Unknown;
    }

    internal static class UnloadCarrierMove
    {
        internal static bool Run(Func<bool> rotate, Func<bool> moveY, Func<bool> moveX) => rotate() && moveY() && moveX();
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
        public Guid OperationId { get; internal set; } = Guid.NewGuid();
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
        private object dispatcher;
        private readonly ManualResetEventSlim dispatcherExitReceipt = new ManualResetEventSlim(true);
        private volatile bool dispatchEnabled;
        internal bool DispatchEnabled => dispatchEnabled;
        private volatile bool dispatcherStopRequested;
        internal bool DispatcherStopRequested => dispatcherStopRequested;
        private bool interrupted;
        internal bool IsOwned => automatic || manual != null; // Read under Sync.
        internal bool OwnsManual(UnloadControlLease lease) => ReferenceEquals(manual, lease); // Read under Sync.
        internal bool DispatcherExited => dispatcher == null && !interrupted; // Read under Sync.

        internal bool TryRegisterDispatcher(object worker)
        {
            lock (Sync)
            {
                if (dispatcher != null || IsOwned || interrupted || manualRecovery || !dispatchEnabled) return false;
                dispatcher = worker;
                dispatcherExitReceipt.Reset();
                return true;
            }
        }

        internal bool TryEnableDispatch(Func<bool> safe)
        {
            lock (Sync)
            {
                if (interrupted || manual != null || manualRecovery || !safe()) return false;
                if (dispatcher != null && dispatcherStopRequested) return false;
                dispatcherStopRequested = false;
                dispatchEnabled = true;
                return true;
            }
        }

        internal void PauseDispatch() { lock (Sync) dispatchEnabled = false; }
        internal void StopDispatch() { lock (Sync) { dispatchEnabled = false; dispatcherStopRequested = true; } }
        internal bool WaitForDispatcherExit(int milliseconds) => dispatcherExitReceipt.Wait(milliseconds);

        internal void ExitDispatcher(object worker, bool cleanExit)
        {
            lock (Sync)
            {
                if (!ReferenceEquals(dispatcher, worker)) return;
                if (!cleanExit) interrupted = true;
                dispatchEnabled = false;
                dispatcher = null;
                if (cleanExit) dispatcherExitReceipt.Set();
            }
        }

        internal bool TryEnterAutomatic(object worker = null)
        {
            lock (Sync)
            {
                if (IsOwned || manualRecovery || interrupted || (worker != null &&
                    (!dispatchEnabled || !ReferenceEquals(dispatcher, worker)))) return false;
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
                if (IsOwned || !DispatcherExited) return false;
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
        internal UnloadEvidence? LastEvidence { get; private set; }
        internal bool IsReservedFor(TItem expected) => Phase == UnloadStagePhase.Empty || ReferenceEquals(item, expected);
        internal bool ReservedSlotMatches(TItem expected, Func<TSlot, bool> validate) =>
            Phase == UnloadStagePhase.Empty || (ReferenceEquals(item, expected) && validate(slot));
        internal bool ExpectsMaterialOnNozzle => Phase == UnloadStagePhase.Empty || Phase == UnloadStagePhase.Reserved;
        internal bool RequiresReconciliation => Phase == UnloadStagePhase.Halted || Phase == UnloadStagePhase.PlacementPending ||
            Phase == UnloadStagePhase.SlotUpdatePending || Phase == UnloadStagePhase.FixtureServiceRunning || Phase == UnloadStagePhase.CommitPending ||
            Phase == UnloadStagePhase.LocalizationUnconfirmed || Phase == UnloadStagePhase.PostCaptureUnconfirmed;

        internal bool CanClear(Queue<TItem> queue) => Phase == UnloadStagePhase.Empty && queue.Count == 0;

        private void Begin(TItem head, int index, TSlot selected)
        {
            item = head;
            itemIndex = index;
            slot = selected;
            Phase = UnloadStagePhase.Reserved;
            LastEvidence = null;
        }

        private bool IsSameHead(Queue<TItem> queue, Func<TItem, int> getIndex)
        {
            return queue.Count != 0 && ReferenceEquals(queue.Peek(), item) && getIndex(item) == itemIndex;
        }

        // The station serializes calls. Reversible preparation can retry on the same slot;
        // once the release/commit callbacks have started, an exception is ambiguous and must not replay.
        public UnloadStageResult Advance(Queue<TItem> queue, Func<TItem, int> getIndex,
            Func<TItem, TSlot> selectSlot, Func<TItem, TSlot, UnloadEvidence> prepare,
            Func<TSlot, bool> releaseAndCheckResidual, Func<TItem, TSlot, UnloadEvidence> postCapture,
            Action<TSlot> markOccupied, Func<TSlot, bool> serviceRequired, Func<TSlot, UnloadEvidence> serviceFixture,
            Func<TItem, TSlot, UnloadEvidence> commit,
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
                Phase = UnloadStagePhase.LocalizationUnconfirmed;
                phaseChanged?.Invoke(Phase);
                LastEvidence = UnloadEvidence.Unknown;
                var localization = prepare(item, slot);
                LastEvidence = localization;
                if (localization == UnloadEvidence.Refused)
                {
                    Phase = UnloadStagePhase.Reserved;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.PrepareFailed;
                }
                if (localization != UnloadEvidence.Confirmed) return UnloadStageResult.LocalizationUnconfirmed;
                Phase = UnloadStagePhase.Reserved;
                phaseChanged?.Invoke(Phase);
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
                Phase = serviceRequired(slot) ? UnloadStagePhase.FixtureServicePending : UnloadStagePhase.PostCapturePending;
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (Phase == UnloadStagePhase.FixtureServicePending)
            {
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                Phase = UnloadStagePhase.FixtureServiceRunning;
                phaseChanged?.Invoke(Phase);
                LastEvidence = UnloadEvidence.Unknown;
                var fixture = serviceFixture(slot);
                LastEvidence = fixture;
                if (fixture == UnloadEvidence.Refused)
                {
                    Phase = UnloadStagePhase.FixtureServicePending;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.FixtureServiceFailed;
                }
                if (fixture != UnloadEvidence.Confirmed) return UnloadStageResult.FixtureServiceUnconfirmed;
                Phase = UnloadStagePhase.PostCapturePending;
                phaseChanged?.Invoke(Phase);
            }
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (Phase == UnloadStagePhase.PostCapturePending)
            {
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                Phase = UnloadStagePhase.PostCaptureUnconfirmed;
                phaseChanged?.Invoke(Phase);
                LastEvidence = UnloadEvidence.Unknown;
                var capture = postCapture(item, slot);
                LastEvidence = capture;
                if (capture == UnloadEvidence.Refused)
                {
                    Phase = UnloadStagePhase.PostCapturePending;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.PostCaptureFailed;
                }
                if (capture != UnloadEvidence.Confirmed) return UnloadStageResult.PostCaptureUnconfirmed;
                Phase = UnloadStagePhase.ReadyToCommit;
                phaseChanged?.Invoke(Phase);
            }
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;

            Phase = UnloadStagePhase.CommitPending;
            phaseChanged?.Invoke(Phase);
            LastEvidence = UnloadEvidence.Unknown;
            LastEvidence = commit(item, slot);
            if (LastEvidence != UnloadEvidence.Confirmed) return UnloadStageResult.CommitUnconfirmed;
            if (!IsSameHead(queue, getIndex)) return UnloadStageResult.HeadMismatch;
            queue.Dequeue();
            item = null;
            slot = null;
            Phase = UnloadStagePhase.Empty;
            return UnloadStageResult.Completed;
        }
    }
}
