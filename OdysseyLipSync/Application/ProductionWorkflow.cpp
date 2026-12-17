#include "ProductionWorkflow.h"
#include "../Interoperability/AudioImporter.h"
using namespace System::IO;
using namespace System::Text;
using namespace System::Web::Script::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Providers;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Application {
    ProductionClip::ProductionClip() { Id=Guid::NewGuid().ToString("D"); Name=""; AudioFile=""; }
    ProductionManifest::ProductionManifest() { Format="odyssey.production"; Version=1; ScriptName=""; AnticipationSeconds=.08; FramesPerSecond=60; Clips=gcnew List<ProductionClip^>(); }
    ProductionWorkflow^ ProductionWorkflow::Create(String^ directory)
    {
        directory=Path::GetFullPath(directory);
        if(Directory::Exists(directory) && Directory::GetFileSystemEntries(directory)->Length!=0) throw gcnew IOException("Choose an empty folder for this production.");
        Directory::CreateDirectory(directory); auto value=gcnew ProductionWorkflow(); value->DirectoryPath=directory; value->Manifest=gcnew ProductionManifest(); value->Save(); return value;
    }
    ProductionWorkflow^ ProductionWorkflow::Open(String^ manifestPath)
    {
        auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=2000000;
        auto value=gcnew ProductionWorkflow(); value->DirectoryPath=Path::GetDirectoryName(Path::GetFullPath(manifestPath));
        if((gcnew FileInfo(manifestPath))->Length>2000000) throw gcnew FormatException("Production queue exceeds 2 MB.");
        String^ json=File::ReadAllText(manifestPath);
        auto envelope=dynamic_cast<Dictionary<String^,Object^>^>(codec->DeserializeObject(json));
        if(envelope==nullptr || !envelope->ContainsKey("Format") || !envelope->ContainsKey("Version") || !envelope->ContainsKey("Clips") || !envelope->ContainsKey("ScriptName")) throw gcnew FormatException("Missing production envelope.");
        value->Manifest=codec->Deserialize<ProductionManifest^>(json); value->Validate();
        // Retain older files; migrate known sidecars without overwriting newer JSON or manual edits.
        array<String^>^ oldNames=gcnew array<String^>{"screenplay.odlg","recording.odlg","recording.ophn","metahuman.ofac","metahuman.orig"};
        array<String^>^ newNames=gcnew array<String^>{"screenplay.json","recording.json","phonemes.json","animation.json","rig.json"};
        for(int i=0;i<oldNames->Length;++i)
        {
            auto directories=gcnew List<String^>(); directories->Add(value->DirectoryPath);
            for each(auto clip in value->Manifest->Clips) directories->Add(value->ClipPath(clip,""));
            for each(String^ directory in directories) { String^ oldPath=Path::Combine(directory,oldNames[i]), ^newPath=Path::Combine(directory,newNames[i]); if(File::Exists(oldPath) && !File::Exists(newPath)) File::Copy(oldPath,newPath,false); }
        }
        if(!File::Exists(Path::Combine(value->DirectoryPath,"production.json"))) value->Save();
        return value;
    }
    void ProductionWorkflow::Validate()
    {
        if(Manifest==nullptr || Manifest->Format!="odyssey.production" || Manifest->Version!=1 || Manifest->ScriptName==nullptr || Manifest->Clips==nullptr || Manifest->Clips->Count>10000) throw gcnew FormatException("Invalid production queue.");
        if(Double::IsNaN(Manifest->AnticipationSeconds) || Manifest->AnticipationSeconds<0 || Manifest->AnticipationSeconds>.2) throw gcnew FormatException("Speech preparation must be between 0 and 200 ms.");
        if(Manifest->FramesPerSecond!=30 && Manifest->FramesPerSecond!=60) throw gcnew FormatException("Animation sampling must be 60 FPS or the 30 FPS fallback.");
        auto ids=gcnew HashSet<String^>(StringComparer::OrdinalIgnoreCase);
        for each(auto clip in Manifest->Clips)
        {
            Guid id;
            if(clip==nullptr || !Guid::TryParseExact(clip->Id,"D",id) || !ids->Add(clip->Id) || String::IsNullOrWhiteSpace(clip->Name) || String::IsNullOrWhiteSpace(clip->AudioFile) || clip->AudioFile=="." || clip->AudioFile==".." || clip->AudioFile!=Path::GetFileName(clip->AudioFile) || clip->AudioFile->IndexOfAny(Path::GetInvalidFileNameChars())>=0) throw gcnew FormatException("Invalid recording entry.");
        }
    }
    void ProductionWorkflow::Save() { Validate(); auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=2000000; DialogueProjectSerializer::WriteAtomic(Path::Combine(DirectoryPath,"production.json"),codec->Serialize(Manifest)); }
    void ProductionWorkflow::ImportScript(String^ source,CancellationToken cancellation)
    {
        if(Manifest->Clips->Count!=0) throw gcnew InvalidOperationException("Start a new production to replace a screenplay that already has recordings.");
        cancellation.ThrowIfCancellationRequested(); String^ saved=Path::Combine(DirectoryPath,"screenplay.json");
        auto project=File::Exists(saved)?DialogueProjectSerializer::Load(saved):gcnew DialogueProject(); project->Name=Path::GetFileNameWithoutExtension(source);
        project->Screenplay=ScreenplayDocumentImporter::Load(source); cancellation.ThrowIfCancellationRequested();
        project->Lines=ScreenplayParser::Parse(project->Screenplay,project->Lines);
        if(project->Lines->Count==0) throw gcnew FormatException("No dialogue was found in the screenplay.");
        DialogueProjectSerializer::Save(project,Path::Combine(DirectoryPath,"screenplay.json")); Manifest->ScriptName=Path::GetFileName(source); Save(); Log("Imported "+project->Lines->Count+" dialogue lines from "+Manifest->ScriptName);
    }
    void ProductionWorkflow::AddAudio(array<String^>^ sources,CancellationToken cancellation)
    {
        
        for each(String^ source in sources)
        {
            cancellation.ThrowIfCancellationRequested(); String^ extension=Path::GetExtension(source)->ToLowerInvariant();
            if(extension!=".mp3" && extension!=".wav") throw gcnew FormatException("Choose WAV or MP3 recordings.");
            auto clip=gcnew ProductionClip(); clip->Name=Path::GetFileNameWithoutExtension(source); clip->AudioFile="audio"+extension;
            Directory::CreateDirectory(ClipPath(clip,"")); File::Copy(source,ClipPath(clip,clip->AudioFile),false);
            String^ legacy=Path::ChangeExtension(source,".lip");
            if(File::Exists(legacy)) { LegacyLipReader::Load(legacy); File::Copy(legacy,ClipPath(clip,"source.lip"),false); }
            Manifest->Clips->Add(clip); Save(); Log("Added recording: "+clip->Name);
        }
    }
    String^ ProductionWorkflow::ClipPath(ProductionClip^ clip,String^ file)
    {
        Guid id; if(clip==nullptr || !Guid::TryParseExact(clip->Id,"D",id)) throw gcnew FormatException("Invalid clip identifier.");
        if(file==nullptr || file=="." || file==".." || file!=Path::GetFileName(file) || file->IndexOfAny(Path::GetInvalidFileNameChars())>=0) throw gcnew FormatException("Invalid resource name.");
        return Path::Combine(DirectoryPath,"Clips",clip->Id,file);
    }
    String^ ProductionWorkflow::Stage(ProductionClip^ clip)
    {
        if(File::Exists(ClipPath(clip,"recording.json"))) return "Ready to preview";
        if(File::Exists(ClipPath(clip,"source.lip"))) return "Legacy LIP ready to convert";
        if(File::Exists(ClipPath(clip,"alignment.json"))) return "Phonemes aligned";
        if(File::Exists(ClipPath(clip,"matches.json"))) return "Script matched - review transcript";
        return "Audio added";
    }
    String^ ProductionWorkflow::Setting(String^ variable,String^ fallback) { String^ value=Environment::GetEnvironmentVariable(variable); return String::IsNullOrEmpty(value)?Path::GetFullPath(fallback):Path::GetFullPath(value); }
    String^ ProductionWorkflow::Hash(String^ path)
    {
        auto stream=File::OpenRead(path); auto hash=System::Security::Cryptography::SHA256::Create();
        try { return BitConverter::ToString(hash->ComputeHash(stream))->Replace("-",""); } finally { delete stream; delete hash; }
    }
    DialogueAudioMatchReport^ ProductionWorkflow::Match(ProductionClip^ clip,CancellationToken cancellation)
    {
        String^ audio=ClipPath(clip,clip->AudioFile), ^reportPath=ClipPath(clip,"matches.json");
        String^ digest=Hash(audio);
        if(File::Exists(reportPath))
        {
            auto cached=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(reportPath));
            if(!String::Equals(cached->RecordingSha256,digest,StringComparison::OrdinalIgnoreCase)) throw gcnew IOException("Recording changed after matching. Add it as a new clip to preserve previous work.");
            return cached;
        }
        String^ root=Path::GetFullPath(Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"../Tools/LipSyncSpeech"));
        auto provider=gcnew ExternalWordRecognitionProvider(Setting("ODYSSEY_SPEECH_PYTHON",Path::Combine(root,"Scripts/python.exe")),Setting("ODYSSEY_SPEECH_WORKER",Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers/recognize_words.py")),Setting("ODYSSEY_SPEECH_MODEL",Path::Combine(root,"models/small.en")));
        auto words=provider->Recognize(audio,"en",cancellation);
        auto project=File::Exists(Path::Combine(DirectoryPath,"screenplay.json"))?DialogueProjectSerializer::Load(Path::Combine(DirectoryPath,"screenplay.json")):gcnew DialogueProject();
        auto report=DialogueAudioMatcher::Match(project->Lines,words,cancellation); report->RecordingName=Path::GetFileName(audio); report->RecordingSha256=digest;
        DialogueProjectSerializer::WriteAtomic(reportPath,report->ToJson()); Log("Matched "+clip->Name+": "+report->Matches->Count+" candidate lines."); return report;
    }
    void ProductionWorkflow::SaveTranscript(ProductionClip^ clip,WordRecognitionResult^ words)
    {
        if(File::Exists(ClipPath(clip,"alignment.json"))) throw gcnew InvalidOperationException("This recording already has aligned animation. Add a new take to reprocess without overwriting corrections.");
        words->Validate(); auto script=DialogueProjectSerializer::Load(Path::Combine(DirectoryPath,"screenplay.json"));
        auto report=DialogueAudioMatcher::Match(script->Lines,words,CancellationToken::None);
        report->RecordingName=clip->AudioFile; report->RecordingSha256=Hash(ClipPath(clip,clip->AudioFile));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"matches.json"),report->ToJson()); Log("Saved transcript corrections for "+clip->Name);
    }
    void ProductionWorkflow::Generate(ProductionClip^ clip,CancellationToken cancellation,Action<String^>^ progress)
    {
        // A completed project is authoritative: preserve all manual curve and phoneme edits.
        if(File::Exists(ClipPath(clip,"recording.json")))
        {
            auto saved=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));
            if(saved->Lines->Count==1 && saved->Lines[0]->Phonemes!=nullptr && saved->Lines[0]->Animation!=nullptr)
            {
                auto line=saved->Lines[0]; bool detailed=false;
                for each(auto curve in line->Animation->Curves) if(curve->Channel=="upperLipDown") detailed=true;
                if(!detailed || line->Animation->FramesPerSecond!=Manifest->FramesPerSecond || line->Animation->ArticulationVersion!=FacialAnimationGenerator::CurrentVersion || Math::Abs(line->Animation->AnticipationSeconds-Manifest->AnticipationSeconds)>0.000001)
                {
                    progress("Upgrading mouth articulation; preserving manual and locked tracks: "+clip->Name);
                    auto animation=FacialAnimationGenerator::Generate(line->Phonemes,Manifest->FramesPerSecond,1.0,line->Animation,Manifest->AnticipationSeconds);
                    auto baked=MetaHumanFaceMap::BakePreview(animation,saved->Rig,cancellation);
                    for each(auto curve in baked->Curves) { bool exists=false;for each(auto retained in animation->Curves)if(retained->Channel==curve->Channel)exists=true;if(!exists)animation->Curves->Add(curve); }
                    line->Animation=animation; saved->AnticipationSeconds=Manifest->AnticipationSeconds;saved->FramesPerSecond=Manifest->FramesPerSecond;
                    String^ history=Path::Combine(ClipPath(clip,""),"History",DateTime::UtcNow.ToString("yyyyMMdd-HHmmss-fff"));Directory::CreateDirectory(history);
                    File::Copy(ClipPath(clip,"recording.json"),Path::Combine(history,"recording.json"),false);
                    cancellation.ThrowIfCancellationRequested();DialogueProjectSerializer::Save(saved,ClipPath(clip,"recording.json"));
                    Log("Upgraded mouth curves. Previous recording saved in "+history);
                }
            }
            Export(clip,cancellation); return;
        }
        if(File::Exists(ClipPath(clip,"source.lip"))) { GenerateLegacy(clip,cancellation); return; }
        auto report=Match(clip,cancellation); auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile));
        ForcedAlignmentResult^ aligned;
        if(File::Exists(ClipPath(clip,"alignment.json"))) aligned=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(ClipPath(clip,"alignment.json")));
        else
        {
            progress("4 / 6  Aligning words and phonemes: "+clip->Name);
            String^ root=Setting("ODYSSEY_ALIGNMENT_ROOT",Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"../Tools/LipSyncAlignment"));
            auto provider=gcnew ExternalForcedAlignmentProvider(root,Setting("ODYSSEY_ALIGNMENT_WORKER",Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers/align_phonemes.py")),Path::Combine(root,"models"));
            // Decoder padding may differ slightly from the recognizer; PCM duration is authoritative.
            if(Math::Abs(report->Recognition->Duration-audio->Duration)>.5) throw gcnew FormatException("Recognition and decoded recording duration differ.");
            report->Recognition->Duration=audio->Duration;
            aligned=provider->AlignWords(audio,report->Recognition,cancellation);
            auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=32000000;
            DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"alignment.json"),codec->Serialize(aligned));
        }
        cancellation.ThrowIfCancellationRequested(); progress("5 / 6  Creating MetaHuman animation: "+clip->Name);
        auto project=gcnew DialogueProject(); project->Name=clip->Name; project->FramesPerSecond=Manifest->FramesPerSecond; project->AnticipationSeconds=Manifest->AnticipationSeconds; project->Rig=MetaHumanFaceMap::CreatePreviewProfile();
        auto line=gcnew DialogueLine(); line->Id=clip->Id; line->Character="RECORDING PERFORMANCE"; line->AudioPath=clip->AudioFile;
        line->Scene=report->Matches->Count==0?"Unmatched recording":report->Matches[0]->Scene;
        auto text=gcnew StringBuilder(); for each(auto word in aligned->Words->Words) { if(text->Length>0) text->Append(' '); text->Append(word->Text); }
        line->Text=text->ToString(); line->Direction="Acoustically aligned recording. Speaker associations remain in matches.json. Review transcript and pronunciation before final export.";
        line->Phonemes=aligned->Phonemes; line->Phonemes->DialogueId=line->Id;
        auto animation=FacialAnimationGenerator::Generate(line->Phonemes,Manifest->FramesPerSecond,1.0,nullptr,Manifest->AnticipationSeconds);
        auto baked=MetaHumanFaceMap::BakePreview(animation,project->Rig,cancellation);
        // Retain abstract channels for the schematic/editor alongside the exact precomputed FDS curves.
        line->Animation=animation; for each(auto curve in baked->Curves) line->Animation->Curves->Add(curve);
        line->Status=DialogueStatus::Animated; project->Lines->Add(line); project->Screenplay=ScreenplayParser::ToTaggedText(project->Lines);
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"phonemes.json"),PerformanceResourceSerializer::WritePhonemes(line->Phonemes));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"animation.json"),PerformanceResourceSerializer::WriteAnimation(baked));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"rig.json"),PerformanceResourceSerializer::WriteRig(project->Rig));
        cancellation.ThrowIfCancellationRequested(); DialogueProjectSerializer::Save(project,ClipPath(clip,"recording.json"));
        Export(clip,cancellation);
        Log("Created "+line->Phonemes->Items->Count+" acoustic phoneme intervals and "+baked->Curves->Count+" MetaHuman control curves for "+clip->Name+"; pronunciation review: "+String::Join(", ",aligned->ReviewWords));
    }
    void ProductionWorkflow::ImportLegacyLip(ProductionClip^ clip,String^ source)
    {
        if(File::Exists(ClipPath(clip,"recording.json"))) throw gcnew InvalidOperationException("Add a new audio take to replace completed animation.");
        LegacyLipReader::Load(source); File::Copy(source,ClipPath(clip,"source.lip"),true); Log("Associated legacy mouth poses: "+clip->Name);
    }
    void ProductionWorkflow::GenerateLegacy(ProductionClip^ clip,CancellationToken cancellation)
    {
        auto animation=LegacyLipReader::Load(ClipPath(clip,"source.lip"));
        auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile));
        if(Math::Abs(audio->Duration-animation->Duration)>.5) throw gcnew FormatException("LIP and audio durations differ by more than 0.5 seconds. Choose the matching recording; no automatic time stretching is applied.");
        auto project=gcnew DialogueProject(); project->Name=clip->Name; project->FramesPerSecond=Manifest->FramesPerSecond; project->AnticipationSeconds=Manifest->AnticipationSeconds; project->Rig=MetaHumanFaceMap::CreatePreviewProfile();
        auto line=gcnew DialogueLine(); line->Id=clip->Id; line->Character="LEGACY RECORDING"; line->AudioPath=clip->AudioFile;
        line->Text=clip->Name; line->Direction="Imported KotOR LIP V1.0 timed visemes. Mouth retargeting requires review; no word or phoneme recognition inferred.";
        animation->DialogueId=line->Id; animation->FramesPerSecond=Manifest->FramesPerSecond; line->Animation=animation;
        auto baked=MetaHumanFaceMap::BakePreview(animation,project->Rig,cancellation); for each(auto curve in baked->Curves) animation->Curves->Add(curve);
        line->Status=DialogueStatus::Animated; project->Lines->Add(line); project->Screenplay=ScreenplayParser::ToTaggedText(project->Lines);
        cancellation.ThrowIfCancellationRequested(); DialogueProjectSerializer::Save(project,ClipPath(clip,"recording.json")); Export(clip,cancellation);
        Log("Converted legacy timed mouth poses to MetaHuman curves: "+clip->Name);
    }
    void ProductionWorkflow::Export(ProductionClip^ clip,CancellationToken cancellation)
    {
        auto project=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));
        if(project->Lines->Count!=1 || project->Lines[0]->Animation==nullptr) throw gcnew FormatException("Recording has no animation to export.");
        auto baked=MetaHumanFaceMap::BakePreview(project->Lines[0]->Animation,project->Rig,cancellation);
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"curves.csv"),Odyssey::Classes::Systems::Dialogue::Export::UnrealCurveTableExporter::Write(baked,cancellation));
        auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile)); cancellation.ThrowIfCancellationRequested();
        File::WriteAllBytes(ClipPath(clip,"unreal-audio.wav"),audio->ToWave());
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"animation.json"),PerformanceResourceSerializer::WriteAnimation(baked));
        Log("Exported standard Unreal CurveTable CSV + PCM WAV for "+clip->Name);
    }
    void ProductionWorkflow::Log(String^ message) { File::AppendAllText(Path::Combine(DirectoryPath,"processing.log"),DateTime::UtcNow.ToString("o")+" "+message+Environment::NewLine,Encoding::UTF8); }
}}
