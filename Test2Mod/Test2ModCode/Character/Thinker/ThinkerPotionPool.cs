using BaseLib.Abstracts;
using Godot;
using Test2Mod.Test2ModCode.Extensions;

namespace Test2Mod.Test2ModCode.Character
{
    public class ThinkerPotionPool : CustomPotionPoolModel
    {
        public override Color LabOutlineColor => Thinker.Color;


        public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
        public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    }
}