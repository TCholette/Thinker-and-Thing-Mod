using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
    public class Defendest() : ThingCard(2, CardType.Skill, CardRarity.Token, TargetType.AllAllies)
    {
        protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10, ValueProp.Move)];
        protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(4);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            IEnumerable<Creature> enumerable = from c in base.CombatState.GetTeammatesOf(base.Owner.Creature)
                                               where c != null && c.IsAlive && c.IsPlayer
                                               select c;
            foreach (Creature item in enumerable)
            {
                await CreatureCmd.GainBlock(item, base.DynamicVars.Block, cardPlay);
            }
        }

        public static IEnumerable<Defendest> Create(Player owner, int amount, ICombatState combatState)
        {
            List<Defendest> list = new List<Defendest>();
            for (int i = 0; i < amount; i++)
            {
                list.Add(combatState.CreateCard<Defendest>(owner));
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

            List<CardModel> defendests = new List<CardModel>();
            for (int i = 0; i < count; i++)
            {
                defendests.Add(combatState.CreateCard<Defendest>(owner));
            }

            await CardPileCmd.AddGeneratedCardsToCombat(defendests, pileType, creator ?? owner);
            return defendests;
        }
    }
}
