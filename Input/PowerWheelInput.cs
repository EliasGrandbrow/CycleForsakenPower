using System.Linq;
using BepInEx;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CycleForsakenPower
{
    internal sealed class PowerWheelInput
    {
        private readonly ModConfig _modConfig;
        private readonly PowerWheelController _powerWheelController;

        internal PowerWheelInput(ModConfig modConfig, PowerWheelController powerWheelController)
        {
            _modConfig = modConfig;
            _powerWheelController = powerWheelController;
        }

        internal void Update()
        {
            var player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !ObjectDB.instance)
            {
                return;
            }

            var shortcut = _modConfig.CycleKey.Value;
            if (
                shortcut.MainKey != KeyCode.None
                && UnityInput.Current.GetKeyDown(shortcut.MainKey)
                && shortcut.Modifiers.All(modifier => UnityInput.Current.GetKey(modifier))
            )
            {
                _powerWheelController.Toggle();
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
