namespace ImprovedEconomyForAILords.Behaviors;

// One hero's revenue for the current day, split by source.
internal struct PaymentAggregate
{
    internal int TownSum;
    internal int CastleSum;
    internal int VillageSum;
    internal int TownPays;
    internal int CastlePays;
    internal int VillagePays;

    internal readonly int Total => TownSum + CastleSum + VillageSum;
}
