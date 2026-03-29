using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AlwaysAxe
{
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class AlwaysAxe : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony(GUID);
        public const string
            MODNAME = "Always Axe",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.alwaysaxe",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public AlwaysAxe ()
        {
            log = Log;
        }

        public override void Load()
        {
            log.LogInfo($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony(GUID).PatchAll();
        }

        [HarmonyPatch (typeof (MyButtonUnlock), "Update")]
        private static class MyButtonUnlock_UpdatePatch
        {
            static void Postfix (MyButtonUnlock __instance)
            {
                try
                {
                    if (__instance.unlockContainer.unlockable.TryCast<WeaponData> ().eWeapon == EWeapon.Axe)
                    {
                        if (!__instance.unlockContainer.activationToggleCheckmark.activeSelf)
                        {
                            __instance.unlockContainer.ToggleActivation ();
                        }
                    }
                }
                catch { }
            }
        }
    }
}
