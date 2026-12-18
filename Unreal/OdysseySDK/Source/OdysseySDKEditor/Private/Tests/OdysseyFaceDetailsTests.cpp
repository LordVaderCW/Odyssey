// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyFaceAppearance.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/Texture2D.h"
#include "GroomBindingAsset.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Materials/MaterialInstanceConstant.h"
#include "Materials/Material.h"
#include "AssetCompilingManager.h"
#include "MaterialShared.h"
#include "RHI.h"
#include "Materials/MaterialExpressionMaterialFunctionCall.h"
#include "Materials/MaterialExpressionTextureSampleParameter2D.h"
#include "Materials/MaterialFunctionInterface.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseySkinGraphTest,"Odyssey.LipSync.SkinGraph",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseySkinGraphTest::RunTest(const FString&)
{
    auto* Material=LoadObject<UMaterialInterface>(nullptr,TEXT("/MetaHumanCharacter/Materials/MI_Skin_Head_UI_LOD0.MI_Skin_Head_UI_LOD0"));
    TSet<UMaterialFunctionInterface*> Seen;int32 MaskUses=0;
    TFunction<void(TConstArrayView<TObjectPtr<UMaterialExpression>>)> Scan;
    Scan=[&](auto Expressions)
    {
        for(UMaterialExpression* Expression:Expressions)
        {
            if(auto* Call=Cast<UMaterialExpressionMaterialFunctionCall>(Expression);Call&&Call->MaterialFunction&&!Seen.Contains(Call->MaterialFunction))
            {Seen.Add(Call->MaterialFunction);Scan(Call->MaterialFunction->GetExpressions());}
            if(auto* Texture=Cast<UMaterialExpressionTextureSampleParameter2D>(Expression);Texture&&Texture->ParameterName.ToString().Contains(TEXT("Foundation")))
            {
                
                for(UMaterialExpression* Consumer:Expressions)for(auto* Input:Consumer->GetInputsView())if(Input&&Input->Expression==Texture)
                    {++MaskUses;TestTrue(TEXT("Native makeup only consumes preserved R/G channels"),Input->OutputIndex==1||Input->OutputIndex==2);}
            }
        }
    };
    Scan(Material->GetMaterial()->GetExpressionCollection().Expressions);TestTrue(TEXT("Native makeup mask found"),MaskUses>0);return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceDetailSettingsTest,"Odyssey.LipSync.FaceDetailSettings",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceDetailSettingsTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Model(TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    for(int32 I=0;I<6;++I)
    {
        auto Paths=FOdysseyFaceDetails::Discover(I);if(!TestTrue(FOdysseyFaceDetails::GroomKey(I),Paths.Num()>0))return false;
        auto* Binding=LoadObject<UGroomBindingAsset>(nullptr,*Paths[0]);if(!TestNotNull(TEXT("Installed binding"),Binding))return false;
        TestNotNull(TEXT("Binding has groom"),Binding->GetGroom());TestNotNull(TEXT("Binding has source geometry for fitting"),Binding->GetSourceSkeletalMesh());
        Model.Details.Grooms[I].Asset=Paths[0];Model.Details.Grooms[I].OverrideColor=true;Model.Details.Grooms[I].Color=FLinearColor(.1f*I,.2f,.3f);Model.Details.Grooms[I].Melanin=.1f*I;
    }
    Model.HairPath=Model.Details.Grooms[0].Asset;Model.Details.Skin[0].Mask=TEXT("/Engine/EngineResources/WhiteSquareTexture.WhiteSquareTexture");Model.Details.Skin[1].Color=FLinearColor::Red;
    const FString Saved=Model.ToJson();FOdysseyFaceAppearance Restored(TEXT("/Game/Unused.Unused"));TestTrue(TEXT("New settings load"),Restored.ApplyJson(Saved));TestEqual(TEXT("All slots and colours persist independently"),Restored.ToJson(),Saved);
    for(const TCHAR* Invalid:{TEXT("{\"FacialGrooms\":{\"Eyebrows\":{\"Color\":[1,2,0]}}}"),TEXT("{\"FacialGrooms\":{\"Unknown\":{}}}"),TEXT("{\"FacialGrooms\":{\"Eyelashes\":{\"Asset\":\"bad path\"}}}"),TEXT("{\"SkinDetails\":{\"Scars\":{\"Strength\":-1}}}"),TEXT("{\"SkinDetails\":{\"Tattoos\":{\"Mask\":\"C:/mask.png\"}}}")})
    {TestFalse(TEXT("Reject invalid facial detail settings"),Restored.ApplyJson(Invalid));TestEqual(TEXT("Invalid patch is atomic"),Restored.ToJson(),Saved);}
    TestTrue(TEXT("Clear one slot"),Restored.ApplyJson(TEXT("{\"FacialGrooms\":{\"Eyebrows\":{\"Asset\":\"\"}}}")));
    TestTrue(TEXT("Only eyebrows removed"),Restored.Details.Grooms[1].Asset.IsEmpty());TestEqual(TEXT("Eyelashes retained"),Restored.Details.Grooms[2].Asset,Model.Details.Grooms[2].Asset);
    TestTrue(TEXT("Old appearance files remain valid"),Restored.ApplyJson(TEXT("{\"Hair\":\"\",\"Width\":1}")));TestTrue(TEXT("Legacy hair field remains authoritative"),Restored.Details.Grooms[0].Asset.IsEmpty());
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceDetailMaterialsTest,"Odyssey.LipSync.FaceDetailMaterials",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceDetailMaterialsTest::RunTest(const FString&)
{
    auto* Native=LoadObject<UMaterialInterface>(nullptr,TEXT("/MetaHumanCharacter/Materials/MI_Skin_Head_UI_LOD0.MI_Skin_Head_UI_LOD0"));
    if(!TestNotNull(TEXT("Native skin shader"),Native))return false;
    for(bool Baked:{false,true})
    {
        FOdysseyFaceAppearance Model(TEXT("/Test/Test.Test"));Model.Head.Reset(NewObject<USkeletalMesh>());
        auto* Source=NewObject<UMaterialInstanceConstant>(Model.Head.Get());Source->SetParentEditorOnly(Native);Source->SetStaticSwitchParameterValueEditorOnly(FMaterialParameterInfo(TEXT("Use Baked Material")),Baked);Source->PostEditChange();
        Model.Head->GetMaterials().Add(FSkeletalMaterial(Source,true,false,TEXT("head_shader")));Model.Head->GetMaterials().Add(FSkeletalMaterial(Source,true,false,TEXT("eyeLeft_shader")));
        Model.ApplyMaterialOverrides();auto* Before=Model.Head->GetMaterials()[0].MaterialInterface.Get();auto* EyeBefore=Model.Head->GetMaterials()[1].MaterialInterface.Get();
        Model.Details.Skin[0].Mask=TEXT("/Engine/EngineResources/WhiteSquareTexture.WhiteSquareTexture");Model.Details.Skin[0].Color=FLinearColor::Red;
        Model.Details.Skin[1].Mask=TEXT("/Engine/EngineResources/Black.Black");Model.Details.Skin[1].Color=FLinearColor::Blue;Model.Details.Skin[1].Strength=.4f;
        Model.ApplyMaterialOverrides();auto* Detail=Model.Head->GetMaterials()[0].MaterialInterface.Get();
        TestTrue(TEXT("Private shader variant"),Detail!=Before&&Detail->GetMaterial()!=Before->GetMaterial());TestTrue(TEXT("Eye material untouched"),Model.Head->GetMaterials()[1].MaterialInterface.Get()==EyeBefore);
        bool Actual=false;FGuid Guid;TestTrue(TEXT("Native switches preserved"),Detail->GetStaticSwitchParameterValue(FMaterialParameterInfo(TEXT("Use Baked Material")),Actual,Guid));TestEqual(TEXT("Active skin branch preserved"),Actual,Baked);
        FLinearColor Tint;TestTrue(TEXT("Scar colour parameter exists"),Detail->GetVectorParameterValue(FMaterialParameterInfo(TEXT("OdysseyScarsColor")),Tint));TestTrue(TEXT("Scar colour applied"),Tint.Equals(FLinearColor::Red));
        float Strength=0;Detail->GetScalarParameterValue(FMaterialParameterInfo(TEXT("OdysseyTattoosStrength")),Strength);TestEqual(TEXT("Tattoo independent strength"),Strength,.4f);
        UTexture* Mask=nullptr;Detail->GetTextureParameterValue(FMaterialParameterInfo(TEXT("Makeup FoundationConcealer Mask")),Mask);TestNotNull(TEXT("Scar texture bound"),Mask);
        Model.ApplyMaterialOverrides();TestTrue(TEXT("Repeated edits reuse material without stacking layers"),Model.Head->GetMaterials()[0].MaterialInterface.Get()==Detail);
        Model.Details.Skin[0].Mask.Empty();Model.ApplyMaterialOverrides();Detail->GetScalarParameterValue(FMaterialParameterInfo(TEXT("OdysseyScarsStrength")),Strength);TestEqual(TEXT("Removing scar retains tattoo but disables scar"),Strength,0.f);
        Model.Details.Skin[1].Mask.Empty();Model.ApplyMaterialOverrides();TestTrue(TEXT("Clearing both restores original skin instance"),Model.Head->GetMaterials()[0].MaterialInterface.Get()==Before);
        FAssetCompilingManager::Get().FinishAllCompilation();
        if(!GUsingNullRHI)
        {
            const auto* Resource=Detail->GetMaterialResource(GMaxRHIFeatureLevel);
            if(TestNotNull(TEXT("Detail rendering resource"),Resource))
            {
                for(const auto& Error:Resource->GetCompileErrors())AddError(Error);
                const auto* Shaders=Resource->GetGameThreadShaderMap();
                if(TestNotNull(TEXT("Detail shaders compiled"),Shaders))
                    TestEqual(TEXT("Rendered shader uses the detail graph, not the copied preset cache"),Shaders->GetShaderMapId().BaseMaterialId,Detail->GetMaterial()->StateId);
            }
        }
    }
    return true;
}
