using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets;
using Il2CppInterop.Runtime;
using System;
using System.Reflection;
using UnityEngine;

namespace ExpChanger
{
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class Plugin : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony(GUID);
        public const string
            MODNAME = "TestPatch",
            AUTHOR = "Bababooie",
            GUID = $"bababooie.plugins.testpatchplugin",
            VERSION = "1.0.0";

        public Plugin()
        {
            log = Log;
        }

        public override void Load()
        {
            log.LogInfo("TestPatch loaded!");

            // Patch all Harmony methods
            new Harmony(GUID).PatchAll();
        }

        public static ManualLogSource log;


        [HarmonyPatch]
        private static class GameManager_StartPatch
        {
            static MethodBase TargetMethod()
            {
                var gmType = AccessTools.TypeByName("GameManager");
                return AccessTools.Method(gmType, "Start");
            }

            static void Postfix()
            {
                if (TryGetMaxXpMultiplier(out var current))
                   log.LogInfo($"Current PlayerXp.maxXpMultiplier = {current}");
                else
                    log.LogWarning("Could not read PlayerXp.maxXpMultiplier");

                if (TrySetMaxXpMultiplier(3000f))
                   log.LogInfo("Set PlayerXp.maxXpMultiplier = 3000");
                else
                    log.LogWarning("Failed to set PlayerXp.maxXpMultiplier");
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

            static void Postfix ()
            {
                log.LogInfo("Laser beam attack started!");
            }
        }

        // ===== IL2CPP static-field helpers =====

        // Reads PlayerXp.maxXpMultiplier (static float) via IL2CPP
        private static bool TryGetMaxXpMultiplier(out float value)
        {
            value = default;

            IntPtr klass = Il2CppClassPointerStore<PlayerXp>.NativeClassPtr;
            if (klass == IntPtr.Zero) return false;

            IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(klass, "maxXpMultiplier");
            if (field == IntPtr.Zero) return false;

            unsafe
            {
                float tmp = 0f;
                IL2CPP.il2cpp_field_static_get_value(field, &tmp); // expects void*
                value = tmp;
            }
            return true;
        }

        // Writes PlayerXp.maxXpMultiplier (static float) via IL2CPP
        private static bool TrySetMaxXpMultiplier(float newValue)
        {
            IntPtr klass = Il2CppClassPointerStore<PlayerXp>.NativeClassPtr;
            if (klass == IntPtr.Zero) return false;

            IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(klass, "maxXpMultiplier");
            if (field == IntPtr.Zero) return false;

            unsafe
            {
                float tmp = newValue;
                IL2CPP.il2cpp_field_static_set_value(field, &tmp); // expects void*
            }
            return true;
        }
    }
}