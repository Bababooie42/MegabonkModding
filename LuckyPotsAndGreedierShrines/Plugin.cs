using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Managers;
using Assets.Scripts.Inventory__Items__Pickups.Chests;

namespace LuckyPotsAndGreedierShrines
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class LuckyPotsAndGreedierShrines : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Lucky Pots And Greedier Shrines",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.luckypotsandgreediershrines",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public LuckyPotsAndGreedierShrines ()
        {
            log = Log;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        [HarmonyPatch (typeof (InteractablePot), "Interact")]
        private static class InteractablePot_InteractPatch
        {
            static void Postfix (InteractablePot __instance)
            {
                int i = 1;
                string str = MapController.currentStage.ToString ();
                if (str.Contains ("2"))
                { i = 2; }
                else if (str.Contains ("3") || str.Contains ("yard"))
                { i = 3; }

                int j = i - 1;
                float g = UnityEngine.Mathf.Pow (2, j);
                float f = 0.01f * g;

                if (__instance.isBig)
                {
                    f = 2 * f;
                }

                StatModifier statMod0 = new ();
                EffectStat effStat0 = new ();

                statMod0.modification = f;
                statMod0.modifyType = EStatModifyType.Flat;
                statMod0.stat = Assets.Scripts.Menu.Shop.EStat.Luck;
                effStat0.statModifier = statMod0;
                effStat0.ApplyEffect ();
                var hud = UnityEngine.Object.FindObjectOfType<Assets.Scripts.UI.HUD.ScoreUi> (false);
                hud.AddScore (effStat0.GetEffectName (), effStat0.GetEffectNumber (), true);
            }
        }

        [HarmonyPatch (typeof (InteractableChest), "OnDestroy")]
        private static class InteractableChest_InteractPatch
        {
            static void Prefix (InteractableChest __instance)
            {
                int i = 1;
                string str = MapController.currentStage.ToString ();
                if (str.Contains ("2"))
                { i = 2; }
                else if (str.Contains ("3") || str.Contains ("yard"))
                { i = 3; }

                int j = i - 1;
                float g = UnityEngine.Mathf.Pow (2, j);
                float f = 0.05f * g;

                StatModifier statMod0 = new ();
                EffectStat effStat0 = new ();

                statMod0.modification = f;
                statMod0.modifyType = EStatModifyType.Addition;
                statMod0.stat = Assets.Scripts.Menu.Shop.EStat.XpIncreaseMultiplier;
                effStat0.statModifier = statMod0;
                effStat0.ApplyEffect ();
                var hud = UnityEngine.Object.FindObjectOfType<Assets.Scripts.UI.HUD.ScoreUi> (false);
                hud.AddScore (effStat0.GetEffectName (), effStat0.GetEffectNumber (), true);
            }
        }

        [HarmonyPatch (typeof (InteractableShrineGreed), "Interact")]
        private static class InteractableShrineGreed_InteractPatch
        {
            static void Prefix (InteractableShrineGreed __instance)
            {
                int i = 1;
                string str = MapController.currentStage.ToString ();
                if (str.Contains ("2"))
                { i = 2; }
                else if (str.Contains ("3") || str.Contains ("yard"))
                { i = 3; }

                int j = i - 1;
                float g = UnityEngine.Mathf.Pow (2, j) * 2;
                __instance.statEffect.statModifier.modification = __instance.statEffect.statModifier.modification * g;

            }
        }
    }
}
