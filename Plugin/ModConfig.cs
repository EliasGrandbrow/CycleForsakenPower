using BepInEx.Configuration;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> CycleKey { get; }

        internal ConfigEntry<float> PowerHoldSeconds { get; }

        internal ConfigEntry<IconPack> IconPack { get; }

        internal ModConfig(ConfigFile config)
        {
            PowerHoldSeconds = config.Bind(
                "Controls",
                "PowerHoldSeconds",
                0.5f,
                new ConfigDescription(
                    "Hold the game's power activation key or controller combination to open the wheel. A shorter press activates the current power on release.",
                    new AcceptableValueRange<float>(0.2f, 2f)
                )
            );
            IconPack = config.Bind(
                "Appearance",
                "IconPack",
                ForsakenPowerWheel.IconPack.Rendered,
                "Boss trophy artwork: Rendered uses game-model captures; Original uses native trophy icons without enlargement. Applies when the wheel is next opened."
            );
            CycleKey = config.Bind(
                "Controls",
                "CycleKey",
                new KeyboardShortcut(KeyCode.F8),
                "Open or close the wheel of powers selected at sacrificial stones in the current world."
            );
        }
    }
}
