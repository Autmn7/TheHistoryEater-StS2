using KeineMod.KeineModCode.Character;
using KeineMod.KeineModCode.Commands;
using KeineMod.KeineModCode.Powers;
using KeineMod.KeineModCode.Scripts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace KeineMod.KeineModCode.Cards.Rare;

public class DualForm : KeineModCard
{
    public DualForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(KeineKeywords.Create);
        WithTip(KeineKeywords.Human);
        WithTip(KeineKeywords.Hakutaku);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DualFormPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        
        IEnumerable<CardModel> cardPool = ModelDb.CardPool<KeineModCardPool>().AllCards.Where(c => c.Keywords.Contains(KeineKeywords.Human) && c.Keywords.Contains(KeineKeywords.Hakutaku));
        var choices = CardFactory.GetDistinctForCombat(Owner, cardPool, 3, Owner.RunState.Rng.CombatCardGeneration).ToList();
        if (IsUpgraded)
            foreach (var card in choices)
                CardCmd.Upgrade(card);
        var chosenCard = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, Owner, true);
        if (chosenCard != null)
            await CreateCmd.Execute(choiceContext, chosenCard, Owner);
    }
}