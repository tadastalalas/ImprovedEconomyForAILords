using System;
using System.Collections.Generic;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Data;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.TournamentGames;

namespace ImprovedEconomyForAILords.Behaviors;

// IEFAIL-FEATURE: Top arena leaderboard heroes earn weekly denars by rank | gate: setting:EnableArenaRevenue
public partial class ImprovedEconomyForAILordsBehavior
{
    private void HandleArenaLeadersForAI()
    {
        if (!ModSettings.EnableArenaRevenue) return;

        PlayerIncomeFromArenaLeaderboard = 0;

        ITournamentManager? tournamentManager = Campaign.Current.TournamentManager;
        if (tournamentManager == null) return;

        int leaderboardCount = Math.Max(ModConfiguration.ArenaLeaderboardCountMin, Math.Min(ModConfiguration.ArenaLeaderboardCountMax, ModSettings.ArenaLeaderboardCount));
        List<KeyValuePair<Hero, int>> leaderboard = tournamentManager.GetLeaderboard();
        int rewardedCount = Math.Min(leaderboardCount, leaderboard.Count);

        LogPlayerKingdomArenaLeaders(leaderboard, rewardedCount);

        if (ModSettings.LoggingEnabled)
        {
            IefailLog.Debug($"Arena Leaderboard Top {leaderboardCount}:");
            for (int i = 0; i < rewardedCount; i++)
            {
                IefailLog.Debug($"Rank {i + 1}: {leaderboard[i].Key.Name} - {leaderboard[i].Value} points");
            }
        }

        for (int i = 0; i < rewardedCount; i++)
        {
            Hero hero = leaderboard[i].Key;
            int actualRank = i + 1;

            if (hero.IsPrisoner) continue;

            int reward = CalculateArenaReward(actualRank);
            if (reward <= 0) continue;

            if (hero.Clan == Hero.MainHero.Clan) reward = (int)(reward * ModSettings.PlayerRevenueMultiplier);

            if (hero == Hero.MainHero)
                PlayerIncomeFromArenaLeaderboard = reward;
            else
                hero.ChangeHeroGold(reward);

            if (ModSettings.LoggingEnabled) IefailLog.Debug($"{hero.Name} earned {reward} denars from arena rank {actualRank}");
        }
    }

    private static int CalculateArenaReward(int rank)
    {
        float[] multipliers = Balance.ArenaRankMultipliers;
        if (rank < 1 || rank > multipliers.Length) return 0;

        float baseReward = ModSettings.ArenaBaseReward;
        return (int)(baseReward * multipliers[rank - 1]);
    }
}
