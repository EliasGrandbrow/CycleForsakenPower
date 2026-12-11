using System.Linq;
using BepInEx;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class WheelInput
    {
        private readonly ModConfig _modConfig;
        private readonly Controller _controller;

        internal WheelInput(ModConfig modConfig, Controller controller)
        {
            _modConfig = modConfig;
            _controller = controller;
        }

        internal void Update()
        {
            var player = Player.m_localPlayer;
            if (!_modConfig.UsesWheelKey || !player || !ZNet.instance || !ObjectDB.instance)
            {
                return;
            }

            var shortcut = _modConfig.WheelKey.Value;
            if (
                shortcut.MainKey != KeyCode.None
                && UnityInput.Current.GetKeyDown(shortcut.MainKey)
                && shortcut.Modifiers.All(modifier => UnityInput.Current.GetKey(modifier))
            )
            {
                _controller.Toggle();
            }
        }
    }
}
