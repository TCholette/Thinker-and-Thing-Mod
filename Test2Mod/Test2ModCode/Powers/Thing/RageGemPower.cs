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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Cards;
using Test2Mod.Test2ModCode.Extensions;
using Test2Mod.Test2MThingCodeodCode.Powers;

namespace Test2Mod.Test2ModCode.Powers
{
public class RageGemPower : ThingPower
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<TauntPower>()];
        public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
        public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;
        public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (!props.IsPoweredAttack())
            {
                return 1m;
            }

            if (cardSource == null)
            {
                return 1m;
            }

            if (dealer != base.Owner && !base.Owner.Pets.Contains<Creature>(dealer))
            {
                return 1m;
            }

            if (target == null || !target.HasPower<TauntPower>())
            {
                return 1m;
            }

            return 1m + (decimal)base.Amount / 100m;
        }
    }
}