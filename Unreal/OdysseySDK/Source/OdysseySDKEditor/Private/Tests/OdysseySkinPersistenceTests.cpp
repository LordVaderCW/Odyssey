// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyFaceAppearance.h"
#include "../OdysseyDNAAssets.h"
#include "MetaHumanCharacter.h"
#include "MetaHumanCharacterEditorSubsystem.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseySkinPersistenceTest,"Odyssey.LipSync.SkinPersistence",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseySkinPersistenceTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Preview(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    if(!TestTrue(TEXT("Prepare native head"),Preview.Load()))return false;
    auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
    const auto Data=*Subsystem->GetMetaHumanCharacterEditorData(Preview.Character.Get());
    TestTrue(TEXT("Native textures finish loading before the preview is exposed"),Data->SynthesizedFaceTexturesFutures.IsEmpty());
    if(!TestTrue(TEXT("Choose a different skin"),Preview.SetSkin(TEXT("/MetaHumanCharacter/Optional/Presets/Cameron.Cameron"))))return false;
    FString Status;
    auto* Saved=OdysseyDNAAssets::SaveCharacter(TEXT("SkinPersistenceTest"),Preview,Status);
    if(!TestNotNull(TEXT("Save character"),Saved))return false;
    auto* Native=Saved->MetaHuman.LoadSynchronous();
    if(!TestNotNull(TEXT("Saved native character"),Native))return false;
    TestTrue(TEXT("Generated skin has image data to verify"),Data->CachedSynthesizedImages.Num()>0);
    for(const auto& Pair:Data->CachedSynthesizedImages)
    {
        const FSharedBuffer Stored=Native->GetSynthesizedFaceTextureDataAsync(Pair.Key).Get();
        const auto& Pixels=Pair.Value.RawData;
        const bool Matches=Stored.GetSize()==uint64(Pixels.Num())&&FMemory::Memcmp(Stored.GetData(),Pixels.GetData(),Pixels.Num())==0;
        TestTrue(FString::Printf(TEXT("Saved skin texture %d matches the displayed skin"),int32(Pair.Key)),Matches);
    }
    // Transient texture objects do not survive a cold editor restart. Rebuild
    // them from the saved payload, rather than reusing the live preview objects.
    Native->SynthesizedFaceTextures.Empty();Native->BodyTextures.Empty();
    FOdysseyFaceAppearance Reopened(Native->GetPathName());
    Reopened.SkinPath=Preview.SkinPath;
    if(!TestTrue(TEXT("Reopen saved character"),Reopened.Load()))return false;
    const auto* ReopenedData=Subsystem->GetMetaHumanCharacterEditorData(Reopened.Character.Get());
    TestTrue(TEXT("Reopened textures are ready without another reload"),(*ReopenedData)->SynthesizedFaceTexturesFutures.IsEmpty());
    for(const auto& Pair:Data->CachedSynthesizedImages)
    {
        const auto* Image=(*ReopenedData)->CachedSynthesizedImages.Find(Pair.Key);
        const auto& Pixels=Pair.Value.RawData;
        TestTrue(FString::Printf(TEXT("Reopened skin texture %d preserves the selected skin"),int32(Pair.Key)),
            Image&&Image->RawData.Num()==Pixels.Num()&&FMemory::Memcmp(Image->RawData.GetData(),Pixels.GetData(),Pixels.Num())==0);
    }
    return true;
}
