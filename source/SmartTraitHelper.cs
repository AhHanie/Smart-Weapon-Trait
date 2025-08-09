using RimWorld;
using Verse;
using UnityEngine;

namespace SK_Smart_Weapon_Trait
{
    public class SmartTraitHelper
    {
        private static void LaunchProjectileSmart(Projectile projectile, Thing manningPawn, Vector3 drawPos, LocalTargetInfo currentTarget, bool preventFriendlyFire, Thing equipmentSource)
        {
            ProjectileHitFlags hitFlags = ProjectileHitFlags.IntendedTarget;
            if (currentTarget.Thing != null)
            {
                projectile.Launch(manningPawn, drawPos, currentTarget, currentTarget, hitFlags, preventFriendlyFire, equipmentSource);
            }
        }

        public static bool TryLaunchProjectileSmart(Projectile projectile, Thing manningPawn, Vector3 drawPos, LocalTargetInfo currentTarget, bool preventFriendlyFire, Thing equipmentSource)
        {
            CompUniqueWeapon comp = equipmentSource.TryGetComp<CompUniqueWeapon>();
            if (comp == null)
            {
                return false;
            }
            if (!comp.TraitsListForReading.Contains(WeaponTraitDefOf.SK_Smart))
            {
                return false;
            }
            LaunchProjectileSmart(projectile, manningPawn, drawPos, currentTarget, preventFriendlyFire, equipmentSource);
            return true;
        }
    }
}
