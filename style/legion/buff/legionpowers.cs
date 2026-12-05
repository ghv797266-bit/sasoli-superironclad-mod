using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace sasoli_superironclad_mod.legion;

// Runtime switches used for incremental tactic diagnosis.
public static class LegionTacticsDiagnosticMode
{
    public const bool Disabled = false;
    public const bool AttackEffectsEnabled = true;
}

public sealed class TacticalDicePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => false;
}

public sealed class DisarmedPower : PowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
            await PowerCmd.TickDownDuration(this);
    }

    public override decimal ModifyDamageMultiplicative(Creature creature, decimal amount, ValueProp props,
        Creature dealer, CardModel cardSource, CardPlay cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack())
            return 1m;

        // Weak owns the combined multiplier when both powers are present.
        if (dealer.HasPower<WeakPower>())
            return 1m;

        decimal multiplier = 0.75m;
        PaperKrane paperKrane = creature?.Player?.GetRelic<PaperKrane>();
        if (paperKrane is not null)
            multiplier = paperKrane.ModifyWeakMultiplier(creature, multiplier, props, dealer, cardSource);

        DebilitatePower debilitate = dealer.GetPower<DebilitatePower>();
        if (debilitate is not null)
            multiplier = debilitate.ModifyWeakMultiplier(dealer, multiplier, props, dealer, cardSource);

        return multiplier;
    }

    public decimal ModifyWeakMultiplier(decimal multiplier) => multiplier - 0.25m;
}

[HarmonyPatch(typeof(WeakPower), nameof(WeakPower.ModifyDamageMultiplicative))]
internal static class DisarmedWeakMultiplierPatch
{
    private static void Postfix(WeakPower __instance, ValueProp __2, Creature __3, ref decimal __result)
    {
        if (__3 != __instance.Owner || !__2.IsPoweredAttack())
            return;

        DisarmedPower disarmed = __3.GetPower<DisarmedPower>();
        if (disarmed is not null)
            __result = disarmed.ModifyWeakMultiplier(__result);
    }
}

public enum TacticType
{
    None,
    Strategy,
    Precision,
    Frenzy,
    Distraction,
    AllOut,
    Disarm,
    Stun,
    Counter
}

internal static class LegionTactics
{
    internal static event System.Action<TacticType>? TechniqueTriggered;
    internal static TacticType Pending { get; private set; }
    internal static Player? Player { get; private set; }
    internal static int DiceToSpendOnNextAttack { get; set; }

    internal static void Arm(Player player, TacticType tactic)
    {
        Player = player;
        Pending = tactic;
        DiceToSpendOnNextAttack = 0;
    }

    internal static void Cancel()
    {
        Pending = TacticType.None;
        DiceToSpendOnNextAttack = 0;
    }

    internal static bool IsArmedFor(Player player, CardModel card) =>
        Player == player && Pending != TacticType.None && card.Type == CardType.Attack;

    internal static int DiceRequiredFor(CardModel card, Player player) => Pending switch
    {
        TacticType.Strategy => System.Math.Max(card.EnergyCost.GetAmountToSpend() - player.PlayerCombatState.Energy, 0),
        TacticType.Precision or TacticType.Distraction or TacticType.AllOut or TacticType.Disarm or TacticType.Counter => 1,
        TacticType.Stun => 2,
        TacticType.Frenzy => 3,
        _ => 0
    };

    internal static async Task OnAttackPlayed(PlayerChoiceContext context, CardPlay play, Creature owner)
    {
        if (!IsArmedFor(play.Player, play.Card))
            return;

        TacticType triggeredTactic = Pending;
        // Automatic card plays can skip SpendEnergy; fixed-price techniques still cost dice.
        int dice = triggeredTactic == TacticType.Strategy
            ? DiceToSpendOnNextAttack
            : DiceRequiredFor(play.Card, play.Player);
        TacticalDicePower? dicePower = owner.GetPower<TacticalDicePower>();
        bool canPay = dice == 0 || (dicePower is not null && dicePower.Amount >= dice);

        if (canPay && dice > 0 && dicePower is not null)
        {
            for (int i = 0; i < dice; i++)
                await PowerCmd.Decrement(dicePower);
        }

        Cancel();
        if (canPay && dice > 0 && play.Card is cards.PunitiveStrike)
            await PowerCmd.Apply<TacticalDicePower>(context, owner, dice, owner, play.Card);
        if (canPay && (dice > 0 || triggeredTactic is TacticType.Precision or TacticType.Frenzy))
        {
            TechniqueTriggered?.Invoke(triggeredTactic);
            ExecutionPower execution = owner.GetPower<ExecutionPower>();
            if (execution is not null)
                await execution.OnTechniqueTriggered(context);
        }
    }
}

