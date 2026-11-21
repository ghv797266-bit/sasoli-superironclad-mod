using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace sasoli_superironclad_mod;

/// <summary>
/// Implement this on a relic to have its current bleed modifiers counted while it is owned.
/// Values are read live, so removing the relic removes its contribution immediately.
/// </summary>
public interface IBleedDamageModifierRelic
{
	decimal BleedDamageBonus { get; }

	decimal BleedDamageMultiplier { get; }
}

/// <summary>
/// Calculates bleed damage for the creature that dealt the triggering attack.
/// </summary>
public static class BleedDamageCalculator
{
	public const decimal BaseBleedDamage = 2m;

	public static decimal Calculate(Creature? dealer)
	{
		if (dealer == null)
		{
			return BaseBleedDamage;
		}

		decimal relicBonus = 0m;
		decimal relicMultiplier = 1m;
		decimal personalCombatBonus = 0m;
		decimal turnMultiplier = 1m;

		if (dealer.Player is { } player)
		{
			// A player's run-long modifiers come only from that player's currently owned relics.
			foreach (IBleedDamageModifierRelic relic in player.Relics.OfType<IBleedDamageModifierRelic>())
			{
				relicBonus += relic.BleedDamageBonus;
				relicMultiplier *= relic.BleedDamageMultiplier;
			}

		}

		// Killing Attainment is applied to every player; all other powers are read only from this dealer.
		int sharedCombatBonus = dealer.GetPower<KillingAttainmentPower>()?.Amount ?? 0;
		personalCombatBonus = dealer.GetPower<PersonalBleedDamageBonusPower>()?.Amount ?? 0;

		foreach (BleedDamageMultiplierPower power in dealer.GetPowerInstances<BleedDamageMultiplierPower>())
		{
			// Each instance stores an arbitrary factor (2, 3, etc.) and expires at this dealer's turn end.
			turnMultiplier *= power.Amount;
		}

		decimal damage = (BaseBleedDamage + relicBonus + sharedCombatBonus + personalCombatBonus)
			* relicMultiplier
			* turnMultiplier;

		return damage < 0m ? 0m : damage;
	}
}
