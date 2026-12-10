using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Extensions;

namespace Test2Mod.Test2ModCode.Potions
{
    [Pool(typeof(ThingPotionPool))]
    public abstract class ThingPotion : CustomPotionModel
    {
        public override string? CustomPackedImagePath =>
            $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
        public override string? CustomPackedOutlinePath =>
            $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
    }
}