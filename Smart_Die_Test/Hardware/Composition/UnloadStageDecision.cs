using System;
using System.Collections.Generic;
using System.Linq;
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

        internal void Execute(Func<int> write, Action commit, Action rollback, int expectedRows = 1)
        {
            if (expectedRows <= 0) return;
            // Do not infer a commit from an INSERT return or try a rollback after an ambiguous Commit.
            Result = ProductionLogWriteResult.Unknown;
            int affected;
            try { affected = write(); }
            catch
            {
                rollback();
                Result = ProductionLogWriteResult.NotWritten;
                throw;
            }
            if (affected != expectedRows)
            {
                rollback();
                return; // Unexpected row count is not a trustworthy per-part result.
            }
            commit();
            Result = ProductionLogWriteResult.Confirmed;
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

    internal sealed class UnloadSelectionSnapshot
    {
        internal UnloadSelectionSnapshot(object item, int index, string sn, int sourceSlot, object destination,
            Guid reservation, UnitUnloadTarget unit, bool valid)
        {
            Item = item; Index = index; SN = sn; SourceSlot = sourceSlot; Destination = destination;
            Reservation = reservation; Unit = unit; Valid = valid;
        }

        internal object Item { get; }
        internal int Index { get; }
        internal string SN { get; }
        internal int SourceSlot { get; }
        internal object Destination { get; }
        internal Guid Reservation { get; }
        internal UnitUnloadTarget Unit { get; }
        internal bool Valid { get; }

        internal bool Matches(UnloadControlLease lease, object current, int index, string sn, int sourceSlot, object destination, Guid reservation) =>
            Valid && lease != null && !lease.SelectionInvalidated && !lease.StopRequested &&
            ReferenceEquals(Item, current) && Index == index && SN == sn && SourceSlot == sourceSlot &&
            ReferenceEquals(Destination, destination) && Reservation == reservation && lease.ReservationId == reservation &&
            lease.Matches(current, index, sn, sourceSlot) && (Unit == null ? lease.UnitTarget == null : Unit.SameSelection(lease.UnitTarget));
    }

    internal enum UnloadBatchInitStep { Template, TestCal, OtherParameters, RankSettings, PathReady }

    internal sealed class UnloadBatchInitialization
    {
        private readonly Dictionary<UnloadBatchInitStep, ProductionLogWriteResult> results =
            new Dictionary<UnloadBatchInitStep, ProductionLogWriteResult>();
        private bool started;
        internal string Path { get; }
        internal UnloadBatchInitialization(string path) { Path = path; }
        internal bool AllConfirmed => results.Count == 5 && results.Values.All(r => r == ProductionLogWriteResult.Confirmed);

        internal ProductionLogWriteResult? Status(UnloadBatchInitStep step) =>
            results.TryGetValue(step, out var result) ? result : (ProductionLogWriteResult?)null;

        internal ProductionLogWriteResult Run(Func<UnloadBatchInitStep, ProductionLogWriteResult> execute)
        {
            if (started) return ProductionLogWriteResult.Unknown;
            started = true;
            foreach (UnloadBatchInitStep step in Enum.GetValues(typeof(UnloadBatchInitStep)))
            {
                results[step] = ProductionLogWriteResult.Unknown;
                try { results[step] = execute(step); }
                catch { return ProductionLogWriteResult.Unknown; }
                if (results[step] != ProductionLogWriteResult.Confirmed) return results[step];
            }
            return ProductionLogWriteResult.Confirmed;
        }

        internal int WriteCatalogue(bool first, Func<int> close, Func<int> insert)
        {
            if (!AllConfirmed || (!first && close() != 1)) return 0;
            return insert();
        }

        internal bool TryPublish(ProductionLogWriteResult catalogue, Action<string> publish)
        {
            if (!AllConfirmed || catalogue != ProductionLogWriteResult.Confirmed || published) return false;
            published = true;
            publish(Path);
            return true;
        }

        private bool published;
    }

    internal enum UpstreamIdleState { Idle, Busy, Unknown }

    internal sealed class UpstreamIdleReading
    {
        internal UpstreamIdleReading(UpstreamIdleState state, string source, string readPosition, string reason)
        { State = state; Source = source; ReadPosition = readPosition; Reason = reason; }
        public UpstreamIdleState State { get; }
        public string Source { get; }
        public string ReadPosition { get; }
        public string Reason { get; }
    }

    internal static class UnloadBatchWrite
    {
        internal static UnloadEvidence Run(Func<bool> preparePart, Func<UnloadEvidence> verifyCatalogue, Func<UnloadEvidence> writePart)
        {
            if (!preparePart()) return UnloadEvidence.Refused;
            var catalogue = verifyCatalogue();
            return catalogue == UnloadEvidence.Confirmed ? writePart() : catalogue;
        }
    }

    internal static class UnloadPositionReceipt
    {
        internal static bool Matches(Guid requestId, Guid resultId, string operation, string resultOperation,
            string target, string resultTarget, double x, double y, double angle)
        {
            return requestId != Guid.Empty && requestId == resultId && operation != null && operation == resultOperation &&
                target != null && target == resultTarget && Finite(x) && Finite(y) && Finite(angle);
        }

        // The integrated transport has no remote request number. Local ownership is necessary but not a wire proof.
        internal static bool MayApplyOffsets(bool dryRun, bool remoteAssociationConfirmed) => dryRun || remoteAssociationConfirmed;

        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }

    internal static class UnloadVisionPreflight
    {
        internal const string MissingAssociation = "下料/下相机远端回包归属未获证实，禁止启动依赖该相机的操作。请保留物料并核对协议和恢复条件。";

        // The current TCP protocol cannot prove which remote command produced
        // a terminal reply. No local ID, reconnect, setting or timeout changes that.
        internal static string BlockReason(bool requiresVision, bool dryRun) =>
            !requiresVision || UnloadPositionReceipt.MayApplyOffsets(dryRun, remoteAssociationConfirmed: false)
                ? null : MissingAssociation;

        internal static bool RequiresVisionBeforeCompletion(UnloadStagePhase phase)
        {
            switch (phase)
            {
                case UnloadStagePhase.Empty:
                case UnloadStagePhase.Reserved:
                case UnloadStagePhase.PlacementPending:
                case UnloadStagePhase.SlotUpdatePending:
                case UnloadStagePhase.FixtureServicePending:
                case UnloadStagePhase.PostCapturePending:
                    return true;
                // A confirmed post shot can proceed to accounting without a
                // new camera operation. Ambiguous stages keep their own stop.
                default:
                    return false;
            }
        }
    }

    internal static class UnloadFeedbackPreflight
    {
        // A read proves capability, not that an axis is at its target or a nozzle holds material.
        internal static string BlockReason(bool requiresFeedback, string visionBlock, Func<string> readFeedback) =>
            requiresFeedback ? visionBlock ?? readFeedback() : null;

        internal static bool ValidTolerance(double tolerance) => tolerance > 0 && !Double.IsInfinity(tolerance);
        internal static bool ValidPosition(bool read, double actual) => read && !Double.IsNaN(actual) && !Double.IsInfinity(actual);

        // A false state is valid only with an independent success indication.
        internal static bool ValidOutputBit(bool read, int raw) => read && (raw == 0 || raw == 1);
    }

    internal sealed class UpstreamIdleCheck
    {
        internal UpstreamIdleCheck(UpstreamIdleReading a, UpstreamIdleReading b, UpstreamIdleReading right)
        { MouthA = a; MouthB = b; RightCarrier = right; }
        public UpstreamIdleReading MouthA { get; }
        public UpstreamIdleReading MouthB { get; }
        public UpstreamIdleReading RightCarrier { get; }
        private UpstreamIdleReading Blocked => Pick(UpstreamIdleState.Unknown) ?? Pick(UpstreamIdleState.Busy);
        private UpstreamIdleReading Pick(UpstreamIdleState state) => MouthA.State == state ? MouthA : MouthB.State == state ? MouthB : RightCarrier.State == state ? RightCarrier : null;
        public UpstreamIdleState State => Blocked?.State ?? UpstreamIdleState.Idle;
        public string Source => Blocked?.Source ?? "Tracked material and strict vacuum feedback";
        public string ReadPosition => Blocked?.ReadPosition ?? "Mouth A, mouth B, right carrier";
        public string Reason => Blocked?.Reason;

        internal static UpstreamIdleReading Read(string source, string position, Func<bool> sense, bool tracked, Func<bool> samplingProven)
        {
            try
            {
                bool sensor = sense();
                if (sensor && tracked) return new UpstreamIdleReading(UpstreamIdleState.Busy, source, position, "Material present");
                if (sensor != tracked) return new UpstreamIdleReading(UpstreamIdleState.Unknown, source, position, "Tracking and sensor disagree");
                return samplingProven() ? new UpstreamIdleReading(UpstreamIdleState.Idle, source, position, null)
                    : new UpstreamIdleReading(UpstreamIdleState.Unknown, source, position, "Vacuum sampling not proven");
            }
            catch (Exception ex) { return new UpstreamIdleReading(UpstreamIdleState.Unknown, source, position, ex.Message); }
        }
    }

    internal sealed class UnitUnloadTarget
    {
        public string StorageName { get; }
        public string UpperRank { get; }
        public string LowerRank { get; }
        public int DestinationFixture { get; }
        public int Row { get; }
        public int Column { get; }
        public int UnLoadSlotNo { get; }
        public long SelectionRevision { get; }
        public bool Enabled { get; }

        internal UnitUnloadTarget(string storageName, string upperRank, string lowerRank, int fixture, int row, int column,
            int unloadSlotNo, long selectionRevision, bool enabled)
        {
            StorageName = storageName; UpperRank = upperRank; LowerRank = lowerRank;
            DestinationFixture = fixture; Row = row; Column = column; UnLoadSlotNo = unloadSlotNo;
            SelectionRevision = selectionRevision; Enabled = enabled;
        }

        internal bool SelectionValid => Enabled && SelectionRevision > 0 &&
            !string.IsNullOrWhiteSpace(StorageName) && !string.IsNullOrWhiteSpace(UpperRank) && !string.IsNullOrWhiteSpace(LowerRank) &&
            (HasPhysicalSlot || (DestinationFixture == -1 && Row == -1 && Column == -1 && UnLoadSlotNo == -1));
        internal bool HasPhysicalSlot => DestinationFixture >= 0 && Row >= 0 && Column >= 0 && UnLoadSlotNo >= 0;
        internal bool Valid => SelectionValid && HasPhysicalSlot;
        internal UnitUnloadTarget Resolve(int fixture, int row, int column, int slot) =>
            new UnitUnloadTarget(StorageName, UpperRank, LowerRank, fixture, row, column, slot, SelectionRevision, Enabled);

        internal bool SameSelection(UnitUnloadTarget other) => other != null && other.Valid && Valid &&
            StorageName == other.StorageName && UpperRank == other.UpperRank && LowerRank == other.LowerRank &&
            DestinationFixture == other.DestinationFixture && Row == other.Row && Column == other.Column &&
            UnLoadSlotNo == other.UnLoadSlotNo && SelectionRevision == other.SelectionRevision;

        internal bool MatchesRequest(UnitUnloadTarget requested) => Valid && requested != null && requested.SelectionValid &&
            StorageName == requested.StorageName && UpperRank == requested.UpperRank && LowerRank == requested.LowerRank &&
            SelectionRevision == requested.SelectionRevision && (!requested.HasPhysicalSlot || SameSelection(requested));
    }

    internal static class UnloadDestinationPolicy
    {
        internal static bool TargetsNg(bool clear, UnitUnloadTarget unit, bool classifiedNg) => unit == null && (clear || classifiedNg);
        internal static bool Accepts(UnitUnloadTarget target, int fixture, int row, int column, int slot, bool enabled) =>
            target.Valid && enabled && target.DestinationFixture == fixture && target.Row == row &&
            target.Column == column && target.UnLoadSlotNo == slot;

        internal static bool RanksResolveToBin(UnitUnloadTarget target, IEnumerable<KeyValuePair<string, string>> bindings)
        {
            if (target == null || !target.SelectionValid) return false;
            bool Match(string rank)
            {
                var matches = bindings.Where(pair => pair.Key == rank).Take(2).ToArray();
                return matches.Length == 1 && matches[0].Value == target.StorageName;
            }
            return Match(target.UpperRank) && Match(target.LowerRank);
        }

        internal static T UniqueEnabled<T>(IEnumerable<T> candidates, Func<T, bool> available) where T : class
        {
            var matches = candidates.Where(available).Take(2).ToArray();
            return matches.Length == 1 ? matches[0] : null;
        }

        internal static bool InConfiguredArea(int row, int column, int rows, int columns) =>
            row >= 0 && row < rows && column >= 0 && column < columns;
    }

    internal enum UnloadDescent { Approach, Deposit, DownCamera, StandaloneDeposit }
    internal enum UnloadMotionStep { DownCameraZ, Approach, DepositZ, StandaloneDepositZ }

    internal sealed class FixtureMotionTarget
    {
        internal FixtureMotionTarget(UnloadControlLease lease, int fixtureIndex, object fixture, double angle, double safeX, double safeY,
            bool screwPosition = false)
        {
            OperationId = lease.OperationId; ReservationId = lease.ReservationId; Stage = lease.Stage;
            FixtureIndex = fixtureIndex; Fixture = fixture; Angle = angle; SafeX = safeX; SafeY = safeY;
            ExpectedRef = lease.ExpectedRef; SelectionRevision = lease.UnitTarget?.SelectionRevision ?? 0;
            ScrewPosition = screwPosition;
        }

        internal Guid OperationId { get; }
        internal Guid ReservationId { get; }
        internal UnloadStagePhase Stage { get; }
        internal int FixtureIndex { get; }
        internal object Fixture { get; }
        internal double Angle { get; }
        internal double SafeX { get; }
        internal double SafeY { get; }
        internal object ExpectedRef { get; }
        internal long SelectionRevision { get; }
        internal bool ScrewPosition { get; }
    }

    internal sealed class FixtureSafetyResult
    {
        internal FixtureSafetyResult(FixtureMotionTarget target, bool accepted, bool reached, string reason)
        {
            OperationId = target?.OperationId ?? Guid.Empty; Stage = target?.Stage ?? UnloadStagePhase.Empty;
            Accepted = accepted; Reached = reached; Reason = reason;
        }

        public bool Accepted { get; }
        public bool Reached { get; }
        public Guid OperationId { get; }
        public UnloadStagePhase Stage { get; }
        public string Reason { get; }
    }

    internal sealed class FixtureSafetyGate
    {
        private bool attempted;
        internal FixtureSafetyResult Advance(UnloadControlLease lease, FixtureMotionTarget target, int callerIndex, Func<bool> validate,
            Func<bool> needsAdvance, Func<bool> moveX, Func<bool> moveY, Func<bool, bool> reached)
        {
            if (lease == null || target == null) return new FixtureSafetyResult(target, false, false, "NoActiveFixture");
            if (callerIndex != target.FixtureIndex) return new FixtureSafetyResult(target, false, false, "FixtureMismatch");
            bool accepted = false;
            try
            {
                bool Owns() => !lease.StopRequested && !lease.SelectionInvalidated && lease.OperationId == target.OperationId &&
                    lease.ReservationId != Guid.Empty && lease.ReservationId == target.ReservationId && lease.Stage == target.Stage &&
                    ReferenceEquals(lease.ExpectedRef, target.ExpectedRef) && (lease.UnitTarget?.SelectionRevision ?? 0) == target.SelectionRevision && validate();
                if (attempted || !Owns()) return new FixtureSafetyResult(target, false, false, "FixtureContextChanged");
                attempted = true;
                bool move = needsAdvance();
                if (move && (!Owns() || !moveX() || !Owns() || !moveY()))
                    return new FixtureSafetyResult(target, false, false, "SafetyMoveRejected");
                accepted = true;
                bool confirmed = Owns() && reached(move) && Owns();
                return new FixtureSafetyResult(target, true, confirmed, confirmed ? null : "SafetyPositionNotConfirmed");
            }
            catch (Exception ex) { return new FixtureSafetyResult(target, accepted, false, "SafetyMoveException: " + ex.Message); }
        }
    }

    internal sealed class UnloadMotionTarget
    {
        public Guid ReservationId { get; }
        public object DestinationFixture { get; }
        public object DestinationSlot { get; }
        public int UnLoadSlotNo { get; }
        public long SelectionRevision { get; }
        public double X { get; }
        public double Y { get; }
        public double Theta { get; }
        public double CarryX { get; }
        public double Z { get; }
        internal double InitialZ { get; }
        public UnloadDescent Step { get; }

        internal UnloadMotionTarget(Guid reservationId, object fixture, object slot, int unloadSlotNo, long revision,
            double x, double y, double theta, double carryX, double z, UnloadDescent step, double initialZ = double.NaN)
        {
            ReservationId = reservationId; DestinationFixture = fixture; DestinationSlot = slot; UnLoadSlotNo = unloadSlotNo;
            SelectionRevision = revision; X = x; Y = y; Theta = theta; CarryX = carryX; Z = z; Step = step; InitialZ = initialZ;
        }
    }

    internal sealed class UnloadDescentGuard
    {
        private readonly HashSet<UnloadDescent> issued = new HashSet<UnloadDescent>();
        private readonly HashSet<UnloadDescent> completed = new HashSet<UnloadDescent>();

        // Hardware adapters must serialize live selection edits and issue with this same owner boundary.
        internal bool TryIssue(UnloadMotionTarget target, UnloadMotionTarget frozen, Func<bool> authorize, Func<bool> issue)
        {
            if (target == null || !ReferenceEquals(target, frozen) || issued.Contains(target.Step) || !authorize()) return false;
            // A driver refusal/exception is not proof that the command was never issued.
            issued.Add(target.Step);
            return issue();
        }

        internal bool Confirm(UnloadMotionTarget target, Func<bool> feedback)
        {
            return issued.Contains(target.Step) && !completed.Contains(target.Step) && feedback() && completed.Add(target.Step);
        }

        internal bool Completed(UnloadDescent step) => completed.Contains(step);
        internal static bool ActualAt(bool ready, bool feedbackRead, double actual, double expected, double configuredTolerance) =>
            ready && UnloadFeedbackPreflight.ValidPosition(feedbackRead, actual) &&
                UnloadFeedbackPreflight.ValidPosition(true, expected) && UnloadFeedbackPreflight.ValidTolerance(configuredTolerance) &&
                Math.Abs(actual - expected) <= configuredTolerance;
    }

    internal static class UnloadFixtureObligation
    {
        internal static UnloadEvidence Run<T>(T target, Func<T, bool> available, Func<T, bool> verifiedAction) where T : class
        {
            if (target == null) return UnloadEvidence.Confirmed; // No enabled target was chosen for this operation.
            return available(target) && verifiedAction(target) ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
        }

        internal static bool VerifyFreshScrewResult(Func<bool> idleWithoutOldOk, Func<bool> run, Func<bool> currentOk) =>
            idleWithoutOldOk() && run() && currentOk();
    }

    internal static class UnloadReleaseOutputs
    {
        internal static bool Begin(Func<bool> vacuumOffConfirmed, Func<bool> airOnConfirmed) => vacuumOffConfirmed() && airOnConfirmed();
    }

    internal enum UnloadPickupFailure { None, Approach, Contact, CupVacuum, CupHold, SourceVacuum, SourceAir }

    internal static class UnloadPickupHandoff
    {
        internal static UnloadPickupFailure Run(Func<bool> identity, Func<bool> approach, Func<bool> contact,
            Func<bool> cupVacuumOn, Func<bool> cupHold, Func<bool> sourceVacuumOff, Func<bool> sourceAirOn)
        {
            if (!identity() || !approach()) return UnloadPickupFailure.Approach;
            if (!identity() || !contact()) return UnloadPickupFailure.Contact;
            if (!identity() || !cupVacuumOn()) return UnloadPickupFailure.CupVacuum;
            if (!identity() || !cupHold()) return UnloadPickupFailure.CupHold;
            if (!identity() || !sourceVacuumOff()) return UnloadPickupFailure.SourceVacuum;
            if (!identity() || !sourceAirOn()) return UnloadPickupFailure.SourceAir;
            return UnloadPickupFailure.None;
        }
    }

    internal sealed class UnloadScrewCycleReceipt
    {
        private readonly Guid operationId;
        private int right, left;
        private bool invalid, started;

        internal UnloadScrewCycleReceipt(Guid operationId) { this.operationId = operationId; }

        internal bool Begin(Guid owner, bool? busyRight, bool? okRight, bool? busyLeft, bool? okLeft)
        {
            if (started || operationId == Guid.Empty || owner != operationId || busyRight != false || okRight != false ||
                busyLeft != false || okLeft != false) { invalid = true; return false; }
            return started = true;
        }

        internal bool Observe(Guid owner, bool? busyRight, bool? okRight, bool? busyLeft, bool? okLeft)
        {
            if (!started || owner != operationId || !busyRight.HasValue || !okRight.HasValue || !busyLeft.HasValue || !okLeft.HasValue)
                invalid = true;
            if (invalid) return false;
            right = Next(right, busyRight.Value, okRight.Value);
            left = Next(left, busyLeft.Value, okLeft.Value);
            if (right < 0 || left < 0) invalid = true;
            return !invalid && right == 2 && left == 2;
        }

        internal bool ConfirmedFor(Guid owner) => started && !invalid && owner == operationId && right == 2 && left == 2;

        private static int Next(int phase, bool busy, bool ok)
        {
            if (phase == 0) return ok ? -1 : busy ? 1 : 0;
            if (phase == 1) return busy ? (ok ? -1 : 1) : ok ? 2 : -1;
            return !busy && ok ? 2 : -1;
        }
    }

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
        internal Guid ReservationId { get; set; }
        internal UnitUnloadTarget UnitTarget { get; set; }
        internal bool UseClearNgTarget { get; set; }
        internal object BoundDestination { get; set; }
        private volatile UnloadStagePhase stage;
        public UnloadStagePhase Stage { get => stage; internal set => stage = value; }
        private string SN;
        private int stopRequested;
        private int motionAdmission;
        internal bool SelectionInvalidated { get; set; }
        internal bool TryInvalidateSelection(Guid operationId, Guid reservationId, long expectedRevision, long newRevision)
        {
            if (SelectionInvalidated || OperationId != operationId || ReservationId == Guid.Empty || ReservationId != reservationId ||
                UnitTarget == null || UnitTarget.SelectionRevision != expectedRevision || newRevision <= expectedRevision) return false;
            SelectionInvalidated = true;
            RequestStop();
            return true;
        }
        internal bool Running;
        internal bool PickStarted;
        internal bool RunStarted;
        internal bool CanPick;
        internal bool Completed;
        internal bool StopRequested => Volatile.Read(ref stopRequested) != 0;

        internal void RequestStop()
        {
            Interlocked.Exchange(ref stopRequested, 1);
            Interlocked.CompareExchange(ref motionAdmission, 2, 0);
        }

        internal bool TryAdmitMotion() => !StopRequested && Interlocked.CompareExchange(ref motionAdmission, 1, 0) == 0;
        internal void FinishMotion() => Interlocked.Exchange(ref motionAdmission, StopRequested ? 2 : 0);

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

        internal bool CanExecute(object item, int index, string sn, int slotNo, UnloadStagePhase phase, Guid reservationId,
            UnitUnloadTarget target)
        {
            return !StopRequested && !SelectionInvalidated && Stage == phase && ReservationId == reservationId &&
                Matches(item, index, sn, slotNo) && (target == null ? UnitTarget == null : target.SameSelection(UnitTarget));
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

        internal bool TryAcquireCommitOnly(out UnloadControlLease lease)
        {
            lock (Sync)
            {
                lease = null;
                if (IsOwned || !DispatcherExited || dispatchEnabled) return false;
                manual = lease = new UnloadControlLease { Running = true };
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
        private bool identityUnconfirmed;
        public UnloadStagePhase Phase { get; private set; }
        internal UnloadEvidence? LastEvidence { get; private set; }
        internal bool CommitAttempted { get; private set; }
        internal bool CanCommitOnly => !RequiresReconciliation && Phase == UnloadStagePhase.ReadyToCommit &&
            LastEvidence == UnloadEvidence.Confirmed && !CommitAttempted;
        internal bool IsReservedFor(TItem expected) => Phase == UnloadStagePhase.Empty || ReferenceEquals(item, expected);
        internal bool ReservedSlotMatches(TItem expected, Func<TSlot, bool> validate) =>
            Phase == UnloadStagePhase.Empty || (ReferenceEquals(item, expected) && validate(slot));
        internal bool TryGetReservedSlot(TItem expected, out TSlot reserved)
        {
            reserved = ReferenceEquals(item, expected) ? slot : null;
            return reserved != null;
        }
        internal bool TryReserve(Queue<TItem> queue, TItem expected, int index, TSlot selected)
        {
            if (Phase != UnloadStagePhase.Empty || selected == null || queue.Count == 0 || !ReferenceEquals(queue.Peek(), expected)) return false;
            Begin(expected, index, selected);
            return true;
        }
        internal bool ExpectsMaterialOnNozzle => Phase == UnloadStagePhase.Empty || Phase == UnloadStagePhase.Reserved;
        internal bool RequiresReconciliation => identityUnconfirmed || Phase == UnloadStagePhase.Halted || Phase == UnloadStagePhase.PlacementPending ||
            Phase == UnloadStagePhase.SlotUpdatePending || Phase == UnloadStagePhase.FixtureServiceRunning || Phase == UnloadStagePhase.CommitPending ||
            Phase == UnloadStagePhase.LocalizationUnconfirmed || Phase == UnloadStagePhase.PostCaptureUnconfirmed;

        internal bool CanClear(Queue<TItem> queue) => !identityUnconfirmed && Phase == UnloadStagePhase.Empty && queue.Count == 0;

        private void Begin(TItem head, int index, TSlot selected)
        {
            item = head;
            itemIndex = index;
            slot = selected;
            Phase = UnloadStagePhase.Reserved;
            LastEvidence = null;
            CommitAttempted = false;
        }

        private bool IsSameHead(Queue<TItem> queue, Func<TItem, int> getIndex, Func<TItem, bool> currentIdentity)
        {
            return queue.Count != 0 && ReferenceEquals(queue.Peek(), item) && getIndex(item) == itemIndex &&
                (currentIdentity == null || currentIdentity(item));
        }

        private UnloadStageResult IdentityMismatch()
        {
            identityUnconfirmed = true;
            return UnloadStageResult.HeadMismatch;
        }

        // The station serializes calls. Reversible preparation can retry on the same slot;
        // once the release/commit callbacks have started, an exception is ambiguous and must not replay.
        public UnloadStageResult Advance(Queue<TItem> queue, Func<TItem, int> getIndex,
            Func<TItem, TSlot> selectSlot, Func<TItem, TSlot, UnloadEvidence> prepare,
            Func<TSlot, bool> releaseAndCheckResidual, Func<TItem, TSlot, UnloadEvidence> postCapture,
            Action<TSlot> markOccupied, Func<TSlot, bool> serviceRequired, Func<TSlot, UnloadEvidence> serviceFixture,
            Func<TItem, TSlot, UnloadEvidence> commit,
            Func<bool> stopRequested = null, Action<UnloadStagePhase> phaseChanged = null, Func<TItem, bool> currentIdentity = null)
        {
            if (RequiresReconciliation) return UnloadStageResult.UnsafeToRetry;
            if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;

            if (Phase == UnloadStagePhase.Empty)
            {
                if (queue.Count == 0) return UnloadStageResult.EmptyQueue;
                TItem head = queue.Peek();
                int index = getIndex(head);
                if (currentIdentity != null && !currentIdentity(head)) return IdentityMismatch();
                TSlot selected = selectSlot(head);
                if (selected == null) return UnloadStageResult.NoSlot;
                Begin(head, index, selected);
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();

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
                if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
                if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;
                Phase = UnloadStagePhase.PlacementPending;
                phaseChanged?.Invoke(Phase);
                if (releaseAndCheckResidual(slot))
                {
                    Phase = UnloadStagePhase.Halted;
                    phaseChanged?.Invoke(Phase);
                    return UnloadStageResult.ResidualDetected;
                }
                if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
                Phase = UnloadStagePhase.SlotUpdatePending;
                phaseChanged?.Invoke(Phase);
                markOccupied(slot);
                Phase = serviceRequired(slot) ? UnloadStagePhase.FixtureServicePending : UnloadStagePhase.PostCapturePending;
                phaseChanged?.Invoke(Phase);
            }

            if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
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
            if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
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
            return CommitOnly(queue, getIndex, commit, stopRequested, phaseChanged, currentIdentity);
        }

        // The same one-shot writer boundary serves normal unload and the
        // accounting-only recovery. No physical callbacks are available here.
        internal UnloadStageResult CommitOnly(Queue<TItem> queue, Func<TItem, int> getIndex,
            Func<TItem, TSlot, UnloadEvidence> commit, Func<bool> stopRequested,
            Action<UnloadStagePhase> phaseChanged, Func<TItem, bool> currentIdentity)
        {
            if (!CanCommitOnly) return UnloadStageResult.UnsafeToRetry;
            if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
            if (stopRequested?.Invoke() == true) return UnloadStageResult.Stopped;

            CommitAttempted = true;
            Phase = UnloadStagePhase.CommitPending;
            LastEvidence = UnloadEvidence.Unknown;
            phaseChanged?.Invoke(Phase);
            LastEvidence = commit(item, slot);
            if (LastEvidence != UnloadEvidence.Confirmed) return UnloadStageResult.CommitUnconfirmed;
            if (!IsSameHead(queue, getIndex, currentIdentity)) return IdentityMismatch();
            queue.Dequeue();
            item = null;
            slot = null;
            Phase = UnloadStagePhase.Empty;
            return UnloadStageResult.Completed;
        }
    }
}
