using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using sasoli_superironclad_mod;

namespace sasoli_superironclad_mod.cards;

public sealed class NeckboundExecution : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BleedingBuff>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14m, ValueProp.Move)];
    public NeckboundExecution() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is null) return;
        await PowerCmd.Apply<NeckboundExecutionPower>(context, play.Target, 1m, Owner.Creature, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}

public sealed class BloodStorm : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<InjuryBuff>(), HoverTipFactory.FromPower<BleedingBuff>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7m, ValueProp.Move), new PowerVar<InjuryBuff>(1m)];
    public BloodStorm() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (Creature enemy in CombatState.HittableEnemies.ToArray())
        {
            bool bleeding = enemy.HasPower<BleedingBuff>();
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(enemy).Execute(context);
            await PowerCmd.Apply<InjuryBuff>(context, enemy, DynamicVars[nameof(InjuryBuff)].BaseValue, Owner.Creature, this);
            if (bleeding)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(enemy).Execute(context);
                await PowerCmd.Apply<InjuryBuff>(context, enemy, DynamicVars[nameof(InjuryBuff)].BaseValue, Owner.Creature, this);
            }
        }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

public sealed class HeartSeizure : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<InjuryBuff>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<InjuryBuff>(5m), new DynamicVar("Threshold", 30m)];
    public HeartSeizure() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is null) return;
        await PowerCmd.Apply<InjuryBuff>(context, play.Target, DynamicVars[nameof(InjuryBuff)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<HeartSeizurePower>(context, play.Target, DynamicVars["Threshold"].BaseValue, Owner.Creature, this);
        if (play.Target.CurrentHp < DynamicVars["Threshold"].BaseValue)
            await CreatureCmd.Kill(play.Target);
    }
    protected override void OnUpgrade()
    {
        DynamicVars[nameof(InjuryBuff)].UpgradeValueBy(3m);
        DynamicVars["Threshold"].UpgradeValueBy(10m);
    }
}

public sealed class EndlessBloodSea : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BleedingBuff>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BleedingBuff>(10m)];
    public EndlessBloodSea() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is null) return;
        await PowerCmd.Apply<BleedingBuff>(context, play.Target, DynamicVars[nameof(BleedingBuff)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<EndlessBloodSeaPower>(context, Owner.Creature, 1m, Owner.Creature, this);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class Bloodhound : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<InjuryBuff>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate];
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public Bloodhound() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<BloodhoundPower>(context, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class FleshIsWeak : CardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public FleshIsWeak() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<FleshIsWeakPower>(context, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
