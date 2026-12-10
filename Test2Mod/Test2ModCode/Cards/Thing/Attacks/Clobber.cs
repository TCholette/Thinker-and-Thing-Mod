using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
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
    public class Clobber() : ThingCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(6, ValueProp.Move),
            new CalculationBaseVar(6m),
            new ExtraDamageVar(0m),
            new CalculatedDamageVar(ValueProp.Move).WithMultiplier((CardModel _, Creature? target) => 1),
            new IntVar("DamageRequirement", 12),
            new RepeatVar(2),
        ];
        protected override void OnUpgrade()
        {
            base.DynamicVars.Damage.UpgradeValueBy(3);
            base.DynamicVars["DamageRequirement"].UpgradeValueBy(6);
            base.DynamicVars.Repeat.UpgradeValueBy(1);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);
            int hitCounts = 1;
            if(base.DynamicVars.CalculatedDamage.BaseValue >= base.DynamicVars["DamageRequirement"].BaseValue)
            {
                hitCounts = (int)base.DynamicVars.Repeat.BaseValue;
            }

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCounts)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

        }
    }
}