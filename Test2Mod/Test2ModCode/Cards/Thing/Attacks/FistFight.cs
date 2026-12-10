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
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
    /// <summary>
    /// My first strike! I'm striking it!
    /// </summary>
[Pool(typeof(ThingCardPool))]
    public class FistFight() : ThingCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<TauntPower>(), HoverTipFactory.FromPower<StrengthPower>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(6, ValueProp.Move),
             //Temp strength
            new PowerVar<StrengthPower>(2m),
        ];
        protected override void OnUpgrade() {
            this.DynamicVars.Damage.UpgradeValueBy(3);
            this.DynamicVars["StrengthPower"].UpgradeValueBy(1);
        }
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            int tauntValue = (int)(base.DynamicVars["StrengthPower"].BaseValue * cardPlay.Target.GetPowerAmount<TauntPower>());

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

            //Switch with fistFightPower
            await PowerCmd.Apply<FeedingFrenzyPower>(choiceContext, base.Owner.Creature, tauntValue , base.Owner.Creature, this);
        }
    }
}