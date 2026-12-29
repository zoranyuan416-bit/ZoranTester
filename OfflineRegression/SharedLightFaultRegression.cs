using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Smart_Die_Test;
using Smart_Die_Test.Hardware.Composition;

namespace LightSceneOfflineRegression
{
    // Compile beside the existing offline Program and select this type as
    // StartupObject, or call RunAll() from another offline runner. The checked-in
    // project explicitly lists its sources, so its normal entry point is unchanged.
    // To run without editing that project, point CustomAfterMicrosoftCommonTargets
    // at a temporary .targets file containing:
    // <Project><ItemGroup><Compile Include="$(MSBuildProjectDirectory)/SharedLightFaultRegression.cs" /></ItemGroup></Project>
    // Then pass -p:StartupObject=LightSceneOfflineRegression.SharedLightFaultRegression
    // to dotnet run --project OfflineRegression/LightSceneOfflineRegression.csproj.
    // A nonzero exit means one or more desired safety properties did not hold.
    public static class SharedLightFaultRegression
    {
        public static int Main() { return RunAll(); }

        public static int RunAll()
        {
            var cases = new Action[]
            {
                PartialGroupWriteAndRollbackBothFail,
                ScanCannotDimWhilePrelightAndCaptureBothHold,
                ScanCannotDimDuringSingleHolderCapture,
                CaptureExceptionKeepsSecondHolder,
                RepeatedPrelightDoesNotLeaveOwnershipAfterClose,
                UnknownSceneChannelRejectsForeignCamera,
                UnknownLegacyChannelRejectsForeignCamera
            };
            int failed = 0;
            foreach (Action test in cases)
            {
                try
                {
                    test();
                    Console.WriteLine("PASS " + test.Method.Name);
                }
                catch (Exception error)
                {
                    failed++;
                    Console.WriteLine("FAIL " + test.Method.Name + ": " + error.Message);
                }
            }
            Console.WriteLine("Shared light faults: {0} passed, {1} failed", cases.Length - failed, failed);
            return failed == 0 ? 0 : 1;
        }

        private static void PartialGroupWriteAndRollbackBothFail()
        {
            using (var rig = new Rig(Map("adjusted", "a", 1), Map("fresh", "b", 2),
                Map("write-fails", "a", 3), Map("untouched", "b", 4)))
            {
                Require(rig.Manager.OpenLegacy("adjusted", 20), "initial brightness");
                rig.Driver.FailOpen(3, 70, appliesValue: true); // Command may partially take effect.
                rig.Driver.FailClose(2);                       // Newly opened channel stays on.
                rig.Driver.FailOpen(1, 20, appliesValue: false); // Previous brightness cannot be restored.
                var clock = new ControlledClock();
                LightSceneStatus status;
                int triggers = 0;
                bool triggered = new LightCaptureGate(rig.Manager, 20, clock).TryTrigger("group",
                    new[] { Request("adjusted", 70), Request("fresh", 70), Request("write-fails", 70), Request("untouched", 70) },
                    () => triggers++, out status);

                Require(!triggered && status == LightSceneStatus.OperationFailed && triggers == 0 && clock.Calls == 0,
                    "failed group must neither stabilize nor trigger (status=" + status + ")");
                rig.Driver.Expect("open:1:20", "open:1:70", "open:2:70", "open:3:70!", "close:2!", "open:1:20!");
                Require(rig.Driver.Level(1) == 70 && rig.Driver.Level(2) == 70 && rig.Driver.Level(3) == 70
                    && rig.Driver.Level(4) == null, "failed rollback leaves residual brightness, not an off or restored group");

                using (Open(rig.Manager, "recover-group", Request("adjusted", 70), Request("fresh", 70), Request("write-fails", 70)))
                    rig.Driver.Expect("open:1:20", "open:1:70", "open:2:70", "open:3:70!", "close:2!", "open:1:20!",
                        "open:1:70", "open:2:70", "open:3:70"); // Even the same requested value must be rewritten.
                Require(rig.Driver.Level(1) == null && rig.Driver.Level(2) == null && rig.Driver.Level(3) == null,
                    "recovered group must be releasable");
            }
        }

        private static void ScanCannotDimWhilePrelightAndCaptureBothHold()
        {
            CheckScanDuringCapture(prelight: true);
        }

