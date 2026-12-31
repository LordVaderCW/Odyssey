// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include <windows.h>
#include <dwmapi.h>
#include <cmath>
#pragma comment(lib,"dwmapi.lib")

// Anchor compatible 60/120 Hz desktops to the same QPC epoch as Stopwatch.
// The scheduler still works independently on other or remote displays.
double PlaybackDeadline(double now,double targetPeriod)
{
    DWM_TIMING_INFO info{};
    info.cbSize=sizeof(info);
    if(FAILED(DwmGetCompositionTimingInfo(nullptr,&info))||!info.qpcRefreshPeriod||!info.qpcVBlank)
        return now+targetPeriod;
    double refresh=static_cast<double>(info.qpcRefreshPeriod);
    double ratio=targetPeriod/refresh;
    if(ratio<.99||std::abs(std::round(ratio)-ratio)>.01)
        return now+targetPeriod;
    double origin=static_cast<double>(info.qpcVBlank);
    // Start just after vertical blank, leaving most of a refresh for the GPU.
    return origin+(std::ceil((now-origin)/refresh)+.05)*refresh;
}
