using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
[Pool(typeof(ThingCardPool))]
    public class Burden() : ThingCard(1, CardType.Power, CardRarity.Uncommon, TargetType.AnyAlly)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new PowerVar<BurdenPower>(3),
            new PowerVar<ProtectedPower>(6),
            ];
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);

            await PowerCmd.Apply<BurdenPower>(choiceContext, base.Owner.Creature, base.DynamicVars["BurdenPower"].BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<ProtectedPower>(choiceContext, cardPlay.Target, base.DynamicVars["ProtectedPower"].BaseValue, base.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["ProtectedPower"].UpgradeValueBy(3);
        }
    }
}
