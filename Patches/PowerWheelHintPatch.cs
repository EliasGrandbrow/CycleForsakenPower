using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(KeyHintsRadial), nameof(KeyHintsRadial.UpdateRadialHints))]
    internal static class PowerWheelHintPatch
    {
        private static void Postfix(KeyHintsRadial __instance, RadialBase radial)
        {
            var powerWheelController = Plugin.Runtime?.PowerWheelController;
            if (powerWheelController?.IsDisplaying(radial) == true)
            {
                powerWheelController.HideHints(__instance);
            }
        }
    }
}
