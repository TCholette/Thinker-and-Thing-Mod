using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThingCardPool))]
    public class Fortify() : ThingCard(1, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Defendest>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            IEnumerable<CardModel> enumerable = await Defendest.CreateInPile(base.Owner, base.DynamicVars.Cards.IntValue, PileType.Hand, base.Owner.Creature.CombatState);

            if (!base.IsUpgraded)
            {
                return;
            }

            foreach (CardModel item in enumerable)
            {
                CardCmd.Upgrade(item);
            }
        }
    }
}
