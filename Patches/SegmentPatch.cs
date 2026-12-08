using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "UpdateSegmentInfo")]
    internal static class SegmentPatch
    {
        private static void Postfix(RadialBase __instance)
        {
            if (Plugin.Runtime?.Controller.Owns(__instance) != true)
            {
                return;
            }

            // Native wheels round angles to integers; seven equal sectors require the exact fraction.
            var segmentDegrees = 360f / PowerCatalog.Powers.Count;
            RadialAccess.SegmentSize(__instance) = segmentDegrees;
            RadialAccess.CursorThreshold(__instance) = segmentDegrees * RadialData.SO.CursorSensitivity;
            RadialAccess.LayerFadeThreshold(__instance) =
                (RadialAccess.LayerShowCount(__instance) - 1 + RadialAccess.LayerFadeCount(__instance)) * 2 * segmentDegrees;
        }
    }
}
