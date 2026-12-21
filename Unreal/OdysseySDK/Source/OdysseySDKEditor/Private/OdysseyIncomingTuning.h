// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Serialization/JsonSerializer.h"
#include "OdysseySpeechBlend.h"

/** Stateless final tuning of evaluated desktop values. Influence chains are already baked by LipSync. */
struct FOdysseyIncomingTuning
{
    struct FRegion {float Strength=1,Response=1;FOdysseySpeechBlend Curve;FRegion(){Curve.Shape=TEXT("Linear");}};
    bool Enabled=true;
    float Blend=1;
    TMap<FString,FRegion> Regions;
    static TArray<FString> Names(){return {TEXT("Gaze"),TEXT("Eyelids"),TEXT("Brows"),TEXT("Ears"),TEXT("Mouth"),TEXT("Jaw"),TEXT("Other face"),TEXT("Head rotation"),TEXT("Neck position")};}
    FOdysseyIncomingTuning(){for(const auto& Name:Names())Regions.Add(Name);}
    static FString Region(FName Control)
    {
        const FString Name=Control.ToString();
        if(Name.StartsWith(TEXT("ODYSSEY_head_HeadPosition_")))return TEXT("Neck position");
        if(Name.StartsWith(TEXT("ODYSSEY_head_")))return TEXT("Head rotation");
        if(Name.StartsWith(TEXT("CTRL_expressions_eyeLook")))return TEXT("Gaze");
        if(Name.StartsWith(TEXT("CTRL_expressions_eye")))return TEXT("Eyelids");
        if(Name.StartsWith(TEXT("CTRL_expressions_brow")))return TEXT("Brows");
        if(Name.StartsWith(TEXT("CTRL_expressions_ear")))return TEXT("Ears");
        if(Name.StartsWith(TEXT("CTRL_expressions_mouth")))return TEXT("Mouth");
        if(Name.StartsWith(TEXT("CTRL_expressions_jaw")))return TEXT("Jaw");
        return Name.StartsWith(TEXT("CTRL_expressions_"))?TEXT("Other face"):TEXT("");
    }
    float Value(float Input,const FString& Name) const
    {
        const auto* Settings=Regions.Find(Name);
        if(!Enabled||!Settings||Blend<=0)return Input;
        const float V=FMath::Clamp(Input,0.f,1.f);
        return FMath::Lerp(V,FMath::Clamp(Settings->Curve.Ease(FMath::Pow(V,Settings->Response))*Settings->Strength,0.f,1.f),Blend);
    }
    void Apply(TMap<FName,float>& Controls) const {for(auto& Pair:Controls)Pair.Value=Value(Pair.Value,Region(Pair.Key));}
    FString ToJson() const
    {
        auto Root=MakeShared<FJsonObject>();Root->SetBoolField(TEXT("Enabled"),Enabled);Root->SetNumberField(TEXT("Blend"),Blend);
        for(const auto& Pair:Regions){auto R=MakeShared<FJsonObject>();R->SetNumberField(TEXT("Strength"),Pair.Value.Strength);R->SetNumberField(TEXT("Response"),Pair.Value.Response);R->SetStringField(TEXT("Curve"),Pair.Value.Curve.ToJson());Root->SetObjectField(Pair.Key,R);}
        FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
    }
    bool ApplyJson(const FString& Json)
    {
        if(Json.IsEmpty()){*this=FOdysseyIncomingTuning();return true;} // Older profiles retain unity response.
        if(Json.Len()>16384)return false;
        TSharedPtr<FJsonObject> Root;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root)return false;
        auto Next=*this;
        for(const auto& Pair:Root->Values)
        {
            if(Pair.Key==TEXT("Enabled")){if(Pair.Value->Type!=EJson::Boolean||!Pair.Value->TryGetBool(Next.Enabled))return false;continue;}
            if(Pair.Key==TEXT("Blend")){double V;if(Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(V)||!FMath::IsFinite(V)||V<0||V>1)return false;Next.Blend=V;continue;}
            auto* R=Next.Regions.Find(Pair.Key);const TSharedPtr<FJsonObject>* Object;
            if(!R||!Pair.Value->TryGetObject(Object)||!Object||!Object->IsValid())return false;
            for(const auto& Field:(*Object)->Values)if(Field.Key!=TEXT("Strength")&&Field.Key!=TEXT("Response")&&Field.Key!=TEXT("Curve"))return false;
            double Strength,Response;
            if(!(*Object)->HasTypedField<EJson::Number>(TEXT("Strength"))||!(*Object)->HasTypedField<EJson::Number>(TEXT("Response"))||!(*Object)->TryGetNumberField(TEXT("Strength"),Strength)||!(*Object)->TryGetNumberField(TEXT("Response"),Response)||!FMath::IsFinite(Strength)||!FMath::IsFinite(Response)||Strength<0||Strength>2||Response<.25||Response>4)return false;
            R->Strength=Strength;R->Response=Response;
            R->Curve=FRegion().Curve; // Loading older profiles must not inherit the previously selected curve.
            if((*Object)->HasField(TEXT("Curve"))){FString Curve;if(!(*Object)->TryGetStringField(TEXT("Curve"),Curve)||!R->Curve.ApplyJson(Curve))return false;}
        }
        *this=Next;return true;
    }
};
