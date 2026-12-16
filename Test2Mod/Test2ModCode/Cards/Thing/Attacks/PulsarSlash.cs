using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
    public class PulsarSlash() : ThingCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount < base.DynamicVars["BatteryPower"].BaseValue;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount >= base.DynamicVars["BatteryPower"].BaseValue;
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BatteryPower>()];
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move), new PowerVar<BatteryPower>(3)];
        protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(3);
            this.DynamicVars["BatteryPower"].UpgradeValueBy(-1);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            if (BatteryPower.HighestBatteryCurrent.amount >= this.DynamicVars["BatteryPower"].BaseValue)
            {
                await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .WithHitCount(2)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
            }
        }
    }
}