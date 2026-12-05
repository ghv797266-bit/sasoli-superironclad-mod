using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.legion.cards;

public sealed class LegionBully : LegionCard
{
    protected override string PortraitName => "bully";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(4m), new ExtraDamageVar(2m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((_, target) => VulnerableAndWeakStacks(target))
    ];
    internal static int VulnerableAndWeakStacks(Creature target) => target is null ? 0 :
        target.GetPowerAmount<VulnerablePower>() + target.GetPowerAmount<WeakPower>();
    public LegionBully() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).Targeting(play.Target).Execute(context);
    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(1m);
}

public sealed class LegionUppercut : LegionCard
{
    protected override string PortraitName => "uppercut";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(13m, ValueProp.Move), new PowerVar<VulnerablePower>(1m), new PowerVar<WeakPower>(1m)];
    public LegionUppercut() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Attack(context, play);
        if (play.Target is not { IsAlive: true })
            return;
        await PowerCmd.Apply<VulnerablePower>(context, play.Target, DynamicVars[nameof(VulnerablePower)].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(context, play.Target, DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars[nameof(VulnerablePower)].UpgradeValueBy(1m);
        DynamicVars[nameof(WeakPower)].UpgradeValueBy(1m);
    }
}

public sealed class LegionPillage : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7m, ValueProp.Move)];
    public LegionPillage() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Attack(context, play);
        CardPile hand = PileType.Hand.GetPile(Owner);
        int attacks = hand.Cards.Count(card => card.Type == CardType.Attack);
        int skills = hand.Cards.Count(card => card.Type == CardType.Skill);
        CardType neededType = attacks < skills ? CardType.Attack : CardType.Skill;
        int toGenerate = Math.Abs(attacks - skills);
        CardModel[] pool = Owner.Character.CardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(card => card.Type == neededType).ToArray();
        // A fixed deficit and the normal hand limit prevent generation loops when the hand is full.
        for (int i = 0; i < toGenerate && hand.Cards.Count < CardPile.MaxCardsInHand; i++)
        {
            CardModel generated = CardFactory.GetDistinctForCombat(Owner, pool, 1,
                Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();
            if (generated is null)
                break;
            FreeUntilPlayed(generated);
            await CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, Owner);
        }
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

public sealed class LegionBludgeon : LegionCard
{
    protected override string PortraitName => "bludgeon";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(32m, ValueProp.Move)];
    public LegionBludgeon() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) => await Attack(context, play);
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(10m);
}

public sealed class InsulateFlames : LegionCard
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10m, ValueProp.Move)];
    public InsulateFlames() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        bool repeat = !PileType.Exhaust.GetPile(Owner).Cards.Any(card => card.Type == CardType.Skill);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (repeat)
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4m);
}

public sealed class LegionTaunt : LegionCard
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4m, ValueProp.Move), new CardsVar(1)];
    public LegionTaunt() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<TauntDrawPower>(context, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}

public sealed class Awe : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WeakPower>(2m)];
    public Awe() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<WeakPower>(context, CombatState.HittableEnemies,
            DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars[nameof(WeakPower)].UpgradeValueBy(1m);
}

public sealed class SeizeInitiative : LegionCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    public SeizeInitiative() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<TacticalDicePower>(context, Owner.Creature, 1m, Owner.Creature, this);
        await CardPileCmd.Draw(context, 2m, Owner);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class NeverForgotten : LegionCard
{
    protected override bool HasEnergyCostX => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    // Cards is the upgrade bonus added to the resolved X value.
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(0)];
    public NeverForgotten() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int count = ResolveEnergyXValue() + DynamicVars.Cards.IntValue;
        if (count <= 0)
            return;
        CardModel[] selected = (await CardSelectCmd.FromCombatPile(context, PileType.Exhaust.GetPile(Owner), Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, count))).ToArray();
        await CardPileCmd.Add(selected, PileType.Hand);
    }
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

public sealed class EagerForBattle : LegionCard
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(15m, ValueProp.Move)];
    public EagerForBattle() : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.Where(card => card.Type == CardType.Attack))
            card.EnergyCost.AddUntilPlayed(-1);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(5m);
}

public sealed class Discipline : LegionCard
{
    public Discipline() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        await PowerCmd.Apply<DisciplinePower>(context, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class Execution : LegionCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3m, ValueProp.Unpowered)];
    public Execution() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ExecutionPower>(context, Owner.Creature,
            DynamicVars.Block.BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(1m);
}

public sealed class MilitaryCareer : LegionCard
{
    public MilitaryCareer() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        LegionTacticPile.Add<AllOutAttack>();
        LegionTacticPile.Add<DisarmingAttack>();
        await CardPileCmd.Draw(context, 1m, Owner);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class StreetHabits : LegionCard
{
    public StreetHabits() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        LegionTacticPile.Add<AllOutAttack>();
        LegionTacticPile.Add<DistractingAttack>();
        await CardPileCmd.Draw(context, 1m, Owner);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
