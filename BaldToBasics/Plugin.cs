using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace BaldToBasics
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class BaldToBasics : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "BaldToBasics",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.baldtobasics",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public BaldToBasics ()
        {
            log = Log;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        [HarmonyPatch (typeof (AlwaysManager), "Start")]
        private static class AlwaysManager_StartPatch
        {
            static void Postfix (AlwaysManager __instance)
            {
                __instance.dataManager.maps[0].shrines = __instance.dataManager.maps[2].shrines;
                __instance.dataManager.maps[1].shrines = __instance.dataManager.maps[2].shrines;
            }
        }
    }
}
