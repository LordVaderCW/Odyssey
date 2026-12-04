using UnrealBuildTool;
using System.IO;

public class OdysseySDK : ModuleRules
{
    public OdysseySDK(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new[] { "Core", "CoreUObject", "Engine", "DeveloperSettings" });
        PrivateDependencyModuleNames.AddRange(new[] { "Json", "Projects" });
        string Host = Path.Combine(PluginDirectory, "Binaries", "ThirdParty", "Odyssey");
        if (Directory.Exists(Host))
            foreach (string File in Directory.GetFiles(Host, "*", SearchOption.AllDirectories))
                RuntimeDependencies.Add(File, StagedFileType.NonUFS);
    }
}
