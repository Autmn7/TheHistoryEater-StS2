using BaseLib.Abstracts;
using KeineMod.KeineModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace KeineMod.KeineModCode.Badges;

public class SenseiImMokouBadge : CustomBadge
{
    internal const string FlagId = "KEINEMOD-SENSEI_IM_MOKOU_BADGE";

    public SenseiImMokouBadge() : base(requiresWin: false, multiplayerOnly: false)
    {
    }

    public override string CustomBadgeIconPath => "sensei_im_mokou_badge.png".BadgeImagePath();

    public override BadgeRarity Rarity(SerializableRun run, SerializablePlayer player) => BadgeRarity.Silver;

    public override bool IsObtained(SerializableRun run, SerializablePlayer player) => BadgeFlags.Get(player, FlagId);

    public static void Unlock(Player player) => BadgeFlags.Set(player, FlagId);

    public static void RegisterSave() => BadgeFlags.Register(FlagId);
}