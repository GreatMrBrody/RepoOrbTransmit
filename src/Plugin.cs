using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace OrbTransmit.src
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(BetterCartsGuid, BetterCartsMinVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "OrbTransmit";
        public const string PluginName = "OrbTransmit";
        public const string PluginVersion = "1.0.0";
        /// <summary>BetterCarts provides the MOBILE GRAVE. Hard dependency: without it BepInEx does not load this mod.</summary>
        public const string BetterCartsGuid = "BetterCarts";
        /// <summary>First version with the MOBILE GRAVE.</summary>
        public const string BetterCartsMinVersion = "0.1.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> LogEvents;
        internal static ConfigEntry<bool> StartWithMobileGrave;
        internal static ConfigEntry<int> TransferPercent;

        private void Awake()
        {
            Log = Logger;
            StartWithMobileGrave = Config.Bind("General", "StartWithMobileGrave", false,
                "The team gets one MOBILE GRAVE at the start of the first level of a new run. The host's setting applies.");
            TransferPercent = Config.Bind("General", "TransferPercent", 80,
                new ConfigDescription(
                    "Percentage of the MOBILE GRAVE value carried over to the next level (0 = nothing, 100 = full value). " +
                    "Applied when the truck leaves the level. The host's setting applies.",
                    new AcceptableValueRange<int>(0, 100)));
            LogEvents = Config.Bind("Debug", "LogEvents", true,
                "Log what was saved and restored.");

            if (!OrbStorage.Init())
            {
                Log.LogError("Type MobileGraveBox not found (different BetterCarts version?). The mod does nothing.");
                return;
            }

            new Harmony(PluginGuid).PatchAll(typeof(Plugin).Assembly);
            Log.LogInfo($"{PluginName} {PluginVersion} loaded");
        }

        private void Update()
        {
            try
            {
                if (RunManager.instance != null)
                    OrbStorage.Tick();
            }
            catch (System.Exception e)
            {
                Log.LogError($"OrbStorage.Tick: {e}");
                OrbStorage.SkipCurrentLevel();
            }
        }

        internal static void Event(string message)
        {
            if (LogEvents.Value)
                Log.LogInfo(message);
        }
    }
}
