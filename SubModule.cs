using Bannerlord.UIExtenderEx;
using HarmonyLib;
using ImprovedEconomyForAILords.Behaviors;
using ImprovedEconomyForAILords.Core;
using ImprovedEconomyForAILords.Diagnostics;
using ImprovedEconomyForAILords.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace ImprovedEconomyForAILords
{
    public class SubModule : MBSubModuleBase
    {
        private readonly UIExtender _extender = new(ModInfo.ModuleId);
        private readonly Harmony _harmony = new(ModInfo.ModuleId);
        private bool _patched;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            McmBridge.Load();

            _extender.Register(typeof(SubModule).Assembly);
            _extender.Enable();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            if (!_patched)
            {
                // Mono (Linux/Proton) runs the static constructor of a patched type; one that needs GameTexts would fail in OnSubModuleLoad, where the texts are not ready.
                // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack.
                _harmony.PatchAll(typeof(SubModule).Assembly);
                _patched = true;
            }

            if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
            ModSettings.Reload();
            CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
            campaignGameStarter.AddBehavior(new ImprovedEconomyForAILordsBehavior());
            IEFAILClanFinanceModel clanFinanceModel = new();
            campaignGameStarter.AddModel(clanFinanceModel);
            IefailLog.Debug($"IEFAILClanFinanceModel wraps {clanFinanceModel.BaseModelTypeName}");
            IEFAILBuildingConstructionModel buildingConstructionModel = new();
            campaignGameStarter.AddModel(buildingConstructionModel);
            IefailLog.Debug($"IEFAILBuildingConstructionModel wraps {buildingConstructionModel.BaseModelTypeName}");
        }

        public override void OnGameEnd(Game game)
        {
            ImprovedEconomyForAILordsBehavior? behavior = Campaign.Current?.GetCampaignBehavior<ImprovedEconomyForAILordsBehavior>();
            if (behavior != null)
            {
                CampaignEvents.DailyTickEvent.ClearListeners(behavior);
                CampaignEvents.WeeklyTickEvent.ClearListeners(behavior);
            }

            base.OnGameEnd(game);
        }
    }
}
