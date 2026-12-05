using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using sasoli_superironclad_mod.legion.cards;

namespace sasoli_superironclad_mod.legion;

internal sealed partial class LegionTacticsUi : Control
{
    private readonly Player _player;
    private readonly Label _pending;
    private readonly Button _openButton;
    private bool _selectionInProgress;

    internal LegionTacticsUi(Player player)
    {
        _player = player;
        LegionTactics.Cancel();
        LegionTacticPile.ResetForCombat();
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;

        _openButton = new Button
        {
            Name = "TacticPileButton",
            Text = "战技牌堆 · 战术骰子 0",
            TooltipText = "点击查看并选择战技",
            CustomMinimumSize = new Vector2(220, 48),
            FocusMode = FocusModeEnum.All,
            AnchorLeft = 0,
            AnchorTop = 1,
            AnchorRight = 0,
            AnchorBottom = 1,
            OffsetLeft = 170,
            OffsetTop = -226,
            OffsetRight = 390,
            OffsetBottom = -178
        };
        _openButton.Pressed += OpenTechniqueSelection;
        AddChild(_openButton);

        _pending = new Label
        {
            Name = "PendingTechniqueLabel",
            Text = "点击战技骰子选择一项战技",
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            AnchorLeft = 0,
            AnchorTop = 1,
            AnchorRight = 0,
            AnchorBottom = 1,
            OffsetLeft = 170,
            OffsetTop = -270,
            OffsetRight = 500,
            OffsetBottom = -236,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_pending);

        RefreshState();
        LegionTactics.TechniqueTriggered += OnTechniqueTriggered;
    }

    internal void BeginCombat()
    {
        LegionTactics.Cancel();
        LegionTacticPile.ResetForCombat();
        RefreshState();
    }

    public override void _Process(double delta) => RefreshState();

    public override void _ExitTree() => LegionTactics.TechniqueTriggered -= OnTechniqueTriggered;

    private async void OpenTechniqueSelection()
    {
        if (_selectionInProgress || !IsInsideTree())
            return;

        _selectionInProgress = true;
        _openButton.Disabled = true;
        try
        {
            CardModel[] choices = LegionTacticPile.GetCards()
                .Select(card =>
                {
                    CardModel choice = card.ToMutable();
                    choice.Owner = _player;
                    return choice;
                })
                .ToArray();

            NChooseACardSelectionScreen screen = NChooseACardSelectionScreen.ShowScreen(choices, canSkip: true);
            System.Collections.Generic.IEnumerable<CardModel> selected = await screen.CardsSelected();
            TacticCard? technique = selected.OfType<TacticCard>().FirstOrDefault();
            if (technique is null)
            {
                LegionTactics.Cancel();
                RefreshState();
                return;
            }

            LegionTactics.Arm(_player, technique.Technique);
            PlayFeedback("selected");
            RefreshState();
        }
        catch (System.Exception exception)
        {
            GD.PushError($"战技选择界面打开失败：{exception}");
        }
        finally
        {
            _selectionInProgress = false;
            if (IsInsideTree())
                _openButton.Disabled = false;
        }
    }

    private void RefreshState()
    {
        TacticalDicePower? dice = _player.Creature.GetPower<TacticalDicePower>();
        _openButton.Text = $"战技牌堆 · 战术骰子 {dice?.Amount ?? 0}";
        _pending.Text = LegionTactics.Pending switch
        {
            TacticType.Strategy => "待触发：策略攻击（下一张攻击牌）",
            TacticType.Precision => "待触发：精准攻击（下一张攻击牌）",
            TacticType.Frenzy => "待触发：狂暴攻击（下一张攻击牌）",
            TacticType.Distraction => "待触发：分神攻击（下一张攻击牌）",
            TacticType.AllOut => "待触发：全面攻击（下一张攻击牌）",
            TacticType.Disarm => "待触发：缴械攻击（下一张攻击牌）",
            TacticType.Stun => "待触发：眩晕攻击（下一张攻击牌）",
            TacticType.Counter => "待触发：反击（下一张攻击牌）",
            _ => "点击战技骰子选择一项战技"
        };
    }

    private void OnTechniqueTriggered(TacticType tactic) => PlayFeedback("triggered");

    private void PlayFeedback(string animationName)
    {
        const string feedbackScenePath = "res://style/legion/ui/tactic_feedback.tscn";
        if (!ResourceLoader.Exists(feedbackScenePath))
            return;

        Control feedback = GD.Load<PackedScene>(feedbackScenePath).Instantiate<Control>();
        feedback.SetAnchorsPreset(LayoutPreset.FullRect);
        feedback.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(feedback);
        AnimationPlayer? animation = feedback.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
        if (animation is null)
        {
            feedback.QueueFree();
            return;
        }

        animation.AnimationFinished += _ => feedback.QueueFree();
        animation.Play(animationName);
    }
}

[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Activate))]
internal static class LegionTacticsUiPatch
{
    private static bool Prepare() => !LegionTacticsDiagnosticMode.Disabled;

    private static void Postfix(NCombatUi __instance, CombatState state)
    {
        if (!IroncladStyleController.IsLegionOfSouls)
            return;

        Player? player = state.Players.FirstOrDefault();
        if (player is null)
            return;

        LegionTacticsUi? existing = __instance.GetNodeOrNull<LegionTacticsUi>("LegionTacticsUi");
        if (existing is not null)
        {
            existing.BeginCombat();
            return;
        }

        LegionTacticsUi ui = new(player) { Name = "LegionTacticsUi", ZIndex = 30 };
        __instance.AddChild(ui);
    }
}
