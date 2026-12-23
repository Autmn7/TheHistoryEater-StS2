using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace KeineMod.KeineModCode.Powers;

public class SubterraneanRosePower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData() => new Data();

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner)
            return Task.CompletedTask;
        GetInternalData<Data>().amountsForPlayedCards.Add(cardPlay.Card, Amount);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || !GetInternalData<Data>().amountsForPlayedCards.Remove(cardPlay.Card, out var amount) || amount <= 0)
            return;

        switch (cardPlay.Card.Type)
        {
            case CardType.Attack:
                await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                break;

            case CardType.Skill:
                await PowerCmd.Apply<ThornsPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                break;

            case CardType.Power:
                await PowerCmd.Apply<BufferPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                break;

            default:
                await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                await PowerCmd.Apply<ThornsPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                await PowerCmd.Apply<BufferPower>(choiceContext, Owner, amount, Owner, cardPlay.Card);
                break;
        }
    }

    public class Data
    {
        public readonly Dictionary<CardModel, int> amountsForPlayedCards = new Dictionary<CardModel, int>();
    }
}