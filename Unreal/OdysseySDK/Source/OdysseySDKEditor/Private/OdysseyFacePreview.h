// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class SDockTab;
/** Creates dockable native shaded/topology views driven by a local Odyssey frame file. */
TSharedRef<SDockTab> CreateOdysseyFacePreviewTab(const FString& FrameFile, const FString& MeshPath);
