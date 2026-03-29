using Assets.Scripts.Managers;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace GreedierShrines
{
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class GreedierShrines : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony(GUID);
        public const string
            MODNAME = "Greedier Shrines",
            AUTHOR = "Bababooie",
            GUID = "babaooie.plugins.greediershrines",
            VERSION = "1.0.0";

        public static ManualLogSource log;

        public GreedierShrines ()
        {
            log = Log;
        }

        public override void Load()
        {
            log.LogInfo($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony(GUID).PatchAll();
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
