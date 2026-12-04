// Odyssey Unreal adapter: OdysseySDKModule.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "Modules/ModuleManager.h"
class FOdysseySDKModule : public IModuleInterface
{
public:
    /** Disables dynamic module reload; restart the editor after rebuilding the plugin. */
    virtual bool SupportsDynamicReloading() override { return false; }
};
IMPLEMENT_MODULE(FOdysseySDKModule, OdysseySDK)
