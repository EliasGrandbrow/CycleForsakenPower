using BepInEx.Configuration;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> CycleKey { get; }

        internal ConfigEntry<IconPack> IconPack { get; }
        internal ConfigEntry<float> WheelScale { get; }

        internal ModConfig(ConfigFile config)
        {
            WheelScale = config.Bind(
                "Appearance",
                "WheelScale",
                1f,
                new ConfigDescription(
                    "Uniform wheel scale, including icons, sectors and center. 1 is the original size. Applies on next opening.",
                    new AcceptableValueRange<float>(0.25f, 1.5f)
                )
            );
            IconPack = config.Bind(
                "Appearance",
                "IconPack",
                CycleForsakenPower.IconPack.Rendered,
                "Boss trophy artwork: Rendered uses game-model captures; Generated uses illustrated trophies; Original uses native trophy icons without enlargement. Applies when the wheel is next opened."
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
