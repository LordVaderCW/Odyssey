// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../Application/DocumentSession.h"
#include "FaceFeedback.h"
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
        /// <summary>Reconnects to a running editor's existing endpoint without rebuilding its preview.</summary>
        void Connect(String^ framePath);
        /// <summary>Finds an interactive Unreal editor for this exact project, including editors started externally.</summary>
        static System::Diagnostics::Process^ FindEditor(String^ project, String^% framePath);
        /// <summary>Resolves the stream endpoint only when the Windows command line names this exact project.</summary>
        static bool TryEditorEndpoint(String^ commandLine, String^ project, String^% framePath);
        /// <summary>Captures immutable inputs; evaluation, serialization and I/O share one bounded worker.</summary>
        void Send(Application::DocumentSession^ session);
        property FaceFeedback^ Feedback {FaceFeedback^ get(){return feedback_;}}
        /// <summary>Adjacent timed speech poses for deterministic native transition blending; null for gaps or absent timing.</summary>
        static System::Collections::Generic::Dictionary<String^,Object^>^ Transition(Application::DocumentSession^ session);
    private:
        static System::Collections::Generic::Dictionary<String^,Object^>^ TransitionHeader(Application::DocumentSession^ session);
        static void SampleTransition(Application::PreviewSample^ sample,System::Collections::Generic::Dictionary<String^,Object^>^ transition);
        String^ path_;
        String^ id_;
        String^ status_;
        Int64 sequence_;
        Int64 requestedSequence_,minimumSource_;
        double previousSeconds_;
        Object^ previousAnimation_;
        DateTime lastFeedbackWrite_,lastStatusWrite_,lastMemory_,lastSnapshot_,nextStatusCheck_;
        IntPtr mapping_,slots_;
        int returnStamp_;
        void CloseFrames();
        String^ Exchange(String^ frame);
        String^ lastEndpoint_;
        System::Collections::Generic::Dictionary<String^,Object^>^ cachedStatus_;
        bool disposed_;
        bool ready_;
        DateTime acknowledged_;
        DateTime requested_;
        BackgroundWorker^ worker_;
        array<Object^>^ pending_;
        FaceFeedback^ feedback_;
        void Write(Object^ sender, DoWorkEventArgs^ e);
        void Written(Object^ sender, RunWorkerCompletedEventArgs^ e);
    };
}}
