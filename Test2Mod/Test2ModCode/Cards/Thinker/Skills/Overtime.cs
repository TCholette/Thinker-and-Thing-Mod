using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test2Mod.Test2ModCode.Character;

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThinkerCardPool))]
    public class Overtime() : ThinkerCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Contraption>(),];
        protected override bool HasEnergyCostX => true;
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DynamicVar("TinkerAmount", 5).WithTooltip("TEST2MOD-TINKER")
        ];
        protected override void OnUpgrade()
        {
            this.DynamicVars["TinkerAmount"].UpgradeValueBy(2);
        }
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
            int xValue = ResolveEnergyXValue();
            for (int i = 0; i < xValue; i++)
            {
                await Contraption.Tinker(base.DynamicVars["TinkerAmount"].BaseValue, base.Owner, this);
            }
        }
    }
}
