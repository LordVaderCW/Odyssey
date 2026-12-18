// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyCharacterWardrobe.h"
#include "OdysseyFaceAppearance.h"
#include "SOdysseyFaceAppearance.h"
#include "Slate/DeferredCleanupSlateBrush.h"
#include "Widgets/Images/SImage.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Text/STextBlock.h"
#include "ContentBrowserModule.h"
#include "IContentBrowserSingleton.h"
#include "Misc/PackageName.h"
#include "Engine/StaticMesh.h"
#include "MetaHumanWardrobeItem.h"
namespace {FText AssetLabel(const FString& Path){return FText::FromString(Path.IsEmpty()?TEXT("Match current character"):FPackageName::ObjectPathToObjectName(Path).Replace(TEXT("_"),TEXT(" ")));}}
FString SOdysseyCharacterWardrobe::SelectedAsset()
{
    TArray<FAssetData> Assets;FModuleManager::LoadModuleChecked<FContentBrowserModule>(TEXT("ContentBrowser")).Get().GetSelectedAssets(Assets);
    return Assets.Num()==1?Assets[0].GetObjectPathString():FString();
}
void SOdysseyCharacterWardrobe::Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> InModel,TFunction<bool(const FOdysseyCharacterParts&)> Apply,FSimpleDelegate Fit,FSimpleDelegate Save)
{
    Model=InModel;OnApply=MoveTemp(Apply);OnFit=Fit;OnSave=Save;
    BodyPresets.Add(MakeShared<FString>());for(const auto& Path:FOdysseyFaceAppearance::Discover(false))if(Path.StartsWith(TEXT("/MetaHumanCharacter/Optional/Presets/")))BodyPresets.Add(MakeShared<FString>(Path));
    for(const auto& Path:FOdysseyCharacterAssembly::DiscoverClothing())ClothingAssets.Add(MakeShared<FString>(Path));
    auto Layout=SNew(SVerticalBox);
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Add installed clothing or select an imported rigged asset in the Content Browser. Each category can contain several items. Rigid accessories use the attachment bone and offsets.")))];
    for(const auto& Category:FOdysseyCharacterParts::Categories())
    {
        auto List=SNew(SVerticalBox);Rows.Add(Category,List);
        TSharedPtr<SExpandableArea> Area;
        Layout->AddSlot().AutoHeight()[SAssignNew(Area,SExpandableArea).InitiallyCollapsed(true).Padding(4).HeaderPadding(FMargin(4,6))
            .OnAreaExpansionChanged_Lambda([this,Category](bool Expanded){ExpandedCategories.Add(Category,Expanded);})
            .HeaderContent()[SNew(STextBlock).Text(FText::FromString(Category))]
            .BodyContent()[SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&ClothingAssets).MaxListHeight(280)
                    .OnGenerateWidget_Lambda([this](TSharedPtr<FString> Item){return SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(ClothingLabel(*Item)).ToolTipText(FText::FromString(*Item))]
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(FPackageName::GetLongPackagePath(*Item))).ColorAndOpacity(FSlateColor::UseSubduedForeground()).ToolTipText(FText::FromString(*Item))];})
                    .OnSelectionChanged_Lambda([this,Category](TSharedPtr<FString> Item,ESelectInfo::Type){if(Item)SelectedClothing.Add(Category,*Item);})
                    [SNew(STextBlock).AutoWrapText(true).Text_Lambda([this,Category]{const auto Path=SelectedClothing.FindRef(Category);return Path.IsEmpty()?FText::FromString(TEXT("Choose installed clothing...")):ClothingLabel(Path);})]]
                +SVerticalBox::Slot().AutoHeight().Padding(0,4)[SNew(SButton).Text(FText::FromString(TEXT("Add chosen clothing")))
                    .IsEnabled_Lambda([this,Category]{const auto Path=SelectedClothing.FindRef(Category);return !EditingClothing&&!Path.IsEmpty()&&!Model->Parts.Clothing.ContainsByPredicate([&](const FOdysseyWearable& Item){return Item.Asset==Path;});})
                    .OnClicked_Lambda([this,Category]{Add(Category,SelectedClothing.FindRef(Category));return FReply::Handled();})]
                +SVerticalBox::Slot().AutoHeight().Padding(0,4)[SNew(SButton).Text(FText::FromString(TEXT("Add selected Content Browser asset"))).OnClicked_Lambda([this,Category]{const FString Path=SelectedAsset();if(Path.IsEmpty())Message=TEXT("Select one rigged mesh, wardrobe/cloth asset or rigid accessory in the Content Browser.");else Add(Category,Path);return FReply::Handled();})]
                +SVerticalBox::Slot().AutoHeight()[List]]];
        Areas.Add(Category,Area);
    }
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Message);})];
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Save character setup"))).OnClicked_Lambda([this]{OnSave.ExecuteIfBound();return FReply::Handled();})];
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Model->BodyCacheStatus);}).ToolTipText_Lambda([this]{return FText::FromString(Model->BodyCachePath);})];
    ChildSlot[Layout];Rebuild();
}
void SOdysseyCharacterWardrobe::RestoreCategories(const TMap<FString,bool>& State)
{
    ExpandedCategories=State;for(const auto& Pair:State)if(auto Area=Areas.Find(Pair.Key))(*Area)->SetExpanded(Pair.Value);
}
TSharedRef<SWidget> SOdysseyCharacterWardrobe::BodyControls()
{
    static const FComboBoxStyle ThumbnailStyle=FComboBoxStyle(FCoreStyle::Get().GetWidgetStyle<FComboBoxStyle>(TEXT("ComboBox"))).SetMenuRowPadding(FMargin(0));
    auto Layout=SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SCheckBox).IsChecked_Lambda([this]{return Model->Parts.ShowBody?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this](ECheckBoxState State){auto Parts=Model->Parts;Parts.ShowBody=State==ECheckBoxState::Checked;OnApply(Parts);})[SNew(STextBlock).Text(FText::FromString(TEXT("Show body with head")))]]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(STextBlock).Text(FText::FromString(TEXT("Body preset")))]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SComboBox<TSharedPtr<FString>>).ComboBoxStyle(&ThumbnailStyle).OptionsSource(&BodyPresets).MaxListHeight(400)
            .OnGenerateWidget_Lambda([this](TSharedPtr<FString> Item){return BodyPresetRow(*Item,false);})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){if(Item){auto Parts=Model->Parts;Parts.ShowBody=true;Parts.Body=*Item;OnApply(Parts);}})
            [SNew(STextBlock).Text_Lambda([this]{return AssetLabel(Model->Parts.Body);})]]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Use selected body asset"))).OnClicked_Lambda([this]{auto Parts=Model->Parts;const auto Path=SelectedAsset();if(Path.IsEmpty())Model->Status=TEXT("Select a MetaHuman Character or compatible body Skeletal Mesh in the Content Browser.");else{Parts.ShowBody=true;Parts.Body=Path;Parts.BodyDimensions=FVector::OneVector;OnApply(Parts);}return FReply::Handled();})]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(STextBlock).Text(FText::FromString(TEXT("Body skin appearance from preset")))]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SComboBox<TSharedPtr<FString>>).ComboBoxStyle(&ThumbnailStyle).OptionsSource(&BodyPresets).MaxListHeight(400)
            .OnGenerateWidget_Lambda([this](TSharedPtr<FString> Item){return BodyPresetRow(*Item,true);})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){if(Item){auto Parts=Model->Parts;Parts.BodySkin=*Item;OnApply(Parts);}})
            [SNew(STextBlock).Text_Lambda([this]{return Model->Parts.BodySkin.IsEmpty()?FText::FromString(TEXT("Follow head / original custom skin")):AssetLabel(Model->Parts.BodySkin);})]];
    Layout->AddSlot().AutoHeight().Padding(3,8)[SNew(STextBlock).Text(FText::FromString(TEXT("Body proportions (%)")))];
    const TCHAR* Names[]={TEXT("Width"),TEXT("Depth"),TEXT("Height")};
    for(int32 Axis=0;Axis<3;++Axis)
        Layout->AddSlot().AutoHeight().Padding(3,2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Names[Axis]))]
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SSpinBox<float>).MinValue(75).MaxValue(125).Delta(1)
                .IsEnabled_Lambda([this]{return Model->Parts.ShowBody&&Model->CanFitBody();})
                .Value_Lambda([this,Axis]{return static_cast<float>(Model->Parts.BodyDimensions[Axis]*100);})
                .OnValueCommitted_Lambda([this,Axis](float Value,ETextCommit::Type){if(!FMath::IsFinite(Value))return;auto Parts=Model->Parts;Parts.BodyDimensions[Axis]=FMath::Clamp(Value,75.f,125.f)/100.;OnApply(Parts);})]];
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Reset body proportions"))).OnClicked_Lambda([this]{auto Parts=Model->Parts;Parts.BodyDimensions=FVector::OneVector;OnApply(Parts);return FReply::Handled();})];
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Commit proportions with Enter to refit the native body, neck seam and supported clothing. Custom meshes retain their imported proportions and require compatible skin slots/UVs for preset skins.")))];
    Layout->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Save character setup"))).OnClicked_Lambda([this]{OnSave.ExecuteIfBound();return FReply::Handled();})];
    Layout->AddSlot().AutoHeight()[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Frame full character (both views)"))).OnClicked_Lambda([this]{OnFit.ExecuteIfBound();return FReply::Handled();})]
        +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Model->Status);})]];
    return Layout;
}
TSharedRef<SWidget> SOdysseyCharacterWardrobe::BodyPresetRow(const FString& Path,bool Skin)
{
    if(!Thumbnails.Contains(Path))Thumbnails.Add(Path,Path.IsEmpty()?nullptr:SOdysseyFaceAppearance::LoadThumbnail(Path,true));
    auto Brush=Thumbnails.FindRef(Path);
    TSharedRef<SWidget> Icon=Brush.IsValid()?StaticCastSharedRef<SWidget>(SNew(SImage).Image(Brush->GetSlateBrush())):StaticCastSharedRef<SWidget>(SNew(STextBlock).Text(FText::FromString(TEXT("—"))));
    return SNew(SBox).HeightOverride(40)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(2,0,8,0)[SNew(SBox).WidthOverride(36).HeightOverride(36)[Icon]]
        +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(Path.IsEmpty()&&Skin?FText::FromString(TEXT("Follow head / original custom skin")):AssetLabel(Path))]];
}
void SOdysseyCharacterWardrobe::Add(const FString& Category,const FString& Path)
{
    if(EditingClothing||Path.IsEmpty())return;
    TGuardValue<bool> Guard(EditingClothing,true);
    auto Parts=Model->Parts;
    if(Parts.Clothing.Num()>=32){Message=TEXT("A preview supports up to 32 clothing and accessory items.");return;}
    if(Parts.Clothing.ContainsByPredicate([&](const FOdysseyWearable& Item){return Item.Asset==Path;})){Message=TEXT("That asset is already equipped. Remove it before moving it to another category.");return;}
    FOdysseyWearable Item;Item.Category=Category;Item.Asset=Path;
    if(Category==TEXT("Upper body")||Category==TEXT("Capes or cloaks"))Item.Bone=TEXT("spine_03");
    else if(Category==TEXT("Lower body")||Category==TEXT("Belts"))Item.Bone=TEXT("pelvis");
    else if(Category==TEXT("Feet"))Item.Bone=TEXT("foot_l");
    Parts.Clothing.Add(Item);
    if(FOdysseyCharacterParts::Categories().IndexOfByKey(Category)>=4)Parts.ShowBody=true;
    if(OnApply(Parts)){Message.Empty();Rebuild();}else Message=Model->Status;
}
FText SOdysseyCharacterWardrobe::ClothingLabel(const FString& Path)
{
    if(!ClothingLabels.Contains(Path))ClothingLabels.Add(Path,FOdysseyCharacterAssembly::ClothingLabel(Path));
    return ClothingLabels.FindChecked(Path);
}
void SOdysseyCharacterWardrobe::Rebuild()
{
    // Focus-loss commits from removed rows must never edit a replacement row at the same index.
    const uint64 Revision=++RowsRevision;
    for(auto& Pair:Rows)Pair.Value->ClearChildren();
    for(int32 I=0;I<Model->Parts.Clothing.Num();++I)
    {
        const auto& Item=Model->Parts.Clothing[I];auto List=Rows.FindRef(Item.Category);if(!List)continue;
        List->AddSlot().AutoHeight().Padding(0,5)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).AutoWrapText(true).Text(ClothingLabel(Item.Asset)).ToolTipText(FText::FromString(Item.Asset))]
            +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Remove"))).OnClicked_Lambda([this,I,Revision]{if(EditingClothing||Revision!=RowsRevision)return FReply::Handled();TGuardValue<bool> Guard(EditingClothing,true);auto Parts=Model->Parts;if(Parts.Clothing.IsValidIndex(I)){Parts.Clothing.RemoveAt(I);if(OnApply(Parts)){Message.Empty();Rebuild();}else Message=Model->Status;}return FReply::Handled();})]];
        UObject* Asset=FindObject<UObject>(nullptr,*Item.Asset);if(auto* W=Cast<UMetaHumanWardrobeItem>(Asset))Asset=W->PrincipalAsset.Get();
        if(!Cast<UStaticMesh>(Asset))continue;
        List->AddSlot().AutoHeight()[SNew(SEditableTextBox).Text(FText::FromName(Item.Bone)).HintText(FText::FromString(TEXT("Rigid attachment bone"))).ToolTipText(FText::FromString(TEXT("Bone name for rigid Static Mesh accessories. Rigged clothing uses its skin weights.")))
            .OnTextCommitted_Lambda([this,I,Revision](const FText& Value,ETextCommit::Type){if(EditingClothing||Revision!=RowsRevision)return;TGuardValue<bool> Guard(EditingClothing,true);auto Parts=Model->Parts;if(Parts.Clothing.IsValidIndex(I)){Parts.Clothing[I].Bone=FName(*Value.ToString());if(!OnApply(Parts))Message=Model->Status;}})];
        const TCHAR* Labels[]={TEXT("Offset X"),TEXT("Offset Y"),TEXT("Offset Z"),TEXT("Pitch"),TEXT("Yaw"),TEXT("Roll"),TEXT("Scale")};
        for(int32 Axis=0;Axis<7;++Axis)
        {
            auto Value=[](const FOdysseyWearable& W,int32 A)->double {if(A<3)return W.Offset[A];if(A==3)return W.Rotation.Pitch;if(A==4)return W.Rotation.Yaw;if(A==5)return W.Rotation.Roll;return W.Scale;};
            List->AddSlot().AutoHeight().Padding(0,1)[SNew(SHorizontalBox)
                +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Labels[Axis]))]
                +SHorizontalBox::Slot().FillWidth(1)[SNew(SSpinBox<double>).MinValue(Axis==6?.01:-1000).MaxValue(Axis==6?10:1000).Delta(Axis==6?.01:1).MaxFractionalDigits(2)
                    .Value_Lambda([this,I,Axis,Value,Revision]{return Revision==RowsRevision&&Model->Parts.Clothing.IsValidIndex(I)?Value(Model->Parts.Clothing[I],Axis):0.;})
                    .OnValueCommitted_Lambda([this,I,Axis,Revision](double V,ETextCommit::Type){if(EditingClothing||Revision!=RowsRevision)return;TGuardValue<bool> Guard(EditingClothing,true);auto Parts=Model->Parts;if(!Parts.Clothing.IsValidIndex(I)||!FMath::IsFinite(V))return;auto& W=Parts.Clothing[I];if(Axis<3)W.Offset[Axis]=V;else if(Axis==3)W.Rotation.Pitch=V;else if(Axis==4)W.Rotation.Yaw=V;else if(Axis==5)W.Rotation.Roll=V;else W.Scale=V;if(!OnApply(Parts))Message=Model->Status;})]];
        }
    }
}
