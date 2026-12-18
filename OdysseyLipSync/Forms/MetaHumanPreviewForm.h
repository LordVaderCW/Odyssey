// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../Unreal/FacePreviewBridge.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Configures and launches the native shaded/topology preview sharing the main session.</summary>
    public ref class MetaHumanPreviewForm sealed : public Form
    {
    public:
        MetaHumanPreviewForm(Application::DocumentSession^ session);
        ~MetaHumanPreviewForm();
        /// <summary>Uses the same launch handler as the visible button.</summary>
        void LaunchPreview();
        /// <summary>Latest native acknowledgement; the desktop can wait before starting synchronized audio.</summary>
        property String^ PreviewStatus { String^ get(); }
        /// <summary>Explicit, fresh native readiness; does not depend on human-readable status text.</summary>
        property bool PreviewReady { bool get() { return !PreviewFailed && bridge_->ReadyForPlayback; } }
        /// <summary>Reports an editor that exited before or after opening its tab.</summary>
        property bool PreviewFailed { bool get() { return process_!=nullptr && process_->HasExited; } }
    private:
        void PausePlayback(Object^ sender,EventArgs^ e);
        void StopPlayback(Object^ sender,EventArgs^ e);
        Application::DocumentSession^ session_;
        Unreal::FacePreviewBridge^ bridge_;
        TextBox^ engine_;
        TextBox^ project_;
        TextBox^ mesh_;
        Label^ status_;
        Timer^ timer_;
        System::Diagnostics::Process^ process_;
        DateTime launchStarted_;
        void Launch(Object^ sender,EventArgs^ e);
        void Browse(Object^ sender,EventArgs^ e);
        void Tick(Object^ sender,EventArgs^ e);
        void Play(Object^ sender,EventArgs^ e);
        void LoadSettings();
        void SaveSettings();
        String^ SettingsPath();
    };
}}
