using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Bindings;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Inventory__Items__Pickups.Xp_and_Levels;

namespace BabasBalancingBeta
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class BabasBalancingBeta : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Baba's Balancing Beta",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.babasbalancingbeta",
            VERSION = "1.0.2";

        public static string PathToModImages = System.IO.Path.GetFullPath ("Megabonk.exe").Replace ("Megabonk.exe", "BepInEx\\plugins\\Baba's Balancing Beta\\Icons\\");
        public static string PathToModColors = System.IO.Path.GetFullPath ("Megabonk.exe").Replace ("Megabonk.exe", "BepInEx\\plugins\\Baba's Balancing Beta\\Colors.txt");
        public static ManualLogSource log;
        public static MyPlayer player;
        public static PauseUi PUI;
        public static RotUpdater ru;
        public static Dictionary<string, Color> dict;


        // C#
        static Dictionary<string, Color> ParseColorTable (string aText)
        {
            Dictionary<string, Color> result = [];

            string[] lines = aText.Split (new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            foreach (string L in lines)
            {
                if (L.StartsWith ("RGBA("))
                {
                    // Cut "RGBA(" and split at ")"
                    string[] S = L.Substring (5).Split (')');

                    // Remove all spaces and split the 4 color values
                    string[] values = S[0].Replace (" ", "").Split (',');

                    // Parse the 4 strings into floats and create the color value
                    Color col = new Color (float.Parse (values[0]), float.Parse (values[1]), float.Parse (values[2]), float.Parse (values[3]));

                    // Read the colorname and remove leading or trailing spaces
                    string colorName = S[1].Trim ();

                    result.Add (colorName, col);
                }
            }
            return result;
        }


        public BabasBalancingBeta ()
        {
            log = Log;
            ru = this.AddComponent<RotUpdater> ();
            ru.enabled = true;
            dict = ParseColorTable (System.IO.File.ReadAllText (PathToModColors));
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        public static Texture2D LoadTex (string imagename)
        {
            Texture2D tex = new (64, 64);
            byte[] bytes = System.IO.File.ReadAllBytes (PathToModImages + imagename + "Icon.png");
            unsafe
            {
                System.IntPtr intPtr = Object.MarshalledUnityObject.MarshalNotNull (tex);

                fixed (byte* ptr = bytes)
                {
                    ManagedSpanWrapper managedSpanWrapper = new (ptr, bytes.Length);
                    ImageConversion.LoadImage_Injected (intPtr, ref managedSpanWrapper, false);
                }
            }
            return tex;
        }
        public class RotUpdater : MonoBehaviour
        {
            private List<GameObject> minimapIcons = [];

            public IEnumerator WaitToFindMinimapIcons ()
            {
                yield return new WaitForSeconds (0.25f);
                minimapIcons.Clear ();
                var ob = Resources.FindObjectsOfTypeAll<GameObject> ().ToList<GameObject> ();
                for (int i = 0; i < ob.Count; i++)
                {
                    try
                    {
                        if (ob[i].name.Contains ("MinimapIcon") || ob[i].name.Contains ("Quad"))
                        {
                            minimapIcons.Add (ob[i].gameObject);
                        }
                    }
                    catch { }
                }
            }

            public void FindMinimapIcons ()
            {
                this.StartCoroutine (WaitToFindMinimapIcons ());
            }

            void LateUpdate ()
            {
                if (minimapIcons.Count != 0 && player && PUI)
                {
                    for (int i = 0; i < minimapIcons.Count; i++)
                    {
                        try
                        {
                            if (!BabasBalancingBeta.PUI.IsPaused ())
                            {
                                if (minimapIcons[i].transform.eulerAngles != BabasBalancingBeta.player.transform.GetChild (0).transform.eulerAngles)
                                {
                                    minimapIcons[i].transform.eulerAngles = BabasBalancingBeta.player.transform.GetChild (0).transform.eulerAngles;
                                }
                            }
                            else
                            {
                                if (minimapIcons[i] != BabasBalancingBeta.player.transform.GetChild (0).gameObject)
                                {
                                    if (minimapIcons[i].transform.eulerAngles != new Vector3 (90, 0, 0))
                                    {
                                        minimapIcons[i].transform.eulerAngles = new Vector3 (90, 0, 0);
                                    }
                                }
                            }
                        }
                        catch { continue; }
                    }
                }
            }
        }

        [HarmonyPatch (typeof (ChargeShrine), "Start")]
        private static class ChargeShrine_StartPatch
        {
            static void Postfix (ChargeShrine __instance)
            {
                __instance.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Charge");
                if (!__instance.isGolden)
                {
                    __instance.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Charge")) ? dict["Charge"] : Color.white;
                }
                else
                {
                    __instance.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Legendary")) ? dict["Legendary"] : Color.yellow;
                }
                __instance.minimapIcon.transform.localScale = new Vector3 (1.2f, 1.2f, 1.2f);
            }
        }

        [HarmonyPatch (typeof (InteractableBossSpawner), "Start")]
        private static class InteractableBossSpawner_StartPatch
        {
            static void Postfix (InteractableBossSpawner __instance)
            {
                __instance.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("BossPlatform");
                __instance.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("BossPlatform")) ? dict["BossPlatform"] : Color.red;
                __instance.minimapIcon.transform.localScale = new Vector3 (45f, 45f, 45f);
            }
        }

        [HarmonyPatch (typeof (InteractableBossSpawnerFinal), "Start")]
        private static class InteractableBossSpawnerFinal_StartPatch
        {
            static void Postfix (InteractableBossSpawnerFinal __instance)
            {
                __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("BossPlatform");
                __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("BossPlatform")) ? dict["BossPlatform"] : Color.red;
                __instance.transform.GetChild (0).transform.localScale = new Vector3 (45f, 45f, 45f);
            }
        }

        [HarmonyPatch (typeof (BaseInteractable), "Start")]
        private static class BaseInteractable_StartPatch
        {

            static void Postfix (BaseInteractable __instance)
            {
                if (__instance.TryCast<InteractableShrineMagnet> ())
                {
                    InteractableShrineMagnet iS = __instance.Cast<InteractableShrineMagnet> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Magnet");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Magnet")) ? dict["Magnet"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                else
                if (__instance.TryCast<InteractableShrineMoai> ())
                {
                    InteractableShrineMoai iS = __instance.Cast<InteractableShrineMoai> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Moai");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Moai")) ? dict["Moai"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                else
                if (__instance.TryCast<InteractableShrineCursed> ())
                {
                    InteractableShrineCursed iS = __instance.Cast<InteractableShrineCursed> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("BossCurse");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("BossCurse")) ? dict["BossCurse"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                else
                if (__instance.TryCast<InteractableShrineChallenge> ())
                {
                    InteractableShrineChallenge iS = __instance.Cast<InteractableShrineChallenge> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Challenge");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Challenge")) ? dict["Challenge"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                else
                if (__instance.TryCast<InteractableShrineBalance> ())
                {
                    InteractableShrineBalance iS = __instance.Cast<InteractableShrineBalance> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Balance");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Balance")) ? dict["Balance"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                else
                if (__instance.TryCast<InteractableShrineGreed> ())
                {
                    InteractableShrineGreed iS = __instance.Cast<InteractableShrineGreed> ();
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Greed");
                    iS.minimapIcon.gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Greed")) ? dict["Greed"] : Color.white;
                    iS.minimapIcon.transform.localScale = new Vector3 (15f, 15f, 15f);
                }
                else
                if (__instance.TryCast<InteractablePot> ())
                {
                    __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Pot");
                    InteractablePot iS = __instance.Cast<InteractablePot> ();
                    switch (iS.isBig)
                    {
                        case false:
                            switch (iS.isSilver)
                            {
                                case false:
                                    iS.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("SmallPot")) ? dict["SmallPot"] : new (0.9f, 0.7f, 0.3f, 1.0f);
                                    iS.transform.GetChild (0).transform.localScale = new Vector3 (10f, 10f, 10f);
                                    break;
                                case true:
                                    iS.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("SmallSilver")) ? dict["SmallSilver"] : new (0.3f, 0.7f, 0.9f, 1.0f);
                                    iS.transform.GetChild (0).transform.localScale = new Vector3 (10f, 10f, 10f);
                                    break;
                            }
                            break;
                        case true:
                            switch (iS.isSilver)
                            {
                                case false:
                                    iS.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("BigPot")) ? dict["BigPot"] : new (1.0f, 0.8f, 0.35f, 1.0f);
                                    iS.transform.GetChild (0).transform.localScale = new Vector3 (15f, 15f, 15f);
                                    break;
                                case true:
                                    iS.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("BigSilver")) ? dict["BigSilver"] : new (0.35f, 0.8f, 1.0f, 1.0f);
                                    iS.transform.GetChild (0).transform.localScale = new Vector3 (15f, 15f, 15f);
                                    break;
                            }
                            break;
                    }
                }
            }
        }

        [HarmonyPatch (typeof (InteractableShadyGuy), "Start")]
        private static class InteractableShadyGuy_StartPatch
        {
            static void Postfix (InteractableShadyGuy __instance)
            {
                try
                {
                    __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("ShadyHat");
                    switch (__instance.rarity)
                    {
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Common:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("SGCommon")) ? dict["SGCommon"] : Color.grey;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Rare:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Rare")) ? dict["Rare"] : Color.blue;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Epic:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Epic")) ? dict["Epic"] : Color.magenta;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Legendary:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Legendary")) ? dict["Legendary"] : Color.yellow;
                            break;
                    }
                    __instance.transform.parent.GetChild (0).transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                catch { }
            }
        }

        [HarmonyPatch (typeof (InteractableMicrowave), "Start")]
        private static class InteractableMicrowave_StartPatch
        {
            static void Postfix (InteractableMicrowave __instance)
            {
                try
                {
                    __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Microwave");
                    switch (__instance.rarity)
                    {
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Common:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("MWCommon")) ? dict["MWCommon"] : Color.white;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Rare:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Rare")) ? dict["Rare"] : Color.blue;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Epic:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Epic")) ? dict["Epic"] : Color.magenta;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity.Legendary:
                            __instance.transform.parent.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Legendary")) ? dict["Legendary"] : Color.yellow;
                            break;
                    }
                    __instance.transform.parent.GetChild (0).transform.localScale = new Vector3 (30f, 30f, 30f);
                }
                catch { }
            }
        }

        [HarmonyPatch (typeof (InteractableChest), "Start")]
        private static class InteractableChest_StartPatch
        {
            static void Postfix (InteractableChest __instance)
            {
                try
                {
                    __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Chest");
                    switch (__instance.chestType)
                    {
                        case Assets.Scripts.Inventory__Items__Pickups.Interactables.EChest.Normal:
                            __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Chest")) ? dict["Chest"] : Color.white;
                            break;
                        case Assets.Scripts.Inventory__Items__Pickups.Interactables.EChest.Free:
                            __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Legendary")) ? dict["Legendary"] : Color.yellow;
                            break;
                        default:
                            __instance.transform.GetChild (0).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("Chest")) ? dict["Chest"] : Color.white;
                            break;
                    }
                    __instance.transform.GetChild (0).transform.localScale = new Vector3 (15f, 15f, 15f);
                }
                catch { }
            }
        }

        [HarmonyPatch (typeof (OpenChest), "Awake")]
        private static class OpenChest_AwakePatch
        {
            static void Postfix (OpenChest __instance)
            {
                try
                {
                    __instance.transform.GetChild (2).gameObject.GetComponent<MeshRenderer> ().material.mainTexture = LoadTex ("Chest");
                    __instance.transform.GetChild (2).gameObject.GetComponent<MeshRenderer> ().material.color = (dict.ContainsKey ("OpenChest")) ? dict["OpenChest"] : Color.magenta;
                    __instance.transform.GetChild (2).transform.localScale = new Vector3 (15f, 15f, 15f);
                }
                catch { }
            }
        }

        [HarmonyPatch (typeof (MyPlayer), "Start")]
        private static class MyPlayer_StartPatch
        {
            static void Postfix (MyPlayer __instance)
            {
                player = __instance;
                if (!PUI) PUI = GameObject.FindFirstObjectByType<PauseHandler> ().pauseUi;
                __instance.transform.GetChild (0).transform.localScale = new Vector3 (25, 25, 25);
                BabasBalancingBeta.ru.FindMinimapIcons ();

                string str = MapController.currentStage.ToString ();
                if (str.Contains ("1") || str.Contains ("yard"))
                {
                    __instance.inventory.statInventory.ChangeStat (new StatModifier ()
                    {
                        stat = Assets.Scripts.Menu.Shop.EStat.PickupRange,
                        modification = 2,
                        modifyType = EStatModifyType.Flat
                    }, true, 0, false);
                    __instance.inventory.banishes = __instance.inventory.banishes + 2;
                    __instance.inventory.refreshes = __instance.inventory.refreshes + 2;
                    __instance.inventory.skips = __instance.inventory.skips + 2;

                    switch (__instance.inventory.passiveAbility.GetPassiveType ())
                    {
                        case EPassive.Curse:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityCurse> ().difficultyChancePerLevel = 0.015f;
                            break;
                        case EPassive.Flowstate:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityFlowstate> ().attackSpeedPerLevel = 0.015f;
                            break;
                        case EPassive.Vampire:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityVampire> ().lifestealPerLevel = 0.015f;
                            break;
                        case EPassive.CritHappens:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityCritHappens> ().critChancePerLevel = 0.015f;
                            break;
                        case EPassive.Stonks:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityStonks> ().goldIncreasePerLevel = 0.015f;
                            break;
                        case EPassive.Shadowstep:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityShadowstep> ().evadePerLevel = 0.0075f;
                            break;
                        case EPassive.Zap:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityZooma> ().attractionAddPerLevel = 0.03f;
                            break;
                        case EPassive.Plague:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityPlague> ().poisonDamagePerLevel = 0.02f;
                            break;
                        case EPassive.Float:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityFloating> ().floatingDamagePerLevel = 0.015f;
                            break;
                        case EPassive.Reinforced:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityReinforced> ().armorPerLevel = 0.015f;
                            break;
                        case EPassive.Bullseye:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityBullseye> ().critDamagePerLevel = 0.015f;
                            break;
                        case EPassive.WallClimb:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityWallClimb> ().hpPerLevel = 3;
                            break;
                        case EPassive.Hoarder:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityHoarder> ().spawnIntervalEndSeconds = 90;
                            break;
                        case EPassive.LockIn:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityLockIn> ().thornsPerLevel = 5;
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityLockIn> ().maxDamagePerLevel = 0.015f;
                            break;
                        case EPassive.Quantum:
                            __instance.inventory.passiveAbility.Cast<PassiveAbilityQuantumXp> ().xpPerLevel = 0.015f;
                            break;
                    }
                }
            }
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
                        float f = 0.025f * g;

                        StatModifier statMod0 = new ();
                        EffectStat effStat0 = new ();

                        statMod0.modification = f;
                        statMod0.modifyType = EStatModifyType.Addition;
                        statMod0.stat = Assets.Scripts.Menu.Shop.EStat.XpIncreaseMultiplier;
                        effStat0.statModifier = statMod0;
                        effStat0.ApplyEffect ();
                        var hud = UnityEngine.Object.FindObjectOfType<Assets.Scripts.UI.HUD.ScoreUi> (false);
                        //hud.AddScore (effStat0.GetEffectName (), effStat0.GetEffectNumber (), true);
                        hud.AddScore (statMod0, true);
                    }
                }
                catch { }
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

        [HarmonyPatch (typeof (InteractablePot), "Interact")]
        private static class InteractablePot_InteractPatch
        {
            static void Postfix (InteractablePot __instance)
            {
                if (!__instance.isSilver)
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
                        f = (2 * f) - (0.004f * i);
                    }
                    else
                    {
                        f = f - (0.0025f * i);
                    }

                    StatModifier statMod0 = new ();
                    EffectStat effStat0 = new ();

                    statMod0.modification = f;
                    statMod0.modifyType = EStatModifyType.Flat;
                    statMod0.stat = Assets.Scripts.Menu.Shop.EStat.Luck;
                    effStat0.statModifier = statMod0;
                    effStat0.ApplyEffect ();
                    var hud = UnityEngine.Object.FindObjectOfType<Assets.Scripts.UI.HUD.ScoreUi> (false);
                    //hud.AddScore (effStat0.GetEffectName (), effStat0.GetEffectNumber (), true);
                    hud.AddScore (statMod0, true);
                }
            }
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

        public static Test test;

        public class Test : MonoBehaviour
        {
            public IEnumerator WaitForTick (Il2CppArrayBase<Enemy> nme, Enemy tgt)
            {
                yield return null;
                yield return null;
                yield return null;
                foreach (Assets.Scripts.Actors.Enemies.Enemy enemy in nme)
                {
                    if (enemy != tgt)
                        enemy.RemoveDebuff (Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff.Echo, true);
                }
            }
        }



        [HarmonyPatch]
        private static class AlwaysManager_StartPatch
        {
            static MethodBase TargetMethod ()
            {
                var gmType = AccessTools.TypeByName ("AlwaysManager");
                return AccessTools.Method (gmType, "Start");
            }
            static void Postfix (AlwaysManager __instance)
            {
                __instance.dataManager.weapons.TryGetValue (EWeapon.SpaceNoodle, out WeaponData wep);
                wep.baseStats.TryInsert (Assets.Scripts.Menu.Shop.EStat.DurationMultiplier, 0.3333f, Il2CppSystem.Collections.Generic.InsertionBehavior.OverwriteExisting);
                //wep.baseStats.TryInsert (Assets.Scripts.Menu.Shop.EStat.DamageMultiplier, 9, Il2CppSystem.Collections.Generic.InsertionBehavior.OverwriteExisting);
                wep.baseStats.TryInsert (Assets.Scripts.Menu.Shop.EStat.CritDamage, -0.4f, Il2CppSystem.Collections.Generic.InsertionBehavior.OverwriteExisting);
                wep.upgradeData.upgradeModifiers[0].modifyType = Assets.Scripts.Inventory__Items__Pickups.Stats.EStatModifyType.Flat;
                wep.upgradeData.upgradeModifiers[0].stat = Assets.Scripts.Menu.Shop.EStat.CritChance;
                wep.upgradeData.upgradeModifiers[0].modification = 0.05f;
                wep.upgradeData.upgradeModifiers[2].modifyType = Assets.Scripts.Inventory__Items__Pickups.Stats.EStatModifyType.Addition;
                wep.upgradeData.upgradeModifiers[2].modification = 0.1f;
                wep.attackDuration = 0.333f;
                wep.procCoefficient = 0.9f;
                wep.element = Assets.Scripts.Game.Combat.EElement.Lightning;
                LaserBeamAttack lba = wep.attack.GetComponent<LaserBeamAttack> ();
                lba.animateWhipTime = 0.175f;
                lba.hitCooldown = 0.3333f;
                Color orange = new (1, 0.4f, 0.1f, 1);
                lba.linerenderer.startColor = orange;
                lba.linerenderer.endColor = orange;
                lba.laserStart.GetComponent<ParticleSystem> ().startColor = orange;
                lba.laserEnd.GetComponent<ParticleSystem> ().startColor = orange;
                lba.laserStart.GetComponentInChildren<ParticleSystem> ().startColor = orange;
                lba.laserEnd.GetComponentInChildren<ParticleSystem> ().startColor = orange;


                __instance.dataManager.characterData.TryGetValue (ECharacter.SirChadwell, out CharacterData sirChadwell);
                sirChadwell.passive.dummyPassive.Cast<PassiveAbilityCurse> ().difficultyChancePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Bandit, out CharacterData bandit);
                bandit.passive.dummyPassive.Cast<PassiveAbilityFlowstate> ().attackSpeedPerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Vlad, out CharacterData vlad);
                vlad.passive.dummyPassive.Cast<PassiveAbilityVampire> ().lifestealPerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Cl4nk, out CharacterData cl4nk);
                cl4nk.passive.dummyPassive.Cast<PassiveAbilityCritHappens> ().critChancePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Robinette, out CharacterData robinette);
                robinette.passive.dummyPassive.Cast<PassiveAbilityStonks> ().goldIncreasePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Ninja, out CharacterData ninja);
                ninja.passive.dummyPassive.Cast<PassiveAbilityShadowstep> ().evadePerLevel = 0.0075f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.TonyMcZoom, out CharacterData tony);
                tony.passive.dummyPassive.Cast<PassiveAbilityZooma> ().attractionAddPerLevel = 0.03f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Amog, out CharacterData amog);
                amog.passive.dummyPassive.Cast<PassiveAbilityPlague> ().poisonDamagePerLevel = 0.02f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Birdo, out CharacterData birdo);
                birdo.passive.dummyPassive.Cast<PassiveAbilityFloating> ().floatingDamagePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.SirOofie, out CharacterData sirOofie);
                sirOofie.passive.dummyPassive.Cast<PassiveAbilityReinforced> ().armorPerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Bush, out CharacterData bush);
                bush.passive.dummyPassive.Cast<PassiveAbilityBullseye> ().critDamagePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Monke, out CharacterData monke);
                monke.passive.dummyPassive.Cast<PassiveAbilityWallClimb> ().hpPerLevel = 3;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Roberto, out CharacterData roberto);
                roberto.passive.dummyPassive.Cast<PassiveAbilityHoarder> ().spawnIntervalEndSeconds = 90;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Athena, out CharacterData athena);
                athena.passive.dummyPassive.Cast<PassiveAbilityLockIn> ().thornsPerLevel = 5;
                athena.passive.dummyPassive.Cast<PassiveAbilityLockIn> ().maxDamagePerLevel = 0.015f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Spaceman, out CharacterData spaceman);
                spaceman.passive.dummyPassive.Cast<PassiveAbilityQuantumXp> ().xpPerLevel = 0.015f;
                spaceman.statModifiers[2].modification = 0.1f;
                spaceman.statModifiers.Add (new StatModifier ()
                {
                    modifyType = EStatModifyType.Flat,
                    stat = Assets.Scripts.Menu.Shop.EStat.Shield,
                    modification = 10
                });
                __instance.dataManager.characterData.TryGetValue (ECharacter.Ogre, out CharacterData orge);
                orge.statModifiers[0].modification = -0.03f;
                __instance.dataManager.characterData.TryGetValue (ECharacter.Megachad, out CharacterData megachad);
                megachad.statModifiers[0].modification = -0.02f;

                PlayerXp.maxXpMultiplier = 20;
            }
        }

        [HarmonyPatch]
        private static class LaserBeamAttack_StopLaserPatch
        {
            static MethodBase TargetMethod ()
            {
                var gmType = AccessTools.TypeByName ("LaserBeamAttack");
                return AccessTools.Method (gmType, "StopLaser");
            }
            static void Postfix (LaserBeamAttack __instance)
            {
                float f = Assets.Scripts.Inventory.Stats.PlayerStats.GetStat (Assets.Scripts.Menu.Shop.EStat.Projectiles);
                float g = (1 / (UnityEngine.Mathf.Pow (f + 1, 0.5f)));
                float h = Assets.Scripts.Inventory.Stats.PlayerStats.GetStat (Assets.Scripts.Menu.Shop.EStat.AttackSpeed);
                float i = (1 / (UnityEngine.Mathf.Pow (h, 0.5f)));
                float j = UnityEngine.Mathf.Clamp (0.25f * (UnityEngine.Mathf.Pow (g * i, 0.5f)), 0.01f, UnityEngine.Mathf.Infinity);
                __instance.laserReadyTime = __instance.laserStopTime + 0.25f;
            }
        }


        [HarmonyPatch]
        private static class LaserBeamAttack_StartLaserPatch
        {
            static MethodBase TargetMethod ()
            {
                var gmType = AccessTools.TypeByName ("LaserBeamAttack");
                return AccessTools.Method (gmType, "StartLaser");
            }

            static void Postfix (ref LaserBeamAttack __instance)
            {
                try
                {
                    Il2CppArrayBase<Enemy> enemies = UnityEngine.Object.FindObjectsByType<Enemy> (0);
                    Assets.Scripts.Actors.Enemies.Enemy target = null;
                    Assets.Scripts.Actors.Enemies.Enemy savedBoss = null;
                    float dist = 0;
                    float bossDist = 0;
                    if (enemies != null & !MyInputManager.GetButton ("Aim"))
                    {
                        foreach (Assets.Scripts.Actors.Enemies.Enemy enemy in enemies)
                        {
                            enemy.RemoveDebuff (Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff.Echo, true);
                            bool hit = UnityEngine.Physics.Linecast (enemy.transform.position, Assets.Scripts.Actors.Player.MyPlayer.Instance.transform.position, 4352);
                            float q = UnityEngine.Vector3.Distance (enemy.transform.position, Assets.Scripts.Actors.Player.MyPlayer.Instance.transform.position);
                            if (q <= __instance.weaponBase.weaponData.spawnProjectileRange && enemy.state != Assets.Scripts.Actors.Enemies.EEnemyState.Teleporting && !enemy.deathFunctionCalled && !hit)
                            {
                                if (enemy.enemyFlag != Assets.Scripts.Actors.Enemies.EEnemyFlag.None)
                                {
                                    if (savedBoss == null)
                                    {
                                        bossDist = q;
                                        savedBoss = enemy;
                                    }
                                    else if (savedBoss.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Elite)
                                    {
                                        if (enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Elite)
                                        {
                                            if (bossDist < q)
                                            {
                                                bossDist = q;
                                                savedBoss = enemy;
                                            }
                                        }
                                        else if (enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.SummonerMiniboss || enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Boss)
                                            savedBoss = enemy;
                                    }
                                    else if (savedBoss.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.SummonerMiniboss)
                                    {
                                        if (enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.SummonerMiniboss)
                                        {
                                            if (bossDist < q)
                                            {
                                                bossDist = q;
                                                savedBoss = enemy;
                                            }
                                        }
                                        else if (enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Boss)
                                            savedBoss = enemy;
                                    }
                                    else if (savedBoss.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Boss)
                                    {
                                        if (enemy.enemyFlag == Assets.Scripts.Actors.Enemies.EEnemyFlag.Boss)
                                        {
                                            if (bossDist < q)
                                            {
                                                bossDist = q;
                                                savedBoss = enemy;
                                            }
                                        }
                                    }
                                }
                                if (dist < q)
                                {
                                    dist = q;
                                    target = enemy;
                                }
                            }
                        }
                        if (savedBoss != null)
                        {
                            target = savedBoss;
                        }
                    }
                    if (target != null)
                    {
                        __instance.target = target;
                    }
                    __instance.target.enemyRenderer.echoColorAlbedo = new UnityEngine.Color (1f, 0.4f, 0.1f, 1f);
                    __instance.target.enemyRenderer.echoColorSpecular = new UnityEngine.Color (0.8f, 0.6f, 0.4f, 1f);
                    __instance.target.AddDebuff (Assets.Scripts.Game.Combat.EnemyDebuffs.EDebuff.Echo, null, __instance.weaponBase.GetValue (Assets.Scripts.Menu.Shop.EStat.DurationMultiplier), 1);
                    float f = Assets.Scripts.Inventory.Stats.PlayerStats.GetStat (Assets.Scripts.Menu.Shop.EStat.Projectiles);
                    float g = (1 / (UnityEngine.Mathf.Pow (f + 1, 0.5f)));
                    float h = Assets.Scripts.Inventory.Stats.PlayerStats.GetStat (Assets.Scripts.Menu.Shop.EStat.AttackSpeed);
                    float i = (1 / (UnityEngine.Mathf.Pow (h, 0.5f)));
                    float j = UnityEngine.Mathf.Clamp (0.3333f * (UnityEngine.Mathf.Pow (g * i, 0.5f)), 0.01f, UnityEngine.Mathf.Infinity);
                    __instance.laserStopTime = __instance.laserStartedAtTime + j;
                    if (!MyInputManager.GetButton ("Aim"))
                    {
                        test.StartCoroutine (test.WaitForTick (enemies, target));
                    }
                }
                catch
                {

                }

            }
        }
    }
}
