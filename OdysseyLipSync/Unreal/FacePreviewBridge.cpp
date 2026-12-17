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
    void FacePreviewBridge::Send(Application::DocumentSession^ session)
    {
        if(disposed_ || worker_->IsBusy) return;
        auto packet=gcnew Dictionary<String^,Object^>();
        packet["Format"]="odyssey.face-frame";packet["Version"]=1;packet["Session"]=id_;
        packet["Sequence"]=++sequence_;packet["Seconds"]=session->Position;packet["Active"]=true;
        packet["Curves"]=MetaHumanFaceMap::EvaluatePreview(session->Animation,session->Position,session->UpperFacePreview,session->Project->Rig);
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
