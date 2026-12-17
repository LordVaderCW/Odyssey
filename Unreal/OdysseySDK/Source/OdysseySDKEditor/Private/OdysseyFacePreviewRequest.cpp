// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePreviewRequest.h"
#include "Misc/FileHelper.h"
#include "HAL/FileManager.h"
#include "Serialization/JsonSerializer.h"

bool OdysseyFacePreviewRequest::IsOpenRequest(const FString& Json)
{
    if(Json.Len()>1024)return false;
    TSharedPtr<FJsonObject> Root;FString Action;double Version=0;
    return FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)&&Root.IsValid()
        &&Root->HasTypedField<EJson::Number>(TEXT("Version"))&&Root->TryGetNumberField(TEXT("Version"),Version)&&Version==1
        &&Root->TryGetStringField(TEXT("Action"),Action)&&Action==TEXT("Open");
}
bool OdysseyFacePreviewRequest::Consume(const FString& FrameFile,TFunctionRef<void()> OpenTab)
{
    const FString Path=FrameFile+TEXT(".open.json");
    const int64 Size=IFileManager::Get().FileSize(*Path);if(Size<0)return false;
    FString Json;
    const bool Valid=Size<=1024&&FFileHelper::LoadFileToString(Json,*Path)&&IsOpenRequest(Json);
    if(!IFileManager::Get().Delete(*Path,false,true,true))return false;
    if(Valid)OpenTab();
    return Valid;
}
