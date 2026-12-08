using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(OpenRadialConfig), nameof(OpenRadialConfig.InitRadialConfig))]
    internal static class PowerWheelOpenPatch
    {
        private static bool Prefix(RadialBase radial)
        {
            return Plugin.Runtime?.PowerWheelController.InitializeFromNativeOpen(radial) != true;
        }
    }
}
