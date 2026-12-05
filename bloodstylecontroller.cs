using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Runs;

namespace sasoli_superironclad_mod;

internal static class IroncladStyleController
{
    private const string SelectorName = "IroncladStyleSelector";

    public enum Style
    {
        Original,
        BloodWarrior,
        LegionOfSouls
    }

    public static Style CurrentStyle { get; private set; } = Style.BloodWarrior;
    public static bool IsBloodWarrior => CurrentStyle == Style.BloodWarrior;
    public static bool IsLegionOfSouls => CurrentStyle == Style.LegionOfSouls;

    public static void SelectStyle(Style style) => CurrentStyle = style;

    public static void CreateSelector(NCharacterSelectScreen screen)
    {
        VBoxContainer info = screen.GetNode<VBoxContainer>("InfoPanel/VBoxContainer");
        if (info.GetNodeOrNull<Control>(SelectorName) is not null)
            return;

        HBoxContainer selector = new HBoxContainer
        {
            Name = SelectorName,
            CustomMinimumSize = new Vector2(0, 34),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Visible = false
        };
        selector.AddThemeConstantOverride("separation", 6);

        TextureButton previous = CreateArrowButton("res://images/atlases/ui_atlas.sprites/settings_tiny_left_arrow.tres", "上一个战斗风格");
        TextureButton next = CreateArrowButton("res://images/atlases/ui_atlas.sprites/settings_tiny_right_arrow.tres", "下一个战斗风格");
        Label styleName = new Label
        {
            Name = "StyleName",
            CustomMinimumSize = new Vector2(250, 34),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        previous.Pressed += () => CycleStyle(screen, -1);
        next.Pressed += () => CycleStyle(screen, 1);
        selector.AddChild(previous);
        selector.AddChild(styleName);
        selector.AddChild(next);

        info.AddChild(selector);
        info.MoveChild(selector, 3);
        RefreshButtons(selector);
    }

    public static void UpdateSelector(NCharacterSelectScreen screen, CharacterModel character)
    {
        HBoxContainer? selector = screen.GetNodeOrNull<HBoxContainer>(
            "InfoPanel/VBoxContainer/" + SelectorName);
        if (selector is null)
            return;

        selector.Visible = character is Ironclad && !screen.Lobby.NetService.Type.IsMultiplayer();
        RefreshButtons(selector);
        if (character is Ironclad ironclad)
            RefreshDescription(screen, ironclad);
    }

    private static TextureButton CreateArrowButton(string texturePath, string tooltip)
    {
        Texture2D texture = GD.Load<Texture2D>(texturePath);
        TextureButton button = new TextureButton
        {
            TextureNormal = texture,
            TextureHover = texture,
            TexturePressed = texture,
            IgnoreTextureSize = true,
            StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(32, 32),
            FocusMode = Control.FocusModeEnum.All,
            TooltipText = tooltip
        };
        return button;
    }

    private static void CycleStyle(NCharacterSelectScreen screen, int direction)
    {
        int nextStyle = ((int)CurrentStyle + direction + 3) % 3;
        SelectStyle((Style)nextStyle);
        if (screen.GetNodeOrNull<Label>("InfoPanel/VBoxContainer/" + SelectorName + "/StyleName") is Label styleName)
            styleName.Text = GetStyleLabel();

        NCharacterSelectButton? selected = screen.GetNode<Control>("CharSelectButtons/ButtonContainer")
            .GetChildren()
            .OfType<NCharacterSelectButton>()
            .FirstOrDefault(button => button.IsSelected && button.Character is Ironclad);
        if (selected is not null)
        {
            // Reuse the game's character detail refresh so the starter relic
            // display updates when the selected style changes.
            AccessTools.Method(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))
                ?.Invoke(screen, [selected]);
            if (selected.Character is Ironclad ironclad)
                RefreshDescription(screen, ironclad);
        }
    }

    private static void RefreshDescription(NCharacterSelectScreen screen, Ironclad character)
    {
        RichTextLabel description = screen.GetNode<RichTextLabel>("InfoPanel/VBoxContainer/DescriptionLabel");
        description.Text = CurrentStyle switch
        {
            Style.BloodWarrior => "该风格侧重于进攻和局外恢复，善于以伤换命，可一旦战线拖长就会开始乏力。",
            Style.LegionOfSouls => "该战斗风格以稳扎稳打著称，善于利用自己的战斗经验来对抗敌人，只是拒绝瓦库带来的力量让他容易陷入僵局。",
            _ => new LocString("characters", character.CharacterSelectDesc).GetFormattedText()
        };
    }

    private static void RefreshButtons(HBoxContainer selector)
    {
        if (selector.GetChildCount() != 3)
            return;

        selector.GetNode<Label>("StyleName").Text = GetStyleLabel();
    }

    private static string GetStyleLabel() => CurrentStyle switch
    {
        Style.BloodWarrior => "战斗风格：鲜血武士",
        Style.LegionOfSouls => "战斗风格：军团孤魂",
        _ => "战斗风格：原版"
    };
}

[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen._Ready))]
internal static class IroncladStyleSelectorReadyPatch
{
    private static void Postfix(NCharacterSelectScreen __instance)
    {
        IroncladStyleController.CreateSelector(__instance);
    }
}

[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
internal static class IroncladStyleSelectorCharacterPatch
{
    private static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        IroncladStyleController.UpdateSelector(__instance, charSelectButton.Character);
    }
}

[HarmonyPatch(typeof(RunManager), nameof(RunManager.Launch))]
internal static class IroncladStyleRunRestorePatch
{
    private static void Postfix(RunState __result)
    {
        Player? ironclad = __result.Players.FirstOrDefault(player => player.Character is Ironclad);
        if (ironclad is null)
            return;

        if (ironclad.Relics.Any(relic => relic is sasoli_superironclad_mod.legion.OldMedal or sasoli_superironclad_mod.legion.GloryMedal))
            IroncladStyleController.SelectStyle(IroncladStyleController.Style.LegionOfSouls);
        else if (ironclad.Deck.Cards.Any(card => card.GetType().Assembly == typeof(MyModInitializer).Assembly))
            IroncladStyleController.SelectStyle(IroncladStyleController.Style.BloodWarrior);
        else if (ironclad.Deck.Cards.Any(card => card is Bash))
            IroncladStyleController.SelectStyle(IroncladStyleController.Style.Original);
    }
}
