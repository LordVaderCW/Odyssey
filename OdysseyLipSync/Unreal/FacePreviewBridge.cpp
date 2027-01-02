// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "FacePreviewBridge.h"
#include "../UI/OdysseyUI.h"
#include <vcclr.h>
#define WIN32_LEAN_AND_MEAN
#include <Windows.h>
#include <shellapi.h>
#pragma comment(lib,"Shell32.lib")
using namespace System::IO;
using namespace System::Collections::Generic;
using namespace System::Web::Script::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
namespace OdysseyLipSync { namespace Unreal {
    FacePreviewBridge::FacePreviewBridge()
    {
        id_=Guid::NewGuid().ToString("N");
        // Session-local, page-file backed. Older peers use the file snapshots.
        String^ name=Guid::Parse(id_).ToString("B")->ToUpperInvariant();
        pin_ptr<const wchar_t> wide=PtrToStringChars(name);
        HANDLE handle=CreateFileMappingW(INVALID_HANDLE_VALUE,nullptr,PAGE_READWRITE,0,655488,wide);
        if(handle!=nullptr){
            if(GetLastError()!=ERROR_ALREADY_EXISTS)slots_=IntPtr(MapViewOfFile(handle,FILE_MAP_ALL_ACCESS,0,0,655488));
            if(slots_==IntPtr::Zero)CloseHandle(handle);else mapping_=IntPtr(handle);
        }
        sequence_=DateTime::UtcNow.Ticks/TimeSpan::TicksPerMillisecond;
        String^ directory=Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/Preview/"+id_);
        Directory::CreateDirectory(directory); path_=Path::Combine(directory,"frame.json");
        status_="Waiting for Unreal preview. Playback and scrubbing remain in OdysseyLipSync.";
        worker_=gcnew BackgroundWorker();
        worker_->DoWork+=gcnew DoWorkEventHandler(this,&FacePreviewBridge::Write);
        worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&FacePreviewBridge::Written);
    }
    void FacePreviewBridge::CloseFrames()
    {
        if(slots_!=IntPtr::Zero){UnmapViewOfFile(slots_.ToPointer());slots_=IntPtr::Zero;}
        if(mapping_!=IntPtr::Zero){CloseHandle(mapping_.ToPointer());mapping_=IntPtr::Zero;}
    }
    // Match FOdysseyLiveFrames. A writer marks its slot odd before
    // changing it. Readers only accept an unchanged, even generation.
    String^ FacePreviewBridge::Exchange(String^ frame)
    {
        if(slots_==IntPtr::Zero||frame->Length>262144)return nullptr;
        auto header=static_cast<LONG*>(slots_.ToPointer());
        const LONG next=(InterlockedCompareExchange(header,0,0)&0x3ffffffe)+2;
        InterlockedExchange(header,next-1);
        header[1]=frame->Length;
        pin_ptr<const wchar_t> text=PtrToStringChars(frame);
        memcpy(header+2,text,frame->Length*sizeof(wchar_t));
        InterlockedExchange(header,next);
        auto response=reinterpret_cast<LONG*>(static_cast<char*>(slots_.ToPointer())+524352);
        const LONG before=InterlockedCompareExchange(response,0,0);
        if(!before||(before&1)||before==returnStamp_)return nullptr;
        const int count=response[1];
        if(count<=0||count>65536)return nullptr;
        auto copy=gcnew String(reinterpret_cast<const wchar_t*>(response+2),0,count);
        if(InterlockedCompareExchange(response,0,0)!=before)return nullptr;
        returnStamp_=before;
        return copy;
    }
    FacePreviewBridge::~FacePreviewBridge()
    {
        disposed_=true;pending_=nullptr;
        if(worker_!=nullptr && !worker_->IsBusy) { CloseFrames();delete worker_;worker_=nullptr; }
    }
    void FacePreviewBridge::RequestOpen()
    {
        if(disposed_)throw gcnew ObjectDisposedException("FacePreviewBridge");
        ready_=false;requested_=DateTime::UtcNow;requestedSequence_=sequence_+1;
        String^ request=path_+".open.json";String^ temporary=request+".tmp";
        File::WriteAllText(temporary,"{\"Version\":1,\"Action\":\"Open\"}");
        if(File::Exists(request))File::Replace(temporary,request,nullptr);else File::Move(temporary,request);
    }
    void FacePreviewBridge::Connect(String^ framePath)
    {
        if(disposed_)throw gcnew ObjectDisposedException("FacePreviewBridge");
        if(String::IsNullOrWhiteSpace(framePath)||!Path::IsPathRooted(framePath))throw gcnew ArgumentException("The running editor must use an absolute preview stream path.");
        String^ next=Path::GetFullPath(framePath);
        Directory::CreateDirectory(Path::GetDirectoryName(next));
        path_=next;pending_=nullptr;ready_=false;feedback_=nullptr;acknowledged_=DateTime::MinValue;
        status_="Connecting the current recording to the running Unreal preview.";
    }
    bool FacePreviewBridge::TryEditorEndpoint(String^ commandLine,String^ project,String^% framePath)
    {
        framePath=nullptr;
        if(String::IsNullOrWhiteSpace(commandLine)||String::IsNullOrWhiteSpace(project))return false;
        String^ target=Path::GetFullPath(project);bool matches=false;
        pin_ptr<const wchar_t> command=PtrToStringChars(commandLine);int count=0;
        LPWSTR* arguments=CommandLineToArgvW(command,&count);
        if(arguments==nullptr)return false;
        try
        {
            for(int i=1;i<count;++i)
            {
                String^ argument=gcnew String(arguments[i]);
                if(argument->StartsWith("-run=",StringComparison::OrdinalIgnoreCase)||argument->Equals("-game",StringComparison::OrdinalIgnoreCase))return false;
                if(argument->StartsWith("-OdysseyFaceFrame=",StringComparison::OrdinalIgnoreCase))framePath=argument->Substring(18);
                else
                {
                    String^ candidate=argument->StartsWith("-project=",StringComparison::OrdinalIgnoreCase)?argument->Substring(9):argument;
                    if(candidate->EndsWith(".uproject",StringComparison::OrdinalIgnoreCase)&&Path::IsPathRooted(candidate)&&String::Equals(Path::GetFullPath(candidate),target,StringComparison::OrdinalIgnoreCase))matches=true;
                }
            }
        }
        finally {LocalFree(arguments);}
        if(!matches){framePath=nullptr;return false;}
        if(String::IsNullOrEmpty(framePath))framePath=Path::Combine(Path::GetDirectoryName(target),"Saved/OdysseyPreview/frame.json");
        if(!Path::IsPathRooted(framePath))throw gcnew InvalidOperationException("The running preview uses a relative stream path. Reopen that editor with an absolute OdysseyFaceFrame path.");
        framePath=Path::GetFullPath(framePath);return true;
    }
    System::Diagnostics::Process^ FacePreviewBridge::FindEditor(String^ project,String^% framePath)
    {
        framePath=nullptr;
        auto search=gcnew System::Management::ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'UnrealEditor.exe'");
        try
        {
            auto results=search->Get();
            try
            {
                for each(System::Management::ManagementObject^ item in results)
                {
                    try
                    {
                        String^ endpoint;
                        if(!TryEditorEndpoint(dynamic_cast<String^>(item["CommandLine"]),project,endpoint))continue;
                        System::Diagnostics::Process^ editor=nullptr;
                        try {editor=System::Diagnostics::Process::GetProcessById(Convert::ToInt32(item["ProcessId"]));if(editor->HasExited){delete editor;continue;}}
                        catch(ArgumentException^){delete editor;continue;}
                        framePath=endpoint;return editor;
                    }
                    finally {delete item;}
                }
            }
            finally {delete results;}
        }
        finally {delete search;}
        return nullptr;
    }
    Dictionary<String^,Object^>^ FacePreviewBridge::TransitionHeader(Application::DocumentSession^ session)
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
        auto result=gcnew Dictionary<String^,Object^>();
        result["Start"]=start;result["Boundary"]=after->Start;result["End"]=end;
        result["Word"]=!String::IsNullOrEmpty(before->Word)&&!String::IsNullOrEmpty(after->Word)&&!String::Equals(before->Word,after->Word,StringComparison::OrdinalIgnoreCase);
        int fromWord=session->RecognizedWordIndex(start),toWord=session->RecognizedWordIndex(end);
        if(fromWord>=0&&toWord>=0&&fromWord!=toWord)result["Word"]=true; // Repeated words still have distinct timing intervals.
        return result;
    }
    void FacePreviewBridge::SampleTransition(Application::PreviewSample^ sample,Dictionary<String^,Object^>^ result){if(result==nullptr||sample->Animation==nullptr)return;
        auto from=MetaHumanFaceMap::EvaluatePreview(sample->Animation,safe_cast<double>(result["Start"]),sample->Upper,sample->Rig,sample->Layers);
        auto to=MetaHumanFaceMap::EvaluatePreview(sample->Animation,safe_cast<double>(result["End"]),sample->Upper,sample->Rig,sample->Layers);
        auto bindings=MetaHumanFaceMap::CreatePreviewProfile()->Bindings;
        // Native smoothing never changes authored/locked tracks or live eye/brow auditions.
        for each(auto curve in sample->Animation->Curves)if(curve->Manual||curve->Locked)
        {
            from->Remove(curve->Channel);to->Remove(curve->Channel);
            for each(auto binding in bindings)if(binding->Source==curve->Channel){from->Remove(binding->Target);to->Remove(binding->Target);}
            if(sample->Rig!=nullptr)for each(auto binding in sample->Rig->Bindings)if(binding->Source==curve->Channel){from->Remove(binding->Target);to->Remove(binding->Target);}
        }
        result["From"]=from;result["To"]=to;
    }
    Dictionary<String^,Object^>^ FacePreviewBridge::Transition(Application::DocumentSession^ session){session->InvalidatePreview();auto result=TransitionHeader(session);SampleTransition(session->CapturePreview(),result);return result;}
    void FacePreviewBridge::Send(Application::DocumentSession^ session)
    {
        if(disposed_) return;
        auto packet=gcnew Dictionary<String^,Object^>();
        packet["Format"]="odyssey.face-frame";packet["Version"]=1;packet["Session"]=id_;
        packet["ReturnMotion"]=true;packet["SharedFrames"]=slots_!=IntPtr::Zero;
        if(previousAnimation_!=session->Animation||session->Position<previousSeconds_||Math::Abs(session->Position-previousSeconds_)>.15
            ||(!session->IsPlaying&&session->Position!=previousSeconds_)){
            minimumSource_=sequence_+1;feedback_=nullptr;
        }
        previousAnimation_=session->Animation;previousSeconds_=session->Position;
        packet["Sequence"]=++sequence_;packet["Seconds"]=session->Position;packet["Active"]=true;
        packet["ShowSubtitles"]=session->ShowSubtitles;packet["SubtitleRevision"]=session->SubtitleRevision;
        packet["Character"]=session->Matches==nullptr?"":session->Matches->SelectedCharacter;
        String^ subtitle=session->Subtitle;packet["Subtitle"]=subtitle->Length>8192?subtitle->Substring(0,8189)+"...":subtitle;
        bool live=session->LayerPreview!=nullptr||session->UpperFacePreview!=nullptr;packet["LivePreview"]=live;
        // Direct manipulation needs only the current pose, never two extra speech samples.
        auto transition=live?nullptr:TransitionHeader(session);if(transition!=nullptr)packet["Transition"]=transition;
        auto work=gcnew array<Object^>{path_,packet,id_,session->CapturePreview()};
        if(worker_->IsBusy){pending_=work;return;} // Bounded latest-value mailbox; never queue stale drags.
        OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,work);
    }
    void FacePreviewBridge::Write(Object^,DoWorkEventArgs^ e)
    {
        auto work=safe_cast<array<Object^>^>(e->Argument);String^ endpoint=safe_cast<String^>(work[0]);auto packet=safe_cast<Dictionary<String^,Object^>^>(work[1]);auto sample=safe_cast<Application::PreviewSample^>(work[3]);packet["Curves"]=sample->Evaluate();
        packet["Layers"]=MetaHumanFaceMap::EvaluateGraphLayers(sample->Animation,sample->Seconds,sample->Upper,sample->Rig,sample->Layers);
        auto cue=MetaHumanFaceMap::CurrentDirectionCue(sample->Animation,sample->Seconds,sample->Layers);if(cue!=nullptr)packet["DirectionCue"]=cue;
        Object^ transition;if(packet->TryGetValue("Transition",transition))SampleTransition(sample,safe_cast<Dictionary<String^,Object^>^>(transition));auto encoder=gcnew JavaScriptSerializer();encoder->MaxJsonLength=262144;encoder->RecursionLimit=8;
        auto result=gcnew Dictionary<String^,Object^>();
        result["Path"]=endpoint;result["Sequence"]=-1.0;result["Ready"]=false;result["Acknowledged"]=DateTime::MinValue;e->Result=result;
        if(lastEndpoint_!=endpoint){
            lastEndpoint_=endpoint;lastFeedbackWrite_=lastMemory_=lastSnapshot_=nextStatusCheck_=DateTime::MinValue;
            cachedStatus_=nullptr;
        }
        auto jsonFrame=encoder->Serialize(packet);
        auto replyFrame=Exchange(jsonFrame);
        DateTime now=DateTime::UtcNow;
        if(replyFrame!=nullptr){
            try{
                result["Feedback"]=FaceFeedback::Parse(replyFrame,safe_cast<String^>(work[2]));
                lastMemory_=now;
            }catch(Exception^){/* Ignore malformed samples and retain file fallback. */}
        }
        bool shared=(now-lastMemory_).TotalSeconds<.25;
        if(!shared||(now-lastSnapshot_).TotalSeconds>=1){
            String^ temporary=endpoint+".tmp";
            File::WriteAllText(temporary,jsonFrame);
            if(File::Exists(endpoint))File::Replace(temporary,endpoint,nullptr);else File::Move(temporary,endpoint);
            lastSnapshot_=now;
        }
        String^ feedbackPath=endpoint+".feedback.json";
        try{
            auto file=gcnew FileInfo(feedbackPath);
            if(!shared&&file->Exists&&file->Length<=65536&&file->LastWriteTimeUtc!=lastFeedbackWrite_&&(DateTime::UtcNow-file->LastWriteTimeUtc).TotalSeconds<.25){
                auto reader=gcnew StreamReader(gcnew FileStream(feedbackPath,FileMode::Open,FileAccess::Read,FileShare::ReadWrite|FileShare::Delete));
                String^ text;
                try{text=reader->ReadToEnd();}finally{delete reader;}
                result["Feedback"]=FaceFeedback::Parse(text,safe_cast<String^>(work[2]));
                lastFeedbackWrite_=file->LastWriteTimeUtc;
            }
        }
        catch(Exception^){/* Native replacement gaps or malformed feedback never interrupt outgoing playback. */}
        if(cachedStatus_!=nullptr&&now<nextStatusCheck_){result["KeepStatus"]=true;return;}
        nextStatusCheck_=now.AddMilliseconds(250);
        String^ reply=endpoint+".status.json";
        if(File::Exists(reply) && (gcnew FileInfo(reply))->Length<65536)
        {
            DateTime written=File::GetLastWriteTimeUtc(reply);
            if((DateTime::UtcNow-written).TotalSeconds>3) { result["Status"]="Unreal preview is not acknowledging new frames. Press Open dual preview to reopen its tab.";return; }
            // Status updates once a second and can be larger than the pose itself.
            if(cachedStatus_==nullptr||written!=lastStatusWrite_){
                auto json=gcnew JavaScriptSerializer();json->MaxJsonLength=65536;json->RecursionLimit=8;
                try{cachedStatus_=dynamic_cast<Dictionary<String^,Object^>^>(json->DeserializeObject(File::ReadAllText(reply)));lastStatusWrite_=written;}
                catch(IOException^){return;}
            }
            auto value=cachedStatus_;
            Object^ state;
            if(value!=nullptr && value->TryGetValue("Status",state))
            {
                result["Status"]=safe_cast<String^>(state);result["Acknowledged"]=written;
                Object^ sequence;if(value->TryGetValue("Sequence",sequence)&&sequence!=nullptr)result["Sequence"]=Convert::ToDouble(sequence);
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
        if(disposed_) { CloseFrames();delete worker_;worker_=nullptr;return; }
        ready_=false;
        if(e->Error!=nullptr) status_="Preview transport: "+e->Error->Message;
        else if(e->Result!=nullptr)
        {
            auto result=safe_cast<Dictionary<String^,Object^>^>(e->Result);
            if(String::Equals(safe_cast<String^>(result["Path"]),path_,StringComparison::OrdinalIgnoreCase)){
            double sequence=safe_cast<double>(result["Sequence"]);
            if(!result->ContainsKey("KeepStatus")){ready_=safe_cast<bool>(result["Ready"])&&sequence>=requestedSequence_&&sequence<=sequence_;acknowledged_=safe_cast<DateTime>(result["Acknowledged"]);}
            Object^ state;if(result->TryGetValue("Status",state))status_=safe_cast<String^>(state);
            Object^ returned;if(result->TryGetValue("Feedback",returned)){auto next=safe_cast<FaceFeedback^>(returned);if((next->SourceSequence==0||(next->SourceSequence>=minimumSource_&&next->SourceSequence<=sequence_))
                    &&(feedback_==nullptr||next->Stream!=feedback_->Stream||next->Sequence>feedback_->Sequence))feedback_=next;}
            }
        }
        if(pending_!=nullptr){auto next=pending_;pending_=nullptr;OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,next);}
    }
}}
