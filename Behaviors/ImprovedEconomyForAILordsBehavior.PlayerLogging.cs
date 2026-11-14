using System.Collections.Generic;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace ImprovedEconomyForAILords.Behaviors;

// IEFAIL-FEATURE: On-screen income and arena summary for the player's kingdom | gate: setting:EnablePlayerRelevantLogging
public partial class ImprovedEconomyForAILordsBehavior
{
    private static readonly Color HighestEarningLordColor = new(255, 128, 0);

    private void LogPlayerKingdomSummary()
    {
        if (!ModSettings.EnablePlayerRelevantLogging || Hero.MainHero?.Clan?.Kingdom == null) return;

        TextObject kingdomName = Hero.MainHero.Clan.Kingdom.Name;
        LogPlayerRelevantInfo(Texts.KingdomSummaryHeader(kingdomName), Colors.White);

        _sortedHeroes.Clear();
        foreach (KeyValuePair<Hero, PaymentAggregate> kvp in _paymentAgg)
        {
            if (IsHeroInPlayerKingdom(kvp.Key) && kvp.Key.IsClanLeader) InsertSorted(_sortedHeroes, kvp.Key, _byTotal ??= CompareByTotal);
        }

        if (_sortedHeroes.Count == 0)
        {
            LogPlayerRelevantInfo(Texts.NoLordsWithIncome(kingdomName));
            return;
        }

        int totalIncome = 0;
        for (int i = 0; i < _sortedHeroes.Count; i++)
        {
            Hero hero = _sortedHeroes[i];
            PaymentAggregate agg = _paymentAgg[hero];
            totalIncome += agg.Total;
            LogPlayerRelevantInfo(Texts.LordEarned(hero.Name, agg.Total, agg.TownSum, agg.CastleSum, agg.VillageSum));
        }

        // Sorted by total, highest first.
        Hero richestLord = _sortedHeroes[0];
        int richestLordIncome = _paymentAgg[richestLord].Total;
        int averageIncome = totalIncome / _sortedHeroes.Count;

        LogPlayerRelevantInfo(Texts.KingdomTotalIncome(totalIncome), Colors.Magenta);
        LogPlayerRelevantInfo(Texts.AverageIncomePerLord(averageIncome), Colors.Magenta);
        LogPlayerRelevantInfo(Texts.HighestEarningLord(richestLord.Name, richestLordIncome), HighestEarningLordColor);
    }

    private void LogPlayerKingdomArenaLeaders(List<KeyValuePair<Hero, int>> leaderboard, int count)
    {
        if (!ModSettings.EnablePlayerRelevantLogging || Hero.MainHero?.Clan?.Kingdom == null) return;

        TextObject kingdomName = Hero.MainHero.Clan.Kingdom.Name;
        bool headerShown = false;

        for (int i = 0; i < count; i++)
        {
            KeyValuePair<Hero, int> entry = leaderboard[i];
            if (!IsHeroInPlayerKingdom(entry.Key)) continue;

            if (!headerShown)
            {
                LogPlayerRelevantInfo(Texts.ArenaChampionsHeader(kingdomName), Colors.White);
                headerShown = true;
            }

            LogPlayerRelevantInfo(Texts.ArenaRankEntry(i + 1, entry.Key.Name, entry.Value), Colors.Red);
        }
    }

    private static void LogPlayerRelevantInfo(TextObject message) => LogPlayerRelevantInfo(message, Colors.Yellow);

    // Player notification (on screen), not a diagnostic.
    private static void LogPlayerRelevantInfo(TextObject message, Color color)
    {
        if (ModSettings.EnablePlayerRelevantLogging && Hero.MainHero?.Clan?.Kingdom != null)
        {
            InformationManager.DisplayMessage(new InformationMessage(message.ToString(), color));
        }
    }
}
