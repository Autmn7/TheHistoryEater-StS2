using BaseLib.Patches.Hooks;
using BaseLib.Utils;
using Godot;
using KeineMod.KeineModCode.Commands;
using KeineMod.KeineModCode.Extensions;
using KeineMod.KeineModCode.Powers;
using KeineMod.KeineModCode.Powers.Reincarnation.BaseGame;
using KeineMod.KeineModCode.Powers.Reincarnation.GensokyoSpire;
using KeineMod.KeineModCode.Powers.Reincarnation.TouhouAncients;
using KeineMod.KeineModCode.UIs;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace KeineMod.KeineModCode.Cards.Special;

[Pool(typeof(TokenCardPool))]
public class ReturningBridge : KeineModCard
{
    private string _reincarnation = "";

    public ReturningBridge() : base(1, CardType.Power, CardRarity.Token, TargetType.Self)
    {
        WithVar(new StringVar("Reincarnation"));
        WithTips(card => card is ReturningBridge bridge ? bridge.GetDynamicBossTips() : []);
        WithCostUpgradeBy(-1);
    }

    public override TargetType TargetType => !string.IsNullOrEmpty(SlayedBossIds) && (SlayedBossIds.Contains("CRUSHER") || SlayedBossIds.Contains("ROCKET") || SlayedBossIds.Contains("THE_INSATIABLE")) ? TargetType.AnyEnemy : TargetType.Self;

    public string SlayedBossIds { get; set; } = "";

    public string Reincarnation
    {
        get => _reincarnation;
        set
        {
            _reincarnation = value;
            if (DynamicVars.TryGetValue("Reincarnation", out var v) && v is StringVar s)
                s.StringValue = _reincarnation;
        }
    }

