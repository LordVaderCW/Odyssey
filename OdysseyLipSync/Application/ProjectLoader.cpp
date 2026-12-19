#include "ProjectLoader.h"
#include "../Interoperability/AudioImporter.h"
using namespace System::IO;
using namespace System::Web::Script::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Application {
    PreparedDocument^ ProjectLoader::LoadClip(ProductionWorkflow^ model,ProductionClip^ clip,System::Threading::CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        String^ path=model->ClipPath(clip,"recording.json");
        bool current=model->AnimationCurrent(clip);
        auto project=current?DialogueProjectSerializer::Load(path):gcnew DialogueProject();
        token.ThrowIfCancellationRequested();
        auto result=PreparedDocument::Create(project,current?path:"",project->Lines->Count?0:-1);
        result->PrepareAudio(Interoperability::AudioImporter::Load(model->ClipPath(clip,clip->AudioFile)));
        token.ThrowIfCancellationRequested();
        path=model->ClipPath(clip,"matches.json");
        if(File::Exists(path))result->Matches=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));
        token.ThrowIfCancellationRequested();return result;
    }
    PreparedProject^ ProjectLoader::Load(String^ path,System::Threading::CancellationToken token)
    {
        token.ThrowIfCancellationRequested();path=Path::GetFullPath(path);
        auto codec=gcnew JavaScriptSerializer();codec->MaxJsonLength=32000000;codec->RecursionLimit=64;
        auto envelope=dynamic_cast<Dictionary<String^,Object^>^>(codec->DeserializeObject(PerformanceResourceSerializer::ReadFile(path)));
        String^ format=envelope!=nullptr&&envelope->ContainsKey("Format")?dynamic_cast<String^>(envelope["Format"]):nullptr;
        envelope=nullptr;
        if(format!="odyssey.production"&&format!="odlg")throw gcnew FormatException("Choose a production workspace (production.json) or a dialogue project (.json or .odlg). This file is not a supported project.");
        auto result=gcnew PreparedProject();result->RequestedPath=path;
        DialogueProject^ document=nullptr;
        if(format=="odyssey.production")result->Workflow=ProductionWorkflow::Open(path);
        else {
            document=DialogueProjectSerializer::Load(path);
            String^ companion=Path::Combine(Path::GetDirectoryName(path),"production.json");
            if(File::Exists(companion))result->Workflow=ProductionWorkflow::Open(companion);
            if(result->Workflow==nullptr){
                String^ parent=Path::GetDirectoryName(Path::GetDirectoryName(path));
                for(int depth=0;depth<2&&parent!=nullptr&&result->Workflow==nullptr;++depth,parent=Path::GetDirectoryName(parent))
                    for each(String^ name in gcnew array<String^>{"production.json","production.olwf"}){
                        String^ candidate=Path::Combine(parent,name);if(!File::Exists(candidate))continue;
                        auto model=ProductionWorkflow::Open(candidate);
                        for each(auto clip in model->Manifest->Clips)if(String::Equals(model->ClipPath(clip,"recording.json"),path,StringComparison::OrdinalIgnoreCase)||String::Equals(model->ClipPath(clip,"recording.odlg"),path,StringComparison::OrdinalIgnoreCase)){result->Workflow=model;result->ClipId=clip->Id;break;}
                    }
            }
        }
        token.ThrowIfCancellationRequested();
        if(result->Workflow!=nullptr&&result->Workflow->Manifest->Clips->Count>0){
            auto clip=result->Workflow->Manifest->Clips[0];for each(auto candidate in result->Workflow->Manifest->Clips)if(candidate->Id==result->ClipId)clip=candidate;result->ClipId=clip->Id;
            result->Document=LoadClip(result->Workflow,clip,token);return result;
        }
        if(document==nullptr)document=gcnew DialogueProject();
        int selected=document->Lines->Count?0:-1;
        for(int i=0;i<document->Lines->Count;++i)if(!String::IsNullOrEmpty(document->Lines[i]->AudioPath)){selected=i;break;}
        result->Document=PreparedDocument::Create(document,format=="odlg"?path:"",selected);
        if(selected>=0&&!String::IsNullOrEmpty(document->Lines[selected]->AudioPath)){
            String^ audio=Path::GetFullPath(Path::Combine(Path::GetDirectoryName(path),document->Lines[selected]->AudioPath));
            if(File::Exists(audio)){
                result->Document->PrepareAudio(Interoperability::AudioImporter::Load(audio));
                String^ matches=Path::Combine(Path::GetDirectoryName(path),"matches.json");
                if(File::Exists(matches))try{
                    auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(matches));
                    auto hash=System::Security::Cryptography::SHA256::Create();auto stream=File::OpenRead(audio);String^ digest;
                    try{digest=BitConverter::ToString(hash->ComputeHash(stream))->Replace("-","");}finally{delete stream;delete hash;}
                    if(!String::Equals(digest,report->RecordingSha256,StringComparison::OrdinalIgnoreCase)||Math::Abs(report->Recognition->Duration-result->Document->Audio->Duration)>.25)throw gcnew FormatException("Saved matches belong to another recording.");
                    result->Document->Matches=report;
                }catch(Exception^ error){result->Warning="Matching report skipped: "+error->Message;}
            }
            else result->Warning="Associated recording is missing: "+audio+". Use Audio > Associate audio to locate it.";
        }
        token.ThrowIfCancellationRequested();
        if(result->Workflow==nullptr){
            // Keep the guided workspace beside a standalone document, as before.
            auto model=ProductionWorkflow::Create(Path::GetDirectoryName(path));
            if(document->Lines->Count>0||!String::IsNullOrWhiteSpace(document->Screenplay)){
                auto script=DialogueProjectSerializer::Deserialize(result->Document->Baseline);
                if(script->Lines->Count==0)script->Lines=ScreenplayParser::Parse(script->Screenplay,script->Lines);
                if(script->Lines->Count>0){DialogueProjectSerializer::Save(script,Path::Combine(model->DirectoryPath,"screenplay.json"));model->Manifest->ScriptName=Path::GetFileName(path);model->Save();}
            }
            result->Workflow=model;
        }
        token.ThrowIfCancellationRequested();return result;
    }
}}
