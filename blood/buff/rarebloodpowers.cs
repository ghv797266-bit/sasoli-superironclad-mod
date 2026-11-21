using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;

namespace sasoli_superironclad_mod;

public sealed class BloodPayPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        room.AddExtraReward(Owner.Player, new GoldReward(Amount, Owner.Player));
        return Task.CompletedTask;
    }
}

public sealed class DesperateReplayPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner.Creature == Owner && card.Type == CardType.Attack && Owner.CombatState.CurrentSide == Owner.Side)
            return playCount + (int)Amount;
        return playCount;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}

public sealed class ForMyUsePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}

public sealed class CrimsonCloakPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side,
        IReadOnlyList<Creature> participants, MegaCrit.Sts2.Core.Combat.ICombatState combatState)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await CreatureCmd.Damage(choiceContext, Owner, 1m, ValueProp.Unblockable | ValueProp.Unpowered, Owner);
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && result.UnblockedDamage > 0 &&
            BloodWarriorTurnStartDamage.IsOwnerTurnDamageOrStartTick(Owner, props, dealer, cardSource))
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null, fast: true);
    }
}

public sealed class BloodbathPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side,
        IReadOnlyList<Creature> participants, MegaCrit.Sts2.Core.Combat.ICombatState combatState)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await CreatureCmd.Damage(choiceContext, Owner, 1m, ValueProp.Unblockable | ValueProp.Unpowered, Owner);
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 ||
            !BloodWarriorTurnStartDamage.IsOwnerTurnDamageOrStartTick(Owner, props, dealer, cardSource))
            return;

        foreach (Creature enemy in Owner.CombatState.HittableEnemies.ToArray())
            await CreatureCmd.Damage(choiceContext, enemy, Amount, ValueProp.Move, Owner);
    }
}

// Inferno's turn-start self-damage can be dispatched before CurrentSide reflects the player's turn.
[HarmonyPatch(typeof(InfernoPower), nameof(InfernoPower.AfterDamageReceived))]
internal static class InfernoTurnStartDamagePatch
{
    private static bool Prefix(
        InfernoPower __instance,
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        ref Task __result)
    {
        if (!IroncladStyleController.IsBloodWarrior || target != __instance.Owner || result.UnblockedDamage <= 0 ||
            __instance.Owner.CombatState.CurrentSide == __instance.Owner.Side ||
            !BloodWarriorTurnStartDamage.IsOwnerTurnDamageOrStartTick(__instance.Owner, props, dealer, cardSource))
            return true;

        __result = TriggerInferno(__instance, choiceContext);
        return false;
    }

    private static async Task TriggerInferno(InfernoPower power, PlayerChoiceContext choiceContext)
    {
        foreach (Creature enemy in power.CombatState.HittableEnemies.ToArray())
            await CreatureCmd.Damage(choiceContext, enemy, power.Amount, ValueProp.Unpowered, power.Owner);
    }
}

internal static class BloodWarriorTurnStartDamage
{
    public static bool IsOwnerTurnDamageOrStartTick(Creature owner, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (owner.CombatState.CurrentSide == owner.Side)
            return true;

        return dealer == owner && cardSource is null &&
            props.HasFlag(ValueProp.Unblockable) && props.HasFlag(ValueProp.Unpowered) &&
            !props.HasFlag(ValueProp.Move);
    }
}

public sealed class NeckboundExecutionPower : PowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
        MegaCrit.Sts2.Core.Combat.CombatSide side, IEnumerable<Creature> participants)
    {
        if (Applier is not null && participants.Contains(Applier))
            await PowerCmd.Remove(this);
    }
}

public sealed class HeartSeizurePower : PowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && !Owner.IsDead && Owner.CurrentHp < Amount)
            await CreatureCmd.Kill(Owner);
    }
}

public sealed class EndlessBloodSeaPower : PowerModel
{
    private CardModel? _sourceCard;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override bool IsVisibleInternal => false;

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _sourceCard = cardSource;
        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_sourceCard is null || !target.IsEnemy || !target.IsDead || target.HasPower<MinionPower>() || dealer != target)
            return Task.CompletedTask;
        if (!props.HasFlag(ValueProp.Unblockable) || !props.HasFlag(ValueProp.Unpowered) || props.HasFlag(ValueProp.Move))
            return Task.CompletedTask;

        DynamicVar bleed = _sourceCard.DynamicVars[nameof(BleedingBuff)];
        bleed.UpgradeValueBy(bleed.BaseValue);
        return Task.CompletedTask;
    }
}

public sealed class BloodhoundPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}

public sealed class FleshIsWeakPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(MegaCrit.Sts2.Core.Combat.CombatSide side,
        IReadOnlyList<Creature> participants, MegaCrit.Sts2.Core.Combat.ICombatState combatState)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }

    public override async Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || dealer is null || dealer.IsPlayer || amount <= 0m)
            return;

        decimal unblockedDamage = props.HasFlag(ValueProp.Unblockable)
            ? amount
            : System.Math.Max(amount - Owner.Block, 0m);
        if (unblockedDamage <= 0m)
            return;

        await PowerCmd.Apply<BleedingBuff>(choiceContext, Owner,
            (int)System.Math.Ceiling((double)unblockedDamage), dealer, cardSource);
        await PowerCmd.Apply<BufferPower>(choiceContext, Owner, 1m, Owner, cardSource);
    }
}

[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.GainBlock), new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), typeof(CardPlay), typeof(bool) })]
internal static class ForMyUseBlockPatch
{
    private static bool Prefix(Creature creature, decimal amount, ValueProp props, CardPlay? cardPlay, bool fast, ref Task<decimal> __result)
    {
        if (creature.IsPlayer || amount <= 0m || creature.CombatState is not { } combatState)
            return true;

        ForMyUsePower? power = combatState.PlayerCreatures
            .Select(playerCreature => playerCreature.GetPower<ForMyUsePower>())
            .FirstOrDefault(candidate => candidate is not null);
        if (power is null)
            return true;

        __result = ConvertPreventedBlockToBleeding(power, creature, amount, cardPlay);
        return false;
    }

    private static async Task<decimal> ConvertPreventedBlockToBleeding(
        ForMyUsePower power, Creature creature, decimal amount, CardPlay? cardPlay)
    {
        await PowerCmd.Apply<BleedingBuff>(new BlockingPlayerChoiceContext(), creature,
            amount, power.Owner, cardPlay?.Card);
        return 0m;
    }
}
