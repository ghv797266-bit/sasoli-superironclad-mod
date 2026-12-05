using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sasoli_superironclad_mod;

public sealed class BleedingBuff : PowerModel
{
    // 效果类型
    public override PowerType Type => PowerType.Debuff;

    // 效果堆叠类型
    public override PowerStackType StackType => PowerStackType.Counter;

    // 叠加的行为
    public override PowerInstanceType InstanceType =>
    PowerInstanceType.None;

    // 允许层数为负数
    public override bool AllowNegative => false;

    // 效果的附加提示
    protected override List<IHoverTip> ExtraHoverTips =>
        [
            HoverTipFactory.Static(StaticHoverTip.Block)
        ];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        // 这个状态只处理它自己的持有者受到的攻击行动伤害。
        if (target != Owner)
            return;

        if (!props.HasFlag(ValueProp.Move))
            return;

        // 完全被格挡、没有实际损失生命时不触发。
        if (result.UnblockedDamage <= 0)
            return;

        // Calculate from the creature that dealt the triggering attack.
        decimal bleedDamage = BleedDamageCalculator.Calculate(dealer);
        if (Owner.GetPower<NeckboundExecutionPower>() is not null &&
            Owner.CombatState.CurrentSide == dealer?.Side)
            bleedDamage *= 2m;

        // Unblockable prevents block; Unpowered prevents Strength and similar scaling.
        Flash();
        await CreatureCmd.Damage(
        choiceContext,
        Owner,
        bleedDamage,
        ValueProp.Unblockable | ValueProp.Unpowered,
        Owner);

        // 触发后移除一层状态。
        await PowerCmd.Decrement(this);
    }
}

