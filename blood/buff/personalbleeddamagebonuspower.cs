using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace sasoli_superironclad_mod;

/// <summary>
/// Stores additive bleed damage bonuses that affect only this player's own attacks this combat.
/// </summary>
public sealed class PersonalBleedDamageBonusPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}
