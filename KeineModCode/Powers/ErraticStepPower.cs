using KeineMod.KeineModCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace KeineMod.KeineModCode.Powers;

public class ErraticStepPower : KeineModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (fromHandDraw || card.Owner.Creature != Owner || card.Owner.Creature.CombatState.CurrentSide != card.Owner.Creature.Side)
            return;
        SfxCmd.Play("se_cat01.wav".SoundEffectPath());
        for (var i = 0; i < 2; ++i)
        {
            var target = Owner.Player?.RunState.Rng.CombatTargets.NextItem(Owner.CombatState.HittableEnemies);
            if (target == null)
                return;
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NScratchVfx.Create(target, true));
            await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner);
        }
    }
}