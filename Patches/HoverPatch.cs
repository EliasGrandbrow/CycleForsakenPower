using HarmonyLib;
using Valheim.UI;

namespace ForsakenPowerWheel
{
    [HarmonyPatch(typeof(RadialBase), "get_UseHoverSelect")]
    internal static class HoverPatch
    {
        private static bool Prefix(RadialBase __instance, ref bool __result)
        {
            if (Plugin.Runtime?.Controller.Owns(__instance) != true)
            {
                return true;
            }

            __result = false;
            return false;
        }
    }
}
