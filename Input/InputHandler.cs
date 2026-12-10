using System.Linq;
using BepInEx;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ForsakenPowerWheel
{
    internal sealed class InputHandler
    {
        private readonly ModConfig _modConfig;
        private readonly Controller _controller;

        internal InputHandler(ModConfig modConfig, Controller controller)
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

        internal static bool IsInputBlocked()
        {
            return (Chat.instance && Chat.instance.HasFocus()) || Console.IsVisible() || Menu.IsVisible() || IsTypingInInputField();
        }

        private static bool IsTypingInInputField()
        {
            var eventSystem = EventSystem.current;
            if (!eventSystem || !eventSystem.currentSelectedGameObject)
            {
                return false;
            }

            var selectedObject = eventSystem.currentSelectedGameObject;
            var tmpInputField = selectedObject.GetComponentInParent<TMP_InputField>();
            if (tmpInputField && tmpInputField.isFocused)
            {
                return true;
            }

            var inputField = selectedObject.GetComponentInParent<InputField>();
            return inputField && inputField.isFocused;
        }
    }
}
