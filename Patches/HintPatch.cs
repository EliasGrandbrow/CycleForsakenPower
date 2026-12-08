using HarmonyLib;
using Valheim.UI;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(KeyHintsRadial), nameof(KeyHintsRadial.UpdateRadialHints))]
    internal static class HintPatch
    {
        private static void Postfix(KeyHintsRadial __instance, RadialBase radial)
        {
            var controller = Plugin.Runtime?.Controller;
            if (controller?.IsDisplaying(radial) == true)
            {
                controller.HideHints(__instance);
            }
        }
    }
}