public static class LegionTacticPile
{
    private static readonly System.Collections.Generic.List<cards.TacticCard> AdditionalTechniques = [];
    internal static event System.Action? Changed;

    public static void ResetForCombat()
    {
        AdditionalTechniques.Clear();
        Changed?.Invoke();
    }

    public static void Add<T>() where T : cards.TacticCard
    {
        if (AdditionalTechniques.Any(card => card is T))
            return;

        AdditionalTechniques.Add(ModelDb.Card<T>());
        Changed?.Invoke();
    }

    internal static System.Collections.Generic.IEnumerable<cards.TacticCard> GetCards()
    {
        yield return ModelDb.Card<cards.StrategyAttack>();
        yield return ModelDb.Card<cards.PrecisionAttack>();
        yield return ModelDb.Card<cards.FrenzyAttack>();
        foreach (cards.TacticCard card in AdditionalTechniques)
            yield return card;
    }
}

public sealed class LegionTacticsPower : PowerModel
{
    private bool _resolvingFollowUp;
    private readonly HashSet<Creature> _stunnedThisCard = [];
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override bool IsVisibleInternal => false;

    public override decimal ModifyDamageMultiplicative(Creature creature, decimal amount, ValueProp props,
        Creature dealer, CardModel cardSource, CardPlay cardPlay)
    {
        if (!LegionTacticsDiagnosticMode.AttackEffectsEnabled)
            return 1m;

        if (dealer != Owner || !props.IsPoweredAttack() || cardSource is null ||
            !LegionTactics.IsArmedFor(Owner.Player, cardSource) || LegionTactics.Pending != TacticType.Frenzy)
            return 1m;

        int requiredDice = LegionTactics.DiceRequiredFor(cardSource, Owner.Player);
        TacticalDicePower dice = Owner.GetPower<TacticalDicePower>();
        return (dice?.Amount ?? 0) >= requiredDice ? 2m : 1m;
    }

    public override decimal ModifyDamageAdditive(Creature target, decimal amount, ValueProp props,
        Creature dealer, CardModel cardSource, CardPlay cardPlay)
    {
        return LegionTacticsDiagnosticMode.AttackEffectsEnabled && dealer == Owner &&
            props.IsPoweredAttack() && cardSource is not null &&
            LegionTactics.IsArmedFor(Owner.Player, cardSource) &&
            LegionTactics.Pending == TacticType.Precision &&
            (Owner.GetPower<TacticalDicePower>()?.Amount ?? 0) >= 1 ? 4m : 0m;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!LegionTacticsDiagnosticMode.AttackEffectsEnabled)
            return;

        if (cardPlay.Player == Owner.Player && cardPlay.Card.Type == CardType.Attack)
        {
            await LegionTactics.OnAttackPlayed(choiceContext, cardPlay, Owner);
            _stunnedThisCard.Clear();
        }
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature dealer,
        DamageResult result, ValueProp props, Creature target, CardModel cardSource)
    {
        if (!LegionTacticsDiagnosticMode.AttackEffectsEnabled || _resolvingFollowUp ||
            dealer != Owner || cardSource is null || !props.IsPoweredAttack() ||
            !LegionTactics.IsArmedFor(Owner.Player, cardSource) || target.Side == Owner.Side ||
            result.UnblockedDamage <= 0)
            return;

        int required = LegionTactics.DiceRequiredFor(cardSource, Owner.Player);
        if ((Owner.GetPower<TacticalDicePower>()?.Amount ?? 0) < required)
            return;

        _resolvingFollowUp = true;
        try
        {
            switch (LegionTactics.Pending)
            {
                case TacticType.Distraction when target.IsAlive:
                    await PowerCmd.Apply<VulnerablePower>(choiceContext, target, 2m, Owner, cardSource);
                    break;
                case TacticType.Disarm when target.IsAlive:
                    await PowerCmd.Apply<DisarmedPower>(choiceContext, target, 2m, Owner, cardSource);
                    break;
                case TacticType.Stun when target.IsAlive && target.IsMonster:
                    if (_stunnedThisCard.Add(target))
                        await CreatureCmd.Stun(target);
                    break;
                case TacticType.AllOut:
                    Creature[] enemies = Owner.CombatState.HittableEnemies.Where(enemy => enemy.IsAlive).ToArray();
                    if (enemies.Length > 0)
                        await CreatureCmd.Damage(choiceContext, enemies, result.UnblockedDamage,
                            ValueProp.Unpowered, Owner, cardSource, null);
                    break;
                case TacticType.Counter when Owner.IsAlive:
                    await PowerCmd.Apply<TemporaryThornsPower>(choiceContext, Owner,
                        result.UnblockedDamage, Owner, cardSource);
                    break;
            }
        }
        finally
        {
            _resolvingFollowUp = false;
        }
    }
}

