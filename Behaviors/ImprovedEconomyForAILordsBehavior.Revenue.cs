using System;
using System.Collections.Generic;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace ImprovedEconomyForAILords.Behaviors;

// IEFAIL-FEATURE: Clan leaders and members earn daily denars from town/castle prosperity and village hearth | gate: setting:EnableAILordsTownsRevenue, EnableAILordsCastlesRevenue, EnableAILordsVillagesRevenue
public partial class ImprovedEconomyForAILordsBehavior
{
    // Read by DefaultClanFinanceModelPatch for the player's income tooltip.
    internal static int PlayerTotalIncomeFromAllSources;
    internal static int PlayerTotalIncomeFromKingdomLeader;
    internal static int PlayerTotalIncomeFromTowns;
    internal static int PlayerTotalIncomeFromCastles;
    internal static int PlayerTotalIncomeFromVillages;
    internal static int PlayerIncomeFromArenaLeaderboard;

    private Comparison<Hero>? _byTotal;
    private Comparison<Hero>? _byTotalThenName;

    private readonly HashSet<Hero> _leadersWithFiefs = new();
    private readonly HashSet<Hero> _membersWithFiefs = new();
    private readonly HashSet<Hero> _leadersNoFiefs = new();
    private readonly HashSet<Hero> _membersNoFiefs = new();

    private int _clanLeadersWithFiefsGotPaid;
    private int _clanMembersWithFiefsGotPaid;
    private int _clanLeadersWithoutFiefsGotPaid;
    private int _clanMembersWithoutFiefsGotPaid;

    private int _fieflessRelNoPayClans;
    private int _fieflessRelMinus29To29Clans;
    private int _fieflessRel30To59Clans;
    private int _fieflessRel60To99Clans;
    private int _fieflessRel100PlusClans;

    private readonly Dictionary<Hero, PaymentAggregate> _paymentAgg = new();
    private readonly Dictionary<Clan, int> _clanIncomeTracker = new();
    private readonly List<Hero> _fieflessMembers = new();
    private readonly List<Hero> _sortedHeroes = new();

    private float _currentDenarsRevenueMultiplierFromTown;
    private float _currentDenarsRevenueMultiplierFromCastle;
    private float _currentDenarsRevenueMultiplierFromVillage;
    private float _currentOtherSameClanMembersRevenueMultiplier;
    private float _currentFieflessClanLeaderRevenueMultiplier;

    private void ProcessDenarsRevenueForAILords()
    {
        _leadersWithFiefs.Clear();
        _membersWithFiefs.Clear();
        _leadersNoFiefs.Clear();
        _membersNoFiefs.Clear();
        _paymentAgg.Clear();
        _clanIncomeTracker.Clear();

        _fieflessRelNoPayClans = 0;
        _fieflessRelMinus29To29Clans = 0;
        _fieflessRel30To59Clans = 0;
        _fieflessRel60To99Clans = 0;
        _fieflessRel100PlusClans = 0;

        PlayerTotalIncomeFromKingdomLeader = 0;
        PlayerTotalIncomeFromAllSources = 0;
        PlayerTotalIncomeFromTowns = 0;
        PlayerTotalIncomeFromCastles = 0;
        PlayerTotalIncomeFromVillages = 0;

        _clanLeadersWithFiefsGotPaid = 0;
        _clanMembersWithFiefsGotPaid = 0;
        _clanLeadersWithoutFiefsGotPaid = 0;
        _clanMembersWithoutFiefsGotPaid = 0;

        ClanIncomeTotal.Clear();
        HeroIncomeTotal.Clear();

        _currentDenarsRevenueMultiplierFromTown = ModSettings.DenarsRevenueMultiplierFromTown;
        _currentDenarsRevenueMultiplierFromCastle = ModSettings.DenarsRevenueMultiplierFromCastle;
        _currentDenarsRevenueMultiplierFromVillage = ModSettings.DenarsRevenueMultiplierFromVillage;
        _currentOtherSameClanMembersRevenueMultiplier = ModSettings.OtherSameClanMembersRevenueMultiplier;
        _currentFieflessClanLeaderRevenueMultiplier = ModSettings.FieflessClanLeaderRevenueMultiplier;

        MBReadOnlyList<Clan> clans = Clan.All;
        for (int i = 0; i < clans.Count; i++)
        {
            Clan clan = clans[i];
            if (clan?.Leader == null || clan.Leader.IsPrisoner || clan.Leader.IsWanderer) continue;
            if (clan == Hero.MainHero.Clan && !ModSettings.EnablePlayerRevenue) continue;

            if (!_clanIncomeTracker.ContainsKey(clan)) _clanIncomeTracker[clan] = 0;

            if (clan.Fiefs.Count > 0)
            {
                ProcessClanWithFiefs(clan);
            }
            else if (clan.Kingdom != null && ModSettings.ClansWithNoFiefsGetsAShareOfRevenue)
            {
                ProcessFieflessClan(clan);
            }
        }

        // Encyclopedia caches: hero totals, and clan totals from their heroes.
        foreach (KeyValuePair<Hero, PaymentAggregate> kvp in _paymentAgg)
        {
            Hero hero = kvp.Key;
            int totalIncome = kvp.Value.Total;

            if (hero.Clan != null && _clanIncomeTracker.ContainsKey(hero.Clan)) _clanIncomeTracker[hero.Clan] += totalIncome;

            HeroIncomeTotal[hero] = totalIncome.ToString();
        }

        foreach (KeyValuePair<Clan, int> kvp in _clanIncomeTracker)
        {
            ClanIncomeTotal[kvp.Key] = kvp.Value.ToString();
        }

        if (_dryRun) return;

        if (ModSettings.LoggingEnabled) LogDailyRevenueSummary();

        LogPlayerKingdomSummary();
    }

