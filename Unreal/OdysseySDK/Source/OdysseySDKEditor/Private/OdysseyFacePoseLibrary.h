// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Curves/RichCurve.h"
#include "OdysseyHeadMotion.h"
#include "OdysseySpeechBlend.h"

/** Tree node: a mounted asset, a named pose in an asset, or a custom pose file. */
struct FOdysseyFacePoseEntry
{
    FString Label,Path,Kind;
    int32 PoseIndex=INDEX_NONE;
    TArray<TSharedPtr<FOdysseyFacePoseEntry>> Children;
};
/** Composition of normalized expression curves over the incoming desktop animation. */
enum class EOdysseyFaceBlendMode : uint8 { Blend, Add, Multiply };

/** Engine-side pose discovery and bounded custom pose persistence, independent of Slate. */
class FOdysseyFacePoseLibrary
{
public:
    TArray<TSharedPtr<FOdysseyFacePoseEntry>> Standard,Packs,Custom;
    TSet<FName> Supported;
    TMap<FName,FRichCurve> Curves;
    TMap<FName,float> LastEvaluated;
    FOdysseyHeadMotion HeadMotion;
    float HeadWeight=1;
    bool HeadEnabled=true,AutoHeadMotion=true;
    double ExpressionDuration=0;
    FString CustomDirectory,ActiveName,Status;
    float Intensity=1;
    float SpeechProtection=1;
    bool OriginalInterpolation=true;
    FOdysseySpeechBlend KeyInterpolation;
    float EvaluateCurve(const FRichCurve& Curve,float Time) const;
    EOdysseyFaceBlendMode BlendMode=EOdysseyFaceBlendMode::Blend;
    double Duration=0,PoseTime=0,AnchorPoseTime=0;
    double StartSeconds=0,StartWall=0;
    bool Active=false,Loop=true,ProtectSpeech=true,FollowSpeech=false,Playing=false;
    explicit FOdysseyFacePoseLibrary(const TSet<FName>& InSupported,const FString& Directory=FString());
    void Refresh(const FString& Filter=FString());
    bool Select(const FOdysseyFacePoseEntry& Entry,double Seconds);
    void Expand(FOdysseyFacePoseEntry& Entry);
    void Clear();
    void ClearHead();
    bool SelectHead(const FOdysseyFacePoseEntry& Entry,double Seconds);
    TMap<FName,FOdysseyHeadMotionDelta> EvaluateHead() const;
    /** Transport clock is double-precision seconds; explicit WallSeconds supports deterministic testing. */
    double EvaluateTime(double Seconds,double WallSeconds=-1);
    void SetPlaying(bool Value,double Seconds,double WallSeconds=-1);
    void Seek(double Time,double Seconds,double WallSeconds=-1);
    void SetFollowSpeech(bool Value,double Seconds,double WallSeconds=-1);
    void SetLoop(bool Value,double Seconds,double WallSeconds=-1);
    void Blend(TMap<FName,float>& Controls,double Seconds);
    bool SaveCurrent(const FString& Name,const TMap<FName,float>& Controls);
    /** Values are clamped after composition to the supported DNA range. */
    static float Compose(float Base,float Layer,float Weight,EOdysseyFaceBlendMode Mode);
    static bool IsSpeechSafe(FName Control);
    static bool ParseCustom(const FString& Json,FString& Name,TMap<FName,float>& Controls);
    static FString WriteCustom(const FString& Name,const TMap<FName,float>& Controls);
};
