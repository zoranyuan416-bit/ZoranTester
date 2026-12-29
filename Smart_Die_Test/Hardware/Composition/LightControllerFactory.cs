namespace Smart_Die_Test.Hardware.Composition
{
    internal static class LightControllerFactory
    {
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
    }
}
