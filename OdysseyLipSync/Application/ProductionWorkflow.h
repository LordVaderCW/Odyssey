// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "DocumentSession.h"
using System::Threading::CancellationToken;
using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
namespace OdysseyLipSync { namespace Application {
    /// <summary>One recording in an app-owned production workspace. Paths are derived from its GUID.</summary>
    public ref class ProductionClip sealed
    {
    public:
        ProductionClip();
        property String^ Id;
        property String^ Name;
        property String^ AudioFile;
    };
    /// <summary>Versioned application queue; reusable dialogue, alignment and animation stay in the SDK.</summary>
    public ref class ProductionManifest sealed
    {
    public:
        ProductionManifest();
        property String^ Format;
        property int Version;
        property String^ StorageLayout;
        property String^ ScriptName;
        property String^ Character;
        /// <summary>Preparation baked into generated speech curves, in seconds.</summary>
        property double AnticipationSeconds;
        property int FramesPerSecond;
        property Odyssey::Classes::Systems::Dialogue::Animation::FacialInterpolation GenerationInterpolation;
        property Odyssey::Classes::Systems::Dialogue::Animation::CurveGenerationSettings^ GenerationSettings;
        property List<ProductionClip^>^ Clips;
    };
    /// <summary>UI-independent orchestration of imported scripts, queued recordings and durable processing stages.</summary>
    public ref class ProductionWorkflow sealed
    {
    public:
        static ProductionWorkflow^ Create(String^ directory);
        static String^ PlanNewProject(String^ location,String^ name,bool createDirectory);
        static array<String^>^ ProjectFolders();
        static array<String^>^ FindProjectFiles(String^ directory);
        static String^ ResourceDirectory(String^ documentPath);
        property String^ ProjectFilePath { String^ get(){return projectFilePath_;} }
        property String^ ScriptPath { String^ get(); }
        static ProductionWorkflow^ Open(String^ manifestPath);
        property String^ DirectoryPath;
        property ProductionManifest^ Manifest;
        void Save();
        array<String^>^ Characters();
        void SelectCharacter(String^ character);
        void RequireCharacter();
        bool AnimationCurrent(ProductionClip^ clip);
        void ImportScript(String^ source, CancellationToken cancellation);
        void UpdateScreenplay(String^ text,String^ expected,CancellationToken cancellation);
        void AddAudio(array<String^>^ sources, CancellationToken cancellation);
        /// <summary>Removes a take from the project, retaining its audio and generated files.</summary>
        void RemoveClip(ProductionClip^ clip);
        String^ ClipPath(ProductionClip^ clip, String^ file);
        String^ Stage(ProductionClip^ clip);
        DialogueAudioMatchReport^ Match(ProductionClip^ clip, CancellationToken cancellation);
        void Generate(ProductionClip^ clip, CancellationToken cancellation, Action<String^>^ progress);
        /// <summary>Rebuilds only screenplay directions and their rig bake, preserving speech and artist edits.</summary>
        void RetimeDirections(ProductionClip^ clip, CancellationToken cancellation);
        /// <summary>Associates validated original KotOR LIP timed mouth poses with a recording.</summary>
        void ImportLegacyLip(ProductionClip^ clip, String^ source);
        /// <summary>Exports standard Unreal CurveTable CSV and PCM WAV from saved editor data.</summary>
        void Export(ProductionClip^ clip, CancellationToken cancellation);
        void SaveTranscript(ProductionClip^ clip, WordRecognitionResult^ words);
        void SaveDialogueEdits(ProductionClip^ clip, String^ expectedScript, String^ expectedReport,
            Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^ revised, DialogueAudioMatchReport^ report);
        static Odyssey::Classes::Systems::Dialogue::Providers::ForcedAlignmentResult^ RetimeAlignment(Odyssey::Classes::Systems::Dialogue::Providers::ForcedAlignmentResult^ aligned,WordRecognitionResult^ words);
        void Log(String^ message);
    private:
        void StoreScreenplay(String^ source,String^ text,String^ expected,CancellationToken cancellation);
        String^ projectFilePath_;
        static String^ Hash(String^ path);
        void Validate();
        String^ GenerationKey(ProductionClip^ clip);
        void Backup(ProductionClip^ clip);
        void GenerateLegacy(ProductionClip^ clip, CancellationToken cancellation);
        void ApplyDirections(Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ animation,DialogueAudioMatchReport^ report,CancellationToken cancellation);
    };
}}
