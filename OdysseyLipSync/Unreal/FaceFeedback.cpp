#include "FaceFeedback.h"
using namespace System;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Unreal {
    FaceFeedback^ FaceFeedback::Parse(String^ text,String^ session)
    {
        if(text==nullptr||text->Length>65536)throw gcnew FormatException("Invalid Unreal feedback size.");
        auto codec=gcnew System::Web::Script::Serialization::JavaScriptSerializer();codec->MaxJsonLength=65536;codec->RecursionLimit=8;
        auto data=codec->Deserialize<Dictionary<String^,Object^>^>(text);
        if(data==nullptr||safe_cast<String^>(data["Format"])!="odyssey.face-feedback"||Convert::ToInt32(data["Version"])!=1||safe_cast<String^>(data["Session"])!=session)throw gcnew FormatException("Unreal feedback belongs to another session or protocol.");
        auto result=gcnew FaceFeedback();result->Stream=safe_cast<String^>(data["Stream"]);result->Character=safe_cast<String^>(data["Character"]);result->Pose=safe_cast<String^>(data["Pose"]);
        result->Sequence=Convert::ToInt64(data["Sequence"]);result->EngineSeconds=Convert::ToDouble(data["EngineSeconds"]);result->PlaybackSeconds=Convert::ToDouble(data["PlaybackSeconds"]);
        if(String::IsNullOrWhiteSpace(result->Stream)||result->Stream->Length>128||result->Character==nullptr||result->Character->Length>2048||result->Pose==nullptr||result->Pose->Length>1024||result->Sequence<0||Double::IsNaN(result->EngineSeconds)||Double::IsInfinity(result->EngineSeconds)||result->EngineSeconds<0||Double::IsNaN(result->PlaybackSeconds)||Double::IsInfinity(result->PlaybackSeconds))throw gcnew FormatException("Invalid Unreal feedback metadata.");
        auto values=safe_cast<Dictionary<String^,Object^>^>(data["Curves"]);if(values==nullptr||values->Count==0||values->Count>512)throw gcnew FormatException("Invalid Unreal feedback channel count.");
        result->Curves=gcnew Dictionary<String^,double>(StringComparer::OrdinalIgnoreCase);
        auto canonical=gcnew Dictionary<String^,String^>(StringComparer::OrdinalIgnoreCase);for each(auto binding in Odyssey::Classes::Systems::Dialogue::Characters::MetaHumanFaceMap::CreatePreviewProfile()->Bindings)canonical[binding->Target]=binding->Target;
        for each(auto pair in values){double value=Convert::ToDouble(pair.Value);if(!pair.Key->StartsWith("CTRL_expressions_",StringComparison::OrdinalIgnoreCase)||pair.Key->Length>160||Double::IsNaN(value)||Double::IsInfinity(value)||Math::Abs(value)>100)throw gcnew FormatException("Invalid returned facial curve.");String^ name;if(!canonical->TryGetValue(pair.Key,name))name="CTRL_expressions_"+pair.Key->Substring(17);result->Curves[name]=value;}
        Object^ state;Object^ revision;Object^ plugin;
        if(data->ContainsKey("ShowSubtitles")){if(!data->TryGetValue("ShowSubtitles",state)||state==nullptr||state->GetType()!=Boolean::typeid||!data->TryGetValue("SubtitleRevision",revision)||revision==nullptr)throw gcnew FormatException("Invalid subtitle state.");double stamp=Convert::ToDouble(revision);if(Double::IsNaN(stamp)||Double::IsInfinity(stamp)||stamp<0||stamp>9007199254740991.0||stamp!=Math::Floor(stamp))throw gcnew FormatException("Invalid subtitle revision.");result->HasSubtitleState=true;result->ShowSubtitles=safe_cast<bool>(state);result->SubtitleRevision=static_cast<long long>(stamp);}
        if(data->TryGetValue("PluginVersion",plugin)){result->PluginVersion=dynamic_cast<String^>(plugin);if(result->PluginVersion!=nullptr&&result->PluginVersion->Length>64)result->PluginVersion=nullptr;}
        result->Received=DateTime::UtcNow;return result;
    }
    void FeedbackCapture::Start(){Animation=gcnew FacialAnimation();Animation->FramesPerSecond=30;curves_=gcnew Dictionary<String^,FacialCurve^>();stream_=nullptr;sequence_=-1;keys_=0;Recording=true;Status="Recording evaluated Unreal controls…";}
    void FeedbackCapture::Stop(){Recording=false;Status=Animation!=nullptr&&Animation->Curves->Count>0?"Captured take ready to edit or save (normalized 0–100% controls).":"No return frames captured.";}
    void FeedbackCapture::Append(FaceFeedback^ frame)
    {
        if(!Recording||frame==nullptr)return;
        if(stream_==nullptr){stream_=frame->Stream;character_=frame->Character;first_=frame->EngineSeconds;last_=first_;}
        if(stream_!=frame->Stream||character_!=frame->Character){Stop();Status="Capture stopped because the Unreal character or preview changed.";return;}
        if(frame->Sequence<=sequence_||frame->EngineSeconds<last_)return;
        double time=frame->EngineSeconds-first_;if(keys_+2*frame->Curves->Count+curves_->Count>2000000||time>300){Stop();Status="Capture reached its five-minute / 2,000,000-key limit.";return;}
        if(sequence_>=0&&frame->EngineSeconds-last_>.25){Stop();Status="Capture stopped after a gap in returned frames; the partial take is preserved.";return;}
        if(sequence_>=0&&frame->EngineSeconds==last_)return;sequence_=frame->Sequence;last_=frame->EngineSeconds;
        for each(auto pair in curves_)if(!frame->Curves->ContainsKey(pair.Key)){auto key=gcnew FacialKey();key->Time=time;key->Value=0;key->Interpolation=FacialInterpolation::Linear;pair.Value->Keys->Add(key);++keys_;}
        for each(auto pair in frame->Curves)
        {
            FacialCurve^ curve;if(!curves_->TryGetValue(pair.Key,curve)){curve=gcnew FacialCurve();curve->Channel=pair.Key;curve->Manual=true;curves_[pair.Key]=curve;Animation->Curves->Add(curve);if(time>0){auto zero=gcnew FacialKey();zero->Time=0;zero->Value=0;zero->Interpolation=FacialInterpolation::Linear;curve->Keys->Add(zero);++keys_;}}
            auto key=gcnew FacialKey();key->Time=time;key->Value=Math::Max(0.0,Math::Min(1.0,pair.Value));key->Interpolation=FacialInterpolation::Linear;curve->Keys->Add(key);++keys_;
        }
        Animation->Duration=Math::Max(.001,time);
    }
}}
