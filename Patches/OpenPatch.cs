using HarmonyLib;
using Valheim.UI;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(OpenRadialConfig), nameof(OpenRadialConfig.InitRadialConfig))]
    internal static class OpenPatch
    {
        private static bool Prefix(RadialBase radial)
        {
            return Plugin.Runtime?.Controller.InitializeFromNativeOpen(radial) != true;
        }
    }
}