    /// <summary>
    /// Evaluates power tooltips on-demand every time the card UI is rendered.
    /// This keeps the card completely stateless and prevents toolkit leaks between runs.
    /// </summary>
    private IEnumerable<IHoverTip> GetDynamicBossTips()
    {
        if (string.IsNullOrEmpty(SlayedBossIds)) yield break;

        var ids = SlayedBossIds.Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var id in ids)
        {
            var dynamicTips = id switch
            {
                "CEREMONIAL_BEAST" => HoverTipFactory.FromPowerWithPowerHoverTips<OvergrowthCeremonialBeastPower>(),
                "KIN_PRIEST" => HoverTipFactory.FromPowerWithPowerHoverTips<OvergrowthKinPriestPower>(),
                "VANTOM" => HoverTipFactory.FromPowerWithPowerHoverTips<OvergrowthVantomPower>(),
                "WATERFALL_GIANT" => HoverTipFactory.FromPowerWithPowerHoverTips<UnderdocksWaterfallGiantPower>(),
                "SOUL_FYSH" => HoverTipFactory.FromPowerWithPowerHoverTips<UnderdocksSoulFyshPower>(),
                "LAGAVULIN_MATRIARCH" => HoverTipFactory.FromPowerWithPowerHoverTips<UnderdocksLagavulinMatriarchPower>(),
                "KNOWLEDGE_DEMON" => HoverTipFactory.FromPowerWithPowerHoverTips<HiveKnowledgeDemonPower>(),
                "CRUSHER" => HoverTipFactory.FromPowerWithPowerHoverTips<HiveCrusherPower>(),
                "ROCKET" => HoverTipFactory.FromPowerWithPowerHoverTips<HiveRocketPower>(),
                "THE_INSATIABLE" => HoverTipFactory.FromPowerWithPowerHoverTips<HiveTheInsatiablePower>(),
                "QUEEN" => HoverTipFactory.FromPowerWithPowerHoverTips<GloryQueenPower>(),
                "AEONGLASS" => HoverTipFactory.FromPowerWithPowerHoverTips<GloryAeonglassPower>(),
                "TEST_SUBJECT_Phase1" => HoverTipFactory.FromPowerWithPowerHoverTips<GloryTestSubjectOnePower>(),
                "TEST_SUBJECT_Phase2" => HoverTipFactory.FromPowerWithPowerHoverTips<GloryTestSubjectTwoPower>(),
                "TEST_SUBJECT_Phase3" => HoverTipFactory.FromPowerWithPowerHoverTips<GloryTestSubjectThreePower>(),
                "GENSOKYOSPIRE-ALICE" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActOneAlicePower>(),
                "GENSOKYOSPIRE-MEDICINE" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActOneMedicinePower>(),
                "GENSOKYOSPIRE-ARIYA" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActTwoAriyaPower>(),
                "GENSOKYOSPIRE-AYA" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActTwoAyaPower>(),
                "GENSOKYOSPIRE-MEGUMU" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActTwoMegumuPower>(),
                "GENSOKYOSPIRE-RIN" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActThreeRinPower>(),
                "GENSOKYOSPIRE-SATORI" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActThreeSatoriPower>(),
                "GENSOKYOSPIRE-UTSUHO" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActThreeUtsuhoPower>(),
                "GENSOKYOSPIRE-KOISHI" => HoverTipFactory.FromPowerWithPowerHoverTips<GensokyoActFourKoishiPower>(),
                "TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsReimuPower>(),
                "TOUHOUANCIENTS-HINANAWI_TENSHI_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsTenshiPower>(),
                "TOUHOUANCIENTS-HOURAISAN_KAGUYA_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsKaguyaPower>(),
                "TOUHOUANCIENTS-INABA_TEWI_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsTewiPower>(),
                "TOUHOUANCIENTS-JUNKO_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsJunkoPower>(),
                "TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsSeijaPower>(),
                "TOUHOUANCIENTS-KIRISAME_MARISA_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsMarisaPower>(),
                "TOUHOUANCIENTS-MEDICINE_MELANCHOLY_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsMedicinePower>(),
                "TOUHOUANCIENTS-TOUTETSU_YUUMA_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsYuumaPower>(),
                "TOUHOUANCIENTS-WATARI_NINA_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsNinaPower>(),
                "TOUHOUANCIENTS-YORIGAMI_SHION_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsShionPower>(),
                "TOUHOUANCIENTS-YORIGAMI_JOON_MONSTER" => HoverTipFactory.FromPowerWithPowerHoverTips<TouhouAncientsJoonPower>(),
                _ => null
            };

            if (dynamicTips != null)
                foreach (var tip in dynamicTips)
                    yield return tip;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (string.IsNullOrEmpty(SlayedBossIds)) return;

        var ids = SlayedBossIds.Split(',', StringSplitOptions.RemoveEmptyEntries);

        foreach (var id in ids)
            switch (id)
            {
                // ============================================================
                // ACT 1: OVERGROWTH
                // ============================================================

                case "CEREMONIAL_BEAST":
                    // RE: Ceremonial Beast [Divine Cry]
                    // Effect: Take an extra turn after this one where you can only play 1 card, Block in retained in these turns.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.4f, 0.68f, 0.8f, 0.9f), new Color(0.4f, 0.68f, 0.8f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/ceremonial_beast/ceremonial_beast_shrill");
                    VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_scream");
                    await PowerCmd.Apply<DivineCryPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "KIN_PRIEST":
                    // RE: Kin Priest [Orb of Feebleness]
                    // Effect: Deal 10 damage, apply 2 Frail and Weak to ALL enemies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.5f, 0.5f, 0.2f, 0.9f), new Color(0.5f, 0.5f, 0.2f, 0.6f)));
                    await DamageCmd.Attack(10).FromCard(this, cardPlay).TargetingAllOpponents(CombatState).WithAttackerAnim("AttackGrenade", 0.0f).WithAttackerFx(sfx: "event:/sfx/enemy/enemy_attacks/the_kin_priest/the_kin_priest_soul_grenade").WithWaitBeforeHit(1f, 1f).WithHitVfxNode((Func<Creature, Node2D>) (t => (Node2D) NKinPriestGrenadeVfx.Create(t))).Execute(choiceContext);
                    await PowerCmd.Apply<FrailPower>(choiceContext, CombatState.HittableEnemies, 2, Owner.Creature, this);
                    await PowerCmd.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "VANTOM":
                    // RE: Vantom [Deformable Ectosymbiont]
                    // Effect: Gain 1 Slippery.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0f, 0f, 0f, 0.9f), new Color(0f, 0f, 0f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/vantom/vantom_extend_2");
                    await PowerCmd.Apply<SlipperyPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                // ============================================================
                // ACT 1: UNDERDOCKS
                // ============================================================

                case "WATERFALL_GIANT":
                    // RE: Waterfall Giant [Healing Hot Spring]
                    // Effect: Heal 5 HP.
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/waterfall_giant/waterfall_giant_eruption");
                    await Cmd.Wait(0.8f);
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.5f, 0.5f, 0.5f, 0.9f), new Color(0.5f, 0.5f, 0.5f, 0.6f)));
                    await CreatureCmd.Heal(Owner.Creature, 5);
                    await Cmd.Wait(0.75f);
                    break;

                case "SOUL_FYSH":
                    // RE: Soul Fysh [Optical Camouflage]
                    // Effect: Gain 1 Intangible. Create a Beckon to your Discard Pile.
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/soul_fysh/soul_fysh_beckon");
                    await Cmd.Wait(0.3f);
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.43f, 0.6f, 0.55f, 0.9f), new Color(0.43f, 0.6f, 0.55f, 0.6f)));
                    VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_spooky_scream");
                    await PowerCmd.Apply<IntangiblePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    var beckonCard = CombatState.CreateCard<Beckon>(Owner);
                    await CreateCmd.Execute(choiceContext, beckonCard, Owner, false, PileType.Discard);
                    await Cmd.Wait(0.75f);
                    break;

                case "LAGAVULIN_MATRIARCH":
                    // RE: Lagavulin Matriarch [Soul Siphon]
                    // Effect: ALL enemies lose 2 Strength. Gain 2 Strength.
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/lagavulin_matriarch/lagavulin_matriarch_cast");
                    await Cmd.Wait(0.75f);
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.9f, 0.6f, 0.24f, 0.9f), new Color(0.9f, 0.6f, 0.24f, 0.6f)));
                    await PowerCmd.Apply<StrengthPower>(choiceContext, CombatState.HittableEnemies, -2, Owner.Creature, this);
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                // ============================================================
                // ACT 2: HIVE
                // ============================================================

                case "KNOWLEDGE_DEMON":
                    // RE: Knowledge Demon [Curse of Knowledge]
                    // Effect: Choose one: Gain 3 Knowledge; or Gain 6 Knowledge and 6 Disintegration.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.5f, 0.38f, 0.2f, 0.9f), new Color(0.5f, 0.38f, 0.2f, 0.6f)));
                    TalkCmd.Play(KnowledgeDemon._curseOfKnowledgeStartLine, Owner.Creature, VfxColor.Gold, VfxDuration.Standard);
                    await Cmd.Wait(1.0f);
                    List<CardModel> options =
                    [
                        Owner.Creature.CombatState.CreateCard<Past>(Owner),
                        Owner.Creature.CombatState.CreateCard<Future>(Owner)
                    ];
                    var chosenCard = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner);
                    await ((IChoosable)chosenCard).OnChosen();
                    TalkCmd.Play(KnowledgeDemon._curseOfKnowledgeDoneLine, Owner.Creature, VfxColor.Gold, VfxDuration.Standard);
                    await Cmd.Wait(0.75f);
                    break;

                case "CRUSHER":
                    // RE: Crusher [Guarded Strike]
                    // Effect: Gain 15 Block. Deal 15 damage. Gain 2 Strength.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.3f, 0.34f, 0.43f, 0.9f), new Color(0.3f, 0.34f, 0.43f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/kaiser_crab/kaiser_crab_left_attack_slam");
                    await CreatureCmd.GainBlock(Owner.Creature, 15, ValueProp.Move, cardPlay);
                    if (cardPlay.Target != null) await DamageCmd.Attack(15).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_heavy_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "ROCKET":
                    // RE: Rocket [Piercing Laser]
                    // Effect: Deal 35 damage.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.27f, 0.23f, 0.34f, 0.9f), new Color(0.27f, 0.23f, 0.34f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/kaiser_crab/kaiser_crab_rocket");
                    var creatureNode = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
                    if (creatureNode != null)
                    {
                        var child = NLargeMagicMissileVfx.Create(creatureNode.GetBottomOfHitbox(),new Color(0.27f, 0.23f, 0.34f));
                        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
                        await Cmd.Wait(child.WaitTime);
                    }
                    if (cardPlay.Target != null) await DamageCmd.Attack(35).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
                    await Cmd.Wait(0.75f);
                    break;

                case "THE_INSATIABLE":
                    // RE: The Insatiable [Insatiable Hunger]
                    // Effect: Mark an enemy. Create 6 Horrific Pursuits to your Discard Pile. After playing all of them, marked enemy instantly dies (if it is a Boss, loses a proportion of HP instead).
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/the_insatiable/the_insatiable_liquify_ground");
                    await Cmd.Wait(0.75f);
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.73f, 0.56f, 0.3f, 0.9f), new Color(0.73f, 0.56f, 0.3f, 0.6f)));
                    VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_scream");
                    await Cmd.Wait(0.75f);
                    if (cardPlay.Target != null && !cardPlay.Target.HasPower<SandpitMarkPower>())
                        await PowerCmd.Apply<SandpitMarkPower>(choiceContext, cardPlay.Target, 6, Owner.Creature, this);
                    for (var i = 0; i < 6; ++i)
                    {
                        CardModel card = CombatState.CreateCard<HorrificPursuit>(Owner);
                        await CreateCmd.Execute(choiceContext, card, Owner, false, PileType.Discard);
                    }
                    await Cmd.Wait(2.0f);
                    break;

                // ============================================================
                // ACT 3: GLORY
                // ============================================================

                case "QUEEN":
                    // RE: Queen [You Are Mine]
                    // Effect: Apply 99 Frail, Weak and Vulnerable to ALL enemies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.25f, 0f, 0.4f, 0.9f), new Color(0.25f, 0f, 0.4f, 0.6f)));
                    TalkCmd.Play(MonsterModel.L10NMonsterLookup("QUEEN.banter"), Owner.Creature, VfxColor.Purple);
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/queen/queen_cast");
                    await Cmd.Wait(1.0f);
                    await PowerCmd.Apply<FrailPower>(choiceContext, CombatState.HittableEnemies, 99, Owner.Creature, this);
                    await PowerCmd.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, 99, Owner.Creature, this);
                    await PowerCmd.Apply<VulnerablePower>(choiceContext, CombatState.HittableEnemies, 99, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "AEONGLASS":
                    // RE: Aeonglass [Sands of Time]
                    // Effect: Gain 3 Artifact. At the start of your turn, Time Shift 6.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.7f, 0.85f, 0.85f, 0.9f), new Color(0.7f, 0.85f, 0.85f, 0.6f)));
                    await Cmd.Wait(0.75f);
                    await PowerCmd.Apply<ArtifactPower>(choiceContext, Owner.Creature, 3, Owner.Creature, this);
                    await PowerCmd.Apply<SandsOfTimePower>(choiceContext, Owner.Creature, 6, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "TEST_SUBJECT_Phase1":
                    // RE: Test Subject Phase #1 [Experimental Rage]
                    // Effect: Gain 2 Enrage this turn.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.86f, 0.86f, 0.4f, 0.9f), new Color(0.86f, 0.86f, 0.4f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/test_subject/test_subject_bite");
                    await Cmd.Wait(0.75f);
                    await PowerCmd.Apply<TemporaryEnragePower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "TEST_SUBJECT_Phase2":
                    // RE: Test Subject Phase #2 [Experimental Stabs]
                    // Effect: Whenever your Attacks deal unblocked damage, apply 1 Vulnerable, Weak, or Historical Gap at random.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.86f, 0.86f, 0.4f, 0.9f), new Color(0.86f, 0.86f, 0.4f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/test_subject/test_subject_revive_two_heads");
                    await Cmd.Wait(1.5f);
                    await PowerCmd.Apply<PainfulGapPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                case "TEST_SUBJECT_Phase3":
                    // RE: Test Subject Phase #3 [Experimental Nemesis]
                    // Effect: Gain 1 Intangible now and every 3 turns.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.86f, 0.86f, 0.4f, 0.9f), new Color(0.86f, 0.86f, 0.4f, 0.6f)));
                    SfxCmd.Play("event:/sfx/enemy/enemy_attacks/test_subject/test_subject_revive_three_heads");
                    await Cmd.Wait(1.5f);
                    await PowerCmd.Apply<IntangiblePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await PowerCmd.Apply<NemesisAltPower>(choiceContext, Owner.Creature, 3, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;

                // ============================================================
                // ACT 1: GENSOKYOSPIRE
                // ============================================================

                case "GENSOKYOSPIRE-ALICE":
                {
                    // RE: Alice [Little Legion]
                    // Effect: ALL players Summon 7.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.9f, 0.7f, 0.17f, 0.9f), new Color(0.9f, 0.7f, 0.17f, 0.6f)));
                    foreach (var player in CombatState.Players)
                        await OstyCmd.Summon(choiceContext, player, 7, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-MEDICINE":
                {
                    // RE: Medicine [Gassing Garden]
                    // Effect: Apply 6 Poison and 2 Weak to ALL enemies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.52f, 0.34f, 0.65f, 0.9f), new Color(0.52f, 0.34f, 0.65f,  0.6f)));
                    foreach (var enemy in CombatState.HittableEnemies)
                    {
                        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokePuffVfx.Create(enemy, NSmokePuffVfx.SmokePuffColor.Purple));
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(NGaseousImpactVfx.Create(NCombatRoom.Instance.GetCreatureNode(enemy).VfxSpawnPosition, new Color(0.52f, 0.34f, 0.65f)));
                    }
                    await PowerCmd.Apply<PoisonPower>(choiceContext, CombatState.HittableEnemies, 6, Owner.Creature, this);
                    await PowerCmd.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                // ============================================================
                // ACT 2: GENSOKYOSPIRE
                // ============================================================

                case "GENSOKYOSPIRE-ARIYA":
                {
                    // RE: Ariya [Stone Goddess]
                    // Effect: Whenever a card in Retained, gain 3 Block. Your Strength and Dexterity cannot be reduced.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.55f, 0.35f, 0.25f, 0.9f), new Color(0.55f, 0.35f, 0.25f, 0.6f)));
                    await PowerCmd.Apply<StoneGoddessPower>(choiceContext, Owner.Creature, 3, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-AYA":
                {
                    // RE: Aya [Peerless Wind God]
                    // Effect: Discard any number of cards, then draw until your Hand is full.
                    var hand = PileType.Hand.GetPile(Owner);
                    if (hand.Cards.Count > 0)
                    {
                        List<CardModel> cardsToDiscard = (await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, new CardSelectorPrefs(new LocString("card_selection", "TO_DISCARD_ANY_KEINE"), 0, 999999999), null, this)).ToList();
                        if (cardsToDiscard.Any())
                            await CardCmd.Discard(choiceContext, cardsToDiscard);
                    }
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NHorizontalLinesVfx.Create(new Color("FFFFFF80"), 1));
                    SfxCmd.Play("event:/sfx/characters/ironclad/ironclad_whirlwind");
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.14f, 0.14f, 0.14f, 0.9f), new Color(0.14f, 0.14f, 0.14f, 0.6f)));
                    await CardPileCmd.Draw(choiceContext, MaxHandSizePatch.GetMaxHandSize(Owner, CardPile.MaxCardsInHand) - Owner.PlayerCombatState.Hand.Cards.Count, Owner);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-MEGUMU":
                {
                    // RE: Megumu [Clear and Tranquil Wind and Moon]
                    // Effect: Enchant your Hand with Glam.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.0f, 0.1f, 0.58f, 0.9f), new Color(0.0f, 0.1f, 0.58f, 0.6f)));
                    foreach (var card in PileType.Hand.GetPile(Owner).Cards.ToList())
                    {
                        var glam = ModelDb.Enchantment<Glam>().ToMutable();
                        if (glam.CanEnchant(card))
                        {
                            CardCmd.Enchant(glam, card, 1);
                            TaskHelper.RunSafely(CardEnchantGlimmerVfx.Play(card));
                        }
                    }
                    await Cmd.Wait(0.75f);
                    break;
                }

                // ============================================================
                // ACT 3: GENSOKYOSPIRE
                // ============================================================

                case "GENSOKYOSPIRE-RIN":
                {
                    // RE: Rin [Vengeful Cat Spirit's Erratic Step]
                    // Effect: At the start of your turn, Create 1 Soul. Whenever you draw a card during your turn, deal 4 damage to a random enemy twice.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.56f, 0.15f, 0.22f, 0.9f), new Color(0.56f, 0.15f, 0.22f, 0.6f)));
                    await PowerCmd.Apply<ControlSpiritsPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await PowerCmd.Apply<ErraticStepPower>(choiceContext, Owner.Creature, 4, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-SATORI":
                {
                    // RE: Satori [Terrible Souvenir]
                    // Effect: At the start of your turn, Create 1 Thought Steal.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.8f, 0.45f, 0.62f, 0.9f), new Color(0.8f, 0.45f, 0.62f, 0.6f)));
                    await PowerCmd.Apply<TerribleSouvenirPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-UTSUHO":
                {
                    // RE: Utsuho [Subterranean Sun]
                    // Effect: Gain 6 Strength. At the start of your turn, Exhaust up to 1 card, gain Energy and Strength equal to its cost (minimum 1).
                    SfxCmd.Play("se_alert.wav".SoundEffectPath());
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.8f, 0.47f, 0.13f, 0.9f), new Color(0.8f, 0.47f, 0.13f, 0.6f)));
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NFireBurstVfx.Create(Owner.Creature, 1f));
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NFireBurstVfx.Create(Owner.Creature, 1f));
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 6, Owner.Creature, this);
                    await PowerCmd.Apply<SubterraneanSunPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "GENSOKYOSPIRE-KOISHI":
                {
                    // RE: Koishi [Subterranean Rose]
                    // Effect: Whenever you play a card, if it is: an Attack, gain 1 Strength; a Skill, gain 1 Thorns; a Power, gain 1 Buffer; any other, trigger ALL three.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.65f, 0.9f, 0.55f, 0.9f), new Color(0.65f, 0.9f, 0.55f, 0.6f)));
                    await PowerCmd.Apply<SubterraneanRosePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }
                
                // ============================================================
                // TOUHOU ANCIENTS
                // ============================================================

                case "TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER":
                {
                    // RE: Reimu [Dream Seal]
                    // Effect: Deal 3 damage to ALL enemies 6 times. ALL enemies lose 3 Strength.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(1f, 0f, 0f, 0.9f), new Color(1f, 0f, 0f, 0.6f)));
                    SfxCmd.Play("se_cat00.wav".SoundEffectPath());
                    await DamageCmd.Attack(3).WithHitCount(6).FromCard(this, cardPlay).TargetingAllOpponents(CombatState).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").WithHitVfxNode((Func<Creature, Node2D>)(t => (Node2D)NFireBurstVfx.Create(t, 0.75f))).Execute(choiceContext);
                    await PowerCmd.Apply<StrengthPower>(choiceContext, CombatState.HittableEnemies, -3, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-HINANAWI_TENSHI_MONSTER":
                {
                    // RE: Tenshi [State of Freedom from Worldly Thoughts]
                    // Effect: Remove Weak, Vulnerable, and Frail. Gain 2 Buffer.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.24f, 0.45f, 0.75f, 0.9f), new Color(0.24f, 0.45f, 0.75f, 0.6f)));
                    await PowerCmd.Remove<WeakPower>(Owner.Creature);
                    await PowerCmd.Remove<VulnerablePower>(Owner.Creature);
                    await PowerCmd.Remove<FrailPower>(Owner.Creature);
                    await PowerCmd.Apply<BufferPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-HOURAISAN_KAGUYA_MONSTER":
                {
                    // RE: Kaguya [Dreamlike Paradise]
                    // Effect: Create 1 random Puzzle. After playing it, take an extra turn after the current turn.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.1f, 0.1f, 0.1f, 0.9f), new Color(0.1f, 0.1f, 0.1f, 0.6f)));
                    var puzzleModels = ModelDb.AllCards.Where(DreamlikeParadisePower.IsHouraiPuzzleCard).ToList();
                    if (puzzleModels.Count == 0) break;
                    await PowerCmd.Apply<DreamlikeParadisePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    var puzzleModel = Owner.RunState.Rng.CombatCardSelection.NextItem(puzzleModels);
                    var puzzleCard = CombatState.CreateCard(puzzleModel, Owner);
                    await CreateCmd.Execute(choiceContext, puzzleCard, Owner);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-INABA_TEWI_MONSTER":
                {
                    // RE: Tewi [Great Fortune Crest]
                    // Effect: Whenever a card enters your Hand, it has a 25% chance to cost 1 less this turn.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.9f, 0.9f, 0.9f, 0.9f), new Color(0.9f, 0.9f, 0.9f, 0.6f)));
                    await PowerCmd.Apply<GreatFortuneCrestPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-JUNKO_MONSTER":
                {
                    // RE: Junko [Lilies of Murderous Intent]
                    // Effect: Exhaust any number of cards from your Hand and deal 6 damage to all enemies for each card Exhausted. Deal 10 damage instead if Exhausted at least 10 cards.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.63f, 0.22f, 0.63f, 0.9f), new Color(0.63f, 0.22f, 0.63f, 0.6f)));
                    var handCount = PileType.Hand.GetPile(Owner).Cards.Count;
                    if (handCount > 0)
                    {
                        var prefs = new CardSelectorPrefs(new LocString("card_selection", "TO_EXHAUST_ANY_KEINE"), 0, 999999999);
                        var selectedCards = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this)).ToList();
                        foreach (var card in selectedCards)
                            await CardCmd.Exhaust(choiceContext, card);
                        if (selectedCards.Count > 0)
                        {
                            var baseDamage = 6;
                            if (selectedCards.Count >= handCount)
                                baseDamage = 10;
                            await DamageCmd.Attack(baseDamage).FromCard(this, cardPlay).TargetingAllOpponents(CombatState).WithHitCount(selectedCards.Count).WithHitVfxNode((Func<Creature, Node2D>)(t => (Node2D)NGroundFireVfx.Create(t, VfxColor.Purple))).Execute(choiceContext);
                        }
                    }
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER":
                {
                    // RE: Seija [This Side Down]
                    // Effect: Add Replay to all basic Strikes and Defends everywhere, then play them.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.1f, 0.1f, 0.1f, 0.9f), new Color(0.1f, 0.1f, 0.1f, 0.6f)));
                    var cardPiles = new[] { PileType.Hand.GetPile(Owner), PileType.Draw.GetPile(Owner), PileType.Discard.GetPile(Owner), PileType.Exhaust.GetPile(Owner), ScrollPile.Scroll.GetPile(Owner) };
                    var cardsToPlay = cardPiles.SelectMany(p => p.Cards).Distinct().Where(c => c.IsBasicStrikeOrDefend).ToList();
                    var originalReplayCounts = cardsToPlay.ToDictionary(c => c, c => c.BaseReplayCount);
                    foreach (var card in cardsToPlay)
                        card.BaseReplayCount = originalReplayCounts[card] + 1;
                    foreach (var card in cardsToPlay)
                        await CardCmd.AutoPlay(choiceContext, card, null);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-KIRISAME_MARISA_MONSTER":
                {
                    // RE: Marisa [Master Spark]
                    // Effect: After you play 8 cards, deal 40 damage to all enemies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(1f, 0.84f, 0f, 0.9f), new Color(1f, 0.84f, 0f, 0.6f)));
                    await PowerCmd.Apply<ChargingPower>(choiceContext, Owner.Creature, 8, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-MEDICINE_MELANCHOLY_MONSTER":
                {
                    // RE: Medicine [Nerve Poison]
                    // Effect: At the start of your turn, apply 3 Poison and 3 Tainted to all enemies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.52f, 0.34f, 0.65f, 0.9f), new Color(0.52f, 0.34f, 0.65f, 0.6f)));
                    await PowerCmd.Apply<NervePoisonPower>(choiceContext, Owner.Creature, 3, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-TOUTETSU_YUUMA_MONSTER":
                {
                    // RE: Yuuma [Dinner of Toutetsu, the Avaricious Beast God]
                    // Effect: Consume up to 4 cards from your Draw Pile and gain 1 Strength and 1 Energy for each.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.72f, 0f, 0f, 0.9f), new Color(0.72f, 0f, 0f, 0.6f)));
                    var drawPile = PileType.Draw.GetPile(Owner).Cards.ToList();
                    if (drawPile.Count > 0)
                    {
                        var prefs = new CardSelectorPrefs(new LocString("card_selection", "TO_CONSUME_UPTO_KEINE"), 0, Math.Min(4, drawPile.Count));
                        var selectedCards = (await CardSelectCmd.FromSimpleGrid(choiceContext, drawPile, Owner, prefs)).ToList();
                        int consumedCount = 0;
                        foreach (var card in selectedCards) if (await ConsumeCmd.SpecificCard(choiceContext, card, Owner, this) != null) consumedCount++;
                        if (consumedCount > 0)
                        {
                            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, consumedCount, Owner.Creature, this);
                            await PlayerCmd.GainEnergy(consumedCount, Owner);
                        }
                    }
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-WATARI_NINA_MONSTER":
                {
                    // RE: Nina [Artificial Disaster]
                    // Effect: Gain 2 Artifact and 1 Creative AI.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.8f, 0.8f, 0.45f, 0.9f), new Color(0.8f, 0.8f, 0.45f, 0.6f)));
                    await PowerCmd.Apply<ArtifactPower>(choiceContext, Owner.Creature, 2, Owner.Creature, this);
                    await PowerCmd.Apply<CreativeAiPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-YORIGAMI_SHION_MONSTER":
                {
                    // RE: Shion [Mischance Scatter]
                    // Effect: Apply 30 Doom to all enemies and take 50% less Attack damage from enemies whose Doom is at least your current HP.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(0.08f, 0.17f, 0.56f, 0.9f), new Color(0.08f, 0.17f, 0.56f, 0.6f)));
                    await PowerCmd.Apply<DoomPower>(choiceContext, CombatState.HittableEnemies, 30, Owner.Creature, this);
                    await PowerCmd.Apply<ConstantMisfortunePower>(choiceContext, Owner.Creature, 50, Owner.Creature, this);
                    await Cmd.Wait(0.75f);
                    break;
                }

                case "TOUHOUANCIENTS-YORIGAMI_JOON_MONSTER":
                {
                    // RE: Joon [Pluck Pigeon]
                    // Effect: Gain 10 Gold per normal enemy or minion, 25 per Elite, and 50 per Boss. Create 1 My Shinies.
                    NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NSmokyVignetteVfx.Create(new Color(1f, 0.83f, 0.31f, 0.9f), new Color(1f, 0.83f, 0.31f, 0.6f)));
                    int gold = CombatState.HittableEnemies.Sum(enemy =>
                    {
                        if (enemy.IsSecondaryEnemy) return 10;
                        if (enemy.Monster?.Id.Entry.StartsWith("TOUHOUANCIENTS-") == true) return 50;
                        return Owner.RunState.CurrentRoom?.RoomType switch { RoomType.Elite => 25, RoomType.Boss => 50, _ => 10 };
                    });
                    VfxCmd.PlayOnCreatures(CombatState.HittableEnemies, "vfx/vfx_coin_explosion_regular");
                    VfxCmd.PlayOnCreatures(CombatState.HittableEnemies, "vfx/vfx_coin_explosion_regular");
                    if (gold > 0) await PlayerCmd.GainGold(gold, Owner);
                    var myShinies = CombatState.CreateCard<MyShinies>(Owner);
                    await CreateCmd.Execute(choiceContext,myShinies, Owner);
                    await Cmd.Wait(0.75f);
                    break;
                }

                default:
                    break;
            }
    }

    public interface IChoosable
    {
        Task OnChosen();
    }
}


internal static class CardEnchantGlimmerVfx
{
    public static async Task Play(CardModel model)
    {
        var cardNode = NCard.FindOnTable(model);
        if (cardNode == null || !cardNode.IsInsideTree()) return;

        var template = PreloadManager.Cache.GetScene(NCardEnchantVfx.ScenePath).Instantiate<NCardEnchantVfx>();
        var sparkles = template.GetNode<GpuParticles2D>("%EnchantmentAppearSparkles");
        template.RemoveChild(sparkles);
        template.Free();

        sparkles.Position = new Vector2(20f, 30f);
        sparkles.ZIndex = 1;
        cardNode.EnchantmentTab.AddChildSafely(sparkles);

        try
        {
            SfxCmd.Play("event:/sfx/ui/enchant_shimmer");
            var tween = cardNode.CreateTween();
            tween.TweenCallback(Callable.From(() => sparkles.Emitting = true)).SetDelay(0.2);
            tween.TweenProperty(sparkles, (NodePath)"position:x", (Variant)(sparkles.Position.X + 72f), 0.4).SetDelay(0.2);
            await Cmd.Wait(2.2f);
        }
        finally
        {
            if (GodotObject.IsInstanceValid(sparkles)) sparkles.QueueFreeSafely();
        }
    }
}