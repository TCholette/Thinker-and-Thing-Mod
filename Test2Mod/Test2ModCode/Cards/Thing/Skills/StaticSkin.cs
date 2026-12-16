using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThingCardPool))]
    public class StaticSkin() : ThingCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount < base.DynamicVars["BatteryPower"].BaseValue;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount >= base.DynamicVars["BatteryPower"].BaseValue;
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BatteryPower>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new BlockVar(7, ValueProp.Move),
            new PowerVar<BatteryPower>(3),
            ];
        protected override void OnUpgrade() => this.DynamicVars["BatteryPower"].UpgradeValueBy(-1);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            if (BatteryPower.HighestBatteryCurrent.amount >= this.DynamicVars["BatteryPower"].BaseValue)
            {
                await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            }
        }
    }
}
