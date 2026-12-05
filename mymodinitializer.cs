using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using sasoli_superironclad_mod.cards;
using Legion = sasoli_superironclad_mod.legion;
using LegionCards = sasoli_superironclad_mod.legion.cards;

namespace sasoli_superironclad_mod;

[ModInitializer(nameof(Initialize))]
public static class MyModInitializer
{
    public static void Initialize()
    {
        // Register mod C# scripts with Godot before scenes reference them.
        Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(Assembly.GetExecutingAssembly());

        // Register the blood style cards and starter cards in Ironclad's card pool.
        ModHelper.AddModelToPool<IroncladCardPool, Healing>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodAttack>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodRain>();
        ModHelper.AddModelToPool<IroncladCardPool, SwirlBloodAttack>();
        ModHelper.AddModelToPool<IroncladCardPool, KillingAttainment>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodyGale>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodBite>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodMist>();
        ModHelper.AddModelToPool<IroncladCardPool, ArteryBlock>();
        ModHelper.AddModelToPool<IroncladCardPool, WidenWound>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodInfection>();
        ModHelper.AddModelToPool<IroncladCardPool, Hatred>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodRite>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodRiver>();
        ModHelper.AddModelToPool<IroncladCardPool, CutVein>();
        ModHelper.AddModelToPool<IroncladCardPool, Bloodfall>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodForBlood>();
        ModHelper.AddModelToPool<IroncladCardPool, SellBloodBag>();
        ModHelper.AddModelToPool<IroncladCardPool, Desperate>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodDebt>();
        ModHelper.AddModelToPool<IroncladCardPool, BarbedBlade>();
        ModHelper.AddModelToPool<IroncladCardPool, Tear>();
        ModHelper.AddModelToPool<IroncladCardPool, CrimsonTide>();
        ModHelper.AddModelToPool<IroncladCardPool, Bloodbath>();
        ModHelper.AddModelToPool<IroncladCardPool, CrimsonCloak>();
        ModHelper.AddModelToPool<IroncladCardPool, NeckboundExecution>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodStorm>();
        ModHelper.AddModelToPool<IroncladCardPool, HeartSeizure>();
        ModHelper.AddModelToPool<IroncladCardPool, EndlessBloodSea>();
        ModHelper.AddModelToPool<IroncladCardPool, FleshIsWeak>();
        ModHelper.AddModelToPool<IroncladCardPool, Bloodhound>();
        ModHelper.AddModelToPool<IroncladCardPool, DeathHarvest>();
        ModHelper.AddModelToPool<IroncladCardPool, StyleBreakthrough>();
        ModHelper.AddModelToPool<IroncladCardPool, StyleFeelNoPain>();
        ModHelper.AddModelToPool<IroncladCardPool, ActionsLikeTide>();

        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.PainStrike>();
        // Legion-exclusive pack: independent variants keep Original style unchanged.
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionBodySlam>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionIronWave>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionHeadbutt>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.CloseQuarters>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.FormRanks>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.BrokenHalberd>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.ScorchingMemories>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.ConsiderCountermeasures>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionBully>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionUppercut>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionPillage>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionBludgeon>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.InsulateFlames>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionTaunt>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.Awe>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.SeizeInitiative>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.NeverForgotten>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.EagerForBattle>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.Discipline>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.Execution>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.MilitaryCareer>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.StreetHabits>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LastStand>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.WarDrums>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.PunitiveStrike>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.SoulCleave>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionImpervious>();
        ModHelper.AddModelToPool<IroncladCardPool, LegionCards.LegionBarricade>();
        if (!Legion.LegionTacticsDiagnosticMode.Disabled)
        {
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.StrategyAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.PrecisionAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.FrenzyAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.DistractingAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.AllOutAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.DisarmingAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.StunningAttack>();
            ModHelper.AddModelToPool<ColorlessCardPool, LegionCards.Counterattack>();
        }
        ModHelper.AddModelToPool<IroncladRelicPool, Legion.OldMedal>();
        ModHelper.AddModelToPool<IroncladRelicPool, Legion.GloryMedal>();

        // Apply the starting-deck change after pool registrations.
        new Harmony("sasoli.superironclad").PatchAll(Assembly.GetExecutingAssembly());

        Log.Info("Sasoli Super Ironclad mod initialized.");
    }
}

