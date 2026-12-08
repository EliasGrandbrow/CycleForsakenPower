using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "Update")]
    internal static class UpdatePatch
    {
        private static void Postfix(RadialBase __instance)
        {
            Plugin.Runtime?.Controller.AfterRadialUpdate(__instance);
        }
    }
}
