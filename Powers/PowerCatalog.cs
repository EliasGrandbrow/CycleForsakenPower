using System;
using System.Collections.Generic;
using System.Linq;

namespace CycleForsakenPower
{
    internal static class PowerCatalog
    {
        // Power IDs are asset names, not C# enum members.
        // Keep progression order explicit rather than relying on enum numeric values.
        private static readonly PowerDefinition[] _powers =
        {
            new("GP_Eikthyr"),
            new("GP_TheElder"),
            new("GP_Bonemass"),
            new("GP_Moder"),
            new("GP_Yagluth"),
            new("GP_Queen"),
            new("GP_Fader"),
        };

        private const string _discoveryPrefix = Plugin.PluginId + ".selectedAtStone.v1.";

        internal static IReadOnlyList<PowerDefinition> Powers => _powers;

        internal static PowerDefinition GetPower(string powerId)
        {
            return _powers.FirstOrDefault(power => power.Id == powerId);
        }

        internal static bool IsUnlocked(Player player, string powerId)
        {
            return GetDiscoveredPowers(player).Contains(powerId);
        }

        internal static bool ContainsPower(string powerId)
        {
            return _powers.Any(power => power.Id == powerId);
        }

        internal static void RememberPower(Player player, string powerId)
        {
            var discovered = GetDiscoveredPowers(player);
            if (discovered.Add(powerId))
            {
                player.m_customData[DiscoveryKey] = string.Join(
                    ";",
                    _powers.Where(power => discovered.Contains(power.Id)).Select(power => power.Id)
                );
            }
        }

        private static string DiscoveryKey =>
            _discoveryPrefix + ZNet.instance.GetWorldUID().ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static HashSet<string> GetDiscoveredPowers(Player player)
        {
            string saved;
            return player.m_customData.TryGetValue(DiscoveryKey, out saved)
                ? new HashSet<string>(saved.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);
        }
    }
}
