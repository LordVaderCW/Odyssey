// Odyssey SDK: OdysseySDKEditor.Build.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using UnrealBuildTool;
/// <summary>Defines the Unreal editor module's build dependencies for the Odyssey tools panel and asset import.</summary>
public class OdysseySDKEditor : ModuleRules
{
    /// <summary>Initializes a new instance of <c>OdysseySDKEditor</c>.</summary>
    /// <param name="Target">The target value.</param>
    public OdysseySDKEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PrivateDependencyModuleNames.AddRange(new[] {
            "Core", "CoreUObject", "Engine", "OdysseySDK", "OdysseyDNANodes", "Slate", "SlateCore",
            "UnrealEd", "ToolMenus", "AssetTools", "Settings", "Projects", "DesktopPlatform", "JsonUtilities", "LiveLinkInterface", "AnimGraph", "BlueprintGraph", "KismetCompiler", "Kismet",
            "MetaHumanLocalLiveLinkSource", "MetaHumanPipelineCore", "MetaHumanCoreTech", "Media", "MediaUtils", "MediaAssets",
            "ContentBrowser", "ContentBrowserData", "PropertyEditor", "Json", "InputCore", "AssetRegistry", "InterchangeCore", "InterchangeEngine", "InterchangePipelines", "RigLogicModule", "ControlRig", "MetaHumanCharacter", "MetaHumanCharacterEditor", "MetaHumanCharacterPalette", "ImageCore", "HairStrandsCore", "AppFramework", "RenderCore", "RHI", "ChaosClothAssetEngine", "ChaosOutfitAssetEngine", "DataflowEngine"
        });
        if (Target.Platform == UnrealTargetPlatform.Win64)
        {
            PublicSystemLibraries.AddRange(new[] { "mfplat.lib", "mfreadwrite.lib", "mfuuid.lib", "ole32.lib", "strmiids.lib", "dxgi.lib", "d3d11.lib", "gdi32.lib", "user32.lib" });
        }
    }
}
