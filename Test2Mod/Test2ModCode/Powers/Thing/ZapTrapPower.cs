using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Extensions;
using Test2Mod.Test2MThingCodeodCode.Powers;

namespace Test2Mod.Test2ModCode.Powers
{
public class ZapTrapPower : ThingPower
    {
        //Loads from Test2Mod/images/powers/your_power.png
        public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
        public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

        /// <summary>
        /// Whether this power is a buff or debuff.
        /// </summary>
        public override PowerType Type => PowerType.Buff;

        /// <summary>
        /// How this power stacks if reapplied. Counter is the most common type, where applying the power again just
        /// adds to the amount. Single means the power does not stack, like Barricade. None functions identically to
        /// Single, but you're suggested to use Single as it is more explicit about how it will work.
        /// </summary>
        public override PowerStackType StackType => PowerStackType.Single;

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (participants.Contains(base.Owner))
            {
                Flash();
                Creature creature = base.Owner.Player.RunState.Rng.CombatTargets.NextItem(base.CombatState.HittableEnemies);
                if (creature != null)
                {
                    await CreatureCmd.Stun(creature);
                }
            }
        }
    }
}