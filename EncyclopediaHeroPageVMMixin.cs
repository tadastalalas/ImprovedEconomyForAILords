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
            IncomeText = new TextObject("{=IEFAIL_f8bJuu}Improved Economy Income").ToString();
            IncomeInfo.Clear();

            IsIncomeVisible = _hero is not null && !_hero.IsNotable && !_hero.IsWanderer && _hero.Clan is { IsBanditFaction: false };
            if (_hero is null || ViewModel is null || !IsIncomeVisible)
                return;

            ImprovedEconomyForAILordsBehavior? behavior = Campaign.Current?.GetCampaignBehavior<ImprovedEconomyForAILordsBehavior>();
            TextObject heroIncomeHeader = new("{=IEFAIL_Rk2wHb}Daily Hero Income:");

            if (behavior != null && behavior.HeroIncomeTotal.TryGetValue(_hero, out string heroIncome))
            {
                TextObject value = new("{=IEFAIL_ys0YLH}{heroIncome} denars");
                value.SetTextVariable("heroIncome", heroIncome);
                IncomeInfo.AddPair(heroIncomeHeader, value);
            }
            else
                IncomeInfo.AddPair(heroIncomeHeader, new TextObject("{=IEFAIL_Xywr4F}0 denars"));
        }
    }
}