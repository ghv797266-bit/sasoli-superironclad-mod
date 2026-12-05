using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sasoli_superironclad_mod.cards;

public sealed class Healing : CardModel
{
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override CardCreationOptions ModifyCardRewardCreationOptions(Player player, CardCreationOptions options)
    {
        var previousFilter = options.CardPoolFilter;
        return options.WithFilter(card =>
            (previousFilter == null || previousFilter(card)) &&
            card is not Healing and not BloodAttack);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(7m)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [(CardKeyword.Exhaust)];
    public Healing()
        : base(
            1,                     
            CardType.Skill,         
            CardRarity.Basic,       
            TargetType.Self)       
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.Heal(base.Owner.Creature, base.DynamicVars.Heal.BaseValue);

    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Heal.UpgradeValueBy(3m);
    }
}
