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

        private void Awake()
        {
            _harmony = new Harmony(PluginId);
            _harmony.PatchAll(typeof(Plugin).Assembly);
            _modConfig = new ModConfig(Config);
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
            var player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !ObjectDB.instance)
            {
                return;
            }

            if (_modConfig.CycleKey.Value.IsDown() && !IsInterfaceOpen())
            {
                PowerCycle.CyclePower(player);
            }
        }

        private static bool IsInterfaceOpen()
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
            _harmony?.UnpatchSelf();
        }
    }
}
