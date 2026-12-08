using BepInEx.Configuration;
using UnityEngine;

namespace CycleForsakenPower
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> CycleKey { get; }

        internal ModConfig(ConfigFile config)
        {
            CycleKey = config.Bind(
                "Controls",
                "CycleKey",
                new KeyboardShortcut(KeyCode.F8),
                "Open or close the wheel of powers selected at sacrificial stones in the current world."
            );
        }
    }
}
