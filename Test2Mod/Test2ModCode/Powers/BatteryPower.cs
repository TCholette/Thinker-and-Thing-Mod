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
using Test2Mod.Test2ModCode.Extensions;

namespace Test2Mod.Test2ModCode.Powers
{
public class BatteryPower : CustomPowerModel
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<MaxBatteryPower>()];
        public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
        public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (participants.Contains(base.Owner))
            {
                Flash();
                if (base.Owner.IsAlive)
                {
                    await PowerCmd.Decrement(this);
                }
                else
                {
                    await Cmd.CustomScaledWait(0.1f, 0.25f);
                }
            }
        }
        public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
        {
            if (base.Owner.GetPowerAmount<MaxBatteryPower>() == 0)
            {
                await PowerCmd.Apply<MaxBatteryPower>(choiceContext, base.Owner, 1, base.Owner, null);
            } else if(base.Owner.GetPowerAmount<BatteryPower>() > base.Owner.GetPowerAmount<MaxBatteryPower>())
            {
                power.SetAmount(base.Owner.GetPowerAmount<MaxBatteryPower>());
            }
        }
    }
}