public sealed class TemporaryThornsPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        decimal amount, ValueProp props, Creature dealer, CardModel cardSource)
    {
        if (target == Owner && dealer is not null && dealer != Owner && props.IsPoweredAttack())
            await CreatureCmd.Damage(choiceContext, dealer, Amount,
                ValueProp.Unpowered | ValueProp.SkipHurtAnim, Owner, null, null);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
            await PowerCmd.Remove(this);
    }
}

internal static class LegionDamageDiagnostics
{
    private static readonly HashSet<string> Reported = [];

    internal static void Report(string hook, Creature target, Creature dealer, CardModel? card,
        decimal before, decimal after)
    {
        if (System.Math.Abs(before) < 100m && System.Math.Abs(after) < 100m)
            return;

        string message = $"[Legion damage diagnostic] {hook}: card={card?.GetType().Name ?? "<none>"}, " +
                         $"dealer={dealer.GetType().Name}, target={target.GetType().Name}, " +
                         $"before={before}, after={after}, tactic={LegionTactics.Pending}";
        if (Reported.Add(message))
        GD.Print(message);
    }
}

[HarmonyPatch]
internal static class LegionStrategyCanPlayPatch
{
    private static bool Prepare() => !LegionTacticsDiagnosticMode.Disabled && LegionTacticsDiagnosticMode.AttackEffectsEnabled;

    private static System.Reflection.MethodBase TargetMethod() =>
        AccessTools.Method(typeof(CardModel), nameof(CardModel.CanPlay),
        [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()])!;

    private static void Postfix(CardModel __instance, ref bool __result, ref UnplayableReason __0)
    {
        if (__instance.Type != CardType.Attack || !LegionTactics.IsArmedFor(__instance.Owner, __instance))
            return;

        TacticalDicePower? dice = __instance.Owner.Creature.GetPower<TacticalDicePower>();
        int requiredDice = LegionTactics.DiceRequiredFor(__instance, __instance.Owner);

        if (LegionTactics.Pending != TacticType.Strategy &&
            (dice?.Amount ?? 0) < requiredDice)
        {
            __result = false;
            __0 = UnplayableReason.BlockedByHook;
            return;
        }

        if (__result || __0 != UnplayableReason.EnergyCostTooHigh || LegionTactics.Pending != TacticType.Strategy)
            return;

        int missing = requiredDice;
        if (missing > 0 && dice is not null && dice.Amount >= missing)
        {
            __result = true;
            __0 = UnplayableReason.None;
        }
    }
}

[HarmonyPatch]
internal static class LegionStrategyEnergyPatch
{
    private static bool Prepare() => !LegionTacticsDiagnosticMode.Disabled && LegionTacticsDiagnosticMode.AttackEffectsEnabled;

    private static System.Reflection.MethodBase TargetMethod() =>
        AccessTools.Method(typeof(CardModel), "SpendEnergy")!;

    private static void Prefix(CardModel __instance, ref int __0)
    {
        if (!LegionTactics.IsArmedFor(__instance.Owner, __instance))
            return;

        if (LegionTactics.Pending == TacticType.Strategy)
        {
            int availableEnergy = System.Math.Max(0, __instance.Owner.PlayerCombatState.Energy);
            int missing = System.Math.Max(0, __0 - availableEnergy);
            TacticalDicePower dice = __instance.Owner.Creature.GetPower<TacticalDicePower>();
            if ((dice?.Amount ?? 0) < missing)
                return;

            LegionTactics.DiceToSpendOnNextAttack = missing;
            __0 -= missing;
        }
        else
        {
            LegionTactics.DiceToSpendOnNextAttack = LegionTactics.DiceRequiredFor(__instance, __instance.Owner);
        }
    }
}

