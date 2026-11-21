using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sasoli_superironclad_mod.cards
{
    public sealed class BloodRain : CardModel
    {
        protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new HpLossVar(1m),
            new DamageVar(5m, ValueProp.Move),
            new HitCountVar(2)
        ];

        public BloodRain()
            : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
        {
        }

        protected override async Task OnPlay(
            PlayerChoiceContext choiceContext,
            CardPlay cardPlay)
        {
            int hitCount = DynamicVars["HitCount"].IntValue;

            for (int i = 0; i < hitCount; i++)
            {
                await CreatureCmd.Damage(
                    choiceContext,
                    Owner.Creature,
                    DynamicVars.HpLoss.BaseValue,
                    ValueProp.Unblockable | ValueProp.Unpowered,
                    this,
                    cardPlay);
            }

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState)
                .Execute(choiceContext);
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(2m);
        }
    }
}
