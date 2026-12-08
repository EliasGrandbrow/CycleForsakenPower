using BepInEx.Configuration;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> CycleKey { get; }

        internal ConfigEntry<IconPack> IconPack { get; }
        internal ConfigEntry<float> WheelScale { get; }
        internal ConfigEntry<float> CenterIconScale { get; }

        internal ModConfig(ConfigFile config)
        {
            CenterIconScale = config.Bind(
                "Appearance",
                "CenterIconScale",
                1f,
                new ConfigDescription(
                    "Center artwork size multiplier, independent of wheel geometry and sector icons. 1 preserves its normal size. Values above 1 also enlarge Original icons.",
                    new AcceptableValueRange<float>(0.5f, 3f)
                )
            );
            WheelScale = config.Bind(
                "Appearance",
                "WheelScale",
                1f,
                new ConfigDescription(
                    "Wheel geometry scale; icon screen sizes stay unchanged. 1 is the original wheel size. Applies on next opening.",
                    new AcceptableValueRange<float>(0.25f, 1.5f)
                )
            );
            IconPack = config.Bind(
                "Appearance",
                "IconPack",
                CycleForsakenPower.IconPack.Rendered,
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
