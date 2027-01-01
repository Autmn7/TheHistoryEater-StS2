using Godot;
using KeineMod.KeineModCode.Cards.Special;
using KeineMod.KeineModCode.Commands;
using KeineMod.KeineModCode.Scripts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace KeineMod.KeineModCode.Cards.Rare;

public class Reincarnation : KeineModCard
{
    private string _slayedBossIds = "";
    private int _currentDamage = 20;
    private int _increasedDamage;

    public Reincarnation() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(CurrentDamage);
        WithKeywords(KeineKeywords.Reincarnation, KeineKeywords.Create, CardKeyword.Exhaust);
        WithVar("Increment", 2, 1);
        WithVar(new StringVar("SlayedBosses"));
        WithTip(StaticHoverTip.Fatal);
        WithTip(typeof(ReturningBridge));
    }

    [SavedProperty]
    public string SlayedBossIds
    {
        get => _slayedBossIds;
        set
        {
            AssertMutable();
            _slayedBossIds = value;
            UpdateSlayedBossesUi();
        }
    }

    [SavedProperty]
    public int CurrentDamage
    {
        get => _currentDamage;
        set
        {
            AssertMutable();
            _currentDamage = value;
            DynamicVars.Damage.BaseValue = _currentDamage;
        }
    }

    [SavedProperty]
    public int IncreasedDamage
    {
        get => _increasedDamage;
        set
        {
            AssertMutable();
            _increasedDamage = value;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var shouldTriggerFatal = cardPlay.Target.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
        var attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitVfxNode((Func<Creature, Node2D>)(t => (Node2D)NBigSlashVfx.Create(t))).WithHitFx(tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
        // Check if the target monster died from this specific processing frame
        if (cardPlay.Target.Monster != null && shouldTriggerFatal && attackCommand.Results.SelectMany(r => r).Any(r => r.WasTargetKilled))
        {
            var intValue = DynamicVars["Increment"].IntValue;
            BuffOnFatal(intValue);
            if (DeckVersion is Reincarnation deckVersion1) deckVersion1.BuffOnFatal(intValue);
            var isTouhouAncient = false;
            if (Owner.RunState.CurrentRoom is CombatRoom combatRoom)
            {
                for (var type = combatRoom.Encounter.GetType(); type != null; type = type.BaseType)
                {
                    if (type.Name == "TouhouAncientEncounter")
                    {
                        isTouhouAncient = true;
                        break;
                    }
                }
            }
            if (Owner.RunState.CurrentRoom is { } room && (room.RoomType == RoomType.Boss || isTouhouAncient))
            {
                // Track on the current card copy in play
                RecordBossSlay(cardPlay.Target.Monster);
                if (DeckVersion is Reincarnation deckVersion2)
                    deckVersion2.RecordBossSlay(cardPlay.Target.Monster);
            }
        }
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || Owner.PlayerCombatState.TurnNumber != 1 || !PileType.Deck.GetPile(player).Cards.Contains(DeckVersion) || string.IsNullOrEmpty(SlayedBossIds))
            return;

        if (DynamicVars.TryGetValue("SlayedBosses", out var v) && v is StringVar s && !string.IsNullOrEmpty(s.StringValue))
        {
            var returningBridge = CombatState.CreateCard<ReturningBridge>(Owner);
            returningBridge.SlayedBossIds = SlayedBossIds;
            returningBridge.Reincarnation = s.StringValue;
            await CreateCmd.Execute(choiceContext, returningBridge, Owner);
        }
    }

    protected override void AfterDowngraded()
    {
        UpdateDamage();
    }

    private void BuffOnFatal(int extraDamage)
    {
        IncreasedDamage += extraDamage;
        UpdateDamage();
    }

    private void UpdateDamage()
    {
        CurrentDamage = 20 + IncreasedDamage;
    }

    private void RecordBossSlay(MonsterModel boss)
    {
        var currentList = string.IsNullOrEmpty(SlayedBossIds) ? [] : SlayedBossIds.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        // Establish the baseline identifier key
        var bossKey = boss.Id.Entry;

        // Isolate phase data explicitly if the boss is the multi-stage TestSubject
        if (boss is TestSubject testSubject)
        {
            // Respawns tracks previous phase loops (0 = Phase 1, 1 = Phase 2, 2 = Phase 3)
            var phaseNumber = testSubject.Respawns + 1;
            bossKey = $"{boss.Id.Entry}_Phase{phaseNumber}";
        }


        // Save the language-neutral database entry key
        if (!currentList.Contains(bossKey))
        {
            currentList.Add(bossKey);
            SlayedBossIds = string.Join(",", currentList);
        }
    }

    private void UpdateSlayedBossesUi()
    {
        if (!DynamicVars.TryGetValue("SlayedBosses", out var v) || v is not StringVar s)
            return;
        if (string.IsNullOrEmpty(_slayedBossIds))
        {
            s.StringValue = "";
            return;
        }

        var localizedNames = _slayedBossIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(id =>
        {
            // Dynamically intercept custom Phase tracking keys for clean display text
            if (id.StartsWith(ModelDb.Monster<TestSubject>().Id.Entry + "_Phase"))
            {
                var baseName = MonsterModel.L10NMonsterLookup(ModelDb.Monster<TestSubject>().Id.Entry + ".name").GetFormattedText().Replace(" #C0", "");
                var phaseNum = id.Replace(ModelDb.Monster<TestSubject>().Id.Entry + "_Phase", "");
                return $"{baseName} #{phaseNum}";
            }

            // Standard baseline database lookup localization rule
            return MonsterModel.L10NMonsterLookup(id + ".name").GetFormattedText();
        });

        s.StringValue = string.Join(", ", localizedNames);
    }
}