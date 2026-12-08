using HarmonyLib;
using Valheim.UI;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(RadialBase), "SetElementsPerLayer")]
    internal static class LayoutPatch
    {
        private static bool Prefix(RadialBase __instance)
        {
            if (Plugin.Runtime?.Controller.Owns(__instance) != true)
            {
                return true;
            }

            RadialAccess.MaxElements(__instance) = PowerCatalog.Powers.Count;
            RadialAccess.UpdateSegmentInfo.Invoke(__instance, null);
            return false;
        }
    }
}
