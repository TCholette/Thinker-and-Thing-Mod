using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Extensions;
using Test2Mod.Test2ModCode.Powers;

namespace Test2Mod.Test2ModCode.Relics
{
[Pool(typeof(ThingRelicPool))]
    public class RageGem : ThinkerRelic
    {
        //public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<BetterStarter>();
        protected override IEnumerable<DynamicVar> CanonicalVars => [new ExtraDamageVar(50m)];
        public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

        public override RelicRarity Rarity => RelicRarity.Starter;

        protected override string PackedIconOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();
        protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();

        public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (participants.Contains(base.Owner.Creature) && base.Owner.PlayerCombatState.TurnNumber <= 1)
            {
                Flash();
                await PowerCmd.Apply<RageGemPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, base.DynamicVars.ExtraDamage.BaseValue, base.Owner.Creature, null);
            }
        }
    }

}