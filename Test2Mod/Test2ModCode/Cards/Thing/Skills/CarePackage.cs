using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
    public class CarePackage() : ThingCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Scrap>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
        protected override void OnUpgrade()
        {
            this.DynamicVars.Cards.UpgradeValueBy(1);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            if (CombatState?.Allies.Count != 0)
            {
                IEnumerable<Creature> enumerable = from c in base.CombatState?.GetTeammatesOf(base.Owner.Creature)
                                                   where c != null && c.IsAlive && c.IsPlayer
                                                   select c;
                foreach (Creature teammate in enumerable)
                {
                    if (teammate != this.Owner.Creature)
                    {
                        for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
                        {
                            await Scrap.CreateInPile(teammate.Player, 1, PileType.Hand, base.CombatState);
                            await Cmd.Wait(0.1f);
                        }
                    }
                }
            }
        }
    }
}

