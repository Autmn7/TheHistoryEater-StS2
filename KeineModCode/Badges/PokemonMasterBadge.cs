using BaseLib.Abstracts;
using KeineMod.KeineModCode.Cards.Rare;
using KeineMod.KeineModCode.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace KeineMod.KeineModCode.Badges;

public class PokemonMasterBadge : CustomBadge
{
    public PokemonMasterBadge() : base(requiresWin: false, multiplayerOnly: false)
    {
    }

    public override string CustomBadgeIconPath => "pokemon_master_badge.png".BadgeImagePath();

    public override BadgeRarity Rarity(SerializableRun run, SerializablePlayer player)
    {
        var count = GetHighestCapturedBossCount(player);
        return count switch
        {
            >= 5 => BadgeRarity.Gold,
            >= 4 => BadgeRarity.Silver,
            >= 3 => BadgeRarity.Bronze,
            _ => BadgeRarity.None
        };
    }

    public override bool IsObtained(SerializableRun run, SerializablePlayer player)
    {
        return GetHighestCapturedBossCount(player) >= 3;
    }

    private static int GetHighestCapturedBossCount(SerializablePlayer player)
    {
        var highestCount = 0;
        var reincarnationId = ModelDb.Card<Reincarnation>().Id;

        foreach (var savedCard in player.Deck.Where(savedCard => savedCard.Id == reincarnationId))
        {
            if (CardModel.FromSerializable(savedCard) is not Reincarnation reincarnation)
                continue;

            if (string.IsNullOrEmpty(reincarnation.SlayedBossIds))
                continue;

            var count = reincarnation.SlayedBossIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Count();

            highestCount = Math.Max(highestCount, count);
        }

        return highestCount;
    }
}