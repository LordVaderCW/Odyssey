// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using UnrealBuildTool;
public class OdysseyDNANodes : ModuleRules
{
    public OdysseyDNANodes(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage=PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new[]{"Core","CoreUObject","Engine","OdysseySDK","AnimGraph","BlueprintGraph"});
        PrivateDependencyModuleNames.AddRange(new[]{"UnrealEd","KismetCompiler","PropertyEditor","Slate","SlateCore"});
    }
}
