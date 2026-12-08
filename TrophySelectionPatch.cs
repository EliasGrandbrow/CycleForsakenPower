using HarmonyLib;

namespace CycleForsakenPower
{
    // Record only a completed selection from a trophy stand, never from our cycle.
    [HarmonyPatch(typeof(ItemStand), "DelayedPowerActivation")]
    internal static class TrophySelectionPatch
    {
        private static void Postfix(ItemStand __instance)
        {
            Player player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !__instance.m_guardianPower || !__instance.HaveAttachment())
            {
                return;
            }

            string powerId = __instance.m_guardianPower.name;
            if (player.GetGuardianPowerName() != powerId || !PowerCycle.ContainsPower(powerId))
            {
                return;
            }

            PowerCycle.RememberPower(player, powerId);
        }
    }
}
