using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using sasoli_superironclad_mod;

namespace sasoli_superironclad_mod.cards;

public sealed class BloodMist : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<BleedingBuff>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(8m, BlockProps.cardUnpowered), new PowerVar<BleedingBuff>(5m)];

    public BloodMist() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue,
            BlockProps.cardUnpowered, cardPlay);
        await PowerCmd.Apply<BleedingBuff>(choiceContext, cardPlay.Target,
            DynamicVars[nameof(BleedingBuff)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars[nameof(BleedingBuff)].UpgradeValueBy(3m);
    }
}
