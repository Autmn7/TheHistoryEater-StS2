using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace KeineMod.KeineModCode.Powers;

public class SubterraneanSunPower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // At the start of your turn, optionally Exhaust one card.
    // Gain Energy and Strength equal to its cost (minimum 1).
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;
        var hand = PileType.Hand.GetPile(player);
        if (hand.Cards.Count == 0)
            return;
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, Amount);
        var cards = await CardSelectCmd.FromHand(choiceContext, player, prefs, null, this);
        foreach (var card in cards)
        {
            var gain = Math.Max(1m, card.EnergyCost.GetAmountToSpend());
            await CardCmd.Exhaust(choiceContext, card);
            await PlayerCmd.GainEnergy(gain, player);
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, gain, Owner, null);
        }
    }
}