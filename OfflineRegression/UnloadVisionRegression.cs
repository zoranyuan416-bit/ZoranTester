using System;
using System.Threading;
using System.Threading.Tasks;
using Smart_Die_Test.Hardware.Composition;

namespace LightSceneOfflineRegression
{
    internal static class UnloadVisionRegression
    {
        internal static int RunAll()
        {
            Action[] cases = { AutoTimeoutRejectsManualLateReply, ManualCancelRejectsAutoLateReply, ConcurrentModesAndOnlyOwnerConsumes,
                CleanReplyAndConfirmedNotSentAllowRetry, UnknownSendAndDisconnectRequireIsolation, DuplicateQuarantinesBeforeConsumption,
                PostCaptureDrainsOwnReply, MissingPostReplyDoesNotBlockOrReleaseNextLocate, MalformedOrCombinedFrameFailsClosed,
                DryRunDoesNotBypassPhysicalChannel, ExclusivePreparationRejectsLateReply, FailedPreparationNeverSends, DownTimeoutDoesNotLeakOrBlockUnloadChannel,
                RetiredPeerCannotPoisonIdleReplacement, RetiredPeerCannotPoisonPreparingReplacement,
                ReplacementDuringPreparationDoesNotSend, ReplacementWithUnconsumedReplyStaysIsolated,
                ReplacementAtWireBoundaryIsConservative, ReplacementDoesNotClearUnknownSend };
            int failed = 0;
            foreach (Action test in cases)
            {
                try { test(); Console.WriteLine("PASS " + test.Method.Name); }
                catch (Exception e) { failed++; Console.WriteLine("FAIL " + test.Method.Name + ": " + e.Message); }
            }
            Console.WriteLine("Unload vision: {0} passed, {1} failed", cases.Length - failed, failed);
            return failed == 0 ? 0 : 1;
        }

        private sealed class Link
        {
            internal object Peer = new object();
            internal readonly UnloadVisionGate Gate;
            internal long Now;
            internal int Sends;
            internal Link() { Gate = new UnloadVisionGate(() => Now); Gate.Connected(Peer); }
            internal object Replace()
            {
                object old = Peer;
                Peer = new object();
                Check(ReferenceEquals(Gate.Connected(Peer), old), "registration retires the old generation");
                return old;
            }
            internal UnloadVisionStart Start(UnloadVisionKind kind, string operation, string immediateReply = null, bool dryRun = false,
                Func<bool> prepare = null, string target = null)
            {
                return Gate.Begin(kind, operation, 100, (peer, arm) =>
                {
                    if (!arm()) return UnloadVisionSend.NotSent;
                    Check(ReferenceEquals(peer, Peer), "send on the pinned generation");
                    Sends++;
                    if (immediateReply != null) Gate.Receive(peer, immediateReply);
                    return UnloadVisionSend.Sent;
                }, dryRun, prepare, target);
            }
            internal void Reply(string frame = "CYES,1_2_3") { Gate.Receive(Peer, frame); }
        }

        private static void AutoTimeoutRejectsManualLateReply()
        {
            var link = new Link();
            using (var automatic = link.Start(UnloadVisionKind.Locate, "auto:fishbone").Request)
            {
                link.Now = 100;
                Check(automatic.Status == UnloadVisionStatus.TimedOut, "expired automatic request");
                Check(link.Start(UnloadVisionKind.Locate, "manual:waffle").Status == UnloadVisionStatus.Quarantined, "manual cannot start");
                link.Reply();
                link.Reply("CNO");
                Check(!automatic.TryTakeResult(out _) && link.Start(UnloadVisionKind.Retry, "manual retry").Request == null && link.Sends == 1,
                    "late success and failure do not release or restore the channel");
            }
        }

        private static void ManualCancelRejectsAutoLateReply()
        {
            var link = new Link();
            var manual = link.Start(UnloadVisionKind.Locate, "manual:waffle").Request;
            manual.Dispose();
            link.Reply();
            Check(manual.Status == UnloadVisionStatus.Cancelled && !manual.TryTakeResult(out _)
                && link.Start(UnloadVisionKind.Locate, "auto:NG waffle").Status == UnloadVisionStatus.Quarantined && link.Sends == 1,
                "cancelled manual request cannot release automatic motion");
        }

