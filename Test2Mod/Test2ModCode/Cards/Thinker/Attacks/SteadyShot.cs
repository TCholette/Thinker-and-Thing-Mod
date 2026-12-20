using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThinkerCardPool))]
    public class SteadyShot() : ThinkerCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        protected override bool ShouldGlowGoldInternal => base.Owner.Creature.Block > 0;
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(6, ValueProp.Move),
            new CardsVar(2)
        ];
        protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(3);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

            if (base.Owner.Creature.Block > 0)
            {
                await CardPileCmd.Draw(choiceContext, this.DynamicVars.Cards.BaseValue, base.Owner);
            }
        }
    }
}