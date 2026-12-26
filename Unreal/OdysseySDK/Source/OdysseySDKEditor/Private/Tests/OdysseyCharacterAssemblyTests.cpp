// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "UObject/Package.h"
#include "../OdysseyCharacterAssembly.h"
#include "../OdysseyFaceAppearance.h"
#include "../OdysseyFaceDriver.h"
#include "../OdysseyFaceAnimInstance.h"
#include "Components/PoseableMeshComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "PreviewScene.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/StaticMesh.h"
#include "Engine/Texture.h"
#include "Materials/MaterialInterface.h"
#include "Misc/PackageName.h"
#include "../SOdysseyCharacterWardrobe.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Text/STextBlock.h"
#include "MetaHumanWardrobeItem.h"
#include "UObject/UObjectIterator.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Rendering/SkeletalMeshLODRenderData.h"
#include "Engine/World.h"
#include "../OdysseyFaceInspection.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDefaultBodyPoseTest,"Odyssey.LipSync.DefaultBodyPose",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDefaultBodyPoseTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Appearance(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));Appearance.Parts.ShowBody=true;
    if(!TestTrue(TEXT("Default matching body loads"),Appearance.Load()))return false;
    FPreviewScene Left(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)),Right(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Face->SetDisablePostProcessBlueprint(true);Left.AddComponent(Face,FTransform::Identity);
    Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
    FOdysseyFaceDriver Driver;if(!TestTrue(TEXT("Driver initialized"),Driver.Initialize(Face,Left,Appearance.HasRig())))return false;
    Driver.Update({});Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();
    Face->SetForcedLOD(1);Face->SetVisibility(false,false);Face->RecalcRequiredBones(0);
    auto* ShadedFace=NewObject<USkeletalMeshComponent>();ShadedFace->SetSkeletalMesh(Appearance.Head.Get());ShadedFace->SetDisablePostProcessBlueprint(true);
    ShadedFace->bIgnoreLeaderPoseComponentLOD=true;ShadedFace->SetLeaderPoseComponent(Face,false,false);Left.AddComponent(ShadedFace,FTransform::Identity);
    FOdysseyFaceInspection Inspection(Face);
    Driver.Update({});Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();
    FOdysseyCharacterAssembly Assembly(Left,Right,Face);Assembly.SetBody(Appearance.Body.Get());Assembly.Synchronize(0,2);
    const auto& Ref=Appearance.Body->GetRefSkeleton();TArray<FTransform> Rest;Rest.SetNum(Ref.GetNum());
    for(int32 I=0;I<Ref.GetNum();++I){const int32 Parent=Ref.GetParentIndex(I);Rest[I]=Parent==INDEX_NONE?Ref.GetRefBonePose()[I]:Ref.GetRefBonePose()[I]*Rest[Parent];}
    for(const TCHAR* Bone:{TEXT("pelvis"),TEXT("spine_04"),TEXT("clavicle_l"),TEXT("neck_01"),TEXT("head")})
    {
        const int32 I=Ref.FindBoneIndex(Bone);if(I==INDEX_NONE)continue;
        AddInfo(FString::Printf(TEXT("Default %s: bind %s; posed %s"),Bone,*Rest[I].ToString(),*Assembly.Body()->GetBoneTransform(I).ToString()));
        TestTrue(FString::Printf(TEXT("Default body retains bind pose: %s"),Bone),Assembly.Body()->GetBoneTransform(I).Equals(Rest[I],.01f));
        const FMatrix Skin=FMatrix(Appearance.Body->GetRefBasesInvMatrix()[I])*Rest[I].ToMatrixWithScale();
        AddInfo(FString::Printf(TEXT("Default %s skinning translation %s"),Bone,*Skin.GetOrigin().ToString()));
        TestTrue(FString::Printf(TEXT("Neutral skinning preserves body vertices: %s"),Bone),Skin.Equals(FMatrix::Identity,.01f));
    }
    AddInfo(FString::Printf(TEXT("Head bounds %s; body bounds %s; cache %s"),*Appearance.Head->GetBounds().ToString(),*Appearance.Body->GetBounds().ToString(),*Appearance.BodyCachePath));
    Assembly.ClothingFitBody=[&Appearance]{return Appearance.ClothingFitBody();};
    FOdysseyWearable Garment;Garment.Category=TEXT("Upper body");Garment.Asset=TEXT("/MetaHumanCharacter/Optional/Clothing/WI_DefaultGarment.WI_DefaultGarment");
    if(!TestTrue(TEXT("Default garment loads"),Assembly.SetClothing({Garment})))return false;
    Assembly.Synchronize(0,2);
    for(TObjectIterator<UPoseableMeshComponent> It;It;++It)
    {
        if(It->GetWorld()!=Left.GetWorld()||*It==Assembly.Body())continue;
        auto* Mesh=Cast<USkeletalMesh>(It->GetSkinnedAsset());if(!Mesh)continue;
        AddInfo(FString::Printf(TEXT("Fitted garment bounds %s; fitting body %s"),*Mesh->GetBounds().ToString(),*Appearance.ClothingFitBody()->GetBounds().ToString()));
        for(const TCHAR* Bone:{TEXT("pelvis"),TEXT("spine_04"),TEXT("clavicle_l"),TEXT("neck_01")})
        {
            const int32 I=Mesh->GetRefSkeleton().FindBoneIndex(Bone);if(I==INDEX_NONE)continue;
            const FMatrix Skin=FMatrix(Mesh->GetRefBasesInvMatrix()[I])*It->GetComponentSpaceTransforms()[I].ToMatrixWithScale();
            AddInfo(FString::Printf(TEXT("Garment %s skinning translation %s"),Bone,*Skin.GetOrigin().ToString()));
            TestTrue(FString::Printf(TEXT("Neutral skinning preserves fitted garment: %s"),Bone),Skin.Equals(FMatrix::Identity,.01f));
        }
    }
    for(auto* Component:{static_cast<USkinnedMeshComponent*>(Face),static_cast<USkinnedMeshComponent*>(Assembly.Body())})
    {
        auto* Mesh=CastChecked<USkeletalMesh>(Component->GetSkinnedAsset());const auto& LOD=Mesh->GetResourceForRendering()->LODRenderData[0];
        FBox Original(ForceInit),Skinned(ForceInit);double MaxError=0;
        for(uint32 I=0;I<LOD.GetNumVertices();++I)
        {
            const FVector P(LOD.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(I));
            const FVector Q(USkinnedMeshComponent::GetSkinnedVertexPosition(Component,I,LOD,*Component->GetSkinWeightBuffer(0)));
            Original+=P;Skinned+=Q;MaxError=FMath::Max(MaxError,FVector::Distance(P,Q));
        }
        AddInfo(FString::Printf(TEXT("%s vertex bounds: imported %s; skinned %s; max displacement %f"),*Mesh->GetName(),*Original.ToString(),*Skinned.ToString(),MaxError));
    }
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCharacterPartsSettingsTest,"Odyssey.LipSync.CharacterPartsSettings",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCharacterPartsSettingsTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Settings(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    TestTrue(TEXT("Legacy head-only preference remains valid"),Settings.ApplyJson(TEXT("{\"Width\":1.1}")));
    TestFalse(TEXT("Legacy settings do not enable a body"),Settings.Parts.ShowBody);
    Settings.Parts.ShowBody=true;Settings.Parts.Body=TEXT("/MetaHumanCharacter/Optional/Presets/Jorge.Jorge");
    Settings.Parts.BodySkin=TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada");Settings.Parts.BodyDimensions=FVector(1.05,.95,1.1);
    for(const auto& Category:FOdysseyCharacterParts::Categories())
    {FOdysseyWearable Item;Item.Category=Category;Item.Asset=TEXT("/Engine/BasicShapes/Cube.Cube");Item.Offset=FVector(1,2,3);Item.Scale=.1f;Settings.Parts.Clothing.Add(Item);}
    FOdysseyFaceAppearance Copy(TEXT("/Test/Test.Test"));const auto Saved=Settings.ToJson();
    TestTrue(TEXT("Read body and ten clothing categories"),Copy.ApplyJson(Saved));TestEqual(TEXT("All settings round trip"),Copy.ToJson(),Saved);
    for(const TCHAR* Invalid:{TEXT("{\"BodyWidth\":0}"),TEXT("{\"BodyHeight\":1.26}"),TEXT("{\"BodyDepth\":\"wide\"}"),TEXT("{\"BodySkin\":\"invalid\"}"),TEXT("{\"ShowBody\":\"yes\"}"),TEXT("{\"Body\":\"C:/mesh.fbx\"}"),TEXT("{\"Clothing\":[{\"Category\":\"Unknown\",\"Asset\":\"/Test/Test.Test\"}]}"),TEXT("{\"Clothing\":[{\"Category\":\"Headwear\",\"Asset\":\"/Test/Test.Test\",\"Scale\":0}]}"),TEXT("{\"Clothing\":null}")})
    {TestFalse(FString(TEXT("Invalid parts rejected atomically: "))+Invalid,Copy.ApplyJson(Invalid));TestEqual(TEXT("Prior settings retained"),Copy.ToJson(),Saved);}
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCharacterAssemblyTest,"Odyssey.LipSync.CharacterAssembly",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCharacterAssemblyTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Appearance(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    Appearance.Parts.ShowBody=true;Appearance.Parts.Body=TEXT("/MetaHumanCharacter/Optional/Presets/Jorge.Jorge");
    double OriginalHeight=0;
    {
        FOdysseyFaceAppearance Original(Appearance.HeadPath);Original.Parts=Appearance.Parts;
        if(!TestTrue(TEXT("Prepare original proportions"),Original.Load()))return false;
        OriginalHeight=Original.Body->GetBounds().BoxExtent.Z*2;
    }
    Appearance.Parts.BodyDimensions=FVector(1.05,.95,1.1);
    if(!TestTrue(TEXT("Fit Bruce head to Jorge native body state"),Appearance.Load())){AddError(Appearance.Status);return false;}
    if(!TestNotNull(TEXT("Native body generated"),Appearance.Body.Get()))return false;
    TestTrue(TEXT("Native fitting changes body height"),Appearance.Body->GetBounds().BoxExtent.Z*2>OriginalHeight*1.05);
    TestTrue(TEXT("Prepared body stored as a project asset"),!Appearance.BodyCachePath.IsEmpty()&&FPackageName::DoesPackageExist(FPackageName::ObjectPathToPackageName(Appearance.BodyCachePath)));
    {
        FOdysseyFaceAppearance Cached(Appearance.HeadPath);Cached.Parts=Appearance.Parts;Cached.Parts.ShowBody=false;
        if(!TestTrue(TEXT("Reopen hidden prepared body"),Cached.Load()))return false;
        TestTrue(TEXT("Saved fitting state reused"),Cached.BodyCacheHit);
        TestNotNull(TEXT("Hidden cached body remains prepared"),Cached.Body.Get());
        if(Cached.Body.IsValid())TestTrue(TEXT("Cached proportions are not applied twice"),Cached.Body->GetBounds().BoxExtent.Equals(Appearance.Body->GetBounds().BoxExtent,.01));
        auto Shown=Cached.Parts;Shown.ShowBody=true;
        TestFalse(TEXT("Showing a prepared body does not rebuild"),Cached.NeedsBodyRebuild(Shown));
        TestFalse(TEXT("Hiding a prepared body does not rebuild"),Appearance.NeedsBodyRebuild(Cached.Parts));
        Shown.BodyDimensions.Z=.9;TestTrue(TEXT("Changed proportions require a different fit"),Cached.NeedsBodyRebuild(Shown));
    }
    const auto HeadMaterials=Appearance.Head->GetMaterials();const auto OriginalBodyMaterials=Appearance.Body->GetMaterials();
    TestTrue(TEXT("Independent body skin accepted"),Appearance.SetBodySkin(TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada")));
    TestTrue(TEXT("Body material changed"),Appearance.Body->GetMaterials()!=OriginalBodyMaterials);
    TestTrue(TEXT("Body skin preserves head materials"),Appearance.Head->GetMaterials()==HeadMaterials);
    // Editable skins use owned dynamic instances, which can be recreated when
    // head materials refresh. Compare rendered parameters, not instance identity.
    auto MaterialValues=[](USkeletalMesh* Mesh)
    {
        TArray<FString> Values;
        for(const auto& Slot:Mesh->GetMaterials())if(auto* Material=Slot.MaterialInterface.Get())
        {
            const FString Prefix=Slot.MaterialSlotName.ToString();TArray<FMaterialParameterInfo> Parameters;TArray<FGuid> Ids;
            Material->GetAllScalarParameterInfo(Parameters,Ids);
            for(const auto& Info:Parameters){float Value=0;if(Material->GetScalarParameterValue(Info,Value))Values.Add(Prefix+Info.Name.ToString()+FString::Printf(TEXT("=%.9g"),Value));}
            Parameters.Reset();Ids.Reset();Material->GetAllVectorParameterInfo(Parameters,Ids);
            for(const auto& Info:Parameters){FLinearColor Value;if(Material->GetVectorParameterValue(Info,Value))Values.Add(Prefix+Info.Name.ToString()+Value.ToString());}
            Parameters.Reset();Ids.Reset();Material->GetAllTextureParameterInfo(Parameters,Ids);
            for(const auto& Info:Parameters){UTexture* Value=nullptr;if(Material->GetTextureParameterValue(Info,Value))Values.Add(Prefix+Info.Name.ToString()+GetPathNameSafe(Value));}
        }
        Values.Sort();return Values;
    };
    const auto SeparateBodyMaterials=MaterialValues(Appearance.Body.Get());
    TestTrue(TEXT("Independent body skin has testable parameters"),!SeparateBodyMaterials.IsEmpty());
    TestTrue(TEXT("Change head skin independently"),Appearance.SetSkin(TEXT("/MetaHumanCharacter/Optional/Presets/Lorenzo.Lorenzo")));
    TestTrue(TEXT("Head skin preserves independently selected body skin"),MaterialValues(Appearance.Body.Get())==SeparateBodyMaterials);
    TestTrue(TEXT("Follow head skin restored"),Appearance.SetBodySkin(TEXT("")));
    TestTrue(TEXT("Follow head updates body materials"),MaterialValues(Appearance.Body.Get())!=SeparateBodyMaterials);
    FPreviewScene Left(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)),Right(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Face->SetDisablePostProcessBlueprint(true);Left.AddComponent(Face,FTransform::Identity);
    Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
    FOdysseyFaceDriver Driver;if(!TestTrue(TEXT("Speech driver attached"),Driver.Initialize(Face,Left,Appearance.HasRig())))return false;
    FOdysseyCharacterAssembly Assembly(Left,Right,Face);
    int32 FitRequests=0;
    Assembly.ClothingFitBody=[&Appearance,&FitRequests]{++FitRequests;return Appearance.ClothingFitBody();};
    if(!TestTrue(TEXT("Body accepted"),Assembly.SetBody(Appearance.Body.Get())))return false;
    auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
    auto Evaluate=[&](float Turn,float Jaw)
    {
        FOdysseyHeadMotionDelta Motion;Motion.Rotation=FQuat(FVector::UpVector,Turn);Instance->HeadMotion={{TEXT("neck_01"),Motion}};Instance->HeadMotionWeight=1;
        Instance->Controls={{TEXT("CTRL_expressions_jawOpen"),Jaw}};Driver.Update(Instance->Controls);Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();Assembly.Synchronize(0,2);
    };
    Evaluate(0,0);const FTransform Neutral=Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head")));
    // At rest, sharing the facial rig must not move the torso out of its bind pose.
    const auto& BodyRef=Appearance.Body->GetRefSkeleton();
    TArray<FTransform> BodyRest;BodyRest.SetNum(BodyRef.GetNum());
    for(int32 I=0;I<BodyRef.GetNum();++I)
    {
        const int32 Parent=BodyRef.GetParentIndex(I);
        BodyRest[I]=Parent==INDEX_NONE?BodyRef.GetRefBonePose()[I]:BodyRef.GetRefBonePose()[I]*BodyRest[Parent];
    }
    for(const TCHAR* Bone:{TEXT("pelvis"),TEXT("spine_01"),TEXT("spine_04"),TEXT("clavicle_l"),TEXT("upperarm_l"),TEXT("neck_01"),TEXT("head")})
    {
        const int32 I=BodyRef.FindBoneIndex(Bone);if(I==INDEX_NONE)continue;
        const auto Actual=Assembly.Body()->GetBoneTransform(I);
        TestTrue(FString::Printf(TEXT("Neutral body retains fitted bind pose: %s"),Bone),Actual.Equals(BodyRest[I],.01f));
    }
    const auto JawNeutral=Face->GetBoneTransform(Face->GetBoneIndex(TEXT("FACIAL_C_Jaw")));
    Evaluate(.2f,.8f);
    TestFalse(TEXT("Neck animation reaches body head joint"),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head"))).Equals(Neutral,.001f));
    TestFalse(TEXT("Dialogue still drives the mouth with body visible"),Face->GetBoneTransform(Face->GetBoneIndex(TEXT("FACIAL_C_Jaw"))).Equals(JawNeutral,.001f));
    for(const TCHAR* Bone:{TEXT("spine_01"),TEXT("neck_01"),TEXT("neck_02"),TEXT("head")})
        TestTrue(FString::Printf(TEXT("Head and body joint stays joined: %s"),Bone),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(Bone)).Equals(Face->GetBoneTransform(Face->GetBoneIndex(Bone)),.001f));
    FOdysseyWearable Garment;Garment.Category=TEXT("Upper body");Garment.Asset=TEXT("/MetaHumanCharacter/Optional/Clothing/WI_DefaultGarment.WI_DefaultGarment");
    if(!TestTrue(TEXT("Native MetaHuman wardrobe garment fits and loads"),Assembly.SetClothing({Garment}))){AddError(Assembly.Status);return false;}
    FOdysseyWearable Accessory;Accessory.Category=TEXT("Headwear");Accessory.Asset=TEXT("/Engine/BasicShapes/Cube.Cube");Accessory.Scale=.02f;
    TestTrue(TEXT("Rigid accessory alongside native garment"),Assembly.SetClothing({Garment,Accessory}));Assembly.Synchronize(0,2);
    TestEqual(TEXT("Two equipped items"),Assembly.ClothingCount(),2);
    auto* PreparedBody=Assembly.Body();auto* PreparedHead=Face->GetSkeletalMeshAsset();
    Assembly.SetBodyVisible(false);Evaluate(.1f,.4f);
    TestFalse(TEXT("Body hidden"),Assembly.IsBodyVisible());TestFalse(TEXT("Body render component hidden"),PreparedBody->IsVisible());
    Assembly.SetBodyVisible(true);Evaluate(.2f,.8f);
    TestTrue(TEXT("Same prepared body component restored"),Assembly.Body()==PreparedBody&&PreparedBody->IsVisible());
    TestTrue(TEXT("Visibility preserves animated head"),Face->GetSkeletalMeshAsset()==PreparedHead);
    TestEqual(TEXT("Visibility retains clothing"),Assembly.ClothingCount(),2);
    Accessory.Bone=TEXT("not_a_bone");TestFalse(TEXT("Invalid attachment rejected"),Assembly.SetClothing({Garment,Accessory}));TestEqual(TEXT("Outfit retained after invalid change"),Assembly.ClothingCount(),2);
    for(int32 Cycle=0;Cycle<3;++Cycle)
    {
        TestTrue(TEXT("Remove outfit repeatedly"),Assembly.SetClothing({}));
        TestEqual(TEXT("No leftover clothing components"),Assembly.ClothingCount(),0);
        TestTrue(TEXT("Re-add same native outfit"),Assembly.SetClothing({Garment}));
        Assembly.Synchronize(0,2);
        TestEqual(TEXT("Exactly one outfit after re-add"),Assembly.ClothingCount(),1);
    }
    TestEqual(TEXT("Remove/re-add reuses the fitted outfit"),FitRequests,1);
    TestTrue(TEXT("Clear outfit"),Assembly.SetClothing({}));Evaluate(0,0);
    TestTrue(TEXT("Body returns to neutral without drift"),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head"))).Equals(Neutral,.001f));
    TestTrue(TEXT("Full body has frameable bounds"),Assembly.Bounds().GetSize().Z>100);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyWardrobeInteractionTest,"Odyssey.LipSync.WardrobeInteraction",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyWardrobeInteractionTest::RunTest(const FString&)
{
    auto Model=MakeShared<FOdysseyFaceAppearance>(TEXT("/Test/Test.Test"));
    int32 Applies=0;bool Accept=true;
    auto Wardrobe=SNew(SOdysseyCharacterWardrobe,Model,TFunction<bool(const FOdysseyCharacterParts&)>([&](const FOdysseyCharacterParts& Parts){++Applies;if(!Accept){Model->Status=TEXT("Rejected test change");return false;}Model->Parts=Parts;return true;}),FSimpleDelegate(),FSimpleDelegate());
    auto Find=[&](FString Type,FString Label=FString())
    {
        TArray<TSharedRef<SWidget>> Found;
        TFunction<bool(TSharedRef<SWidget>)> HasLabel=[&](TSharedRef<SWidget> W){if(W->GetTypeAsString()==TEXT("STextBlock")&&StaticCastSharedRef<STextBlock>(W)->GetText().ToString()==Label)return true;auto* C=W->GetChildren();for(int32 I=0;I<C->Num();++I)if(HasLabel(C->GetChildAt(I)))return true;return false;};
        TFunction<void(TSharedRef<SWidget>)> Visit=[&](TSharedRef<SWidget> W){if(W->GetTypeAsString().StartsWith(Type)&&(Label.IsEmpty()||HasLabel(W)))Found.Add(W);auto* C=W->GetChildren();for(int32 I=0;I<C->Num();++I)Visit(C->GetChildAt(I));};
        Visit(Wardrobe);return Found;
    };
    auto Click=[](TSharedRef<SWidget> W){const FKeyEvent Key(EKeys::SpaceBar,FModifierKeysState(),0,false,0,0);W->OnKeyDown(FGeometry(),Key);W->OnKeyUp(FGeometry(),Key);};
    auto Combos=Find(TEXT("SComboBox"));auto Adds=Find(TEXT("SButton"),TEXT("Add chosen clothing"));
    if(!TestEqual(TEXT("One clothing chooser per category"),Combos.Num(),10)||!TestEqual(TEXT("Explicit Add per category"),Adds.Num(),10))return false;
    auto Choose=[&](int32 Category,const TCHAR* Path){StaticCastSharedRef<SComboBox<TSharedPtr<FString>>>(Combos[Category])->SetSelectedItem(MakeShared<FString>(Path));};
    Choose(0,TEXT("/Engine/BasicShapes/Cube.Cube"));
    TestEqual(TEXT("Browsing does not equip clothing"),Applies,0);
    Click(Adds[0]);TestEqual(TEXT("Add equips once"),Model->Parts.Clothing.Num(),1);
    Click(Adds[0]);TestEqual(TEXT("Repeated Add cannot duplicate"),Model->Parts.Clothing.Num(),1);
    Choose(1,TEXT("/Engine/BasicShapes/Sphere.Sphere"));Click(Adds[1]);
    auto Removes=Find(TEXT("SButton"),TEXT("Remove"));if(!TestEqual(TEXT("Two removable items"),Removes.Num(),2))return false;
    Click(Removes[0]);TestEqual(TEXT("Remove first leaves second"),Model->Parts.Clothing.Num(),1);
    Click(Removes[0]);TestEqual(TEXT("Old row callback cannot remove shifted item"),Model->Parts.Clothing.Num(),1);
    TestEqual(TEXT("Correct item remains"),Model->Parts.Clothing[0].Asset,FString(TEXT("/Engine/BasicShapes/Sphere.Sphere")));
    for(int32 Cycle=0;Cycle<3;++Cycle)
    {
        Click(Adds[0]);TestEqual(TEXT("Re-add without choosing again"),Model->Parts.Clothing.Num(),2);
        auto Buttons=Find(TEXT("SButton"),TEXT("Remove"));Click(Buttons[0]);TestEqual(TEXT("Repeated removal affects only chosen item"),Model->Parts.Clothing.Num(),1);
    }
    Accept=false;Click(Adds[0]);TestEqual(TEXT("Rejected addition retains outfit"),Model->Parts.Clothing.Num(),1);
    auto Remaining=Find(TEXT("SButton"),TEXT("Remove"));Click(Remaining[0]);TestEqual(TEXT("Rejected removal retains outfit"),Model->Parts.Clothing.Num(),1);
    Accept=true;Click(Adds[0]);TestEqual(TEXT("Can retry after failure"),Model->Parts.Clothing.Num(),2);
    TestEqual(TEXT("Mesh uses actual asset name"),FOdysseyCharacterAssembly::ClothingLabel(TEXT("/Game/Clothes/SK_LeatherJacket.SK_LeatherJacket")).ToString(),FString(TEXT("Leather Jacket")));
    TStrongObjectPtr<UMetaHumanWardrobeItem> Named(NewObject<UMetaHumanWardrobeItem>(GetTransientPackage(),TEXT("WI_Garment_Test")));
    Named->ThumbnailName=FText::FromString(TEXT("Leather riding jacket"));Named->PrincipalAsset=FSoftObjectPath(TEXT("/Game/Clothes/SK_LeatherJacket.SK_LeatherJacket"));
    TestEqual(TEXT("Wardrobe display metadata used"),FOdysseyCharacterAssembly::ClothingLabel(Named->GetPathName()).ToString(),FString(TEXT("Leather riding jacket")));
    Named->ThumbnailName=FText::FromString(TEXT("WI Garment"));
    TestEqual(TEXT("Generic wardrobe falls back to principal asset"),FOdysseyCharacterAssembly::ClothingLabel(Named->GetPathName()).ToString(),FString(TEXT("Leather Jacket")));
    return true;
}
