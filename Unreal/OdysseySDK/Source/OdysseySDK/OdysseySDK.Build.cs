// Odyssey SDK: OdysseySDK.Build.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using UnrealBuildTool;
using System.IO;

/// <summary>Defines Unreal build dependencies and stages the Odyssey terminal files as non-UFS runtime dependencies.</summary>
public class OdysseySDK : ModuleRules
{
    /// <summary>Initializes a new instance of <c>OdysseySDK</c>.</summary>
    /// <param name="Target">The target value.</param>
    public OdysseySDK(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new[] { "Core", "CoreUObject", "Engine", "DeveloperSettings", "AnimGraphRuntime" });
        PrivateDependencyModuleNames.AddRange(new[] { "Json", "Projects" });
        string Host = Path.Combine(PluginDirectory, "Binaries", "ThirdParty", "Odyssey");
        if (Directory.Exists(Host))
            foreach (string File in Directory.GetFiles(Host, "*", SearchOption.AllDirectories))
                RuntimeDependencies.Add(File, StagedFileType.NonUFS);
    }
}
