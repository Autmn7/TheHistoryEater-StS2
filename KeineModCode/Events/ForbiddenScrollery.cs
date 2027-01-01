using BaseLib.Abstracts;
using Godot;
using KeineMod.KeineModCode.Cards.Rare;
using KeineMod.KeineModCode.Extensions;
using KeineMod.KeineModCode.Relics;
using KeineMod.KeineModCode.Scripts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace KeineMod.KeineModCode.Events;

public class ForbiddenScrollery : CustomEventModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new("KeineOffclassChoiceCount", 7),
        new("AkyuuOffclassChoiceCount", 9),
        new("OffclassChoiceCount", 5),
        new StringVar("KeineCard", ModelDb.Card<Reincarnation>().Title),
        new StringVar("AkyuuCard", ModelDb.GetByIdOrNull<CardModel>(new ModelId("CARD", "AKYUUMOD-NIGHT_PARADE_PICTURE_SCROLL"))?.Title ?? "Night Parade Picture Scroll")
    ];

    public override bool IsShared => true;

    public override bool IsAllowed(IRunState runState) => runState.CurrentActIndex == 0;

    public override LocString InitialDescription
    {
        get
        {
            if (Owner.Character is Character.KeineMod)
                return L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.INITIAL.description");
            if (Owner.Character.Id.ToString() == "CHARACTER.AKYUUMOD-AKYUU_MOD")
                return L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.INITIAL.description");
            return L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY.pages.INITIAL.description");
        }
    }

    public override string CustomInitialPortraitPath => "forbidden_scrollery.png".EventImagePath();

    private EventOption CreateManualOption(Func<Task> onChosen, string optionKey)
    {
        var title = new LocString(LocTable, optionKey + ".title");
        var description = new LocString(LocTable, optionKey + ".description");
        return new EventOption(this, onChosen, title, description, optionKey, Enumerable.Empty<IHoverTip>());
    }

    private EventOption CreateManualOption(Func<Task> onChosen, string optionKey, IEnumerable<IHoverTip> hoverTips)
    {
        var title = new LocString(LocTable, optionKey + ".title");
        var description = new LocString(LocTable, optionKey + ".description");
        return new EventOption(this, onChosen, title, description, optionKey, hoverTips);
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        if (Owner.Character is Character.KeineMod)
        {
            return new List<EventOption>
            {
                CreateManualOption(BrowseBooks, "KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.INITIAL.options.BROWSE_BOOKS", [HoverTipFactory.FromKeyword(KeineKeywords.Offclass), HoverTipFactory.FromKeyword(KeineKeywords.Knowledgeable)]),
                CreateManualOption(OpenForbiddenScroll, "KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.INITIAL.options.OPEN_FORBIDDEN_SCROLL", HoverTipFactory.FromCardWithCardHoverTips<Reincarnation>(true))
            };
        }
        if (Owner.Character.Id.ToString() == "CHARACTER.AKYUUMOD-AKYUU_MOD")
        {
            CardModel akyuuCard = ModelDb.GetById<CardModel>(new ModelId("CARD", "AKYUUMOD-NIGHT_PARADE_PICTURE_SCROLL"));
            return new List<EventOption>
            {
                CreateManualOption(BrowseBooks, "KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.INITIAL.options.BROWSE_BOOKS", [HoverTipFactory.FromKeyword(KeineKeywords.Offclass)]),
                CreateManualOption(OpenForbiddenScroll, "KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.INITIAL.options.OPEN_FORBIDDEN_SCROLL", new[] { HoverTipFactory.FromCard(akyuuCard, true) }.Concat(akyuuCard.HoverTips))
            };
        }
        return new List<EventOption>
        {
            CreateManualOption(BrowseBooks, "KEINEMOD-FORBIDDEN_SCROLLERY.pages.INITIAL.options.BROWSE_BOOKS", [HoverTipFactory.FromKeyword(KeineKeywords.Offclass)]),
            CreateManualOption(OpenForbiddenScroll, "KEINEMOD-FORBIDDEN_SCROLLERY.pages.INITIAL.options.OPEN_FORBIDDEN_SCROLL")
        };
    }

    private async Task BrowseBooks()
    {
        var otherPools = Owner.UnlockState.CharacterCardPools.Where(p => p != Owner.Character.CardPool).ToList();
        if (Owner.Character is Character.KeineMod)
        {
            bool IsEligibleCard(CardModel c) => c.Type == CardType.Attack || (c.Type == CardType.Skill && c.DynamicVars.ContainsKey("Block") && c.DynamicVars["Block"].BaseValue > 1);
            CardCreationOptions defaultOptions = CardCreationOptions.ForNonCombatWithDefaultOdds(otherPools);
            CardCreationOptions options = new CardCreationOptions(defaultOptions.CardPools, CardCreationSource.Other, defaultOptions.RarityOdds, IsEligibleCard).WithFlags(defaultOptions.Flags | CardCreationFlags.NoCardPoolModifications);
            List<CardCreationResult> cardsToChoose = CardFactory.CreateForReward(Owner, DynamicVars["KeineOffclassChoiceCount"].IntValue, options).ToList();
            foreach (CardCreationResult result in cardsToChoose)
                CardCmd.ApplyKeyword(result.Card, KeineKeywords.Knowledgeable);
            CardSelectorPrefs prefs = new CardSelectorPrefs(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.BROWSE_BOOKS.selectionScreenPrompt"), 0, cardsToChoose.Count);
            await SelectCardsToAddToDeckFromGrid(cardsToChoose, prefs);
            SetEventFinished(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.BROWSE_BOOKS.description"));
        }
        else if (Owner.Character.Id.ToString() == "CHARACTER.AKYUUMOD-AKYUU_MOD")
        {
            bool IsEligibleCard(CardModel c) => c.Type == CardType.Power;
            CardCreationOptions defaultOptions = CardCreationOptions.ForNonCombatWithDefaultOdds(otherPools);
            CardCreationOptions options = new CardCreationOptions(defaultOptions.CardPools, CardCreationSource.Other, defaultOptions.RarityOdds, IsEligibleCard).WithFlags(defaultOptions.Flags | CardCreationFlags.NoCardPoolModifications);
            List<CardCreationResult> cardsToChoose = CardFactory.CreateForReward(Owner, DynamicVars["AkyuuOffclassChoiceCount"].IntValue, options).ToList();
            CardSelectorPrefs prefs = new CardSelectorPrefs(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.BROWSE_BOOKS.selectionScreenPrompt"), 0, cardsToChoose.Count);
            await SelectCardsToAddToDeckFromGrid(cardsToChoose, prefs);
            SetEventFinished(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.BROWSE_BOOKS.description"));
        }
        else
        {
            bool IsEligibleCard(CardModel c) => c.Type == CardType.Power;
            CardCreationOptions defaultOptions = CardCreationOptions.ForNonCombatWithDefaultOdds(otherPools);
            CardCreationOptions options = new CardCreationOptions(defaultOptions.CardPools, CardCreationSource.Other, defaultOptions.RarityOdds, IsEligibleCard).WithFlags(defaultOptions.Flags | CardCreationFlags.NoCardPoolModifications);
            List<CardCreationResult> cardsToChoose = CardFactory.CreateForReward(Owner, DynamicVars["OffclassChoiceCount"].IntValue, options).ToList();
            CardSelectorPrefs prefs = new CardSelectorPrefs(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY.pages.BROWSE_BOOKS.selectionScreenPrompt"), 0, cardsToChoose.Count);
            await SelectCardsToAddToDeckFromGrid(cardsToChoose, prefs);
            SetEventFinished(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY.pages.BROWSE_BOOKS.description"));
        }

    }

    private async Task OpenForbiddenScroll()
    {
        if (Owner.Character is Character.KeineMod)
        {
            CardModel reincarnation = Owner.RunState.CreateCard<Reincarnation>(Owner);
            CardCmd.Upgrade(reincarnation);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(reincarnation, PileType.Deck));
            SetEventState(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.OPEN_FORBIDDEN_SCROLL.description"), [new EventOption(this, Fight, "KEINEMOD-FORBIDDEN_SCROLLERY_KEINE.pages.OPEN_FORBIDDEN_SCROLL.options.FIGHT")]);
        }
        else if (Owner.Character.Id.ToString() == "CHARACTER.AKYUUMOD-AKYUU_MOD")
        {
            CardModel pictureScroll = Owner.RunState.CreateCard(ModelDb.GetById<CardModel>(new ModelId("CARD", "AKYUUMOD-NIGHT_PARADE_PICTURE_SCROLL")), Owner);
            CardCmd.Upgrade(pictureScroll);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(pictureScroll, PileType.Deck));
            SetEventState(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.OPEN_FORBIDDEN_SCROLL.description"), [new EventOption(this, Fight, "KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.OPEN_FORBIDDEN_SCROLL.options.FIGHT")]);
        }
        else
        {
            CardCreationOptions options = new CardCreationOptions([Owner.Character.CardPool], CardCreationSource.Other, CardRarityOddsType.Uniform, c => c.Rarity == CardRarity.Rare).WithFlags(CardCreationFlags.NoUpgradeRoll);
            CardModel rareCard = CardFactory.CreateForReward(Owner, 1, options).First().Card;
            CardCmd.Upgrade(rareCard);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(rareCard, PileType.Deck));
            SetEventState(L10NLookup("KEINEMOD-FORBIDDEN_SCROLLERY.pages.OPEN_FORBIDDEN_SCROLL.description"), [new EventOption(this, Fight, "KEINEMOD-FORBIDDEN_SCROLLERY.pages.OPEN_FORBIDDEN_SCROLL.options.FIGHT")]);
        }
    }

    private Task Fight()
    {
        // Create and generate the selected boss immediately before combat.
        var bossCandidates = ModelDb.Acts.Where(act => act is Overgrowth or Underdocks).SelectMany(act => act.AllBossEncounters).Where(boss => boss.GetType().Assembly == typeof(EncounterModel).Assembly && boss.Id != Owner.RunState.Acts[0].BossEncounter.Id).DistinctBy(boss => boss.Id).ToList();
        var selectedBoss = Rng.NextItem(bossCandidates).ToMutable();
        selectedBoss.GenerateMonstersWithSlots(Owner.RunState);

        var encounter = ModelDb.Encounter<ForbiddenScrolleryBossEncounter>();
        encounter.SetBoss(selectedBoss, Owner.RunState);

        // Add the relic as an extra reward; normal Boss rewards are generated by the encounter.
        EnterCombatWithoutExitingEvent(encounter, [new RelicReward(ModelDb.Relic<EvilDragonsGyotaku>().ToMutable(), Owner)], false);
        return Task.CompletedTask;
    }
}

public class ForbiddenScrolleryBossEncounter : CustomEncounterModel
{
    private EncounterModel? _bossEncounter;

    public ForbiddenScrolleryBossEncounter() : base(RoomType.Boss)
    {
        ModHelper.SubscribeForCombatStateHooks("KeineMod.ForbiddenScrolleryBossEncounter", combatState => combatState.Encounter is ForbiddenScrolleryBossEncounter encounter ? [encounter] : []);
    }

    public override bool IsValidForAct(ActModel act) => false;

    public override bool ShouldReceiveCombatHooks => true;

    public override int MinGoldReward => _bossEncounter?.MinGoldReward ?? base.MinGoldReward;

    public override int MaxGoldReward => _bossEncounter?.MaxGoldReward ?? base.MaxGoldReward;

    protected override string ScenePath => _bossEncounter == null ? base.ScenePath : SceneHelper.GetScenePath("encounters/" + _bossEncounter.Id.Entry.ToLowerInvariant());

    public override bool HasScene => _bossEncounter?.HasScene ?? false;

    public override IReadOnlyList<string> Slots => _bossEncounter?.Slots ?? [];

    public override float GetCameraScaling() => _bossEncounter?.GetCameraScaling() ?? 1f;

    public override Vector2 GetCameraOffset() => _bossEncounter?.GetCameraOffset() ?? Vector2.Zero;

    public override string CustomBgm => _bossEncounter?.CustomBgm ?? "";

    public override IEnumerable<string> ExtraAssetPaths => _bossEncounter?.ExtraAssetPaths ?? [];

    public override IEnumerable<MonsterModel> AllPossibleMonsters => _bossEncounter?.AllPossibleMonsters ?? [];

    private IRunState? _runState;

    public void SetBoss(EncounterModel boss, IRunState runState)
    {
        _bossEncounter = boss;
        _runState = runState;
    }

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() => _bossEncounter?.MonstersWithSlots.Select(m => (m.Item1, m.Item2)).ToList() ?? [];

    public override async Task BeforeCombatStart()
    {
        if (_bossEncounter == null || _runState == null) return;

        foreach (var (monster, _) in _bossEncounter.MonstersWithSlots)
        {
            await PowerCmd.Apply<ShrinkPower>(new ThrowingPlayerChoiceContext(), monster.Creature, 99, null, null);
            await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), monster.Creature, 99, null, null);
        }
        var akyuuPlayers = _runState.Players.Where(p => p.Character.Id.ToString() == "CHARACTER.AKYUUMOD-AKYUU_MOD").OrderBy(p => p.NetId).ToList();
        if (akyuuPlayers.Count == 0) return;
        foreach (var akyuu in akyuuPlayers)
            await ApplyAkyuuCombatStartEffects(akyuu);
        var localAkyuu = akyuuPlayers.FirstOrDefault(p => LocalContext.IsMe(p));
        if (localAkyuu != null)
        {
            var bubble = NSpeechBubbleVfx.Create(new LocString("events", "KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.OPEN_FORBIDDEN_SCROLL.kosuzuDialogueOne").GetRawText(), DialogueSide.Left, new Vector2(100f, 600f), 5);
            if (bubble != null)
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(bubble);
            await Cmd.Wait(5.5f);
            var bubble2 = NSpeechBubbleVfx.Create(new LocString("events", "KEINEMOD-FORBIDDEN_SCROLLERY_AKYUU.pages.OPEN_FORBIDDEN_SCROLL.kosuzuDialogueTwo").GetRawText(), DialogueSide.Left, new Vector2(100f, 600f), 5);
            if (bubble2 != null)
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(bubble2);
        }
    }

    private async Task ApplyAkyuuCombatStartEffects(Player player)
    {
        var choiceContext = new ThrowingPlayerChoiceContext();
        var slotsToAdd = 5 - player.PlayerCombatState.OrbQueue.Capacity;
        if (slotsToAdd > 0)
            await OrbCmd.AddSlots(player, slotsToAdd);
        for (var i = 0; i < 5; i++)
            await OrbCmd.Channel<FrostOrb>(choiceContext, player);
        await PowerCmd.Apply<FocusPower>(choiceContext, player.Creature, 2, player.Creature, null);
    }
}