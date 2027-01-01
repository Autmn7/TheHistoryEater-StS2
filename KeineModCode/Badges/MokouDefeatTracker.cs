using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KeineMod.KeineModCode.Badges;

public class MokouDefeatTracker : BadgeModel
{
    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        // The damage must have dealt the killing blow.
        if (!result.WasTargetKilled)
            return Task.CompletedTask;

        // The damage dealer must be a player.
        if (dealer?.Player is not { } killer)
            return Task.CompletedTask;

        // The player must be playing as Keine.
        if (killer.Character is not Character.KeineMod)
            return Task.CompletedTask;

        // The target must be Mokou.
        if (!target.ModelId.Entry.Contains("mokou", StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        // Unlock the badge for the player who dealt the killing blow.
        SenseiImMokouBadge.Unlock(killer);

        return Task.CompletedTask;
    }
}