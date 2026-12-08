using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "get_InRadialBlockingPlaceMode")]
    internal static class PowerWheelPlaceModePatch
    {
        private static bool Prefix(RadialBase __instance, ref bool __result)
        {
            var powerWheelController = Plugin.Runtime?.PowerWheelController;
            if (powerWheelController == null || (!powerWheelController.IsOpeningFor(__instance) && !powerWheelController.Owns(__instance)))
            {
                return true;
            }

            __result = false;
            return false;
        }
    }
}
