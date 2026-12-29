using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Smart_Die_Test;
using Smart_Die_Test.Hardware.Composition;

namespace LightSceneOfflineRegression
{
    internal sealed class FakeController : ILightController
    {
        internal readonly List<string> Calls = new List<string>();
        internal readonly List<string> Timeline = new List<string>();
        internal readonly HashSet<int> FailedOpenChannels = new HashSet<int>();
        internal readonly HashSet<int> FailedCloseChannels = new HashSet<int>();
        internal bool Measured;
        internal double MeasuredValue = 123;
        internal bool BlockOpen;
        internal readonly ManualResetEventSlim OpenEntered = new ManualResetEventSlim(false);
        internal readonly ManualResetEventSlim ReleaseOpen = new ManualResetEventSlim(false);

        public bool OpenChannel(int channel, int lightValue)
        {
            Calls.Add("open:" + channel + ":" + lightValue);
            Timeline.Add("open:" + channel + ":" + lightValue);
            if (BlockOpen)
            {
                OpenEntered.Set();
                ReleaseOpen.Wait();
            }
            return !FailedOpenChannels.Contains(channel);
        }

        public bool CloseChannel(int channel)
        {
            Calls.Add("close:" + channel);
            Timeline.Add("close:" + channel);
            return !FailedCloseChannels.Contains(channel);
        }

        public bool ReadChannel(int channel, ref double lightValue)
        {
            Calls.Add("read:" + channel);
            if (!Measured) return false;
            lightValue = MeasuredValue;
            return true;
        }
    }

    internal sealed class FakeConnection : ILightControllerConnection
    {
        internal readonly FakeController Controller = new FakeController();
        internal int OpenCount;
        internal int CloseCount;
        internal bool OpenResult = true;

        public ILightController ChannelController { get { return Controller; } }

        public bool Open(string address)
        {
            OpenCount++;
            return OpenResult;
        }

        public void Close()
        {
            CloseCount++;
        }
    }

    internal sealed class RecordingClock : ILightCaptureClock
    {
        private readonly List<string> _timeline;

        internal RecordingClock(List<string> timeline)
        {
            _timeline = timeline;
        }

        public void Delay(int milliseconds)
        {
            _timeline.Add("delay:" + milliseconds);
        }
    }

    internal sealed class ShutdownClock : ILightCaptureClock
    {
        private readonly LightSceneManager _manager;

        internal ShutdownClock(LightSceneManager manager)
        {
            _manager = manager;
        }

        public void Delay(int milliseconds)
        {
            _manager.Shutdown();
        }
    }

    internal static class Program
    {
        private static int _passed;

        private static void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("FAILED: " + name);
            _passed++;
            Console.WriteLine("PASS " + name);
        }

        private static LightControllerDefinition Definition(string name)
        {
            return new LightControllerDefinition
            {
                Name = name,
                Address = "COM-OFFLINE",
                Protocol = LightControllerProtocol.Mvotem
            };
        }

        private static LightChannelMapping Mapping(string camera, string controller, int channel)
        {
            return new LightChannelMapping { CameraName = camera, ControllerName = controller, Channel = channel };
        }

        private static LightSceneManager NewManager(FakeConnection connection, params LightChannelMapping[] mappings)
        {
            return new LightSceneManager(definition => connection, 100)
                .AlsoInitialize(new[] { Definition("shared") }, mappings);
        }

        private static int Main()
        {
            OneCameraMultipleChannels();
            FailureRollsBackAndDoesNotTrigger();
            SharedControllerChannelsStayIndependent();
            ConflictAndMissingMappingAreRejected();
            ConnectionIsOpenedOnceAndCleanupIsIdempotent();
            ReadMustBeMeasured();
            TimeoutDoesNotHangOrTrigger();
            CaptureGateUsesProductionManager();
            SameValueLeaseReleaseIsSafe();
            PersistentSceneDoesNotAccumulateHolds();
            ShutdownBlocksNewCaptureAfterCurrentGate();
            UnloadStageDecisionProductionPath();
            UnloadPreCaptureRefusalRetainsHeadAndSlot();
            UnloadPostCaptureAndFixtureFailureResumeByPhase();
            UnloadRejectsReplacedQueueHead();
            UnloadAmbiguousCallbacksAreNotReplayed();
            ManualClearLeaseRejectsBusyAndUnverifiedIdle();
            ManualClearTimeoutDoesNotHandOverRunningUnload();
            UnloadUnknownEvidenceRetainsWork();
            UnloadDispatcherPauseAndRestartAreGuarded();
            UnloadWriterRequiresOneAffectedRow();
            UnloadDescentUsesLiveOwnerAndFrozenDestination();
            UnloadFixtureDisableDoesNotClearObligation();
            UpstreamSensorsCannotTurnReadFailureIntoIdle();
            UnloadTwoPartsUseDistinctCommittedReceipts();
            UnloadVisionLocalOwnershipIsNotRemoteEvidence();
            UnloadVisionAdmissionKeepsIndependentPaths();
            UnloadTwoPartVisionToWriteOrder();
            UnloadBatchRowsAndXmlGateWrites();
            UnitUnloadRankResolutionAndRevocation();
            UnloadMotionUsesActualFeedbackAndConfirmedVacuum();
            UnloadScrewsRequireFreshEdgesForBothMotors();
            FixtureSafetyRequiresMatchingOwnerAndConfirmedPosition();
            SelectionRevocationWinsWithoutUiNotification();
            PickupSegmentsAndVacuumHandoffRequireFreshEvidence();
            PostPickupDepartureStopsOnRevocationOrFailure();
            BatchInitializationMustConfirmEachStepBeforePublishing();
            BatchReuseRequiresDurableProof();
            ControlledIoUsesFixedChannelsAndPolarity();
            ControlledIoRejectsPreflightChangesWithoutWriting();
            ControlledIoSerializesCompetitionAndRetainsUnknown();
            ControlledSafeReturnNeverChangesNozzleOutputs();
            LowTempExitUsesTheOriginalBatchReservation();
            OfflineIsExplicit();
            Console.WriteLine("Light scene offline regression passed: " + _passed + " checks");
            return SharedLightFaultRegression.RunAll() | UnloadVisionRegression.RunAll();
        }