        private static void ConcurrentModesAndOnlyOwnerConsumes()
        {
            var link = new Link();
            using (var inSend = new ManualResetEventSlim())
            using (var release = new ManualResetEventSlim())
            {
                var automatic = Task.Run(() => link.Gate.Begin(UnloadVisionKind.Locate, "auto", 100, (peer, arm) =>
                {
                    Check(ReferenceEquals(peer, link.Peer) && arm(), "bind original peer");
                    inSend.Set();
                    Check(release.Wait(5000), "release send");
                    return UnloadVisionSend.Sent;
                }));
                try
                {
                    Check(inSend.Wait(5000), "first sender reached wire boundary");
                    Check(link.Start(UnloadVisionKind.Locate, "manual").Status == UnloadVisionStatus.Busy, "exclusive during send");
                    link.Gate.Receive(new object(), "CYES,99_99_99");
                    Check(link.Gate.Receive(link.Peer, "PRERUN"), "PRERUN not a terminal result");
                    link.Reply();
                    Check(link.Start(UnloadVisionKind.Retry, "manual").Status == UnloadVisionStatus.Busy, "still exclusive on fast reply before send returns");
                }
                finally { release.Set(); Check(automatic.Wait(5000), "automatic send finished"); }
                using (var request = automatic.Result.Request)
                {
                    Check(request.Status == UnloadVisionStatus.Ready && link.Start(UnloadVisionKind.Locate, "manual").Status == UnloadVisionStatus.Busy,
                        "even a ready result belongs to its request until consumed");
                    Check(request.TryTakeResult(out var result) && result.Success && result.X == 1 && result.Y == 2 && result.Angle == 3
                        && !request.TryTakeResult(out _), "only the matching socket's result, consumed once");
                }
            }
        }

        private static void CleanReplyAndConfirmedNotSentAllowRetry()
        {
            var link = new Link();
            Check(link.Gate.Begin(UnloadVisionKind.Locate, "light failure", 100, (_, arm) => UnloadVisionSend.NotSent).Status == UnloadVisionStatus.NotSent,
                "proven no-send does not contaminate the channel");
            using (var first = link.Start(UnloadVisionKind.Locate, "fishbone", "CNO").Request)
                Check(first.TryTakeResult(out var no) && !no.Success && first.Status == UnloadVisionStatus.Rejected, "confirmed CNO is consumable");
            using (var retry = link.Start(UnloadVisionKind.Retry, "retry", "CYES,4_5_6", target: "Waffle_Pack").Request)
                Check(retry.TryTakeResult(out var yes) && yes.Success && yes.X == 4 && yes.LocalId == retry.LocalId
                    && yes.LocalId != Guid.Empty && yes.Operation == "retry" && yes.Target == "Waffle_Pack" && yes.Kind == UnloadVisionKind.Retry,
                    "clean terminal allows retry and binds fresh offsets to local metadata");
        }

        private static void UnknownSendAndDisconnectRequireIsolation()
        {
            var link = new Link();
            Check(link.Gate.Begin(UnloadVisionKind.Locate, "partial send", 100, (_, arm) =>
            {
                arm();
                link.Reply(); // Receipt does not establish a successful send under ambiguous framing.
                throw new InvalidOperationException("send exception");
            }).Status == UnloadVisionStatus.SendUnknown, "failed send attempt distinct from NotSent");
            Check(link.Start(UnloadVisionKind.Retry, "reopen").Status == UnloadVisionStatus.Quarantined, "no retry after unknown send");

            link = new Link();
            using (var pending = link.Start(UnloadVisionKind.Locate, "disconnect").Request)
            {
                link.Gate.Disconnected(new object());
                Check(pending.Status == UnloadVisionStatus.Pending, "different socket disconnect does not cancel active request");
                link.Gate.Disconnected(link.Peer);
                link.Gate.Receive(new object(), "CYES,7_8_9");
                Check(pending.Status == UnloadVisionStatus.Quarantined && !pending.TryTakeResult(out _)
                    && link.Start(UnloadVisionKind.Locate, "new connection").Status == UnloadVisionStatus.Quarantined,
                    "reconnect and a new-socket result cannot recover an uncertain request");
            }
        }

