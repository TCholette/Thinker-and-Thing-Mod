using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThinkerCardPool))]
    public class JunkSlash() : ThinkerCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Scrap>()];
        protected override bool ShouldGlowRedInternal => PileType.Hand.GetPile(base.Owner).Cards.Count((CardModel c) => c is Scrap) <= 0;
        protected override bool ShouldGlowGoldInternal => PileType.Hand.GetPile(base.Owner).Cards.Count((CardModel c) => c is Scrap) > 0;
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(10, ValueProp.Move),
            new CardsVar(1),
        ];
        protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(5);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {

            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            List<Scrap> list = PileType.Hand.GetPile(base.Owner).Cards.OfType<Scrap>().ToList();
            if (list.Count < base.DynamicVars.Cards.BaseValue)
            {
                return;
            }

            list.StableShuffle(base.Owner.RunState.Rng.CombatCardSelection);

            int num = base.DynamicVars.Cards.IntValue;
            num = Math.Min(num, list.Count);

            foreach (Scrap item in list.Take(num))
            {
                await CardCmd.Exhaust(new ThrowingPlayerChoiceContext(), item);
                await PowerCmd.Apply<BatteryPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, base.DynamicVars["BatteryPower"].BaseValue, base.Owner.Creature, this);
            }

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }
    }
}