using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace KeineMod.KeineModCode.Powers;

public class DreamlikeParadisePower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || !IsHouraiPuzzleCard(cardPlay.Card))
            return;

        await PowerCmd.Apply<EndOfImperishableNightPower>(choiceContext, Owner, 1, Owner, null);
    }

    public static bool IsHouraiPuzzleCard(CardModel card)
    {
        for (Type? type = card.GetType(); type != null; type = type.BaseType)
            if (type.FullName?.Contains("HouraiPuzzleCard") == true)
                return true;

        return false;
    }
}