using UnrealBuildTool;
public class OdysseySDKEditor : ModuleRules
{
    public OdysseySDKEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PrivateDependencyModuleNames.AddRange(new[] {
            "Core", "CoreUObject", "Engine", "OdysseySDK", "Slate", "SlateCore",
            "UnrealEd", "ToolMenus", "AssetTools", "Settings", "Projects"
        });
    }
}
