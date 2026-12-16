using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
[Pool(typeof(ThingCardPool))]
    public class BruteForm() : ThingCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
            foreach (var c in base.Owner.PlayerCombatState.AllCards)
            {
                if (c.Tags.Contains(CardTag.Defend))
                {
                    if (c.Enchantment is Swift swift)
                    {
                        swift.Status = MegaCrit.Sts2.Core.Entities.Enchantments.EnchantmentStatus.Normal;
                    }
                    else if (c.Enchantment == null)
                    {
                        CardCmd.Enchant<Swift>(c, 1);
                    }
                }
            }


            await PowerCmd.Apply<BruteFormPower>(choiceContext, base.Owner.Creature, 1, cardPlay.Target, this);
        }

        protected override void OnUpgrade()
        {
            RemoveKeyword(CardKeyword.Ethereal);
        }
    }
}
