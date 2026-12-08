using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "SetElementsPerLayer")]
    internal static class PowerWheelLayoutPatch
    {
        private static bool Prefix(RadialBase __instance)
        {
            if (Plugin.Runtime?.PowerWheelController.Owns(__instance) != true)
            {
                return true;
            }

            PowerWheelAccess.MaxElements(__instance) = PowerCatalog.Powers.Count;
            PowerWheelAccess.UpdateSegmentInfo.Invoke(__instance, null);
            return false;
        }
    }
}
