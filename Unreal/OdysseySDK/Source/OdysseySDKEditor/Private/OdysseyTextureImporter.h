#pragma once
#include "CoreMinimal.h"
#include "OdysseyTypes.h"
class UTexture2D;
DECLARE_DELEGATE_TwoParams(FOdysseyTextureImported, UTexture2D*, const FString&);

class FOdysseyTextureImporter
{
public:
    static void Import(const FString& SourceFile, FOdysseyTextureImported Callback);
};
