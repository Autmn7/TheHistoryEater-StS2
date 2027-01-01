using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace KeineMod.KeineModCode.Powers;

public class GreatFortuneCrestPower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? source)
    {
        if (card.Owner.Creature != Owner || oldPileType == PileType.Hand || card.Pile?.Type != PileType.Hand)
            return Task.CompletedTask;
        if (card.Owner.RunState.Rng.CombatCardSelection.NextInt(4) != 0)
            return Task.CompletedTask;
        card.EnergyCost.AddThisTurnOrUntilPlayed(-Amount);
        return Task.CompletedTask;
    }
}