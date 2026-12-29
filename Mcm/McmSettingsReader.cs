using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Data;

namespace ImprovedEconomyForAILords.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool EnableThisModification() => MCMSettings.Instance?.EnableThisModification ?? ModConfiguration.EnableThisModificationDefault;

    internal override bool EnablePlayerRevenue() => MCMSettings.Instance?.EnablePlayerRevenue ?? ModConfiguration.EnablePlayerRevenueDefault;

    internal override float PlayerRevenueMultiplier() => MCMSettings.Instance?.PlayerRevenueMultiplier ?? ModConfiguration.PlayerRevenueMultiplierDefault;

    internal override bool EnableAILordsTownsRevenue() => MCMSettings.Instance?.EnableAILordsTownsRevenue ?? ModConfiguration.EnableAILordsTownsRevenueDefault;

    internal override float DenarsRevenueMultiplierFromTown() => MCMSettings.Instance?.DenarsRevenueMultiplierFromTown ?? ModConfiguration.DenarsRevenueMultiplierFromTownDefault;

    internal override bool EnableAILordsCastlesRevenue() => MCMSettings.Instance?.EnableAILordsCastlesRevenue ?? ModConfiguration.EnableAILordsCastlesRevenueDefault;

    internal override float DenarsRevenueMultiplierFromCastle() => MCMSettings.Instance?.DenarsRevenueMultiplierFromCastle ?? ModConfiguration.DenarsRevenueMultiplierFromCastleDefault;

    internal override bool EnableAILordsVillagesRevenue() => MCMSettings.Instance?.EnableAILordsVillagesRevenue ?? ModConfiguration.EnableAILordsVillagesRevenueDefault;

    internal override float DenarsRevenueMultiplierFromVillage() => MCMSettings.Instance?.DenarsRevenueMultiplierFromVillage ?? ModConfiguration.DenarsRevenueMultiplierFromVillageDefault;

    internal override bool ConsiderLordsTradeSkill() => MCMSettings.Instance?.ConsiderLordsTradeSkill ?? ModConfiguration.ConsiderLordsTradeSkillDefault;

    internal override bool AllClanMembersGetRevenue() => MCMSettings.Instance?.AllClanMembersGetRevenue ?? ModConfiguration.AllClanMembersGetRevenueDefault;

    internal override float OtherSameClanMembersRevenueMultiplier() => MCMSettings.Instance?.OtherSameClanMembersRevenueMultiplier ?? ModConfiguration.OtherSameClanMembersRevenueMultiplierDefault;

    internal override bool ClansWithNoFiefsGetsAShareOfRevenue() => MCMSettings.Instance?.ClansWithNoFiefsGetsAShareOfRevenue ?? ModConfiguration.ClansWithNoFiefsGetsAShareOfRevenueDefault;

    internal override float Relation0RevenueMultiplier() => MCMSettings.Instance?.Relation0RevenueMultiplier ?? ModConfiguration.Relation0RevenueMultiplierDefault;

    internal override float Relation30RevenueMultiplier() => MCMSettings.Instance?.Relation30RevenueMultiplier ?? ModConfiguration.Relation30RevenueMultiplierDefault;

    internal override float Relation60RevenueMultiplier() => MCMSettings.Instance?.Relation60RevenueMultiplier ?? ModConfiguration.Relation60RevenueMultiplierDefault;

    internal override float Relation100RevenueMultiplier() => MCMSettings.Instance?.Relation100RevenueMultiplier ?? ModConfiguration.Relation100RevenueMultiplierDefault;

    internal override float FieflessClanLeaderRevenueMultiplier() => MCMSettings.Instance?.FieflessClanLeaderRevenueMultiplier ?? ModConfiguration.FieflessClanLeaderRevenueMultiplierDefault;

    internal override bool EnableArenaRevenue() => MCMSettings.Instance?.EnableArenaRevenue ?? ModConfiguration.EnableArenaRevenueDefault;

    internal override int ArenaBaseReward() => MCMSettings.Instance?.ArenaBaseReward ?? ModConfiguration.ArenaBaseRewardDefault;

    internal override int ArenaLeaderboardCount() => MCMSettings.Instance?.ArenaLeaderboardCount ?? ModConfiguration.ArenaLeaderboardCountDefault;

    internal override bool EnableTownsDenarsIncrease() => MCMSettings.Instance?.EnableTownsDenarsIncrease ?? ModConfiguration.EnableTownsDenarsIncreaseDefault;

    internal override bool EnableAILordsBuildingBoost() => MCMSettings.Instance?.EnableAILordsBuildingBoost ?? ModConfiguration.EnableAILordsBuildingBoostDefault;

    internal override float AILordsBuildingBoostMultiplier() => MCMSettings.Instance?.AILordsBuildingBoostMultiplier ?? ModConfiguration.AILordsBuildingBoostMultiplierDefault;

    internal override float AILordsInvestmentPercentage() => MCMSettings.Instance?.AILordsInvestmentPercentage ?? ModConfiguration.AILordsInvestmentPercentageDefault;

    internal override bool EnablePlayerRelevantLogging() => MCMSettings.Instance?.EnablePlayerRelevantLogging ?? ModConfiguration.EnablePlayerRelevantLoggingDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
