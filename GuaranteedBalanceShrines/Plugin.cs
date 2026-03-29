using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace GuaranteedBalanceShrines;

[BepInPlugin (GUID, MODNAME, VERSION)]
public class GuaranteedBalanceShrines : BasePlugin
{
    private static readonly Harmony harmony = new Harmony (GUID);
    public const string
        MODNAME = "Guaranteed Balance Shrines",
        AUTHOR = "Bababooie",
        GUID = "bababooie.plugins.guaranteedbalanceshrines",
        VERSION = "1.0.1";

    public static ManualLogSource log;

    public GuaranteedBalanceShrines ()
    {
        log = Log;
    }

    public override void Load ()
    {
        log.LogInfo ($"{MODNAME} loaded!");
        // Patch all Harmony methods
        new Harmony (GUID).PatchAll ();
    }


    [HarmonyPatch (typeof (EncounterUi), "Open")]
    private static class EncounterUi_OpenPatch
    {
        static void Postfix (EncounterUi __instance, Assets.Scripts.UI.InGame.Rewards.EEncounter __0)
        {
            if (__0 == Assets.Scripts.UI.InGame.Rewards.EEncounter.BalanceShrine)
            {
                int i = 0, j = 1;
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.LeftControl))
                {
                    i = 1;
                    j = 0;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.C))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.CritChance;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.L))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Luck;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.P))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupChance;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.I))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Lifesteal;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.G))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.GoldIncreaseMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.H))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Shield;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.T))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Thorns;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.B))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.SizeMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.F))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.DurationMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.V))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Evasion;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.K))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.KnockbackMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.M))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.MoveSpeedMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.J))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.JumpHeight;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.N))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PickupRange;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Y))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.ProjectileSpeedMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.O))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.Armor;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.X))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.XpIncreaseMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Z))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.CritDamage;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Comma))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.MaxHealth;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Period))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.HealthRegen;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Semicolon))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.AttackSpeed;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                }
                if (UnityEngine.Input.GetKey (UnityEngine.KeyCode.Quote))
                {
                    __instance.offers[0].effects[i].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.PowerupBoostMultiplier;
                    __instance.offers[0].effects[j].statModifier.stat = Assets.Scripts.Menu.Shop.EStat.SilverIncreaseMultiplier;
                }
            }
        }
    }
}
