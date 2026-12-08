using BepInEx.Configuration;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> CycleKey { get; }

        internal ConfigEntry<IconPack> IconPack { get; }

        internal ModConfig(ConfigFile config)
        {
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
