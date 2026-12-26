using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
[Pool(typeof(ThinkerCardPool))]
    public class ExtraJuice() : ThinkerCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BatteryPower>(), HoverTipFactory.FromPower<MaxBatteryPower>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<MaxBatteryPower>(2)];
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);

            await PowerCmd.Apply<MaxBatteryPower>(choiceContext, base.Owner.Creature, base.DynamicVars["MaxBatteryPower"].BaseValue, cardPlay.Target, this);
        }

        protected override void OnUpgrade()
        {
            DynamicVars["MaxBatteryPower"].BaseValue += 1;
        }
    }
}
