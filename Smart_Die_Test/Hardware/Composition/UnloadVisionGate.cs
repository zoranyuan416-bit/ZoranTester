using System;
using System.Diagnostics;
using System.Globalization;

namespace Smart_Die_Test.Hardware.Composition
{
    public enum UnloadVisionKind { Locate, Retry, PostCapture }
    public enum UnloadVisionStatus { Pending, Ready, Success, Rejected, Busy, NotSent, SendUnknown, TimedOut, Quarantined, Cancelled }
    internal enum UnloadVisionSend { NotSent, Sent, Unknown }

    public sealed class UnloadVisionResult
    {
        internal UnloadVisionResult(bool success, double x = 0, double y = 0, double angle = 0, UnloadVisionRequest request = null)
        {
            Success = success; X = x; Y = y; Angle = angle;
            if (request != null)
            {
                LocalId = request.LocalId; Operation = request.Operation; Target = request.Target; Kind = request.Kind;
            }
        }

        public bool Success { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Angle { get; private set; }
        public Guid LocalId { get; private set; }
        public string Operation { get; private set; }
        public string Target { get; private set; }
        public UnloadVisionKind Kind { get; private set; }
    }

    public sealed class UnloadVisionStart
    {
        internal UnloadVisionStart(UnloadVisionStatus status, UnloadVisionRequest request = null)
        {
            Status = status; Request = request;
        }

        public UnloadVisionStatus Status { get; private set; }
        public UnloadVisionRequest Request { get; private set; }
    }

    public sealed class UnloadVisionRequest : IDisposable
    {
        private readonly UnloadVisionGate _gate;
        internal readonly int TimeoutMilliseconds;
        internal readonly object Peer;
        internal bool WireStarted;
        internal long Deadline;
        internal bool Sent;
        internal UnloadVisionResult Result;
        internal UnloadVisionStatus State = UnloadVisionStatus.Pending;

        internal UnloadVisionRequest(UnloadVisionGate gate, UnloadVisionKind kind, string operation, int timeoutMilliseconds, string target, object peer)
        {
            _gate = gate; Kind = kind; Operation = operation; TimeoutMilliseconds = timeoutMilliseconds; Target = target;
            LocalId = Guid.NewGuid();
            Peer = peer;
        }

        public Guid LocalId { get; private set; }
        public UnloadVisionKind Kind { get; private set; }
        public string Operation { get; private set; }
        public string Target { get; private set; }
        public UnloadVisionStatus Status { get { return _gate.Status(this); } }
        public bool TryTakeResult(out UnloadVisionResult result) { return _gate.Take(this, out result); }
        public void Dispose() { _gate.Cancel(this); }
    }

    // One unnumbered request per physical camera reply channel, shared by modes.
    // A terminal reply is only attributable on the normal path (one terminal
    // per command, no unsolicited/replayed terminal frames across commands).
    // A local request object only controls application ownership, not wire ID.
    internal sealed class UnloadVisionGate
    {
        private readonly object _sync = new object();
        private readonly Func<long> _now;
        private UnloadVisionRequest _active;
        // A distinct socket instance is created per accept/connect, so its
        // reference is also the connection generation (not its endpoint).
        private object _peer;
        private string _isolationReason;

        internal UnloadVisionGate(Func<long> now = null)
        {
            var clock = Stopwatch.StartNew();
            _now = now ?? (() => clock.ElapsedMilliseconds);
        }

        internal string IsolationReason { get { lock (_sync) { Expire(); return _isolationReason; } } }

        internal object Connected(object peer)
        {
            if (peer == null) throw new ArgumentNullException("peer");
            lock (_sync)
            {
                if (ReferenceEquals(_peer, peer)) return null;
                Expire();
                object retired = _peer;
                _peer = peer;
                Retire(retired, "Vision peer replaced before completion");
                return retired;
            }
        }

        internal UnloadVisionStart Begin(UnloadVisionKind kind, string operation, int timeoutMilliseconds,
            Func<object, Func<bool>, UnloadVisionSend> send, bool dryRun = false, Func<bool> prepare = null, string target = null)
        {
            UnloadVisionRequest request;
            lock (_sync)
            {
                Expire();
                if (_isolationReason != null) return new UnloadVisionStart(UnloadVisionStatus.Quarantined);
                if (_active != null) return new UnloadVisionStart(UnloadVisionStatus.Busy);
                if (timeoutMilliseconds <= 0 || (!dryRun && _peer == null)) return new UnloadVisionStart(UnloadVisionStatus.NotSent);
                _active = request = new UnloadVisionRequest(this, kind, operation, timeoutMilliseconds, target, dryRun ? null : _peer);
            }

            // Hardware preparation is exclusive with other requests but
            // does not hold the receive lock or accept terminal replies.
            bool prepared;
            try { prepared = prepare == null || prepare(); }
            catch { prepared = false; }
            lock (_sync)
            {
                if (_active != request) return new UnloadVisionStart(request.State);
                if (!prepared || request.State == UnloadVisionStatus.NotSent)
                {
                    _active = null;
                    request.State = UnloadVisionStatus.NotSent;
                    return new UnloadVisionStart(request.State);
                }
                if (dryRun)
                {
                    request.Result = new UnloadVisionResult(true);
                    request.Sent = true; // Synthetic completion, no peer or physical send.
                    PublishReady(request);
                    return StartResult(request);
                }
            }

            UnloadVisionSend disposition;
            try { disposition = send(request.Peer, () => StartWire(request)); }
            catch { disposition = UnloadVisionSend.Unknown; }

            lock (_sync)
            {
                Expire();
                if (_active == request)
                {
                    if (disposition == UnloadVisionSend.Sent && request.WireStarted)
                    {
                        request.Sent = true;
                        PublishReady(request);
                    }
                    else if (!request.WireStarted)
                    {
                        request.State = UnloadVisionStatus.NotSent;
                        _active = null;
                    }
                    else
                    {
                        Isolate(UnloadVisionStatus.SendUnknown, "Send outcome unknown");
                    }
                }
                return StartResult(request);
            }
        }

