// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseySpeechBlend.h"
#include "OdysseyFaceFrame.h"
#include "Serialization/JsonSerializer.h"
bool FOdysseySpeechBlend::ValidShape(const FString& Value)
{
    return TArray<FString>{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier"),TEXT("Step")}.Contains(Value);
}
float FOdysseySpeechBlend::Ease(float T) const
{
    T=FMath::Clamp(T,0.f,1.f);
    if(Shape==TEXT("Linear"))return T;
    if(Shape==TEXT("Step"))return T<.5f?0.f:1.f;
    if(Shape==TEXT("Ease In"))return T*T;
    if(Shape==TEXT("Ease Out"))return 1-(1-T)*(1-T);
    if(Shape==TEXT("Ease In Out"))return T<.5f?2*T*T:1-FMath::Square(-2*T+2)/2;
    if(Shape==TEXT("Bezier")||Shape==TEXT("Ease"))
    {
        const bool Custom=Shape==TEXT("Bezier");
        const float X1=Custom?BezierX1:.25f,Y1=Custom?BezierY1:.1f,X2=Custom?BezierX2:.25f,Y2=Custom?BezierY2:1.f;
        auto Cubic=[](float U,float A,float B){return 3*(1-U)*(1-U)*U*A+3*(1-U)*U*U*B+U*U*U;};
        float Low=0,High=1;
        for(int32 I=0;I<24;++I){const float U=(Low+High)*.5f;if(Cubic(U,X1,X2)<T)Low=U;else High=U;}
        return T<=0?0:T>=1?1:Cubic((Low+High)*.5f,Y1,Y2);
    }
    if(Shape==TEXT("SmootherStep"))return T*T*T*(T*(T*6-15)+10);
    return T*T*(3-2*T);
}
float FOdysseySpeechBlend::GraphValue(float Milliseconds,int32 Curve) const
{
    const float Duration=Curve==1?WordMs:PhonemeMs;
    const float T=Duration>0?FMath::Clamp(.5f+Milliseconds/Duration,0.f,1.f):(Milliseconds<0?0.f:1.f);
    if(Curve<2)return Ease(T);
    const float Edge=1-FMath::Abs(2*T-1);
    return Enabled?Strength*Edge*Edge*(3-2*Edge):0.f;
}
void FOdysseySpeechBlend::Apply(const FOdysseyFaceFrame& Frame,TMap<FName,float>& Controls) const
{
    const auto& B=Frame.Transition;
    if(Frame.LivePreview||!Enabled||Strength<=0||!B.Valid)return;
    const double Half=FMath::Min((B.Word?WordMs:PhonemeMs)*.0005,FMath::Min(B.Boundary-B.Start,B.End-B.Boundary));
    if(Half<=0||Frame.Seconds<=B.Boundary-Half||Frame.Seconds>=B.Boundary+Half)return;
    const float T=static_cast<float>(.5+.5*(Frame.Seconds-B.Boundary)/Half);
    const float Edge=1-FMath::Abs(2*T-1),Weight=Strength*Edge*Edge*(3-2*Edge);
    // Contact tracks are never filtered. A fully closed source pose remains closed.
    float Closure=0;
    for(const TCHAR* Name:{TEXT("UL"),TEXT("UR"),TEXT("DL"),TEXT("DR")})Closure=FMath::Max(Closure,Controls.FindRef(FName(*(FString(TEXT("CTRL_expressions_mouthLipsTogether"))+Name))));
    for(auto& Pair:Controls)
    {
        const FString Name=Pair.Key.ToString();
        if(!(Name.StartsWith(TEXT("CTRL_expressions_mouth"))||Name==TEXT("CTRL_expressions_jawOpen")||Name==TEXT("CTRL_expressions_tongueUp"))||Name.Contains(TEXT("LipsTogether")))continue;
        const float* From=B.From.Find(Pair.Key);const float* To=B.To.Find(Pair.Key);
        if(!From||!To)continue; // Omitted authored/locked channels stay exact.
        if(Closure>=.999f)continue;
        Pair.Value=FMath::Clamp(FMath::Lerp(Pair.Value,FMath::Lerp(*From,*To,Ease(T)),Weight),0.f,1.f);
    }
}
bool FOdysseySpeechBlend::ApplyJson(const FString& Json)
{
    if(Json.Len()>4096)return false;
    TSharedPtr<FJsonObject> Root;
    if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid())return false;
    auto Next=*this;
    for(const auto& Pair:Root->Values)
    {
        if(Pair.Key==TEXT("Enabled")){if(Pair.Value->Type!=EJson::Boolean||!Pair.Value->TryGetBool(Next.Enabled))return false;continue;}
        if(Pair.Key==TEXT("Shape")){if(Pair.Value->Type!=EJson::String||!Pair.Value->TryGetString(Next.Shape)||!ValidShape(Next.Shape))return false;continue;}
        double Value=0;
        if(Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<0)return false;
        if(Pair.Key==TEXT("Strength")){if(Value>1)return false;Next.Strength=static_cast<float>(Value);}
        else if(Pair.Key==TEXT("PhonemeMs")||Pair.Key==TEXT("WordMs")){if(Value>400)return false;(Pair.Key==TEXT("WordMs")?Next.WordMs:Next.PhonemeMs)=static_cast<float>(Value);}
        else if(Pair.Key==TEXT("BezierX1")){if(Value>1)return false;Next.BezierX1=Value;}
        else if(Pair.Key==TEXT("BezierY1")){if(Value>1)return false;Next.BezierY1=Value;}
        else if(Pair.Key==TEXT("BezierX2")){if(Value>1)return false;Next.BezierX2=Value;}
        else if(Pair.Key==TEXT("BezierY2")){if(Value>1)return false;Next.BezierY2=Value;}
        else return false;
    }
    *this=Next;return true;
}
FString FOdysseySpeechBlend::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();Root->SetBoolField(TEXT("Enabled"),Enabled);Root->SetStringField(TEXT("Shape"),Shape);
    Root->SetNumberField(TEXT("PhonemeMs"),PhonemeMs);Root->SetNumberField(TEXT("WordMs"),WordMs);Root->SetNumberField(TEXT("Strength"),Strength);
    Root->SetNumberField(TEXT("BezierX1"),BezierX1);Root->SetNumberField(TEXT("BezierY1"),BezierY1);Root->SetNumberField(TEXT("BezierX2"),BezierX2);Root->SetNumberField(TEXT("BezierY2"),BezierY2);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
