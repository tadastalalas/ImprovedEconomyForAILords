using ImprovedEconomyForAILords.Behaviors;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;

namespace ImprovedEconomyForAILords.Models;

// IEFAIL-FEATURE: Player's daily income tooltip shows Improved Economy income lines | gate: setting:EnablePlayerRevenue, setting:EnableArenaRevenue | Wrapper: wraps the active ClanFinanceModel (Default, War Sails or another mod's); IEFAIL lines come after the base model's lines
internal class IEFAILClanFinanceModel : ClanFinanceModel
{
    internal string BaseModelTypeName => BaseModel?.GetType().FullName ?? "none";

    public override int PartyGoldLowerThreshold => BaseModel.PartyGoldLowerThreshold;

    public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber result = BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
        AddPlayerIncome(clan, ref result);
        return result;
    }

    public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber result = BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
        AddPlayerIncome(clan, ref result);
        return result;
    }

    public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false) =>
        BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);

    public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false) =>
        BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);

    public override int CalculateTownIncomeFromProjects(Town town) =>
        BaseModel.CalculateTownIncomeFromProjects(town);

    public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals) =>
        BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);

    public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false) =>
        BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);

    public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan) =>
        BaseModel.CalculateOwnerIncomeFromCaravan(caravan);

    public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop) =>
        BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);

    public override float RevenueSmoothenFraction() =>
        BaseModel.RevenueSmoothenFraction();

    // Player clan only: the income the behavior paid today, one line per source, each only when > 0.
    private static void AddPlayerIncome(Clan clan, ref ExplainedNumber goldChange)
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
