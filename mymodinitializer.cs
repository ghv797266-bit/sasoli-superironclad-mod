using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using sasoli_superironclad_mod.cards;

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
        ModHelper.AddModelToPool<IroncladCardPool, Flurry>();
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
        ModHelper.AddModelToPool<IroncladCardPool, ForMyUse>();
        ModHelper.AddModelToPool<IroncladCardPool, Bloodbath>();
        ModHelper.AddModelToPool<IroncladCardPool, CrimsonCloak>();
        ModHelper.AddModelToPool<IroncladCardPool, NeckboundExecution>();
        ModHelper.AddModelToPool<IroncladCardPool, BloodStorm>();
        ModHelper.AddModelToPool<IroncladCardPool, HeartSeizure>();
        ModHelper.AddModelToPool<IroncladCardPool, EndlessBloodSea>();
        ModHelper.AddModelToPool<IroncladCardPool, FleshIsWeak>();
        ModHelper.AddModelToPool<IroncladCardPool, Bloodhound>();
        ModHelper.AddModelToPool<IroncladCardPool, StyleBreakthrough>();
        ModHelper.AddModelToPool<IroncladCardPool, StyleFeelNoPain>();
        ModHelper.AddModelToPool<IroncladCardPool, ActionsLikeTide>();

        // Apply the starting-deck change after pool registrations.
        new Harmony("sasoli.superironclad").PatchAll(Assembly.GetExecutingAssembly());

        Log.Info("Sasoli Super Ironclad mod initialized.");
    }
}

// Filter Ironclad's card pool at query time so style changes apply immediately.
[HarmonyPatch]
internal static class IroncladStyleCardPoolPatch
{
    private static readonly HashSet<string> GenericCardTypes = new()
    {
        // Common
        "Break", "PommelStrike", "ShrugItOff", "Taunt", "Tremble", "Thunderclap",
        "Armaments", "TwinStrike", "Anger", "PerfectedStrike", "Cinder",
        // Uncommon
        "Adrenaline", "BattleTrance", "Cruelty", "BurningPact", "Colossus",
        "Feral", "AshenStrike", "ForgottenRitual", "SecondWind", "Juggling", "EvilEye", "Rage",
        "Burn", "FlameBarrier", "Uproar", "Whirlwind", "InfernalBlade", "Unrelenting", "Dismantle",
        "Rampage",
        // Rare
        "Offering", "DarkEmbrace", "Fuel", "Reap", "FiendFire", "Maul", "PactsEnd",
        "Hellraiser", "FightMe", "SpiritOfAsh", "OneTwoPunch", "Conflagration", "FeedingFrenzy",
        "DemonForm", "Dominate"
    };

    private static readonly HashSet<string> BloodStyleVanillaCardTypes = new()
    {
        // These four original cards are listed as transferred cards in the blood style package.
        "BloodWall", "Bloodletting", "Brand", "TearAsunder"
    };

    private static MethodBase TargetMethod() =>
        AccessTools.Method(typeof(CardPoolModel), nameof(CardPoolModel.GetUnlockedCards));

    private static void Postfix(CardPoolModel __instance, ref IEnumerable<CardModel> __result)
    {
        if (IroncladCardLibraryRefreshScope.IsRefreshing)
            return;

        if (__instance is not IroncladCardPool)
            return;

        if (!IroncladStyleController.IsBloodWarrior)
        {
            __result = __result.Where(card => card.GetType().Assembly != typeof(MyModInitializer).Assembly);
            return;
        }

        __result = __result.Where(card =>
        {
            if (card.GetType().Assembly == typeof(MyModInitializer).Assembly)
                return card is not CrimsonCloak;

            string cardType = card.GetType().Name;
            return GenericCardTypes.Contains(cardType) || BloodStyleVanillaCardTypes.Contains(cardType);
        });
    }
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

internal static class IroncladCardLibraryRefreshScope
{
    [ThreadStatic]
    internal static bool IsRefreshing;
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
        if (!IroncladStyleController.IsBloodWarrior)
            return;

        __result[ModelDb.Card<BloodAttack>().Id] = ModelDb.Card<SwirlBloodAttack>();
    }
}

[HarmonyPatch(typeof(Ironclad), nameof(Ironclad.StartingDeck), MethodType.Getter)]
internal static class IroncladStartingDeckPatch
{
    private static void Postfix(ref IEnumerable<CardModel> __result)
    {
        if (!IroncladStyleController.IsBloodWarrior)
            return;

        // Keep the five Strikes and four Defends; remove Bash and add the two custom cards.
        __result = __result
            .Where(card => card is not Bash)
            .Append(ModelDb.Card<Healing>())
            .Append(ModelDb.Card<BloodAttack>());
    }
}