        private static void DuplicateQuarantinesBeforeConsumption()
        {
            var link = new Link();
            using (var request = link.Start(UnloadVisionKind.Locate, "duplicate", "CYES,1_2_3").Request)
            {
                link.Reply();
                Check(request.Status == UnloadVisionStatus.Quarantined && !request.TryTakeResult(out _), "duplicate cannot release motion");
            }
            link = new Link();
            using (var request = link.Start(UnloadVisionKind.Locate, "consumed", "CYES,1_2_3").Request)
                Check(request.TryTakeResult(out _), "consume clean reply first");
            link.Reply();
            Check(link.Start(UnloadVisionKind.Locate, "idle duplicate").Status == UnloadVisionStatus.Quarantined, "idle duplicate cannot seed the next request");
        }

        private static void PostCaptureDrainsOwnReply()
        {
            var link = new Link();
            var post = link.Start(UnloadVisionKind.PostCapture, "post-place");
            Check(post.Status == UnloadVisionStatus.Pending && post.Request == null, "fire-and-return without giving a result handle");
            Check(link.Start(UnloadVisionKind.Locate, "early locate").Status == UnloadVisionStatus.Busy, "cannot overlap the unconsumed post response");
            link.Reply("CYES,90_91_92");
            using (var next = link.Start(UnloadVisionKind.Locate, "next locate").Request)
            {
                Check(next.Status == UnloadVisionStatus.Pending && !next.TryTakeResult(out _), "post result discarded permanently");
                link.Reply("CYES,9_8_7");
                Check(next.TryTakeResult(out var result) && result.X == 9, "only new position accepted");
            }
        }

        private static void MissingPostReplyDoesNotBlockOrReleaseNextLocate()
        {
            var link = new Link();
            Check(link.Start(UnloadVisionKind.PostCapture, "post-no-response").Status == UnloadVisionStatus.Pending, "post returns immediately");
            link.Now = 101;
            link.Reply();
            Check(link.Start(UnloadVisionKind.Locate, "next").Status == UnloadVisionStatus.Quarantined && link.Sends == 1,
                "late post reply cannot release a new locate");
        }

        private static void MalformedOrCombinedFrameFailsClosed()
        {
            foreach (string frame in new[] { "CYES,1_2", "CYES,1_2_3\r\nCNO", "CYES,NaN_0_0", "CNO\r\nCYES,1_2_3" })
            {
                var link = new Link();
                var start = link.Start(UnloadVisionKind.Locate, "malformed", frame);
                Check(start.Status == UnloadVisionStatus.Quarantined && start.Request == null, "bad framing or non-finite position cannot authorize motion");
            }
        }

        private static void DryRunDoesNotBypassPhysicalChannel()
        {
            var link = new Link();
            using (var actual = link.Start(UnloadVisionKind.Locate, "live").Request)
            {
                Check(link.Start(UnloadVisionKind.Locate, "dry", dryRun: true).Status == UnloadVisionStatus.Busy && link.Sends == 1,
                    "dry run cannot bypass the active channel");
                link.Reply();
                Check(actual.TryTakeResult(out _), "consume actual result");
            }
            using (var dry = link.Start(UnloadVisionKind.Locate, "dry", dryRun: true).Request)
                Check(dry.TryTakeResult(out var result) && result.Success && result.X == 0 && link.Sends == 1,
                    "idle dry run yields owned synthetic result without sending");
        }

