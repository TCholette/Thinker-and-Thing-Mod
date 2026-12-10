using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
[Pool(typeof(ThinkerCardPool))]
    public class Annoy() : ThinkerCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [
            HoverTipFactory.FromPower<TauntPower>(),HoverTipFactory.FromPower<VulnerablePower>()
        ];
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(1, ValueProp.Move), 
            new PowerVar<TauntPower>(2m), 
            new PowerVar<VulnerablePower>(1m)
        ];

        protected override void OnUpgrade() {
            this.DynamicVars["TauntPower"].UpgradeValueBy(1);
            this.DynamicVars["VulnerablePower"].UpgradeValueBy(1);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

            await PowerCmd.Apply<TauntPower>(choiceContext, cardPlay.Target, base.DynamicVars["TauntPower"].BaseValue, this.Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, base.DynamicVars["VulnerablePower"].BaseValue, this.Owner.Creature, this);
        }
    }
}