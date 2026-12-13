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
        /// <summary>Samples on the UI thread; file I/O runs in one background worker with no backlog.</summary>
        void Send(Application::DocumentSession^ session);
    private:
        String^ path_;
        String^ id_;
        String^ status_;
        Int64 sequence_;
        bool disposed_;
        BackgroundWorker^ worker_;
        void Write(Object^ sender, DoWorkEventArgs^ e);
        void Written(Object^ sender, RunWorkerCompletedEventArgs^ e);
    };
}}
