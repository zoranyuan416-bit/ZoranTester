using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Smart_Die_Test.Hardware.Composition
{
    public enum LightControllerProtocol
    {
        Mvotem,
        CoolLens,
        Jiali
    }

    public sealed class LightControllerDefinition
    {
        public string Name { get; set; }
        public LightControllerProtocol Protocol { get; set; }
        public string Address { get; set; }
    }

    public sealed class LightChannelMapping
    {
        public string CameraName { get; set; }
        public string ControllerName { get; set; }
        public int Channel { get; set; }
    }

    public sealed class LightSceneRequest
    {
        public LightSceneRequest(string cameraName, int lightValue)
        {
            CameraName = cameraName;
            LightValue = lightValue;
        }

        public string CameraName { get; private set; }
        public int LightValue { get; private set; }
    }

    public enum LightSceneStatus
    {
        Success,
        Offline,
        MissingMapping,
        ControllerUnavailable,
        ChannelConflict,
        OperationFailed,
        Timeout,
        InvalidRequest
    }

    public sealed class LightSceneOperation
    {
        internal LightSceneOperation(LightSceneStatus status, string message, LightSceneLease lease)
        {
            Status = status;
            Message = message;
            Lease = lease;
        }

        public LightSceneStatus Status { get; private set; }
        public string Message { get; private set; }
        public LightSceneLease Lease { get; private set; }
        public bool Succeeded { get { return Status == LightSceneStatus.Success; } }
    }

    public sealed class LightReadResult
    {
        internal LightReadResult(LightSceneStatus status, double value, bool measured, string message)
        {
            Status = status;
            Value = value;
            IsMeasured = measured;
            Message = message;
        }

        public LightSceneStatus Status { get; private set; }
        public double Value { get; private set; }
        public bool IsMeasured { get; private set; }
        public string Message { get; private set; }
        public bool Succeeded { get { return Status == LightSceneStatus.Success && IsMeasured; } }
    }

    public sealed class LightControllerInitializationFailure
    {
        internal LightControllerInitializationFailure(string name, string address, string message)
        {
            Name = name;
            Address = address;
            Message = message;
        }

        public string Name { get; private set; }
        public string Address { get; private set; }
        public string Message { get; private set; }
    }

    /// <summary>
    /// Connection wrapper used by the scene manager.  A connection owns one
    /// physical serial port; channel operations remain on ILightController.
    /// </summary>
    public interface ILightControllerConnection
    {
        ILightController ChannelController { get; }
        bool Open(string address);
        void Close();
    }

    /// <summary>
    /// Owns controller connections and the logical channel state.  The legacy
    /// GlobalTool entry points use OpenLegacy/CloseCamera, while production
    /// scenes use TryOpenScene so that a partial scene is rolled back.
    /// </summary>
    public sealed class LightSceneManager
    {
        internal sealed class ChannelState
        {
            public bool Active;
            public bool Unknown;
            public int HoldCount;
            public int CaptureHolds;
            public int Value;
            public string Owner;
            public string OwnerCamera;
        }

        internal sealed class ControllerBinding
        {
            public readonly object Gate = new object();
            public readonly string Name;
            public readonly string Address;
            public readonly ILightControllerConnection Connection;
            public readonly Dictionary<int, ChannelState> Channels = new Dictionary<int, ChannelState>();
            public bool Connected;

            public ControllerBinding(string name, string address, ILightControllerConnection connection)
            {
                Name = name;
                Address = address;
                Connection = connection;
            }
        }

        private sealed class EndpointRequest
        {
            public ControllerBinding Binding;
            public string CameraName;
            public int Channel;
            public int Value;
        }

        internal sealed class OpenedChannel
        {
            public ControllerBinding Binding;
            public int Channel;
            public string Owner;
            public bool WasActive;
            public int PreviousValue;
            public string PreviousOwner;
            public string PreviousOwnerCamera;
            public bool AddedHold;
            public bool CaptureHold;
        }

        private readonly Func<LightControllerDefinition, ILightControllerConnection> _connectionFactory;
        private readonly Dictionary<string, ControllerBinding> _controllers = new Dictionary<string, ControllerBinding>(StringComparer.OrdinalIgnoreCase);
        private readonly List<LightChannelMapping> _mappings = new List<LightChannelMapping>();
        private readonly object _managerGate = new object();
        private int _operationTimeoutMilliseconds;
        private int _sceneSequence;
        private bool _offline;
        private bool _shuttingDown;
        private bool _shutdownPending;
        private int _activeCaptures;

        public LightSceneManager(Func<LightControllerDefinition, ILightControllerConnection> connectionFactory, int operationTimeoutMilliseconds = 500)
        {
            if (connectionFactory == null) throw new ArgumentNullException("connectionFactory");
            _connectionFactory = connectionFactory;
            _operationTimeoutMilliseconds = operationTimeoutMilliseconds < 1 ? 1 : operationTimeoutMilliseconds;
        }

        public bool IsOffline { get { return _offline; } }

        public IList<LightControllerInitializationFailure> Initialize(
            IEnumerable<LightControllerDefinition> definitions,
            IEnumerable<LightChannelMapping> mappings,
            bool offline)
        {
            var failures = new List<LightControllerInitializationFailure>();
            lock (_managerGate)
            {
                ShutdownLocked();
                _shuttingDown = false;
                _shutdownPending = false;
                _activeCaptures = 0;
                _offline = offline;
                if (mappings != null)
                    _mappings.AddRange(mappings.Where(x => x != null));

                if (_offline || definitions == null)
                    return failures;

                var physical = new Dictionary<string, ControllerBinding>(StringComparer.OrdinalIgnoreCase);
                foreach (LightControllerDefinition definition in definitions)
                {
                    if (definition == null || String.IsNullOrWhiteSpace(definition.Name))
                        continue;

                    string address = definition.Address == null ? String.Empty : definition.Address.Trim();
                    // The address identifies the physical serial connection;
                    // aliases must not open it again just because a stale
                    // configuration entry carries another protocol value.
                    string physicalKey = address.Length == 0
                        ? "missing:" + definition.Name
                        : address.ToUpperInvariant();
                    ControllerBinding binding;
                    bool firstPhysicalDefinition = !physical.TryGetValue(physicalKey, out binding);
                    if (firstPhysicalDefinition)
                    {
                        ILightControllerConnection connection = null;
                        try
                        {
                            connection = _connectionFactory(definition);
                            bool opened = connection != null && connection.ChannelController != null && connection.Open(address);
                            if (!opened)
                            {
                                try { if (connection != null) connection.Close(); } catch { }
                                failures.Add(new LightControllerInitializationFailure(definition.Name, address, "Controller connection failed"));
                                continue;
                            }
                        }
                        catch (Exception exception)
                        {
                            try { if (connection != null) connection.Close(); } catch { }
                            failures.Add(new LightControllerInitializationFailure(definition.Name, address, exception.Message));
                            continue;
                        }

                        binding = new ControllerBinding(definition.Name, address, connection);
                        binding.Connected = true;
                        physical.Add(physicalKey, binding);
                    }

                    // A repeated logical name keeps the first valid connection,
                    // preserving the old configuration's first-match behavior.
                    if (!_controllers.ContainsKey(definition.Name))
                        _controllers.Add(definition.Name, binding);
                }
            }
            return failures;
        }

        public IDictionary<string, ILightController> GetConnectedControllers()
        {
            var result = new Dictionary<string, ILightController>(StringComparer.OrdinalIgnoreCase);
            lock (_managerGate)
            {
                foreach (KeyValuePair<string, ControllerBinding> item in _controllers)
                {
                    if (item.Value.Connected && item.Value.Connection != null)
                        result[item.Key] = item.Value.Connection.ChannelController;
                }
            }
            return result;
        }

        public LightSceneOperation TryOpenScene(string sceneName, IEnumerable<LightSceneRequest> requests)
        {
            return TryOpenSceneCore(sceneName, requests, false);
        }

        internal LightSceneOperation TryOpenCaptureScene(string sceneName, IEnumerable<LightSceneRequest> requests)
        {
            return TryOpenSceneCore(sceneName, requests, true);
        }

        private LightSceneOperation TryOpenSceneCore(string sceneName, IEnumerable<LightSceneRequest> requests, bool reserveCapture)
        {
            if (_shuttingDown)
                return new LightSceneOperation(LightSceneStatus.OperationFailed, "Light control is shutting down", null);
            if (_offline)
                return new LightSceneOperation(LightSceneStatus.Offline, "Light control is offline", null);
            if (requests == null)
                return new LightSceneOperation(LightSceneStatus.InvalidRequest, "Scene requests are null", null);

            string owner = String.IsNullOrWhiteSpace(sceneName)
                ? "scene-" + Interlocked.Increment(ref _sceneSequence)
                : sceneName;
            List<EndpointRequest> endpoints;
            LightSceneOperation expansionFailure = ExpandRequests(requests, out endpoints);
            if (expansionFailure != null)
                return expansionFailure;

            var opened = new List<OpenedChannel>();
            foreach (EndpointRequest endpoint in endpoints)
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(endpoint.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered)
                    {
                        Rollback(opened);
                        return new LightSceneOperation(LightSceneStatus.Timeout, "Light controller operation timed out", null);
                    }

                    ChannelState existing;
                    if (endpoint.Binding.Channels.TryGetValue(endpoint.Channel, out existing) && existing.Active)
                    {
                        if (existing.Unknown)
                        {
                            if (!String.IsNullOrEmpty(existing.OwnerCamera)
                                && !String.Equals(existing.OwnerCamera, endpoint.CameraName, StringComparison.OrdinalIgnoreCase))
                            {
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.ChannelConflict, "Unknown channel belongs to another camera", null);
                            }
                            // Do not trust the cached value after a partial
                            // protocol write. Recovery must issue a fresh
                            // complete command and succeed before reuse.
                            if (!endpoint.Binding.Connection.ChannelController.OpenChannel(endpoint.Channel, endpoint.Value))
                            {
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.OperationFailed, "Light channel recovery failed", null);
                            }
                            existing.Unknown = false;
                            existing.Active = true;
                            existing.Value = endpoint.Value;
                            existing.Owner = owner;
                            existing.OwnerCamera = endpoint.CameraName;
                            existing.HoldCount = 1;
                            existing.CaptureHolds = reserveCapture ? 1 : 0;
                            opened.Add(new OpenedChannel { Binding = endpoint.Binding, Channel = endpoint.Channel, Owner = owner, WasActive = false, CaptureHold = reserveCapture });
                            continue;
                        }
                        // Multiple cameras/scenes may depend on the same
                        // already-stable value only when they name the same
                        // logical camera. A different camera cannot share a
                        // channel, even if it asks for the same value.
                        bool sameCamera = String.IsNullOrEmpty(existing.OwnerCamera)
                            || String.Equals(existing.OwnerCamera, endpoint.CameraName, StringComparison.OrdinalIgnoreCase);
                        if (!sameCamera)
                        {
                            Rollback(opened);
                            return new LightSceneOperation(LightSceneStatus.ChannelConflict, "Light channel is already owned", null);
                        }
                        if (existing.Value != endpoint.Value)
                        {
                            if (existing.CaptureHolds > 0)
                            {
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.ChannelConflict, "Light channel is in an active capture", null);
                            }
                            if (existing.HoldCount > 1)
                            {
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.ChannelConflict, "Light channel has multiple holders", null);
                            }
                            int previousValue = existing.Value;
                            string previousOwner = existing.Owner;
                            string previousOwnerCamera = existing.OwnerCamera;
                            if (reserveCapture) existing.CaptureHolds++;
                            bool updateSucceeded;
                            try
                            {
                                updateSucceeded = endpoint.Binding.Connection.ChannelController.OpenChannel(endpoint.Channel, endpoint.Value);
                            }
                            catch
                            {
                                if (reserveCapture && existing.CaptureHolds > 0) existing.CaptureHolds--;
                                existing.Unknown = true;
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.OperationFailed, "Open channel command threw", null);
                            }
                            if (!updateSucceeded)
                            {
                                if (reserveCapture && existing.CaptureHolds > 0) existing.CaptureHolds--;
                                existing.Unknown = true;
                                Rollback(opened);
                                return new LightSceneOperation(LightSceneStatus.OperationFailed, "Open channel command failed", null);
                            }
                            existing.Value = endpoint.Value;
                            existing.Owner = owner;
                            existing.OwnerCamera = endpoint.CameraName;
                            opened.Add(new OpenedChannel
                            {
                                Binding = endpoint.Binding,
                                Channel = endpoint.Channel,
                                Owner = owner,
                                WasActive = true,
                                PreviousValue = previousValue,
                                PreviousOwner = previousOwner,
                                PreviousOwnerCamera = previousOwnerCamera,
                                CaptureHold = reserveCapture
                            });
                        }
                        else
                        {
                            existing.HoldCount++;
                            if (reserveCapture) existing.CaptureHolds++;
                            opened.Add(new OpenedChannel
                            {
                                Binding = endpoint.Binding,
                                Channel = endpoint.Channel,
                                Owner = owner,
                                AddedHold = true,
                                CaptureHold = reserveCapture
                            });
                        }
                        continue;
                    }

                    bool commandSucceeded;
                    try
                    {
                        commandSucceeded = endpoint.Binding.Connection.ChannelController.OpenChannel(endpoint.Channel, endpoint.Value);
                    }
                    catch
                    {
                        endpoint.Binding.Channels[endpoint.Channel] = new ChannelState
                        {
                            Active = true,
                            Unknown = true,
                            Owner = owner,
                            OwnerCamera = endpoint.CameraName,
                            HoldCount = 1,
                            CaptureHolds = 0
                        };
                        Rollback(opened);
                        return new LightSceneOperation(LightSceneStatus.OperationFailed, "Open channel command threw", null);
                    }
                    if (!commandSucceeded)
                    {
                        endpoint.Binding.Channels[endpoint.Channel] = new ChannelState
                        {
                            Active = true,
                            Unknown = true,
                            Owner = owner,
                            OwnerCamera = endpoint.CameraName,
                            HoldCount = 1,
                            CaptureHolds = 0
                        };
                        Rollback(opened);
                        return new LightSceneOperation(LightSceneStatus.OperationFailed, "Open channel command failed", null);
                    }
                    endpoint.Binding.Channels[endpoint.Channel] = new ChannelState
                    {
                        Active = true,
                        Value = endpoint.Value,
                        Owner = owner,
                        OwnerCamera = endpoint.CameraName,
                        HoldCount = 1,
                        CaptureHolds = reserveCapture ? 1 : 0
                    };
                    opened.Add(new OpenedChannel { Binding = endpoint.Binding, Channel = endpoint.Channel, Owner = owner, WasActive = false, CaptureHold = reserveCapture });
                }
                catch (Exception exception)
                {
                    Rollback(opened);
                    return new LightSceneOperation(LightSceneStatus.OperationFailed, exception.Message, null);
                }
                finally
                {
                    if (entered) Monitor.Exit(endpoint.Binding.Gate);
                }
            }

            return new LightSceneOperation(LightSceneStatus.Success, "Light scene is ready", new LightSceneLease(this, opened));
        }

        public bool OpenLegacy(string cameraName, int lightValue)
        {
            if (_offline || _shuttingDown) return false;
            List<EndpointRequest> endpoints;
            LightSceneOperation expansionFailure = ExpandRequests(
                new[] { new LightSceneRequest(cameraName, lightValue) }, out endpoints);
            if (expansionFailure != null) return false;

            foreach (EndpointRequest endpoint in endpoints)
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(endpoint.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) return false;
                    ChannelState existing;
                    if (endpoint.Binding.Channels.TryGetValue(endpoint.Channel, out existing)
                        && existing.Active
                        && existing.Unknown)
                    {
                        if (existing.Owner != null)
                            return false;
                        if (!String.IsNullOrEmpty(existing.OwnerCamera)
                            && !String.Equals(existing.OwnerCamera, endpoint.CameraName, StringComparison.OrdinalIgnoreCase))
                            return false;
                        if (!endpoint.Binding.Connection.ChannelController.OpenChannel(endpoint.Channel, endpoint.Value))
                            return false;
                        existing.Unknown = false;
                        existing.Value = endpoint.Value;
                        existing.Owner = null;
                        existing.OwnerCamera = endpoint.CameraName;
                        continue;
                    }
                    if (endpoint.Binding.Channels.TryGetValue(endpoint.Channel, out existing)
                        && existing.Active
                        && existing.Owner != null)
                    {
                        if (!String.IsNullOrEmpty(existing.OwnerCamera)
                            && !String.Equals(existing.OwnerCamera, endpoint.CameraName, StringComparison.OrdinalIgnoreCase))
                            return false;
                        // A scene lease cannot be taken over by a legacy
                        // caller. Same-value reuse is harmless; a brightness
                        // change must first release the owning scene.
                        if (existing.Value == endpoint.Value)
                            continue;
                        return false;
                    }
                    if (endpoint.Binding.Channels.TryGetValue(endpoint.Channel, out existing)
                        && existing.Active && existing.CaptureHolds > 0)
                        return false;
                    if (endpoint.Binding.Channels.TryGetValue(endpoint.Channel, out existing)
                        && existing.Active
                        && !String.IsNullOrEmpty(existing.OwnerCamera)
                        && !String.Equals(existing.OwnerCamera, endpoint.CameraName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Manual compatibility calls may adjust their own
                        // camera, but cannot take over another camera's
                        // active channel.
                        return false;
                    }
                    // OpenLight is the deliberate manual/legacy override
                    // path. Scene-to-scene conflicts are still rejected by
                    // TryOpenScene, while this path retains direct control.
                    if (!endpoint.Binding.Connection.ChannelController.OpenChannel(endpoint.Channel, endpoint.Value))
                    {
                        endpoint.Binding.Channels[endpoint.Channel] = new ChannelState
                        {
                            Active = true,
                            Unknown = true,
                            OwnerCamera = endpoint.CameraName,
                            HoldCount = 0
                        };
                        return false;
                    }
                    endpoint.Binding.Channels[endpoint.Channel] = new ChannelState
                    {
                        Active = true,
                        Value = endpoint.Value,
                        Owner = null,
                        OwnerCamera = endpoint.CameraName,
                        HoldCount = 0
                    };
                }
                catch
                {
                    return false;
                }
                finally
                {
                    if (entered) Monitor.Exit(endpoint.Binding.Gate);
                }
            }
            return true;
        }

        public bool CloseCamera(string cameraName)
        {
            if (_offline) return false;
            List<LightChannelMapping> mappings = FindMappings(cameraName);
            if (mappings.Count == 0) return false;
            bool result = true;
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (LightChannelMapping mapping in mappings)
            {
                ControllerBinding binding;
                if (!_controllers.TryGetValue(mapping.ControllerName ?? String.Empty, out binding) || !binding.Connected)
                {
                    result = false;
                    continue;
                }
                string key = binding.Name + "\u001f" + mapping.Channel;
                if (!unique.Add(key)) continue;
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(binding.Gate, _operationTimeoutMilliseconds);
                    ChannelState state;
                    if (!entered || !binding.Channels.TryGetValue(mapping.Channel, out state))
                    {
                        result = false;
                        continue;
                    }
                    if (state.HoldCount > 1)
                    {
                        state.HoldCount--;
                        continue;
                    }
                    if (!binding.Connection.ChannelController.CloseChannel(mapping.Channel))
                    {
                        state.Unknown = true;
                        result = false;
                        continue;
                    }
                    binding.Channels.Remove(mapping.Channel);
                }
                catch
                {
                    result = false;
                }
                finally
                {
                    if (entered) Monitor.Exit(binding.Gate);
                }
            }
            return result;
        }

        public LightReadResult ReadCamera(string cameraName)
        {
            if (_offline)
                return new LightReadResult(LightSceneStatus.Offline, 0, false, "Light control is offline");
            List<LightChannelMapping> mappings = FindMappings(cameraName);
            if (mappings.Count == 0)
                return new LightReadResult(LightSceneStatus.MissingMapping, 0, false, "No camera light mapping");
            LightChannelMapping mapping = mappings[0];
            ControllerBinding binding;
            if (!_controllers.TryGetValue(mapping.ControllerName ?? String.Empty, out binding) || !binding.Connected)
                return new LightReadResult(LightSceneStatus.ControllerUnavailable, 0, false, "Controller is unavailable");
            bool entered = false;
            try
            {
                entered = Monitor.TryEnter(binding.Gate, _operationTimeoutMilliseconds);
                if (!entered)
                    return new LightReadResult(LightSceneStatus.Timeout, 0, false, "Light controller operation timed out");
                double value = 0;
                bool measured = binding.Connection.ChannelController.ReadChannel(mapping.Channel, ref value);
                if (!measured)
                    return new LightReadResult(LightSceneStatus.OperationFailed, 0, false, "Controller did not return a measured value");
                return new LightReadResult(LightSceneStatus.Success, value, true, "Measured value returned");
            }
            catch (Exception exception)
            {
                return new LightReadResult(LightSceneStatus.OperationFailed, 0, false, exception.Message);
            }
            finally
            {
                if (entered) Monitor.Exit(binding.Gate);
            }
        }

        public void Shutdown()
        {
            lock (_managerGate)
            {
                _shuttingDown = true;
                if (_activeCaptures > 0)
                {
                    _shutdownPending = true;
                    return;
                }
                ShutdownLocked();
            }
        }

        internal bool TryBeginCapture()
        {
            lock (_managerGate)
            {
                if (_shuttingDown || _offline) return false;
                _activeCaptures++;
                return true;
            }
        }

        internal void MarkCaptureActive(LightSceneLease lease)
        {
            if (lease == null) return;
            foreach (OpenedChannel opened in lease.OpenedChannels)
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(opened.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) continue;
                    ChannelState state;
                    if (opened.Binding.Channels.TryGetValue(opened.Channel, out state) && state.Active)
                        state.CaptureHolds++;
                }
                finally
                {
                    if (entered) Monitor.Exit(opened.Binding.Gate);
                }
            }
        }

        internal void ClearCaptureActive(LightSceneLease lease)
        {
            if (lease == null) return;
            foreach (OpenedChannel opened in lease.OpenedChannels)
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(opened.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) continue;
                    ChannelState state;
                    if (opened.Binding.Channels.TryGetValue(opened.Channel, out state) && state.CaptureHolds > 0)
                        state.CaptureHolds--;
                }
                finally
                {
                    if (entered) Monitor.Exit(opened.Binding.Gate);
                }
            }
        }

        internal void EndCapture()
        {
            lock (_managerGate)
            {
                if (_activeCaptures > 0) _activeCaptures--;
                if (_activeCaptures == 0 && _shutdownPending)
                {
                    _shutdownPending = false;
                    ShutdownLocked();
                }
            }
        }

        internal bool Release(LightSceneLease lease)
        {
            if (lease == null) return true;
            bool complete = true;
            foreach (OpenedChannel opened in lease.OpenedChannels)
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(opened.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) { complete = false; continue; }
                    ChannelState state;
                    if (!opened.Binding.Channels.TryGetValue(opened.Channel, out state) || !state.Active
                        || (!opened.AddedHold && state.Owner != opened.Owner))
                        continue;
                    if (!RestoreOpenedChannel(opened, state)) complete = false;
                }
                catch
                {
                    complete = false;
                }
                finally
                {
                    if (entered) Monitor.Exit(opened.Binding.Gate);
                }
            }
            return complete;
        }

        internal void PromotePersistent(LightSceneLease lease)
        {
            if (lease == null) return;
            foreach (OpenedChannel opened in lease.OpenedChannels)
            {
                if (!opened.AddedHold) continue;
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(opened.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) continue;
                    ChannelState state;
                    if (opened.Binding.Channels.TryGetValue(opened.Channel, out state) && state.Active && state.HoldCount > 1)
                        state.HoldCount--;
                }
                finally
                {
                    if (entered) Monitor.Exit(opened.Binding.Gate);
                }
            }
        }

        private LightSceneOperation ExpandRequests(IEnumerable<LightSceneRequest> requests, out List<EndpointRequest> endpoints)
        {
            endpoints = new List<EndpointRequest>();
            var byChannel = new Dictionary<string, EndpointRequest>(StringComparer.OrdinalIgnoreCase);
            foreach (LightSceneRequest request in requests)
            {
                if (request == null || String.IsNullOrWhiteSpace(request.CameraName))
                    return new LightSceneOperation(LightSceneStatus.InvalidRequest, "Scene camera name is empty", null);
                List<LightChannelMapping> mappings = FindMappings(request.CameraName);
                if (mappings.Count == 0)
                    return _offline
                        ? new LightSceneOperation(LightSceneStatus.Offline, "Light control is offline", null)
                        : new LightSceneOperation(LightSceneStatus.MissingMapping, "No camera light mapping", null);
                foreach (LightChannelMapping mapping in mappings)
                {
                    ControllerBinding binding;
                    if (!_controllers.TryGetValue(mapping.ControllerName ?? String.Empty, out binding) || !binding.Connected)
                        return new LightSceneOperation(LightSceneStatus.ControllerUnavailable, "Controller is unavailable", null);
                    string key = binding.Name + "\u001f" + mapping.Channel;
                    EndpointRequest endpoint;
                    if (byChannel.TryGetValue(key, out endpoint))
                    {
                        if (endpoint.Value != request.LightValue)
                            return new LightSceneOperation(LightSceneStatus.ChannelConflict, "A scene requests two values for one channel", null);
                        continue;
                    }
                    endpoint = new EndpointRequest
                    {
                        Binding = binding,
                        CameraName = request.CameraName,
                        Channel = mapping.Channel,
                        Value = request.LightValue
                    };
                    byChannel.Add(key, endpoint);
                    endpoints.Add(endpoint);
                }
            }
            return null;
        }

        private List<LightChannelMapping> FindMappings(string cameraName)
        {
            return _mappings.Where(x => x != null && String.Equals(x.CameraName, cameraName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void Rollback(IEnumerable<OpenedChannel> opened)
        {
            foreach (OpenedChannel channel in opened.Reverse().ToList())
            {
                bool entered = false;
                try
                {
                    entered = Monitor.TryEnter(channel.Binding.Gate, _operationTimeoutMilliseconds);
                    if (!entered) continue;
                    ChannelState state;
                    if (channel.Binding.Channels.TryGetValue(channel.Channel, out state) && state.Active
                        && (channel.AddedHold || state.Owner == channel.Owner))
                        RestoreOpenedChannel(channel, state);
                }
                catch
                {
                }
                finally
                {
                    if (entered) Monitor.Exit(channel.Binding.Gate);
                }
            }
        }

        private bool RestoreOpenedChannel(OpenedChannel opened, ChannelState state)
        {
            if (opened.CaptureHold && state.CaptureHolds > 0)
                state.CaptureHolds--;

            if (!opened.WasActive && state.HoldCount > 1)
            {
                state.HoldCount--;
                return true;
            }

            if (opened.AddedHold)
            {
                if (state.HoldCount > 1)
                {
                    state.HoldCount--;
                    return true;
                }
                if (opened.Binding.Connection.ChannelController.CloseChannel(opened.Channel))
                {
                    opened.Binding.Channels.Remove(opened.Channel);
                    return true;
                }
                else
                {
                    state.Unknown = true;
                    return false;
                }
            }

            if (opened.WasActive)
            {
                // A scene may have adjusted a channel that was already on;
                // rollback restores its prior brightness/owner instead of
                // turning off an unrelated persistent scene.
                if (opened.Binding.Connection.ChannelController.OpenChannel(opened.Channel, opened.PreviousValue))
                {
                    state.Value = opened.PreviousValue;
                    state.Owner = opened.PreviousOwner;
                    state.OwnerCamera = opened.PreviousOwnerCamera;
                    state.Unknown = false;
                }
                else
                {
                    state.Unknown = true;
                    return false;
                }
            }

            // Keep the state on a failed close; assuming it is off would
            // allow another scene to collide with a live channel.
            if (opened.Binding.Connection.ChannelController.CloseChannel(opened.Channel))
            {
                opened.Binding.Channels.Remove(opened.Channel);
                return true;
            }
            else
            {
                state.Unknown = true;
                return false;
            }
        }

        private void ShutdownLocked()
        {
            var closed = new HashSet<ILightControllerConnection>();
            foreach (ControllerBinding binding in _controllers.Values)
            {
                if (binding.Connection == null || !closed.Add(binding.Connection)) continue;
                foreach (KeyValuePair<int, ChannelState> channel in binding.Channels.ToList())
                {
                    if (!channel.Value.Active) continue;
                    try { binding.Connection.ChannelController.CloseChannel(channel.Key); } catch { }
                }
                binding.Channels.Clear();
                try { binding.Connection.Close(); } catch { }
                binding.Connected = false;
            }
            _controllers.Clear();
            _mappings.Clear();
        }
    }

    public sealed class LightSceneLease : IDisposable
    {
        private readonly LightSceneManager _manager;
        private bool _disposed;
        internal List<LightSceneManager.OpenedChannel> OpenedChannels { get; private set; }

        internal LightSceneLease(LightSceneManager manager, IEnumerable<LightSceneManager.OpenedChannel> opened)
        {
            _manager = manager;
            OpenedChannels = opened.ToList();
        }

        public void Dispose()
        {
            if (_disposed) return;
            if (_manager.Release(this))
                _disposed = true;
        }

        public void PromotePersistent()
        {
            if (_disposed) return;
            _disposed = true;
            _manager.PromotePersistent(this);
        }
    }
}
