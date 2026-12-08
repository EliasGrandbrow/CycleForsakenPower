using HarmonyLib;
using Valheim.UI;

namespace CycleForsakenPower
{
    [HarmonyPatch(typeof(RadialBase), "Update")]
    internal static class PowerWheelUpdatePatch
    {
        private static void Postfix(RadialBase __instance)
        {
            Plugin.Runtime?.PowerWheelController.AfterRadialUpdate(__instance);
        }
    }
}
