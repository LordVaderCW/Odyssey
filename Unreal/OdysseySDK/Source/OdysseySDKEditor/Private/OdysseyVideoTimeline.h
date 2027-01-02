// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyCameraCapture.h"

// The audio renderer takes blocks of samples, not one sample per viewport tick.
// Advance at normal speed between observations and correct phase gradually.
struct FOdysseyVideoClock
{
    double Seconds=0,LastTick=0;
    double Update(double Now,double Mixed)
    {
        if(LastTick==0){LastTick=Now;Seconds=FMath::Max(0.,Mixed);return Seconds;}
        const double Step=FMath::Max(0.,Now-LastTick);
        LastTick=Now;
        double Next=Seconds+Step;
        if(Mixed>=0)
        {
            const double Error=Mixed-Next;
            Next+=FMath::Abs(Error)>.075?Error:FMath::Clamp(Error*.12,-.0015,.0015);
            Next=FMath::Min(Next,Mixed+.030);
        }
        Seconds=FMath::Max(Seconds,Next);
        return Seconds;
    }
};

struct FOdysseyVideoTimeline
{
    struct FPose
    {
        double Time;
        TMap<FName,float> Values;
        FOdysseyCameraHeadPose Head;
    };
    TArray<FPose> Poses;
    static constexpr double MaxGap=.125;
    void Push(const FOdysseyCameraCapture& Source)
    {
        Push(Source,Source.SampleSeconds);
    }
    void Push(const FOdysseyCameraCapture& Source,double Time)
    {
        if(!Source.Ready||!FMath::IsFinite(Time))return;
        if(!Poses.IsEmpty()&&Time<=Poses.Last().Time)return;
        if(Poses.Num()==32)Poses.RemoveAt(0,1,EAllowShrinking::No);
        Poses.Add(FPose{Time,Source.Values,Source.Head});
    }

    bool Sample(double Time,FOdysseyCameraCapture& Out)
    {
        while(Poses.Num()>1&&Poses[1].Time<=Time)Poses.RemoveAt(0,1,EAllowShrinking::No);
        if(Poses.IsEmpty())return false;
        const FPose& A=Poses[0];
        if(Time<A.Time-.0001||Time>A.Time+MaxGap)return false;
        Out.Values=A.Values;Out.Head=A.Head;Out.SampleSeconds=A.Time;
        if(Poses.Num()==1||Poses[1].Time-A.Time>MaxGap)return true;
        const FPose& B=Poses[1];
        const double Alpha=FMath::Clamp((Time-A.Time)/(B.Time-A.Time),0.,1.);
        for(auto& Pair:Out.Values)
            if(const float* Target=B.Values.Find(Pair.Key))
                Pair.Value=FMath::Lerp(Pair.Value,*Target,float(Alpha));
        if(A.Head.RotationValid&&B.Head.RotationValid)
            Out.Head.Rotation=FQuat::Slerp(A.Head.Rotation,B.Head.Rotation,Alpha).GetNormalized();
        if(A.Head.PositionValid&&B.Head.PositionValid)
            Out.Head.Translation=FMath::Lerp(A.Head.Translation,B.Head.Translation,Alpha);
        Out.SampleSeconds=FMath::Lerp(A.Time,B.Time,Alpha);
        return true;
    }
};
