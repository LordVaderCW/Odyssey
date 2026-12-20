// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "FacePreviewBridge.h"
namespace OdysseyLipSync { namespace Unreal {
    /// <summary>Application-wide preview configuration; retains the original settings file.</summary>
    public ref class PreviewSettings sealed {
    public:
        PreviewSettings();
        PreviewSettings(String^ path);
        property String^ Editor;
        property String^ Project;
        property String^ Mesh;
        property String^ LoadWarning;
        void Validate();
        void Save();
        PreviewSettings^ Copy();
    private:
        String^ path_;
        void Load();
    };

    /// <summary>Owns the Unreal connection independently of any window.</summary>
    public ref class PreviewController sealed {
    public:
        PreviewController(Application::DocumentSession^ session, PreviewSettings^ settings);
        ~PreviewController();
        void LaunchPreview();
        void Update();
        property PreviewSettings^ Settings;
        property bool Busy {bool get(){return worker_->IsBusy;}}
        property bool Active {bool get(){return active_;}}
        /// <summary>Read-only diagnostics for end-to-end native acknowledgement tests.</summary>
        property String^ FramePath {String^ get(){return bridge_->FramePath;}}
        property FaceFeedback^ Feedback {FaceFeedback^ get(){return bridge_->Feedback;}}
        property int EditorProcessId {int get(){return process_==nullptr?0:process_->Id;}}
        property bool PreviewReady {bool get(){return !Busy && !PreviewFailed && bridge_->ReadyForPlayback;}}
        property bool PreviewFailed {bool get(){return failure_!=nullptr || (process_!=nullptr && process_->HasExited);}}
        property String^ PreviewStatus {String^ get();}
    private:
        Application::DocumentSession^ session_;
        FacePreviewBridge^ bridge_;
        BackgroundWorker^ worker_;
        System::Diagnostics::Process^ process_;
        String^ failure_;
        String^ project_;
        bool disposed_,active_;
        DateTime started_;
        long long lastUpdateTick_;
        void Launch(Object^ sender,DoWorkEventArgs^ e);
        void Launched(Object^ sender,RunWorkerCompletedEventArgs^ e);
        void PositionChanged(Object^ sender,EventArgs^ e);
    };
}}
