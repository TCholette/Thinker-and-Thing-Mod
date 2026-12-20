using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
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
[Pool(typeof(ThinkerCardPool))]
    public class Experiment() : ThinkerCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        protected override bool ShouldGlowRedInternal => PileType.Hand.GetPile(base.Owner).Cards.Count((CardModel c) => c is Scrap) <= 0;
        protected override bool ShouldGlowGoldInternal => PileType.Hand.GetPile(base.Owner).Cards.Count((CardModel c) => c is Scrap) > 0;
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Scrap>(), HoverTipFactory.FromPower<BatteryPower>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BatteryPower>(1), new CardsVar(2)];
        protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            List<Scrap> list = PileType.Hand.GetPile(base.Owner).Cards.OfType<Scrap>().ToList();
            if (list.Count == 0)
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
        }
    }
}