        private static void OneCameraMultipleChannels()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection,
                Mapping("camera-a", "shared", 1), Mapping("camera-a", "shared", 2));
            LightSceneOperation operation = manager.TryOpenScene("camera-a-shot", new[] { new LightSceneRequest("camera-a", 50) });
            Check(operation.Succeeded, "one camera opens multiple channels in order");
            Check(connection.Controller.Calls[0] == "open:1:50" && connection.Controller.Calls[1] == "open:2:50", "channel order is deterministic");
            operation.Lease.Dispose();
            Check(connection.Controller.Calls[2] == "close:1" && connection.Controller.Calls[3] == "close:2", "lease closes only opened channels");
            operation.Lease.Dispose();
            Check(connection.Controller.Calls.Count == 4, "releasing a lease twice is idempotent");
            manager.Shutdown();
        }

        private static void FailureRollsBackAndDoesNotTrigger()
        {
            var connection = new FakeConnection();
            connection.Controller.FailedOpenChannels.Add(2);
            LightSceneManager manager = NewManager(connection,
                Mapping("camera-a", "shared", 1), Mapping("camera-a", "shared", 2));
            LightSceneOperation operation = manager.TryOpenScene("failed-shot", new[] { new LightSceneRequest("camera-a", 40) });
            bool triggered = operation.Succeeded;
            Check(!triggered && operation.Status == LightSceneStatus.OperationFailed, "second channel failure gates the shot");
            Check(connection.Controller.Calls.Contains("close:1"), "partial scene is rolled back");
            connection.Controller.FailedCloseChannels.Add(1);
            LightSceneOperation unknown = manager.TryOpenScene("unknown-state", new[] { new LightSceneRequest("camera-a", 40) });
            LightSceneOperation unavailable = manager.TryOpenScene("after-rollback", new[] { new LightSceneRequest("camera-a", 50) });
            Check(unknown.Status == LightSceneStatus.OperationFailed && unavailable.Status == LightSceneStatus.OperationFailed,
                "failed rollback state is not reported as available");
            connection.Controller.FailedOpenChannels.Clear();
            LightSceneOperation recovered = manager.TryOpenScene("explicit-recovery", new[] { new LightSceneRequest("camera-a", 40) });
            Check(recovered.Succeeded, "unknown channels recover only after a fresh successful write");
            recovered.Lease.Dispose();
            manager.Shutdown();
        }

        private static void SharedControllerChannelsStayIndependent()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection,
                Mapping("camera-a", "shared", 1), Mapping("camera-b", "shared", 2));
            Check(manager.TryOpenScene("a", new[] { new LightSceneRequest("camera-a", 30) }).Succeeded, "camera A opens its channel");
            Check(manager.TryOpenScene("b", new[] { new LightSceneRequest("camera-b", 60) }).Succeeded, "camera B opens shared controller channel");
            Check(manager.CloseCamera("camera-a"), "camera A can turn off its channel");
            Check(manager.CloseCamera("camera-b"), "camera B channel remains available");
            manager.Shutdown();
        }

        private static void ConflictAndMissingMappingAreRejected()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection,
                Mapping("camera-a", "shared", 1), Mapping("camera-b", "shared", 1));
            Check(manager.TryOpenScene("a", new[] { new LightSceneRequest("camera-a", 20) }).Succeeded, "first owner opens channel");
            LightSceneOperation conflict = manager.TryOpenScene("b", new[] { new LightSceneRequest("camera-b", 80) });
            Check(conflict.Status == LightSceneStatus.ChannelConflict, "same channel conflict is rejected");
            Check(manager.TryOpenScene("missing", new[] { new LightSceneRequest("camera-x", 1) }).Status == LightSceneStatus.MissingMapping, "missing mapping is explicit");
            manager.CloseCamera("camera-a");
            manager.Shutdown();
        }

        private static void ConnectionIsOpenedOnceAndCleanupIsIdempotent()
        {
            var created = new List<FakeConnection>();
            LightSceneManager manager = new LightSceneManager(definition =>
            {
                var connection = new FakeConnection();
                created.Add(connection);
                return connection;
            });
            manager.Initialize(new[] { Definition("one"), Definition("two") }, new[]
            {
                Mapping("camera-a", "one", 1), Mapping("camera-b", "two", 2)
            }, false);
            Check(created.Count == 1 && created[0].OpenCount == 1, "same physical address opens one port");
            manager.Shutdown();
            manager.Shutdown();
            Check(created[0].CloseCount == 1, "shutdown is idempotent");
        }

        private static void ReadMustBeMeasured()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection, Mapping("camera-a", "shared", 1));
            Check(!manager.ReadCamera("camera-a").Succeeded, "write-only driver does not fake a readback");
            connection.Controller.Measured = true;
            LightReadResult result = manager.ReadCamera("camera-a");
            Check(result.Succeeded && result.Value == 123, "measured readback is preserved");
            manager.Shutdown();
        }

        private static void TimeoutDoesNotHangOrTrigger()
        {
            var connection = new FakeConnection();
            connection.Controller.BlockOpen = true;
            var manager = new LightSceneManager(definition => connection, 20);
            manager.Initialize(new[] { Definition("shared") }, new[] { Mapping("camera-a", "shared", 1) }, false);
            Task<LightSceneOperation> first = Task.Run(() => manager.TryOpenScene("first", new[] { new LightSceneRequest("camera-a", 10) }));
            Check(connection.Controller.OpenEntered.Wait(1000), "first operation entered the controller");
            LightSceneOperation second = manager.TryOpenScene("second", new[] { new LightSceneRequest("camera-a", 20) });
            Check(second.Status == LightSceneStatus.Timeout, "controller lock timeout gates the shot");
            connection.Controller.ReleaseOpen.Set();
            first.Wait(1000);
            if (first.Result.Lease != null) first.Result.Lease.Dispose();
            manager.Shutdown();
        }

        private static void CaptureGateUsesProductionManager()
        {
            var connection = new FakeConnection();
            connection.Controller.FailedOpenChannels.Add(2);
            LightSceneManager manager = NewManager(connection,
                Mapping("camera-a", "shared", 1), Mapping("camera-a", "shared", 2),
                Mapping("camera-b", "shared", 1));
            var gate = new LightCaptureGate(manager, 20, new RecordingClock(connection.Controller.Timeline));
            int triggerCount = 0;
            LightSceneStatus status;
            bool triggered = gate.TryTrigger("camera-a-shot",
                new[] { new LightSceneRequest("camera-a", 70) },
                () => triggerCount++, out status);
            Check(!triggered && triggerCount == 0 && status == LightSceneStatus.OperationFailed,
                "production capture gate blocks trigger when a light fails");
            Check(connection.Controller.Calls.Contains("close:1"), "capture gate rolls back only this scene");

            connection.Controller.FailedOpenChannels.Clear();
            Check(gate.TryTrigger("camera-a-shot", new[] { new LightSceneRequest("camera-a", 70) },
                () => { connection.Controller.Timeline.Add("trigger"); triggerCount++; }, out status) && triggerCount == 1,
                "production capture gate triggers after all lights succeed");
            int triggerIndex = connection.Controller.Timeline.LastIndexOf("trigger");
            int delayIndex = connection.Controller.Timeline.LastIndexOf("delay:20");
            Check(delayIndex >= 0 && triggerIndex > delayIndex
                && connection.Controller.Timeline.LastIndexOf("open:2:70") < delayIndex,
                "stabilization occurs after the final light write and before trigger");
            Check(!manager.OpenLegacy("camera-b", 80), "manual compatibility cannot take another camera channel");
            Check(!manager.OpenLegacy("camera-a", 80), "manual compatibility cannot replace an active scene lease");
            manager.CloseCamera("camera-a");
            Check(manager.OpenLegacy("camera-a", 80), "manual compatibility resumes after scene release");
            connection.Controller.FailedOpenChannels.Add(2);
            LightSceneOperation restore = manager.TryOpenScene("camera-a-retry", new[] { new LightSceneRequest("camera-a", 90) });
            Check(restore.Status == LightSceneStatus.OperationFailed && connection.Controller.Calls.Contains("open:1:80"),
                "failed replacement restores the prior brightness and ownership");
            connection.Controller.FailedOpenChannels.Clear();
            manager.CloseCamera("camera-a");
            manager.Shutdown();
        }

        private static void SameValueLeaseReleaseIsSafe()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection, Mapping("camera-a", "shared", 1));
            LightSceneOperation first = manager.TryOpenScene("first", new[] { new LightSceneRequest("camera-a", 33) });
            LightSceneOperation second = manager.TryOpenScene("second", new[] { new LightSceneRequest("camera-a", 33) });
            Check(first.Succeeded && second.Succeeded, "same-value scene reuse is accepted");
            second.Lease.Dispose();
            Check(!connection.Controller.Calls.Contains("close:1"), "secondary same-value release does not turn light off");
            first.Lease.Dispose();
            Check(connection.Controller.Calls.Contains("close:1"), "primary lease releases the shared light once");
            LightSceneOperation firstReverse = manager.TryOpenScene("first-reverse", new[] { new LightSceneRequest("camera-a", 33) });
            LightSceneOperation secondReverse = manager.TryOpenScene("second-reverse", new[] { new LightSceneRequest("camera-a", 33) });
            int closeCount = connection.Controller.Calls.Count(x => x == "close:1");
            firstReverse.Lease.Dispose();
            Check(connection.Controller.Calls.Count(x => x == "close:1") == closeCount, "primary-first release keeps secondary holder on");
            secondReverse.Lease.Dispose();
            Check(connection.Controller.Calls.Count(x => x == "close:1") == closeCount + 1, "secondary-last release turns shared light off once");
            manager.Shutdown();
        }

        private static void PersistentSceneDoesNotAccumulateHolds()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection, Mapping("camera-a", "shared", 1));
            LightSceneOperation first = manager.TryOpenScene("persistent-a", new[] { new LightSceneRequest("camera-a", 44) });
            first.Lease.PromotePersistent();
            LightSceneOperation second = manager.TryOpenScene("persistent-b", new[] { new LightSceneRequest("camera-a", 44) });
            second.Lease.PromotePersistent();
            Check(manager.CloseCamera("camera-a"), "persistent scene close succeeds after repeated prelight");
            Check(connection.Controller.Calls.Count(x => x == "close:1") == 1, "repeated prelight leaves no leaked hold");
            manager.Shutdown();
        }

        private static void ShutdownBlocksNewCaptureAfterCurrentGate()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = NewManager(connection, Mapping("camera-a", "shared", 1));
            var gate = new LightCaptureGate(manager, 20, new ShutdownClock(manager));
            int triggerCount = 0;
            LightSceneStatus status;
            Check(gate.TryTrigger("close-race", new[] { new LightSceneRequest("camera-a", 10) },
                () => triggerCount++, out status) && triggerCount == 1,
                "in-progress capture completes while shutdown is deferred");
            Check(!gate.TryTrigger("after-close", new[] { new LightSceneRequest("camera-a", 10) },
                () => triggerCount++, out status) && status == LightSceneStatus.OperationFailed,
                "shutdown blocks new captures after the current gate");
        }

        private sealed class UnloadPart
        {
            internal readonly int Index;
            internal string SN => "SN-" + Index;
            internal int SlotNo => Index - 100;
            internal UnloadPart(int index) { Index = index; }
        }

        private sealed class UnloadSlot
        {
            internal readonly int Column;
            internal bool Occupied;
            internal UnloadSlot(int column) { Column = column; }
        }

        private sealed class SimulatedUnload
        {
            internal readonly UnloadPart First = new UnloadPart(101);
            internal readonly UnloadPart Second = new UnloadPart(102);
            internal readonly UnloadSlot[] Slots = { new UnloadSlot(4), new UnloadSlot(5) };
            internal readonly Queue<UnloadPart> Queue = new Queue<UnloadPart>();
            internal readonly List<string> Calls = new List<string>();
            internal readonly UnloadStageDecision<UnloadPart, UnloadSlot> Decision = new UnloadStageDecision<UnloadPart, UnloadSlot>();
            internal bool RejectPreCapture, RejectPostCapture, Residual, FailFixture, ThrowOnRelease, ThrowOnCommit;
            internal bool NeedsService = true;
            internal UnloadEvidence PreEvidence = UnloadEvidence.Confirmed, PostEvidence = UnloadEvidence.Confirmed,
                FixtureEvidence = UnloadEvidence.Confirmed, CommitEvidence = UnloadEvidence.Confirmed;

            internal SimulatedUnload()
            {
                Queue.Enqueue(First);
                Queue.Enqueue(Second);
            }

            internal UnloadStageResult Run(Func<bool> stop = null, Action beforeRelease = null,
                Func<UnloadPart, bool> identity = null, Action beforeCommit = null, Func<UnloadPart, UnloadEvidence> writer = null,
                Func<UnloadPart, UnloadEvidence> locate = null, Func<UnloadPart, UnloadEvidence> post = null)
            {
                return Decision.Advance(Queue, item => item.Index,
                    item =>
                    {
                        var slot = Slots.FirstOrDefault(candidate => !candidate.Occupied);
                        Calls.Add($"select:{item.Index}:{slot?.Column}");
                        return slot;
                    },
                    (item, slot) =>
                    {
                        Calls.Add($"prepare:{item.Index}:{slot.Column}:{Decision.Phase}");
                        return RejectPreCapture ? UnloadEvidence.Refused : locate == null ? PreEvidence : locate(item);
                    },
                    slot =>
                    {
                        Calls.Add($"release:{slot.Column}:{Decision.Phase}");
                        beforeRelease?.Invoke();
                        if (ThrowOnRelease) throw new InvalidOperationException("vacuum sensor unavailable");
                        return Residual;
                    },
                    (item, slot) =>
                    {
                        Calls.Add($"capture:{item.Index}:{slot.Column}");
                        return RejectPostCapture ? UnloadEvidence.Refused : post == null ? PostEvidence : post(item);
                    },
                    slot =>
                    {
                        Calls.Add($"occupy:{slot.Column}");
                        slot.Occupied = true;
                    },
                    slot => NeedsService,
                    slot =>
                    {
                        Calls.Add($"service:{slot.Column}");
                        return FailFixture ? UnloadEvidence.Refused : FixtureEvidence;
                    },
                    (item, slot) =>
                    {
                        Calls.Add($"commit:{item.Index}:{slot.Column}");
                        beforeCommit?.Invoke();
                        if (ThrowOnCommit) throw new InvalidOperationException("writer failed after partial commit");
                        return writer == null ? CommitEvidence : writer(item);
                    }, stop, currentIdentity: identity);
            }
        }

        private static bool AcquireManual(UnloadControl owner, SimulatedUnload sim, UnloadPart expected,
            bool stopped, bool nozzleHasPart, out UnloadControlLease lease, bool slotMatches = true)
        {
            return owner.TryAcquireManual(expected, sim.Queue, sim.Decision, () => stopped, () => nozzleHasPart,
                () => false, (part, slot) => slotMatches, part => part.Index, part => part.SN, part => part.SlotNo, out lease, out _);
        }

        private static void ManualClearLeaseRejectsBusyAndUnverifiedIdle()
        {
            var owner = new UnloadControl();
            var sim = new SimulatedUnload();
            sim.Queue.Clear();
            Check(owner.TryEnterAutomatic() && !AcquireManual(owner, sim, null, true, false, out _),
                "manual clear cannot take an apparently idle station while automatic still owns it");
            owner.ExitAutomatic();
            Check(!AcquireManual(owner, sim, null, false, false, out _) && !AcquireManual(owner, sim, null, true, true, out _),
                "no idle pick lease without stop confirmation or with unknown material on nozzle");
            Check(AcquireManual(owner, sim, null, true, false, out var lease) && lease.CanPick && lease.ExpectedRef == null &&
                lease.OperationId != Guid.Empty && !owner.TryEnterAutomatic(), "confirmed idle grants exclusive empty pick lease");
            Check(owner.TryRelease(lease, () => true, () => false) && owner.TryEnterAutomatic(),
                "verified unused idle lease releases automatic dispatch");
            owner.ExitAutomatic();
        }

        private static void ManualClearTimeoutDoesNotHandOverRunningUnload()
        {
            var owner = new UnloadControl();
            var sim = new SimulatedUnload { RejectPreCapture = true };
            Check(owner.TryEnterAutomatic() && sim.Run() == UnloadStageResult.PrepareFailed, "automatic reserves the first part before handover");
            owner.ExitAutomatic();
            Check(!AcquireManual(owner, sim, new UnloadPart(101), true, true, out _) &&
                !AcquireManual(owner, sim, sim.First, true, true, out _, slotMatches: false) &&
                !AcquireManual(owner, sim, sim.Second, true, true, out _), "wrong object, changed slot and second part cannot take over");
            Check(AcquireManual(owner, sim, sim.First, true, true, out var lease) &&
                lease.Matches(sim.First, 101, "SN-101", 1) && !lease.Matches(sim.First, 101, "changed", 1) &&
                !lease.Matches(sim.First, 101, "SN-101", 2) &&
                lease.Stage == UnloadStagePhase.Reserved && owner.TryStart(lease, () => true), "exact part and slot start a manual resume");
            sim.RejectPreCapture = false;
            using (var entered = new ManualResetEventSlim())
            using (var leave = new ManualResetEventSlim())
            using (var timeout = new CancellationTokenSource())
            using (timeout.Token.Register(lease.RequestStop))
            {
                var action = Task.Run(() =>
                {
                    try { return sim.Run(() => lease.StopRequested, () => { entered.Set(); leave.Wait(TimeSpan.FromSeconds(10)); }); }
                    finally { owner.End(lease); }
                });
                try
                {
                    Check(entered.Wait(TimeSpan.FromSeconds(5)), "manual resumes original slot and enters physical release");
                    timeout.Cancel();
                    Check(!owner.TryRelease(lease, () => true, () => true) && !owner.TryStart(lease, () => true) &&
                        !owner.TryEnterAutomatic() && !AcquireManual(owner, sim, sim.First, true, false, out _),
                        "timeout cannot admit new automatic/manual work or release ownership while old action is running");
                }
                finally { leave.Set(); }
                Check(action.GetAwaiter().GetResult() == UnloadStageResult.Stopped && sim.Slots[0].Occupied &&
                    sim.Queue.Peek() == sim.First && sim.Decision.Phase == UnloadStagePhase.FixtureServicePending,
                    "in-flight release settles but cancellation forbids next action or dequeue");
            }
            Check(!owner.TryRelease(lease, () => false, () => true) && owner.TryRelease(lease, () => true, () => true) &&
                !owner.TryEnterAutomatic() && !AcquireManual(owner, sim, sim.Second, true, false, out _),
                "stopped worker still requires quiescence; unfinished work stays pinned to the first part");
            Check(AcquireManual(owner, sim, sim.First, true, false, out var recovery) && recovery.OperationId != lease.OperationId &&
                !owner.TryStart(lease, () => true) && owner.TryStart(recovery, () => true), "only fresh owner resumes same physically placed part");
            Check(sim.Run(() => recovery.StopRequested) == UnloadStageResult.Completed &&
                sim.Calls.Count(call => call.StartsWith("release:")) == 1 && sim.Calls.Count(call => call.StartsWith("commit:")) == 1 &&
                sim.Queue.Peek() == sim.Second, "after timeout resume captures and commits once without repeating release or dequeuing next part");
            owner.End(recovery);
        }

        private static void UnloadStageDecisionProductionPath()
        {
            var sim = new SimulatedUnload();
            Check(sim.Run() == UnloadStageResult.Completed, "first unload completes from Empty");
            Check(sim.Calls.SequenceEqual(new[] { "select:101:4", "prepare:101:4:LocalizationUnconfirmed", "release:4:PlacementPending",
                "occupy:4", "service:4", "capture:101:4", "commit:101:4" }),
                "first slot begins before camera/release and is accounted only after verified placement");
            Check(sim.Queue.SequenceEqual(new[] { sim.Second }) && !sim.Slots[1].Occupied,
                "first call dequeues only the first item even with a second item queued");
            Check(sim.Run() == UnloadStageResult.Completed && sim.Queue.Count == 0 && sim.Slots[1].Occupied &&
                sim.Calls.Last() == "commit:102:5", "second item takes the next available slot only after the first completes");
            Check(sim.Run() == UnloadStageResult.EmptyQueue && sim.Calls.Count == 14, "empty queue cannot replay release or accounting");

            var residual = new SimulatedUnload { Residual = true };
            Check(residual.Run() == UnloadStageResult.ResidualDetected && residual.Decision.Phase == UnloadStagePhase.Halted,
                "residual material halts without marking the slot placed");
            residual.Residual = false;
            Check(residual.Run() == UnloadStageResult.UnsafeToRetry && residual.Calls.Count == 3 &&
                residual.Queue.SequenceEqual(new[] { residual.First, residual.Second }) && residual.Slots.All(slot => !slot.Occupied),
                "resuming after residual cannot repeat placement, account, consume the slot, or process the second chip");
        }

        private static void UnloadPreCaptureRefusalRetainsHeadAndSlot()
        {
            var sim = new SimulatedUnload { RejectPreCapture = true };
            Check(sim.Run() == UnloadStageResult.PrepareFailed && sim.Decision.Phase == UnloadStagePhase.Reserved &&
                sim.Queue.SequenceEqual(new[] { sim.First, sim.Second }) && sim.Slots.All(slot => !slot.Occupied) &&
                sim.Calls.SequenceEqual(new[] { "select:101:4", "prepare:101:4:LocalizationUnconfirmed" }),
                "pre-place capture refusal retains head and reserved slot without release or accounting");
            sim.RejectPreCapture = false;
            Check(sim.Run() == UnloadStageResult.Completed && sim.Calls[2] == "prepare:101:4:LocalizationUnconfirmed" &&
                sim.Calls.Count(call => call.StartsWith("select:")) == 1 && sim.Queue.Peek() == sim.Second,
                "pre-place retry reuses the reserved slot and finishes the same part");
        }

        private static void UnloadPostCaptureAndFixtureFailureResumeByPhase()
        {
            var sim = new SimulatedUnload { RejectPostCapture = true, FailFixture = true };
            Check(sim.Run() == UnloadStageResult.FixtureServiceFailed && sim.Decision.Phase == UnloadStagePhase.FixtureServicePending &&
                sim.Queue.SequenceEqual(new[] { sim.First, sim.Second }) && sim.Slots[0].Occupied && sim.Calls.Count == 5,
                "refused screw operation retains the occupied slot without triggering capture or commit");
            sim.FailFixture = false;
            Check(sim.Run() == UnloadStageResult.PostCaptureFailed && sim.Decision.Phase == UnloadStagePhase.PostCapturePending &&
                sim.Calls.Skip(5).SequenceEqual(new[] { "service:4", "capture:101:4" }) && sim.Queue.Peek() == sim.First,
                "the confirmed screw operation precedes post-capture");
            Check(sim.Run() == UnloadStageResult.PostCaptureFailed && sim.Calls.Last() == "capture:101:4" && sim.Calls.Count == 8,
                "capture refusal cannot repeat fixture work or placement");
            sim.RejectPostCapture = false;
            Check(sim.Run() == UnloadStageResult.Completed && sim.Calls.Skip(8).SequenceEqual(new[] { "capture:101:4", "commit:101:4" }) &&
                sim.Queue.SequenceEqual(new[] { sim.Second }), "confirmed capture permits exactly one commit");
            Check(sim.Run() == UnloadStageResult.Completed && sim.Calls.Last() == "commit:102:5" && sim.Queue.Count == 0,
                "second chip still uses exactly the next slot after both retries");
        }

        private static void UnloadUnknownEvidenceRetainsWork()
        {
            var calls = new List<string>();
            Check(UnloadCarrierMove.Run(() => { calls.Add("theta"); return true; }, () => { calls.Add("Y"); return true; },
                () => { calls.Add("X"); return true; }) && calls.SequenceEqual(new[] { "theta", "Y", "X" }),
                "production carrier commands move theta, Y, X in order");
            foreach (bool accepted in new[] { true, false })
            {
                var pre = new SimulatedUnload { PreEvidence = UnloadEvidenceRules.LegacyCameraSend(accepted) };
                Check(pre.Run() == UnloadStageResult.LocalizationUnconfirmed && pre.Calls.Count == 2 &&
                    pre.Decision.LastEvidence == (accepted ? UnloadEvidence.Submitted : UnloadEvidence.Unknown) &&
                    pre.Run() == UnloadStageResult.UnsafeToRetry && !pre.Decision.CanClear(pre.Queue) && pre.Queue.Peek() == pre.First,
                    "unassociated or unknown localization cannot release, retry or clear the original slot");
            }
            var post = new SimulatedUnload { NeedsService = false, PostEvidence = UnloadEvidence.Submitted };
            Check(post.Run() == UnloadStageResult.PostCaptureUnconfirmed && post.Run() == UnloadStageResult.UnsafeToRetry &&
                post.Calls.Count == 5 && !post.Calls.Any(call => call.StartsWith("service:")) && post.Queue.Peek() == post.First,
                "skipped fixture service and unassociated post shot perform no commit or retransmission");
            var fixture = new SimulatedUnload { FixtureEvidence = UnloadEvidence.Unknown };
            Check(fixture.Run() == UnloadStageResult.FixtureServiceUnconfirmed && fixture.Run() == UnloadStageResult.UnsafeToRetry &&
                fixture.Calls.Last() == "service:4", "ambiguous fixture result keeps the step pinned and cannot capture or move again");
            var commit = new SimulatedUnload { CommitEvidence = UnloadEvidence.Unknown };
            Check(commit.Run() == UnloadStageResult.CommitUnconfirmed && !commit.Decision.CanClear(commit.Queue) &&
                commit.Run() == UnloadStageResult.UnsafeToRetry && commit.Calls.Count == 7 && commit.Queue.Peek() == commit.First,
                "a writer without a receipt is not replayed or acknowledged");
        }

        private static void UnloadDispatcherPauseAndRestartAreGuarded()
        {
            var owner = new UnloadControl();
            var request = new object();
            var sim = new SimulatedUnload();
            sim.Queue.Clear();
            Check(owner.TryEnableDispatch(() => true) && owner.TryRegisterDispatcher(request), "only enabled dispatcher registers");
            owner.PauseDispatch(); // Worker already passed WaitOne, but has not entered the shared motion gate.
            Check(!owner.TryEnterAutomatic(request) && !owner.WaitForDispatcherExit(0) &&
                !AcquireManual(owner, sim, null, true, false, out _),
                "paused dispatcher cannot act after WaitOne or hand over before exit receipt");
            owner.StopDispatch();
            Check(owner.DispatcherStopRequested && !owner.TryEnableDispatch(() => true),
                "normal stop cannot be overwritten by resume before dispatcher exits");
            owner.ExitDispatcher(request, true);
            Check(owner.WaitForDispatcherExit(0) && AcquireManual(owner, sim, null, true, false, out _) && !owner.TryEnableDispatch(() => true),
                "cooperative exit permits exclusive handover but blocks automatic restart");
            var aborted = new UnloadControl();
            Check(aborted.TryEnableDispatch(() => true) && aborted.TryRegisterDispatcher(request), "abort case starts registered worker");
            aborted.ExitDispatcher(request, false);
            Check(!aborted.WaitForDispatcherExit(0) && !AcquireManual(aborted, sim, null, true, false, out _) && !aborted.TryEnableDispatch(() => true),
                "abort cannot be mistaken for safe exit or reset by restarting dispatch");
        }

        private static void UnloadRejectsReplacedQueueHead()
        {
            var sim = new SimulatedUnload { RejectPreCapture = true };
            Check(sim.Run() == UnloadStageResult.PrepareFailed, "same-index replacement test reserves the original object");
            sim.Queue.Clear();
            sim.Queue.Enqueue(new UnloadPart(101));
            sim.RejectPreCapture = false;
            Check(sim.Run() == UnloadStageResult.HeadMismatch && sim.Calls.Count == 2 && !sim.Slots[0].Occupied,
                "same-index replacement is not the reserved queue head and cannot release or account");
        }

        private static void UnloadAmbiguousCallbacksAreNotReplayed()
        {
            var release = new SimulatedUnload { ThrowOnRelease = true };
            try { release.Run(); }
            catch (InvalidOperationException) { }
            Check(release.Run() == UnloadStageResult.UnsafeToRetry && release.Calls.Count == 3 && release.Queue.Count == 2,
                "sensor failure after starting release cannot be mistaken for physical placement or replayed");

            var commit = new SimulatedUnload { ThrowOnCommit = true };
            try { commit.Run(); }
            catch (InvalidOperationException) { }
            Check(commit.Run() == UnloadStageResult.UnsafeToRetry && commit.Calls.Count == 7 && commit.Queue.Count == 2 &&
                commit.Slots[0].Occupied, "an ambiguous commit is not attempted a second time and cannot dequeue another chip");
        }

        private static void UnloadWriterRequiresOneAffectedRow()
        {
            var receipt = new ProductionLogWriteReceipt();
            Check(receipt.Result == ProductionLogWriteResult.NotWritten, "failure before SQL dispatch is definitely not written");
            try { receipt.Execute(() => throw new InvalidOperationException("connection interrupted during INSERT"), () => { }, () => { }); }
            catch (InvalidOperationException) { }
            Check(receipt.Result == ProductionLogWriteResult.NotWritten, "confirmed rollback after command failure proves no write");
            try { receipt.Execute(() => throw new InvalidOperationException("INSERT failed"), () => { }, () => throw new InvalidOperationException("rollback unknown")); }
            catch (InvalidOperationException) { }
            Check(receipt.Result == ProductionLogWriteResult.Unknown, "rollback failure cannot certify a no-write");
            int commits = 0;
            foreach (int rows in new[] { -1, 0, 2 })
            {
                receipt.Execute(() => rows, () => commits++, () => { });
                Check(receipt.Result == ProductionLogWriteResult.Unknown && commits == 0, "unexpected affected rows never trigger Commit");
            }
            try { receipt.Execute(() => 1, () => throw new InvalidOperationException("commit acknowledgement lost"), () => throw new Exception("must not rollback ambiguous commit")); }
            catch (InvalidOperationException) { }
            Check(receipt.Result == ProductionLogWriteResult.Unknown, "one affected row without Commit acknowledgement is not confirmation");
            receipt.Execute(() => 1, () => commits++, () => { });
            Check(receipt.Result == ProductionLogWriteResult.Confirmed && commits == 1, "one affected row followed by Commit confirms the write");
            var noWrite = new SimulatedUnload { CommitEvidence = UnloadEvidence.Refused };
            Check(noWrite.Run() == UnloadStageResult.CommitUnconfirmed && noWrite.Run() == UnloadStageResult.UnsafeToRetry &&
                noWrite.Queue.Peek() == noWrite.First && noWrite.Calls.Count(call => call.StartsWith("commit:")) == 1,
                "even a definite no-write is latched without a second placement, write or dequeue");
        }

        private static void UnloadDescentUsesLiveOwnerAndFrozenDestination()
        {
            var part = new object();
            var fixture = new object();
            var die = new object();
            var selection = new UnitUnloadTarget("Tray 2", "B", "C", 1, 2, 3, 16, 42, true);
            var newSelection = new UnitUnloadTarget("Tray 2", "B", "C", 1, 2, 4, 17, 43, true);
            var lease = new UnloadControlLease { UnitTarget = selection, ReservationId = Guid.NewGuid(), Stage = UnloadStagePhase.PlacementPending };
            lease.Bind(part, 101, "original", 5);
            var frozen = new UnloadMotionTarget(lease.ReservationId, fixture, die, 16, 42, 1, 2, 3, 4, 5, UnloadDescent.Deposit);
            var guard = new UnloadDescentGuard();
            Check(UnloadDestinationPolicy.TargetsNg(true, null, false) && !UnloadDestinationPolicy.TargetsNg(false, selection, true) &&
                selection.UpperRank == "B" && selection.LowerRank == "C" && lease.SlotNo == 5 && frozen.UnLoadSlotNo == 16,
                "clear goes to NG; unit preserves upper/lower ranks and separates source and destination slots");
            Check(!selection.SameSelection(newSelection) && !UnloadDestinationPolicy.Accepts(selection, 1, 2, 3, 17, true),
                "unit reselection or destination-slot mismatch is not the original reservation");
            var issued = 0;
            bool Move() { issued++; return true; }
            bool Authorize(object head, string sn, bool enabled) => lease.CanExecute(head, 101, sn, 5,
                UnloadStagePhase.PlacementPending, frozen.ReservationId, selection) &&
                UnloadDestinationPolicy.Accepts(selection, 1, 2, 3, 16, enabled);
            using (var dispatched = new ManualResetEventSlim())
            using (var changed = new ManualResetEventSlim())
            {
                string liveSn = "original";
                var queuedMove = Task.Run(() =>
                {
                    dispatched.Set();
                    if (!changed.Wait(TimeSpan.FromSeconds(5))) return false;
                    return guard.TryIssue(frozen, frozen, () => Authorize(part, liveSn, true), Move);
                });
                Check(dispatched.Wait(TimeSpan.FromSeconds(5)), "asynchronous unload arrived before execution");
                liveSn = "changed same object";
                changed.Set();
                Check(!queuedMove.GetAwaiter().GetResult() && issued == 0, "mutating the original object's SN after dispatch cannot issue Z");
            }
            var replaced = new UnloadMotionTarget(lease.ReservationId, fixture, new object(), 17, 43, 1, 2, 3, 4, 5, UnloadDescent.Deposit);
            Check(!guard.TryIssue(replaced, frozen, () => true, Move) &&
                !guard.TryIssue(frozen, frozen, () => Authorize(part, "original", false), Move) && issued == 0,
                "changed destination/revision and disabled checkbox with stale NeedTest issue zero Z commands");
            Check(guard.TryIssue(frozen, frozen, () => Authorize(part, "original", true), Move) &&
                !guard.TryIssue(frozen, frozen, () => true, Move) && issued == 1,
                "valid frozen command may issue exactly once");
            lease.RequestStop();
            Check(!lease.TryAdmitMotion() && !Authorize(part, "original", true), "cancelled lease cannot admit a new descent");
            var late = new SimulatedUnload { PreEvidence = UnloadEvidence.Submitted };
            Check(late.Run() == UnloadStageResult.LocalizationUnconfirmed, "an outstanding unassociated image cannot produce a placement target");
            late.PreEvidence = UnloadEvidence.Confirmed;
            Check(late.Run() == UnloadStageResult.UnsafeToRetry && late.Calls.Count == 2 &&
                !AcquireManual(new UnloadControl(), late, late.First, true, true, out _),
                "late reply after timeout cannot reopen motion, commit, dequeue, or grant a new lease");
            var stale = new SimulatedUnload();
            bool sameIdentity = true;
            Check(stale.Run(identity: _ => sameIdentity, beforeCommit: () => sameIdentity = false) == UnloadStageResult.HeadMismatch &&
                stale.Decision.Phase == UnloadStagePhase.CommitPending && stale.Queue.Peek() == stale.First &&
                stale.Run() == UnloadStageResult.UnsafeToRetry, "even a provider receipt cannot complete a changed part or replay its write");
        }

        private static void UnloadFixtureDisableDoesNotClearObligation()
        {
            var target = new object();
            int calls = 0;
            Check(UnloadFixtureObligation.Run<object>(null, _ => false, _ => { calls++; return true; }) == UnloadEvidence.Confirmed && calls == 0,
                "a never-enabled fixture creates no operation");
            var sim = new SimulatedUnload { FixtureEvidence = UnloadFixtureObligation.Run(target, _ => true, _ => { calls++; return false; }) };
            Check(sim.Run() == UnloadStageResult.FixtureServiceUnconfirmed && sim.Queue.Peek() == sim.First && sim.Slots[0].Occupied,
                "failed fixture retains the occupied slot and first item");
            sim.FixtureEvidence = UnloadFixtureObligation.Run(target, _ => false, _ => { calls++; return true; });
            Check(sim.FixtureEvidence == UnloadEvidence.Unknown && sim.Run() == UnloadStageResult.UnsafeToRetry && calls == 1 &&
                sim.Calls.Last() == "service:4", "disabling the failed target cannot skip its obligation or replay fixture, capture, or commit");
            Check(!UnloadFixtureObligation.VerifyFreshScrewResult(() => false, () => { calls++; return true; }, () => true) && calls == 1,
                "stale OK or BUSY prevents sending another screw command");
            Check(!UnloadFixtureObligation.VerifyFreshScrewResult(() => true, () => true, () => false),
                "command return alone cannot confirm screw work without current OK and cylinder-up feedback");
        }

        private static void UpstreamSensorsCannotTurnReadFailureIntoIdle()
        {
            UpstreamIdleReading Read(string position, Func<bool> read, bool tracked = false, bool sampleVerified = true) =>
                UpstreamIdleCheck.Read("strict input", position, read, tracked, () => sampleVerified);
            var a = Read("Mouth A", () => false);
            var b = Read("Mouth B", () => false);
            var right = Read("Right carrier", () => false);
            Check(new UpstreamIdleCheck(a, b, right).State == UpstreamIdleState.Idle, "all three independently confirmed idle allow admission");
            Check(new UpstreamIdleCheck(a, Read("Mouth B", () => true, true), right).State == UpstreamIdleState.Busy,
                "tracked and sensed upstream material refuses clear");
            var conflict = new UpstreamIdleCheck(a, b, Read("Right carrier", () => false, true));
            Check(conflict.State == UpstreamIdleState.Unknown && conflict.ReadPosition == "Right carrier", "tracking contradiction names the right carrier");
            var missing = new UpstreamIdleCheck(Read("Mouth A", () => throw new InvalidOperationException("mapping missing")), b, right);
            Check(missing.State == UpstreamIdleState.Unknown && missing.ReadPosition == "Mouth A" && missing.Reason == "mapping missing", "missing mapping is not an empty nozzle");
            var failed = new UpstreamIdleCheck(a, Read("Mouth B", () => throw new InvalidOperationException("read failed")), right);
            Check(failed.State == UpstreamIdleState.Unknown && failed.ReadPosition == "Mouth B" && failed.Reason == "read failed", "read failure preserves source and position");
            Check(new UpstreamIdleCheck(a, b, Read("Right carrier", () => false, sampleVerified: false)).State == UpstreamIdleState.Unknown,
                "low flow without verified sampling is not evidence of an empty carrier");
        }

        private static void UnloadTwoPartsUseDistinctCommittedReceipts()
        {
            var sim = new SimulatedUnload();
            var rows = new List<UnloadPart>();
            var committed = new List<UnloadPart>();
            UnloadEvidence Writer(UnloadPart part)
            {
                var receipt = new ProductionLogWriteReceipt();
                receipt.Execute(() => { rows.Add(part); return 1; }, () => committed.Add(part), () => throw new InvalidOperationException());
                return receipt.Result == ProductionLogWriteResult.Confirmed ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
            }
            Check(sim.Run(writer: Writer) == UnloadStageResult.Completed && ReferenceEquals(sim.Queue.Peek(), sim.Second) &&
                committed.SequenceEqual(new[] { sim.First }), "first verified placement inserts and commits only the first object");
            Check(sim.Run(writer: Writer) == UnloadStageResult.Completed && sim.Queue.Count == 0 &&
                committed.SequenceEqual(new[] { sim.First, sim.Second }) && rows.SequenceEqual(committed) &&
                sim.Calls.Count(x => x.StartsWith("release:")) == 2, "second part uses its own insert and receipt once");
            var ambiguous = new SimulatedUnload();
            int attempts = 0;
            Check(ambiguous.Run(writer: _ =>
                {
                    var receipt = new ProductionLogWriteReceipt();
                    try { receipt.Execute(() => { attempts++; return 1; }, () => throw new InvalidOperationException(), () => { }); }
                    catch (InvalidOperationException) { }
                    return receipt.Result == ProductionLogWriteResult.Unknown ? UnloadEvidence.Unknown : UnloadEvidence.Confirmed;
                }) == UnloadStageResult.CommitUnconfirmed && ambiguous.Run(writer: Writer) == UnloadStageResult.UnsafeToRetry &&
                attempts == 1 && ambiguous.Queue.Peek() == ambiguous.First && ambiguous.Slots[0].Occupied,
                "uncertain commit after release retains first part and prevents re-placement or a second SQL attempt");
        }

        private static void UnloadVisionLocalOwnershipIsNotRemoteEvidence()
        {
            Guid id = Guid.NewGuid();
            const string op = "part-101/slot-4/location";
            const string target = "Fishbone";
            Check(UnloadPositionReceipt.Matches(id, id, op, op, target, target, 1, 2, 3), "current request agrees with identity and finite offsets");
            Check(!UnloadPositionReceipt.Matches(id, Guid.NewGuid(), op, op, target, target, 1, 2, 3) &&
                !UnloadPositionReceipt.Matches(id, id, op, "part-102/slot-5/location", target, target, 1, 2, 3),
                "wrong local request or second part cannot consume the first result");
            Check(!UnloadPositionReceipt.Matches(id, id, op, op, target, "DownCamera", 1, 2, 3) &&
                !UnloadPositionReceipt.Matches(id, id, op, op, target, target, double.NaN, 2, 3),
                "transport target mismatch and non-finite offset are rejected");
            Check(!UnloadPositionReceipt.MayApplyOffsets(false, false) && UnloadPositionReceipt.MayApplyOffsets(true, false) &&
                UnloadPositionReceipt.MayApplyOffsets(false, true), "local request match alone cannot authorize real offsets; simulation can exercise the confirmed path");
        }

        private static void UnloadVisionAdmissionKeepsIndependentPaths()
        {
            foreach (var phase in new[] { UnloadStagePhase.Empty, UnloadStagePhase.Reserved, UnloadStagePhase.PlacementPending,
                UnloadStagePhase.SlotUpdatePending, UnloadStagePhase.FixtureServicePending, UnloadStagePhase.PostCapturePending })
                Check(UnloadVisionPreflight.BlockReason(UnloadVisionPreflight.RequiresVisionBeforeCompletion(phase), false) != null,
                    "live admission denies " + phase + " before actions with a pending camera dependency");
            Check(UnloadVisionPreflight.BlockReason(UnloadVisionPreflight.RequiresVisionBeforeCompletion(UnloadStagePhase.ReadyToCommit), false) == null,
                "a confirmed post shot can proceed through existing accounting guards without another camera request");
            Check(UnloadVisionPreflight.BlockReason(false, false) == null && UnloadVisionPreflight.BlockReason(true, true) == null,
                "independent actions and dry-run are not rejected by live vision preflight");
        }

        private static void UnloadTwoPartVisionToWriteOrder()
        {
            var sim = new SimulatedUnload { NeedsService = false };
            var trace = new List<string>();
            UnloadEvidence Locate(UnloadPart part)
            {
                foreach (string camera in new[] { "fixture", "down" })
                {
                    Guid request = Guid.NewGuid();
                    string operation = part.SN + "/" + camera;
                    trace.Add($"{part.Index}:{camera}");
                    if (!UnloadPositionReceipt.Matches(request, request, operation, operation, camera, camera, 0, 0, 0))
                        return UnloadEvidence.Unknown;
                }
                return UnloadEvidence.Confirmed;
            }
            UnloadEvidence Post(UnloadPart part) { trace.Add($"{part.Index}:post"); return UnloadEvidence.Confirmed; }
            UnloadEvidence Write(UnloadPart part)
            {
                var receipt = new ProductionLogWriteReceipt();
                receipt.Execute(() => { trace.Add($"{part.Index}:insert"); return 1; }, () => trace.Add($"{part.Index}:commit"), () => { });
                return receipt.Result == ProductionLogWriteResult.Confirmed ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
            }
            UnloadStageResult Run(int part) => sim.Run(locate: Locate, post: Post, writer: Write, beforeRelease: () => trace.Add($"{part}:release"));
            Check(Run(101) == UnloadStageResult.Completed && ReferenceEquals(sim.Queue.Peek(), sim.Second) &&
                Run(102) == UnloadStageResult.Completed && sim.Queue.Count == 0 && trace.SequenceEqual(new[]
                {
                    "101:fixture", "101:down", "101:release", "101:post", "101:insert", "101:commit",
                    "102:fixture", "102:down", "102:release", "102:post", "102:insert", "102:commit"
                }), "simulated positive evidence drives the shared FIFO: both cameras, release, post and one transaction per distinct part");
        }

        private static void UnloadBatchRowsAndXmlGateWrites()
        {
            var events = new List<string>();
            UnloadEvidence Run(bool xml, bool first, int previousRows, bool commitUnknown)
            {
                return UnloadBatchWrite.Run(() => { events.Add("xml"); return xml; }, () =>
                {
                    var initialization = new UnloadBatchInitialization("new-mdb");
                    initialization.Run(step =>
                    {
                        if (step == UnloadBatchInitStep.Template) events.Add("new-mdb");
                        return ProductionLogWriteResult.Confirmed;
                    });
                    var receipt = new ProductionLogWriteReceipt();
                    receipt.Execute(() => initialization.WriteCatalogue(first,
                        () => { events.Add("close-old"); return previousRows; },
                        () => { events.Add("insert-catalogue"); return 1; }),
                        () => events.Add("commit-catalogue"), () => events.Add("rollback-catalogue"));
                    return receipt.Result == ProductionLogWriteResult.Confirmed ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
                }, () =>
                {
                    var receipt = new ProductionLogWriteReceipt();
                    try { receipt.Execute(() => { events.Add("insert-part"); return 1; },
                        () => { if (commitUnknown) throw new InvalidOperationException(); events.Add("commit-part"); }, () => events.Add("rollback-part")); }
                    catch (InvalidOperationException) { }
                    return receipt.Result == ProductionLogWriteResult.Confirmed ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
                });
            }
            Check(Run(false, true, 0, false) == UnloadEvidence.Refused && events.SequenceEqual(new[] { "xml" }),
                "failed XML/payload preparation dispatches neither batch nor part SQL");
            events.Clear();
            Check(Run(true, true, 0, false) == UnloadEvidence.Confirmed && events.SequenceEqual(new[]
                { "xml", "new-mdb", "insert-catalogue", "commit-catalogue", "insert-part", "commit-part" }),
                "a legitimate first batch skips closing a missing old row");
            events.Clear();
            Check(Run(true, false, 0, false) == UnloadEvidence.Unknown && events.SequenceEqual(new[] { "xml", "new-mdb", "close-old", "rollback-catalogue" }),
                "zero affected old rows prevent the catalogue insert and part insert; the newly initialized file is retained for reconciliation");
            events.Clear();
            var sim = new SimulatedUnload();
            Check(sim.Run(writer: _ => Run(true, false, 1, false)) == UnloadStageResult.Completed &&
                events.Count(x => x == "commit-part") == 1 && sim.Queue.Peek() == sim.Second,
                "catalogue rollover and confirmed insert complete just one part");
            events.Clear();
            Check(sim.Run(writer: _ => Run(true, false, 1, true)) == UnloadStageResult.CommitUnconfirmed &&
                sim.Run(writer: _ => Run(true, false, 1, false)) == UnloadStageResult.UnsafeToRetry &&
                events.Count(x => x == "insert-part") == 1 && events.Count(x => x == "close-old") == 1 &&
                sim.Queue.Peek() == sim.Second && sim.Calls.Count(x => x.StartsWith("release:")) == 2,
                "unknown part commit holds the second part and never repeats confirmed catalogue or release steps");
        }

        private static ControlledIoAddress FakeControlledAddress(ControlledIoChannel channel)
        {
            bool can = channel == ControlledIoChannel.AVacuum || channel == ControlledIoChannel.AAir;
            return new ControlledIoAddress(channel, can ? ControlledIoBackend.CanActiveLow : ControlledIoBackend.ExtensionActiveHigh,
                0, (ushort)(can ? 1 : 0), (ushort)(16 + (int)channel));
        }

        private static bool? IdleFakeNozzle(ControlledIoAddress address) =>
            address.Channel == ControlledIoChannel.AVacuum || address.Channel == ControlledIoChannel.BVacuum || address.Channel == ControlledIoChannel.CVacuum;

        private static void ControlledIoUsesFixedChannelsAndPolarity()
        {
            foreach (ControlledIoTarget target in Enum.GetValues(typeof(ControlledIoTarget)))
            {
                var owner = new UnloadControl();
                var io = new ControlledUnloadIo(owner);
                var outputs = Enum.GetValues(typeof(ControlledIoChannel)).Cast<ControlledIoChannel>()
                    .ToDictionary(channel => channel, channel => IdleFakeNozzle(FakeControlledAddress(channel)));
                bool? Read(ControlledIoAddress address) => outputs[address.Channel];
                var writes = new List<string>();
                bool Write(ControlledIoAddress address, bool enabled)
                {
                    outputs[address.Channel] = enabled;
                    writes.Add($"{address.Channel}:{address.Raw(enabled)}");
                    return true;
                }
                Check(io.TryAcquire(null, target, () => null, FakeControlledAddress, Read, out var lease, out _) &&
                    lease.Owner.ExpectedRef == null && lease.Owner.Mode == UnloadControlMode.IdleNoMaterial &&
                    io.TryConfirmProbe(lease, () => null, FakeControlledAddress, Read, out _),
                    $"{target} obtains an idle lease without a fabricated part");
                Check(!io.TryIssue(lease, IoAction.Acquire, () => null, FakeControlledAddress, Read, Write, out _) && writes.Count == 0,
                    "already applied vacuum acquire cannot write twice");
                Check(io.TryIssue(lease, IoAction.Blow, () => null, FakeControlledAddress, Read, Write, out var result) &&
                    result.Status == ControlledIoStatus.Confirmed && lease.State == ControlledNozzleState.Blowing &&
                    result.AttemptedWrites == (target == ControlledIoTarget.LowTempThreeNozzleBatch ? 6 : 2),
                    $"{target} issues a complete logical blow transition exactly once");
                string[] expected;
                switch (target)
                {
                    case ControlledIoTarget.A: expected = new[] { "AVacuum:1", "AAir:0" }; break;
                    case ControlledIoTarget.B: expected = new[] { "BVacuum:0", "BAir:1" }; break;
                    case ControlledIoTarget.C: expected = new[] { "CVacuum:0", "CAir:1" }; break;
                    default: expected = new[] { "AVacuum:1", "BVacuum:0", "CVacuum:0", "AAir:0", "BAir:1", "CAir:1" }; break;
                }
                Check(writes.SequenceEqual(expected), "only fixed channels and backend polarity are used, with every vacuum off before any air on");
                Check(!io.TryRelease(lease) && !owner.TryEnterAutomatic() &&
                    !io.TryIssue(lease, IoAction.Blow, () => null, FakeControlledAddress, Read, Write, out _) && writes.Count == expected.Length,
                    "a confirmed blowing owner fences auto and duplicate blow cannot write");
                bool Stop() => target == ControlledIoTarget.LowTempThreeNozzleBatch
                    ? io.TryStopLowTempBatch(lease, LowTempBatchExit.Stop, () => null, FakeControlledAddress, Read, Write, out _)
                    : io.TryIssue(lease, IoAction.StopBlow, () => null, FakeControlledAddress, Read, Write, out _);
                writes.Clear();
                Check(Stop() &&
                    lease.State == ControlledNozzleState.Closed && writes.Count == expected.Length / 2 &&
                    writes.All(output => output.Contains("Air:")) && !io.TryRelease(lease),
                    "same owner stops only air, including the complete three-nozzle countdown, and retains closed state");
                writes.Clear();
                Check(!Stop() && writes.Count == 0 &&
                    io.TryIssue(lease, IoAction.Acquire, () => null, FakeControlledAddress, Read, Write, out _) &&
                    writes.Count == expected.Length / 2 && writes.All(output => output.Contains("Vacuum:")) &&
                    !io.TryRelease(lease) && io.TryConfirmRestoredVacuum(lease, () => null, FakeControlledAddress, Read, out _) &&
                    io.TryRelease(lease) && !io.TryIssue(lease, IoAction.Blow, () => null, FakeControlledAddress, Read, Write, out _) &&
                    owner.TryEnterAutomatic(), "closed-to-vacuum recovery changes only vacuum; a fresh sample permits release and stale owner is rejected");
            }
            var release = new ControlledUnloadIo(new UnloadControl());
            bool vacuum = true;
            bool? ReadRelease(ControlledIoAddress address) => address.Channel == ControlledIoChannel.AVacuum && vacuum;
            Check(release.TryAcquire(null, ControlledIoTarget.A, () => null, FakeControlledAddress, ReadRelease, out var close, out _) &&
                release.TryConfirmProbe(close, () => null, FakeControlledAddress, ReadRelease, out _) &&
                release.TryIssue(close, IoAction.Release, () => null, FakeControlledAddress, ReadRelease,
                    (channel, enabled) => { vacuum = enabled; return channel.Channel == ControlledIoChannel.AVacuum; }, out _) &&
                close.State == ControlledNozzleState.Closed, "explicit release closes confirmed vacuum without opening any air");
            Check(release.TryIssue(close, IoAction.Acquire, () => null, FakeControlledAddress, ReadRelease,
                (channel, enabled) => { vacuum = enabled; return channel.Channel == ControlledIoChannel.AVacuum; }, out _) &&
                !release.TryConfirmRestoredVacuum(close, () => "unknown after recovery", FakeControlledAddress, ReadRelease, out _) &&
                close.Receipt.Status == ControlledIoStatus.Unknown && !release.TryRelease(close) &&
                !release.TryIssue(close, IoAction.Acquire, () => null, FakeControlledAddress, ReadRelease,
                    (_, __) => throw new Exception("must not replay"), out _), "unknown restored-vacuum sensor retains ownership and prevents another write");
        }

        private static void ControlledIoRejectsPreflightChangesWithoutWriting()
        {
            var io = new ControlledUnloadIo(new UnloadControl());
            Check(!io.TryAcquire(null, (ControlledIoTarget)99, () => throw new Exception("raw target must not reach probes"),
                FakeControlledAddress, _ => true, out _, out _), "numeric diagnostic address cannot select an output target");
            Check(!io.TryAcquire(null, ControlledIoTarget.LowTempThreeNozzleBatch, () => null,
                channel => channel == ControlledIoChannel.CAir ? null : FakeControlledAddress(channel), _ => true, out _, out _),
                "an incomplete three-nozzle layout is rejected before any write");
            Check(!io.TryAcquire(null, ControlledIoTarget.B, () => null,
                channel => new ControlledIoAddress(channel, ControlledIoBackend.ExtensionActiveHigh, 0, 0, 17), _ => false, out _, out _),
                "two logical names resolving to one physical terminal are rejected");
            Check(!io.TryAcquire(null, ControlledIoTarget.A, () => null,
                channel => new ControlledIoAddress(channel, ControlledIoBackend.ExtensionActiveHigh, 0, 0, 2), _ => true, out _, out _) &&
                !io.TryAcquire(null, ControlledIoTarget.C, () => null, FakeControlledAddress, _ => null, out _, out _),
                "unsupported polarity/backend or read failure is not an OFF observation");
            foreach (string change in new[] { "busy", "material held", "handoff", "unknown sensor", "revoked", "read failure", "mapping changed" })
            {
                var owner = new UnloadControl();
                io = new ControlledUnloadIo(owner);
                Check(io.TryAcquire(null, ControlledIoTarget.C, () => null, FakeControlledAddress, IdleFakeNozzle, out var lease, out _) &&
                    io.TryConfirmProbe(lease, () => null, FakeControlledAddress, IdleFakeNozzle, out _), "pre-change probe is explicitly idle");
                if (change == "revoked") lease.Owner.RequestStop();
                int writes = 0;
                Check(!io.TryIssue(lease, IoAction.Blow,
                    () => change == "read failure" || change == "mapping changed" || change == "revoked" ? null : change,
                    channel => change == "mapping changed" ? null : FakeControlledAddress(channel),
                    address => change == "read failure" ? (bool?)null : IdleFakeNozzle(address), (_, on) => { writes++; return on; }, out var refused) &&
                    refused.Status == ControlledIoStatus.NotWritten && writes == 0 && owner.TryEnterAutomatic(),
                    $"{change} between Acquire and Issue causes zero writes and abandons only the unused lease");
            }
        }

        private static void ControlledIoSerializesCompetitionAndRetainsUnknown()
        {
            var owner = new UnloadControl();
            var io = new ControlledUnloadIo(owner);
            Check(io.TryAcquire(null, ControlledIoTarget.A, () => null, FakeControlledAddress, IdleFakeNozzle, out var lease, out _) &&
                io.TryConfirmProbe(lease, () => null, FakeControlledAddress, IdleFakeNozzle, out _), "exclusive nozzle lease acquired");
            using (var firstWrite = new ManualResetEventSlim())
            using (var continueWrite = new ManualResetEventSlim())
            using (var secondWantsGate = new ManualResetEventSlim())
            {
                int writes = 0;
                var active = Task.Run(() => io.TryIssue(lease, IoAction.Blow, () => null, FakeControlledAddress, IdleFakeNozzle, (_, on) =>
                {
                    writes++;
                    if (writes != 1) return false; // First channel changed; second physical result is unknown.
                    firstWrite.Set();
                    return continueWrite.Wait(TimeSpan.FromSeconds(5));
                }, out _));
                try
                {
                    Check(firstWrite.Wait(TimeSpan.FromSeconds(5)), "first write is deliberately held at the driver boundary");
                    var competing = Task.Run(() =>
                    {
                        secondWantsGate.Set();
                        return io.TryAcquire(null, ControlledIoTarget.B, () => null, FakeControlledAddress, _ => true, out _, out _);
                    });
                    Check(secondWantsGate.Wait(TimeSpan.FromSeconds(5)) && !competing.IsCompleted,
                        "another owner cannot enter between the vacuum and air writes");
                    continueWrite.Set();
                    Check(!active.GetAwaiter().GetResult() && !competing.GetAwaiter().GetResult() && lease.Receipt.Status == ControlledIoStatus.Unknown &&
                        lease.Receipt.ConfirmedWrites == 1 && writes == 2, "half-write failure retains the original lease");
                    Check(!io.TryRelease(lease) && !io.TryCancelUnissued(lease) && !owner.TryEnterAutomatic() &&
                        !io.TryIssue(lease, IoAction.Release, () => null, FakeControlledAddress, _ => true, (_, on) => { writes++; return on; }, out _) && writes == 2,
                        "unknown hardware outcome cannot release, reissue, reverse or restart dispatch");
                }
                finally { continueWrite.Set(); }
            }
            var stopped = new ControlledUnloadIo(new UnloadControl());
            Check(stopped.TryAcquire(null, ControlledIoTarget.C, () => null, FakeControlledAddress, IdleFakeNozzle, out var moving, out _) &&
                stopped.TryConfirmProbe(moving, () => null, FakeControlledAddress, IdleFakeNozzle, out _) &&
                !stopped.TryIssue(moving, IoAction.Blow, () => null, FakeControlledAddress, IdleFakeNozzle,
                    (_, on) => { moving.Owner.RequestStop(); return true; }, out var receipt) &&
                receipt.Status == ControlledIoStatus.Unknown && receipt.AttemptedWrites == 1 && !stopped.TryRelease(moving),
                "stop after the first admitted output prevents the second and keeps the partial transaction owned");
        }

        private static void ControlledSafeReturnNeverChangesNozzleOutputs()
        {
            var owner = new UnloadControl();
            var io = new ControlledUnloadIo(owner);
            Check(io.TryAcquire(null, ControlledIoTarget.B, () => null, FakeControlledAddress, IdleFakeNozzle, out var lease, out _) &&
                io.TryConfirmProbe(lease, () => null, FakeControlledAddress, IdleFakeNozzle, out _), "retreat lease has an independent idle probe");
            int moves = 0;
            Check(!io.TrySafeReturn(lease, () => null, FakeControlledAddress, _ => null,
                issue => issue(() => { moves++; return true; }), out var denied) && denied.AttemptedMoves == 0 && moves == 0,
                "unknown mapping/readback blocks every retreat command");
            Check(io.TrySafeReturn(lease, () => null, FakeControlledAddress, IdleFakeNozzle, issue =>
                {
                    Check(!owner.TryEnterAutomatic(), "automatic owner remains excluded throughout retreat without holding the monitor during waits");
                    return issue(() => { moves++; return true; });
                }, out var confirmed) && confirmed.Status == ControlledIoStatus.Confirmed && moves == 1 &&
                !io.TrySafeReturn(lease, () => null, FakeControlledAddress, IdleFakeNozzle, _ => throw new Exception("duplicate retreat"), out _) &&
                io.TryRelease(lease), "safe return permits a verified axis-only retreat once and cannot toggle any output");

            var uncertain = new ControlledUnloadIo(new UnloadControl());
            Check(uncertain.TryAcquire(null, ControlledIoTarget.C, () => null, FakeControlledAddress, IdleFakeNozzle, out var waiting, out _) &&
                uncertain.TryConfirmProbe(waiting, () => null, FakeControlledAddress, IdleFakeNozzle, out _) &&
                !uncertain.TrySafeReturn(waiting, () => null, FakeControlledAddress, IdleFakeNozzle,
                    issue => { issue(() => true); return false; }, out var unknown) && unknown.Status == ControlledIoStatus.Unknown &&
                !uncertain.TryRelease(waiting) && !uncertain.TryCancelUnissued(waiting), "accepted motion without arrival keeps retreat ownership fenced");
        }

        private static void LowTempExitUsesTheOriginalBatchReservation()
        {
            foreach (LowTempBatchExit exit in Enum.GetValues(typeof(LowTempBatchExit)))
            {
                var owner = new UnloadControl();
                var io = new ControlledUnloadIo(owner);
                var outputs = Enum.GetValues(typeof(ControlledIoChannel)).Cast<ControlledIoChannel>()
                    .ToDictionary(channel => channel, channel => IdleFakeNozzle(FakeControlledAddress(channel)));
                var trace = new List<string>();
                bool unknown = false;
                bool loseReadbackAfterWrite = false;
                bool? Read(ControlledIoAddress address)
                {
                    trace.Add("read:" + address.Channel);
                    return unknown && address.Channel == ControlledIoChannel.AAir ? null : outputs[address.Channel];
                }
                bool Write(ControlledIoAddress address, bool enabled)
                {
                    trace.Add($"write:{address.Channel}:{enabled}");
                    outputs[address.Channel] = enabled;
                    if (loseReadbackAfterWrite && address.Channel == ControlledIoChannel.CAir && !enabled) unknown = true;
                    return true;
                }
                bool Begin(out ControlledIoLease lease) =>
                    io.TryAcquire(null, ControlledIoTarget.LowTempThreeNozzleBatch, () => null, FakeControlledAddress, Read, out lease, out _) &&
                    io.TryConfirmProbe(lease, () => null, FakeControlledAddress, Read, out _) &&
                    io.TryIssue(lease, IoAction.Blow, () => null, FakeControlledAddress, Read, Write, out _);

                Check(Begin(out var batch) && batch.OperationId != Guid.Empty && batch.ReservationId != Guid.Empty,
                    $"{exit}: the complete batch freezes both operation and reservation credentials");
                trace.Clear();
                Check(!io.TryIssue(batch, IoAction.Release, () => null, FakeControlledAddress, Read, Write, out _) && trace.Count == 0 &&
                    io.TryStopLowTempBatch(batch, exit, () => null, FakeControlledAddress, Read, Write, out var stopped) &&
                    stopped.OperationId == batch.OperationId && stopped.ReservationId == batch.ReservationId &&
                    stopped.ConfirmedWrites == 3 && batch.BatchExit == exit && trace.Count == 15 &&
                    trace.Take(6).All(call => call.StartsWith("read:")) && trace.Skip(6).Take(3).SequenceEqual(new[]
                    { "write:AAir:False", "write:BAir:False", "write:CAir:False" }) && trace.Skip(9).All(call => call.StartsWith("read:")),
                    $"{exit}: six pre-reads, exactly three air OFFs, and six post-reads under the unchanged batch");
                trace.Clear();
                Check(!io.TryStopLowTempBatch(batch, LowTempBatchExit.WindowClosed, () => null, FakeControlledAddress, Read, Write, out _) &&
                    !io.TryRelease(batch) && trace.Count == 0 && !owner.TryEnterAutomatic(), "duplicate exit does not read/write and stopped air alone cannot release");
                Check(io.TrySafeReturn(batch, () => null, FakeControlledAddress, Read,
                    issue => issue(() => { trace.Add("move:Z"); return true; }), out var retreat) &&
                    retreat.ReservationId == batch.ReservationId && !trace.Any(call => call.StartsWith("write:")), "optional retreat uses the stopped batch and has no DO writes");
                trace.Clear();
                Check(io.TryIssue(batch, IoAction.Acquire, () => null, FakeControlledAddress, Read, Write, out var restored) &&
                    restored.ReservationId == batch.ReservationId && !io.TryRelease(batch) &&
                    io.TryConfirmRestoredVacuum(batch, () => null, FakeControlledAddress, Read, out _) &&
                    io.TryRelease(batch, () => null, FakeControlledAddress, Read) &&
                    trace.Where(call => call.StartsWith("write:")).SequenceEqual(new[]
                    { "write:AVacuum:True", "write:BVacuum:True", "write:CVacuum:True" }) && trace.Count == 27,
                    "three vacuum ON writes, post-reads, fresh sample and final check precede the only successful release");
                trace.Clear();
                Check(!io.TryStopLowTempBatch(batch, exit, () => null, FakeControlledAddress, Read, Write, out _) && trace.Count == 0,
                    "a late callback for a released operation cannot issue another command");

                Check(Begin(out var another), "a subsequent checked operation has a different batch");
                trace.Clear();
                unknown = true;
                Check(!io.TryStopLowTempBatch(another, exit, () => null, FakeControlledAddress, Read, Write, out var refused) &&
                    refused.AttemptedWrites == 0 && refused.OperationId == another.OperationId &&
                    !io.TryIssue(another, IoAction.Acquire, () => null, FakeControlledAddress, Read, Write, out _) &&
                    !io.TryRelease(another) && !owner.TryEnterAutomatic() && !trace.Any(call => call.StartsWith("write:")),
                    $"{exit}: unknown feedback stops all new writes and fences the original batch");

                owner = new UnloadControl();
                io = new ControlledUnloadIo(owner);
                unknown = false;
                foreach (var channel in outputs.Keys.ToArray()) outputs[channel] = IdleFakeNozzle(FakeControlledAddress(channel));
                Check(Begin(out var postWrite), "bounded simulation starts a clean batch for lost stop readback");
                trace.Clear();
                loseReadbackAfterWrite = true;
                Check(!io.TryStopLowTempBatch(postWrite, exit, () => null, FakeControlledAddress, Read, Write, out var uncertain) &&
                    uncertain.Status == ControlledIoStatus.Unknown && uncertain.ReservationId == postWrite.ReservationId && uncertain.AttemptedWrites == 3 &&
                    !io.TryStopLowTempBatch(postWrite, LowTempBatchExit.Stop, () => null, FakeControlledAddress, Read, Write, out _) &&
                    !io.TryIssue(postWrite, IoAction.Acquire, () => null, FakeControlledAddress, Read, Write, out _) &&
                    !io.TryRelease(postWrite) && trace.Count(call => call.StartsWith("write:")) == 3,
                    $"{exit}: lost final readback retains the original reservation; no write is replayed");
            }
        }

        private static void BatchInitializationMustConfirmEachStepBeforePublishing()
        {
            void RunCase(bool first, UnloadBatchInitStep? blocked, ProductionLogWriteResult blockedResult)
            {
                var sim = new SimulatedUnload();
                var initialization = new UnloadBatchInitialization("candidate.mdb");
                var observed = new List<UnloadBatchInitStep>();
                int close = 0, catalogue = 0, catalogueCommit = 0, publish = 0, writes = 0;
                UnloadEvidence RunWriter(UnloadPart item) => UnloadBatchWrite.Run(() => true, () =>
                {
                    var staged = initialization.Run(step =>
                    {
                        observed.Add(step);
                        return step == blocked ? blockedResult : ProductionLogWriteResult.Confirmed;
                    });
                    if (staged != ProductionLogWriteResult.Confirmed)
                        return staged == ProductionLogWriteResult.NotWritten ? UnloadEvidence.Refused : UnloadEvidence.Unknown;
                    var receipt = new ProductionLogWriteReceipt();
                    receipt.Execute(() => initialization.WriteCatalogue(first, () => { close++; return 1; },
                        () => { catalogue++; return 1; }), () => catalogueCommit++, () => { });
                    return initialization.TryPublish(receipt.Result, _ => publish++) ? UnloadEvidence.Confirmed : UnloadEvidence.Unknown;
                }, () => { writes++; return UnloadEvidence.Confirmed; });

                UnloadStageResult result = sim.Run(writer: RunWriter);
                if (blocked.HasValue)
                {
                    var previous = Enum.GetValues(typeof(UnloadBatchInitStep)).Cast<UnloadBatchInitStep>().TakeWhile(step => step != blocked.Value);
                    Check(result == UnloadStageResult.CommitUnconfirmed && initialization.Status(blocked.Value) == blockedResult &&
                        previous.All(step => initialization.Status(step) == ProductionLogWriteResult.Confirmed) &&
                        observed.Last() == blocked.Value && close == 0 && catalogue == 0 && catalogueCommit == 0 && publish == 0 &&
                        writes == 0 && sim.Queue.Peek() == sim.First && sim.Slots[0].Occupied &&
                        sim.Run(writer: RunWriter) == UnloadStageResult.UnsafeToRetry && initialization.Run(_ => throw new Exception("must not replay")) == ProductionLogWriteResult.Unknown,
                        $"{(first ? "first batch" : "rollover")}: {blocked} {blockedResult} holds the piece, records prior steps, and never sends catalogue or part SQL");
                }
                else
                {
                    Check(result == UnloadStageResult.Completed && initialization.AllConfirmed && close == (first ? 0 : 1) &&
                        catalogue == 1 && catalogueCommit == 1 && publish == 1 && writes == 1 && sim.Queue.Peek() == sim.Second &&
                        !initialization.TryPublish(ProductionLogWriteResult.Confirmed, _ => publish++),
                        $"{(first ? "first batch" : "rollover")}: all initialization receipts precede one catalogue commit, publish, insert and dequeue");
                }
            }
            foreach (bool first in new[] { true, false })
            {
                foreach (UnloadBatchInitStep step in Enum.GetValues(typeof(UnloadBatchInitStep)))
                {
                    RunCase(first, step, ProductionLogWriteResult.NotWritten);
                    RunCase(first, step, ProductionLogWriteResult.Unknown);
                }
                RunCase(first, null, ProductionLogWriteResult.Confirmed);
            }
        }

        private static void UnitUnloadRankResolutionAndRevocation()
        {
            var ranks = new[] { new KeyValuePair<string, string>("UP", "BIN7"), new KeyValuePair<string, string>("DOWN", "BIN7"),
                new KeyValuePair<string, string>("OTHER", "BIN8") };
            var requested = new UnitUnloadTarget("BIN7", "UP", "DOWN", -1, -1, -1, -1, 7, true);
            var wrong = new UnitUnloadTarget("BIN7", "UP", "OTHER", 1, 0, 2, 2, 7, true);
            Check(UnloadDestinationPolicy.RanksResolveToBin(requested, ranks) && !UnloadDestinationPolicy.RanksResolveToBin(wrong, ranks),
                "both configured ranks must resolve to the requested BinCode even for a valid physical slot");
            Check(UnloadDestinationPolicy.InConfiguredArea(1, 2, 2, 3) && !UnloadDestinationPolicy.InConfiguredArea(1, 2, 2, 2),
                "stale UI slot outside the current recipe area is not an eligible physical destination");
            Check(!UnloadDestinationPolicy.RanksResolveToBin(requested, ranks.Concat(new[] { ranks[0] })), "duplicate rank route is ambiguous");
            var a = new object(); var b = new object();
            Check(UnloadDestinationPolicy.UniqueEnabled(new[] { a, b }, _ => true) == null &&
                UnloadDestinationPolicy.UniqueEnabled(new[] { a, b }, _ => false) == null &&
                ReferenceEquals(UnloadDestinationPolicy.UniqueEnabled(new[] { a, b }, x => x == b), b),
                "ambiguous or disabled physical destinations reject; exactly one enabled slot resolves");
            var physical = requested.Resolve(1, 0, 2, 2);
            var lease = new UnloadControlLease { UnitTarget = physical, ReservationId = Guid.NewGuid(), Stage = UnloadStagePhase.PlacementPending };
            lease.Bind(a, 9, "part", 4);
            Check(physical.MatchesRequest(requested) && !lease.TryInvalidateSelection(Guid.NewGuid(), lease.ReservationId, 7, 8) &&
                !lease.TryInvalidateSelection(lease.OperationId, Guid.Empty, 7, 8) && !lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 6, 8) &&
                !lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 7) && !lease.StopRequested,
                "incorrect credentials or unchanged revision cannot mutate the lease");
            Check(lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 8) && lease.StopRequested &&
                !lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 9) &&
                !lease.CanExecute(a, 9, "part", 4, UnloadStagePhase.PlacementPending, lease.ReservationId, physical),
                "revocation latches and returning to the original selection cannot reopen the old lease");
        }

        private static void UnloadMotionUsesActualFeedbackAndConfirmedVacuum()
        {
            Guid id = Guid.NewGuid(); var fixture = new object(); var slot = new object();
            var approach = new UnloadMotionTarget(id, fixture, slot, 8, 1, 1, 2, 3, 4, 6, UnloadDescent.Approach, 5);
            var deposit = new UnloadMotionTarget(id, fixture, slot, 8, 1, 1, 2, 3, 4, 7, UnloadDescent.Deposit, 6);
            var stale = new UnloadMotionTarget(Guid.NewGuid(), fixture, slot, 8, 1, 1, 2, 3, 4, 7, UnloadDescent.Deposit, 6);
            int sends = 0, air = 0;
            bool Send() { sends++; return true; }
            bool At(double actual, double expected) => UnloadDescentGuard.ActualAt(true, true, actual, expected, .1);
            var motion = new UnloadDescentGuard();
            Check(!motion.TryIssue(approach, approach, () => At(5.5, 5), Send) && !motion.TryIssue(stale, deposit, () => true, Send) &&
                !UnloadDescentGuard.ActualAt(true, false, 5, 5, .1) && sends == 0,
                "matching command coordinate, missing actual feedback or expired target cannot issue Z");
            Check(motion.TryIssue(approach, approach, () => At(5, 5), Send) &&
                !motion.Confirm(approach, () => At(5, 6)) && !motion.TryIssue(deposit, deposit, () => motion.Completed(UnloadDescent.Approach), Send) &&
                motion.Confirm(approach, () => At(6, 6)), "deposit waits for actual approach completion, not command acceptance");
            Check(motion.TryIssue(deposit, deposit, () => motion.Completed(UnloadDescent.Approach) && At(6, 6), Send) &&
                motion.Confirm(deposit, () => At(7, 7)) && !motion.TryIssue(deposit, deposit, () => true, Send) && sends == 2,
                "two legitimate ordered Z steps each issue once and duplicate deposit emits no command");
            Check(!UnloadReleaseOutputs.Begin(() => false, () => { air++; return true; }) && air == 0,
                "unknown vacuum-off output prevents blowing air");
            Check(UnloadReleaseOutputs.Begin(() => true, () => { air++; return true; }) && air == 1,
                "confirmed vacuum-off is required before issuing air");
        }

        private static void UnloadScrewsRequireFreshEdgesForBothMotors()
        {
            Guid op = Guid.NewGuid();
            var cycle = new UnloadScrewCycleReceipt(op);
            Check(!cycle.Begin(op, false, true, false, false), "old right OK prevents a new cycle");
            cycle = new UnloadScrewCycleReceipt(op);
            Check(cycle.Begin(op, false, false, false, false) && !cycle.Observe(op, true, false, null, false) &&
                !cycle.Observe(op, false, true, false, true), "one failed BUSY input cannot become confirmation later");
            cycle = new UnloadScrewCycleReceipt(op);
            Check(cycle.Begin(op, false, false, false, false) && !cycle.Observe(op, true, false, false, false) &&
                !cycle.Observe(op, false, true, false, true), "left OK without its own BUSY edge is not confirmation");
            cycle = new UnloadScrewCycleReceipt(op);
            Check(cycle.Begin(op, false, false, false, false) && !cycle.Observe(Guid.NewGuid(), true, false, true, false) &&
                !cycle.Observe(op, false, true, false, true), "a different operation's edges cannot be reassigned");
            cycle = new UnloadScrewCycleReceipt(op);
            Check(cycle.Begin(op, false, false, false, false) && !cycle.Observe(op, true, false, false, false) &&
                !cycle.Observe(op, false, true, true, false) && cycle.Observe(op, false, true, false, true),
                "each motor independently proves BUSY-high/OK-low then BUSY-low/OK-high for the same operation");
            Check(cycle.ConfirmedFor(op) && !cycle.ConfirmedFor(Guid.NewGuid()), "only the same operation can acknowledge the owned pair receipt");
        }

        private static void FixtureSafetyRequiresMatchingOwnerAndConfirmedPosition()
        {
            var lease = new UnloadControlLease { ReservationId = Guid.NewGuid(), Stage = UnloadStagePhase.FixtureServiceRunning };
            lease.Bind(new object(), 7, "fixture-part", 2);
            var frozen = new FixtureMotionTarget(lease, 0, new object(), 30, 10, 20, screwPosition: true);
            var calls = new List<string>();
            var guard = new FixtureSafetyGate();
            bool Record(string axis) { calls.Add(axis); return true; }
            FixtureSafetyResult Run(FixtureSafetyGate gate, int caller, Func<bool> x, Func<bool> y, Func<bool, bool> reached)
            {
                var result = gate.Advance(lease, frozen, caller, () => true, () => true, x, y, reached);
                if (result.Accepted && result.Reached && result.OperationId == lease.OperationId && result.Stage == lease.Stage)
                    Record("theta");
                return result;
            }
            var wrong = Run(guard, 1, () => Record("safe-X"), () => Record("safe-Y"), _ => true);
            Check(!wrong.Accepted && !wrong.Reached && wrong.Reason == "FixtureMismatch" && calls.Count == 0,
                "active fixture A cannot authorize fixture B or issue any axis command");
            var right = Run(guard, 0, () => Record("safe-X"), () => Record("safe-Y"), _ => true);
            Check(right.Accepted && right.Reached && calls.SequenceEqual(new[] { "safe-X", "safe-Y", "theta" }),
                "matching fixture A reaches the original safety position before theta");
            Check(!Run(guard, 0, () => Record("safe-X"), () => Record("safe-Y"), _ => true).Accepted && calls.Count == 3,
                "duplicate fixture safety attempt cannot move again");
            calls.Clear();
            var refused = Run(new FixtureSafetyGate(), 0, () => { Record("safe-X"); return false; }, () => Record("safe-Y"), _ => true);
            Check(!refused.Accepted && !refused.Reached && calls.SequenceEqual(new[] { "safe-X" }),
                "X rejection propagates without Y or theta");
            calls.Clear();
            var failed = Run(new FixtureSafetyGate(), 0, () => Record("safe-X"), () => throw new InvalidOperationException("driver"), _ => true);
            Check(!failed.Accepted && !failed.Reached && calls.SequenceEqual(new[] { "safe-X" }), "driver exception cannot authorize theta");
            calls.Clear();
            var notReached = Run(new FixtureSafetyGate(), 0, () => Record("safe-X"), () => Record("safe-Y"), _ => false);
            Check(notReached.Accepted && !notReached.Reached && calls.SequenceEqual(new[] { "safe-X", "safe-Y" }),
                "controller acceptance without actual arrival does not rotate");
            calls.Clear();
            lease.SelectionInvalidated = true;
            Check(!Run(new FixtureSafetyGate(), 0, () => Record("safe-X"), () => Record("safe-Y"), _ => true).Accepted && calls.Count == 0,
                "revoked fixture owner has zero motion even with the correct index");
        }

        private static void SelectionRevocationWinsWithoutUiNotification()
        {
            var part = new object();
            var destination = new object();
            var gate = new object();
            var selection = new UnitUnloadTarget("BIN", "UP", "DOWN", 1, 2, 3, 4, 7, true);
            var old = new UnloadControlLease { ReservationId = Guid.NewGuid(), UnitTarget = selection, Stage = UnloadStagePhase.PlacementPending };
            old.Bind(part, 1, "SN", 2);
            var stale = new UnloadSelectionSnapshot(part, 1, "SN", 2, destination, old.ReservationId, selection, true);
            int commands = 0;
            bool Issue(UnloadControlLease lease, UnloadSelectionSnapshot snapshot, Guid reservation)
            {
                lock (gate)
                {
                    if (!snapshot.Matches(lease, part, 1, "SN", 2, destination, reservation) || !lease.TryAdmitMotion()) return false;
                    try { commands++; return true; }
                    finally { lease.FinishMotion(); }
                }
            }
            using (var invalidated = new ManualResetEventSlim())
            using (var releaseNotification = new ManualResetEventSlim())
            {
                var notified = Task.Run(() =>
                {
                    lock (gate) Check(old.TryInvalidateSelection(old.OperationId, old.ReservationId, 7, 8), "UI edit revokes the old selection synchronously");
                    invalidated.Set();
                    return releaseNotification.Wait(TimeSpan.FromSeconds(5));
                });
                try
                {
                    Check(invalidated.Wait(TimeSpan.FromSeconds(5)) && !notified.IsCompleted, "notification is deliberately blocked after revocation");
                    Check(!Issue(old, stale, old.ReservationId) && !Issue(old, stale, old.ReservationId) && commands == 0,
                        "snapshot captured before the edit cannot issue or repeat a command while notification is blocked");
                }
                finally { releaseNotification.Set(); }
                Check(notified.GetAwaiter().GetResult(), "notification completes without holding the command gate");
            }
            var freshSelection = new UnitUnloadTarget("BIN", "UP", "DOWN", 1, 2, 3, 4, 8, true);
            var fresh = new UnloadControlLease { ReservationId = Guid.NewGuid(), UnitTarget = freshSelection };
            fresh.Bind(part, 1, "SN", 2);
            var freshSnapshot = new UnloadSelectionSnapshot(part, 1, "SN", 2, destination, fresh.ReservationId, freshSelection, true);
            Check(!Issue(fresh, stale, fresh.ReservationId) && Issue(fresh, freshSnapshot, fresh.ReservationId) && commands == 1,
                "only the new owner with a matching new revision can issue a command");
        }

        private static void PickupSegmentsAndVacuumHandoffRequireFreshEvidence()
        {
            var calls = new List<string>();
            var item = new object();
            var lease = new UnloadControlLease();
            lease.Bind(item, 4, "SN-before", 2);
            string currentSN = "SN-before";
            bool Step(string name, bool result = true) { calls.Add(name); return result; }
            UnloadPickupFailure Run(bool changeAfterApproach, bool cupWrite, bool sensed)
            {
                var result = UnloadPickupHandoff.Run(() => lease.Matches(item, 4, currentSN, 2),
                    () => { if (changeAfterApproach) currentSN = "SN-changed"; return Step("approach"); },
                    () => Step("contact"), () => Step("cup-on", cupWrite), () => Step("cup-held", sensed),
                    () => Step("carrier-off"), () => Step("carrier-air"));
                if (result == UnloadPickupFailure.None) Step("publish");
                return result;
            }
            Check(Run(true, true, true) == UnloadPickupFailure.Contact && calls.SequenceEqual(new[] { "approach" }),
                "changing the same part SN during the first Z segment prevents the second segment and every transfer output");
            currentSN = "SN-before";
            calls.Clear();
            Check(Run(false, false, true) == UnloadPickupFailure.CupVacuum && calls.SequenceEqual(new[] { "approach", "contact", "cup-on" }),
                "unconfirmed cup vacuum leaves the carrier holding and cannot pulse air or publish");
            calls.Clear();
            Check(Run(false, true, false) == UnloadPickupFailure.CupHold && calls.Last() == "cup-held" && !calls.Contains("carrier-off"),
                "missing cup hold feedback does not turn the carrier off or publish");
            calls.Clear();
            Check(Run(false, true, true) == UnloadPickupFailure.None && calls.SequenceEqual(new[]
                { "approach", "contact", "cup-on", "cup-held", "carrier-off", "carrier-air", "publish" }),
                "confirmed cup hold precedes carrier release and air; the verified transfer publishes once");
        }

        private static void PostPickupDepartureStopsOnRevocationOrFailure()
        {
            foreach (var failure in new[] { "pause", "A-B-A", "X rejects", "X not at target", "revoked before theta", "theta rejects", "theta not at target", "none" })
            {
                var calls = new List<string>();
                var lease = new UnloadControlLease { ReservationId = Guid.NewGuid(), UnitTarget = new UnitUnloadTarget("BIN", "UP", "DOWN", 1, 2, 3, 4, 7, true) };
                bool active = failure != "pause";
                bool StillOwns() => active && !lease.StopRequested && !lease.SelectionInvalidated;
                void Revoke() => lease.TryInvalidateSelection(lease.OperationId, lease.ReservationId, 7, 9);
                if (failure == "A-B-A") Revoke(); // Restoring A does not restore revision 7.
                bool Issue(string axis, bool accepted)
                {
                    if (!StillOwns() || !lease.TryAdmitMotion()) return false;
                    try { calls.Add(axis); return accepted; }
                    finally { lease.FinishMotion(); }
                }
                bool outcome = UnloadPickupDeparture.Run(() => Issue("X", failure != "X rejects"), () =>
                {
                    if (failure == "revoked before theta") Revoke();
                    return failure != "X not at target";
                }, () => Issue("theta", failure != "theta rejects"), () => failure != "theta not at target");
                int expected = failure == "pause" || failure == "A-B-A" ? 0 :
                    failure == "X rejects" || failure == "X not at target" || failure == "revoked before theta" ? 1 : 2;
                Check(outcome == (failure == "none") && calls.SequenceEqual(new[] { "X", "theta" }.Take(expected)),
                    "post-lift X/theta no later command or retry: " + failure);
            }
        }

        private static void BatchReuseRequiresDurableProof()
        {
            foreach (var state in new[] { "one-byte file", "missing structure", "wrong batch", "no or duplicate receipt", "initialization missing", "truncated rows", "complete" })
            {
                var sim = new SimulatedUnload { NeedsService = false };
                int publications = 0, writes = 0;
                var result = sim.Run(writer: _ => UnloadBatchWrite.Run(() => true, () =>
                {
                    if (!UnloadBatchProof.CanUse(state != "one-byte file" && state != "missing structure", state != "wrong batch",
                        state != "no or duplicate receipt", state == "truncated rows" ? 1 : 2, 3, state != "initialization missing", 2, 3))
                        return UnloadEvidence.Unknown;
                    publications++;
                    return UnloadEvidence.Confirmed;
                }, () => { writes++; return UnloadEvidence.Confirmed; }));
                bool complete = state == "complete";
                Check(result == (complete ? UnloadStageResult.Completed : UnloadStageResult.CommitUnconfirmed) &&
                    publications == (complete ? 1 : 0) && writes == (complete ? 1 : 0) &&
                    ReferenceEquals(sim.Queue.Peek(), complete ? sim.Second : sim.First), "batch proof gates publication, insert and dequeue: " + state);
            }
        }

        private static void OfflineIsExplicit()
        {
            var connection = new FakeConnection();
            LightSceneManager manager = new LightSceneManager(definition => connection);
            manager.Initialize(new[] { Definition("shared") }, new[] { Mapping("camera-a", "shared", 1) }, true);
            Check(manager.TryOpenScene("offline", new[] { new LightSceneRequest("camera-a", 1) }).Status == LightSceneStatus.Offline, "offline opening is explicit");
            Check(connection.OpenCount == 0, "offline mode never opens a port");
            manager.Shutdown();
        }
    }

    internal static class ManagerTestExtensions
    {
        internal static LightSceneManager AlsoInitialize(this LightSceneManager manager,
            IEnumerable<LightControllerDefinition> definitions, IEnumerable<LightChannelMapping> mappings)
        {
            manager.Initialize(definitions, mappings, false);
            return manager;
        }
    }
}