    private void LogDailyRevenueSummary()
    {
        IefailLog.Debug($"Total clan leaders with fiefs: {_leadersWithFiefs.Count}, total clan members with fiefs: {_membersWithFiefs.Count}");
        IefailLog.Debug($"Total clan leaders without fiefs: {_leadersNoFiefs.Count}, total clan members without fiefs: {_membersNoFiefs.Count}");
        IefailLog.Debug($"Clan leaders with fiefs earned: {_clanLeadersWithFiefsGotPaid}, their clan members: {_clanMembersWithFiefsGotPaid}");
        IefailLog.Debug($"Clan leaders without fiefs earned: {_clanLeadersWithoutFiefsGotPaid}, their clan members: {_clanMembersWithoutFiefsGotPaid}");

        IefailLog.Debug("Fiefless clans' leaders relationship with their kingdom lords: " +
            $"[Relationship -100..-30]: {_fieflessRelNoPayClans} clan(s), " +
            $"[Relationship -29..29]: {_fieflessRelMinus29To29Clans} clan(s), " +
            $"[Relationship 30..59]: {_fieflessRel30To59Clans} clan(s), " +
            $"[Relationship 60..99]: {_fieflessRel60To99Clans} clan(s), " +
            $"[Relationship 100]: {_fieflessRel100PlusClans} clan(s)");

        _sortedHeroes.Clear();
        foreach (KeyValuePair<Hero, PaymentAggregate> kvp in _paymentAgg)
        {
            Hero hero = kvp.Key;
            if (hero.IsClanLeader && hero.Clan?.Fiefs != null && hero.Clan.Fiefs.Count > 0) InsertSorted(_sortedHeroes, hero, _byTotalThenName ??= CompareByTotalThenName);
        }

        for (int i = 0; i < _sortedHeroes.Count; i++)
        {
            Hero hero = _sortedHeroes[i];
            PaymentAggregate agg = _paymentAgg[hero];
            IefailLog.Debug($"{hero.Name} earned {agg.Total} (Towns ({agg.TownPays}) - {agg.TownSum}, Castles ({agg.CastlePays}) - {agg.CastleSum}, Villages ({agg.VillagePays}) - {agg.VillageSum})");
        }
    }

    // Stable insert: equal heroes keep their enumeration order (same order as LINQ OrderBy).
    private static void InsertSorted(List<Hero> sorted, Hero hero, Comparison<Hero> comparison)
    {
        int index = sorted.Count;
        while (index > 0 && comparison(sorted[index - 1], hero) > 0) index--;
        sorted.Insert(index, hero);
    }

    // Highest total first.
    private int CompareByTotal(Hero a, Hero b) => _paymentAgg[b].Total.CompareTo(_paymentAgg[a].Total);

    private int CompareByTotalThenName(Hero a, Hero b)
    {
        int byTotal = CompareByTotal(a, b);
        return byTotal != 0 ? byTotal : string.Compare(a.Name.ToString(), b.Name.ToString());
    }

