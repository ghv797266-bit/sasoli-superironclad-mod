using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using sasoli_superironclad_mod;

namespace sasoli_superironclad_mod.cards;

public sealed class BloodInfection : CardModel
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => IsUpgraded ? [] : [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BleedingBuff>(),
        HoverTipFactory.FromPower<PoisonPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public BloodInfection() : base(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (var enemy in CombatState.HittableEnemies)
        {
            int bleeding = enemy.GetPower<BleedingBuff>()?.Amount ?? 0;
            if (bleeding <= 0)
                continue;

            await PowerCmd.Apply<PoisonPower>(choiceContext, enemy, bleeding, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
