using HarmonyLib;
using System.Reflection;
using Verse;

namespace SK_Smart_Weapon_Trait
{
    public class HarmonyPatcher
    {
        public static void PatchAllVanillaMethods(Harmony instance)
        {
            // Verb_LaunchProjectile.TryCastShot: infix on Projectile.Launch (see Patches)
            MethodInfo tryCastShot = AccessTools.Method(typeof(Verb_LaunchProjectile), "TryCastShot");
            MethodInfo launch = AccessTools.Method(typeof(Projectile), nameof(Projectile.Launch), Patches.LaunchParameterTypes);
            if (tryCastShot == null || launch == null)
            {
                Log.Error("[SK_Smart_Weapon_Trait] Could not resolve Verb_LaunchProjectile.TryCastShot or Projectile.Launch; smart trait disabled.");
                return;
            }

            int launchCalls = 0;
            foreach (CodeInstruction code in PatchProcessor.GetOriginalInstructions(tryCastShot))
            {
                if (code.Calls(launch))
                {
                    launchCalls++;
                }
            }
            if (launchCalls == 0)
            {
                Log.Error("[SK_Smart_Weapon_Trait] Verb_LaunchProjectile.TryCastShot no longer calls Projectile.Launch; smart trait disabled.");
                return;
            }

            instance.CreateClassProcessor(typeof(Patches)).Patch();
        }
    }
}
