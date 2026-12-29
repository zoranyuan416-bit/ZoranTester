namespace Smart_Die_Test.Hardware.Composition
{
    internal static class LightControllerFactory
    {
        internal static ILightControllerConnection CreateManaged(LightControllerProtocol protocol)
        {
            switch (protocol)
            {
                case LightControllerProtocol.Mvotem:
                    return new MvotemConnection(new cLightController());
                case LightControllerProtocol.CoolLens:
                    return new CoolLensConnection(new CoolLensLight());
                default:
                    // Preserve the old fallback semantics for JIALI and any
                    // unknown value loaded from an older configuration.
                    return new JialiConnection(new JIALILightControl());
            }
        }

        internal static bool TryCreateMvotem(eLightType type, out cLightController controller)
        {
            if (type == eLightType.Mvotem)
            {
                controller = new cLightController();
                return true;
            }

            controller = null;
            return false;
        }

        internal static bool TryCreateCoolLens(eLightType type, out CoolLensLight controller)
        {
            if (type == eLightType.CoolLens)
            {
                controller = new CoolLensLight();
                return true;
            }

            controller = null;
            return false;
        }

        internal static JIALILightControl CreateFallback()
        {
            return new JIALILightControl();
        }

        private sealed class MvotemConnection : ILightControllerConnection
        {
            private readonly cLightController _controller;

            internal MvotemConnection(cLightController controller)
            {
                _controller = controller;
            }

            public ILightController ChannelController { get { return _controller; } }

            public bool Open(string address)
            {
                return _controller.Initial(address);
            }

            public void Close()
            {
                _controller.CloseLightPort();
            }
        }

        private sealed class CoolLensConnection : ILightControllerConnection
        {
            private readonly CoolLensLight _controller;

            internal CoolLensConnection(CoolLensLight controller)
            {
                _controller = controller;
            }

            public ILightController ChannelController { get { return _controller; } }

            public bool Open(string address)
            {
                return _controller.OpenLightPort(address);
            }

            public void Close()
            {
                _controller.CloseLightPort();
            }
        }

        private sealed class JialiConnection : ILightControllerConnection
        {
            private readonly JIALILightControl _controller;

            internal JialiConnection(JIALILightControl controller)
            {
                _controller = controller;
            }

            public ILightController ChannelController { get { return _controller; } }

            public bool Open(string address)
            {
                return _controller.OpenLightPort(address);
            }

            public void Close()
            {
                _controller.CloseLightPort();
            }
        }
    }
}
