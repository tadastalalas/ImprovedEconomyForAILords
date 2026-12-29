using System;
using System.IO;
using System.Reflection;
using ImprovedEconomyForAILords.Data;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.ModuleManager;

namespace ImprovedEconomyForAILords.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in ImprovedEconomyForAILords.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "ImprovedEconomyForAILords.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract bool EnableThisModification();

    internal abstract bool EnablePlayerRevenue();

    internal abstract float PlayerRevenueMultiplier();

    internal abstract bool EnableAILordsTownsRevenue();

    internal abstract float DenarsRevenueMultiplierFromTown();

    internal abstract bool EnableAILordsCastlesRevenue();

    internal abstract float DenarsRevenueMultiplierFromCastle();

    internal abstract bool EnableAILordsVillagesRevenue();

    internal abstract float DenarsRevenueMultiplierFromVillage();

    internal abstract bool ConsiderLordsTradeSkill();

    internal abstract bool AllClanMembersGetRevenue();

    internal abstract float OtherSameClanMembersRevenueMultiplier();

    internal abstract bool ClansWithNoFiefsGetsAShareOfRevenue();

    internal abstract float Relation0RevenueMultiplier();

    internal abstract float Relation30RevenueMultiplier();

    internal abstract float Relation60RevenueMultiplier();

    internal abstract float Relation100RevenueMultiplier();

    internal abstract float FieflessClanLeaderRevenueMultiplier();

    internal abstract bool EnableArenaRevenue();

    internal abstract int ArenaBaseReward();

    internal abstract int ArenaLeaderboardCount();

    internal abstract bool EnableTownsDenarsIncrease();

    internal abstract bool EnableAILordsBuildingBoost();

    internal abstract float AILordsBuildingBoostMultiplier();

    internal abstract float AILordsInvestmentPercentage();

    internal abstract bool EnablePlayerRelevantLogging();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            IefailLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
