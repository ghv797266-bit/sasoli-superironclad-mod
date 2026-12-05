using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.legion;

public sealed class LegionBarricadePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldClearBlock(Creature creature) => creature != Owner;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature == Owner)
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class NextTurnDicePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner)
            return;
        int dice = Amount;
        await PowerCmd.Remove(this);
        await PowerCmd.Apply<TacticalDicePower>(context, Owner, dice, Owner, null);
    }
}

public sealed class TauntDrawPower : PowerModel
{
    private bool _hadBlock;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState state)
    {
        // This hook runs before the engine clears start-of-turn Block.
        if (side == CombatSide.Player && participants.Contains(Owner))
            _hadBlock = Owner.Block > 0;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner)
            return;
        int cards = Amount;
        await PowerCmd.Remove(this);
        if (_hadBlock)
            await CardPileCmd.Draw(context, cards, player);
    }
}

public sealed class DisciplinePower : PowerModel
{
    private bool _checkedThisTurn;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState state)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
            _checkedThisTurn = false;
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner) || _checkedThisTurn)
            return;
        _checkedThisTurn = true;
        // Read the entire turn, including cards played before Discipline entered play.
        CardType[] types = CombatManager.Instance.History.CardPlaysStarted
            .Where(entry => entry.CardPlay.Player == Owner.Player && entry.HappenedThisTurn(Owner.CombatState))
            .Select(entry => entry.CardPlay.Card.Type).ToArray();
        if (types.Length == 0 || types[0] != CardType.Attack || types[^1] != CardType.Skill)
            return;
        await CreatureCmd.GainBlock(Owner, 8m * Amount, ValueProp.Unpowered, null);
        await PowerCmd.Apply<TacticalDicePower>(context, Owner, Amount, Owner, null);
    }
}

public sealed class ExecutionPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    // Amount stores the total Block granted by all stacked copies.
    public override PowerStackType StackType => PowerStackType.Counter;

    internal async Task OnTechniqueTriggered(PlayerChoiceContext context)
    {
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class NoMoreDicePower : PowerModel
{
    // A lasting card rule, not an Artifact-blockable debuff.
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target,
        decimal amount, Creature applier, out decimal modifiedAmount)
    {
        modifiedAmount = amount;
        if (target != Owner || canonicalPower is not TacticalDicePower || amount <= 0m)
            return false;
        modifiedAmount = 0m;
        return true;
    }
}

public sealed class WarDrumsPower : PowerModel
{
    private int _hits;
    private int _round = -1;
    private int _playerTurn = -1;
    private CombatSide _side;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature dealer,
        DamageResult result, ValueProp props, Creature target, CardModel cardSource)
    {
        if (dealer != Owner || target.Side == Owner.Side || result.UnblockedDamage <= 0)
            return;
        ICombatState state = Owner.CombatState;
        int turn = Owner.Player.PlayerCombatState.TurnNumber;
        if (_round != state.RoundNumber || _side != state.CurrentSide || _playerTurn != turn)
        {
            _hits = 0;
            _round = state.RoundNumber;
            _side = state.CurrentSide;
            _playerTurn = turn;
        }
        if (_hits >= 3)
            return;
        // Reserve the trigger before drawing, so nested damage cannot exceed the limit.
        _hits++;
        await CardPileCmd.Draw(context, Amount, Owner.Player);
    }
}
