// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "FacePreviewBridge.h"
using namespace System::IO;
using namespace System::Collections::Generic;
using namespace System::Web::Script::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
namespace OdysseyLipSync { namespace Unreal {
    FacePreviewBridge::FacePreviewBridge()
    {
        id_=Guid::NewGuid().ToString("N");
        String^ directory=Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/Preview/"+id_);
        Directory::CreateDirectory(directory); path_=Path::Combine(directory,"frame.json");
        status_="Waiting for Unreal preview. Playback and scrubbing remain in OdysseyLipSync.";
        worker_=gcnew BackgroundWorker();
        worker_->DoWork+=gcnew DoWorkEventHandler(this,&FacePreviewBridge::Write);
        worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&FacePreviewBridge::Written);
    }
    FacePreviewBridge::~FacePreviewBridge()
    {
        disposed_=true;
        if(worker_!=nullptr && !worker_->IsBusy) { delete worker_;worker_=nullptr; }
    }
    void FacePreviewBridge::RequestOpen()
    {
        if(disposed_)throw gcnew ObjectDisposedException("FacePreviewBridge");
        ready_=false;requested_=DateTime::UtcNow;
        String^ request=path_+".open.json";String^ temporary=request+".tmp";
        File::WriteAllText(temporary,"{\"Version\":1,\"Action\":\"Open\"}");
        if(File::Exists(request))File::Replace(temporary,request,nullptr);else File::Move(temporary,request);
    }
    Dictionary<String^,Object^>^ FacePreviewBridge::Transition(Application::DocumentSession^ session)
    {
        auto line=session->SelectedLine;
        if(line==nullptr||line->Phonemes==nullptr||session->Animation==nullptr)return nullptr;
        auto phones=line->Phonemes->Items;double time=session->Position;
        int lo=0,hi=phones->Count;
        while(lo<hi){int mid=lo+(hi-lo)/2;if(phones[mid]->Start<=time)lo=mid+1;else hi=mid;}
        int current=lo-1;
        if(current<0||time>=phones[current]->End||phones[current]->Symbol=="SIL"||phones[current]->Symbol=="UNK")return nullptr;
        int boundary=-1;double distance=Double::MaxValue;
        for(int i=Math::Max(1,current);i<=Math::Min(phones->Count-1,current+1);++i)
        {
            auto a=phones[i-1];auto b=phones[i];
            if(a->Symbol=="SIL"||a->Symbol=="UNK"||b->Symbol=="SIL"||b->Symbol=="UNK"||Math::Abs(a->End-b->Start)>.001)continue;
            double d=Math::Abs(time-b->Start);if(d<distance){boundary=i;distance=d;}
        }
        if(boundary<0)return nullptr;
        auto before=phones[boundary-1];auto after=phones[boundary];
        double start=(before->Start+before->End)/2,end=(after->Start+after->End)/2;
        auto from=MetaHumanFaceMap::EvaluatePreview(session->Animation,start,nullptr,session->Project->Rig);
        auto to=MetaHumanFaceMap::EvaluatePreview(session->Animation,end,nullptr,session->Project->Rig);
        auto bindings=MetaHumanFaceMap::CreatePreviewProfile()->Bindings;
        // Native smoothing never changes authored/locked tracks or live eye/brow auditions.
        for each(auto curve in session->Animation->Curves)if(curve->Manual||curve->Locked)
        {
            from->Remove(curve->Channel);to->Remove(curve->Channel);
            for each(auto binding in bindings)if(binding->Source==curve->Channel){from->Remove(binding->Target);to->Remove(binding->Target);}
            if(session->Project->Rig!=nullptr)for each(auto binding in session->Project->Rig->Bindings)if(binding->Source==curve->Channel){from->Remove(binding->Target);to->Remove(binding->Target);}
        }
        auto result=gcnew Dictionary<String^,Object^>();
        result["Start"]=start;result["Boundary"]=after->Start;result["End"]=end;
        result["Word"]=!String::IsNullOrEmpty(before->Word)&&!String::IsNullOrEmpty(after->Word)&&!String::Equals(before->Word,after->Word,StringComparison::OrdinalIgnoreCase);
        int fromWord=session->RecognizedWordIndex(start),toWord=session->RecognizedWordIndex(end);
        if(fromWord>=0&&toWord>=0&&fromWord!=toWord)result["Word"]=true; // Repeated words still have distinct timing intervals.
        result["From"]=from;result["To"]=to;return result;
    }
    void FacePreviewBridge::Send(Application::DocumentSession^ session)
    {
        if(disposed_ || worker_->IsBusy) return;
        auto packet=gcnew Dictionary<String^,Object^>();
        packet["Format"]="odyssey.face-frame";packet["Version"]=1;packet["Session"]=id_;
        packet["Sequence"]=++sequence_;packet["Seconds"]=session->Position;packet["Active"]=true;
        String^ subtitle=session->Subtitle;packet["Subtitle"]=subtitle->Length>8192?subtitle->Substring(0,8189)+"...":subtitle;
        packet["Curves"]=MetaHumanFaceMap::EvaluatePreview(session->Animation,session->Position,session->UpperFacePreview,session->Project->Rig);
        auto transition=Transition(session);if(transition!=nullptr)packet["Transition"]=transition;
        auto json=gcnew JavaScriptSerializer();json->MaxJsonLength=65536;json->RecursionLimit=8;
        worker_->RunWorkerAsync(json->Serialize(packet));
    }
    void FacePreviewBridge::Write(Object^,DoWorkEventArgs^ e)
    {
        auto result=gcnew Dictionary<String^,Object^>();
        result["Ready"]=false;result["Acknowledged"]=DateTime::MinValue;e->Result=result;
        String^ temporary=path_+".tmp";
        File::WriteAllText(temporary,safe_cast<String^>(e->Argument));
        if(File::Exists(path_)) File::Replace(temporary,path_,nullptr); else File::Move(temporary,path_);
        String^ reply=path_+".status.json";
        if(File::Exists(reply) && (gcnew FileInfo(reply))->Length<65536)
        {
            DateTime written=File::GetLastWriteTimeUtc(reply);
            if((DateTime::UtcNow-written).TotalSeconds>3) { result["Status"]="Unreal preview is not acknowledging new frames. Press Open dual preview to reopen its tab.";return; }
            auto json=gcnew JavaScriptSerializer();json->MaxJsonLength=65536;json->RecursionLimit=8;
            auto value=dynamic_cast<Dictionary<String^,Object^>^>(json->DeserializeObject(File::ReadAllText(reply)));
            Object^ state;
            if(value!=nullptr && value->TryGetValue("Status",state))
            {
                result["Status"]=safe_cast<String^>(state);result["Acknowledged"]=written;
                Object^ ready;
                if(value->TryGetValue("ReadyForPlayback",ready) && ready!=nullptr && ready->GetType()==Boolean::typeid)
                {
                    result["Ready"]=ready;
                    if(!safe_cast<bool>(ready))
                    {
                        Object^ appearance;
                        result["Status"]=value->TryGetValue("AppearanceStatus",appearance)?"MetaHuman: "+safe_cast<String^>(appearance):"Preparing MetaHuman appearance.";
                    }
                }
            }
        }
    }
    void FacePreviewBridge::Written(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(disposed_) { delete worker_;worker_=nullptr;return; }
        ready_=false;
        if(e->Error!=nullptr) status_="Preview transport: "+e->Error->Message;
        else if(e->Result!=nullptr)
        {
            auto result=safe_cast<Dictionary<String^,Object^>^>(e->Result);
            ready_=safe_cast<bool>(result["Ready"]);acknowledged_=safe_cast<DateTime>(result["Acknowledged"]);
            Object^ state;if(result->TryGetValue("Status",state))status_=safe_cast<String^>(state);
        }
    }
}}
