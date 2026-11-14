using System;
using System.Collections.Generic;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace ImprovedEconomyForAILords.Behaviors;

// IEFAIL-FEATURE: AI lords earn daily fief revenue, weekly arena rewards and invest in building boosts | gate: setting:EnableThisModification
public partial class ImprovedEconomyForAILordsBehavior : CampaignBehaviorBase
{
    // Released save key: renaming it loses saved investment data.
    private const string InvestmentSaveKey = "AILordsInvestmentString";
    private const char SaveHeroSeparator = '|';
    private const char SaveIdSeparator = ':';
    private const char SaveSettlementSeparator = ',';
    private const int SaveEntryParts = 2;

    private readonly Dictionary<string, HashSet<string>> _lordInvestmentTracker = new();
    private readonly List<string> _heroIdBuffer = new();

    private bool _hasValidatedInvestmentData;
    private bool _dryRun;

    internal readonly Dictionary<Clan, string> ClanIncomeTotal = new();
    internal readonly Dictionary<Hero, string> HeroIncomeTotal = new();

    public override void RegisterEvents()
    {
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTickEvent);
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, OnWeeklyTickEvent);
        CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreatedEvent);
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
    }

    private void OnDailyTickEvent()
    {
        if (!ModSettings.EnableThisModification) return;

        PlayerIncomeFromArenaLeaderboard = 0;

        if (!_hasValidatedInvestmentData)
        {
            ValidateLoadedInvestmentData();
            _hasValidatedInvestmentData = true;
        }

        if (ModSettings.EnableAILordsTownsRevenue || ModSettings.EnableAILordsCastlesRevenue || ModSettings.EnableAILordsVillagesRevenue)
        {
            ProcessDenarsRevenueForAILords();
        }
        else
        {
            ResetPlayerIncome();
            ClanIncomeTotal.Clear();
            HeroIncomeTotal.Clear();
        }

        if (ModSettings.EnableAILordsBuildingBoost)
        {
            HandleAIBuildingBoosts();
            CleanupCompletedBuildingInvestments();
        }
    }

    private void OnWeeklyTickEvent()
    {
        if (!ModSettings.EnableThisModification) return;

        HandleArenaLeadersForAI();
    }

    private void OnNewGameCreatedEvent(CampaignGameStarter starter) => _lordInvestmentTracker.Clear();

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        ResetPlayerIncome();

        if (!ModSettings.EnableThisModification) return;
        if (!ModSettings.EnableAILordsTownsRevenue && !ModSettings.EnableAILordsCastlesRevenue && !ModSettings.EnableAILordsVillagesRevenue) return;

        // Fill encyclopedia/tooltip caches without paying anyone
        _dryRun = true;
        try { ProcessDenarsRevenueForAILords(); }
        finally { _dryRun = false; }
    }

    private static void ResetPlayerIncome()
    {
        PlayerTotalIncomeFromAllSources = 0;
        PlayerTotalIncomeFromKingdomLeader = 0;
        PlayerTotalIncomeFromTowns = 0;
        PlayerTotalIncomeFromCastles = 0;
        PlayerTotalIncomeFromVillages = 0;
        PlayerIncomeFromArenaLeaderboard = 0;
    }

    private static bool IsHeroAdult(Hero hero) => hero.Age >= Campaign.Current.Models.AgeModel.HeroComesOfAge;

    private static bool IsEligibleHero(Hero hero) => hero.IsAlive && !hero.IsPrisoner && !hero.IsWanderer && IsHeroAdult(hero);

    private static bool IsHeroInPlayerKingdom(Hero hero)
    {
        if (hero?.Clan == null || Hero.MainHero?.Clan?.Kingdom == null) return false;

        return hero.Clan.Kingdom == Hero.MainHero.Clan.Kingdom;
    }

    private static bool IsAliveHeroId(string heroId)
    {
        MBReadOnlyList<Hero> heroes = Hero.AllAliveHeroes;
        for (int i = 0; i < heroes.Count; i++)
        {
            if (heroes[i].StringId == heroId) return true;
        }

        return false;
    }

    private static bool IsSettlementId(string settlementId)
    {
        MBReadOnlyList<Settlement> settlements = Settlement.All;
        for (int i = 0; i < settlements.Count; i++)
        {
            if (settlements[i].StringId == settlementId) return true;
        }

        return false;
    }

    // SyncData keys: AILordsInvestmentString (released before the <prefix>_<field> rule; kept so old saves load).
    // Format: heroId:settlementId,settlementId|heroId:settlementId
    public override void SyncData(IDataStore dataStore)
    {
        try
        {
            if (dataStore.IsLoading)
            {
                LoadInvestments(dataStore);
            }
            else
            {
                SaveInvestments(dataStore);
            }
        }
        catch (Exception ex)
        {
            IefailLog.Error("String-based sync error.", ex);

            if (dataStore.IsLoading)
            {
                _lordInvestmentTracker.Clear();
                _hasValidatedInvestmentData = false;
            }
        }
    }

    private void LoadInvestments(IDataStore dataStore)
    {
        string savedDataString = "";
        dataStore.SyncData(InvestmentSaveKey, ref savedDataString);

        _lordInvestmentTracker.Clear();
        _hasValidatedInvestmentData = false;

        if (string.IsNullOrEmpty(savedDataString)) return;

        string[] heroEntries = savedDataString.Split(SaveHeroSeparator);
        for (int i = 0; i < heroEntries.Length; i++)
        {
            string heroEntry = heroEntries[i];
            if (string.IsNullOrEmpty(heroEntry)) continue;

            string[] parts = heroEntry.Split(SaveIdSeparator);
            if (parts.Length != SaveEntryParts || string.IsNullOrEmpty(parts[0])) continue;

            HashSet<string> settlements = new();
            string[] settlementIds = parts[1].Split(SaveSettlementSeparator);
            for (int s = 0; s < settlementIds.Length; s++)
            {
                if (!string.IsNullOrEmpty(settlementIds[s])) settlements.Add(settlementIds[s]);
            }

            if (settlements.Count > 0) _lordInvestmentTracker[parts[0]] = settlements;
        }

        IefailLog.Debug($"Loaded {_lordInvestmentTracker.Count} AI lord records from string");
    }

    private void SaveInvestments(IDataStore dataStore)
    {
        string dataToSave = "";

        if (_lordInvestmentTracker.Count > 0)
        {
            List<string> heroEntries = new();
            List<string> validSettlements = new();
            foreach (KeyValuePair<string, HashSet<string>> kvp in _lordInvestmentTracker)
            {
                if (string.IsNullOrEmpty(kvp.Key) || kvp.Value.Count == 0) continue;
                if (!IsAliveHeroId(kvp.Key)) continue;

                validSettlements.Clear();
                foreach (string settlementId in kvp.Value)
                {
                    if (IsSettlementId(settlementId)) validSettlements.Add(settlementId);
                }

                if (validSettlements.Count > 0)
                    heroEntries.Add(kvp.Key + SaveIdSeparator + string.Join(SaveSettlementSeparator.ToString(), validSettlements));
            }

            dataToSave = string.Join(SaveHeroSeparator.ToString(), heroEntries);
        }

        dataStore.SyncData(InvestmentSaveKey, ref dataToSave);

        IefailLog.Debug($"Saved investment data as string (length: {dataToSave.Length})");
    }
}
