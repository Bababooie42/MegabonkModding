using Assets.Scripts.Actors.Enemies;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.UnityEngine;
using BepInEx.Unity.IL2CPP.Utils;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Rewired.Internal.Localization;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

namespace ImprovedSpaceNoodle
{
    [BepInPlugin (GUID, MODNAME, VERSION)]
    public class Plugin : BasePlugin
    {
        private static readonly Harmony harmony = new Harmony (GUID);
        public const string
            MODNAME = "Improved Space Noodle",
            AUTHOR = "Bababooie",
            GUID = "bababooie.plugins.improvedspacenoodle",
            VERSION = "1.0.3";

        public Plugin ()
        {
            log = Log;
            test = this.AddComponent<Test> ();
            test.enabled = true;
        }

        public override void Load ()
        {
            log.LogInfo ($"{MODNAME} loaded!");
            // Patch all Harmony methods
            new Harmony (GUID).PatchAll ();
        }

        public static ManualLogSource log;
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
                __instance.dataManager.characterData.TryGetValue (ECharacter.TonyMcZoom, out CharacterData chara);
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
                chara.weapon = wep;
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