        private static UnloadVisionStart StartResult(UnloadVisionRequest request)
        {
            return new UnloadVisionStart(request.State,
                request.Kind != UnloadVisionKind.PostCapture && (request.State == UnloadVisionStatus.Pending || request.State == UnloadVisionStatus.Ready)
                    ? request : null);
        }

        private bool StartWire(UnloadVisionRequest request)
        {
            lock (_sync)
            {
                if (_active != request || request.Peer == null || !ReferenceEquals(_peer, request.Peer)
                    || request.State != UnloadVisionStatus.Pending || request.WireStarted) return false;
                request.WireStarted = true;
                request.Deadline = _now() + request.TimeoutMilliseconds;
                return true;
            }
        }

        // Returns true only for the distinct, out-of-band PRERUN notification.
        internal bool Receive(object peer, string message)
        {
            if (peer == null || String.IsNullOrWhiteSpace(message)) return false;
            string frame = message.Trim();
            lock (_sync)
            {
                if (!ReferenceEquals(_peer, peer)) return false;
                Expire();
                if (_isolationReason != null) return false;
                if (String.Equals(frame, "PRERUN", StringComparison.OrdinalIgnoreCase)) return true;
                UnloadVisionResult result = Parse(frame);
                if (_active == null || !_active.WireStarted || _active.Result != null || result == null)
                {
                    Isolate(UnloadVisionStatus.Quarantined, result == null ? "Unrecognized or incomplete vision frame" : "Unexpected or duplicate terminal reply");
                    return false;
                }
                _active.Result = result;
                PublishReady(_active);
                return false;
            }
        }

        internal void Disconnected(object peer)
        {
            lock (_sync)
            {
                if (peer == null || !ReferenceEquals(_peer, peer)) return;
                Expire();
                _peer = null;
                Retire(peer, "Vision peer disconnected before completion");
            }
        }

        private void Retire(object peer, string reason)
        {
            if (peer == null || _active == null || !ReferenceEquals(_active.Peer, peer)) return;
            if (_active.WireStarted) Isolate(UnloadVisionStatus.Quarantined, reason);
            // No wire attempt: invalidate the request but do not let another
            // preparation start until the original caller unwinds.
            else _active.State = UnloadVisionStatus.NotSent;
        }

        private void PublishReady(UnloadVisionRequest request)
        {
            if (!request.Sent || request.Result == null) return;
            if (request.Kind == UnloadVisionKind.PostCapture)
            {
                // No waiter or positioning data for a post-place trigger.
                // Its terminal frame is drained here, not by the next request.
                request.State = UnloadVisionStatus.Success;
                _active = null;
            }
            else request.State = UnloadVisionStatus.Ready;
        }

        internal UnloadVisionStatus Status(UnloadVisionRequest request)
        {
            lock (_sync) { Expire(); return request.State; }
        }

        internal bool Take(UnloadVisionRequest request, out UnloadVisionResult result)
        {
            lock (_sync)
            {
                Expire();
                result = null;
                if (request.State != UnloadVisionStatus.Ready || _active != request) return false;
                var reply = request.Result;
                result = new UnloadVisionResult(reply.Success, reply.X, reply.Y, reply.Angle, request);
                request.Result = null;
                request.State = result.Success ? UnloadVisionStatus.Success : UnloadVisionStatus.Rejected;
                if (_active == request) _active = null;
                return true;
            }
        }

        internal void Cancel(UnloadVisionRequest request)
        {
            lock (_sync)
            {
                Expire();
                if (_active != request) return;
                if (request.WireStarted) Isolate(UnloadVisionStatus.Cancelled, "Vision request abandoned before result consumption");
                else
                {
                    _active = null;
                    request.Result = null;
                    request.State = UnloadVisionStatus.Cancelled;
                }
            }
        }

        private void Expire()
        {
            if (_active != null && _active.WireStarted && _now() >= _active.Deadline)
                Isolate(UnloadVisionStatus.TimedOut, "Vision response or consumption deadline expired");
        }

        private void Isolate(UnloadVisionStatus status, string reason)
        {
            if (_active != null)
            {
                if (!String.IsNullOrEmpty(_active.Operation)) reason += " (" + _active.Operation + ")";
                _active.Result = null;
                _active.State = status;
                _active = null;
            }
            if (_isolationReason == null) _isolationReason = reason;
        }

        private static UnloadVisionResult Parse(string frame)
        {
            if (frame == "CNO" || frame == "CNO,") return new UnloadVisionResult(false);
            bool success = frame.StartsWith("CYES,", StringComparison.Ordinal);
            if (!success && !frame.StartsWith("CNO,", StringComparison.Ordinal)) return null;
            string[] values = frame.Substring(success ? 5 : 4).Split('_');
            double x, y, angle;
            if (values.Length != 3 || !Number(values[0], out x) || !Number(values[1], out y) || !Number(values[2], out angle)) return null;
            return success ? new UnloadVisionResult(true, x, y, angle) : new UnloadVisionResult(false);
        }

        private static bool Number(string value, out double number)
        {
            return (Double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                || Double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out number))
                && !Double.IsNaN(number) && !Double.IsInfinity(number);
        }
    }
}
