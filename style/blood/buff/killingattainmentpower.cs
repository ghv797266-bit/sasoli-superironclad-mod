using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace sasoli_superironclad_mod;

/// <summary>
/// Stores Killing Attainment's additive bonus; the card applies it to every player in combat.
/// </summary>
public sealed class KillingAttainmentPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;

    // Amount is extra damage, not final damage. Every player's copy contributes the same shared bonus.
    public override PowerStackType StackType => PowerStackType.Counter;
}
