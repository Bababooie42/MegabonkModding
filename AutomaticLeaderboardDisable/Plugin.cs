using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AutomaticLeaderboardDisable
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class AutomaticLeaderboardDisable : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Automatic Leaderboard Disable",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.automaticleaderboarddisable",
            VERSION = "1.0.0";

        public static ManualLogSource log;
        public static bool wasActiveOnStart = false;


        public AutomaticLeaderboardDisable ()
        {
            log = Log;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        [HarmonyPatch (typeof (SaveManager), "Load", new []{typeof(bool)})]
        private static class SaveManager_LoadPatch
        {
            static void Postfix (SaveManager __instance, bool __0)
            {
                if (__instance.config.cfGameSettings.upload_score_to_leaderboard == 1)
                {
                    wasActiveOnStart = true;
                    __instance.config.cfGameSettings.upload_score_to_leaderboard = 0;
                    __instance.SaveConfig();
                }
            }

        }
        [HarmonyPatch (typeof (SaveManager), "OnApplicationQuit")]
        private static class SaveManager_OnApplicationQuitPatch
        {
            static void Postfix (SaveManager __instance)
            {
                if (wasActiveOnStart)
                {
                    __instance.config.cfGameSettings.upload_score_to_leaderboard = 1;
                    __instance.SaveConfig ();
                }
            }
        }
    }
}
