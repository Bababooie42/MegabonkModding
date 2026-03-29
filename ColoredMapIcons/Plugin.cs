using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using System.Collections;
using HarmonyLib;
using UnityEngine;
using BepInEx.Unity.IL2CPP.Utils;
using UnityEngine.Bindings;
using Assets.Scripts.Actors.Player;
using System.Linq;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;

namespace ColoredMapIcons;

[BepInPlugin (GUID, MODNAME, VERSION)]
public class ColoredMapIcons : BasePlugin
{
    private static readonly Harmony harmony = new Harmony (GUID);
    public const string
        MODNAME = "Colored Map Icons",
        AUTHOR = "Bababooie",
        GUID = "bababooie.plugins.coloredmapicons",
        VERSION = "1.0.1";

    public static string PathToModImages = System.IO.Path.GetFullPath ("Megabonk.exe").Replace ("Megabonk.exe", "BepInEx\\plugins\\Colored Map Icons\\Icons\\");
    public static string PathToModColors = System.IO.Path.GetFullPath ("Megabonk.exe").Replace ("Megabonk.exe", "BepInEx\\plugins\\Colored Map Icons\\Colors.txt");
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


    public ColoredMapIcons ()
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
                        if (!ColoredMapIcons.PUI.IsPaused ())
                        {
                            if (minimapIcons[i].transform.eulerAngles != ColoredMapIcons.player.transform.GetChild (0).transform.eulerAngles)
                            {
                                minimapIcons[i].transform.eulerAngles = ColoredMapIcons.player.transform.GetChild (0).transform.eulerAngles;
                            }
                        }
                        else
                        {
                            if (minimapIcons[i] != ColoredMapIcons.player.transform.GetChild (0).gameObject)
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
            ColoredMapIcons.ru.FindMinimapIcons ();
        }
    }
}

