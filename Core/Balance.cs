namespace ImprovedEconomyForAILords.Core;

// Gameplay numbers (not player settings). Values = the mod's released behavior.
internal static class Balance
{
    // Fief revenue per day: town/castle prosperity / ProsperityDivisor, village hearth / HearthDivisor.
    internal const int ProsperityDivisor = 5;
    internal const int HearthDivisor = 5;

    // Trade skill bonus: revenue * (1 + Trade / TradeSkillDivisor).
    internal const float TradeSkillDivisor = 200f;

    // Fiefless clans: relation bands of their leader with the kingdom leader (inclusive upper bounds).
    // <= RelationNoPayMax: no pay · <= RelationLowMax: Relation0 setting · <= RelationMidMax: Relation30 · <= RelationHighMax: Relation60 · above: Relation100.
    internal const float RelationNoPayMax = -30f;
    internal const float RelationLowMax = 29f;
    internal const float RelationMidMax = 59f;
    internal const float RelationHighMax = 99f;

    // Weekly arena reward = ArenaBaseReward setting * multiplier of the rank (index 0 = rank 1). Ranks past the list get nothing.
    internal static readonly float[] ArenaRankMultipliers =
    [
        2.0f, 1.5f, 1.25f, 1.0f, 0.85f, 0.75f, 0.7f, 0.65f, 0.6f, 0.55f, 0.5f, 0.4f,
        0.3f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f,
        0.2f, 0.2f, 0.2f, 0.2f, 0.2f, 0.2f,
        0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f,
    ];

    // Building boost: daily chance that an AI lord invests in a settlement with a building in progress.
    internal const float AIBuildingBoostChance = 0.3f;

    // Investment size in boost costs (town/castle boost cost from the game's model), by the lord's gold.
    // Below InvestmentTier3Gold: one boost cost. Always capped by the AILordsInvestmentPercentage setting.
    internal const int InvestmentTier1Gold = 100000;
    internal const int InvestmentTier1BoostCosts = 5;
    internal const int InvestmentTier2Gold = 50000;
    internal const int InvestmentTier2BoostCosts = 3;
    internal const int InvestmentTier3Gold = 20000;
    internal const int InvestmentTier3BoostCosts = 2;

    // Settings and log lines use percent (0-100).
    internal const float PercentScale = 100f;
}
