using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace sasoli_superironclad_mod.legion;

public abstract class LegionMedal : RelicModel
{
    protected abstract int StartingDice { get; }
    protected override string IconBaseName => "burning_blood";
    public override bool ShowCounter => false;
    private bool _grantedThisCombat;

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (LegionTacticsDiagnosticMode.Disabled)
            return;

        if (player != Owner || _grantedThisCombat)
            return;

        _grantedThisCombat = true;
        await PowerCmd.Apply<TacticalDicePower>(choiceContext, player.Creature,
            StartingDice, player.Creature, null);
        if (LegionTacticsDiagnosticMode.AttackEffectsEnabled)
            await PowerCmd.Apply<LegionTacticsPower>(choiceContext, player.Creature,
                1m, player.Creature, null);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _grantedThisCombat = false;
        LegionTactics.Cancel();
        LegionTacticPile.ResetForCombat();
        return Task.CompletedTask;
    }
}

public sealed class OldMedal : LegionMedal
{
    protected override int StartingDice => 1;
    public override MegaCrit.Sts2.Core.Entities.Relics.RelicRarity Rarity => MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Starter;
}

public sealed class GloryMedal : LegionMedal
{
    protected override int StartingDice => 3;
    public override MegaCrit.Sts2.Core.Entities.Relics.RelicRarity Rarity => MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Starter;
}
