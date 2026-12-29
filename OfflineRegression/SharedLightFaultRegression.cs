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
                SuccessfulCaptureCleansUpAfterPortContention,
                FailedCaptureCleansUpAfterPortContention,
                DeferredCaptureReleaseKeepsSecondCapture,
                PartialCleanupKeepsNewSameNameOwner,
                PartialCleanupKeepsNewForeignOwner,
                QueuedCleanupIgnoresReplacementGeneration,
                CleanupIgnoresExplicitlyConsumedHold,
                DeferredWriteFailureStaysUnknown,
                ShutdownOwnsContendedPortCleanup,
                CancelledScanRestoresPersistentBrightness,
                FailedScanRestorePreservesUnknownOwner,
                ContendedScanCancellationRestoresOnUnlock,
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

        private static void SuccessfulCaptureCleansUpAfterPortContention() { CheckContendedCapture(false); }
        private static void FailedCaptureCleansUpAfterPortContention() { CheckContendedCapture(true); }

        private static void CheckContendedCapture(bool throws)
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("blocker", "b", 2)))
            using (OpenPersistent(rig.Manager, "prelight", Request("camera", 60)))
            {
                int callbacks = 0;
                using (var blocked = new BlockedRead(rig.Manager, rig.Driver, 2))
                {
                    LightSceneStatus status;
                    bool fired = new LightCaptureGate(rig.Manager, 0).TryTrigger("capture", new[] { Request("camera", 60) },
                        () =>
                        {
                            callbacks++;
                            blocked.Start("blocker");
                            if (throws) throw new InvalidOperationException("camera callback");
                        }, out status);
                    Require(callbacks == 1 && fired == !throws && status == (throws ? LightSceneStatus.OperationFailed : LightSceneStatus.Success),
                        "one callback and original outcome while port stays locked");
                }
                LightSceneOperation scan = rig.Manager.TryOpenScene("scan", new[] { Request("camera", 0) });
                Require(scan.Succeeded, "scan after port unlock without second Dispose: " + scan.Status + " / " + scan.Message);
                scan.Lease.Dispose();
                Require(rig.Driver.Level(1) == 60 && rig.Manager.CloseCamera("camera") && rig.Driver.Level(1) == null,
                    "scan restores prelight and one manual close releases it");
                rig.Driver.Expect("open:1:60", "open:1:0", "open:1:60", "close:1");
            }
        }

        private static void PartialCleanupKeepsNewSameNameOwner() { CheckPartialCleanup(false); }
        private static void PartialCleanupKeepsNewForeignOwner() { CheckPartialCleanup(true); }

        private static void DeferredCaptureReleaseKeepsSecondCapture()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("blocker", "b", 2)))
            using (var secondReady = new ManualResetEventSlim(false))
            using (var resume = new ManualResetEventSlim(false))
            using (OpenPersistent(rig.Manager, "prelight", Request("camera", 60)))
            {
                var secondClock = new ControlledClock(() => { secondReady.Set(); Wait(resume, "release second capture"); });
                Task<bool> second = Task.Run(() => new LightCaptureGate(rig.Manager, 20, secondClock).TryTrigger(
                    "other-capture", new[] { Request("camera", 60) }, () => { }, out _));
                try
                {
                    Wait(secondReady, "second capture owns its hold");
                    using (var blocked = new BlockedRead(rig.Manager, rig.Driver, 2))
                    {
                        bool fired = new LightCaptureGate(rig.Manager, 0).TryTrigger("failed-capture", new[] { Request("camera", 60) },
                            () => { blocked.Start("blocker"); throw new InvalidOperationException("camera callback"); }, out _);
                        Require(!fired, "contended callback exception must propagate");
                    }
                    LightSceneOperation scan = rig.Manager.TryOpenScene("scan", new[] { Request("camera", 0) });
                    using (scan.Lease)
                        Require(scan.Status == LightSceneStatus.ChannelConflict && scan.Message.Contains("active capture"),
                            "deferred cleanup must leave the other capture reservation intact");
                }
                finally
                {
                    resume.Set();
                    Require(second.Wait(TimeSpan.FromSeconds(10)) && second.Result, "second capture completed");
                }
                using (Open(rig.Manager, "scan", Request("camera", 0))) { }
                Require(rig.Driver.Level(1) == 60 && rig.Manager.CloseCamera("camera") && rig.Driver.Level(1) == null,
                    "both capture holds were dropped exactly once");
                rig.Driver.Expect("open:1:60", "open:1:0", "open:1:60", "close:1");
            }
        }

        private static void CheckPartialCleanup(bool addedHold)
        {
            using (var rig = new Rig(Map("first", "a", 1), Map("foreign", "b", 1), Map("third", "c", 3), Map("blocker", "c", 4)))
            {
                // If channel 1 started with an extra holder, keep the old lease's
                // AddedHold path in play. The remaining base is explicitly retired.
                if (addedHold) OpenPersistent(rig.Manager, "base", Request("first", 60));
                LightSceneLease old = Open(rig.Manager, "old", Request("first", 60), Request("third", 60));
                using (var blocked = new BlockedRead(rig.Manager, rig.SecondDriver, 4))
                {
                    blocked.Start("blocker");
                    old.Dispose();
                    if (addedHold) Require(rig.Manager.CloseCamera("first"), "retire original base after partial release");
                    Require(rig.Driver.Level(1) == null, "channel 1 completed while channel 3 was blocked");
                    using (Open(rig.Manager, addedHold ? "new-foreign" : "old", Request(addedHold ? "foreign" : "first", 72)))
                    {
                        blocked.Release();
                        // Observe automatic cleanup first, then exercise a redundant Dispose
                        // without masking either failure in the baseline run.
                        bool autoClosed = rig.SecondDriver.Level(3) == null;
                        old.Dispose();
                        Require(autoClosed && rig.Driver.Level(1) == 72 && rig.SecondDriver.Level(3) == null,
                            "autoClosed=" + autoClosed + ", surviving level=" + rig.Driver.Level(1) + ", I/O=" + rig.Driver.Trace);
                        rig.SecondDriver.Expect("open:3:60", "close:3");
                    }
                }
                rig.Driver.Expect("open:1:60", "close:1", "open:1:72", "close:1");
            }
        }

        private static void QueuedCleanupIgnoresReplacementGeneration()
        {
            using (var rig = new Rig(Map("first", "a", 1), Map("third", "c", 3), Map("replacement", "c", 3), Map("blocker", "c", 4)))
            {
                OpenPersistent(rig.Manager, "base", Request("third", 60));
                LightSceneLease retired = Open(rig.Manager, "old", Request("first", 60), Request("third", 60));
                Require(rig.Manager.CloseCamera("third") && rig.Manager.CloseCamera("third"), "close both prior holds");
                using (Open(rig.Manager, "replacement", Request("replacement", 75)))
                using (var blocked = new BlockedRead(rig.Manager, rig.SecondDriver, 4))
                {
                    blocked.Start("blocker");
                    retired.Dispose();
                    Require(rig.Driver.Level(1) == null, "the unblocked channel closes");
                    blocked.Release();
                    Require(rig.SecondDriver.Level(3) == 75, "deferred AddedHold cannot close a replacement generation");
                    rig.SecondDriver.Expect("open:3:60", "close:3", "open:3:75");
                }
            }
        }

        private static void CleanupIgnoresExplicitlyConsumedHold()
        {
            using (var rig = new Rig(Map("camera", "a", 1)))
            using (Open(rig.Manager, "base", Request("camera", 60)))
            {
                LightSceneLease retired = Open(rig.Manager, "retired", Request("camera", 60));
                Require(rig.Manager.CloseCamera("camera"), "manual close consumes the extra hold");
                using (Open(rig.Manager, "live", Request("camera", 60)))
                {
                    retired.Dispose();
                    rig.Driver.Expect("open:1:60");
                }
                Require(rig.Driver.Level(1) == 60, "retired lease did not consume the later holder or base");
            }
        }

        private static void DeferredWriteFailureStaysUnknown()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("foreign", "b", 1), Map("blocker", "b", 2)))
            {
                rig.Driver.FailClose(1);
                using (var blocked = new BlockedRead(rig.Manager, rig.Driver, 2))
                {
                    LightSceneStatus status;
                    bool fired = new LightCaptureGate(rig.Manager, 0).TryTrigger("failed", new[] { Request("camera", 60) },
                        () => { blocked.Start("blocker"); throw new InvalidOperationException("camera callback"); }, out status);
                    Require(!fired && status == LightSceneStatus.OperationFailed, "callback fails while port is locked");
                }
                LightSceneOperation failure = rig.Manager.LastCleanupFailure;
                Require(failure != null && failure.Status == LightSceneStatus.OperationFailed
                    && failure.Message.Contains("channel 1") && rig.Driver.Level(1) == 60, "failed close is observable and light remains on");
                Require(rig.Manager.TryOpenScene("foreign", new[] { Request("foreign", 60) }).Status == LightSceneStatus.ChannelConflict,
                    "failed cleanup preserves unknown ownership");
                rig.Driver.Expect("open:1:60", "close:1!");
                using (Open(rig.Manager, "recovery", Request("camera", 60)))
                    rig.Driver.Expect("open:1:60", "close:1!", "open:1:60");
            }
        }

        private static void ShutdownOwnsContendedPortCleanup()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("blocker", "b", 2)))
            {
                LightSceneLease old = Open(rig.Manager, "base", Request("camera", 60));
                using (var blocked = new BlockedRead(rig.Manager, rig.Driver, 2))
                {
                    blocked.Start("blocker");
                    old.Dispose();
                    rig.Manager.Shutdown();
                    Require(rig.Driver.CloseCount == 0, "shutdown must not close a port inside another driver's command");
                    Require(!rig.Manager.TryOpenScene("new", new[] { Request("camera", 60) }).Succeeded,
                        "shutdown rejects new commands before retirement completes");
                }
                old.Dispose();
                rig.Manager.Shutdown();
                Require(rig.Driver.CloseCount == 1 && rig.Driver.CallsAfterClose == 0,
                    "port is retired once on unlock with no later driver commands");
                rig.Driver.Expect("open:1:60", "close:1");
            }
        }

        private static void CancelledScanRestoresPersistentBrightness()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("foreign", "b", 1)))
            {
                OpenPersistent(rig.Manager, "prelight", Request("camera", 64));
                LightSceneLease scan = Open(rig.Manager, "barcode", Request("camera", 0));
                try
                {
                    using (scan)
                    {
                        Require(rig.Driver.Level(1) == 0, "idle persistent light may be borrowed for barcode");
                        throw new OperationCanceledException("simulated reader cancellation");
                    }
                }
                catch (OperationCanceledException) { }
                scan.Dispose();
                Require(rig.Driver.Level(1) == 64, "cancellation restores the prior brightness, without closing");
                Require(!rig.Manager.OpenLegacy("camera", 40), "prelight scene ownership was restored rather than reset to legacy");
                using (var foreign = rig.Manager.TryOpenScene("prelight", new[] { Request("foreign", 64) }).Lease)
                    Require(foreign == null, "same scene name does not transfer camera ownership");
                rig.Driver.Expect("open:1:64", "open:1:0", "open:1:64");
                Require(rig.Manager.CloseCamera("camera") && rig.Driver.Level(1) == null, "only explicit owner cleanup closes the prelight");
            }
        }

        private static void FailedScanRestorePreservesUnknownOwner()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("foreign", "b", 1)))
            {
                OpenPersistent(rig.Manager, "prelight", Request("camera", 64));
                LightSceneLease scan = Open(rig.Manager, "barcode", Request("camera", 0));
                rig.Driver.FailOpen(1, 64, appliesValue: false);
                scan.Dispose();
                scan.Dispose();
                Require(rig.Driver.Level(1) == 0 && rig.Manager.LastCleanupFailure?.Message.Contains("Restore command") == true,
                    "restore write failure is observable, with neither a blind replay nor a close");
                Require(rig.Manager.TryOpenScene("foreign", new[] { Request("foreign", 0) }).Status == LightSceneStatus.ChannelConflict,
                    "the uncertain physical channel remains assigned to its camera");
                rig.Driver.Expect("open:1:64", "open:1:0", "open:1:64!");
                using (Open(rig.Manager, "owner-recovery", Request("camera", 64)))
                    rig.Driver.Expect("open:1:64", "open:1:0", "open:1:64!", "open:1:64");
            }
        }

        private static void ContendedScanCancellationRestoresOnUnlock()
        {
            using (var rig = new Rig(Map("camera", "a", 1), Map("blocker", "b", 2)))
            {
                OpenPersistent(rig.Manager, "prelight", Request("camera", 64));
                LightSceneLease scan = Open(rig.Manager, "barcode", Request("camera", 0));
                using (var blocked = new BlockedRead(rig.Manager, rig.Driver, 2))
                {
                    blocked.Start("blocker");
                    scan.Dispose();
                    Require(rig.Driver.Level(1) == 0, "contended restore is deferred, not run concurrently on port");
                }
                Require(rig.Driver.Level(1) == 64, "restore happens on port unlock without a second Dispose");
                scan.Dispose();
                rig.Driver.Expect("open:1:64", "open:1:0", "open:1:64");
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
            internal readonly FakePort SecondDriver = new FakePort();
            internal readonly LightSceneManager Manager;

            internal Rig(params LightChannelMapping[] mappings)
            {
                int factoryCalls = 0;
                bool secondPort = mappings.Any(m => m.ControllerName == "c");
                Manager = new LightSceneManager(def => { factoryCalls++; return def.Name == "c" ? SecondDriver : Driver; }, 100);
                var failures = Manager.Initialize(new[]
                {
                    new LightControllerDefinition { Name = "a", Address = "FAKE-PORT" },
                    new LightControllerDefinition { Name = "b", Address = " fake-port ", Protocol = LightControllerProtocol.Jiali },
                    secondPort ? new LightControllerDefinition { Name = "c", Address = "SECOND-PORT" } : null
                }, mappings, false);
                Require(failures.Count == 0 && factoryCalls == (secondPort ? 2 : 1) && Driver.OpenCount == 1,
                    "both aliases must share exactly one fake port");
            }

            public void Dispose() { Manager.Shutdown(); }
        }

        private sealed class BlockedRead : IDisposable
        {
            private readonly ManualResetEventSlim _entered = new ManualResetEventSlim(false);
            private readonly ManualResetEventSlim _release = new ManualResetEventSlim(false);
            private readonly LightSceneManager _manager;
            private readonly FakePort _port;
            private Task _read;

            internal BlockedRead(LightSceneManager manager, FakePort port, int channel)
            {
                _manager = manager;
                _port = port;
                _port.OnRead = actual => { if (actual == channel) { _entered.Set(); Wait(_release, "blocked read release"); } };
            }

            internal void Start(string camera)
            {
                _read = Task.Run(() => _manager.ReadCamera(camera));
                Wait(_entered, "read holds physical port");
            }

            internal void Release()
            {
                _release.Set();
                if (_read != null) Require(_read.Wait(TimeSpan.FromSeconds(10)), "blocked read completed");
            }

            public void Dispose()
            {
                Release();
                _port.OnRead = null;
                _entered.Dispose();
                _release.Dispose();
            }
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
            internal int CloseCount;
            internal int CallsAfterClose;
            internal Action<int> OnRead;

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
            public void Close() { CloseCount++; }
            public bool ReadChannel(int channel, ref double lightValue)
            {
                CheckConnected();
                OnRead?.Invoke(channel);
                return false;
            }

            public bool OpenChannel(int channel, int lightValue)
            {
                CheckConnected();
                string call = OpenCall(channel, lightValue);
                bool failed = _failedOpens.TryGetValue(call, out bool appliesValue);
                if (failed) _failedOpens.Remove(call);
                if (!failed || appliesValue) _levels[channel] = lightValue;
                _calls.Add(call + (failed ? "!" : ""));
                return !failed;
            }

            public bool CloseChannel(int channel)
            {
                CheckConnected();
                bool failed = _failedCloses.Remove(channel);
                if (!failed) _levels.Remove(channel);
                _calls.Add("close:" + channel + (failed ? "!" : ""));
                return !failed;
            }

            private static string OpenCall(int channel, int value) { return "open:" + channel + ":" + value; }

            private void CheckConnected()
            {
                if (CloseCount != 0)
                {
                    CallsAfterClose++;
                    throw new InvalidOperationException("driver call after physical close");
                }
            }
        }
    }
}
