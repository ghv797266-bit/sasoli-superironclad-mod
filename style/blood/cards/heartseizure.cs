using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace sasoli_superironclad_mod.cards;

public sealed class HeartSeizure : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<InjuryBuff>(), HoverTipFactory.FromPower<DoomPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<InjuryBuff>(5m), new PowerVar<DoomPower>(30m)];
    public HeartSeizure() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is null) return;
        await PowerCmd.Apply<InjuryBuff>(context, play.Target, DynamicVars[nameof(InjuryBuff)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<DoomPower>(context, play.Target, DynamicVars[nameof(DoomPower)].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars[nameof(InjuryBuff)].UpgradeValueBy(3m);
        DynamicVars[nameof(DoomPower)].UpgradeValueBy(10m);
    }
}
