using TaleWorlds.Localization;

namespace ImprovedEconomyForAILords.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Clan income tooltip
    public static readonly TextObject IncomeFromKingdomLeader = new(Ids.IncomeFromKingdomLeader);
    public static readonly TextObject IncomeFromTowns = new(Ids.IncomeFromTowns);
    public static readonly TextObject IncomeFromCastles = new(Ids.IncomeFromCastles);
    public static readonly TextObject IncomeFromVillages = new(Ids.IncomeFromVillages);
    public static readonly TextObject IncomeFromArena = new(Ids.IncomeFromArena);
    #endregion

    #region Encyclopedia
    public static readonly TextObject ImprovedEconomyIncome = new(Ids.ImprovedEconomyIncome);
    public static readonly TextObject DailyHeroIncome = new(Ids.DailyHeroIncome);
    public static readonly TextObject DailyClanIncome = new(Ids.DailyClanIncome);
    public static readonly TextObject ZeroDenars = new(Ids.ZeroDenars);

    internal static TextObject HeroIncomeDenars(string heroIncome) => new TextObject(Ids.HeroIncomeDenars).SetTextVariable("heroIncome", heroIncome);

    internal static TextObject ClanIncomeDenars(string clanIncome) => new TextObject(Ids.ClanIncomeDenars).SetTextVariable("clanIncome", clanIncome);
    #endregion

    #region Player kingdom messages
    internal static TextObject KingdomSummaryHeader(TextObject kingdom) => new TextObject(Ids.KingdomSummaryHeader).SetTextVariable("KINGDOM", kingdom);

    internal static TextObject LordEarned(TextObject hero, int total, int towns, int castles, int villages) => new TextObject(Ids.LordEarned)
        .SetTextVariable("HERO", hero)
        .SetTextVariable("TOTAL", total)
        .SetTextVariable("TOWNS", towns)
        .SetTextVariable("CASTLES", castles)
        .SetTextVariable("VILLAGES", villages);

    internal static TextObject KingdomTotalIncome(int amount) => new TextObject(Ids.KingdomTotalIncome).SetTextVariable("AMOUNT", amount);

    internal static TextObject AverageIncomePerLord(int amount) => new TextObject(Ids.AverageIncomePerLord).SetTextVariable("AMOUNT", amount);

    internal static TextObject HighestEarningLord(TextObject hero, int amount) => new TextObject(Ids.HighestEarningLord).SetTextVariable("HERO", hero).SetTextVariable("AMOUNT", amount);

    internal static TextObject NoLordsWithIncome(TextObject kingdom) => new TextObject(Ids.NoLordsWithIncome).SetTextVariable("KINGDOM", kingdom);

    internal static TextObject ArenaChampionsHeader(TextObject kingdom) => new TextObject(Ids.ArenaChampionsHeader).SetTextVariable("KINGDOM", kingdom);

    internal static TextObject ArenaRankEntry(int rank, TextObject hero, int points) => new TextObject(Ids.ArenaRankEntry)
        .SetTextVariable("RANK", rank)
        .SetTextVariable("HERO", hero)
        .SetTextVariable("POINTS", points);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=IEFAIL_WO2gdm}Improved Economy For AI Lords";

        public const string GroupMain = "{=IEFAIL_BTTEQa}Main Settings";
        public const string EnableThisModification = "{=IEFAIL_3IXOnv}Enable This Modification";
        public const string EnableThisModificationHint = "{=IEFAIL_dn5p7T}Enable this modification. [Default: true]";
        public const string EnablePlayerRevenue = "{=IEFAIL_4owJ8r}Enable Player Revenue";
        public const string EnablePlayerRevenueHint = "{=IEFAIL_KWLmkq}Enable revenue for Player Lords. [Default: true]";
        public const string PlayerRevenueMultiplier = "{=IEFAIL_gBadtv}Player Revenue Multiplier";
        public const string PlayerRevenueMultiplierHint = "{=IEFAIL_zOjwvh}Multiplier for player clan revenue. Lower values reduce player income. [Default: 0.30]";
        public const string EnableAILordsTownsRevenue = "{=IEFAIL_K3lo31}Enable AI Lords' Towns Revenue";
        public const string EnableAILordsTownsRevenueHint = "{=IEFAIL_uO5Akt}Enable towns revenue for AI Lords. [Default: true]";
        public const string DenarsRevenueMultiplierFromTown = "{=IEFAIL_qNOLon}Town Denar Revenue Multiplier";
        public const string DenarsRevenueMultiplierFromTownHint = "{=IEFAIL_hxX9ri}Multiplier for town prosperity income. If set to the default value of 1.00, AI Lords’ income will match the description on the Nexus page. [Default: 1.00]";
        public const string EnableAILordsCastlesRevenue = "{=IEFAIL_5mR3zp}Enable AI Lords' Castles Revenue";
        public const string EnableAILordsCastlesRevenueHint = "{=IEFAIL_lACQz8}Enable castles revenue for AI Lords. [Default: true]";
        public const string DenarsRevenueMultiplierFromCastle = "{=IEFAIL_Be1Tts}Castle Denar Revenue Multiplier";
        public const string DenarsRevenueMultiplierFromCastleHint = "{=IEFAIL_xE4L22}Multiplier for castle prosperity income. [Default: 1.00]";
        public const string EnableAILordsVillagesRevenue = "{=IEFAIL_fBmPe5}Enable AI Lords' Villages Revenue";
        public const string EnableAILordsVillagesRevenueHint = "{=IEFAIL_8wrURV}Enable villages revenue for AI Lords. [Default: true]";
        public const string DenarsRevenueMultiplierFromVillage = "{=IEFAIL_FOjwIB}Village Denar Revenue Multiplier";
        public const string DenarsRevenueMultiplierFromVillageHint = "{=IEFAIL_ydjRvC}Multiplier for village hearth income. If set to the default value of 1.00, AI Lords’ income will match the description on the Nexus page. [Default: 1.00]";
        public const string ConsiderLordsTradeSkill = "{=IEFAIL_BoPM3k}Consider Lords' Trade Skill";
        public const string ConsiderLordsTradeSkillHint = "{=IEFAIL_OAoKcv}Enable this to consider Lords' trade skill when calculating revenue. For example Trade skill of 75 will increase revenue by 37%. [Default: false]";

        public const string GroupOtherClanMembers = "{=IEFAIL_zVBpU2}Other Members Of The Same Clan Settings";
        public const string AllClanMembersGetRevenue = "{=IEFAIL_wwfNzO}Other Clan Members Get Revenue";
        public const string AllClanMembersGetRevenueHint = "{=IEFAIL_T1H7z0}When this option is enabled all other clan members (not even clan leader) will get revenue. [Default: true]";
        public const string OtherSameClanMembersRevenueMultiplier = "{=IEFAIL_8urE1P}Other Clan Members Revenue Percentage";
        public const string OtherSameClanMembersRevenueMultiplierHint = "{=IEFAIL_4703gl}All other clan members' revenue percentage. Default is 20% of what clan leader gets. [Default: 0.20]";

        public const string GroupFieflessClans = "{=IEFAIL_KPSPjv}Other Clans With No Fiefs Settings";
        public const string ClansWithNoFiefsGetsAShareOfRevenue = "{=IEFAIL_LCRAH6}Clans With No Fiefs Gets A Share Of Revenue";
        public const string ClansWithNoFiefsGetsAShareOfRevenueHint = "{=IEFAIL_1AyhZy}Other clans with no fiefs will earn revenue based on the relationship with the kingdom leader and fiefless clan leader. [Default: true]";
        public const string Relation0RevenueMultiplier = "{=IEFAIL_c9l9FN}0 Relation Revenue Percentage";
        public const string Relation0RevenueMultiplierHint = "{=IEFAIL_JoAUXL}Fiefless Clans' members revenue percentage when fiefless clan's leader has relation of 0 with the kingdom leader. [Default: 0.05]";
        public const string Relation30RevenueMultiplier = "{=IEFAIL_VUVXkB}30 Relation Revenue Percentage";
        public const string Relation30RevenueMultiplierHint = "{=IEFAIL_6osLoj}Fiefless Clans' members revenue percentage when fiefless clan's leader has relation of 30 with the kingdom leader. [Default: 0.10]";
        public const string Relation60RevenueMultiplier = "{=IEFAIL_9yKPTN}60 Relation Revenue Percentage";
        public const string Relation60RevenueMultiplierHint = "{=IEFAIL_q47Ow6}Fiefless Clans' members revenue percentage when fiefless clan's leader has relation of 60 with the kingdom leader. [Default: 0.15]";
        public const string Relation100RevenueMultiplier = "{=IEFAIL_WbnLkQ}100 Relation Revenue Percentage";
        public const string Relation100RevenueMultiplierHint = "{=IEFAIL_iV7jf9}Fiefless Clans' members revenue percentage when fiefless clan's leader has relation of 100 with the kingdom leader. [Default: 0.20]";
        public const string FieflessClanLeaderRevenueMultiplier = "{=IEFAIL_VTwptk}How Much More Percentage Clan Leader Will Get";
        public const string FieflessClanLeaderRevenueMultiplierHint = "{=IEFAIL_pGAU00}Fiefless Clan leader revenue percentage added after above relationship percentages are calculated. In default setting fiefless clan leader will earn 50% more than other his clan members. [Default: 1.50]";

        public const string GroupArenaRevenue = "{=IEFAIL_IijmV5}Arena Revenue Settings";
        public const string EnableArenaRevenue = "{=IEFAIL_h8Whk3}Enable Arena Revenue";
        public const string EnableArenaRevenueHint = "{=IEFAIL_yWOIIP}Enable arena tournament leaderboard revenue for everyone, Player and AI Lords alike, without discrimination. Every week 12 (by default) most distinguished heroes will get monetary rewards based on their rankings and adjusted number below. [Default: true]";
        public const string ArenaBaseReward = "{=IEFAIL_LWsF6y}Arena Base Reward";
        public const string ArenaBaseRewardHint = "{=IEFAIL_v7Fo3j}Base reward for arena top leaderboard members. First place gets 2x this amount, 12th place gets 0.4x. [Default: 12460]";
        public const string ArenaLeaderboardCount = "{=IEFAIL_AMlJaO}Arena Leaderboard Count";
        public const string ArenaLeaderboardCountHint = "{=IEFAIL_ePuYiy}Number of arena leaderboard members to reward (from 3 to 30). [Default: 12]";

        public const string GroupTowns = "{=IEFAIL_udRISV}Towns Settings";
        public const string EnableTownsDenarsIncrease = "{=IEFAIL_V4JjrL}Enable Towns Denars Increase";
        public const string EnableTownsDenarsIncreaseHint = "{=IEFAIL_uEtPPL}Enable towns denars increase. Towns denars will be increased based on village's hearth. Formula: Vanilla amount (1000 denars) + hearth level (for example 243) = 1243 daily village denars. [Default: true]";

        public const string GroupBuildingBoost = "{=IEFAIL_RwvFU8}Building Boost Settings";
        public const string EnableAILordsBuildingBoost = "{=IEFAIL_G84W1z}Enable AI Lords' Building Boost";
        public const string EnableAILordsBuildingBoostHint = "{=IEFAIL_odBTq0}Enable automatic building boost for AI lords' settlements. [Default: true]";
        public const string AILordsBuildingBoostMultiplier = "{=IEFAIL_KhxdZq}AI Lords Building Boost Multiplier";
        public const string AILordsBuildingBoostMultiplierHint = "{=IEFAIL_EITu0G}Multiplier for AI lords' building construction speed. Higher values mean faster building construction. [Default: 1.50]";
        public const string AILordsInvestmentPercentage = "{=IEFAIL_rjeGzF}Denars In Percent AI Clan Lord Will Invest For Buildings Boost";
        public const string AILordsInvestmentPercentageHint = "{=IEFAIL_f775tL}Percentage of AI clan lord's gold they will invest in building boosts (0.0 = none, 100.0 = all gold). [Default: 10.0]";

        public const string GroupPlayerLogging = "{=IEFAIL_cB54lB}Player Logging";
        public const string EnablePlayerRelevantLogging = "{=IEFAIL_6UGGcL}Enable Player-Relevant Logging";
        public const string EnablePlayerRelevantLoggingHint = "{=IEFAIL_Ju7EwW}Show logs relevant to the player's kingdom. [Default: false]";

        public const string GroupTechnical = "{=IEFAIL_ADa3ys}Technical Settings";
        public const string LoggingEnabled = "{=IEFAIL_BM0QvR}Logging For Debugging";
        public const string LoggingEnabledHint = "{=IEFAIL_qAsIl8}Writes debug details to a log file in the mod's logs folder (English only). [Default: disabled]";
        #endregion

        #region Clan income tooltip
        public const string IncomeFromKingdomLeader = "{=IEFAIL_ZZHU48}Improved Economy income from Kingdom Leader";
        public const string IncomeFromTowns = "{=IEFAIL_8AYbs7}Improved Economy income from Towns";
        public const string IncomeFromCastles = "{=IEFAIL_Nfc05L}Improved Economy income from Castles";
        public const string IncomeFromVillages = "{=IEFAIL_KYa6V7}Improved Economy income from Villages";
        public const string IncomeFromArena = "{=IEFAIL_IK5Yhc}Improved Economy income from Arena";
        #endregion

        #region Encyclopedia
        public const string ImprovedEconomyIncome = "{=IEFAIL_f8bJuu}Improved Economy Income";
        public const string DailyHeroIncome = "{=IEFAIL_Rk2wHb}Daily Hero Income:";
        public const string HeroIncomeDenars = "{=IEFAIL_ys0YLH}{heroIncome} denars";
        public const string ZeroDenars = "{=IEFAIL_Xywr4F}0 denars";
        public const string DailyClanIncome = "{=IEFAIL_wTWtND}Daily Clan Income:";
        public const string ClanIncomeDenars = "{=IEFAIL_8zEqGF}{clanIncome} denars";
        #endregion

        #region Player kingdom messages
        public const string KingdomSummaryHeader = "{=IEFAIL_AKgSmcQ}--- {KINGDOM} Kingdom Summary ---";
        public const string LordEarned = "{=IEFAIL_UCrZzeq}{HERO} earned {TOTAL} denars (Towns: {TOWNS}, Castles: {CASTLES}, Villages: {VILLAGES})";
        public const string KingdomTotalIncome = "{=IEFAIL_9D8zn0y}Total kingdom clans lords income: {AMOUNT} denars";
        public const string AverageIncomePerLord = "{=IEFAIL_0sIc3ch}Average income per lord: {AMOUNT} denars";
        public const string HighestEarningLord = "{=IEFAIL_XhHGJVK}Highest earning lord: {HERO} with {AMOUNT} denars";
        public const string NoLordsWithIncome = "{=IEFAIL_ZXRpgqQ}No lords with income found in {KINGDOM}";
        public const string ArenaChampionsHeader = "{=IEFAIL_k3LeoVt}--- {KINGDOM} Arena Champions ---";
        public const string ArenaRankEntry = "{=IEFAIL_bSo9xyd}Rank {RANK}: {HERO} - {POINTS} points";
        #endregion
    }
}
