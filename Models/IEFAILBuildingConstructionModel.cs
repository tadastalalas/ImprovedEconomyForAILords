using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace ImprovedEconomyForAILords.Models;

// IEFAIL-FEATURE: AI-owned towns and castles build faster | gate: setting:EnableAILordsBuildingBoost | Wrapper: wraps the active BuildingConstructionModel (Default, War Sails or another mod's) and scales its daily boost amount
internal class IEFAILBuildingConstructionModel : BuildingConstructionModel
{
    internal string BaseModelTypeName => BaseModel?.GetType().FullName ?? "none";

    public override int TownBoostCost => BaseModel.TownBoostCost;

    public override int TownBoostBonus => BaseModel.TownBoostBonus;

    public override int CastleBoostCost => BaseModel.CastleBoostCost;

    public override int CastleBoostBonus => BaseModel.CastleBoostBonus;

    // The base model asks the active model (= this one) for the boost amount, so the bonus is already in its total.
    public override ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false) =>
        BaseModel.CalculateDailyConstructionPower(town, includeDescriptions);

    public override int CalculateDailyConstructionPowerWithoutBoost(Town town) =>
        BaseModel.CalculateDailyConstructionPowerWithoutBoost(town);

    public override int GetBoostCost(Town town) =>
        BaseModel.GetBoostCost(town);

    public override int GetBoostAmount(Town town)
    {
        int baseAmount = BaseModel.GetBoostAmount(town);
        if (!ModSettings.EnableThisModification || !ModSettings.EnableAILordsBuildingBoost) return baseAmount;
        if (town?.OwnerClan?.Leader == null || town.OwnerClan.Leader == Hero.MainHero) return baseAmount;

        int boostedAmount = (int)(baseAmount * ModSettings.AILordsBuildingBoostMultiplier);

        if (ModSettings.LoggingEnabled) IefailLog.Debug($"AI enhanced boost for {town.Name}: {boostedAmount} (was: {baseAmount})");
        return boostedAmount;
    }
}
