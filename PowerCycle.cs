using System;
using System.Collections.Generic;
using System.Linq;

namespace CycleForsakenPower
{
    internal static class PowerCycle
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

        internal static bool ContainsPower(string powerId)
        {
            return _powers.Any(power => power.Id == powerId);
        }

        internal static void RememberPower(Player player, string powerId)
        {
            HashSet<string> discovered = GetDiscoveredPowers(player);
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

        internal static void CyclePower(Player player)
        {
            HashSet<string> discovered = GetDiscoveredPowers(player);
            PowerDefinition[] available = _powers
                .Where(power => discovered.Contains(power.Id) && ObjectDB.instance.GetStatusEffect(power.Id.GetStableHashCode()) != null)
                .ToArray();
            if (available.Length == 0)
            {
                return;
            }

            string current = player.GetGuardianPowerName();
            int currentIndex = Array.FindIndex(available, power => power.Id == current);
            string next = available[(currentIndex + 1) % available.Length].Id;
            if (next == current)
            {
                return;
            }

            player.SetGuardianPower(next);
        }

        private sealed class PowerDefinition
        {
            public string Id { get; }

            public PowerDefinition(string id)
            {
                Id = id;
            }
        }
    }
}
