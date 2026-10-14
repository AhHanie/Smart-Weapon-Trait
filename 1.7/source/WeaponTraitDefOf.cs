using RimWorld;

namespace SK_Smart_Weapon_Trait
{
    [DefOf]
    public class WeaponTraitDefOf
    {
        public static WeaponTraitDef SK_Smart;
        static WeaponTraitDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WeaponTraitDefOf));
        }
    }
}
