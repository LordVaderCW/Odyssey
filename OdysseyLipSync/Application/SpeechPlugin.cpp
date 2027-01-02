// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SpeechPlugin.h"
#include "ApplicationPaths.h"
using namespace System::IO;
using namespace System::Reflection;
using namespace Odyssey::Classes::Systems::PluginSystem;
namespace OdysseyLipSync { namespace Application {
    String^ SpeechPlugin::Setting(String^ key,String^ fallback)
    {
        String^ value=Environment::GetEnvironmentVariable(key);
        return Path::GetFullPath(String::IsNullOrEmpty(value)?fallback:value);
    }
    String^ SpeechPlugin::Folder::get()
    {
        return Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Plugins","Speech");
    }
    static String^ CheckFiles(array<String^>^ files)
    {
        for each(String^ path in files) if(!File::Exists(path)) return "Missing "+Path::GetFileName(path);
        return "Ready";
    }
    SpeechPlugin::SpeechPlugin(){Initialize(gcnew clsPluginManager());}
    SpeechPlugin::SpeechPlugin(clsPluginManager^ library){Initialize(library);}
    void SpeechPlugin::Initialize(clsPluginManager^ library)
    {
        Library=library;
        auto workers=Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers");
        auto speech=ApplicationPaths::SharedPath("Tools/LipSyncSpeech");
        python_=Setting("ODYSSEY_SPEECH_PYTHON",Path::Combine(speech,"Scripts/python.exe"));
        speechWorker_=Setting("ODYSSEY_SPEECH_WORKER",Path::Combine(workers,"recognize_words.py"));
        speechModel_=Setting("ODYSSEY_SPEECH_MODEL",Path::Combine(speech,"models/small.en"));
        runtime_=Setting("ODYSSEY_ALIGNMENT_ROOT",ApplicationPaths::SharedPath("Tools/LipSyncAlignment"));
        alignmentWorker_=Setting("ODYSSEY_ALIGNMENT_WORKER",Path::Combine(workers,"align_phonemes.py"));
        models_=Path::Combine(runtime_,"models");
        RecognitionStatus=CheckFiles(gcnew array<String^>{python_,speechWorker_,Path::Combine(speechModel_,"model.bin"),
            Path::Combine(speechModel_,"config.json"),Path::Combine(speechModel_,"tokenizer.json")});
        AlignmentStatus=CheckFiles(gcnew array<String^>{Path::Combine(runtime_,"python.exe"),alignmentWorker_,
            Path::Combine(models_,"english_us_arpa.zip"),Path::Combine(models_,"english_us_arpa.dict")});
        Name="Speech recognition and alignment";
        try
        {
            // Only the bundled entry point is trusted. A project or manifest cannot select a DLL.
            if(!File::Exists(library->InstalledPluginsPath))throw gcnew FileNotFoundException("The SDK plugin registry is missing.");
            library->LoadPlugins();
            auto manifest=library->FindPluginById("odyssey.lipsync.speech");
            if(manifest==nullptr || !manifest->IsInstalled)throw gcnew InvalidDataException("Speech is not registered in the SDK plugin library.");
            if(!String::Equals(manifest->PluginDirectory,Folder,StringComparison::OrdinalIgnoreCase) ||
                manifest->InstalledId!=manifest->Id || manifest->PluginType!="SpeechProvider" ||
                manifest->CompatibleApplication!="OdysseyLipSync" || !manifest->Enabled)
                throw gcnew InvalidDataException("Invalid or inactive speech manifest.");
            if(!library->ValidatePluginFiles(manifest)) throw gcnew FileNotFoundException("Missing speech plugin files.");
            auto assembly=Assembly::LoadFrom(Path::Combine(Folder,"OdysseySpeech.dll"));
            if(assembly->GetName()->Version->ToString(3)!=manifest->Version)
                throw gcnew InvalidDataException("Speech plugin version mismatch.");
            auto entry=assembly->GetType("OdysseyLipSync.Plugins.Speech",true);
            recognize_=safe_cast<Recognizer^>(Delegate::CreateDelegate(Recognizer::typeid,entry,"Recognize"));
            align_=safe_cast<Aligner^>(Delegate::CreateDelegate(Aligner::typeid,entry,"Align"));
            Name=manifest->Name;
            Version=manifest->Version;
        }
        catch(Exception^ error)
        {
            Issue=error->Message;
        }
    }
    WordRecognitionResult^ SpeechPlugin::Recognize(String^ file,CancellationToken token)
    {
        if(Installed)return recognize_(python_,speechWorker_,speechModel_,file,token);
        return (gcnew ExternalWordRecognitionProvider(python_,speechWorker_,speechModel_))->Recognize(file,"en",token);
    }
    ForcedAlignmentResult^ SpeechPlugin::Align(PcmAudio^ audio,WordRecognitionResult^ words,CancellationToken token)
    {
        if(Installed)return align_(runtime_,alignmentWorker_,models_,audio,words,token);
        return (gcnew ExternalForcedAlignmentProvider(runtime_,alignmentWorker_,models_))->AlignWords(audio,words,token);
    }
}}
