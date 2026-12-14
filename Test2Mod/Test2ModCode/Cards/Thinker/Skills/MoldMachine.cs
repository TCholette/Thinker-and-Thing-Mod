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

namespace Test2Mod.Test2ModCode.Cards
{
    [Pool(typeof(ThinkerCardPool))]
    public class MoldMachine() : ThinkerCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Contraption>(),];
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new BlockVar(7, ValueProp.Move),
            new DynamicVar("TinkerAmount", 3).WithTooltip("TEST2MOD-TINKER")
        ];
        protected override void OnUpgrade()
        {
            this.DynamicVars.Block.UpgradeValueBy(3);
            this.DynamicVars["TinkerAmount"].UpgradeValueBy(1);
        }

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            await Contraption.Tinker(base.DynamicVars["TinkerAmount"].BaseValue, this.Owner, this);
        }
    }
}
