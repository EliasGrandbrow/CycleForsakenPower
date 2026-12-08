using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "UpdateSegmentInfo")]
    internal static class PowerWheelSegmentPatch
    {
        private static void Postfix(RadialBase __instance)
        {
            if (Plugin.Runtime?.PowerWheelController.Owns(__instance) != true)
            {
                return;
            }

            // Native wheels round angles to integers; seven equal sectors require the exact fraction.
            var segmentDegrees = 360f / PowerCatalog.Powers.Count;
            PowerWheelAccess.SegmentSize(__instance) = segmentDegrees;
            PowerWheelAccess.CursorThreshold(__instance) = segmentDegrees * RadialData.SO.CursorSensitivity;
            PowerWheelAccess.LayerFadeThreshold(__instance) =
                (PowerWheelAccess.LayerShowCount(__instance) - 1 + PowerWheelAccess.LayerFadeCount(__instance)) * 2 * segmentDegrees;
        }
    }
}
