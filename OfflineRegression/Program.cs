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

        private static void UnloadStageDecisionProductionPath()
        {
            var decision = new UnloadStageDecision();
            Check(decision.Begin(101, 2, 3, 4), "unload decision reserves one item and slot");
            Check(decision.MarkAccounted() && decision.BeginPlacement(), "unload decision accounts once before placement");
            Check(!decision.ConfirmPhysicalPlacement(true) && decision.Phase == UnloadStagePhase.Halted,
                "residual material halts without marking placed");
            Check(!decision.Begin(102, 2, 3, 5), "halted item cannot fall through to the next slot");
            decision.Reset();
            Check(decision.Begin(101, 2, 3, 4), "same item can be explicitly recovered after reset");
            Check(decision.MarkAccounted() && decision.BeginPlacement() && decision.ConfirmPhysicalPlacement(false),
                "confirmed physical placement is the only dequeue permission");
            Check(decision.CanDequeue && decision.BeginPostCapture(), "placed item enters post-capture without re-placement");
            decision.Fail();
            Check(decision.Phase == UnloadStagePhase.Halted, "post-capture failure halts only unfinished post-processing");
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
