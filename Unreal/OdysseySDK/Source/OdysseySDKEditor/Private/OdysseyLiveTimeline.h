// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyVideoTimeline.h"

// Local MetaHuman sources stamp each solve on the same monotonic clock as the viewport.
// Their media timecodes can repeat, or wrap at midnight. Never use this clock for files.
struct FOdysseyLiveTimeline
{
    FOdysseyVideoTimeline Timeline;
    FName Subject;
    static constexpr double Delay=4./60.;

    void Update(FOdysseyCameraCapture& Capture,double Now)
    {
        if(Subject!=Capture.Subject)
        {
            Subject=Capture.Subject;
            Timeline.Poses.Reset();
        }
        const double Time=Capture.SourceWorldSeconds;
        if(!Capture.Ready||!FMath::IsFinite(Time)||Time>Now||Now-Time>FOdysseyVideoTimeline::MaxGap)
        {
            Timeline.Poses.Reset();
            if(Capture.Ready)
            {
                Capture.Ready=false;
                Capture.Values.Reset();
                Capture.Head={};
                Capture.Status=TEXT("Waiting for a fresh live pose.");
            }
            return;
        }
        auto& Poses=Timeline.Poses;
        if(!Poses.IsEmpty()&&(Time<Poses.Last().Time||Time-Poses.Last().Time>FOdysseyVideoTimeline::MaxGap))
            Poses.Reset();
        Timeline.Push(Capture,Time);
        // Hold the first pose during priming. Never extrapolate past the latest solve.
        const double MediaTime=Capture.SampleSeconds;
        Timeline.Sample(FMath::Max(Poses[0].Time,Now-Delay),Capture);
        Capture.SampleSeconds=MediaTime;
    }
};

// Test-only counters measure changes in the actual presented controls, including stalls.
struct FOdysseyLiveMeasurement
{
    FName Subject;
    double Warm=0,Start=0,LastTick=0,LastSolve=0;
    uint64 FirstDraw=0,LastDraw=0;
    int32 Solves=0,Changes=0,Tracked=0;
    TArray<double> Intervals;
    TMap<FName,float> Previous;
    void Finish()
    {
        if(Subject.IsNone())return;
        const double Duration=LastTick-Start;
        if(Duration>0&&!Intervals.IsEmpty())
        {
            Intervals.Sort();
            UE_LOG(LogTemp,Display,TEXT("Odyssey live %s %.3f s: %.2f viewport draws/s, %.2f fresh solves/s, %.2f changed facial poses/s, %.2f ms p95 tick, %d/%d tracked"),
                *Subject.ToString(),Duration,(LastDraw-FirstDraw)/Duration,Solves/Duration,Changes/Duration,
                Intervals[FMath::FloorToInt(.95*(Intervals.Num()-1))],Tracked,Intervals.Num()+1);
        }
        *this=FOdysseyLiveMeasurement();
    }
    void Add(double Now,uint64 Draw,const FOdysseyCameraCapture& Capture)
    {
        if(Subject!=Capture.Subject){Finish();Subject=Capture.Subject;}
        if(!Warm&&Capture.Ready)Warm=Now+.5;
        if(!Warm||Now<Warm)return;
        if(!Start){Start=Now;FirstDraw=Draw;}
        else Intervals.Add(1000*(Now-LastTick));
        LastTick=Now;LastDraw=Draw;
        if(!Capture.Ready){Previous.Reset();return;}
        if(Tracked&&LastSolve!=Capture.SourceWorldSeconds)++Solves;
        if(!Previous.IsEmpty()&&!Previous.OrderIndependentCompareEqual(Capture.Values))++Changes;
        ++Tracked;LastSolve=Capture.SourceWorldSeconds;Previous=Capture.Values;
    }
};
