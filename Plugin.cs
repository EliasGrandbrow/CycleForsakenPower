using System;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CycleForsakenPower
{
    [BepInPlugin(PluginId, "Cycle Forsaken Power", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginId = "zortnag.cycleforsakenpower";

        private ModConfig _modConfig;
        private Harmony _harmony;

        internal static PowerWheelController PowerWheelController { get; private set; }

        private void Awake()
        {
            _modConfig = new ModConfig(Config);
            PowerWheelController = new PowerWheelController(this, IsInputBlocked, message => Logger.LogError(message));
            _harmony = new Harmony(PluginId);
            _harmony.PatchAll(typeof(Plugin).Assembly);
            _ = new Terminal.ConsoleCommand("cycleforsakenpower", "reload - reload settings from disk", ReloadSettings);
        }

        private void ReloadSettings(Terminal.ConsoleEventArgs args)
        {
            if (args.Args.Length != 2 || !string.Equals(args.Args[1], "reload", StringComparison.OrdinalIgnoreCase))
            {
                args.Context.AddString("Usage: cycleforsakenpower reload");
                return;
            }

            try
            {
                Config.Reload();
                args.Context.AddString("Cycle Forsaken Power settings reloaded.");
            }
            catch (Exception exception)
            {
                Logger.LogError("Could not reload settings. " + exception);
                args.Context.AddString("Could not reload settings. See the BepInEx log.");
            }
        }

        private void Update()
        {
            PowerWheelController.Update();
            var player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !ObjectDB.instance)
            {
                return;
            }

            if (_modConfig.CycleKey.Value.IsDown())
            {
                PowerWheelController.Toggle();
            }
        }

        private static bool IsInputBlocked()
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

        private void OnDestroy()
        {
            PowerWheelController?.Dispose();
            PowerWheelController = null;
            _harmony?.UnpatchSelf();
        }
    }
}
