using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace ImprovedEconomyForAILords.UI;

[PrefabExtension("EncyclopediaClanPage", "descendant::ListPanel[@Id='Leader']")]
public class ClanIncomePrefabExtension : PrefabExtensionInsertPatch
{
    public override InsertType Type => InsertType.Append;

    [PrefabExtensionFileName(true)]
    public string File => "ClanPageIncomePatch";
}
