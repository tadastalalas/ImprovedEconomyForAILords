using System;
using System.Collections.Generic;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace ImprovedEconomyForAILords.Behaviors;

// IEFAIL-FEATURE: AI clan leaders invest part of their gold to boost building construction in their towns and castles | gate: setting:EnableAILordsBuildingBoost
public partial class ImprovedEconomyForAILordsBehavior
{
    private readonly List<string> _emptyHeroKeys = new();

    private bool HasLordInvestedInSettlement(string heroId, string settlementId)
    {
        if (string.IsNullOrEmpty(heroId) || string.IsNullOrEmpty(settlementId)) return false;

        return _lordInvestmentTracker.TryGetValue(heroId, out HashSet<string> settlements) && settlements.Contains(settlementId);
    }

    private void RecordLordInvestment(string heroId, string settlementId)
    {
        if (string.IsNullOrEmpty(heroId) || string.IsNullOrEmpty(settlementId)) return;

        if (!_lordInvestmentTracker.TryGetValue(heroId, out HashSet<string> settlements))
        {
            settlements = new HashSet<string>();
            _lordInvestmentTracker[heroId] = settlements;
        }

        settlements.Add(settlementId);
    }

    private void CleanupCompletedBuildingInvestments()
    {
        CleanupInvestments(Town.AllTowns);
        CleanupInvestments(Town.AllCastles);
    }

    private void CleanupInvestments(MBReadOnlyList<Town> towns)
    {
        for (int i = 0; i < towns.Count; i++)
        {
            Town town = towns[i];
            if (town?.Settlement == null) continue;

            // Keep only the current owner's entry, and only while construction is ongoing
            string? keepHeroId = town.BuildingsInProgress.IsEmpty() ? null : town.OwnerClan?.Leader?.StringId;
            ClearSettlementInvestments(town.Settlement.StringId, keepHeroId);
        }
    }

    private void ClearSettlementInvestments(string settlementId, string? keepHeroId)
    {
        _emptyHeroKeys.Clear();
        foreach (KeyValuePair<string, HashSet<string>> kvp in _lordInvestmentTracker)
        {
            if (kvp.Key == keepHeroId) continue;
            if (kvp.Value.Remove(settlementId) && kvp.Value.Count == 0) _emptyHeroKeys.Add(kvp.Key);
        }

        for (int i = 0; i < _emptyHeroKeys.Count; i++)
        {
            _lordInvestmentTracker.Remove(_emptyHeroKeys[i]);
        }
    }

    private void HandleAIBuildingBoosts()
    {
        HandleAIBuildingBoosts(Town.AllTowns);
        HandleAIBuildingBoosts(Town.AllCastles);
    }

    private void HandleAIBuildingBoosts(MBReadOnlyList<Town> towns)
    {
        for (int i = 0; i < towns.Count; i++)
        {
            Town town = towns[i];

            if (town?.OwnerClan?.Leader == null || town.OwnerClan.Leader == Hero.MainHero || town.OwnerClan.Leader.IsWanderer) continue;
            if (town.IsUnderSiege || town.OwnerClan.Leader.IsPrisoner) continue;
            if (town.BuildingsInProgress.IsEmpty()) continue;

            Hero aiLord = town.OwnerClan.Leader;
            string heroId = aiLord.StringId;
            string settlementId = town.Settlement.StringId;

            if (HasLordInvestedInSettlement(heroId, settlementId))
            {
                if (ModSettings.LoggingEnabled) IefailLog.Debug($"{aiLord.Name} has already invested in {town.Name} - skipping");
                continue;
            }

            if (town.BoostBuildingProcess > 0) continue;
            if (MBRandom.RandomFloat > Balance.AIBuildingBoostChance) continue;

            int optimalInvestment = CalculateOptimalBuildingInvestment(town, aiLord);

            if (optimalInvestment <= 0)
            {
                if (ModSettings.LoggingEnabled) IefailLog.Debug($"{aiLord.Name} cannot afford meaningful investment in {town.Name}");
                continue;
            }

            int originalGold = aiLord.Gold;
            float investmentPercent = originalGold > 0 ? (float)optimalInvestment / originalGold * Balance.PercentScale : 0f;

            town.BoostBuildingProcess = optimalInvestment;
            aiLord.ChangeHeroGold(-optimalInvestment);

            RecordLordInvestment(heroId, settlementId);

            if (ModSettings.LoggingEnabled) IefailLog.Debug($"{aiLord.Name} invested {optimalInvestment} denars ({investmentPercent:F1}% of wealth) in {town.Name}");
        }
    }

    private static int CalculateOptimalBuildingInvestment(Town town, Hero aiLord)
    {
        if (town == null || aiLord == null) return 0;

        int baseBoostCost = town.IsCastle
            ? Campaign.Current.Models.BuildingConstructionModel.CastleBoostCost
            : Campaign.Current.Models.BuildingConstructionModel.TownBoostCost;

        int maxAffordableInvestment = (int)(aiLord.Gold * (ModSettings.AILordsInvestmentPercentage / Balance.PercentScale));

        if (maxAffordableInvestment < baseBoostCost) return 0;

        int optimalInvestment;
        if (aiLord.Gold >= Balance.InvestmentTier1Gold)
            optimalInvestment = Math.Min(maxAffordableInvestment, baseBoostCost * Balance.InvestmentTier1BoostCosts);
        else if (aiLord.Gold >= Balance.InvestmentTier2Gold)
            optimalInvestment = Math.Min(maxAffordableInvestment, baseBoostCost * Balance.InvestmentTier2BoostCosts);
        else if (aiLord.Gold >= Balance.InvestmentTier3Gold)
            optimalInvestment = Math.Min(maxAffordableInvestment, baseBoostCost * Balance.InvestmentTier3BoostCosts);
        else
            optimalInvestment = baseBoostCost;

        optimalInvestment = Math.Max(optimalInvestment, baseBoostCost);

        if (ModSettings.LoggingEnabled)
        {
            float multiplier = (float)optimalInvestment / baseBoostCost;
            IefailLog.Debug(
                $"Investment calculation for {aiLord.Name} in {town.Name}: " +
                $"Base cost: {baseBoostCost}, Investment: {optimalInvestment} ({multiplier:F1}x), " +
                $"Lord gold: {aiLord.Gold}, Max affordable: {maxAffordableInvestment}");
        }

        return optimalInvestment;
    }

    // Once per campaign load: drop records of dead heroes and removed settlements.
    private void ValidateLoadedInvestmentData()
    {
        if (_lordInvestmentTracker.Count == 0) return;

        _heroIdBuffer.Clear();
        _heroIdBuffer.AddRange(_lordInvestmentTracker.Keys);

        for (int i = 0; i < _heroIdBuffer.Count; i++)
        {
            string heroId = _heroIdBuffer[i];
            if (!IsAliveHeroId(heroId))
            {
                _lordInvestmentTracker.Remove(heroId);
                continue;
            }

            HashSet<string> settlements = _lordInvestmentTracker[heroId];
            settlements.RemoveWhere(IsUnknownSettlementId);

            if (settlements.Count == 0) _lordInvestmentTracker.Remove(heroId);
        }
    }

    private static bool IsUnknownSettlementId(string settlementId) => !IsSettlementId(settlementId);
}
