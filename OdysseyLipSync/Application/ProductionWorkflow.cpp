#include "ProductionWorkflow.h"
#include "ApplicationPaths.h"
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
    ProductionManifest::ProductionManifest() { Format="odyssey.production"; Version=1; ScriptName=""; Character=""; AnticipationSeconds=.08; FramesPerSecond=60; GenerationInterpolation=FacialInterpolation::AutoClamped; GenerationSettings=gcnew CurveGenerationSettings(); Clips=gcnew List<ProductionClip^>(); }
    array<String^>^ ProductionWorkflow::ProjectFolders()
    { return gcnew array<String^>{"Script","Audio","Animation Assets","Characters","Reference Videos","Exported Assets"}; }
    String^ ProductionWorkflow::ScriptPath::get()
    { return Manifest->StorageLayout=="folders-v1"?Path::Combine(DirectoryPath,"Script","screenplay.json"):Path::Combine(DirectoryPath,"screenplay.json"); }
    array<String^>^ ProductionWorkflow::FindProjectFiles(String^ directory)
    {
        auto files=gcnew List<String^>();if(!Directory::Exists(directory))return files->ToArray();
        files->AddRange(Directory::GetFiles(directory,"*.odyl"));files->AddRange(Directory::GetFiles(directory,"*.ody"));
        files->Sort(StringComparer::OrdinalIgnoreCase);
        for each(String^ name in gcnew array<String^>{"production.json","production.olwf"})
        {String^ path=Path::Combine(directory,name);if(File::Exists(path))files->Add(path);}
        return files->ToArray();
    }
    String^ ProductionWorkflow::PlanNewProject(String^ location,String^ name,bool createDirectory)
    {
        if(String::IsNullOrWhiteSpace(location))throw gcnew ArgumentException("Choose a project location.");
        location=location->Trim();
        if(!Path::IsPathRooted(location) || (!location->StartsWith("\\\\") && (location->Length<3 || location[1]!=':' || (location[2]!='\\' && location[2]!='/'))))
            throw gcnew ArgumentException("Choose an absolute project location.");
        String^ directory=Path::GetFullPath(location);
        if(directory->Length>Path::GetPathRoot(directory)->Length)directory=directory->TrimEnd(Path::DirectorySeparatorChar,Path::AltDirectorySeparatorChar);
        if(createDirectory)
        {
            if(String::IsNullOrWhiteSpace(name))throw gcnew ArgumentException("Enter a project name.");
            if(name!=name->Trim() || name->EndsWith(".") || name=="." || name==".." || name->IndexOfAny(Path::GetInvalidFileNameChars())>=0)
                throw gcnew ArgumentException("Use a folder name without path separators, trailing dots or surrounding spaces.");
            String^ stem=name->Split('.')[0]->ToUpperInvariant();
            if(System::Text::RegularExpressions::Regex::IsMatch(stem,"^(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])$"))
                throw gcnew ArgumentException("This project name is reserved by Windows.");
            directory=Path::Combine(directory,name);
        }
        else if(!Directory::Exists(directory))throw gcnew ArgumentException("Choose an existing folder, or enable creation of a project folder.");
        if(File::Exists(directory))throw gcnew IOException("A file already exists at this project location.");
        if(FindProjectFiles(directory)->Length>0)throw gcnew IOException("This folder already contains a project. Use Open Project or choose another location.");
        for each(String^ item in gcnew array<String^>{"production.json","production.olwf","screenplay.json","screenplay.odlg","Clips","Script/screenplay.json","Script/screenplay.odlg"})
            if(File::Exists(Path::Combine(directory,item)) || Directory::Exists(Path::Combine(directory,item)))
                throw gcnew IOException("This folder already contains project data. Use Open Project or choose another location.");
        for each(String^ folder in ProjectFolders())
            if(File::Exists(Path::Combine(directory,folder)))throw gcnew IOException("A file is using the required folder name: "+folder);
        return directory;
    }
    String^ ProductionWorkflow::ResourceDirectory(String^ documentPath)
    {
        documentPath=Path::GetFullPath(documentPath);String^ original=Path::GetDirectoryName(documentPath);
        String^ directory=original;
        for(int depth=0;depth<3 && directory!=nullptr;++depth,directory=Path::GetDirectoryName(directory))
            for each(String^ file in FindProjectFiles(directory))
            {
                auto model=Open(file);if(model->Manifest->StorageLayout!="folders-v1")continue;
                if(String::Equals(model->ScriptPath,documentPath,StringComparison::OrdinalIgnoreCase))return directory;
                for each(auto clip in model->Manifest->Clips)
                    if(String::Equals(model->ClipPath(clip,"recording.json"),documentPath,StringComparison::OrdinalIgnoreCase) || String::Equals(model->ClipPath(clip,"recording.odlg"),documentPath,StringComparison::OrdinalIgnoreCase))return directory;
            }
        return original;
    }
    ProductionWorkflow^ ProductionWorkflow::Create(String^ directory)
    {
        directory=Path::GetFullPath(directory);
        if(directory->Length>Path::GetPathRoot(directory)->Length)directory=directory->TrimEnd(Path::DirectorySeparatorChar,Path::AltDirectorySeparatorChar);
        for each(String^ name in gcnew array<String^>{"production.json","production.olwf","screenplay.json","screenplay.odlg","Clips"})
            if(File::Exists(Path::Combine(directory,name)) || Directory::Exists(Path::Combine(directory,name)))
                throw gcnew IOException("This folder already contains project data. Use Open Project instead.");
        // Validate before touching existing source folders. Recheck at creation time as well as in the dialog.
        PlanNewProject(Path::GetDirectoryName(directory),Path::GetFileName(directory),true);
        Directory::CreateDirectory(directory);
        for each(String^ folder in ProjectFolders())Directory::CreateDirectory(Path::Combine(directory,folder));
        auto value=gcnew ProductionWorkflow(); value->DirectoryPath=directory; value->Manifest=gcnew ProductionManifest(); value->Manifest->Version=2; value->Manifest->StorageLayout="folders-v1";
        // Creation must never replace a manifest, including one created since validation.
        value->projectFilePath_=Path::Combine(directory,Path::GetFileName(directory)+".odyl");
        auto codec=gcnew JavaScriptSerializer();auto stream=gcnew FileStream(value->ProjectFilePath,FileMode::CreateNew,FileAccess::Write);
        try {auto bytes=Encoding::UTF8->GetBytes(codec->Serialize(value->Manifest));stream->Write(bytes,0,bytes->Length);}finally{delete stream;}
        return value;
    }
    ProductionWorkflow^ ProductionWorkflow::Open(String^ manifestPath)
    {
        auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=2000000;
        auto value=gcnew ProductionWorkflow(); value->DirectoryPath=Path::GetDirectoryName(Path::GetFullPath(manifestPath));
        value->projectFilePath_=Path::GetFullPath(manifestPath);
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
        return value;
    }
    void ProductionWorkflow::Validate()
    {
        if(Manifest!=nullptr && !String::IsNullOrEmpty(Manifest->StorageLayout) && Manifest->StorageLayout!="folders-v1")throw gcnew FormatException("Unsupported project storage layout.");
        if(Manifest==nullptr || Manifest->Format!="odyssey.production" || (Manifest->Version!=1 && Manifest->Version!=2) || (Manifest->Version==2 && Manifest->StorageLayout!="folders-v1") || Manifest->ScriptName==nullptr || Manifest->Clips==nullptr || Manifest->Clips->Count>10000) throw gcnew FormatException("Invalid production queue.");
        if(Manifest->GenerationSettings==nullptr)throw gcnew FormatException("Missing generation settings.");Manifest->GenerationSettings->Validate();
        if(!Enum::IsDefined(FacialInterpolation::typeid,Manifest->GenerationInterpolation))throw gcnew FormatException("Invalid generation interpolation.");
        if(Double::IsNaN(Manifest->AnticipationSeconds) || Manifest->AnticipationSeconds<0 || Manifest->AnticipationSeconds>.2) throw gcnew FormatException("Speech preparation must be between 0 and 200 ms.");
        if(Manifest->FramesPerSecond!=30 && Manifest->FramesPerSecond!=60) throw gcnew FormatException("Animation sampling must be 60 FPS or the 30 FPS fallback.");
        auto ids=gcnew HashSet<String^>(StringComparer::OrdinalIgnoreCase);
        for each(auto clip in Manifest->Clips)
        {
            Guid id;
            if(clip==nullptr || !Guid::TryParseExact(clip->Id,"D",id) || !ids->Add(clip->Id) || String::IsNullOrWhiteSpace(clip->Name) || String::IsNullOrWhiteSpace(clip->AudioFile) || clip->AudioFile=="." || clip->AudioFile==".." || clip->AudioFile!=Path::GetFileName(clip->AudioFile) || clip->AudioFile->IndexOfAny(Path::GetInvalidFileNameChars())>=0) throw gcnew FormatException("Invalid recording entry.");
        }
    }
    void ProductionWorkflow::Save() { Validate(); auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=2000000; DialogueProjectSerializer::WriteAtomic(ProjectFilePath,codec->Serialize(Manifest)); }
    array<String^>^ ProductionWorkflow::Characters()
    {
        auto names=gcnew SortedSet<String^>(StringComparer::OrdinalIgnoreCase);
        String^ path=ScriptPath;
        if(File::Exists(path)) for each(auto line in DialogueProjectSerializer::Load(path)->Lines)
            if(!String::IsNullOrWhiteSpace(line->Character)) names->Add(line->Character);
        auto result=gcnew array<String^>(names->Count); names->CopyTo(result); return result;
    }
    void ProductionWorkflow::RequireCharacter()
    {
        for each(String^ name in Characters()) if(String::Equals(name,Manifest->Character,StringComparison::OrdinalIgnoreCase)) return;
        throw gcnew InvalidOperationException("Choose a character from the screenplay before matching or creating animation.");
    }
    void ProductionWorkflow::SelectCharacter(String^ character)
    {
        for each(String^ name in Characters()) if(String::Equals(name,character,StringComparison::OrdinalIgnoreCase))
        { Manifest->Character=name; Save(); return; }
        throw gcnew InvalidOperationException("Choose a character from the screenplay.");
    }
    String^ ProductionWorkflow::GenerationKey(ProductionClip^ clip)
    {
        String^ report=ClipPath(clip,"matches.json");
        return (Manifest->Character==nullptr?"":Manifest->Character)+"\n"+(File::Exists(report)?Hash(report):"");
    }
    bool ProductionWorkflow::AnimationCurrent(ProductionClip^ clip)
    {
        String^ stamp=ClipPath(clip,"generation.txt");
        return !String::IsNullOrWhiteSpace(Manifest->Character) && !File::Exists(ClipPath(clip,"alignment-stale.txt")) && File::Exists(ClipPath(clip,"recording.json")) && File::Exists(stamp) && File::ReadAllText(stamp)==GenerationKey(clip);
    }
    void ProductionWorkflow::Backup(ProductionClip^ clip)
    {
        String^ history=Path::Combine(ClipPath(clip,""),"History",Guid::NewGuid().ToString("N"));
        Directory::CreateDirectory(history);
        for each(String^ name in gcnew array<String^>{"matches.json","alignment.json","transcript-edits.json","recording.json","phonemes.json","animation.json","rig.json","generation.txt"})
            if(File::Exists(ClipPath(clip,name))) File::Copy(ClipPath(clip,name),Path::Combine(history,name));
    }
    void ProductionWorkflow::ImportScript(String^ source,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested(); String^ saved=ScriptPath;
        auto project=File::Exists(saved)?DialogueProjectSerializer::Load(saved):gcnew DialogueProject(); project->Name=Path::GetFileNameWithoutExtension(source);
        project->Screenplay=ScreenplayDocumentImporter::Load(source); cancellation.ThrowIfCancellationRequested();
        project->Lines=ScreenplayParser::Parse(project->Screenplay,project->Lines);
        if(project->Lines->Count==0) throw gcnew FormatException("No dialogue was found in the screenplay.");
        if(File::Exists(saved))
        {
            String^ history=Path::Combine(DirectoryPath,"History","Script-"+Guid::NewGuid().ToString("N")); Directory::CreateDirectory(history);
            File::Copy(saved,Path::Combine(history,"screenplay.json"));
        }
        if(Manifest->StorageLayout=="folders-v1")
        {
            String^ target=Path::Combine(DirectoryPath,"Script",Path::GetFileName(source));
            if(!String::Equals(Path::GetFullPath(source),target,StringComparison::OrdinalIgnoreCase))
            {
                if(File::Exists(target))target=Path::Combine(DirectoryPath,"Script",Path::GetFileNameWithoutExtension(source)+"-"+Guid::NewGuid().ToString("N")+Path::GetExtension(source));
                File::Copy(source,target,false);
            }
        }
        DialogueProjectSerializer::Save(project,ScriptPath); Manifest->ScriptName=Path::GetFileName(source);
        auto characters=Characters(); bool retained=false;
        for each(String^ name in characters) if(String::Equals(name,Manifest->Character,StringComparison::OrdinalIgnoreCase)) retained=true;
        if(!retained) Manifest->Character=characters->Length==1?characters[0]:"";
        Save(); Log("Imported "+project->Lines->Count+" dialogue lines from "+Manifest->ScriptName);
        // Script edits change line associations/subtitles, not the recorded phonemes or authored curves.
        // Reuse corrected recognition; the revision hash also permits resuming after cancellation.
        for each(auto clip in Manifest->Clips)
            if(!String::IsNullOrEmpty(Manifest->Character) && File::Exists(ClipPath(clip,"matches.json"))) Match(clip,cancellation);
    }
    void ProductionWorkflow::AddAudio(array<String^>^ sources,CancellationToken cancellation)
    {
        
        for each(String^ source in sources)
        {
            cancellation.ThrowIfCancellationRequested(); String^ extension=Path::GetExtension(source)->ToLowerInvariant();
            if(extension!=".mp3" && extension!=".wav") throw gcnew FormatException("Choose WAV or MP3 recordings.");
            auto clip=gcnew ProductionClip(); clip->Name=Path::GetFileNameWithoutExtension(source); clip->AudioFile="audio"+extension;
            Directory::CreateDirectory(ClipPath(clip,"")); Directory::CreateDirectory(Path::GetDirectoryName(ClipPath(clip,clip->AudioFile))); File::Copy(source,ClipPath(clip,clip->AudioFile),false);
            String^ legacy=Path::ChangeExtension(source,".lip");
            if(File::Exists(legacy)) { LegacyLipReader::Load(legacy); File::Copy(legacy,ClipPath(clip,"source.lip"),false); }
            Manifest->Clips->Add(clip); Save(); Log("Added recording: "+clip->Name);
        }
    }
    void ProductionWorkflow::RemoveClip(ProductionClip^ clip)
    {
        int index=clip==nullptr?-1:Manifest->Clips->IndexOf(clip);
        if(index<0) throw gcnew InvalidOperationException("The recording is no longer in this project.");
        Manifest->Clips->RemoveAt(index);
        try { Save(); } catch(Exception^) { Manifest->Clips->Insert(index,clip); throw; }
    }
    String^ ProductionWorkflow::ClipPath(ProductionClip^ clip,String^ file)
    {
        Guid id; if(clip==nullptr || !Guid::TryParseExact(clip->Id,"D",id)) throw gcnew FormatException("Invalid clip identifier.");
        if(file==nullptr || file=="." || file==".." || file!=Path::GetFileName(file) || file->IndexOfAny(Path::GetInvalidFileNameChars())>=0) throw gcnew FormatException("Invalid resource name.");
        if(Manifest->StorageLayout!="folders-v1")return Path::Combine(DirectoryPath,"Clips",clip->Id,file);
        String^ folder=file==clip->AudioFile?"Audio":file=="curves.csv"||file=="unreal-audio.wav"?"Exported Assets":"Animation Assets";
        return Path::Combine(DirectoryPath,folder,clip->Id,file);
    }
    String^ ProductionWorkflow::Stage(ProductionClip^ clip)
    {
        if(String::IsNullOrWhiteSpace(Manifest->Character)) return "Choose character";
        if(File::Exists(ClipPath(clip,"recording.json"))) return AnimationCurrent(clip)?"Ready to preview":"Rebuild animation";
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
        cancellation.ThrowIfCancellationRequested();
        String^ screenplay=ScriptPath;
        if(!File::Exists(screenplay)) throw gcnew InvalidOperationException("Add a script to this workspace before matching or creating speech animation. Your recordings are already saved.");
        auto project=DialogueProjectSerializer::Load(screenplay);
        if(project->Lines->Count==0) throw gcnew InvalidOperationException("The script contains no dialogue. Use Add script to replace it.");
        RequireCharacter();
        String^ scriptDigest=Hash(screenplay);
        String^ audio=ClipPath(clip,clip->AudioFile), ^reportPath=ClipPath(clip,"matches.json");
        String^ digest=Hash(audio);
        WordRecognitionResult^ words=nullptr;
        if(File::Exists(reportPath))
        {
            auto cached=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(reportPath));
            if(!String::Equals(cached->RecordingSha256,digest,StringComparison::OrdinalIgnoreCase)) throw gcnew IOException("Recording changed after matching. Add it as a new clip to preserve previous work.");
            words=cached->Recognition;
            bool legacy=words->Provider=="faster-whisper 1.2.1 / small.en / CPU int8";
            // Older versions did not mark manually corrected transcript provenance.
            // Their durable edit log is evidence that those words must be preserved.
            String^ logPath=Path::Combine(DirectoryPath,"processing.log");
            bool reviewed=legacy && File::Exists(logPath) && File::ReadAllText(logPath)->Contains("Saved transcript corrections for "+clip->Name);
            if(reviewed) words->Provider="User-reviewed transcript / "+words->Provider;
            if(!legacy && cached->IncludesAllSpeakers && cached->ScreenplaySha256==scriptDigest && cached->SelectedCharacter==Manifest->Character) return cached;
            if(legacy && !reviewed)
            {
                Backup(clip);
                DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"alignment-stale.txt"),"Recognition refreshed without the speech activity filter.");
                words=nullptr;
            }
        }
        if(words==nullptr)
        {
        String^ root=ApplicationPaths::SharedPath("Tools/LipSyncSpeech");
        auto provider=gcnew ExternalWordRecognitionProvider(Setting("ODYSSEY_SPEECH_PYTHON",Path::Combine(root,"Scripts/python.exe")),Setting("ODYSSEY_SPEECH_WORKER",Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers/recognize_words.py")),Setting("ODYSSEY_SPEECH_MODEL",Path::Combine(root,"models/small.en")));
        words=provider->Recognize(audio,"en",cancellation);
        }
        auto report=DialogueAudioMatcher::MatchRecording(project->Lines,words,Manifest->Character,cancellation); report->RecordingName=Path::GetFileName(audio); report->RecordingSha256=digest;
        report->ScreenplaySha256=scriptDigest;
        DialogueProjectSerializer::WriteAtomic(reportPath,report->ToJson()); Log("Matched "+clip->Name+": "+report->Matches->Count+" candidate lines."); return report;
    }
    ForcedAlignmentResult^ ProductionWorkflow::RetimeAlignment(ForcedAlignmentResult^ aligned,WordRecognitionResult^ words)
    {
        aligned->Validate();words->Validate();auto codec=gcnew JavaScriptSerializer();codec->MaxJsonLength=32000000;
        auto result=ForcedAlignmentResult::FromJson(codec->Serialize(aligned));auto previous=aligned->Words;
        if(previous->Words->Count!=words->Words->Count||Math::Abs(previous->Duration-words->Duration)>.1)throw gcnew FormatException("Transcript timing must describe the same recording and words.");
        auto segments=gcnew List<array<double>^>();double oldEnd=0,newEnd=0;
        for(int i=0;i<words->Words->Count;++i)
        {
            auto old=previous->Words[i];auto next=words->Words[i];
            if(!String::Equals(old->Text,next->Text,StringComparison::OrdinalIgnoreCase))throw gcnew FormatException("Aligned word text changed. Re-align the transcript before editing its timing.");
            if(next->Start<newEnd||next->End<=next->Start||next->End>words->Duration)throw gcnew FormatException("Words need positive, ordered, non-overlapping intervals within the recording.");
            if(old->Start>oldEnd)segments->Add(gcnew array<double>{oldEnd,old->Start,newEnd,next->Start});
            segments->Add(gcnew array<double>{old->Start,old->End,next->Start,next->End});oldEnd=old->End;newEnd=next->End;
        }
        if(oldEnd<previous->Duration)segments->Add(gcnew array<double>{oldEnd,previous->Duration,newEnd,words->Duration});
        auto phones=gcnew List<Odyssey::Classes::Systems::Dialogue::Phonetics::TimedPhoneme^>();int segment=0;double last=0;
        for each(auto phone in aligned->Phonemes->Items)
        {
            while(segment<segments->Count&&segments[segment][1]<=phone->Start)++segment;
            for(int i=segment;i<segments->Count&&segments[i][0]<phone->End;++i)
            {
                auto s=segments[i];double a=Math::Max(phone->Start,s[0]),b=Math::Min(phone->End,s[1]);if(b<=a||s[3]<=s[2])continue;
                auto copy=gcnew Odyssey::Classes::Systems::Dialogue::Phonetics::TimedPhoneme();copy->Symbol=phone->Symbol;copy->Word=phone->Word;copy->Ipa=phone->Ipa;copy->Confidence=phone->Confidence;
                copy->Start=Math::Max(last,s[2]+(a-s[0])/(s[1]-s[0])*(s[3]-s[2]));copy->End=Math::Min(words->Duration,s[2]+(b-s[0])/(s[1]-s[0])*(s[3]-s[2]));
                if(copy->End<=copy->Start)continue;copy->Manual=phone->Manual||Math::Abs(copy->Start-a)>1e-9||Math::Abs(copy->End-b)>1e-9;phones->Add(copy);last=copy->End;
            }
        }
        result->Words=WordRecognitionResult::FromJson(codec->Serialize(words));result->Phonemes->Items=phones;result->Validate();return result;
    }
    void ProductionWorkflow::SaveDialogueEdits(ProductionClip^ clip,String^ expectedScript,String^ expectedReport,DialogueProject^ revised,DialogueAudioMatchReport^ report)
    {
        // Validate everything before writing, then roll back every touched file if a write fails.
        if(DialogueProjectSerializer::Serialize(DialogueProjectSerializer::Load(ScriptPath))!=expectedScript ||
           DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(ClipPath(clip,"matches.json")))->ToJson()!=expectedReport)
            throw gcnew IOException("The script or recording changed since it was opened. Reload before saving these edits.");
        String^ revisedJson=DialogueProjectSerializer::Serialize(revised);
        auto lines=gcnew Dictionary<String^,DialogueLine^>();for each(auto line in revised->Lines)lines[line->Id]=line;
        auto oldLines=gcnew Dictionary<String^,String^>();for each(auto line in DialogueProjectSerializer::Deserialize(expectedScript)->Lines)oldLines[line->Id]=line->Text;
        auto reports=gcnew Dictionary<String^,DialogueAudioMatchReport^>();
        for each(auto recording in Manifest->Clips)
        {
            String^ path=ClipPath(recording,"matches.json");if(!File::Exists(path))continue;
            auto updated=recording->Id==clip->Id?DialogueAudioMatchReport::FromJson(report->ToJson()):DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));
            for each(auto match in updated->Matches)
            {
                DialogueLine^ line;if(!lines->TryGetValue(match->DialogueId,line))continue;
                if(match->Text!=line->Text||(oldLines->ContainsKey(line->Id)&&oldLines[line->Id]!=line->Text)){match->Text=line->Text;match->NeedsReview=true;match->MatchedWords=0;match->ScriptWords=0;match->Coverage=0;}
            }
            reports[path]=DialogueAudioMatchReport::FromJson(updated->ToJson());
        }
        auto originals=gcnew Dictionary<String^,String^>();originals[ScriptPath]=File::ReadAllText(ScriptPath);
        for each(auto entry in reports)originals[entry.Key]=File::ReadAllText(entry.Key);
        for each(auto recording in Manifest->Clips){auto path=ClipPath(recording,"generation.txt");originals[path]=File::Exists(path)?File::ReadAllText(path):nullptr;}
        String^ history=Path::Combine(DirectoryPath,"History","Dialogue-"+Guid::NewGuid().ToString("N"));Directory::CreateDirectory(history);
        File::Copy(ScriptPath,Path::Combine(history,"screenplay.json"));for each(auto recording in Manifest->Clips)if(File::Exists(ClipPath(recording,"matches.json")))File::Copy(ClipPath(recording,"matches.json"),Path::Combine(history,recording->Id+"-matches.json"));
        try
        {
            DialogueProjectSerializer::WriteAtomic(ScriptPath,revisedJson);String^ revision=Hash(ScriptPath);
            for each(auto entry in reports){entry.Value->ScreenplaySha256=revision;DialogueProjectSerializer::WriteAtomic(entry.Key,entry.Value->ToJson());}
            for each(auto recording in Manifest->Clips)File::Delete(ClipPath(recording,"generation.txt"));
        }
        catch(Exception^)
        {
            for each(auto entry in originals){if(entry.Value==nullptr)File::Delete(entry.Key);else DialogueProjectSerializer::WriteAtomic(entry.Key,entry.Value);}throw;
        }
        Log("Saved Dialogue Sync / LipSync Director Cues to the project screenplay. Regenerate animation to apply the changes.");
    }
    void ProductionWorkflow::SaveTranscript(ProductionClip^ clip,WordRecognitionResult^ words)
    {
        RequireCharacter(); words->Validate(); auto script=DialogueProjectSerializer::Load(ScriptPath);
        double end=0;for each(auto word in words->Words){if(word->Start<end||word->End<=word->Start||word->End>words->Duration)throw gcnew FormatException("Word timings must be ordered, non-overlapping and within the recording.");end=word->End;}
        auto codec=gcnew JavaScriptSerializer();codec->MaxJsonLength=32000000;words=WordRecognitionResult::FromJson(codec->Serialize(words));
        if(!words->Provider->StartsWith("User-reviewed transcript / "))words->Provider="User-reviewed transcript / "+words->Provider;
        String^ alignmentPath=ClipPath(clip,"alignment.json");ForcedAlignmentResult^ retimed=nullptr;
        if(File::Exists(alignmentPath)&&!File::Exists(ClipPath(clip,"alignment-stale.txt")))retimed=RetimeAlignment(ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(alignmentPath)),words);
        auto report=DialogueAudioMatcher::MatchRecording(script->Lines,words,Manifest->Character,CancellationToken::None);
        report->RecordingName=clip->AudioFile; report->RecordingSha256=Hash(ClipPath(clip,clip->AudioFile));
        report->ScreenplaySha256=Hash(ScriptPath);
        Backup(clip);File::Delete(ClipPath(clip,"generation.txt"));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"transcript-edits.json"),codec->Serialize(words));
        if(retimed!=nullptr)DialogueProjectSerializer::WriteAtomic(alignmentPath,codec->Serialize(retimed));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"matches.json"),report->ToJson()); Log("Saved transcript corrections for "+clip->Name);
    }
    void ProductionWorkflow::Generate(ProductionClip^ clip,CancellationToken cancellation,Action<String^>^ progress)
    {
        RequireCharacter();
        auto report=Match(clip,cancellation);
        bool current=AnimationCurrent(clip);
        DialogueProject^ previous=File::Exists(ClipPath(clip,"recording.json"))?DialogueProjectSerializer::Load(ClipPath(clip,"recording.json")):nullptr;
        // A completed project is authoritative: preserve all manual curve and phoneme edits.
        if(current)
        {
            auto saved=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));
            if(saved->Lines->Count==1 && saved->Lines[0]->Phonemes!=nullptr && saved->Lines[0]->Animation!=nullptr)
            {
                auto line=saved->Lines[0]; bool detailed=false;
                for each(auto curve in line->Animation->Curves) if(curve->Channel=="upperLipDown") detailed=true;
                if(!Manifest->GenerationSettings->Matches(line->Animation->GenerationSettings) || !detailed || line->Animation->GenerationInterpolation!=Manifest->GenerationInterpolation || line->Animation->FramesPerSecond!=Manifest->FramesPerSecond || line->Animation->ArticulationVersion!=FacialAnimationGenerator::CurrentVersion || Math::Abs(line->Animation->AnticipationSeconds-Manifest->AnticipationSeconds)>0.000001)
                {
                    progress("Upgrading mouth articulation; preserving manual and locked tracks: "+clip->Name);
                    bool phonesChanged=false;
                    if(line->Animation->ArticulationVersion<24 && !File::Exists(ClipPath(clip,"transcript-edits.json"))) {
                        auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile));
                        if(line->Animation->ArticulationVersion<19)
                            phonesChanged=VoicedRelease::ExtendFinalL(audio,line->Phonemes,cancellation)>0;
                        if(BreathRecovery::Recover(audio,line->Phonemes,cancellation)>0) {
                            phonesChanged=true;
                            Log("Detected an intake in a pause. Review GASP in the speech editor.");
                        }
                    }
                    auto animation=FacialAnimationGenerator::Generate(line->Phonemes,Manifest->FramesPerSecond,1.0,line->Animation,Manifest->AnticipationSeconds,Manifest->GenerationInterpolation,Manifest->GenerationSettings);
                    ApplyDirections(animation,report,cancellation);
                    auto baked=MetaHumanFaceMap::BakePreview(animation,saved->Rig,cancellation);
                    for each(auto curve in baked->Curves) { bool exists=false;for each(auto retained in animation->Curves)if(retained->Channel==curve->Channel)exists=true;if(!exists)animation->Curves->Add(curve); }
                    line->Animation=animation; saved->AnticipationSeconds=Manifest->AnticipationSeconds;saved->FramesPerSecond=Manifest->FramesPerSecond;saved->GenerationInterpolation=Manifest->GenerationInterpolation;saved->GenerationSettings=Manifest->GenerationSettings->Copy();
                    String^ history=Path::Combine(ClipPath(clip,""),"History",DateTime::UtcNow.ToString("yyyyMMdd-HHmmss-fff"));Directory::CreateDirectory(history);
                    File::Copy(ClipPath(clip,"recording.json"),Path::Combine(history,"recording.json"),false);
                    cancellation.ThrowIfCancellationRequested();DialogueProjectSerializer::Save(saved,ClipPath(clip,"recording.json"));
                    if(phonesChanged)DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"phonemes.json"),PerformanceResourceSerializer::WritePhonemes(line->Phonemes));
                    Log("Upgraded mouth curves. Previous recording saved in "+history);
                }
            }
            if(saved->Lines->Count==1 && saved->Lines[0]->Phonemes==nullptr && saved->Lines[0]->Animation!=nullptr)
            {
                auto animation=saved->Lines[0]->Animation;
                if(!Manifest->GenerationSettings->Matches(animation->GenerationSettings)||animation->GenerationInterpolation!=Manifest->GenerationInterpolation||animation->FramesPerSecond!=Manifest->FramesPerSecond)
                {
                    Backup(clip);
                    for(int i=animation->Curves->Count-1;i>=0;--i){auto curve=animation->Curves[i];if(curve->RigBaked&&!curve->Manual&&!curve->Locked)animation->Curves->RemoveAt(i);}
                    for each(auto curve in animation->Curves)if(!curve->Manual&&!curve->Locked)FacialAnimationGenerator::ConfigureCurve(curve,Manifest->GenerationInterpolation,Manifest->GenerationSettings);
                    animation->GenerationSettings=Manifest->GenerationSettings->Copy();animation->GenerationInterpolation=Manifest->GenerationInterpolation;animation->FramesPerSecond=Manifest->FramesPerSecond;saved->GenerationInterpolation=Manifest->GenerationInterpolation;saved->GenerationSettings=Manifest->GenerationSettings->Copy();saved->FramesPerSecond=Manifest->FramesPerSecond;
                    ApplyDirections(animation,report,cancellation);
                    auto baked=MetaHumanFaceMap::BakePreview(animation,saved->Rig,cancellation);for each(auto curve in baked->Curves){bool exists=false;for each(auto retained in animation->Curves)if(retained->Channel==curve->Channel)exists=true;if(!exists)animation->Curves->Add(curve);}
                    cancellation.ThrowIfCancellationRequested();DialogueProjectSerializer::Save(saved,ClipPath(clip,"recording.json"));
                }
            }
            Export(clip,cancellation); return;
        }
        bool matchedCharacter=false; for each(auto match in report->Matches) if(String::Equals(match->Character,Manifest->Character,StringComparison::OrdinalIgnoreCase)) matchedCharacter=true;
        if(!matchedCharacter) throw gcnew InvalidOperationException("No spoken lines matched the selected character. Review the character and transcript before creating animation.");
        if(previous!=nullptr) Backup(clip);
        if(File::Exists(ClipPath(clip,"source.lip"))) { GenerateLegacy(clip,cancellation); return; }
        auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile));
        ForcedAlignmentResult^ aligned;
        if(File::Exists(ClipPath(clip,"alignment.json")) && !File::Exists(ClipPath(clip,"alignment-stale.txt"))) aligned=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(ClipPath(clip,"alignment.json")));
        else
        {
            progress("4 / 6  Aligning words and phonemes: "+clip->Name);
            String^ root=Setting("ODYSSEY_ALIGNMENT_ROOT",ApplicationPaths::SharedPath("Tools/LipSyncAlignment"));
            auto provider=gcnew ExternalForcedAlignmentProvider(root,Setting("ODYSSEY_ALIGNMENT_WORKER",Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers/align_phonemes.py")),Path::Combine(root,"models"));
            // Decoder padding may differ slightly from the recognizer; PCM duration is authoritative.
            if(Math::Abs(report->Recognition->Duration-audio->Duration)>.5) throw gcnew FormatException("Recognition and decoded recording duration differ.");
            report->Recognition->Duration=audio->Duration;
            aligned=provider->AlignWords(audio,report->Recognition,cancellation);
            auto codec=gcnew JavaScriptSerializer(); codec->MaxJsonLength=32000000;
            DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"alignment.json"),codec->Serialize(aligned));
            File::Delete(ClipPath(clip,"alignment-stale.txt"));
        }
        auto script=DialogueProjectSerializer::Load(ScriptPath);
        String^ edits=ClipPath(clip,"transcript-edits.json");if(File::Exists(edits))
        {
            aligned=RetimeAlignment(aligned,WordRecognitionResult::FromJson(PerformanceResourceSerializer::ReadFile(edits)));
            auto codec=gcnew JavaScriptSerializer();codec->MaxJsonLength=32000000;
            DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"alignment.json"),codec->Serialize(aligned));
        }
        else if(HmphRecovery::Recover(audio,aligned,report,script->Lines,cancellation,
            gcnew Action<String^>(this,&ProductionWorkflow::Log))>0)
        {
            auto codec=gcnew JavaScriptSerializer();codec->MaxJsonLength=32000000;
            DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"alignment.json"),codec->Serialize(aligned));
            auto recognized=DialogueAudioMatcher::MatchRecording(script->Lines,report->Recognition,Manifest->Character,cancellation);
            report->RecognizedTokens=recognized->RecognizedTokens;
            report->MatchedTokens=recognized->MatchedTokens;
            report->RecordingCoverage=recognized->RecordingCoverage;
        }
        cancellation.ThrowIfCancellationRequested(); progress("5 / 6  Creating MetaHuman animation: "+clip->Name);
        auto project=gcnew DialogueProject(); project->Name=clip->Name; project->FramesPerSecond=Manifest->FramesPerSecond; project->AnticipationSeconds=Manifest->AnticipationSeconds;project->GenerationInterpolation=Manifest->GenerationInterpolation;project->GenerationSettings=Manifest->GenerationSettings->Copy(); project->Rig=MetaHumanFaceMap::CreatePreviewProfile();
        auto line=gcnew DialogueLine(); line->Id=clip->Id; line->Character=Manifest->Character; line->AudioPath=Manifest->StorageLayout=="folders-v1"?"Audio/"+clip->Id+"/"+clip->AudioFile:clip->AudioFile;
        line->Scene=report->Matches->Count==0?"Unmatched recording":report->Matches[0]->Scene;
        auto text=gcnew StringBuilder(); for each(auto word in aligned->Words->Words) { if(text->Length>0) text->Append(" "); text->Append(word->Text); }
        line->Text=text->ToString(); line->Direction="Acoustically aligned recording. Speaker associations remain in matches.json. Review transcript and pronunciation before final export.";
        auto alignedMatches=DialogueAudioMatcher::MatchRecording(script->Lines,aligned->Words,Manifest->Character,cancellation);
        report->Matches=alignedMatches->Matches;
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"matches.json"),report->ToJson());
        line->Phonemes=DialogueAudioMatcher::CharacterPhonemes(aligned->Phonemes,alignedMatches); line->Phonemes->DialogueId=line->Id;
        if(!File::Exists(edits)) {
            VoicedRelease::ExtendFinalL(audio,line->Phonemes,cancellation);
            if(BreathRecovery::Recover(audio,line->Phonemes,cancellation)>0)
                Log("Detected an intake in a pause. Review GASP in the speech editor.");
        }
        bool sameCharacter=previous!=nullptr && previous->Lines->Count==1 && previous->Lines[0]->Character==Manifest->Character;
        if(previous!=nullptr&&previous->Lines->Count==1)line->Markers=previous->Lines[0]->Markers;
        if(sameCharacter) project->Rig=previous->Rig;
        auto animation=FacialAnimationGenerator::Generate(line->Phonemes,Manifest->FramesPerSecond,1.0,sameCharacter?previous->Lines[0]->Animation:nullptr,Manifest->AnticipationSeconds,Manifest->GenerationInterpolation,Manifest->GenerationSettings);
        ApplyDirections(animation,report,cancellation);
                    auto baked=MetaHumanFaceMap::BakePreview(animation,project->Rig,cancellation);
        // Retain abstract channels for the schematic/editor alongside the exact precomputed FDS curves.
        line->Animation=animation; for each(auto curve in baked->Curves) { bool exists=false; for each(auto retained in animation->Curves) if(retained->Channel==curve->Channel) exists=true; if(!exists) animation->Curves->Add(curve); }
        line->Status=DialogueStatus::Animated; project->Lines->Add(line); project->Screenplay=ScreenplayParser::ToTaggedText(project->Lines);
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"phonemes.json"),PerformanceResourceSerializer::WritePhonemes(line->Phonemes));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"animation.json"),PerformanceResourceSerializer::WriteAnimation(baked));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"rig.json"),PerformanceResourceSerializer::WriteRig(project->Rig));
        cancellation.ThrowIfCancellationRequested(); DialogueProjectSerializer::Save(project,ClipPath(clip,"recording.json"));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"generation.txt"),GenerationKey(clip));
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
        auto project=gcnew DialogueProject(); project->Name=clip->Name; project->FramesPerSecond=Manifest->FramesPerSecond; project->AnticipationSeconds=Manifest->AnticipationSeconds;project->GenerationInterpolation=Manifest->GenerationInterpolation;project->GenerationSettings=Manifest->GenerationSettings->Copy(); project->Rig=MetaHumanFaceMap::CreatePreviewProfile();
        auto line=gcnew DialogueLine(); line->Id=clip->Id; line->Character=Manifest->Character; line->AudioPath=Manifest->StorageLayout=="folders-v1"?"Audio/"+clip->Id+"/"+clip->AudioFile:clip->AudioFile;
        if(File::Exists(ClipPath(clip,"recording.json"))){auto previous=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));if(previous->Lines->Count==1)line->Markers=previous->Lines[0]->Markers;}
        line->Text=clip->Name; line->Direction="Imported KotOR LIP V1.0 timed visemes. Mouth retargeting requires review; no word or phoneme recognition inferred.";
        animation->GenerationSettings=Manifest->GenerationSettings->Copy();animation->GenerationInterpolation=Manifest->GenerationInterpolation;animation->DialogueId=line->Id; animation->FramesPerSecond=Manifest->FramesPerSecond; line->Animation=animation;
        auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(ClipPath(clip,"matches.json")));
        for each(auto curve in animation->Curves)
        {
            auto keys=gcnew List<FacialKey^>();
            int samples=static_cast<int>(Math::Ceiling(animation->Duration*Manifest->FramesPerSecond));
            for(int sample=0;sample<=samples;++sample)
            {
                double time=Math::Min(animation->Duration,sample/static_cast<double>(Manifest->FramesPerSecond)); bool active=false;
                for each(auto match in report->Matches) if(String::Equals(match->Character,Manifest->Character,StringComparison::OrdinalIgnoreCase) && time>=match->Start && time<match->End) { active=true; break; }
                auto key=gcnew FacialKey(); key->Time=time; key->Value=active?animation->Evaluate(curve->Channel,time):0; key->Interpolation=FacialInterpolation::Linear; keys->Add(key);
            }
            curve->Keys=keys;FacialAnimationGenerator::ConfigureCurve(curve,Manifest->GenerationInterpolation,Manifest->GenerationSettings);
        }
        ApplyDirections(animation,report,cancellation);
                    auto baked=MetaHumanFaceMap::BakePreview(animation,project->Rig,cancellation); for each(auto curve in baked->Curves) animation->Curves->Add(curve);
        line->Status=DialogueStatus::Animated; project->Lines->Add(line); project->Screenplay=ScreenplayParser::ToTaggedText(project->Lines);
        cancellation.ThrowIfCancellationRequested(); DialogueProjectSerializer::Save(project,ClipPath(clip,"recording.json"));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"generation.txt"),GenerationKey(clip)); Export(clip,cancellation);
        Log("Converted legacy timed mouth poses to MetaHuman curves: "+clip->Name);
    }
    void ProductionWorkflow::RetimeDirections(ProductionClip^ clip,CancellationToken cancellation)
    {
        RequireCharacter();
        if(!AnimationCurrent(clip))throw gcnew InvalidOperationException("Create animation for the current screenplay and selected character before applying direction timing.");
        auto saved=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));
        if(saved->Lines->Count!=1||saved->Lines[0]->Animation==nullptr||saved->Lines[0]->Character!=Manifest->Character)throw gcnew InvalidOperationException("Load the selected character's recording first.");
        auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(ClipPath(clip,"matches.json")));
        auto animation=saved->Lines[0]->Animation;
        for(int i=animation->Curves->Count-1;i>=0;--i){auto c=animation->Curves[i];if(c->RigBaked&&!c->Manual&&!c->Locked)animation->Curves->RemoveAt(i);}
        ApplyDirections(animation,report,cancellation);
        auto baked=MetaHumanFaceMap::BakePreview(animation,saved->Rig,cancellation);
        for each(auto c in baked->Curves){bool retained=false;for each(auto existing in animation->Curves)if(existing->Channel==c->Channel)retained=true;if(!retained)animation->Curves->Add(c);}
        cancellation.ThrowIfCancellationRequested();Backup(clip);DialogueProjectSerializer::Save(saved,ClipPath(clip,"recording.json"));Export(clip,cancellation);
        Log("Applied direction timing; speech and manual/locked curves preserved: "+clip->Name);
    }
    void ProductionWorkflow::ApplyDirections(FacialAnimation^ animation,DialogueAudioMatchReport^ report,CancellationToken cancellation)
    {
        auto script=DialogueProjectSerializer::Load(ScriptPath);
        auto warnings=Odyssey::Classes::Systems::Dialogue::Expressions::LipSyncDirectionAuthoring::Apply(animation,script->Lines,report,cancellation);
        for each(String^ warning in warnings)Log("LipSync Directions review: "+warning);
    }
    void ProductionWorkflow::Export(ProductionClip^ clip,CancellationToken cancellation)
    {
        RequireCharacter();
        if(!AnimationCurrent(clip)) throw gcnew InvalidOperationException("Create animation for the selected character before exporting.");
        auto project=DialogueProjectSerializer::Load(ClipPath(clip,"recording.json"));
        if(project->Lines->Count!=1 || project->Lines[0]->Animation==nullptr) throw gcnew FormatException("Recording has no animation to export.");
        auto baked=MetaHumanFaceMap::BakePreview(project->Lines[0]->Animation,project->Rig,cancellation);
        Directory::CreateDirectory(Path::GetDirectoryName(ClipPath(clip,"curves.csv")));
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"curves.csv"),Odyssey::Classes::Systems::Dialogue::Export::UnrealCurveTableExporter::Write(baked,cancellation));
        auto audio=Interoperability::AudioImporter::Load(ClipPath(clip,clip->AudioFile)); cancellation.ThrowIfCancellationRequested();
        File::WriteAllBytes(ClipPath(clip,"unreal-audio.wav"),audio->ToWave());
        DialogueProjectSerializer::WriteAtomic(ClipPath(clip,"animation.json"),PerformanceResourceSerializer::WriteAnimation(baked));
        Log("Exported standard Unreal CurveTable CSV + PCM WAV for "+clip->Name);
    }
    void ProductionWorkflow::Log(String^ message) { File::AppendAllText(Path::Combine(DirectoryPath,"processing.log"),DateTime::UtcNow.ToString("o")+" "+message+Environment::NewLine,Encoding::UTF8); }
}}
