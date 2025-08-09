using HarmonyLib;
using System.Reflection;
using Verse;

namespace SK_Smart_Weapon_Trait
{
    public class HarmonyPatcher
    {
        public static void PatchAllVanillaMethods(Harmony instance)
        {
            // Verb_LaunchProjectile.TryCastShot
            MethodInfo tryCastShotMethod = AccessTools.Method(typeof(Verb_LaunchProjectile), "TryCastShot");
            HarmonyMethod tryCastShotTranspiler = new HarmonyMethod(typeof(Patches).GetMethod("TryCastShotTranspiler"));
            instance.Patch(tryCastShotMethod, null, null, tryCastShotTranspiler);
        }
    }
}