        private static void ScanCannotDimDuringSingleHolderCapture()
        {
            CheckScanDuringCapture(prelight: false);
        }

        private static void CaptureExceptionKeepsSecondHolder()
        {
            using (var rig = new Rig(Map("camera", "a", 1)))
            using (var firstReady = new ManualResetEventSlim(false))
            using (var secondReady = new ManualResetEventSlim(false))
            using (var releaseFirst = new ManualResetEventSlim(false))
            using (var releaseSecond = new ManualResetEventSlim(false))
            {
                var firstClock = new ControlledClock(() => { firstReady.Set(); Wait(releaseFirst, "first capture release"); });
                var secondClock = new ControlledClock(() => { secondReady.Set(); Wait(releaseSecond, "second capture release"); });
                LightSceneStatus firstStatus = LightSceneStatus.InvalidRequest;
                LightSceneStatus secondStatus = LightSceneStatus.InvalidRequest;
                Task<bool> first = Task.Run(() => new LightCaptureGate(rig.Manager, 20, firstClock).TryTrigger(
                    "first", new[] { Request("camera", 60) }, () => { throw new InvalidOperationException("camera callback"); }, out firstStatus));
                Task<bool> second = Task.Run(() => new LightCaptureGate(rig.Manager, 20, secondClock).TryTrigger(
                    "second", new[] { Request("camera", 60) }, () => { }, out secondStatus));
                Wait(firstReady, "first capture stabilization");
                Wait(secondReady, "second capture stabilization");
                releaseFirst.Set();
                Require(first.Wait(TimeSpan.FromSeconds(10)) && !first.Result && firstStatus == LightSceneStatus.OperationFailed,
                    "first callback exception is reported");
                LightSceneOperation scan = rig.Manager.TryOpenScene("scan-after-exception", new[] { Request("camera", 0) });
                Require(scan.Status == LightSceneStatus.ChannelConflict && scan.Lease == null,
                    "second capture holder still blocks scan after first exception");
                releaseSecond.Set();
                Require(second.Wait(TimeSpan.FromSeconds(10)) && second.Result && secondStatus == LightSceneStatus.Success,
                    "second capture completes after first exception");
            }
        }

