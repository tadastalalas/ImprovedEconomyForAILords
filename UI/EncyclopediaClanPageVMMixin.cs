using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using ImprovedEconomyForAILords.Behaviors;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;

namespace ImprovedEconomyForAILords.UI;

// IEFAIL-FEATURE: Encyclopedia clan page shows the clan's daily Improved Economy income | gate: always
[ViewModelMixin(nameof(EncyclopediaClanPageVM.RefreshValues), true)]
public class EncyclopediaClanPageVMMixin : BaseViewModelMixin<EncyclopediaClanPageVM>
{
    private readonly Clan? _clan;

    public EncyclopediaClanPageVMMixin(EncyclopediaClanPageVM vm) : base(vm)
    {
        _clan = vm.Obj as Clan;
        IncomeInfo = new MBBindingList<StringPairItemVM>();
    }

    private string _incomeText = "";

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

    public override void OnRefresh()
    {
        IncomeText = Texts.ImprovedEconomyIncome.ToString();
        IncomeInfo.Clear();

        if (_clan is null || ViewModel is null)
            return;

        ImprovedEconomyForAILordsBehavior? behavior = Campaign.Current?.GetCampaignBehavior<ImprovedEconomyForAILordsBehavior>();

        if (behavior != null && behavior.ClanIncomeTotal.TryGetValue(_clan, out string clanIncome))
            IncomeInfo.AddPair(Texts.DailyClanIncome, Texts.ClanIncomeDenars(clanIncome));
        else
            IncomeInfo.AddPair(Texts.DailyClanIncome, Texts.ZeroDenars);
    }
}
