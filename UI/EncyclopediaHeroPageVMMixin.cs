using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using ImprovedEconomyForAILords.Behaviors;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;

namespace ImprovedEconomyForAILords.UI;

// IEFAIL-FEATURE: Encyclopedia hero page shows the hero's daily Improved Economy income (hidden for notables, wanderers, clanless and bandit heroes) | gate: always
[ViewModelMixin(nameof(EncyclopediaHeroPageVM.RefreshValues), true)]
public class EncyclopediaHeroPageVMMixin : BaseViewModelMixin<EncyclopediaHeroPageVM>
{
    private readonly Hero? _hero;
    private string _incomeText = "";
    private bool _isIncomeVisible;

    public EncyclopediaHeroPageVMMixin(EncyclopediaHeroPageVM vm) : base(vm)
    {
        _hero = vm.Obj as Hero;
        IncomeInfo = new MBBindingList<StringPairItemVM>();
    }

    [DataSourceProperty]
    public string IncomeText
    {
        get => _incomeText;
        set
        {
            if (value == _incomeText) return;
            _incomeText = value;
            OnPropertyChangedWithValue(value, nameof(IncomeText));
        }
    }

    [DataSourceProperty]
    public MBBindingList<StringPairItemVM> IncomeInfo { get; set; }

    [DataSourceProperty]
    public bool IsIncomeVisible
    {
        get => _isIncomeVisible;
        set
        {
            if (value == _isIncomeVisible) return;
            _isIncomeVisible = value;
            OnPropertyChangedWithValue(value, nameof(IsIncomeVisible));
        }
    }

    public override void OnRefresh()
    {
        IncomeText = Texts.ImprovedEconomyIncome.ToString();
        IncomeInfo.Clear();

        IsIncomeVisible = _hero is not null && !_hero.IsNotable && !_hero.IsWanderer && _hero.Clan is { IsBanditFaction: false };
        if (_hero is null || ViewModel is null || !IsIncomeVisible)
            return;

        ImprovedEconomyForAILordsBehavior? behavior = Campaign.Current?.GetCampaignBehavior<ImprovedEconomyForAILordsBehavior>();

        if (behavior != null && behavior.HeroIncomeTotal.TryGetValue(_hero, out string heroIncome))
            IncomeInfo.AddPair(Texts.DailyHeroIncome, Texts.HeroIncomeDenars(heroIncome));
        else
            IncomeInfo.AddPair(Texts.DailyHeroIncome, Texts.ZeroDenars);
    }
}
