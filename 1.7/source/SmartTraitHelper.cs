using RimWorld;
using Verse;

namespace SK_Smart_Weapon_Trait
{
    public static class SmartTraitHelper
    {
        public static bool HasSmartTrait(Thing equipment)
        {
            return equipment != null
                && equipment.TryGetComp(out CompUniqueWeapon comp)
                && comp.TraitsListForReading.Contains(WeaponTraitDefOf.SK_Smart);
        }

        // Cell targets are left to the vanilla shot path (no Thing to guarantee a hit on).
        public static void ApplySmartAim(ref LocalTargetInfo usedTarget, LocalTargetInfo intendedTarget, ref ProjectileHitFlags hitFlags, Thing equipment)
        {
            if (!intendedTarget.HasThing || !HasSmartTrait(equipment))
            {
                return;
            }
            usedTarget = intendedTarget;
            hitFlags = ProjectileHitFlags.IntendedTarget;
        }
    }
}
