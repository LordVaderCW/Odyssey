// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
using namespace System;
namespace OdysseyLipSync { namespace Application {
    using namespace Odyssey::Classes::Systems::Dialogue::Providers;
    using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
    using namespace Odyssey::Classes::Systems::Dialogue::Audio;
    using System::Threading::CancellationToken;

    // Bind the two SDK entry points as a pair. Provider failures are never retried or hidden.
    ref class SpeechPlugin sealed
    {
        delegate WordRecognitionResult^ Recognizer(String^ python,String^ worker,String^ model,String^ recording,CancellationToken token);
        delegate ForcedAlignmentResult^ Aligner(String^ runtime,String^ worker,String^ models,PcmAudio^ audio,WordRecognitionResult^ words,CancellationToken token);
        Recognizer^ recognize_;
        Aligner^ align_;
        String^ python_;
        String^ speechWorker_;
        String^ speechModel_;
        String^ runtime_;
        String^ alignmentWorker_;
        String^ models_;
        void Initialize(Odyssey::Classes::Systems::PluginSystem::clsPluginManager^ library);
        static String^ Setting(String^ key,String^ fallback);
    public:
        SpeechPlugin();
        SpeechPlugin(Odyssey::Classes::Systems::PluginSystem::clsPluginManager^ library);
        property Odyssey::Classes::Systems::PluginSystem::clsPluginManager^ Library;
        static property String^ Folder { String^ get(); }
        property String^ Name;
        property String^ Version;
        property String^ Issue;
        property String^ RecognitionStatus;
        property String^ AlignmentStatus;
        property bool Installed { bool get(){return recognize_!=nullptr && align_!=nullptr;} }
        WordRecognitionResult^ Recognize(String^ file,CancellationToken token);
        ForcedAlignmentResult^ Align(PcmAudio^ audio,WordRecognitionResult^ words,CancellationToken token);
    };
}}
