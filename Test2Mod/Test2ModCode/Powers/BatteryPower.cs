using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using Test2Mod.Test2ModCode.Extensions;

namespace Test2Mod.Test2ModCode.Powers
{
    public class BatteryPower : CustomPowerModel {
        private static (Creature? crature, decimal amount) _highestBatteryCurrent = new(null, 0);
        public static (Creature? crature, decimal amount) HighestBatteryCurrent { get { return _highestBatteryCurrent; } }
        private static (Creature? crature, decimal amount) _lowestNonZeroBatteryCurrent = new(null, 1000);
        public static (Creature? crature, decimal amount) LowestBatteryCurrent { get { return _lowestNonZeroBatteryCurrent; } }
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<MaxBatteryPower>()];
        public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
        public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (base.Owner.Player?.PlayerCombatState?.TurnNumber <= 1)
            {
                _highestBatteryCurrent = new(null, 0);
                _lowestNonZeroBatteryCurrent = new(null, 100);
            }
            if (participants.Contains(base.Owner))
            {
                Flash();
                if (base.Owner.IsAlive)
                {
                    await PowerCmd.Decrement(this);
                    decimal amount = base.Owner.GetPowerAmount<BatteryPower>();
                }
                else
                {
                    await Cmd.CustomScaledWait(0.1f, 0.25f);
                }
            }
        }
        public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
        {
            if (amount > 0)
            {
                if (base.Owner.GetPowerAmount<MaxBatteryPower>() == 0)
                {
                    await PowerCmd.Apply<MaxBatteryPower>(choiceContext, base.Owner, 1, base.Owner, null);
                }
                else if (base.Amount > base.Owner.GetPowerAmount<MaxBatteryPower>())
                {
                    decimal chargeAmount = base.Owner.GetPowerAmount<MaxBatteryPower>();
                    power.SetAmount((int)chargeAmount);
                }


                if (base.Amount > _highestBatteryCurrent.amount)
                {
                    _highestBatteryCurrent = new(base.Owner, base.Owner.GetPowerAmount<BatteryPower>());
                }
            }


            if (amount < 0)
            {
                if (base.Amount <= 0)
                {
                    _lowestNonZeroBatteryCurrent = new(null, 0);
                }
                else if (base.Amount < _lowestNonZeroBatteryCurrent.amount)
                {
                    _lowestNonZeroBatteryCurrent = new(base.Owner, amount);
                }
                if (base.Owner == _highestBatteryCurrent.crature)
                {
                    _highestBatteryCurrent.amount--;
                }
            }
        }
    }
}