        private static void ExclusivePreparationRejectsLateReply()
        {
            var link = new Link();
            using (var ready = new ManualResetEventSlim())
            using (var resume = new ManualResetEventSlim())
            {
                var work = Task.Run(() => link.Start(UnloadVisionKind.Locate, "manual fixture Z", prepare: () =>
                {
                    ready.Set();
                    return resume.Wait(5000);
                }));
                try
                {
                    Check(ready.Wait(5000), "manual prepare commenced");
                    int secondPrepared = 0;
                    Check(link.Start(UnloadVisionKind.Locate, "auto", prepare: () => { secondPrepared++; return true; }).Status
                        == UnloadVisionStatus.Busy && secondPrepared == 0, "busy call cannot touch its prepare motion or light");
                    link.Reply(); // Receiver must run without waiting for prepare.
                }
                finally { resume.Set(); Check(work.Wait(5000), "prepare completes"); }
                Check(work.Result.Status == UnloadVisionStatus.Quarantined && work.Result.Request == null && link.Sends == 0,
                    "unsolicited late result during prepare never authorizes motion or a new trigger");
            }
        }

        private static void FailedPreparationNeverSends()
        {
            var link = new Link();
            Check(link.Start(UnloadVisionKind.Locate, "bad light", prepare: () => false).Status == UnloadVisionStatus.NotSent,
                "false prepare is confirmed not sent");
            Check(link.Start(UnloadVisionKind.Locate, "stop", prepare: () => throw new OperationCanceledException()).Status == UnloadVisionStatus.NotSent
                && link.Sends == 0, "prepare exception is confirmed not sent");
            using (var next = link.Start(UnloadVisionKind.Locate, "retry", "CNO,0_0_0").Request)
                Check(next != null && next.TryTakeResult(out var result) && !result.Success && link.Sends == 1, "clean channel supports normal retry");
        }

        private static void DownTimeoutDoesNotLeakOrBlockUnloadChannel()
        {
            var down = new Link();
            var unload = new Link();
            using (var automatic = down.Start(UnloadVisionKind.Locate, "auto-down", target: "DownCamera").Request)
            using (var manualUnload = unload.Start(UnloadVisionKind.Locate, "manual-unload", target: "Waffle_Pack").Request)
            {
                down.Now = 101;
                Check(down.Start(UnloadVisionKind.Locate, "manual-down").Status == UnloadVisionStatus.Quarantined, "manual takeover denied on uncertain down channel");
                down.Reply("CYES,99_98_97");
                Check(automatic.Status == UnloadVisionStatus.TimedOut && !automatic.TryTakeResult(out _)
                    && !manualUnload.TryTakeResult(out _), "late down offsets authorize neither consumer");
                unload.Reply("CYES,7_8_9");
                Check(manualUnload.TryTakeResult(out var result) && result.Success && result.X == 7 && result.Angle == 9
                    && down.Sends == 1 && unload.Sends == 1, "physically separate unload still completes with only its own offsets");
            }
        }

        private static void RetiredPeerCannotPoisonIdleReplacement()
        {
            var link = new Link();
            var retired = link.Replace();
            link.Gate.Receive(retired, "CYES,99_98_97");
            Check(!link.Gate.Receive(retired, "PRERUN"), "old peer cannot publish PRERUN either");
            link.Gate.Disconnected(retired);
            var start = link.Start(UnloadVisionKind.Locate, "B", "CYES,4_5_6");
            using (var request = start.Request)
                Check(request != null && request.TryTakeResult(out var result) && result.X == 4 && link.Sends == 1,
                    "A data and EOF must not poison idle B: " + start.Status);
        }

        private static void RetiredPeerCannotPoisonPreparingReplacement()
        {
            var link = new Link();
            var retired = link.Replace();
            var start = link.Start(UnloadVisionKind.Locate, "B", "CYES,4_5_6", prepare: () =>
            {
                link.Gate.Receive(retired, "CNO");
                link.Gate.Disconnected(retired);
                return true;
            });
            using (var request = start.Request)
                Check(request != null && request.TryTakeResult(out var result) && result.X == 4 && link.Sends == 1,
                    "A data and EOF must not poison preparing B: " + start.Status);
        }

