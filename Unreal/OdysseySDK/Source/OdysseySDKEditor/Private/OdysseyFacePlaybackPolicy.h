// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
/** Keeps this external preview realtime during UI interactions and while another application has focus.
 * Scoped to open preview windows; never writes the user's editor preferences. */
class FOdysseyFacePlaybackPolicy
{
public:
    FOdysseyFacePlaybackPolicy();
    ~FOdysseyFacePlaybackPolicy();
    void SetFrameRate(int FPS);
    FOdysseyFacePlaybackPolicy(const FOdysseyFacePlaybackPolicy&)=delete;
    FOdysseyFacePlaybackPolicy& operator=(const FOdysseyFacePlaybackPolicy&)=delete;
};