// Filter Ironclad's card pool at query time so style changes apply immediately.
[HarmonyPatch]
internal static class IroncladStyleCardPoolPatch
{
    private static bool _libraryRosterReported;
    private static readonly HashSet<string> GenericCardTypes = new()
    {
        // Common
        "Havoc", "PommelStrike", "ShrugItOff", "Taunt", "Tremble", "Thunderclap",
        "Armaments", "TwinStrike", "Anger", "PerfectedStrike", "Cinder",
        // Uncommon
        "BattleTrance", "Cruelty", "BurningPact", "Colossus",
        "Vicious", "AshenStrike", "ForgottenRitual", "SecondWind", "Juggling", "EvilEye", "Rage",
        "Inflame", "FlameBarrier", "HowlFromBeyond", "Whirlwind", "InfernalBlade", "Unrelenting", "Dismantle",
        "Rampage",
        // Rare
        "Offering", "DarkEmbrace", "Stoke", "Cascade", "FiendFire", "Thrash", "PactsEnd",
        "Hellraiser", "Aggression", "Pyre", "OneTwoPunch", "Conflagration", "Feed",
        "DemonForm", "Dominate"
    };

    // These three are the shared-pool versions used by every non-original style.
    private static readonly HashSet<string> GenericModCardTypes = new()
    {
        nameof(StyleBreakthrough), nameof(StyleFeelNoPain), nameof(ActionsLikeTide)
    };

    private static MethodBase TargetMethod() =>
        AccessTools.Method(typeof(CardPoolModel), nameof(CardPoolModel.GetUnlockedCards));

    private static void Postfix(CardPoolModel __instance, ref IEnumerable<CardModel> __result)
    {
        if (__instance is ColorlessCardPool)
        {
            __result = __result.Where(card => card is not LegionCards.TacticCard);
            return;
        }

        if (IroncladCardLibraryRefreshScope.IsRefreshing)
        {
            if (__instance is IroncladCardPool && !_libraryRosterReported)
            {
                CardModel[] cards = __result.ToArray();
                __result = cards;
                _libraryRosterReported = true;
                string roster = string.Join(",", cards.Select(card => card.GetType().Name).OrderBy(name => name));
                int bloodCount = cards.Count(card => IsAllowedInStyle(
                    card, IroncladStyleController.Style.BloodWarrior, includeAncientCards: true));
                int legionCount = cards.Count(card => IsAllowedInStyle(
                    card, IroncladStyleController.Style.LegionOfSouls, includeAncientCards: true));
                string bloodRoster = string.Join(",", cards
                    .Where(card => IsAllowedInStyle(card, IroncladStyleController.Style.BloodWarrior, includeAncientCards: true))
                    .Select(card => $"{card.GetType().Name}[{card.GetType().Namespace};mod={card.GetType().Assembly == typeof(MyModInitializer).Assembly}]")
                    .OrderBy(name => name));
                GD.Print($"[Card library roster] unlocked={cards.Length}, blood={bloodCount}, legion={legionCount}; " +
                         $"cards={roster}; bloodCards={bloodRoster}");
            }
            return;
        }

        if (__instance is not IroncladCardPool)
            return;

        if (IroncladStyleController.CurrentStyle == IroncladStyleController.Style.Original)
        {
            __result = __result.Where(card => IsAllowedInStyle(card, IroncladStyleController.Style.Original));
            return;
        }

        __result = __result.Where(card => IsAllowedInStyle(card, IroncladStyleController.CurrentStyle));
    }

    internal static bool IsAllowedInStyle(
        CardModel card,
        IroncladStyleController.Style style,
        bool includeAncientCards = false)
    {
        string? cardNamespace = card.GetType().Namespace;
        bool isModCard = card.GetType().Assembly == typeof(MyModInitializer).Assembly;

        if (style == IroncladStyleController.Style.Original)
            return !isModCard;

        if (style == IroncladStyleController.Style.LegionOfSouls)
            return (isModCard && (cardNamespace?.StartsWith("sasoli_superironclad_mod.legion.cards") == true ||
                                  GenericModCardTypes.Contains(card.GetType().Name)) ||
                   (!isModCard && GenericCardTypes.Contains(card.GetType().Name)));

        if (isModCard)
            return (cardNamespace is null || cardNamespace == "sasoli_superironclad_mod.cards") &&
                   card is not CrimsonCloak &&
                   card is not Healing &&
                   card is not BloodAttack &&
                   (includeAncientCards || card is not SwirlBloodAttack);

        string cardType = card.GetType().Name;
        return GenericCardTypes.Contains(cardType);
    }

