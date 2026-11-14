using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using ImprovedEconomyForAILords.Data;
using ImprovedEconomyForAILords.Diagnostics;

namespace ImprovedEconomyForAILords.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private const string McmAssemblyName = "MCMv5";

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static bool _useMcm;

    internal static bool EnableThisModification => _useMcm ? McmEnableThisModification() : _xml.MainSettings.EnableThisModification;

    internal static bool EnablePlayerRevenue => _useMcm ? McmEnablePlayerRevenue() : _xml.MainSettings.EnablePlayerRevenue;

    internal static float PlayerRevenueMultiplier => _useMcm ? McmPlayerRevenueMultiplier() : _xml.MainSettings.PlayerRevenueMultiplier;

    internal static bool EnableAILordsTownsRevenue => _useMcm ? McmEnableAILordsTownsRevenue() : _xml.MainSettings.EnableAILordsTownsRevenue;

    internal static float DenarsRevenueMultiplierFromTown => _useMcm ? McmDenarsRevenueMultiplierFromTown() : _xml.MainSettings.DenarsRevenueMultiplierFromTown;

    internal static bool EnableAILordsCastlesRevenue => _useMcm ? McmEnableAILordsCastlesRevenue() : _xml.MainSettings.EnableAILordsCastlesRevenue;

    internal static float DenarsRevenueMultiplierFromCastle => _useMcm ? McmDenarsRevenueMultiplierFromCastle() : _xml.MainSettings.DenarsRevenueMultiplierFromCastle;

    internal static bool EnableAILordsVillagesRevenue => _useMcm ? McmEnableAILordsVillagesRevenue() : _xml.MainSettings.EnableAILordsVillagesRevenue;

    internal static float DenarsRevenueMultiplierFromVillage => _useMcm ? McmDenarsRevenueMultiplierFromVillage() : _xml.MainSettings.DenarsRevenueMultiplierFromVillage;

    internal static bool ConsiderLordsTradeSkill => _useMcm ? McmConsiderLordsTradeSkill() : _xml.MainSettings.ConsiderLordsTradeSkill;

    internal static bool AllClanMembersGetRevenue => _useMcm ? McmAllClanMembersGetRevenue() : _xml.OtherClanMembersSettings.AllClanMembersGetRevenue;

    internal static float OtherSameClanMembersRevenueMultiplier => _useMcm ? McmOtherSameClanMembersRevenueMultiplier() : _xml.OtherClanMembersSettings.OtherSameClanMembersRevenueMultiplier;

    internal static bool ClansWithNoFiefsGetsAShareOfRevenue => _useMcm ? McmClansWithNoFiefsGetsAShareOfRevenue() : _xml.FieflessClansSettings.ClansWithNoFiefsGetsAShareOfRevenue;

    internal static float Relation0RevenueMultiplier => _useMcm ? McmRelation0RevenueMultiplier() : _xml.FieflessClansSettings.Relation0RevenueMultiplier;

    internal static float Relation30RevenueMultiplier => _useMcm ? McmRelation30RevenueMultiplier() : _xml.FieflessClansSettings.Relation30RevenueMultiplier;

    internal static float Relation60RevenueMultiplier => _useMcm ? McmRelation60RevenueMultiplier() : _xml.FieflessClansSettings.Relation60RevenueMultiplier;

    internal static float Relation100RevenueMultiplier => _useMcm ? McmRelation100RevenueMultiplier() : _xml.FieflessClansSettings.Relation100RevenueMultiplier;

    internal static float FieflessClanLeaderRevenueMultiplier => _useMcm ? McmFieflessClanLeaderRevenueMultiplier() : _xml.FieflessClansSettings.FieflessClanLeaderRevenueMultiplier;

    internal static bool EnableArenaRevenue => _useMcm ? McmEnableArenaRevenue() : _xml.ArenaRevenueSettings.EnableArenaRevenue;

    internal static int ArenaBaseReward => _useMcm ? McmArenaBaseReward() : _xml.ArenaRevenueSettings.ArenaBaseReward;

    internal static int ArenaLeaderboardCount => _useMcm ? McmArenaLeaderboardCount() : _xml.ArenaRevenueSettings.ArenaLeaderboardCount;

    internal static bool EnableTownsDenarsIncrease => _useMcm ? McmEnableTownsDenarsIncrease() : _xml.TownsSettings.EnableTownsDenarsIncrease;

    internal static bool EnableAILordsBuildingBoost => _useMcm ? McmEnableAILordsBuildingBoost() : _xml.BuildingBoostSettings.EnableAILordsBuildingBoost;

    internal static float AILordsBuildingBoostMultiplier => _useMcm ? McmAILordsBuildingBoostMultiplier() : _xml.BuildingBoostSettings.AILordsBuildingBoostMultiplier;

    internal static float AILordsInvestmentPercentage => _useMcm ? McmAILordsInvestmentPercentage() : _xml.BuildingBoostSettings.AILordsInvestmentPercentage;

    internal static bool EnablePlayerRelevantLogging => _useMcm ? McmEnablePlayerRelevantLogging() : _xml.PlayerLoggingSettings.EnablePlayerRelevantLogging;

    internal static bool LoggingEnabled => _useMcm ? McmLoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _useMcm = false;
        _xml = new ModConfiguration();

        if (IsMcmLoaded())
        {
            if (McmHasSettings())
            {
                _useMcm = true;
                return;
            }

            IefailLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static bool IsMcmLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            if (assemblies[i].GetName().Name == McmAssemblyName) return true;
        }

        return false;
    }

    // Every method that touches MCMSettings must be NoInlining and may only be called when MCM is loaded.
    // Otherwise the game tries to load MCM's classes and crashes when MCM is not installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmHasSettings() => MCMSettings.Instance != null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableThisModification() => MCMSettings.Instance?.EnableThisModification ?? ModConfiguration.EnableThisModificationDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnablePlayerRevenue() => MCMSettings.Instance?.EnablePlayerRevenue ?? ModConfiguration.EnablePlayerRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmPlayerRevenueMultiplier() => MCMSettings.Instance?.PlayerRevenueMultiplier ?? ModConfiguration.PlayerRevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableAILordsTownsRevenue() => MCMSettings.Instance?.EnableAILordsTownsRevenue ?? ModConfiguration.EnableAILordsTownsRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmDenarsRevenueMultiplierFromTown() => MCMSettings.Instance?.DenarsRevenueMultiplierFromTown ?? ModConfiguration.DenarsRevenueMultiplierFromTownDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableAILordsCastlesRevenue() => MCMSettings.Instance?.EnableAILordsCastlesRevenue ?? ModConfiguration.EnableAILordsCastlesRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmDenarsRevenueMultiplierFromCastle() => MCMSettings.Instance?.DenarsRevenueMultiplierFromCastle ?? ModConfiguration.DenarsRevenueMultiplierFromCastleDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableAILordsVillagesRevenue() => MCMSettings.Instance?.EnableAILordsVillagesRevenue ?? ModConfiguration.EnableAILordsVillagesRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmDenarsRevenueMultiplierFromVillage() => MCMSettings.Instance?.DenarsRevenueMultiplierFromVillage ?? ModConfiguration.DenarsRevenueMultiplierFromVillageDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmConsiderLordsTradeSkill() => MCMSettings.Instance?.ConsiderLordsTradeSkill ?? ModConfiguration.ConsiderLordsTradeSkillDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAllClanMembersGetRevenue() => MCMSettings.Instance?.AllClanMembersGetRevenue ?? ModConfiguration.AllClanMembersGetRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmOtherSameClanMembersRevenueMultiplier() => MCMSettings.Instance?.OtherSameClanMembersRevenueMultiplier ?? ModConfiguration.OtherSameClanMembersRevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmClansWithNoFiefsGetsAShareOfRevenue() => MCMSettings.Instance?.ClansWithNoFiefsGetsAShareOfRevenue ?? ModConfiguration.ClansWithNoFiefsGetsAShareOfRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmRelation0RevenueMultiplier() => MCMSettings.Instance?.Relation0RevenueMultiplier ?? ModConfiguration.Relation0RevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmRelation30RevenueMultiplier() => MCMSettings.Instance?.Relation30RevenueMultiplier ?? ModConfiguration.Relation30RevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmRelation60RevenueMultiplier() => MCMSettings.Instance?.Relation60RevenueMultiplier ?? ModConfiguration.Relation60RevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmRelation100RevenueMultiplier() => MCMSettings.Instance?.Relation100RevenueMultiplier ?? ModConfiguration.Relation100RevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmFieflessClanLeaderRevenueMultiplier() => MCMSettings.Instance?.FieflessClanLeaderRevenueMultiplier ?? ModConfiguration.FieflessClanLeaderRevenueMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableArenaRevenue() => MCMSettings.Instance?.EnableArenaRevenue ?? ModConfiguration.EnableArenaRevenueDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmArenaBaseReward() => MCMSettings.Instance?.ArenaBaseReward ?? ModConfiguration.ArenaBaseRewardDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmArenaLeaderboardCount() => MCMSettings.Instance?.ArenaLeaderboardCount ?? ModConfiguration.ArenaLeaderboardCountDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableTownsDenarsIncrease() => MCMSettings.Instance?.EnableTownsDenarsIncrease ?? ModConfiguration.EnableTownsDenarsIncreaseDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableAILordsBuildingBoost() => MCMSettings.Instance?.EnableAILordsBuildingBoost ?? ModConfiguration.EnableAILordsBuildingBoostDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAILordsBuildingBoostMultiplier() => MCMSettings.Instance?.AILordsBuildingBoostMultiplier ?? ModConfiguration.AILordsBuildingBoostMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAILordsInvestmentPercentage() => MCMSettings.Instance?.AILordsInvestmentPercentage ?? ModConfiguration.AILordsInvestmentPercentageDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnablePlayerRelevantLogging() => MCMSettings.Instance?.EnablePlayerRelevantLogging ?? ModConfiguration.EnablePlayerRelevantLoggingDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            IefailLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                IefailLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            IefailLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            IefailLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            IefailLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}