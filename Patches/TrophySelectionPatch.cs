using HarmonyLib;

namespace ForsakenPowerWheel
{
    // Record only a completed selection from a trophy stand, never from our cycle.
    [HarmonyPatch(typeof(ItemStand), "DelayedPowerActivation")]
    internal static class TrophySelectionPatch
    {
        private static void Postfix(ItemStand __instance)
        {
            var player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !__instance.m_guardianPower || !__instance.HaveAttachment())
            {
                return;
            }

            var powerId = __instance.m_guardianPower.name;
            if (player.GetGuardianPowerName() != powerId || !PowerCatalog.ContainsPower(powerId))
            {
                return;
            }

            PowerCatalog.RememberPower(player, powerId);
            Plugin.Runtime?.Controller.RefreshUnlockedPowers();
        }
    }
}
