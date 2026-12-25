using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Rooms;

namespace KeineMod.KeineModCode.Relics;

public class EvilDragonsGyotaku : KeineModRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(5), new GoldVar(50)];
    
    public override async Task BeforeCombatStart()
    {
        var runState = Owner.RunState;

        if (runState.CurrentRoom is not CombatRoom || runState.CurrentMapPointHistoryEntry?.MapPointType != MapPointType.Unknown) return;

        Flash();
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
    }
}