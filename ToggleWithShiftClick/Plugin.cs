using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace ToggleWithShiftClick
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class ToggleWithShiftClick : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Toggle With Shift Click",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.togglewithshiftclick",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public ToggleWithShiftClick ()
        {
            log = Log;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }
        [HarmonyPatch (typeof (MyButtonUnlock), "OnClick")]
        private static class MyButtonUnlock_UpdatePatch
        {
            static void Postfix (MyButtonUnlock __instance)
            {
                try
                {
                    if (!__instance.unlockContainer.unlockable.TryCast<CharacterData> () && !__instance.unlockContainer.unlockable.TryCast<HatData> ())
                    {
                        if (Input.GetKey (KeyCode.LeftShift) || Input.GetKey (KeyCode.RightShift))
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
