using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace KeineMod.KeineModCode.Stances;

public abstract class KeineStanceModel : AbstractModel
{
    private Player? _player;

    private StanceVfxController? _vfx;

    public Player Owner => _player ?? throw new InvalidOperationException("Not a mutable instance");

    private LocString Title => new("powers", "Watcher".ToUpperInvariant() + "-" + ((AbstractModel)this).Id.Entry + ".title");

    private LocString Description => new("powers", "Watcher".ToUpperInvariant() + "-" + ((AbstractModel)this).Id.Entry + ".description");

    protected abstract StanceVfxConfig VfxConfig { get; }

    public IEnumerable<string> AssetPaths => VfxConfig.AssetPaths;

    public KeineStanceModel ToMutable(Player player)
    {
        var keineStanceModel = (KeineStanceModel)(object)((AbstractModel)this).MutableClone();
        keineStanceModel._player = player;
        return keineStanceModel;
    }

    public virtual async Task OnEnterStance(PlayerChoiceContext choiceContext, Player owner, CardModel? source)
    {
        _vfx = new StanceVfxController(VfxConfig);
        await _vfx.OnEnter(owner.Creature);
    }

    public virtual async Task OnExitStance(PlayerChoiceContext choiceContext, Player owner, CardModel? source)
    {
        if (_vfx != null) await _vfx.OnExit(owner.Creature);
        _vfx = null;
    }
}