    private void ProcessClanWithFiefs(Clan clan)
    {
        Hero clanLeader = clan.Leader;
        _leadersWithFiefs.Add(clanLeader);

        MBReadOnlyList<Town> fiefs = clan.Fiefs;
        for (int f = 0; f < fiefs.Count; f++)
        {
            Town fief = fiefs[f];
            if (fief == null) continue;

            ApplyFiefDenarsBonusForHero(clanLeader, fief, fief.IsCastle, true, true);
            ApplyVillageDenarsBonusForHero(clanLeader, fief, true, true);
        }

        if (!ModSettings.AllClanMembersGetRevenue) return;

        MBReadOnlyList<Hero> heroes = clan.Heroes;
        for (int i = 0; i < heroes.Count; i++)
        {
            Hero clanMember = heroes[i];
            if (clanMember == clanLeader || !IsEligibleHero(clanMember)) continue;

            _membersWithFiefs.Add(clanMember);

            for (int f = 0; f < fiefs.Count; f++)
            {
                Town fief = fiefs[f];
                if (fief == null) continue;

                ApplyFiefDenarsBonusForHero(clanMember, fief, fief.IsCastle, false, true);
                ApplyVillageDenarsBonusForHero(clanMember, fief, false, true);
            }
        }
    }

    private void ProcessFieflessClan(Clan clan)
    {
        Hero? kingdomLeader = clan.Kingdom?.Leader;

        if (kingdomLeader == null || !kingdomLeader.IsKingdomLeader) return;
        if (kingdomLeader.Clan == null || kingdomLeader.Clan.Fiefs.Count == 0) return;

        _fieflessMembers.Clear();
        MBReadOnlyList<Hero> heroes = clan.Heroes;
        for (int i = 0; i < heroes.Count; i++)
        {
            if (IsEligibleHero(heroes[i])) _fieflessMembers.Add(heroes[i]);
        }

        if (_fieflessMembers.Count == 0) return;

        float relation = clan.Leader.GetRelation(kingdomLeader);
        float fieflessMultiplier = GetFieflessRevenueMultiplier(relation);

        if (fieflessMultiplier <= 0f) return;

        MBReadOnlyList<Town> fiefs = kingdomLeader.Clan.Fiefs;
        for (int f = 0; f < fiefs.Count; f++)
        {
            Town fief = fiefs[f];
            if (fief == null) continue;

            bool isCastle = fief.IsCastle;

            for (int m = 0; m < _fieflessMembers.Count; m++)
            {
                Hero fieflessClanMember = _fieflessMembers[m];
                bool isClanLeader = fieflessClanMember == clan.Leader;

                if (isClanLeader)
                    _leadersNoFiefs.Add(fieflessClanMember);
                else if (ModSettings.AllClanMembersGetRevenue)
                    _membersNoFiefs.Add(fieflessClanMember);
                else
                    continue;

                ApplyFiefDenarsBonusForHero(fieflessClanMember, fief, isCastle, isClanLeader, false, fieflessMultiplier);
                ApplyVillageDenarsBonusForHero(fieflessClanMember, fief, isClanLeader, false, fieflessMultiplier);
            }
        }
    }

    private float GetFieflessRevenueMultiplier(float relation)
    {
        if (relation <= Balance.RelationNoPayMax)
        {
            _fieflessRelNoPayClans++;
            return 0f;
        }

        if (relation <= Balance.RelationLowMax)
        {
            _fieflessRelMinus29To29Clans++;
            return ModSettings.Relation0RevenueMultiplier;
        }

        if (relation <= Balance.RelationMidMax)
        {
            _fieflessRel30To59Clans++;
            return ModSettings.Relation30RevenueMultiplier;
        }

        if (relation <= Balance.RelationHighMax)
        {
            _fieflessRel60To99Clans++;
            return ModSettings.Relation60RevenueMultiplier;
        }

        _fieflessRel100PlusClans++;
        return ModSettings.Relation100RevenueMultiplier;
    }

    private void ApplyFiefDenarsBonusForHero(Hero hero, Town town, bool isFiefACastle, bool isClanLeader, bool hasFief, float fieflessMult = 1f)
    {
        if (isFiefACastle ? !ModSettings.EnableAILordsCastlesRevenue : !ModSettings.EnableAILordsTownsRevenue) return;

        int basePayment = (int)(CalculateFiefDenarsPayment(town) * ConsiderLordsTradeSkill(hero));
        basePayment = (int)(basePayment * (isFiefACastle ? _currentDenarsRevenueMultiplierFromCastle : _currentDenarsRevenueMultiplierFromTown));

        int actualPayment = ProcessPaymentForHero(hero, basePayment, isFiefACastle, isClanLeader, hasFief, false, fieflessMult);
        UpdatePaymentAggregation(hero, actualPayment, isFiefACastle, isVillage: false);
    }

