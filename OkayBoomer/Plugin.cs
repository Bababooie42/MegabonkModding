using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace OkayBoomer
{
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class OkayBoomer : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony(GUID);
        public const string
            MODNAME = "Okay Boomer",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.okayboomer",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public OkayBoomer ()
        {
            log = Log;
        }

        public override void Load()
        {
            log.LogInfo($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony(GUID).PatchAll();
        }

        [HarmonyPatch (typeof (AlwaysManager), "Start")]
        private static class AlwaysManager_InteractPatch
        {
            static void Postfix (AlwaysManager __instance)
            {
                __instance.dataManager.enemyData[Actors.Enemies.EEnemy.BoomerSpider].maps = Assets.Scripts._Data.MapsAndStages.EMap.None;
            }
        }
    }
}
