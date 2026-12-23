using KeineMod.KeineModCode.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace KeineMod.KeineModCode.Powers;

public class ControlSpiritsPower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Soul>()];

    // Create one Soul at the start of your turn.
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;

        for (var i = 0; i < Amount; ++i)
        {
            CardModel soul = CombatState.CreateCard<Soul>(Owner.Player);
            await CreateCmd.Execute(choiceContext, soul, Owner.Player);
        }
    }
}