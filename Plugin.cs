using BepInEx;
using HarmonyLib;

namespace CycleForsakenPower
{
    [BepInPlugin(PluginId, "Cycle Forsaken Power", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginId = "zortnag.cycleforsakenpower";

        private ModConfig modConfig;
        private Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(PluginId);
            harmony.PatchAll(typeof(Plugin).Assembly);
            modConfig = new ModConfig(Config);

        }

        private void Update()
        {
            Player player = Player.m_localPlayer;
            if (!player || !ZNet.instance || !ObjectDB.instance)
                return;

            if (modConfig.CycleKey.Value.IsDown() && !IsInterfaceOpen())
                PowerCycle.CyclePower(player);
        }

        private static bool IsInterfaceOpen()
        {
            return (Chat.instance && Chat.instance.HasFocus()) ||
                Console.IsVisible() ||
                TextInput.IsVisible() ||
                Menu.IsVisible() ||
                InventoryGui.IsVisible() ||
                StoreGui.IsVisible() ||
                (TextViewer.instance && TextViewer.instance.IsVisible());
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
}