    internal static bool IsVisibleInStyleLibrary(CardModel card, IroncladStyleController.Style style) =>
        (style == IroncladStyleController.Style.BloodWarrior &&
         card is CrimsonCloak or Healing or BloodAttack) ||
        IsAllowedInStyle(card, style, includeAncientCards: true);
}

[HarmonyPatch(typeof(NCardLibraryGrid), nameof(NCardLibraryGrid.RefreshVisibility))]
internal static class IroncladCardLibraryRefreshPatch
{
    [HarmonyPrefix]
    private static void Prefix(out bool __state)
    {
        __state = IroncladCardLibraryRefreshScope.IsRefreshing;
        IroncladCardLibraryRefreshScope.IsRefreshing = true;
    }

    [HarmonyFinalizer]
    private static Exception Finalizer(Exception __exception, bool __state)
    {
        IroncladCardLibraryRefreshScope.IsRefreshing = __state;
        return __exception;
    }
}

[HarmonyPatch(typeof(NCardLibrary), nameof(NCardLibrary.Initialize))]
internal static class IroncladCardLibraryInitializePatch
{
    [HarmonyPrefix]
    private static void Prefix(out bool __state)
    {
        __state = IroncladCardLibraryRefreshScope.IsRefreshing;
        IroncladCardLibraryRefreshScope.IsRefreshing = true;
    }

    [HarmonyFinalizer]
    private static Exception Finalizer(Exception __exception, bool __state)
    {
        IroncladCardLibraryRefreshScope.IsRefreshing = __state;
        return __exception;
    }
}

internal static class IroncladCardLibraryRefreshScope
{
    [ThreadStatic]
    internal static bool IsRefreshing;
}

internal static class IroncladCardLibraryStyleFilter
{
    private static IroncladStyleController.Style _style;

    internal static IroncladStyleController.Style Style
    {
        get => _style;
        set => _style = value;
    }

    internal static void AddStyleSelector(NCardLibrary __instance)
    {
        // The earlier CanvasLayer overlay remained visible after the library closed.
        // Remove it and keep the selector in the library's own visibility tree.
        __instance.GetNodeOrNull<CanvasLayer>("IroncladStylePoolSelectorLayer")?.QueueFree();
        OptionButton? selector = __instance.GetNodeOrNull<OptionButton>("IroncladStylePoolSelector");
        if (selector is null)
        {
            selector = new OptionButton
            {
                Name = "IroncladStylePoolSelector",
                CustomMinimumSize = new Vector2(280, 46),
                AnchorLeft = 0,
                AnchorTop = 0,
                AnchorRight = 0,
                AnchorBottom = 0,
                OffsetLeft = 420,
                OffsetTop = 12,
                OffsetRight = 700,
                OffsetBottom = 58,
                ZIndex = 50
            };
            selector.AddItem("原版卡池", (int)IroncladStyleController.Style.Original);
            selector.AddItem("鲜血武士卡池", (int)IroncladStyleController.Style.BloodWarrior);
            selector.AddItem("军团孤魂卡池", (int)IroncladStyleController.Style.LegionOfSouls);
            selector.ItemSelected += index =>
            {
                Style = (IroncladStyleController.Style)index;
                AccessTools.Method(typeof(NCardLibrary), "UpdateFilter")?.Invoke(__instance, [true]);
            };
            __instance.AddChild(selector);
        }

        selector.Select((int)Style);
        selector.Visible = true;
    }

    [HarmonyPatch]
    private static class FilterGridCardsByStylePatch
    {
        private static IEnumerable<MethodBase> TargetMethods() =>
            AccessTools.GetDeclaredMethods(typeof(NCardLibraryGrid))
                .Where(method => method.Name == nameof(NCardLibraryGrid.FilterCards));

