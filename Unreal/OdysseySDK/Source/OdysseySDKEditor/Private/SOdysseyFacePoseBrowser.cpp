// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFacePoseBrowser.h"
#include "OdysseyDNAIcons.h"
#include "OdysseyDNAWorkbench.h"
#include "Widgets/Input/SSlider.h"
#include "Widgets/Views/STableRow.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Input/SSearchBox.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Layout/SSplitter.h"
#include "Widgets/Layout/SScrollBox.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SWidgetSwitcher.h"
#include "Widgets/Input/SComboBox.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "Styling/AppStyle.h"

void SOdysseyFacePoseBrowser::Refresh()
{
    Model->Refresh(Filter);
    auto Copy=[this](const TArray<FEntry>& Source,TArray<FEntry>& Destination){
        Destination.Empty();
        TFunction<FEntry(FEntry)> FilterEntry=[&](FEntry E)->FEntry{
            const bool Group=E->Kind.IsEmpty()||E->Kind==TEXT("RegionGroup");
            const bool IsLoop=E->Kind==TEXT("HeadMotion")||E->Kind==TEXT("RegionGroup")||(E->Kind==TEXT("AnimSequence")&&!E->Path.Contains(TEXT("Facial_Poses")));
            if(!Group&&Loops!=IsLoop)return nullptr;
            if(E->Kind==TEXT("RegionGroup"))return Loops?E:nullptr;
            auto N=MakeShared<FOdysseyFacePoseEntry>(*E);N->Children.Empty();
            for(auto C:E->Children)if(auto Child=FilterEntry(C))N->Children.Add(Child);
            if(Group&&N->Children.IsEmpty())return nullptr;return N;
        };
        for(auto E:Source)if(auto Item=FilterEntry(E))Destination.Add(Item);
    };
    Copy(Model->Standard,Standard);Copy(Model->Packs,Packs);Copy(Model->Custom,Custom);
    if(Loops)for(int32 I=Packs.Num()-1;I>=0;--I)if(Packs[I]->Label.StartsWith(TEXT("/Game/Odyssey/Animations"))){Custom.Add(Packs[I]);Packs.RemoveAt(I);}
    for(auto Tree:Trees)Tree->RequestTreeRefresh();
    for(int32 I=0;I<Trees.Num();++I)
    {auto* Roots=I==0?&Standard:I==1?&Packs:&Custom;for(auto Entry:*Roots)Trees[I]->SetItemExpansion(Entry,!Filter.IsEmpty());}
}
void SOdysseyFacePoseBrowser::Select(FEntry Entry,ESelectInfo::Type)
{
    if(!Entry)return;
    if(Entry->Kind==TEXT("RegionGroup"))
    {Model->Expand(*Entry);for(auto Tree:Trees){Tree->RequestTreeRefresh();Tree->SetItemExpansion(Entry,true);}return;}
    if(Entry->Kind==TEXT("PoseAsset")&&Entry->PoseIndex==INDEX_NONE)
    {Model->Expand(*Entry);for(auto Tree:Trees){Tree->RequestTreeRefresh();Tree->SetItemExpansion(Entry,true);}}
    if(Model->Select(*Entry,Seconds()))OnChanged.ExecuteIfBound();
}
TSharedRef<SWidget> SOdysseyFacePoseBrowser::Tree(const TCHAR* Label,TArray<FEntry>* Roots,const TCHAR* EmptyHint)
{
    TSharedPtr<STreeView<FEntry>> View;
    auto Widget=SNew(SVerticalBox).Clipping(EWidgetClipping::ClipToBounds)
        +SVerticalBox::Slot().AutoHeight().Padding(6,4)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SVerticalBox::Slot().AutoHeight().Padding(6,0)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(EmptyHint))
            .Visibility_Lambda([Roots]{return Roots->IsEmpty()?EVisibility::Visible:EVisibility::Collapsed;})]
        +SVerticalBox::Slot().FillHeight(1)[SAssignNew(View,STreeView<FEntry>).TreeItemsSource(Roots).SelectionMode(ESelectionMode::Single)
            .OnGenerateRow_Lambda([](FEntry Entry,const TSharedRef<STableViewBase>& Owner)
            {return SNew(STableRow<FEntry>,Owner).ToolTipText(FText::FromString(Entry->Path))[SNew(STextBlock).Text(FText::FromString(Entry->Label))];})
            .OnGetChildren_Lambda([](FEntry Entry,TArray<FEntry>& Children){Children=Entry->Children;})
            .OnExpansionChanged_Lambda([this](FEntry Entry,bool Expanded){if(Expanded&&Entry->Kind==TEXT("RegionGroup")){Model->Expand(*Entry);for(auto Tree:Trees)Tree->RequestTreeRefresh();}})
            .OnSelectionChanged(this,&SOdysseyFacePoseBrowser::Select)];
    Trees.Add(View);return Widget;
}
void SOdysseyFacePoseBrowser::Construct(const FArguments& Args,TSharedRef<FOdysseyFacePoseLibrary> Library,TFunction<double()> Playhead,FSimpleDelegate Changed)
{
    Loops=Args._Loops;Model=Library;Seconds=MoveTemp(Playhead);OnChanged=Changed;
    for(const TCHAR* Name:{TEXT("Blend"),TEXT("Add"),TEXT("Multiply")})BlendModes.Add(MakeShared<FString>(Name));
    auto Tabs=SNew(SHorizontalBox);
    const TCHAR* Labels[]={TEXT("Standard"),TEXT("Packs"),TEXT("Custom")};
    for(int32 I=0;I<3;++I)Tabs->AddSlot().FillWidth(1).Padding(2,0)[SNew(SCheckBox)
        .Style(FAppStyle::Get(),"ToggleButtonCheckbox")
        .IsChecked_Lambda([this,I]{return SelectedLibrary==I?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
        .OnCheckStateChanged_Lambda([this,I](ECheckBoxState){SelectedLibrary=I;})
        [SNew(STextBlock).Text(FText::FromString(Labels[I]))]];
    ChildSlot[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SSearchBox).HintText(FText::FromString(Loops?TEXT("Find loops / packs"):TEXT("Find poses / packs")))
                .OnTextCommitted_Lambda([this](const FText& Text,ETextCommit::Type){Filter=Text.ToString();Refresh();})]
            +SHorizontalBox::Slot().AutoWidth().Padding(4,0,0,0)[SNew(SButton).Text(FText::FromString(TEXT("Refresh"))).OnClicked_Lambda([this]{Refresh();return FReply::Handled();})]]
        +SVerticalBox::Slot().AutoHeight()[Tabs]
        +SVerticalBox::Slot().FillHeight(1)[SNew(SWidgetSwitcher).WidgetIndex_Lambda([this]{return SelectedLibrary;})
            +SWidgetSwitcher::Slot()[Tree(Loops?TEXT("METAHUMAN LOOPS"):TEXT("METAHUMAN POSES"),&Standard,TEXT("No installed facial assets indexed yet. Refresh after asset discovery."))]
            +SWidgetSwitcher::Slot()[Tree(TEXT("INSTALLED PACKS"),&Packs,TEXT("No pose packs mounted in this preview project."))]
            +SWidgetSwitcher::Slot()[Tree(Loops?TEXT("CUSTOM LOOPS"):TEXT("CUSTOM POSES"),&Custom,TEXT("Save a custom pose below, or find saved animations in Packs."))]]];
    Refresh();
    auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();
    Registry.OnFilesLoaded().AddSP(this,&SOdysseyFacePoseBrowser::Refresh);
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::EditingControls()
{
    auto Regional=SNew(SVerticalBox);
    for(const TCHAR* Name:{TEXT("Eyes"),TEXT("Eyebrows"),TEXT("Eyelids"),TEXT("Ears")})
    {
        const FString Region(Name);
        Regional->AddSlot().AutoHeight().Padding(0,2)[OdysseyDNAWorkbench::Field(Name,OdysseyDNAWorkbench::ActionRow(
            SNew(STextBlock).OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                .ToolTipText_Lambda([this,Region]{return FText::FromString(Model->Regions.FindChecked(Region).Name);})
                .Text_Lambda([this,Region]{
                    const auto& Layer=Model->Regions.FindChecked(Region);
                    return FText::FromString(Layer.Name.IsEmpty()?FString(TEXT("None")):Layer.Name);
                }),
            SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Clear")))
                .ToolTipText(FText::FromString(TEXT("Remove this regional loop.")))
                .IsEnabled_Lambda([this,Region]{return Model->Regions.FindChecked(Region).Duration>0;})
                .OnClicked_Lambda([this,Region]{Model->ClearRegion(Region);OnChanged.ExecuteIfBound();return FReply::Handled();})))];
    }
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight()[Regional]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true)
            .Visibility_Lambda([this]{return Model->Status.IsEmpty()?EVisibility::Collapsed:EVisibility::Visible;})
            .Text_Lambda([this]{return FText::FromString(Model->Status);})]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(TEXT("Head: ")+Model->HeadMotion.Status);})];
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::PlaybackControls(TAttribute<FText> FollowLabel)
{
    using namespace OdysseyDNAWorkbench;
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight()[Toggle(FollowLabel,TEXT("Keep the loop in step with playback and seeks."),
            TAttribute<bool>::CreateLambda([this]{return Model->FollowSpeech;}),
            FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Model->SetFollowSpeech(V==ECheckBoxState::Checked,Seconds());}))]
        +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Protect speech"),TEXT("Keep expressions from moving the mouth over speech."),
            TAttribute<bool>::CreateLambda([this]{return Model->ProtectSpeech;}),
            FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Model->ProtectSpeech=V==ECheckBoxState::Checked;OnChanged.ExecuteIfBound();}))];
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::MotionControls(FOnClicked ChooseLoop)
{
    using namespace OdysseyDNAWorkbench;
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Head & neck"),TEXT("Apply the selected head motion layer."),
            TAttribute<bool>::CreateLambda([this]{return Model->HeadEnabled;}),
            FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Model->HeadEnabled=V==ECheckBoxState::Checked;OnChanged.ExecuteIfBound();}))]
        +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Match loops automatically"),TEXT("Load matching head motion when choosing a loop."),
            TAttribute<bool>::CreateLambda([this]{return Model->AutoHeadMotion;}),
            FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Model->AutoHeadMotion=V==ECheckBoxState::Checked;}))]
        +SVerticalBox::Slot().AutoHeight().Padding(0,3)[Row(TEXT("Layer"),SNew(SButton)
            .ToolTipText(FText::FromString(TEXT("Choose a motion layer from Loops."))).OnClicked(ChooseLoop)
            [SNew(STextBlock).OverflowPolicy(ETextOverflowPolicy::Ellipsis).Text_Lambda([this]{return FText::FromString(
                Model->HeadMotion.Name.IsEmpty()?FString(TEXT("Choose loop...")):Model->HeadMotion.Name);})])]
        +SVerticalBox::Slot().AutoHeight()[Row(TEXT("Layer strength"),SNew(STextBlock).ColorAndOpacity(Accent)
            .Text_Lambda([this]{return FText::AsPercent(Model->HeadWeight); }))]
        +SVerticalBox::Slot().AutoHeight().Padding(0,2,0,6)[SNew(SSlider).SliderHandleColor(Accent)
            .IsEnabled_Lambda([this]{return Model->HeadEnabled;})
            .ToolTipText(FText::FromString(TEXT("Scale the head and neck layer.")))
            .Value_Lambda([this]{return Model->HeadWeight;})
            .OnValueChanged_Lambda([this](float Value){Model->HeadWeight=Value;OnChanged.ExecuteIfBound();})]
        +SVerticalBox::Slot().AutoHeight()[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).Padding(0,0,3,0)[SNew(SButton).HAlign(HAlign_Center)
                .ContentPadding(2).ToolTipText(FText::FromString(TEXT("Remove only the head motion layer.")))
                .OnClicked_Lambda([this]{Model->ClearHead();OnChanged.ExecuteIfBound();return FReply::Handled();})
                [SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth()[OdysseyDNAIcons::Content(TEXT("ResetHead"))]
                    +SHorizontalBox::Slot().AutoWidth().Padding(5,0).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(TEXT("Clear motion")))]]]
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SButton).HAlign(HAlign_Center)
                .ContentPadding(2).ToolTipText(FText::FromString(TEXT("Remove poses, loops and head motion.")))
                .OnClicked_Lambda([this]{Model->Clear();OnChanged.ExecuteIfBound();return FReply::Handled();})
                [SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth()[OdysseyDNAIcons::Content(TEXT("ClearLayers"))]
                    +SHorizontalBox::Slot().AutoWidth().Padding(5,0).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(TEXT("Clear layers")))]]]];
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::RegionalBlendingControls()
{
    auto Regional=SNew(SVerticalBox);
    for(const TCHAR* Name:{TEXT("Eyes"),TEXT("Eyebrows"),TEXT("Eyelids"),TEXT("Ears")})
    {
        const FString Region(Name);
        Regional->AddSlot().AutoHeight()[OdysseyDNAWorkbench::Adjust(Name,TEXT("Set the strength of this regional loop."),0,1,.05f,
            TAttribute<float>::CreateLambda([this,Region]{return Model->Regions.FindChecked(Region).Weight;}),
            FOnFloatValueChanged::CreateLambda([this,Region](float V){Model->Regions.FindChecked(Region).Weight=V;OnChanged.ExecuteIfBound();}))];
    }
    return Regional;
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::BlendingControls()
{
    auto Weight=[this](const TCHAR* Label,const TCHAR* Hint,float FOdysseyFacePoseLibrary::*Member){
        return OdysseyDNAWorkbench::Adjust(Label,Hint,0,1,.05f,
            TAttribute<float>::CreateLambda([this,Member]{return Model.Get()->*Member;}),
            FOnFloatValueChanged::CreateLambda([this,Member](float V){Model.Get()->*Member=V;OnChanged.ExecuteIfBound();}));
    };
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight()[Weight(TEXT("Pose"),TEXT("Scale the selected pose."),&FOdysseyFacePoseLibrary::PoseIntensity)]
        +SVerticalBox::Slot().AutoHeight()[Weight(TEXT("Head & neck"),TEXT("Scale the motion layer shown in Performance."),&FOdysseyFacePoseLibrary::HeadWeight)]
        +SVerticalBox::Slot().AutoHeight()[Weight(TEXT("Loop"),TEXT("Scale the loop or legacy expression."),&FOdysseyFacePoseLibrary::Intensity)]
        +SVerticalBox::Slot().AutoHeight().Padding(0,4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(TEXT("Expression blend"))) ]
            +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(110)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&BlendModes)
                .OnGenerateWidget_Lambda([](TSharedPtr<FString> Item)->TSharedRef<SWidget>{return SNew(STextBlock).Text(FText::FromString(*Item));})
                .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){if(Item){Model->BlendMode=static_cast<EOdysseyFaceBlendMode>(BlendModes.IndexOfByKey(Item));OnChanged.ExecuteIfBound();}})
                [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(*BlendModes[static_cast<int32>(Model->BlendMode)]);})]]]]
        +SVerticalBox::Slot().AutoHeight().Padding(0,2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]
            {return FText::FromString(Model->BlendMode==EOdysseyFaceBlendMode::Add?TEXT("Speech + expression x weight (clamped)"):
                Model->BlendMode==EOdysseyFaceBlendMode::Multiply?TEXT("Speech x (1 - weight + expression x weight)"):TEXT("Speech x (1 - weight) + expression x weight"));})]
        +SVerticalBox::Slot().AutoHeight()[Weight(TEXT("Protection"),TEXT("At 1, speech keeps full control of the mouth."),&FOdysseyFacePoseLibrary::SpeechProtection)]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).ColorAndOpacity(OdysseyDNAWorkbench::Muted).Text_Lambda([this]{return FText::FromString(Model->ProtectSpeech?TEXT("Speech protection on"):TEXT("Enable Protect speech in Performance."));})];
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::CurveControls()
{
    for(const TCHAR* Name:{TEXT("Original keys"),TEXT("Linear"),TEXT("Step"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier")})InterpolationModes.Add(MakeShared<FString>(Name));
    auto Handle=[this](const TCHAR* Label,float FOdysseySpeechBlend::*Member){return SNew(SHorizontalBox)
        +SHorizontalBox::Slot().VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<float>).MinValue(0).MaxValue(1).Delta(.05f)
            .Value_Lambda([this,Member]{return Model->KeyInterpolation.*Member;}).OnValueChanged_Lambda([this,Member](float V){if(FMath::IsFinite(V)){Model->KeyInterpolation.*Member=FMath::Clamp(V,0.f,1.f);OnChanged.ExecuteIfBound();}})]];};
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight()[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&InterpolationModes)
            .OnGenerateWidget_Lambda([](TSharedPtr<FString> V){return SNew(STextBlock).Text(FText::FromString(*V));})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> V,ESelectInfo::Type){if(V){Model->OriginalInterpolation=*V==TEXT("Original keys");if(!Model->OriginalInterpolation)Model->KeyInterpolation.Shape=*V;OnChanged.ExecuteIfBound();}})
            [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Model->OriginalInterpolation?TEXT("Original keys"):Model->KeyInterpolation.Shape);})]]
        +SVerticalBox::Slot().AutoHeight()[SNew(SVerticalBox).Visibility_Lambda([this]{return !Model->OriginalInterpolation&&Model->KeyInterpolation.Shape==TEXT("Bezier")?EVisibility::Visible:EVisibility::Collapsed;})
            +SVerticalBox::Slot().AutoHeight()[Handle(TEXT("Handle 1 time"),&FOdysseySpeechBlend::BezierX1)]
            +SVerticalBox::Slot().AutoHeight()[Handle(TEXT("Handle 1 value"),&FOdysseySpeechBlend::BezierY1)]
            +SVerticalBox::Slot().AutoHeight()[Handle(TEXT("Handle 2 time"),&FOdysseySpeechBlend::BezierX2)]
            +SVerticalBox::Slot().AutoHeight()[Handle(TEXT("Handle 2 value"),&FOdysseySpeechBlend::BezierY2)]]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Preview only. Choose Original keys to keep the saved tangents.")))];
}

TSharedRef<SWidget> SOdysseyFacePoseBrowser::SelectionControls()
{
    auto Box=SNew(SVerticalBox);
    Box->AddSlot().AutoHeight().Padding(2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Loops?Model->ActiveName:Model->PoseName);})];
    Box->AddSlot().AutoHeight().Padding(2)[SNew(SButton).Text(FText::FromString(Loops?TEXT("Reset to empty loop"):TEXT("Reset to empty pose"))).OnClicked_Lambda([this]{if(Loops)Model->ClearLoops();else Model->ClearPose();OnChanged.ExecuteIfBound();return FReply::Handled();})];
    if(!Loops){
        Box->AddSlot().AutoHeight().Padding(2)[SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Custom pose name"))).OnTextChanged_Lambda([this](const FText& T){CustomName=T.ToString();})];
        Box->AddSlot().AutoHeight().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Save current as custom pose"))).OnClicked_Lambda([this]{if(Model->SaveCurrent(CustomName,Model->LastEvaluated))Refresh();return FReply::Handled();})];
    }
    return Box;
}