    private void ApplyVillageDenarsBonusForHero(Hero hero, Town fief, bool isClanLeader, bool hasFief, float fieflessMult = 1f)
    {
        if (!ModSettings.EnableAILordsVillagesRevenue) return;

        MBReadOnlyList<Village> villages = fief.Villages;
        for (int i = 0; i < villages.Count; i++)
        {
            int basePayment = (int)(CalculateVillageDenarsPayment(villages[i]) * ConsiderLordsTradeSkill(hero) * _currentDenarsRevenueMultiplierFromVillage);

            int actualPayment = ProcessPaymentForHero(hero, basePayment, false, isClanLeader, hasFief, true, fieflessMult);
            UpdatePaymentAggregation(hero, actualPayment, false, isVillage: true);
        }
    }

    private int ProcessPaymentForHero(Hero hero, int basePayment, bool isFiefACastle, bool isClanLeader, bool hasFief, bool isVillage, float fieflessMult = 1f)
    {
        int payment = basePayment;

        if (hero.Clan == Hero.MainHero.Clan) payment = (int)(payment * ModSettings.PlayerRevenueMultiplier);

        if (isClanLeader && hasFief)
        {
            _clanLeadersWithFiefsGotPaid += payment;
            if (hero == Hero.MainHero) CalculateHowMuchRevenuePlayerGets(payment, hero, isFiefACastle, hasFief, isVillage);
        }
        else if (!isClanLeader && hasFief)
        {
            payment = (int)(payment * _currentOtherSameClanMembersRevenueMultiplier);
            _clanMembersWithFiefsGotPaid += payment;
        }
        else if (isClanLeader && !hasFief)
        {
            payment = (int)(payment * fieflessMult * _currentFieflessClanLeaderRevenueMultiplier);
            _clanLeadersWithoutFiefsGotPaid += payment;
            if (hero == Hero.MainHero) CalculateHowMuchRevenuePlayerGets(payment, hero, isFiefACastle, hasFief, isVillage);
        }
        else
        {
            payment = (int)(payment * fieflessMult);
            _clanMembersWithoutFiefsGotPaid += payment;
        }

        if (!_dryRun && hero != Hero.MainHero) hero.ChangeHeroGold(payment);

        return payment;
    }

    private static void CalculateHowMuchRevenuePlayerGets(int payment, Hero hero, bool isFiefACastle, bool hasFief, bool isVillage)
    {
        PlayerTotalIncomeFromAllSources += payment;

        if (!hero.IsKingdomLeader && !hasFief)
        {
            PlayerTotalIncomeFromKingdomLeader += payment;
            return;
        }

        if (hasFief && !isVillage)
        {
            if (isFiefACastle)
                PlayerTotalIncomeFromCastles += payment;
            else
                PlayerTotalIncomeFromTowns += payment;
        }

        if (isVillage) PlayerTotalIncomeFromVillages += payment;
    }

    private void UpdatePaymentAggregation(Hero hero, int payment, bool isCastle, bool isVillage)
    {
        _paymentAgg.TryGetValue(hero, out PaymentAggregate agg);

        if (isVillage)
        {
            agg.VillageSum += payment;
            agg.VillagePays++;
        }
        else if (isCastle)
        {
            agg.CastleSum += payment;
            agg.CastlePays++;
        }
        else
        {
            agg.TownSum += payment;
            agg.TownPays++;
        }

        _paymentAgg[hero] = agg;
    }

    private static int CalculateFiefDenarsPayment(Town town)
    {
        if (town == null || town.IsUnderSiege) return 0;

        return (int)town.Prosperity / Balance.ProsperityDivisor;
    }

    private static int CalculateVillageDenarsPayment(Village village)
    {
        if (village == null || village.Settlement.IsRaided || village.Settlement.IsUnderRaid) return 0;

        return (int)village.Hearth / Balance.HearthDivisor;
    }

    private static float ConsiderLordsTradeSkill(Hero hero)
    {
        if (!ModSettings.ConsiderLordsTradeSkill) return 1f;

        int tradeSkillValue = hero.GetSkillValue(DefaultSkills.Trade);
        return 1f + (tradeSkillValue / Balance.TradeSkillDivisor);
    }
}
