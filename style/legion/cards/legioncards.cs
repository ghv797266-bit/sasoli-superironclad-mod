using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.legion.cards;

public sealed class PainStrike : CardModel
{
    public override string PortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/ironclad/bash.tres");
    public override string BetaPortraitPath => PortraitPath;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<VulnerablePower>(2m)
    ];

    public PainStrike() : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is null)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target,
            DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars[nameof(VulnerablePower)].UpgradeValueBy(1m);
    }
}

public abstract class TacticCard : CardModel
{
    public abstract sasoli_superironclad_mod.legion.TacticType Technique { get; }

    public override string PortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/ironclad/bash.tres");
    public override string BetaPortraitPath => PortraitPath;

    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected TacticCard() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}

public sealed class StrategyAttack : TacticCard
{
    public override sasoli_superironclad_mod.legion.TacticType Technique => sasoli_superironclad_mod.legion.TacticType.Strategy;
}

public sealed class PrecisionAttack : TacticCard
{
    public override sasoli_superironclad_mod.legion.TacticType Technique => sasoli_superironclad_mod.legion.TacticType.Precision;
}

public sealed class FrenzyAttack : TacticCard
{
    public override sasoli_superironclad_mod.legion.TacticType Technique => sasoli_superironclad_mod.legion.TacticType.Frenzy;
}

public sealed class DistractingAttack : TacticCard
{
    public override TacticType Technique => TacticType.Distraction;
}

public sealed class AllOutAttack : TacticCard
{
    public override TacticType Technique => TacticType.AllOut;
}

public sealed class DisarmingAttack : TacticCard
{
    public override TacticType Technique => TacticType.Disarm;
}

public sealed class StunningAttack : TacticCard
{
    public override TacticType Technique => TacticType.Stun;
}

public sealed class Counterattack : TacticCard
{
    public override TacticType Technique => TacticType.Counter;
}
