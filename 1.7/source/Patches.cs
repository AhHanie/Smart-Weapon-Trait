using HarmonyLib;
using UnityEngine;
using Verse;

namespace SK_Smart_Weapon_Trait
{
    // Harmony 3 infix patch: wraps every Projectile.Launch call inside Verb_LaunchProjectile.TryCastShot
    // (forced miss, wild miss, cover miss and the normal hit all end in one) and, for a smart weapon
    // aimed at a Thing, rewrites the arguments so the shot always goes at the intended target.
    [HarmonyPatch(typeof(Verb_LaunchProjectile), "TryCastShot")]
    public static class Patches
    {
        public static readonly System.Type[] LaunchParameterTypes =
        {
            typeof(Thing), typeof(Vector3), typeof(LocalTargetInfo), typeof(LocalTargetInfo),
            typeof(ProjectileHitFlags), typeof(bool), typeof(Thing), typeof(ThingDef)
        };

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Projectile), nameof(Projectile.Launch),
            typeof(Thing), typeof(Vector3), typeof(LocalTargetInfo), typeof(LocalTargetInfo),
            typeof(ProjectileHitFlags), typeof(bool), typeof(Thing), typeof(ThingDef))]
        public static void LaunchPrefix(ref LocalTargetInfo usedTarget, LocalTargetInfo intendedTarget, ref ProjectileHitFlags hitFlags, Thing equipment)
        {
            SmartTraitHelper.ApplySmartAim(ref usedTarget, intendedTarget, ref hitFlags, equipment);
        }
    }
}
