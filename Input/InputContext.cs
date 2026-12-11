using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ForsakenPowerWheel
{
    internal static class InputContext
    {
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
