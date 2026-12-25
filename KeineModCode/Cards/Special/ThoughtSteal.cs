using BaseLib.Utils;
using KeineMod.KeineModCode.Scripts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace KeineMod.KeineModCode.Cards.Special;

[Pool(typeof(TokenCardPool))]
public class ThoughtSteal : KeineModCard
{
    public ThoughtSteal() : base(0, CardType.Skill, CardRarity.Token, TargetType.AnyPlayer)
    {
        WithCards(5);
        WithKeywords(CardKeyword.Exhaust);
        WithTip(KeineKeywords.Offclass);
        WithTip(new TooltipSource(card => new HoverTip(new LocString("cards", Id.Entry + ".extraTipTitle"), new LocString("cards", Id.Entry + ".extraTipDescription"))));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // If targeting a teammate, snapshot their hand before generating anything.
        List<CardModel>? teammateHand = null;
        if (cardPlay.Target?.Player is { } targetPlayer && targetPlayer != Owner)
            teammateHand = PileType.Hand.GetPile(targetPlayer).Cards.ToList();

        IEnumerable<CardModel> cardsToGenerate;
        if (teammateHand != null)
        {
            // Copy every card from the teammate's hand.
            cardsToGenerate = teammateHand.Select(card => card.CreateClone()).ToList();
        }
        else
        {
            // Collect all cards from characters other than the owner's.
            var otherPools = Owner.UnlockState.CharacterCardPools.ToList();
            otherPools.Remove(Owner.Character.CardPool);
            var cardPool = otherPools.SelectMany(pool => pool.AllCards).Where(c => c.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare && (!c.Tags.Contains(CardTag.OstyAttack) || Owner.IsOstyAlive) && c.BaseStarCost <= Owner.PlayerCombatState?.Stars);

            // Generate up to five distinct random cards.
            cardsToGenerate = CardFactory.GetDistinctForCombat(Owner, cardPool, DynamicVars.Cards.IntValue, Owner.RunState.Rng.CombatCardGeneration);
        }

        // Apply the effects to every generated card.
        foreach (var card in cardsToGenerate)
        {
            if (IsUpgraded)
                CardCmd.Upgrade(card);
            card.EnergyCost.AddThisTurn(-1);
            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
            CardCmd.ApplyKeyword(card, CardKeyword.Exhaust);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }
}