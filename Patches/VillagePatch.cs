using HarmonyLib;
using ImprovedEconomyForAILords.Core;
using TaleWorlds.CampaignSystem.Settlements;

namespace ImprovedEconomyForAILords.Patches;

// IEFAIL-FEATURE: Villages get extra daily denars equal to their hearth | gate: setting:EnableTownsDenarsIncrease | Postfix: adds gold after vanilla's daily village gold top-up
[HarmonyPatch(typeof(Village), "DailyTick")]
internal class VillagePatch
{
    private static void Postfix(Village __instance)
    {
        if (!ModSettings.EnableThisModification || !ModSettings.EnableTownsDenarsIncrease) return;
        if (__instance?.Settlement == null) return;

        __instance.ChangeGold((int)__instance.Hearth);
    }
}
