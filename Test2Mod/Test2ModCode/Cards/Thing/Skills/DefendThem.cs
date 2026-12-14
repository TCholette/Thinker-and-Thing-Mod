using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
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

    public class DefendThem() : ThingCard(0, CardType.Skill, CardRarity.Basic, TargetType.AnyAlly)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [/*HoverTipFactory.Static(DefendThem.RequireCharge), */HoverTipFactory.FromPower<BatteryPower>()];
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount < base.DynamicVars["DrainAmount"].BaseValue;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount >= base.DynamicVars["DrainAmount"].BaseValue;
        protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new BlockVar(6, ValueProp.Move),
            new DynamicVar("DrainAmount", 1).WithTooltip("TEST2MOD-DRAIN_TARGET")
        ];
        protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            if (cardPlay.Target.GetPowerAmount<BatteryPower>() >= base.DynamicVars["DrainAmount"].BaseValue)
            {
                await CreatureCmd.GainBlock(cardPlay.Target, base.DynamicVars.Block, cardPlay);
                //await CardPileCmd.Draw(choiceContext, Owner);
                await PowerCmd.Apply<BatteryPower>(choiceContext, cardPlay.Target, -base.DynamicVars["DrainAmount"].BaseValue, base.Owner.Creature, this);
            }
        }
    }
}
