// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class SDockTab;
/** Creates dockable native shaded/topology views driven by a local Odyssey frame file. */
TSharedRef<SDockTab> CreateOdysseyFacePreviewTab(const FString& FrameFile, const FString& MeshPath);
/** Opens an optional authoring project in the active DNA tab. */
bool OpenOdysseyDNAProject(const FString& ProjectFile);
/** An explicit desktop reconnect restores live speech over a saved animation. */
void ResumeOdysseyLipSyncStream();
