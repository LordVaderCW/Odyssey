#pragma once
#include "../Application/DocumentSession.h"
namespace OdysseyLipSync { namespace Unreal {
    public ref class FaceFeedback sealed {
    public:
        String^ Stream;String^ Character;String^ Pose;long long Sequence;double EngineSeconds;double PlaybackSeconds;
        System::Collections::Generic::Dictionary<String^,double>^ Curves;
        DateTime Received;
        bool HasSubtitleState,ShowSubtitles;long long SubtitleRevision;String^ PluginVersion;
        static FaceFeedback^ Parse(String^ json,String^ session);
    };
    /// <summary>Separate capture buffer. Never feeds returned curves into the outgoing preview stream.</summary>
    public ref class FeedbackCapture sealed {
    public:
        void Start();void Stop();void Append(FaceFeedback^ frame);
        property bool Recording;
        property String^ Status;
        property Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Animation;
    private:
        String^ stream_;String^ character_;double first_,last_;long long sequence_;int keys_;
        System::Collections::Generic::Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ curves_;
    };
}}
