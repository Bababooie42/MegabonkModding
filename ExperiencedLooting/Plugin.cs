using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace ExperiencedLooting
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class ExperiencedLooting : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Experienced Looting",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.experiencedlooting",
            VERSION = "1.0.2";

        public static ManualLogSource log;

        public ExperiencedLooting ()
        {
            log = Log;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        [HarmonyPatch (typeof (InteractableChest), "OnDestroy")]
        private static class InteractableChest_InteractPatch
        {
            static void Prefix (InteractableChest __instance)
            {
                try
                {
                    if (__instance.opening)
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
                catch { }
            }
        }
    }
}
