using HarmonyLib;
using ImprovedEconomyForAILords.Behaviors;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace ImprovedEconomyForAILords.Patches;

// IEFAIL-FEATURE: Player's daily income tooltip shows Improved Economy income lines | gate: setting:EnablePlayerRevenue, setting:EnableArenaRevenue | Postfix: appends lines to vanilla's explained income
[HarmonyPatch(typeof(DefaultClanFinanceModel), "CalculateClanIncomeInternal")]
internal class DefaultClanFinanceModelPatch
{
    private static void Postfix(Clan clan, ref ExplainedNumber goldChange)
    {
        if (!ModSettings.EnableThisModification || clan?.Leader == null || !clan.Leader.IsHumanPlayerCharacter) return;

        if (ModSettings.EnablePlayerRevenue)
        {
            int fromKingdomLeader = ImprovedEconomyForAILordsBehavior.PlayerTotalIncomeFromKingdomLeader;
            int fromTowns = ImprovedEconomyForAILordsBehavior.PlayerTotalIncomeFromTowns;
            int fromCastles = ImprovedEconomyForAILordsBehavior.PlayerTotalIncomeFromCastles;
            int fromVillages = ImprovedEconomyForAILordsBehavior.PlayerTotalIncomeFromVillages;

            if (fromKingdomLeader > 0) goldChange.Add(fromKingdomLeader, Texts.IncomeFromKingdomLeader, null);
            if (fromTowns > 0) goldChange.Add(fromTowns, Texts.IncomeFromTowns, null);
            if (fromCastles > 0) goldChange.Add(fromCastles, Texts.IncomeFromCastles, null);
            if (fromVillages > 0) goldChange.Add(fromVillages, Texts.IncomeFromVillages, null);
        }

        int fromArena = ImprovedEconomyForAILordsBehavior.PlayerIncomeFromArenaLeaderboard;
        if (ModSettings.EnableArenaRevenue && fromArena > 0) goldChange.Add(fromArena, Texts.IncomeFromArena, null);
    }
}
