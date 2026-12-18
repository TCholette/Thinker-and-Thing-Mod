using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Test2Mod.Test2ModCode.Character;
using Test2Mod.Test2ModCode.Powers;
using Test2Mod.Test2MThingCodeodCode.Powers;

namespace Test2Mod.Test2ModCode.Cards
{


[Pool(typeof(TokenCardPool))]
    public class Contraption() : ThingCard(1, CardType.Power, CardRarity.Token, TargetType.Self)
    {
        protected override bool ShouldGlowRedInternal => base.DynamicVars.Repeat.BaseValue <= base.Owner.Creature.GetPowerAmount<EnginePower>();
        protected override bool ShouldGlowGoldInternal => base.DynamicVars.Repeat.BaseValue > base.Owner.Creature.GetPowerAmount<EnginePower>();
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<EnginePower>()];
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
        public bool CreatedThroughTinker;
        public event Action? OnTinker;
        protected override IEnumerable<DynamicVar> CanonicalVars => [new RepeatVar(3)];
        protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            decimal increaseAmount = (decimal)MathF.Max(0, (float)(base.DynamicVars.Repeat.BaseValue - base.Owner.Creature.GetPowerAmount<EnginePower>()));
            await PowerCmd.Apply<EnginePower>(choiceContext, base.Owner.Creature, increaseAmount, base.Owner.Creature, this);
        }

        public void AfterTinker()
        {
            this.OnTinker?.Invoke();
        }

        public void AddAmount(decimal amount)
        {
            base.DynamicVars.Repeat.BaseValue += amount;
        }
        public static void IncreaseContraptionAmount(decimal amount, Player player)
        {
            List<Contraption> list = GetContraptions(player, includeExhausted: true).ToList();
            foreach (Contraption item in list)
            {
                item.AddAmount(amount);
                item.AfterTinker();
                //PlayCombatRoomForgeVfx(player, item);
            }

            //PreviewSovereignBlade(list);
        }

        public static async Task<IEnumerable<Contraption>> Tinker(decimal amount, Player player, AbstractModel? source)
        {
            if (CombatManager.Instance.IsOverOrEnding)
            {
                return Array.Empty<Contraption>();
            }

            List<Contraption> contraptions = GetContraptions(player, includeExhausted: false).ToList();
            if (contraptions.Count == 0)
            {
                Contraption contraption = player.Creature.CombatState.CreateCard<Contraption>(player);
                contraption.CreatedThroughTinker = true;
                await CardPileCmd.AddGeneratedCardToCombat(contraption, PileType.Hand, player);
                contraptions.Add(contraption);
            }

            IncreaseContraptionAmount(amount, player);
            //await Hook.AfterForge(player.Creature.CombatState, amount, player, source);???


            List<PowerModel> allPowers = new(player.Creature.Powers);
            //Test for Electric Engine, might not work.
            foreach (PowerModel power in allPowers)
            {
                if (power is ThinkerPower thinkerPower)
                {
                    await thinkerPower.AfterTinker();
                }
            }

            return contraptions;
        }
        public static IEnumerable<Contraption> GetContraptions(Player player, bool includeExhausted)
        {
            return player.PlayerCombatState.AllCards.Where(delegate (CardModel c)
            {
                if (!c.IsDupe)
                {
                    if (!includeExhausted)
                    {
                        CardPile? pile = c.Pile;
                        if (pile == null)
                        {
                            return true;
                        }

                        return pile.Type != PileType.Exhaust;
                    }

                    return true;
                }

                return false;
            }).OfType<Contraption>();
        }
    }
}
