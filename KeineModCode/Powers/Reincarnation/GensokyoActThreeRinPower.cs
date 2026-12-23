using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;

namespace KeineMod.KeineModCode.Powers.Reincarnation;

public class GensokyoActThreeRinPower : ReincarnationPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Soul>()];
}