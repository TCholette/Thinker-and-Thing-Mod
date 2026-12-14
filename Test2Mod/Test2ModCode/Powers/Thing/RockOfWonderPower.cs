using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Cards;
using Test2Mod.Test2ModCode.Extensions;
using Test2Mod.Test2MThingCodeodCode.Powers;
using static BaseLib.Utils.BetaMainCompatibility;


namespace Test2Mod.Test2ModCode.Powers
{
    public class RockOfWonderPower : ThingPower
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [
            HoverTipFactory.Static(StaticHoverTip.Transform),
            HoverTipFactory.FromCard<UltimateDefend>(),
            HoverTipFactory.FromCard<Defendest>(),
        ];
        private int index = 0;
        public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
        public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;


        public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
        {
            if (player != base.Owner.Player)
            {
                return;
            }

            CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, base.Amount);
            List<CardModel> list = (await CardSelectCmd.FromHand(choiceContext, player, prefs, null, this)).ToList();
            foreach (CardModel item in list)
            {
               // await CardCmd.TransformToRandom(item, player.RunState.Rng.CombatCardGeneration);

                CardModel cardModel2 = null;
                switch (index)
                {
                    case 0:
                        index = 1;
                        cardModel2 = base.CombatState.CreateCard<DefendThing>(base.Owner.Player);
                        break;
                    case 1:
                        index = 2;
                        cardModel2 = base.CombatState.CreateCard<UltimateDefend>(base.Owner.Player);
                        break;
                    case 2:
                        index = 0;
                        cardModel2 = base.CombatState.CreateCard<Defendest>(base.Owner.Player);
                        break;
                    default:
                        break;
                }

                if (cardModel2 != null)
                {
                    await CardCmd.Transform(item, cardModel2);
                }
            }
        }
    }
}