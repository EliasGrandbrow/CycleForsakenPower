using BepInEx.Configuration;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class ModConfig
    {
        internal ConfigEntry<KeyboardShortcut> WheelKey { get; }

        internal ConfigEntry<WheelOpenMode> OpenMode { get; }

        internal bool UsesPowerHold => OpenMode.Value == WheelOpenMode.HoldPower || OpenMode.Value == WheelOpenMode.Both;

        internal bool UsesWheelKey => OpenMode.Value == WheelOpenMode.SeparateKey || OpenMode.Value == WheelOpenMode.Both;

        internal ConfigEntry<float> PowerHoldSeconds { get; }

        internal ConfigEntry<IconPack> IconPack { get; }

        internal ModConfig(ConfigFile config)
        {
            OpenMode = config.Bind(
                "Controls",
                "OpenMode",
                WheelOpenMode.HoldPower,
                "How to open the wheel: HoldPower holds the game's power input; SeparateKey uses WheelKey and keeps native power activation immediate; Both enables both methods."
            );
            PowerHoldSeconds = config.Bind(
                "Controls",
                "PowerHoldSeconds",
                0.33f,
                new ConfigDescription(
                    "Hold duration in seconds for HoldPower and Both. A shorter press activates the current power on release. Ignored in SeparateKey mode.",
                    new AcceptableValueRange<float>(0.1f, 2f)
                )
            );
            IconPack = config.Bind(
                "Appearance",
                "IconPack",
                ForsakenPowerWheel.IconPack.Rendered,
                "Boss trophy artwork: Rendered uses game-model captures; Original uses native trophy icons without enlargement. Applies when the wheel is next opened."
            );
            WheelKey = config.Bind(
                "Controls",
                "WheelKey",
                new KeyboardShortcut(KeyCode.F8),
                "Open or close the wheel in SeparateKey and Both modes. Ignored in HoldPower mode. An empty shortcut disables this input."
            );
        }
    }
}
