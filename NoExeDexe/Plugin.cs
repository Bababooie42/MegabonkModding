using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;

namespace NoExeDexe
{
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class NoExeDexe : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony(GUID);
        public const string
            MODNAME = "No Exe Dexe",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.noexedexe",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public NoExeDexe ()
        {
            log = Log;
        }

        public override void Load()
        {
            log.LogInfo($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony(GUID).PatchAll();
        }

        [HarmonyPatch (typeof (ProjectileDexecutioner), "TryInit")]
        private static class ProjectileDexecutioner_TryInitPatch
        {
            static void Postfix (ProjectileDexecutioner __instance)
            {
                __instance.executionChance = 0;
            }
        }
    }
}
