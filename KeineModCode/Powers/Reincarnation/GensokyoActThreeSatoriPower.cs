using KeineMod.KeineModCode.Cards.Special;
using MegaCrit.Sts2.Core.HoverTips;

namespace KeineMod.KeineModCode.Powers.Reincarnation;

public class GensokyoActThreeSatoriPower : ReincarnationPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ThoughtSteal>()];
}