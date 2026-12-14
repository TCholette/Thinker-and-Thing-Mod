using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{
[Pool(typeof(ThingCardPool))]
    public class Outburst() : ThingCard(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
        protected override bool ShouldGlowRedInternal => BatteryPower.HighestBatteryCurrent.amount == 0 || BatteryPower.HighestBatteryCurrent.amount < BatteryPower.HighestBatteryCurrent.crature.GetPower<MaxBatteryPower>().Amount;
        protected override bool ShouldGlowGoldInternal => BatteryPower.HighestBatteryCurrent.amount != 0 && BatteryPower.HighestBatteryCurrent.amount >= BatteryPower.HighestBatteryCurrent.crature.GetPower<MaxBatteryPower>().Amount;
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(26, ValueProp.Move)];

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BatteryPower>(), HoverTipFactory.FromPower<MaxBatteryPower>()];

        protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(4);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            bool fulfillsCondition = false;
            Creature? bigBatteryHolder = BatteryPower.HighestBatteryCurrent.crature;
            if(bigBatteryHolder != null) {
                decimal maxBattery = bigBatteryHolder.GetPowerAmount<MaxBatteryPower>();
                decimal currentHighest = BatteryPower.HighestBatteryCurrent.amount;
                fulfillsCondition = maxBattery <= currentHighest;
            }
            if (fulfillsCondition) {
                await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                    .FromCard(this, cardPlay)
                    .TargetingAllOpponents(base.CombatState)
                    .WithHitFx(VfxCmd.slashPath)
                    .Execute(choiceContext);
            }
            
        }
    }
}