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
    public class ChargedDefend() : ThingCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyAlly)
    {
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount < base.DynamicVars["DrainAmount"].BaseValue;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount >= base.DynamicVars["DrainAmount"].BaseValue;
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new BlockVar(12, ValueProp.Move),
            new DynamicVar("DrainAmount", 1).WithTooltip("TEST2MOD-DRAIN_TARGET")
        ];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BatteryPower>()];
        protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
        protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(4);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {

            if (cardPlay.Target.GetPowerAmount<BatteryPower>() >= this.DynamicVars["DrainAmount"].BaseValue)
            {
                await PowerCmd.Apply<BatteryPower>(choiceContext, cardPlay.Target, -base.DynamicVars["DrainAmount"].BaseValue, base.Owner.Creature, this);

                await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            }
        }
    }
}