        private static void CheckScanDuringCapture(bool prelight)
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("camera", "b", 1)))
            using (var atStabilization = new ManualResetEventSlim(false))
            using (var resumeCapture = new ManualResetEventSlim(false))
            using (prelight ? OpenPersistent(rig.Manager, "constant-on", Request("camera", 60)) : null)
            {
                // Match barcode scanning's temporary zero-brightness scene. Hold
                // that lease through the exposure if it is incorrectly accepted.
                var clock = new ControlledClock(() =>
                {
                    atStabilization.Set();
                    Wait(resumeCapture, "release stabilization");
                });
                var gate = new LightCaptureGate(rig.Manager, 20, clock);
                int? exposureLevel = null;
                int triggers = 0;
                LightSceneStatus captureStatus = LightSceneStatus.InvalidRequest;
                Task<bool> capture = Task.Run(() => gate.TryTrigger("capture", new[] { Request("camera", 60) },
                    () => { exposureLevel = rig.Driver.Level(1); triggers++; }, out captureStatus));
                LightSceneOperation scan = null;
                try
                {
                    Wait(atStabilization, "capture reached stabilization");
                    scan = rig.Manager.TryOpenScene("scan", new[] { Request("camera", 0) });
                    resumeCapture.Set();
                    Require(capture.Wait(TimeSpan.FromSeconds(10)), "capture finished after stabilization was released");
                    Require(capture.Result && captureStatus == LightSceneStatus.Success && triggers == 1 && clock.Calls == 1,
                        "capture must trigger once after stabilization");
                    Require(scan.Status == LightSceneStatus.ChannelConflict && scan.Lease == null && exposureLevel == 60,
                        "scan must not dim an in-flight exposure (scan=" + scan.Status + ", exposure=" + exposureLevel
                        + ", I/O=" + rig.Driver.Trace + ")");
                    rig.Driver.Expect("open:1:60");
                }
                finally
                {
                    resumeCapture.Set();
                    // Join before releasing lights or disposing either signal.
                    try { Require(capture.Wait(TimeSpan.FromSeconds(12)), "capture worker stopped"); }
                    finally { if (scan != null && scan.Lease != null) scan.Lease.Dispose(); }
                }
            }
        }

        private static void RepeatedPrelightDoesNotLeaveOwnershipAfterClose()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("other-camera", "b", 1)))
            {
                // GlobalTool.OpenLightScene returns only success and discards its
                // lease. Recreate those calls without loading GlobalTool or a UI.
                LightSceneOperation first = rig.Manager.TryOpenScene("prelight", new[] { Request("camera", 60) });
                Require(first.Succeeded, "first prelight");
                first.Lease.PromotePersistent(); // GlobalTool.OpenLightScene discards a persistent lease this way.
                LightSceneOperation second = rig.Manager.TryOpenScene("prelight", new[] { Request("camera", 60) });
                Require(second.Succeeded, "repeated prelight");
                second.Lease.PromotePersistent();
                rig.Driver.Expect("open:1:60");
                Require(rig.Manager.CloseCamera("camera"), "camera cleanup returned false");
                int? levelAfterClose = rig.Driver.Level(1);
                string closeTrace = rig.Driver.Trace;
                LightSceneOperation next = rig.Manager.TryOpenScene("next-owner", new[] { Request("other-camera", 55) });
                using (next.Lease)
                    Require(levelAfterClose == null && next.Succeeded,
                        "one camera cleanup after repeated prelight must release brightness and ownership"
                        + " (remaining=" + (levelAfterClose?.ToString() ?? "off") + ", next=" + next.Status + ", I/O=" + closeTrace + ")");
            }
        }

        private static void UnknownSceneChannelRejectsForeignCamera()
        {
            using (var rig = new Rig(Map("owner", "a", 1), Map("intruder", "b", 1)))
            {
                rig.Driver.FailOpen(1, 42, appliesValue: true);
                LightSceneOperation first = rig.Manager.TryOpenScene("shared-name", new[] { Request("owner", 42) });
                Require(first.Status == LightSceneStatus.OperationFailed && first.Lease == null && rig.Driver.Level(1) == 42,
                    "failed write must leave a physically lit but logically unknown channel");

                var clock = new ControlledClock();
                LightSceneStatus status;
                int triggers = 0;
                bool fired = new LightCaptureGate(rig.Manager, 20, clock).TryTrigger("shared-name",
                    new[] { Request("intruder", 42) }, () => triggers++, out status);
                Require(!fired && status == LightSceneStatus.ChannelConflict && triggers == 0 && clock.Calls == 0,
                    "matching brightness and scene name do not give another camera ownership");
                Require(!rig.Manager.OpenLegacy("intruder", 90), "legacy caller must also leave scene-owned unknown state alone");
                rig.Driver.Expect("open:1:42!");
                using (Open(rig.Manager, "recovery", Request("owner", 42)))
                    rig.Driver.Expect("open:1:42!", "open:1:42");
            }
        }

        private static void UnknownLegacyChannelRejectsForeignCamera()
        {
            using (var rig = new Rig(Map("owner", "a", 1), Map("intruder", "b", 1)))
            {
                rig.Driver.FailOpen(1, 42, appliesValue: true);
                Require(!rig.Manager.OpenLegacy("owner", 42) && rig.Driver.Level(1) == 42,
                    "legacy failure must simulate a partial write, not an off channel");
                LightSceneOperation intruder = rig.Manager.TryOpenScene("foreign-scene", new[] { Request("intruder", 42) });
                using (intruder.Lease)
                    Require(intruder.Status == LightSceneStatus.ChannelConflict && intruder.Lease == null,
                        "a foreign scene must not recover a legacy-owned unknown channel");
                rig.Driver.Expect("open:1:42!");

                bool accepted = rig.Manager.OpenLegacy("intruder", 90);
                Require(!accepted && rig.Driver.Level(1) == 42,
                    "a foreign legacy caller must not seize an unknown channel (accepted=" + accepted + ", I/O=" + rig.Driver.Trace + ")");
                rig.Driver.Expect("open:1:42!");
                Require(rig.Manager.OpenLegacy("owner", 42), "original legacy camera can recover by fresh write");
                rig.Driver.Expect("open:1:42!", "open:1:42");
            }
        }

        private static LightChannelMapping Map(string camera, string alias, int channel)
        {
            return new LightChannelMapping { CameraName = camera, ControllerName = alias, Channel = channel };
        }

        private static LightSceneRequest Request(string camera, int level) { return new LightSceneRequest(camera, level); }

        private static LightSceneLease Open(LightSceneManager manager, string name, params LightSceneRequest[] requests)
        {
            LightSceneOperation result = manager.TryOpenScene(name, requests);
            Require(result.Succeeded && result.Lease != null, name + " should open (status=" + result.Status + ")");
            return result.Lease;
        }

        private static LightSceneLease OpenPersistent(LightSceneManager manager, string name, params LightSceneRequest[] requests)
        {
            LightSceneLease lease = Open(manager, name, requests);
            lease.PromotePersistent();
            return lease;
        }

        private static void Wait(ManualResetEventSlim signal, string phase)
        {
            // Watchdog only: the schedule comes from signals, not elapsed time.
            Require(signal.Wait(TimeSpan.FromSeconds(10)), "watchdog: " + phase);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private sealed class Rig : IDisposable
        {
            internal readonly FakePort Driver = new FakePort();
            internal readonly LightSceneManager Manager;

            internal Rig(params LightChannelMapping[] mappings)
            {
                int factoryCalls = 0;
                Manager = new LightSceneManager(_ => { factoryCalls++; return Driver; });
                var failures = Manager.Initialize(new[]
                {
                    new LightControllerDefinition { Name = "a", Address = "FAKE-PORT" },
                    new LightControllerDefinition { Name = "b", Address = " fake-port ", Protocol = LightControllerProtocol.Jiali }
                }, mappings, false);
                Require(failures.Count == 0 && factoryCalls == 1 && Driver.OpenCount == 1,
                    "both aliases must share exactly one fake port");
            }

            public void Dispose() { Manager.Shutdown(); }
        }

        private sealed class ControlledClock : ILightCaptureClock
        {
            private readonly Action _onDelay;
            internal int Calls;

            internal ControlledClock(Action onDelay = null) { _onDelay = onDelay; }

            public void Delay(int milliseconds)
            {
                Calls++;
                _onDelay?.Invoke();
            }
        }

        private sealed class FakePort : ILightController, ILightControllerConnection
        {
            private readonly Dictionary<int, int> _levels = new Dictionary<int, int>();
            private readonly Dictionary<string, bool> _failedOpens = new Dictionary<string, bool>();
            private readonly HashSet<int> _failedCloses = new HashSet<int>();
            private readonly List<string> _calls = new List<string>();
            internal int OpenCount;

            // The test's event handoff sequences fake I/O between threads; no
            // fake lock serializes the manager operations being tested.
            internal string Trace { get { return String.Join(",", _calls); } }
            internal int? Level(int channel) { return _levels.TryGetValue(channel, out int value) ? (int?)value : null; }
            internal void FailOpen(int channel, int value, bool appliesValue) { _failedOpens.Add(OpenCall(channel, value), appliesValue); }
            internal void FailClose(int channel) { _failedCloses.Add(channel); }
            internal void Expect(params string[] calls)
            {
                Require(_calls.SequenceEqual(calls), "expected I/O " + String.Join(",", calls) + "; actual " + Trace);
            }

            public ILightController ChannelController { get { return this; } }
            public bool Open(string address) { OpenCount++; return true; }
            public void Close() { }
            public bool ReadChannel(int channel, ref double lightValue) { return false; }

            public bool OpenChannel(int channel, int lightValue)
            {
                string call = OpenCall(channel, lightValue);
                bool failed = _failedOpens.TryGetValue(call, out bool appliesValue);
                if (failed) _failedOpens.Remove(call);
                if (!failed || appliesValue) _levels[channel] = lightValue;
                _calls.Add(call + (failed ? "!" : ""));
                return !failed;
            }

            public bool CloseChannel(int channel)
            {
                bool failed = _failedCloses.Remove(channel);
                if (!failed) _levels.Remove(channel);
                _calls.Add("close:" + channel + (failed ? "!" : ""));
                return !failed;
            }

            private static string OpenCall(int channel, int value) { return "open:" + channel + ":" + value; }
        }
    }
}
