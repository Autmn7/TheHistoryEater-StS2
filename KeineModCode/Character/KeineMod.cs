using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.UI;
using BaseLib.Utils.NodeFactories;
using Godot;
using KeineMod.KeineModCode.Cards.Basic;
using KeineMod.KeineModCode.Extensions;
using KeineMod.KeineModCode.Relics;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace KeineMod.KeineModCode.Character;

public class KeineMod : PlaceholderCharacterModel
{
    public KeineMod() : base()
    {
        // Since human_form.tscn is tracked by CustomVisualPath, BaseLib auto-registers it.
        // We just manually tell BaseLib to bake the Hakutaku form at startup here:
        "visual/hakutaku_form.tscn".ScenePath().RegisterSceneForConversion<NCreatureVisuals>();
    }

    public const string CharacterId = "KeineMod";

    public static readonly Color Color = new("#00afaf");

    public override Color NameColor => Color;
    public override Color DreadNameColor => Color;
    public override Color DialogueColor => new("#006464");
    public override Color EnergyLabelOutlineColor => new("#004040");
    public override Color MapDrawingColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 75;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeKeine>(),
        ModelDb.Card<StrikeKeine>(),
        ModelDb.Card<StrikeKeine>(),
        ModelDb.Card<StrikeKeine>(),
        ModelDb.Card<DefendKeine>(),
        ModelDb.Card<DefendKeine>(),
        ModelDb.Card<DefendKeine>(),
        ModelDb.Card<DefendKeine>(),
        ModelDb.Card<TidesOfTime>(),
        ModelDb.Card<ManipulateHistory>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<OldScroll>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<KeineModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<KeineModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<KeineModPotionPool>();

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

    public override string CustomVisualPath => "visual/human_form.tscn".ScenePath();

    public override NCreatureVisuals CreateCustomVisuals()
    {
        var humanScene = GD.Load<PackedScene>(CustomVisualPath);
        var visuals = humanScene.Instantiate<NCreatureVisuals>();

        var hakuScene = GD.Load<PackedScene>("visual/hakutaku_form.tscn".ScenePath());
        var hakuNode = hakuScene.Instantiate();
        hakuNode.Name = "HakutakuFormNode";

        if (hakuNode is CanvasItem canvasHaku) canvasHaku.Visible = false;

        // Visuals are instantiated, linked together, an    d handed off straight to the engine 
        visuals.AddChild(hakuNode);

        return visuals;
    }

    public override CreatureAnimator GenerateAnimator(MegaSprite controller, Creature creature)
    {
        AnimState animState = new AnimState("idle_loop", true);
        AnimState state1 = new AnimState("hurt");
        AnimState state2 = new AnimState("die");
        state1.NextState = animState;
        state2.NextState = animState;
        CreatureAnimator animator = new CreatureAnimator(animState, controller);
        animator.AddAnyState("Idle", animState);
        animator.AddAnyState("Hit", state1);
        animator.AddAnyState("Dead", state2);
        return animator;
    }

    public override string CustomCharacterSelectBg => "select/character_select_bg_keine.tscn".ScenePath();

    public override string CustomEnergyCounterPath => "energy/energy_counter_keine.tscn".ScenePath();
    public override string CustomRestSiteAnimPath => "rest/rest_site_keine.tscn".ScenePath();
    public override string CustomMerchantAnimPath => "merchant/merchant_keine.tscn".ScenePath();
    public override string CustomTrailPath => "card_trail/card_trail_keine.tscn".ScenePath();

    public override string CustomIconTexturePath => "character_icon_keine.png".CharacterUiPath();
    public override string CustomIconOutlineTexturePath => "character_icon_outline_keine.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_keine.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_keine_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_keine.png".CharacterUiPath();

    public override string CustomArmPointingTexturePath => "keine_point.png".CharacterUiPath();
    public override string CustomArmRockTexturePath => "keine_rock.png".CharacterUiPath();
    public override string CustomArmPaperTexturePath => "keine_paper.png".CharacterUiPath();
    public override string CustomArmScissorsTexturePath => "keine_scissors.png".CharacterUiPath();

    public override string CustomCharacterSelectTransitionPath => "keine_transition_mat.tres".CharacterUiPath();

    //public override string CustomAttackSfx => null;
    //public override string CustomCastSfx => null;
    //public override string CustomDeathSfx => null;
    public override string CharacterSelectSfx => "page_turn_sfx.wav".SoundEffectPath();
    public override string CharacterTransitionSfx => "hyoshigi.wav".SoundEffectPath();

    public override RelicIconData CustomYummyCookie => new("yummy_cookie_keine.png".BigRelicImagePath(), "yummy_cookie_keine.png".RelicImagePath(), "relic_outline.png".RelicImagePath());
}