        private static void ReplacementDuringPreparationDoesNotSend()
        {
            var link = new Link();
            int replacementPreparations = 0;
            UnloadVisionStatus replacementStatus = UnloadVisionStatus.Pending;
            var start = link.Start(UnloadVisionKind.Locate, "A", prepare: () =>
            {
                var retired = link.Replace();
                replacementStatus = link.Start(UnloadVisionKind.Locate, "premature B", prepare: () => { replacementPreparations++; return true; }).Status;
                link.Gate.Receive(retired, "CYES,99_98_97");
                return true;
            });
            Check(replacementStatus == UnloadVisionStatus.Busy && replacementPreparations == 0,
                "replacement cannot overlap the original preparation");
            using (start.Request)
                Check(start.Status == UnloadVisionStatus.NotSent && link.Sends == 0,
                    "preparation belongs to A, never send that request on B: " + start.Status + ", sends=" + link.Sends);
            using (var next = link.Start(UnloadVisionKind.Locate, "B", "CYES,4_5_6").Request)
                Check(next != null && next.TryTakeResult(out var result) && result.X == 4, "B can prepare and send a fresh request");
        }

        private static void ReplacementWithUnconsumedReplyStaysIsolated()
        {
            var link = new Link();
            var independent = new Link();
            using (var request = link.Start(UnloadVisionKind.Locate, "A", "CYES,99_98_97").Request)
            {
                var retired = link.Replace();
                var state = request.Status;
                var start = link.Start(UnloadVisionKind.Locate, "B");
                link.Gate.Receive(retired, "CNO");
                link.Gate.Disconnected(retired);
                Check(state == UnloadVisionStatus.Quarantined && start.Status == UnloadVisionStatus.Quarantined
                    && !request.TryTakeResult(out _) && link.Sends == 1,
                    "switch must immediately isolate unconsumed A, not hand it to B: " + state + "/" + start.Status);
            }
            using (var request = independent.Start(UnloadVisionKind.Locate, "other channel", "CYES,4_5_6").Request)
                Check(request != null && request.TryTakeResult(out var result) && result.X == 4, "independent physical channel remains usable");
        }

        private static void ReplacementAtWireBoundaryIsConservative()
        {
            var link = new Link();
            bool pinned = false, armed = false;
            var start = link.Gate.Begin(UnloadVisionKind.Locate, "before send", 100, (peer, arm) =>
            {
                var retired = link.Replace();
                pinned = ReferenceEquals(peer, retired);
                armed = arm();
                return armed ? UnloadVisionSend.Sent : UnloadVisionSend.NotSent;
            });
            Check(pinned && !armed && start.Status == UnloadVisionStatus.NotSent && link.Gate.IsolationReason == null,
                "the pinned retired socket cannot start sending; safe to start fresh after a pre-send switch");

            start = link.Gate.Begin(UnloadVisionKind.Locate, "during send", 100, (peer, arm) =>
            {
                armed = arm();
                var retired = link.Replace();
                pinned = ReferenceEquals(peer, retired);
                link.Gate.Receive(retired, "CYES,99_98_97");
                link.Gate.Disconnected(retired);
                return UnloadVisionSend.Sent;
            });
            Check(pinned && armed && start.Status == UnloadVisionStatus.Quarantined && start.Request == null
                && link.Start(UnloadVisionKind.Locate, "next B").Status == UnloadVisionStatus.Quarantined && link.Sends == 0,
                "after arming, a switch is ambiguous even if send later returns success");
        }

        private static void ReplacementDoesNotClearUnknownSend()
        {
            var link = new Link();
            var start = link.Gate.Begin(UnloadVisionKind.Locate, "unknown", 100, (_, arm) =>
                arm() ? UnloadVisionSend.Unknown : UnloadVisionSend.NotSent);
            string reason = link.Gate.IsolationReason;
            var retired = link.Replace();
            link.Gate.Receive(retired, "CNO");
            link.Gate.Disconnected(retired);
            Check(start.Status == UnloadVisionStatus.SendUnknown && reason != null && reason == link.Gate.IsolationReason
                && link.Start(UnloadVisionKind.Locate, "replacement").Status == UnloadVisionStatus.Quarantined && link.Sends == 0,
                "new socket does not clear an earlier unknown send");
        }

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
