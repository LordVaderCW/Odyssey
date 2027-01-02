#pragma once
#include "../Application/DocumentSession.h"
namespace OdysseyLipSync { namespace Unreal {
    public ref class FaceFeedback sealed {
    public:
        String^ Stream;String^ Character;String^ Pose;long long Sequence;double EngineSeconds;double PlaybackSeconds;
        System::Collections::Generic::Dictionary<String^,double>^ Curves;
        // Read-only after publication. Three XYZW + XYZ rows in reference
        // mesh axes, plus a rigid projection for the schematic viewport.
        array<float>^ Motion;
        long long SourceSequence;
        System::Collections::Generic::Dictionary<String^,double>^ Compose(System::Collections::Generic::Dictionary<String^,double>^ authored);
        DateTime Received;
        bool HasSubtitleState,ShowSubtitles;long long SubtitleRevision;String^ PluginVersion;
        static FaceFeedback^ Parse(String^ json,String^ session);
    private:
        array<float>^ projected_;
        static System::Collections::Generic::Dictionary<String^,String^>^ canonical_;
        static FaceFeedback(){InitializeBindings();}
        static void InitializeBindings();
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