        private static void Prefix(ref Func<CardModel, bool> __0)
        {
            Func<CardModel, bool> existingFilter = __0;
            __0 = card => existingFilter(card) &&
                          (card.Pool is not IroncladCardPool ||
                           IroncladStyleCardPoolPatch.IsVisibleInStyleLibrary(card, Style));
        }
    }
}

[HarmonyPatch(typeof(NCardLibrary), nameof(NCardLibrary.Initialize))]
internal static class IroncladCardLibraryStyleSelectorPatch
{
    [HarmonyPostfix]
    private static void Postfix(NCardLibrary __instance) =>
        IroncladCardLibraryStyleFilter.AddStyleSelector(__instance);
}

// Extend Archaic Tooth's native transformation map with:
// BloodAttack -> SwirlBloodAttack. The vanilla Bash -> Break entry remains intact.
[HarmonyPatch]
internal static class ArchaicToothTranscendenceMapPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.PropertyGetter(typeof(ArchaicTooth), "TranscendenceUpgrades");

    private static void Postfix(ref Dictionary<ModelId, CardModel> __result)
    {
        if (IroncladStyleController.IsBloodWarrior)
            __result[ModelDb.Card<BloodAttack>().Id] = ModelDb.Card<SwirlBloodAttack>();

        if (IroncladStyleController.IsLegionOfSouls)
            __result[ModelDb.Card<LegionCards.PainStrike>().Id] = ModelDb.Card<Break>();
    }
}

// In Blood Warrior style, replace Corruption in the native Ancient card
// choices with Death Harvest. Keep the ordinary shared-card pool unchanged.
[HarmonyPatch]
internal static class BloodStyleTranscendenceCardsPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.PropertyGetter(typeof(ArchaicTooth), nameof(ArchaicTooth.TranscendenceCards));

    private static void Postfix(ref List<CardModel> __result)
    {
        if (IroncladStyleController.IsLegionOfSouls)
        {
            __result = __result.Where(card => card is not Corruption).ToList();
            if (!__result.Any(card => card is LegionCards.LegionBarricade))
                __result.Add(ModelDb.Card<LegionCards.LegionBarricade>());
            return;
        }
        if (!IroncladStyleController.IsBloodWarrior)
            return;

        __result = __result
            .Where(card => card is not Corruption)
            .ToList();

        if (!__result.Any(card => card is DeathHarvest))
            __result.Add(ModelDb.Card<DeathHarvest>());
    }
}

[HarmonyPatch(typeof(TouchOfOrobas), "GetUpgradedStarterRelic")]
internal static class LegionStarterRelicUpgradePatch
{
    private static void Postfix(RelicModel __0, ref RelicModel __result)
    {
        if (IroncladStyleController.IsLegionOfSouls && __0 is Legion.OldMedal)
            __result = ModelDb.Relic<Legion.GloryMedal>();
    }
}

[HarmonyPatch(typeof(Ironclad), nameof(Ironclad.StartingDeck), MethodType.Getter)]
internal static class IroncladStartingDeckPatch
{
    private static void Postfix(ref IEnumerable<CardModel> __result)
    {
        if (IroncladStyleController.IsLegionOfSouls)
        {
            __result = __result
                .Where(card => card is not Bash)
                .Append(ModelDb.Card<LegionCards.PainStrike>());
            return;
        }

        if (!IroncladStyleController.IsBloodWarrior)
            return;

        // Keep the five Strikes and four Defends; remove Bash and add the two custom cards.
        __result = __result
            .Where(card => card is not Bash)
            .Append(ModelDb.Card<Healing>())
            .Append(ModelDb.Card<BloodAttack>());
    }
}

[HarmonyPatch(typeof(Ironclad), nameof(Ironclad.StartingRelics), MethodType.Getter)]
internal static class IroncladStartingRelicPatch
{
    private static void Postfix(ref IReadOnlyList<RelicModel> __result)
    {
        if (!IroncladStyleController.IsLegionOfSouls)
            return;

        __result = __result
            .Where(relic => relic is not BurningBlood)
            .Append(ModelDb.Relic<Legion.OldMedal>())
            .ToArray();
    }
}
