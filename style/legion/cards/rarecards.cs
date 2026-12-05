using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.legion.cards;

public sealed class PunitiveStrike : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14m, ValueProp.Move)];
    public PunitiveStrike() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => Attack(context, play);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class SoulCleave : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move)];
    public SoulCleave() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var attacks = PileType.Hand.GetPile(Owner).Cards.Where(card => card.Type == CardType.Attack).ToArray();
        foreach (var card in attacks)
            await CardCmd.Exhaust(context, card);
        if (attacks.Length > 0)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(attacks.Length)
                .FromCard(this, play).Targeting(play.Target).Execute(context);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}

public sealed class LegionImpervious : LegionCard
{
    protected override string PortraitName => "impervious";
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(30m, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public LegionImpervious() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(10m);
}

public sealed class LegionBarricade : LegionCard
{
    protected override string PortraitName => "barricade";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10m, ValueProp.Unpowered)];
    public LegionBarricade() : base(3, CardType.Power, CardRarity.Ancient, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<LegionBarricadePower>(context, Owner.Creature, DynamicVars.Block.BaseValue, Owner.Creature, this);
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Block.UpgradeValueBy(5m);
    }
}

public sealed class LastStand : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Dice", 5m)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public LastStand() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<TacticalDicePower>(context, Owner.Creature, DynamicVars["Dice"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<NoMoreDicePower>(context, Owner.Creature, 1m, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["Dice"].UpgradeValueBy(2m);
}

public sealed class WarDrums : LegionCard
{
    public WarDrums() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<WarDrumsPower>(context, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
