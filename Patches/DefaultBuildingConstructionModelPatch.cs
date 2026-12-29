using HarmonyLib;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;

namespace ImprovedEconomyForAILords.Patches;

// IEFAIL-FEATURE: AI-owned towns and castles build faster | gate: setting:EnableAILordsBuildingBoost | Postfix: scales vanilla's daily boost amount
// TODO-IEFAIL: replace with a BuildingConstructionModel wrapper. The game asks Campaign.Current.Models for this value everywhere since 1.5.7.
[HarmonyPatch(typeof(DefaultBuildingConstructionModel), "GetBoostAmount")]
internal class DefaultBuildingConstructionModelPatch
{
    private static void Postfix(Town town, ref int __result)
    {
        if (!ModSettings.EnableThisModification || !ModSettings.EnableAILordsBuildingBoost) return;
        if (town?.OwnerClan?.Leader == null || town.OwnerClan.Leader == Hero.MainHero) return;

        int originalResult = __result;
        __result = (int)(__result * ModSettings.AILordsBuildingBoostMultiplier);

        if (ModSettings.LoggingEnabled) IefailLog.Debug($"AI enhanced boost for {town.Name}: {__result} (was: {originalResult})");
    }
}
