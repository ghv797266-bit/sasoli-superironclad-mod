using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.cards;

public sealed class DeathHarvest : CardModel
{
    private bool _isResolving;
    private decimal _unblockedDamage;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public DeathHarvest() : base(2, CardType.Attack, CardRarity.Ancient, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _unblockedDamage = 0m;
        _isResolving = true;
        try
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState)
                .Execute(choiceContext);
        }
        finally
        {
            _isResolving = false;
        }

        if (_unblockedDamage > 0m)
            await CreatureCmd.Heal(Owner.Creature, _unblockedDamage);
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_isResolving && target.IsEnemy && cardSource == this && result.UnblockedDamage > 0m)
            _unblockedDamage += result.UnblockedDamage;

        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
