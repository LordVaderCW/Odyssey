#pragma once
#include "CoreMinimal.h"
#include "Curves/RichCurve.h"
#include "UObject/StrongObjectPtr.h"
#include "Animation/Skeleton.h"
class UAnimSequence;
/** Records final facial control curves and local neck/head motion; assets remain compatible with the face skeleton. */
class FOdysseyFaceRecorder
{
public:
    bool Recording=false;
    int32 FramesPerSecond=60;
    FString Status;
    bool Start(USkeleton* Skeleton,const FString& Character);
    void Append(double Seconds,const FString& Character,const TMap<FName,float>& Controls,const TMap<FName,FTransform>& Head);
    void Stop();
    bool Populate(UAnimSequence* Sequence,FString& Error) const;
    UAnimSequence* Save(const FString& Name);
    int32 Samples() const{return Times.Num();}
    double Duration() const{return Times.IsEmpty()?0:Times.Last();}
private:
    TStrongObjectPtr<USkeleton> Target;
    FString Character;
    double Origin=0,Last=0;
    int64 Keys=0;
    TArray<double> Times;
    TMap<FName,FRichCurve> Curves;
    TMap<FName,TArray<FTransform>> Bones;
};
