#include "FaceFeedback.h"
using namespace System;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Unreal {
    void FaceFeedback::InitializeBindings()
    {
        canonical_=gcnew Dictionary<String^,String^>(StringComparer::OrdinalIgnoreCase);
        for each(auto binding in Odyssey::Classes::Systems::Dialogue::Characters::MetaHumanFaceMap::CreatePreviewProfile()->Bindings)
            canonical_[binding->Target]=binding->Target;
    }
    static array<float>^ MotionRow(Dictionary<String^,Object^>^ data,String^ name,int count)
    {
        Object^ raw=nullptr;
        if(!data->TryGetValue(name,raw))return nullptr;
        auto row=dynamic_cast<System::Collections::IList^>(raw);
        if(row==nullptr||row->Count!=count)return nullptr;
        auto values=gcnew array<float>(count);
        for(int i=0;i<count;++i){
            Object^ item=row[i];
            if(item==nullptr||dynamic_cast<String^>(item)!=nullptr||item->GetType()==Boolean::typeid||!dynamic_cast<IConvertible^>(item))return nullptr;
            double v=Convert::ToDouble(item);
            if(Double::IsNaN(v)||Math::Abs(v)>(count==6?100.0:10.0))return nullptr;
            values[i]=static_cast<float>(v);
        }
        if(count==7){
            double norm=0;for(int i=0;i<4;++i)norm+=values[i]*values[i];
            if(Math::Abs(norm-1)>.001)return nullptr;
            for(int i=0;i<4;++i)values[i]/=static_cast<float>(Math::Sqrt(norm));
        }
        return values;
    }
    Dictionary<String^,double>^ FaceFeedback::Compose(Dictionary<String^,double>^ authored)
    {
        auto pose=gcnew Dictionary<String^,double>(Curves,StringComparer::OrdinalIgnoreCase);
        if(projected_==nullptr){
            if(authored!=nullptr)for each(auto pair in authored)
                if(pair.Key->StartsWith("ODYSSEY_head_",StringComparison::Ordinal))pose[pair.Key]=pair.Value;
        }else{
            auto axes=gcnew array<String^>{"HeadDirection_Lookleft","HeadDirection_Lookright","HeadDirection_Lookdown","HeadDirection_Lookup",
                "HeadAngle_Tiltright","HeadAngle_Tiltleft","HeadPosition_Left","HeadPosition_Right","HeadPosition_Up","HeadPosition_Down","HeadPosition_Forward","HeadPosition_Back"};
            for(int i=0;i<12;++i)pose["ODYSSEY_head_"+axes[i]]=Math::Max(0.,Math::Min(1.,(i%2?-1.:1.)*projected_[i/2]));
        }
        return pose;
    }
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
        Object^ raw=nullptr;
        if(data->TryGetValue("SourceSequence",raw)){
            double source=Convert::ToDouble(raw);
            if(!(source>=0&&source<=9007199254740991.&&source==Math::Floor(source)))throw gcnew FormatException("Invalid source sequence.");
            result->SourceSequence=static_cast<long long>(source);
        }
        if(data->TryGetValue("Motion",raw)){
            auto bones=dynamic_cast<Dictionary<String^,Object^>^>(raw);
            if(bones!=nullptr){
                auto a=MotionRow(bones,"neck_01",7),b=MotionRow(bones,"neck_02",7),h=MotionRow(bones,"head",7),p=MotionRow(bones,"Projected",6);
                // A missing or malformed chain must never leave one joint held.
                if(a!=nullptr&&b!=nullptr&&h!=nullptr&&p!=nullptr){
                    result->Motion=gcnew array<float>(21);result->projected_=p;
                    a->CopyTo(result->Motion,0);b->CopyTo(result->Motion,7);h->CopyTo(result->Motion,14);
                }
            }
        }
        for each(auto pair in values){double value=Convert::ToDouble(pair.Value);if(!pair.Key->StartsWith("CTRL_expressions_",StringComparison::OrdinalIgnoreCase)||pair.Key->Length>160||Double::IsNaN(value)||Double::IsInfinity(value)||Math::Abs(value)>100)throw gcnew FormatException("Invalid returned facial curve.");String^ name;if(!canonical_->TryGetValue(pair.Key,name))name="CTRL_expressions_"+pair.Key->Substring(17);result->Curves[name]=value;}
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
