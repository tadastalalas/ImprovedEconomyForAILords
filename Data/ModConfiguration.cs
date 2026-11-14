using System;

namespace ImprovedEconomyForAILords.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    #region Main settings
    public const bool EnableThisModificationDefault = true;
    public const bool EnablePlayerRevenueDefault = true;
    public const float PlayerRevenueMultiplierDefault = 0.30f;
    public const float PlayerRevenueMultiplierMin = 0.1f;
    public const float PlayerRevenueMultiplierMax = 1.0f;
    public const bool EnableAILordsTownsRevenueDefault = true;
    public const float DenarsRevenueMultiplierFromTownDefault = 1.00f;
    public const float DenarsRevenueMultiplierFromTownMin = 0f;
    public const float DenarsRevenueMultiplierFromTownMax = 10.0f;
    public const bool EnableAILordsCastlesRevenueDefault = true;
    public const float DenarsRevenueMultiplierFromCastleDefault = 1.00f;
    public const float DenarsRevenueMultiplierFromCastleMin = 0f;
    public const float DenarsRevenueMultiplierFromCastleMax = 10.0f;
    public const bool EnableAILordsVillagesRevenueDefault = true;
    public const float DenarsRevenueMultiplierFromVillageDefault = 1.00f;
    public const float DenarsRevenueMultiplierFromVillageMin = 0f;
    public const float DenarsRevenueMultiplierFromVillageMax = 10.0f;
    public const bool ConsiderLordsTradeSkillDefault = false;
    #endregion

    #region Other members of the same clan
    public const bool AllClanMembersGetRevenueDefault = true;
    public const float OtherSameClanMembersRevenueMultiplierDefault = 0.20f;
    public const float OtherSameClanMembersRevenueMultiplierMin = 0f;
    public const float OtherSameClanMembersRevenueMultiplierMax = 1.0f;
    #endregion

    #region Other clans with no fiefs
    public const bool ClansWithNoFiefsGetsAShareOfRevenueDefault = true;
    public const float RelationRevenueMultiplierMin = 0f;
    public const float RelationRevenueMultiplierMax = 1.0f;
    public const float Relation0RevenueMultiplierDefault = 0.05f;
    public const float Relation30RevenueMultiplierDefault = 0.10f;
    public const float Relation60RevenueMultiplierDefault = 0.15f;
    public const float Relation100RevenueMultiplierDefault = 0.20f;
    public const float FieflessClanLeaderRevenueMultiplierDefault = 1.50f;
    public const float FieflessClanLeaderRevenueMultiplierMin = 1.0f;
    public const float FieflessClanLeaderRevenueMultiplierMax = 10.0f;
    #endregion

    #region Arena revenue
    public const bool EnableArenaRevenueDefault = true;
    public const int ArenaBaseRewardDefault = 12460;
    public const int ArenaBaseRewardMin = 100;
    public const int ArenaBaseRewardMax = 100000;
    public const int ArenaLeaderboardCountDefault = 12;
    public const int ArenaLeaderboardCountMin = 3;
    public const int ArenaLeaderboardCountMax = 30;
    #endregion

    #region Towns
    public const bool EnableTownsDenarsIncreaseDefault = true;
    #endregion

    #region Building boost
    public const bool EnableAILordsBuildingBoostDefault = true;
    public const float AILordsBuildingBoostMultiplierDefault = 1.50f;
    public const float AILordsBuildingBoostMultiplierMin = 1.0f;
    public const float AILordsBuildingBoostMultiplierMax = 10.0f;
    public const float AILordsInvestmentPercentageDefault = 10.0f;
    public const float AILordsInvestmentPercentageMin = 0.0f;
    public const float AILordsInvestmentPercentageMax = 100.0f;
    #endregion

    #region Player logging
    public const bool EnablePlayerRelevantLoggingDefault = false;
    #endregion

    #region Technical
    public const bool LoggingEnabledDefault = false;
    #endregion

    public MainSettingsSection MainSettings { get; set; } = new();

    public OtherClanMembersSettingsSection OtherClanMembersSettings { get; set; } = new();

    public FieflessClansSettingsSection FieflessClansSettings { get; set; } = new();

    public ArenaRevenueSettingsSection ArenaRevenueSettings { get; set; } = new();

    public TownsSettingsSection TownsSettings { get; set; } = new();

    public BuildingBoostSettingsSection BuildingBoostSettings { get; set; } = new();

    public PlayerLoggingSettingsSection PlayerLoggingSettings { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        MainSettings.PlayerRevenueMultiplier = Clamp(MainSettings.PlayerRevenueMultiplier, PlayerRevenueMultiplierMin, PlayerRevenueMultiplierMax, PlayerRevenueMultiplierDefault);
        MainSettings.DenarsRevenueMultiplierFromTown = Clamp(MainSettings.DenarsRevenueMultiplierFromTown, DenarsRevenueMultiplierFromTownMin, DenarsRevenueMultiplierFromTownMax, DenarsRevenueMultiplierFromTownDefault);
        MainSettings.DenarsRevenueMultiplierFromCastle = Clamp(MainSettings.DenarsRevenueMultiplierFromCastle, DenarsRevenueMultiplierFromCastleMin, DenarsRevenueMultiplierFromCastleMax, DenarsRevenueMultiplierFromCastleDefault);
        MainSettings.DenarsRevenueMultiplierFromVillage = Clamp(MainSettings.DenarsRevenueMultiplierFromVillage, DenarsRevenueMultiplierFromVillageMin, DenarsRevenueMultiplierFromVillageMax, DenarsRevenueMultiplierFromVillageDefault);

        OtherClanMembersSettings.OtherSameClanMembersRevenueMultiplier = Clamp(OtherClanMembersSettings.OtherSameClanMembersRevenueMultiplier, OtherSameClanMembersRevenueMultiplierMin, OtherSameClanMembersRevenueMultiplierMax, OtherSameClanMembersRevenueMultiplierDefault);

        FieflessClansSettings.Relation0RevenueMultiplier = Clamp(FieflessClansSettings.Relation0RevenueMultiplier, RelationRevenueMultiplierMin, RelationRevenueMultiplierMax, Relation0RevenueMultiplierDefault);
        FieflessClansSettings.Relation30RevenueMultiplier = Clamp(FieflessClansSettings.Relation30RevenueMultiplier, RelationRevenueMultiplierMin, RelationRevenueMultiplierMax, Relation30RevenueMultiplierDefault);
        FieflessClansSettings.Relation60RevenueMultiplier = Clamp(FieflessClansSettings.Relation60RevenueMultiplier, RelationRevenueMultiplierMin, RelationRevenueMultiplierMax, Relation60RevenueMultiplierDefault);
        FieflessClansSettings.Relation100RevenueMultiplier = Clamp(FieflessClansSettings.Relation100RevenueMultiplier, RelationRevenueMultiplierMin, RelationRevenueMultiplierMax, Relation100RevenueMultiplierDefault);
        FieflessClansSettings.FieflessClanLeaderRevenueMultiplier = Clamp(FieflessClansSettings.FieflessClanLeaderRevenueMultiplier, FieflessClanLeaderRevenueMultiplierMin, FieflessClanLeaderRevenueMultiplierMax, FieflessClanLeaderRevenueMultiplierDefault);

        ArenaRevenueSettings.ArenaBaseReward = Clamp(ArenaRevenueSettings.ArenaBaseReward, ArenaBaseRewardMin, ArenaBaseRewardMax);
        ArenaRevenueSettings.ArenaLeaderboardCount = Clamp(ArenaRevenueSettings.ArenaLeaderboardCount, ArenaLeaderboardCountMin, ArenaLeaderboardCountMax);

        BuildingBoostSettings.AILordsBuildingBoostMultiplier = Clamp(BuildingBoostSettings.AILordsBuildingBoostMultiplier, AILordsBuildingBoostMultiplierMin, AILordsBuildingBoostMultiplierMax, AILordsBuildingBoostMultiplierDefault);
        BuildingBoostSettings.AILordsInvestmentPercentage = Clamp(BuildingBoostSettings.AILordsInvestmentPercentage, AILordsInvestmentPercentageMin, AILordsInvestmentPercentageMax, AILordsInvestmentPercentageDefault);
    }

    private static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);

    private static float Clamp(float value, float min, float max, float fallback) => float.IsNaN(value) ? fallback : Math.Min(Math.Max(value, min), max);

    public class MainSettingsSection
    {
        public bool EnableThisModification { get; set; } = EnableThisModificationDefault;
        public bool EnablePlayerRevenue { get; set; } = EnablePlayerRevenueDefault;
        public float PlayerRevenueMultiplier { get; set; } = PlayerRevenueMultiplierDefault;
        public bool EnableAILordsTownsRevenue { get; set; } = EnableAILordsTownsRevenueDefault;
        public float DenarsRevenueMultiplierFromTown { get; set; } = DenarsRevenueMultiplierFromTownDefault;
        public bool EnableAILordsCastlesRevenue { get; set; } = EnableAILordsCastlesRevenueDefault;
        public float DenarsRevenueMultiplierFromCastle { get; set; } = DenarsRevenueMultiplierFromCastleDefault;
        public bool EnableAILordsVillagesRevenue { get; set; } = EnableAILordsVillagesRevenueDefault;
        public float DenarsRevenueMultiplierFromVillage { get; set; } = DenarsRevenueMultiplierFromVillageDefault;
        public bool ConsiderLordsTradeSkill { get; set; } = ConsiderLordsTradeSkillDefault;
    }

    public class OtherClanMembersSettingsSection
    {
        public bool AllClanMembersGetRevenue { get; set; } = AllClanMembersGetRevenueDefault;
        public float OtherSameClanMembersRevenueMultiplier { get; set; } = OtherSameClanMembersRevenueMultiplierDefault;
    }

    public class FieflessClansSettingsSection
    {
        public bool ClansWithNoFiefsGetsAShareOfRevenue { get; set; } = ClansWithNoFiefsGetsAShareOfRevenueDefault;
        public float Relation0RevenueMultiplier { get; set; } = Relation0RevenueMultiplierDefault;
        public float Relation30RevenueMultiplier { get; set; } = Relation30RevenueMultiplierDefault;
        public float Relation60RevenueMultiplier { get; set; } = Relation60RevenueMultiplierDefault;
        public float Relation100RevenueMultiplier { get; set; } = Relation100RevenueMultiplierDefault;
        public float FieflessClanLeaderRevenueMultiplier { get; set; } = FieflessClanLeaderRevenueMultiplierDefault;
    }

    public class ArenaRevenueSettingsSection
    {
        public bool EnableArenaRevenue { get; set; } = EnableArenaRevenueDefault;
        public int ArenaBaseReward { get; set; } = ArenaBaseRewardDefault;
        public int ArenaLeaderboardCount { get; set; } = ArenaLeaderboardCountDefault;
    }

    public class TownsSettingsSection
    {
        public bool EnableTownsDenarsIncrease { get; set; } = EnableTownsDenarsIncreaseDefault;
    }

    public class BuildingBoostSettingsSection
    {
        public bool EnableAILordsBuildingBoost { get; set; } = EnableAILordsBuildingBoostDefault;
        public float AILordsBuildingBoostMultiplier { get; set; } = AILordsBuildingBoostMultiplierDefault;
        public float AILordsInvestmentPercentage { get; set; } = AILordsInvestmentPercentageDefault;
    }

    public class PlayerLoggingSettingsSection
    {
        public bool EnablePlayerRelevantLogging { get; set; } = EnablePlayerRelevantLoggingDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
