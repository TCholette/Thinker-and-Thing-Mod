using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;

namespace Test2Mod.Test2ModCode.Cards
{
[Pool(typeof(TokenCardPool))]
    public class Scrap() : ThingCard(1, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new EnergyVar(1)];
        protected override void OnUpgrade() => this.DynamicVars.Cards.UpgradeValueBy(1);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        }
        public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
        {
            if (card == this && base.CombatState != null)
            {
                int playCount = await GeneratePlayCount(base.CombatState, null);
                for (int i = 0; i < playCount; i++)
                {
                    await PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner);
                    await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
                }
            }
        }

        public static IEnumerable<Scrap> Create(Player owner, int amount, ICombatState combatState)
        {
            List<Scrap> list = new List<Scrap>();
            for (int i = 0; i < amount; i++)
            {
                list.Add(combatState.CreateCard<Scrap>(owner));
            }

            return list;
        }
        public static async Task<IEnumerable<CardModel>> CreateInPile(Player owner, int count, PileType pileType, ICombatState combatState, Player? creator = null)
        {
            if (count == 0)
            {
                return Array.Empty<CardModel>();
            }

            if (CombatManager.Instance.IsOverOrEnding)
            {
                return Array.Empty<CardModel>();
            }

            List<CardModel> scraps = new List<CardModel>();
            for (int i = 0; i < count; i++)
            {
                scraps.Add(combatState.CreateCard<Scrap>(owner));
            }

            await CardPileCmd.AddGeneratedCardsToCombat(scraps, pileType, creator ?? owner);
            return scraps;
        }
    }
}
