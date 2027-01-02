// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "LiveLinkTypes.h"
#include "OdysseyHeadMotion.h"

/** Solved head movement in MetaHuman component space: degrees converted to a quaternion, centimetres retained. */
struct FOdysseyCameraHeadPose
{
    bool RotationValid=false,PositionValid=false;
    FQuat Rotation=FQuat::Identity;
    FVector Translation=FVector::ZeroVector;
};

/** Reads Epic's solved MetaHuman Live Link values; no device is opened automatically. */
class FOdysseyCameraCapture
{
public:
    bool Enabled=false,Ready=false;
    // Internal webcam, desktop and video sources provide a single component-space head target.
    bool DriveNeck=false;
    float Blend=1;
    double SampleSeconds=0,SourceWorldSeconds=0;
    FName Subject;
    FString Status=TEXT("No motion capture subject selected.");
    TSet<FString> Regions;
    TMap<FName,float> Values;
    FOdysseyCameraHeadPose Head;
    FOdysseyCameraCapture(){for(const auto& Name:RegionNames())Regions.Add(Name);}
    static TArray<FString> RegionNames(){return {TEXT("Eyes"),TEXT("Eyelids"),TEXT("Brows"),TEXT("Nose"),TEXT("Mouth"),TEXT("Jaw"),TEXT("Cheeks"),TEXT("Ears"),TEXT("Tongue"),TEXT("Other face"),TEXT("Head rotation"),TEXT("Head position")};}
    static FString Region(FName Name);
    static TArray<FName> Subjects();
    /** Returns only finite, supported FDS channels from a solved MetaHuman frame. */
    static bool Extract(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame,const TSet<FName>& Supported,TMap<FName,float>& Out);
    static FOdysseyCameraHeadPose ExtractHead(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame);
    void Poll(const TSet<FName>& Supported);
    TMap<FName,float> SelectedValues() const;
    void Apply(TMap<FName,float>& Controls) const;
    bool HasHeadRotation() const{return Enabled&&Ready&&Head.RotationValid&&Regions.Contains(TEXT("Head rotation"));}
    bool HasHeadPosition() const{return Enabled&&Ready&&Head.PositionValid&&Regions.Contains(TEXT("Head position"));}
    /** Blend the solved component-space target over the existing head/neck animation. */
    void ApplyHead(TMap<FName,FOdysseyHeadMotionDelta>& Motion,const FReferenceSkeleton& Skeleton,float Weight=-1) const;
    /** Camera-only, full-strength local bone transforms for native recording. */
    TMap<FName,FTransform> SelectedHead(const FReferenceSkeleton& Skeleton) const;
};
