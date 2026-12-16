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

    public class SelfPreservation() : ThingCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount < 1;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount >= 1;
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new BlockVar(20, ValueProp.Move),
            new DynamicVar("DrainAmount", 1).WithTooltip("TEST2MOD-DRAIN_TARGET")
        ];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [/*HoverTipFactory.Static(DefendThem.RequireCharge), */HoverTipFactory.FromPower<BatteryPower>()];
        protected override void OnUpgrade()
        {
            CardCmd.ApplyKeyword(this, CardKeyword.Retain);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {

            if (BatteryPower.HighestBatteryCurrent.amount >= 1)
            {
                await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);

                await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);

                if (CombatState?.Allies.Count != 0)
                {
                    IEnumerable<Creature> enumerable = from c in base.CombatState?.GetTeammatesOf(base.Owner.Creature)
                                                       where c != null && c.IsAlive && c.IsPlayer
                                                       select c;
                    foreach (Creature teammate in enumerable)
                    {
                        if (teammate != this.Owner.Creature)
                        {
                            await PowerCmd.Apply<BatteryPower>(choiceContext, teammate, -base.DynamicVars["DrainAmount"].BaseValue, base.Owner.Creature, this);
                        }
                    }
                }
            }
        }
    }
}
