// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../Application/DocumentSession.h"
using namespace System;
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Unreal {
    /// <summary>Bounded asynchronous local curve stream; no Unreal dependency enters the SDK.</summary>
    public ref class FacePreviewBridge sealed
    {
    public:
        FacePreviewBridge();
        ~FacePreviewBridge();
        /// <summary>Atomic frame file passed to the native Unreal preview.</summary>
        property String^ FramePath { String^ get() { return path_; } }
        /// <summary>Last acknowledged native preview status, or a local transport error.</summary>
        property String^ Status { String^ get() { return status_; } }
        /// <summary>True only while the native preview has recently acknowledged a ready head.</summary>
        property bool ReadyForPlayback { bool get() { return ready_ && acknowledged_>=requested_ && (DateTime::UtcNow-acknowledged_).TotalSeconds<=3; } }
        /// <summary>Requests opening or activating the native tab, even when its editor process already exists.</summary>
        void RequestOpen();
        /// <summary>Samples on the UI thread; file I/O runs in one background worker with no backlog.</summary>
        void Send(Application::DocumentSession^ session);
        /// <summary>Adjacent timed speech poses for deterministic native transition blending; null for gaps or absent timing.</summary>
        static System::Collections::Generic::Dictionary<String^,Object^>^ Transition(Application::DocumentSession^ session);
    private:
        String^ path_;
        String^ id_;
        String^ status_;
        Int64 sequence_;
        bool disposed_;
        bool ready_;
        DateTime acknowledged_;
        DateTime requested_;
        BackgroundWorker^ worker_;
        void Write(Object^ sender, DoWorkEventArgs^ e);
        void Written(Object^ sender, RunWorkerCompletedEventArgs^ e);
    };
}}
