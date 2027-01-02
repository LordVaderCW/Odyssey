// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceFrame.h"
#include "OdysseyHeadMotion.h"
#include "Serialization/JsonSerializer.h"
namespace
{
    bool ReadCurves(const TSharedPtr<FJsonObject>& Object,TMap<FName,float>& Result)
    {
        if(!Object.IsValid()||Object->Values.Num()>512)return false;
        for(const auto& Pair:Object->Values)
        {
            double Value=0;
            if(Pair.Key.Len()>128||(!Pair.Key.StartsWith(TEXT("CTRL_expressions_"))&&!FOdysseyHeadMotion::IsControl(Pair.Key))||Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<0||Value>1)return false;
            Result.Add(FName(*Pair.Key),static_cast<float>(Value));
        }
        return true;
    }
}
bool FOdysseyFaceFrame::Parse(const FString& Json,FOdysseyFaceFrame& Out)
{
    if(Json.Len()>262144)return false;
    TSharedPtr<FJsonObject> Root;
    if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root) || !Root.IsValid())return false;
    FOdysseyFaceFrame Frame;FString Format;double Version=0;FGuid Id;
    const TSharedPtr<FJsonObject>* Values=nullptr;
    if(!Root->TryGetStringField(TEXT("Format"),Format) || Format!=TEXT("odyssey.face-frame") || !Root->TryGetNumberField(TEXT("Version"),Version) || Version!=1 ||
        !Root->TryGetStringField(TEXT("Session"),Frame.Session) || !FGuid::ParseExact(Frame.Session,EGuidFormats::Digits,Id) ||
        !Root->TryGetNumberField(TEXT("Sequence"),Frame.Sequence) || !FMath::IsFinite(Frame.Sequence) || Frame.Sequence<0 || Frame.Sequence>9007199254740991.0 || Frame.Sequence!=FMath::FloorToDouble(Frame.Sequence) ||
        !Root->TryGetNumberField(TEXT("Seconds"),Frame.Seconds) || !FMath::IsFinite(Frame.Seconds) || Frame.Seconds<0 || Frame.Seconds>86400 ||
        !Root->TryGetBoolField(TEXT("Active"),Frame.Active) || !Root->TryGetObjectField(TEXT("Curves"),Values) || (*Values)->Values.Num()>512)return false;
    if(Root->HasField(TEXT("Subtitle")) && (!Root->HasTypedField<EJson::String>(TEXT("Subtitle")) || !Root->TryGetStringField(TEXT("Subtitle"),Frame.Subtitle) || Frame.Subtitle.Len()>8192))return false;
    if(!ReadCurves(*Values,Frame.Curves))return false;
    if(Root->HasField(TEXT("Character"))&&(!Root->TryGetStringField(TEXT("Character"),Frame.Character)||Frame.Character.Len()>256))return false;
    if(Root->HasField(TEXT("Layers")))
    {
        const TSharedPtr<FJsonObject>* Layers=nullptr;const TSharedPtr<FJsonObject>* Speech=nullptr;const TSharedPtr<FJsonObject>* Directions=nullptr;
        if(!Root->TryGetObjectField(TEXT("Layers"),Layers)||!(*Layers)->TryGetObjectField(TEXT("Speech"),Speech)||!(*Layers)->TryGetObjectField(TEXT("Directions"),Directions)||!ReadCurves(*Speech,Frame.Speech)||!ReadCurves(*Directions,Frame.Directions))return false;
        Frame.HasLayers=true;
    }
    if(Root->HasField(TEXT("DirectionCue")))
    {
        const TSharedPtr<FJsonObject>* Cue=nullptr;const TSharedPtr<FJsonObject>* From=nullptr;const TSharedPtr<FJsonObject>* Pose=nullptr;const TSharedPtr<FJsonObject>* Controls=nullptr;auto& C=Frame.DirectionCue;
        if(!Root->TryGetObjectField(TEXT("DirectionCue"),Cue)||!(*Cue)->TryGetStringField(TEXT("Character"),C.Character)||C.Character.Len()>256||!(*Cue)->TryGetStringField(TEXT("DialogueId"),C.DialogueId)||C.DialogueId.Len()>128||!(*Cue)->TryGetNumberField(TEXT("Start"),C.Start)||!(*Cue)->TryGetNumberField(TEXT("A"),C.Transition)||!(*Cue)->TryGetNumberField(TEXT("B"),C.Hold)||!(*Cue)->TryGetNumberField(TEXT("C"),C.Release)||!(*Cue)->TryGetObjectField(TEXT("From"),From)||!(*Cue)->TryGetObjectField(TEXT("Pose"),Pose)||!(*Cue)->TryGetObjectField(TEXT("Controls"),Controls)||(*Controls)->Values.Num()>256)return false;
        if(!FMath::IsFinite(C.Start)||C.Start<0||C.Start>86400)return false;
        for(double V:{C.Transition,C.Hold,C.Release})if(!FMath::IsFinite(V)||V<0||V>60)return false;
        if(!ReadCurves(*From,C.From.Curves)||!ReadCurves(*Pose,C.Pose.Curves))return false;
        for(const auto& Pair:(*Controls)->Values){FString Label;if(Pair.Key.Len()>128||!Pair.Value->TryGetString(Label)||Label.Len()>256)return false;C.Controls.Add(FName(*Pair.Key),Label);}
        C.Valid=true;
    }
    if(Root->HasField(TEXT("LivePreview"))&&(!Root->HasTypedField<EJson::Boolean>(TEXT("LivePreview"))||!Root->TryGetBoolField(TEXT("LivePreview"),Frame.LivePreview)))return false;
    if(Root->HasField(TEXT("Transition")))
    {
        const TSharedPtr<FJsonObject>* Context=nullptr;const TSharedPtr<FJsonObject>* From=nullptr;const TSharedPtr<FJsonObject>* To=nullptr;
        auto& B=Frame.Transition;
        if(!Root->TryGetObjectField(TEXT("Transition"),Context)||!(*Context)->TryGetNumberField(TEXT("Start"),B.Start)||!(*Context)->TryGetNumberField(TEXT("Boundary"),B.Boundary)||!(*Context)->TryGetNumberField(TEXT("End"),B.End)||!(*Context)->TryGetBoolField(TEXT("Word"),B.Word)||!(*Context)->TryGetObjectField(TEXT("From"),From)||!(*Context)->TryGetObjectField(TEXT("To"),To))return false;
        if(!FMath::IsFinite(B.Start)||!FMath::IsFinite(B.Boundary)||!FMath::IsFinite(B.End)||B.Start<0||B.Start>=B.Boundary||B.Boundary>=B.End||B.End>86400||!ReadCurves(*From,B.From)||!ReadCurves(*To,B.To))return false;
        B.Valid=true;
    }
    if(Root->HasField(TEXT("ShowSubtitles"))){if(!Root->TryGetBoolField(TEXT("ShowSubtitles"),Frame.ShowSubtitles)||!Root->TryGetNumberField(TEXT("SubtitleRevision"),Frame.SubtitleRevision)||!FMath::IsFinite(Frame.SubtitleRevision)||Frame.SubtitleRevision<0||Frame.SubtitleRevision>9007199254740991.||Frame.SubtitleRevision!=FMath::FloorToDouble(Frame.SubtitleRevision))return false;Frame.HasSubtitleState=true;}
    Root->TryGetBoolField(TEXT("ReturnMotion"),Frame.ReturnMotion);
    Root->TryGetBoolField(TEXT("SharedFrames"),Frame.SharedFrames);
    Out=MoveTemp(Frame);return true;
}
bool OdysseyLipSyncStream::IsActive(const FOdysseyFaceFrame& Frame,double ReceivedAt,double Now,bool SavedAnimation)
{
    return Frame.Active&&!SavedAnimation&&ReceivedAt>0&&Now>=ReceivedAt&&Now-ReceivedAt<=2.;
}
bool OdysseyLipSyncStream::ShouldResume(const FOdysseyFaceFrame& Frame,const FString& PreviousSession,double PreviousSeconds)
{
    return Frame.Active&&(Frame.Session!=PreviousSession||Frame.LivePreview||!FMath::IsNearlyEqual(Frame.Seconds,PreviousSeconds,1.e-6));
}
