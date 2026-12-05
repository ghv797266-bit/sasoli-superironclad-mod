using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using sasoli_superironclad_mod;

namespace sasoli_superironclad_mod.cards;

public sealed class KillingAttainment : CardModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BleedingBuff>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<KillingAttainmentPower>(2m)];

    public KillingAttainment()
            : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // This is the shared exception: give every player the same combat-long bonus.
        if (Owner.Creature.CombatState is not { } combatState)
            return;

        foreach (var playerCreature in combatState.PlayerCreatures)
        {
            await PowerCmd.Apply<KillingAttainmentPower>(
                choiceContext,
                playerCreature,
                DynamicVars[nameof(KillingAttainmentPower)].BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(KillingAttainmentPower)].UpgradeValueBy(1m);
    }
}
