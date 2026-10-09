using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.UIExtenderEx.Attributes;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using Bannerlord.UIExtenderEx.ViewModels;
using MCM.Common;

namespace ImprovedEconomyForAILords
{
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
            IncomeText = new TextObject("{=IEFAIL_f8bJuu}Improved Economy Income").ToString();
            IncomeInfo.Clear();

            if (_clan is null || ViewModel is null)
                return;

            var behavior = Campaign.Current?.GetCampaignBehavior<ImprovedEconomyForAILordsBehavior>();

            TextObject clanIncomeHeader = new("{=IEFAIL_wTWtND}Daily Clan Income:");
            if (behavior != null && behavior.ClanIncomeTotal.TryGetValue(_clan, out string clanIncome))
            {
                TextObject value = new("{=IEFAIL_8zEqGF}{clanIncome} denars");
                value.SetTextVariable("clanIncome", clanIncome);
                IncomeInfo.AddPair(clanIncomeHeader, value);
            }
            else
                IncomeInfo.AddPair(clanIncomeHeader, new TextObject("{=IEFAIL_Xywr4F}0 denars"));
        }
    }
}