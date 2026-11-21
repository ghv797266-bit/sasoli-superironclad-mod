using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;

namespace sasoli_superironclad_mod;

/// <summary>
/// Prevents this creature from gaining block. Loses one stack at the end of its side's turn.
/// </summary>
public sealed class InjuryBuff : PowerModel
{
    private bool _bloodhoundDamageInProgress;

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyBlockMultiplicative(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // Only affect the creature carrying this debuff; zero multiplier prevents all block sources.
        return target == Owner ? 0m : 1m;
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_bloodhoundDamageInProgress || target != Owner || result.UnblockedDamage <= 0 || dealer?.IsPlayer != true || !props.HasFlag(ValueProp.Move) ||
            !Owner.CombatState.PlayerCreatures.Any(creature => creature.HasPower<BloodhoundPower>()))
            return;

        _bloodhoundDamageInProgress = true;
        try
        {
            await CreatureCmd.Damage(choiceContext, Owner, result.UnblockedDamage,
                ValueProp.Move | ValueProp.Unpowered | ValueProp.Unblockable, dealer);
        }
        finally
        {
            _bloodhoundDamageInProgress = false;
        }
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        // Expire one stack when the afflicted creature's side finishes its turn.
        if (participants.Contains(Owner))
        {
            await PowerCmd.Decrement(this);
        }
    }
}
