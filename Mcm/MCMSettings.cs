using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace ImprovedEconomyForAILords.Mcm;

// Compiled into ImprovedEconomyForAILords.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "ImprovedEconomyForAILordsSettings";
    private const string SaveFormat = "json2";
    private const string TwoDecimalsFormat = "0.00";
    private const string OneDecimalFormat = "0.0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    #region Main settings
    [SettingPropertyBool(Texts.Ids.EnableThisModification, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableThisModificationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableThisModification { get; set; } = ModConfiguration.EnableThisModificationDefault;

    [SettingPropertyBool(Texts.Ids.EnablePlayerRevenue, Order = 1, RequireRestart = false, HintText = Texts.Ids.EnablePlayerRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnablePlayerRevenue { get; set; } = ModConfiguration.EnablePlayerRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.PlayerRevenueMultiplier, ModConfiguration.PlayerRevenueMultiplierMin, ModConfiguration.PlayerRevenueMultiplierMax, TwoDecimalsFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.PlayerRevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float PlayerRevenueMultiplier { get; set; } = ModConfiguration.PlayerRevenueMultiplierDefault;

    [SettingPropertyBool(Texts.Ids.EnableAILordsTownsRevenue, Order = 3, RequireRestart = false, HintText = Texts.Ids.EnableAILordsTownsRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableAILordsTownsRevenue { get; set; } = ModConfiguration.EnableAILordsTownsRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.DenarsRevenueMultiplierFromTown, ModConfiguration.DenarsRevenueMultiplierFromTownMin, ModConfiguration.DenarsRevenueMultiplierFromTownMax, TwoDecimalsFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.DenarsRevenueMultiplierFromTownHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float DenarsRevenueMultiplierFromTown { get; set; } = ModConfiguration.DenarsRevenueMultiplierFromTownDefault;

    [SettingPropertyBool(Texts.Ids.EnableAILordsCastlesRevenue, Order = 5, RequireRestart = false, HintText = Texts.Ids.EnableAILordsCastlesRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableAILordsCastlesRevenue { get; set; } = ModConfiguration.EnableAILordsCastlesRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.DenarsRevenueMultiplierFromCastle, ModConfiguration.DenarsRevenueMultiplierFromCastleMin, ModConfiguration.DenarsRevenueMultiplierFromCastleMax, TwoDecimalsFormat, Order = 6, RequireRestart = false, HintText = Texts.Ids.DenarsRevenueMultiplierFromCastleHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float DenarsRevenueMultiplierFromCastle { get; set; } = ModConfiguration.DenarsRevenueMultiplierFromCastleDefault;

    [SettingPropertyBool(Texts.Ids.EnableAILordsVillagesRevenue, Order = 7, RequireRestart = false, HintText = Texts.Ids.EnableAILordsVillagesRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableAILordsVillagesRevenue { get; set; } = ModConfiguration.EnableAILordsVillagesRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.DenarsRevenueMultiplierFromVillage, ModConfiguration.DenarsRevenueMultiplierFromVillageMin, ModConfiguration.DenarsRevenueMultiplierFromVillageMax, TwoDecimalsFormat, Order = 8, RequireRestart = false, HintText = Texts.Ids.DenarsRevenueMultiplierFromVillageHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float DenarsRevenueMultiplierFromVillage { get; set; } = ModConfiguration.DenarsRevenueMultiplierFromVillageDefault;

    [SettingPropertyBool(Texts.Ids.ConsiderLordsTradeSkill, Order = 9, RequireRestart = false, HintText = Texts.Ids.ConsiderLordsTradeSkillHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool ConsiderLordsTradeSkill { get; set; } = ModConfiguration.ConsiderLordsTradeSkillDefault;
    #endregion

    #region Other members of the same clan
    [SettingPropertyBool(Texts.Ids.AllClanMembersGetRevenue, Order = 0, RequireRestart = false, HintText = Texts.Ids.AllClanMembersGetRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupOtherClanMembers, GroupOrder = 1)]
    public bool AllClanMembersGetRevenue { get; set; } = ModConfiguration.AllClanMembersGetRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.OtherSameClanMembersRevenueMultiplier, ModConfiguration.OtherSameClanMembersRevenueMultiplierMin, ModConfiguration.OtherSameClanMembersRevenueMultiplierMax, TwoDecimalsFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.OtherSameClanMembersRevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupOtherClanMembers, GroupOrder = 1)]
    public float OtherSameClanMembersRevenueMultiplier { get; set; } = ModConfiguration.OtherSameClanMembersRevenueMultiplierDefault;
    #endregion

    #region Other clans with no fiefs
    [SettingPropertyBool(Texts.Ids.ClansWithNoFiefsGetsAShareOfRevenue, Order = 0, RequireRestart = false, HintText = Texts.Ids.ClansWithNoFiefsGetsAShareOfRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public bool ClansWithNoFiefsGetsAShareOfRevenue { get; set; } = ModConfiguration.ClansWithNoFiefsGetsAShareOfRevenueDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.Relation0RevenueMultiplier, ModConfiguration.RelationRevenueMultiplierMin, ModConfiguration.RelationRevenueMultiplierMax, TwoDecimalsFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.Relation0RevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public float Relation0RevenueMultiplier { get; set; } = ModConfiguration.Relation0RevenueMultiplierDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.Relation30RevenueMultiplier, ModConfiguration.RelationRevenueMultiplierMin, ModConfiguration.RelationRevenueMultiplierMax, TwoDecimalsFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.Relation30RevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public float Relation30RevenueMultiplier { get; set; } = ModConfiguration.Relation30RevenueMultiplierDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.Relation60RevenueMultiplier, ModConfiguration.RelationRevenueMultiplierMin, ModConfiguration.RelationRevenueMultiplierMax, TwoDecimalsFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.Relation60RevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public float Relation60RevenueMultiplier { get; set; } = ModConfiguration.Relation60RevenueMultiplierDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.Relation100RevenueMultiplier, ModConfiguration.RelationRevenueMultiplierMin, ModConfiguration.RelationRevenueMultiplierMax, TwoDecimalsFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.Relation100RevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public float Relation100RevenueMultiplier { get; set; } = ModConfiguration.Relation100RevenueMultiplierDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.FieflessClanLeaderRevenueMultiplier, ModConfiguration.FieflessClanLeaderRevenueMultiplierMin, ModConfiguration.FieflessClanLeaderRevenueMultiplierMax, TwoDecimalsFormat, Order = 5, RequireRestart = false, HintText = Texts.Ids.FieflessClanLeaderRevenueMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFieflessClans, GroupOrder = 2)]
    public float FieflessClanLeaderRevenueMultiplier { get; set; } = ModConfiguration.FieflessClanLeaderRevenueMultiplierDefault;
    #endregion

    #region Arena revenue
    [SettingPropertyBool(Texts.Ids.EnableArenaRevenue, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableArenaRevenueHint)]
    [SettingPropertyGroup(Texts.Ids.GroupArenaRevenue, GroupOrder = 4)]
    public bool EnableArenaRevenue { get; set; } = ModConfiguration.EnableArenaRevenueDefault;

    [SettingPropertyInteger(Texts.Ids.ArenaBaseReward, ModConfiguration.ArenaBaseRewardMin, ModConfiguration.ArenaBaseRewardMax, Order = 2, RequireRestart = false, HintText = Texts.Ids.ArenaBaseRewardHint)]
    [SettingPropertyGroup(Texts.Ids.GroupArenaRevenue, GroupOrder = 4)]
    public int ArenaBaseReward { get; set; } = ModConfiguration.ArenaBaseRewardDefault;

    [SettingPropertyInteger(Texts.Ids.ArenaLeaderboardCount, ModConfiguration.ArenaLeaderboardCountMin, ModConfiguration.ArenaLeaderboardCountMax, Order = 3, RequireRestart = false, HintText = Texts.Ids.ArenaLeaderboardCountHint)]
    [SettingPropertyGroup(Texts.Ids.GroupArenaRevenue, GroupOrder = 4)]
    public int ArenaLeaderboardCount { get; set; } = ModConfiguration.ArenaLeaderboardCountDefault;
    #endregion

    #region Towns
    [SettingPropertyBool(Texts.Ids.EnableTownsDenarsIncrease, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableTownsDenarsIncreaseHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTowns, GroupOrder = 5)]
    public bool EnableTownsDenarsIncrease { get; set; } = ModConfiguration.EnableTownsDenarsIncreaseDefault;
    #endregion

    #region Building boost
    [SettingPropertyBool(Texts.Ids.EnableAILordsBuildingBoost, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableAILordsBuildingBoostHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBuildingBoost, GroupOrder = 6)]
    public bool EnableAILordsBuildingBoost { get; set; } = ModConfiguration.EnableAILordsBuildingBoostDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.AILordsBuildingBoostMultiplier, ModConfiguration.AILordsBuildingBoostMultiplierMin, ModConfiguration.AILordsBuildingBoostMultiplierMax, TwoDecimalsFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.AILordsBuildingBoostMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBuildingBoost, GroupOrder = 6)]
    public float AILordsBuildingBoostMultiplier { get; set; } = ModConfiguration.AILordsBuildingBoostMultiplierDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.AILordsInvestmentPercentage, ModConfiguration.AILordsInvestmentPercentageMin, ModConfiguration.AILordsInvestmentPercentageMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.AILordsInvestmentPercentageHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBuildingBoost, GroupOrder = 6)]
    public float AILordsInvestmentPercentage { get; set; } = ModConfiguration.AILordsInvestmentPercentageDefault;
    #endregion

    #region Player logging
    [SettingPropertyBool(Texts.Ids.EnablePlayerRelevantLogging, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnablePlayerRelevantLoggingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupPlayerLogging, GroupOrder = 7)]
    public bool EnablePlayerRelevantLogging { get; set; } = ModConfiguration.EnablePlayerRelevantLoggingDefault;
    #endregion

    #region Technical
    // "Technical Settings" is always the last group and "Logging For Debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 8)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
    #endregion
}
