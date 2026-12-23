using KeineMod.KeineModCode.Cards.Special;
using KeineMod.KeineModCode.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace KeineMod.KeineModCode.Powers;

public class TerribleSouvenirPower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ThoughtSteal>()];

    // Create one Soul at the start of your turn.
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        for (var i = 0; i < Amount; ++i)
        {
            CardModel soul = CombatState.CreateCard<ThoughtSteal>(Owner.Player);
            await CreateCmd.Execute(choiceContext, soul, Owner.Player);
        }
    }
}