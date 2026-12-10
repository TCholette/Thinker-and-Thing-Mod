using BaseLib.Abstracts;
using Godot;
using Test2Mod.Test2ModCode.Extensions;

namespace Test2Mod.Test2ModCode.Character
{
    public class ThingPotionPool : CustomPotionPoolModel
    {
        public override Color LabOutlineColor => Thing.Color;


        public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
        public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    }
}