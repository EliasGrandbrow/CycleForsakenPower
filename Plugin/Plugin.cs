using System;
using BepInEx;
using HarmonyLib;

namespace CycleForsakenPower
{
    [BepInPlugin(PluginId, "Forsaken Power Wheel", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginId = "zortnag.cycleforsakenpower";

        private Harmony _harmony;

        internal static PowerWheelRuntime Runtime { get; private set; }

        private void Awake()
        {
            try
            {
                var modConfig = new ModConfig(Config);
                Runtime = new PowerWheelRuntime(this, modConfig, Logger);
                _harmony = new Harmony(PluginId);
                _harmony.PatchAll(typeof(Plugin).Assembly);
                _ = new Terminal.ConsoleCommand("forsakenpowerwheel", "reload - reload settings from disk", ReloadSettings);
                _ = new Terminal.ConsoleCommand("cycleforsakenpower", "reload - reload settings from disk (legacy alias)", ReloadSettings);
                Logger.LogInfo("Forsaken Power Wheel loaded.");
            }
            catch (Exception exception)
            {
                Logger.LogError("Forsaken Power Wheel could not initialize; shutting down the plugin. " + exception);
                Cleanup();
            }
        }

        private void ReloadSettings(Terminal.ConsoleEventArgs args)
        {
            if (args.Args.Length != 2 || !string.Equals(args.Args[1], "reload", StringComparison.OrdinalIgnoreCase))
            {
                args.Context.AddString("Usage: forsakenpowerwheel reload");
                return;
            }

            if (!enabled || Runtime == null)
            {
                args.Context.AddString("Forsaken Power Wheel is not active.");
                return;
            }

            try
            {
                Config.Reload();
                args.Context.AddString("Forsaken Power Wheel settings reloaded.");
            }
            catch (Exception exception)
            {
                Logger.LogError("Could not reload settings. " + exception);
                args.Context.AddString("Could not reload settings. See the BepInEx log.");
            }
        }

        private void Update()
        {
            try
            {
                Runtime?.Update();
            }
            catch (Exception exception)
            {
                Logger.LogError(exception);
            }
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        private void Cleanup()
        {
            var powerWheelRuntime = Runtime;
            Runtime = null;
            enabled = false;
            try
            {
                powerWheelRuntime?.Dispose();
            }
            catch (Exception exception)
            {
                Logger.LogError(exception);
            }
            try
            {
                _harmony?.UnpatchSelf();
            }
            catch (Exception exception)
            {
                Logger.LogError(exception);
            }
            finally
            {
                _harmony = null;
            }
        }
    }
}
