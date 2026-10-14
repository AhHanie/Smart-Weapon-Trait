using HarmonyLib;
using Verse;

namespace SK_Smart_Weapon_Trait
{
    public class Mod : Verse.Mod
    {
        public static Harmony instance;

        public Mod(ModContentPack content)
            : base(content)
        {
            instance = new Harmony("rimworld.sk.smartweapontrait");
            LongEventHandler.QueueLongEvent(Init, "Sk.Smart_Weapon_Trait.Init", doAsynchronously: true, null);
        }

        public void Init()
        {
            HarmonyPatcher.PatchAllVanillaMethods(instance);
        }
    }
}
