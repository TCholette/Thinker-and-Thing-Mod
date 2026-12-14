using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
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

            await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
            await using AttackContext attackContext = await AttackCommand.CreateContextAsync(base.CombatState, choiceContext, cardPlay);

            IEnumerable<DamageResult> enumerable = await CreatureCmd.Damage(choiceContext, cardPlay.Target, base.DynamicVars.Damage, base.Owner.Creature, this, cardPlay);
            attackContext.AddHit(enumerable);
            int sum = 0;
            foreach (DamageResult item in enumerable)
            {
                sum += item.TotalDamage;
            }
            if (sum > base.DynamicVars["DamageRequirement"].BaseValue)
            {
                for (int i = 0; i < base.DynamicVars.Repeat.BaseValue - 1; i++)
                {
                    await CreatureCmd.Damage(choiceContext, cardPlay.Target, base.DynamicVars.Damage, base.Owner.Creature, this, cardPlay);
                }
            }
        }
    }
}