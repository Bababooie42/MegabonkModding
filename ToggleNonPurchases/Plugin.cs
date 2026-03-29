using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ToggleNonPurchases
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class ToggleNonPurchases : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Toggle Non-Purchases",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.togglenonpurchases",
            VERSION = "1.0.0";

        public static ManualLogSource log;
        public static List<UnlockableBase> ub;


        public ToggleNonPurchases ()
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
        private static class AlwaysManager_InteractPatch
        {
            static void Postfix (AlwaysManager __instance)
            {
                if (__instance.saveManager.progression.shopItems[Assets.Scripts._Data.ShopItems.EShopItem.Toggler] == 1)
                {
                    foreach (UnlockableBase ub in __instance.dataManager.unsortedUnlockables)
                    {
                        if (!ub.TryCast<CharacterData> () && !ub.TryCast<HatData> () && !ub.TryCast<SkinData> ())
                        {
                            ub.canAlwaysToggle = true;
                        }
                    }
                }
            }
        }
    }
}
