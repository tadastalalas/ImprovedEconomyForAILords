using System;
using System.IO;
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
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    internal static bool EnableThisModification => _mcm != null ? _mcm.EnableThisModification() : _xml.MainSettings.EnableThisModification;

    internal static bool EnablePlayerRevenue => _mcm != null ? _mcm.EnablePlayerRevenue() : _xml.MainSettings.EnablePlayerRevenue;

    internal static float PlayerRevenueMultiplier => _mcm != null ? _mcm.PlayerRevenueMultiplier() : _xml.MainSettings.PlayerRevenueMultiplier;

    internal static bool EnableAILordsTownsRevenue => _mcm != null ? _mcm.EnableAILordsTownsRevenue() : _xml.MainSettings.EnableAILordsTownsRevenue;

    internal static float DenarsRevenueMultiplierFromTown => _mcm != null ? _mcm.DenarsRevenueMultiplierFromTown() : _xml.MainSettings.DenarsRevenueMultiplierFromTown;

    internal static bool EnableAILordsCastlesRevenue => _mcm != null ? _mcm.EnableAILordsCastlesRevenue() : _xml.MainSettings.EnableAILordsCastlesRevenue;

    internal static float DenarsRevenueMultiplierFromCastle => _mcm != null ? _mcm.DenarsRevenueMultiplierFromCastle() : _xml.MainSettings.DenarsRevenueMultiplierFromCastle;

    internal static bool EnableAILordsVillagesRevenue => _mcm != null ? _mcm.EnableAILordsVillagesRevenue() : _xml.MainSettings.EnableAILordsVillagesRevenue;

    internal static float DenarsRevenueMultiplierFromVillage => _mcm != null ? _mcm.DenarsRevenueMultiplierFromVillage() : _xml.MainSettings.DenarsRevenueMultiplierFromVillage;

    internal static bool ConsiderLordsTradeSkill => _mcm != null ? _mcm.ConsiderLordsTradeSkill() : _xml.MainSettings.ConsiderLordsTradeSkill;

    internal static bool AllClanMembersGetRevenue => _mcm != null ? _mcm.AllClanMembersGetRevenue() : _xml.OtherClanMembersSettings.AllClanMembersGetRevenue;

    internal static float OtherSameClanMembersRevenueMultiplier => _mcm != null ? _mcm.OtherSameClanMembersRevenueMultiplier() : _xml.OtherClanMembersSettings.OtherSameClanMembersRevenueMultiplier;

    internal static bool ClansWithNoFiefsGetsAShareOfRevenue => _mcm != null ? _mcm.ClansWithNoFiefsGetsAShareOfRevenue() : _xml.FieflessClansSettings.ClansWithNoFiefsGetsAShareOfRevenue;

    internal static float Relation0RevenueMultiplier => _mcm != null ? _mcm.Relation0RevenueMultiplier() : _xml.FieflessClansSettings.Relation0RevenueMultiplier;

    internal static float Relation30RevenueMultiplier => _mcm != null ? _mcm.Relation30RevenueMultiplier() : _xml.FieflessClansSettings.Relation30RevenueMultiplier;

    internal static float Relation60RevenueMultiplier => _mcm != null ? _mcm.Relation60RevenueMultiplier() : _xml.FieflessClansSettings.Relation60RevenueMultiplier;

    internal static float Relation100RevenueMultiplier => _mcm != null ? _mcm.Relation100RevenueMultiplier() : _xml.FieflessClansSettings.Relation100RevenueMultiplier;

    internal static float FieflessClanLeaderRevenueMultiplier => _mcm != null ? _mcm.FieflessClanLeaderRevenueMultiplier() : _xml.FieflessClansSettings.FieflessClanLeaderRevenueMultiplier;

    internal static bool EnableArenaRevenue => _mcm != null ? _mcm.EnableArenaRevenue() : _xml.ArenaRevenueSettings.EnableArenaRevenue;

    internal static int ArenaBaseReward => _mcm != null ? _mcm.ArenaBaseReward() : _xml.ArenaRevenueSettings.ArenaBaseReward;

    internal static int ArenaLeaderboardCount => _mcm != null ? _mcm.ArenaLeaderboardCount() : _xml.ArenaRevenueSettings.ArenaLeaderboardCount;

    internal static bool EnableTownsDenarsIncrease => _mcm != null ? _mcm.EnableTownsDenarsIncrease() : _xml.TownsSettings.EnableTownsDenarsIncrease;

    internal static bool EnableAILordsBuildingBoost => _mcm != null ? _mcm.EnableAILordsBuildingBoost() : _xml.BuildingBoostSettings.EnableAILordsBuildingBoost;

    internal static float AILordsBuildingBoostMultiplier => _mcm != null ? _mcm.AILordsBuildingBoostMultiplier() : _xml.BuildingBoostSettings.AILordsBuildingBoostMultiplier;

    internal static float AILordsInvestmentPercentage => _mcm != null ? _mcm.AILordsInvestmentPercentage() : _xml.BuildingBoostSettings.AILordsInvestmentPercentage;

    internal static bool EnablePlayerRelevantLogging => _mcm != null ? _mcm.EnablePlayerRelevantLogging() : _xml.PlayerLoggingSettings.EnablePlayerRelevantLogging;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            IefailLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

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