using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "get_UseHoverSelect")]
    internal static class PowerWheelHoverPatch
    {
        private static bool Prefix(RadialBase __instance, ref bool __result)
        {
            if (Plugin.Runtime?.PowerWheelController.Owns(__instance) != true)
            {
                return true;
            }

            __result = false;
            return false;
        }
    }
}
