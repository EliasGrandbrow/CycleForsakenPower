using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "get_InRadialBlockingPlaceMode")]
    internal static class PlaceModePatch
    {
        private static bool Prefix(RadialBase __instance, ref bool __result)
        {
            var controller = Plugin.Runtime?.Controller;
            if (controller == null || (!controller.IsOpeningFor(__instance) && !controller.Owns(__instance)))
            {
                return true;
            }

            __result = false;
            return false;
        }
    }
}
