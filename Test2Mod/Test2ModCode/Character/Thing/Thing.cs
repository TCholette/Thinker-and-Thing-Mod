using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Test2Mod.Test2ModCode.Cards;
using Test2Mod.Test2ModCode.Extensions;
using Test2Mod.Test2ModCode.Relics;

namespace Test2Mod.Test2ModCode.Character
{
public class Thing : PlaceholderCharacterModel
    {
        public const string CharacterId = "The_Thing";

        public static readonly Color Color = new("66ffcc");

        public override Color NameColor => Color;
        public override CharacterGender Gender => CharacterGender.Neutral;
        public override int StartingHp => 90;

        public override NCreatureVisuals? CreateCustomVisuals()
        {
            return NodeFactory<NCreatureVisuals>.CreateFromScene(Path.Join(MainFile.ResPath, "scenes", "character_thing.tscn"));
        }
        public override string CustomCharacterSelectBg =>
            Path.Join(MainFile.ResPath, "scenes", "char_select_bg_thing.tscn");
        public override IEnumerable<CardModel> StartingDeck => [
            ModelDb.Card<StrikeThing>(),
            ModelDb.Card<StrikeThing>(),
            ModelDb.Card<StrikeThing>(),
            ModelDb.Card<StrikeThing>(),
            ModelDb.Card<StrikeThing>(),
            ModelDb.Card<DefendThing>(),
            ModelDb.Card<DefendThing>(),
            ModelDb.Card<DefendThing>(),
            ModelDb.Card<DefendThing>(),
            ModelDb.Card<DefendThem>()
        ];
        public override IReadOnlyList<RelicModel> StartingRelics =>
        [
            ModelDb.Relic<RageGem>()
        ];

        public override CardPoolModel CardPool => ModelDb.CardPool<ThingCardPool>();
        public override RelicPoolModel RelicPool => ModelDb.RelicPool<ThingRelicPool>();
        public override PotionPoolModel PotionPool => ModelDb.PotionPool<ThingPotionPool>();

        /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
            override all the other methods that define those assets. 
            These are just some of the simplest assets, given some placeholders to differentiate your character with. 
            You don't have to, but you're suggested to rename these images. */
        public override Control CustomIcon
        {
            get
            {
                var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
                icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
                return icon;
            }
        }
        public override string CustomIconTexturePath => "character_icon_thing.png".CharacterUiPath();
        public override string CustomCharacterSelectIconPath => "char_select_thing.png".CharacterUiPath();
        public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
        public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    }
}