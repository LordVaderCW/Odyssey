// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
#include "SOdysseyPanel.h"
#include "OdysseyDNAIcons.h"
#include "OdysseySettings.h"
#include "OdysseySubsystem.h"
#include "OdysseyAssetImporter.h"
#include "ContentBrowserModule.h"
#include "IContentBrowserSingleton.h"
#include "ContentBrowserItemPath.h"
#include "HAL/FileManager.h"
#include "DesktopPlatformModule.h"
#include "IDesktopPlatform.h"
#include "Engine/Engine.h"
#include "Framework/Application/SlateApplication.h"
#include "ISettingsModule.h"
#include "Serialization/JsonReader.h"
#include "Serialization/JsonSerializer.h"
#include "Styling/AppStyle.h"
#include "Widgets/SBoxPanel.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SMultiLineEditableTextBox.h"
#include "Widgets/Input/SSearchBox.h"
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Layout/SSplitter.h"
#include "Widgets/Text/STextBlock.h"

/** Builds a dockable resource workbench with visible errors and a resizable activity area. */
void SOdysseyPanel::Construct(const FArguments& Arguments)
{
    const auto Label=[](const TCHAR* Text){return SNew(STextBlock).Text(FText::FromString(Text)).Font(FAppStyle::GetFontStyle("BoldFont"));};
    const auto Button=[this](const TCHAR* Text,TFunction<FReply()> Action){return SNew(SButton).Text(FText::FromString(Text)).IsEnabled_Lambda([this]{return !bBusy;}).OnClicked_Lambda(MoveTemp(Action));};
    ChildSlot
    [ SNew(SBorder).Padding(12).BorderImage(FAppStyle::GetBrush("ToolPanel.GroupBorder"))
      [ SNew(SVerticalBox)
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,12,0)[OdysseyDNAIcons::SdkLogo()]
          + SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(TEXT("Asset Browser"))).Font(FCoreStyle::GetDefaultFontStyle("Bold",18))]
          + SHorizontalBox::Slot().AutoWidth()[Button(TEXT("Settings"),[this]{return ShowSettings();})] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SExpandableArea).InitiallyCollapsed(false).HeaderContent()[Label(TEXT("1  Game connection"))]
          .BodyContent()[SNew(SVerticalBox)
            + SVerticalBox::Slot().AutoHeight().Padding(0,6)
            [ SNew(SHorizontalBox)
              + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[Button(TEXT("KotOR I"),[this]{Game=EOdysseyGame::KotOR;SelectGameDirectory();return Disconnect();})]
              + SHorizontalBox::Slot().FillWidth(1)[Button(TEXT("KotOR II"),[this]{Game=EOdysseyGame::KotOR2;SelectGameDirectory();return Disconnect();})]
              + SHorizontalBox::Slot().AutoWidth().Padding(8,0)[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Game==EOdysseyGame::KotOR?TEXT("Selected: I"):TEXT("Selected: II"));})] ]
            + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)
            [ SNew(SHorizontalBox)
              + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[SAssignNew(GameDirectory,SEditableTextBox).HintText(FText::FromString(TEXT("Folder containing chitin.key"))).Text(FText::FromString(GetDefault<UOdysseySettings>()->KotORDirectory.Path)).IsEnabled_Lambda([this]{return !bBusy;})]
              + SHorizontalBox::Slot().AutoWidth()[Button(TEXT("Browse..."),[this]{return BrowseDirectory();})] ]
            + SVerticalBox::Slot().AutoHeight()
            [ SNew(SHorizontalBox)
              + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[Button(TEXT("Connect and browse"),[this]{return Configure();})]
              + SHorizontalBox::Slot().AutoWidth()[Button(TEXT("Disconnect"),[this]{return Disconnect();})] ] ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[Label(TEXT("2  Find assets"))]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[Button(TEXT("Models"),[this]{return Category(TEXT("model"),TEXT(""));})]
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[Button(TEXT("Props"),[this]{return Category(TEXT("model"),TEXT("plc_"));})]
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[Button(TEXT("Creatures"),[this]{return Category(TEXT("model"),TEXT("c_"));})]
          + SHorizontalBox::Slot().FillWidth(1)[Button(TEXT("Textures"),[this]{return Category(TEXT("texture"),TEXT(""));})] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)
          [ SAssignNew(Search,SSearchBox).HintText(FText::FromString(TEXT("Name: crate, droid, gizka..."))).IsEnabled_Lambda([this]{return !bBusy;})
            .OnTextCommitted_Lambda([this](const FText&,ETextCommit::Type Commit){if(Commit==ETextCommit::OnEnter&&!bBusy){Offset=0;Refresh();}}) ]
          + SHorizontalBox::Slot().AutoWidth()[Button(TEXT("Search"),[this]{Offset=0;Refresh();return FReply::Handled();})] ]
        + SVerticalBox::Slot().FillHeight(1)
        [ SNew(SSplitter).Orientation(Orient_Vertical)
          + SSplitter::Slot().Value(0.65f)
          [ SNew(SBorder).Padding(4)
            [ SAssignNew(List,SListView<TSharedPtr<FString>>).ListItemsSource(&Resources).SelectionMode(ESelectionMode::Single)
              .OnGenerateRow(this,&SOdysseyPanel::Row).IsEnabled_Lambda([this]{return !bBusy;})
              .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){Selected=Item.IsValid()?*Item:TEXT("");}) ] ]
          + SSplitter::Slot().Value(0.35f)
          [ SNew(SVerticalBox)
            + SVerticalBox::Slot().AutoHeight().Padding(0,4)[Label(TEXT("Activity and import report"))]
            + SVerticalBox::Slot().FillHeight(1)[SAssignNew(Output,SMultiLineEditableTextBox).IsReadOnly(true).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Transcript);}).Font(FCoreStyle::GetDefaultFontStyle("Mono",10))] ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,6)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(FString::Printf(TEXT("%s | %d-%d of %d"),Kind==TEXT("model")?TEXT("Models"):TEXT("Textures"),Total?Offset+1:0,FMath::Min(Offset+Resources.Num(),Total),Total));})]
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,4,0)[SNew(SButton).Text(FText::FromString(TEXT("Previous"))).IsEnabled_Lambda([this]{return !bBusy&&bConfigured&&Offset>0;}).OnClicked_Lambda([this]{Offset=FMath::Max(0,Offset-100);Refresh();return FReply::Handled();})]
          + SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Next"))).IsEnabled_Lambda([this]{return !bBusy&&bConfigured&&Offset+100<Total;}).OnClicked_Lambda([this]{Offset+=100;Refresh();return FReply::Handled();})] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[Label(TEXT("3  Import into the selected content folder"))]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Selected.IsEmpty()?TEXT("Select a resource above."):TEXT("Selected: ")+Selected);})]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[SAssignNew(Destination,SEditableTextBox).HintText(FText::FromString(TEXT("Select a folder in the Content Browser"))).ToolTipText(FText::FromString(TEXT("Follows Content Browser folder selection. You can also enter a mounted content path here."))).IsEnabled_Lambda([this]{return !bBusy;})]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,4,0)[SNew(SButton).Text(FText::FromString(TEXT("Import selected"))).IsEnabled_Lambda([this]{return bConfigured&&!bBusy&&!Selected.IsEmpty();}).OnClicked(this,&SOdysseyPanel::ImportSelected)]
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,4,0)[Button(TEXT("Import file..."),[this]{return ImportFile();})]
          + SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Show assets"))).IsEnabled_Lambda([this]{return !LastImported.IsEmpty();}).OnClicked(this,&SOdysseyPanel::ShowAssets)] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[SNew(STextBlock).AutoWrapText(true).ColorAndOpacity(FLinearColor(0.7f,0.7f,0.7f)).Text(FText::FromString(TEXT("Textured static models in their stored rest pose. No skeletons, animation or TXI effects. New assets remain unsaved for review.")))]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,6)[SNew(SBorder).Padding(6)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Status);}).ColorAndOpacity_Lambda([this]{return FSlateColor(StatusColor);})]]
        + SVerticalBox::Slot().AutoHeight()
        [ SNew(SExpandableArea).InitiallyCollapsed(true).HeaderContent()[Label(TEXT("Advanced SDK terminal"))]
          .BodyContent()[SNew(SHorizontalBox)
            + SHorizontalBox::Slot().FillWidth(1).Padding(0,6,4,0)[SAssignNew(Command,SEditableTextBox).HintText(FText::FromString(TEXT("help, resource list, sdk..."))).IsEnabled_Lambda([this]{return !bBusy;}).OnTextCommitted_Lambda([this](const FText& Text,ETextCommit::Type Commit){if(Commit==ETextCommit::OnEnter&&!bBusy)Run(Text.ToString());})]
            + SHorizontalBox::Slot().AutoWidth().Padding(0,6,4,0)[Button(TEXT("Run"),[this]{Run(Command->GetText().ToString());return FReply::Handled();})]
            + SHorizontalBox::Slot().AutoWidth().Padding(0,6,0,0)[Button(TEXT("Clear log"),[this]{Transcript.Empty();return FReply::Handled();})] ] ]
      ] ];
    Append(TEXT("Connect to a game to browse models and textures. Source game files are read only.\n"));
    auto& Browser = FModuleManager::LoadModuleChecked<FContentBrowserModule>(TEXT("ContentBrowser"));
    BrowserPathHandle = Browser.GetOnAssetPathChanged().AddSP(this, &SOdysseyPanel::BrowserPathChanged);
    BrowserPathChanged(Browser.Get().GetCurrentPath().GetVirtualPathString());
    DiscoverGames();
}
/** Unsubscribes without loading a module during editor shutdown. */
SOdysseyPanel::~SOdysseyPanel()
{
    if (auto* Browser = FModuleManager::GetModulePtr<FContentBrowserModule>(TEXT("ContentBrowser")))
        Browser->GetOnAssetPathChanged().Remove(BrowserPathHandle);
}
/** Keeps non-content selections visible so an old destination cannot silently receive an import. */
void SOdysseyPanel::BrowserPathChanged(const FString& Path)
{
    FString PackagePath;
    Destination->SetText(FText::FromString(FOdysseyAssetImporter::ResolveDestination(Path, PackagePath) ? PackagePath : Path));
}
/** Prefers a usable explicit setting; otherwise uses the SDK's registry/Steam/common-folder discovery. */
void SOdysseyPanel::SelectGameDirectory()
{
    const auto* Settings = GetDefault<UOdysseySettings>();
    const FString Configured = Game == EOdysseyGame::KotOR ? Settings->KotORDirectory.Path : Settings->KotOR2Directory.Path;
    const FString Detected = Game == EOdysseyGame::KotOR ? DetectedKotor1 : DetectedKotor2;
    GameDirectory->SetText(FText::FromString(IFileManager::Get().FileExists(*(Configured / TEXT("chitin.key"))) ? Configured : Detected));
}
/** Populates both game choices asynchronously, leaving manual browsing available if discovery finds nothing. */
void SOdysseyPanel::DiscoverGames()
{
    bBusy = true; Status = TEXT("Finding installed KotOR games...");
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->ExecuteCommand(TEXT("unreal games-json"), FOdysseyResultCallback::CreateSPLambda(this, [this](const FOdysseyCommandResult& Result) {
        if (!Result.bSuccess) { Receive(Result); return; }
        TSharedPtr<FJsonObject> Data; double Schema = 0;
        if (Result.bTruncated || !FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Result.Output), Data) || !Data.IsValid() ||
            !Data->TryGetNumberField(TEXT("schema"), Schema) || Schema != 1 ||
            !Data->TryGetStringField(TEXT("kotor1"), DetectedKotor1) || !Data->TryGetStringField(TEXT("kotor2"), DetectedKotor2))
        { Finish(false, TEXT("Could not read detected installations. Update the bundled terminal or browse to your game folder.")); return; }
        SelectGameDirectory();
        if (GameDirectory->GetText().IsEmpty() && !DetectedKotor2.IsEmpty()) { Game = EOdysseyGame::KotOR2; SelectGameDirectory(); }
        Finish(true, GameDirectory->GetText().IsEmpty() ? TEXT("No game installation found. Browse to the folder containing chitin.key.") : TEXT("Game installation found. Choose Connect and browse to load its assets."));
    }));
}
/** Appends a bounded transcript. */
void SOdysseyPanel::Append(const FString& Text)
{Transcript+=Text;if(Transcript.Len()>200000)Transcript=TEXT("[Earlier output omitted]\n")+Transcript.Right(180000);}
/** Shows a concrete diagnostic in status and preserves all details in the activity log. */
void SOdysseyPanel::Finish(bool bSuccess,const FString& Message)
{
    bBusy=false;FString Display=Message.TrimStartAndEnd();
    if(Display.IsEmpty())Display=bSuccess?TEXT("Completed."):TEXT("Operation failed without a diagnostic. Check Unreal's Output Log.");
    Append(TEXT("\n")+Display+TEXT("\n"));FString First,Rest;
    Status=Display.Split(TEXT("\n"),&First,&Rest)?First:Display;Status=Status.Left(500);
    StatusColor=bSuccess?FLinearColor(0.35f,0.85f,0.5f):FLinearColor(1.0f,0.4f,0.3f);
}
/** Executes an advanced command in the shared SDK session. */
void SOdysseyPanel::Run(const FString& Text)
{bBusy=true;Status=TEXT("Running SDK command...");Append(TEXT("\nodyssey> ")+Text+TEXT("\n"));GEngine->GetEngineSubsystem<UOdysseySubsystem>()->ExecuteCommand(Text,FOdysseyResultCallback::CreateSP(this,&SOdysseyPanel::Receive));}
/** Displays both streams and never substitutes a generic error for an available diagnostic. */
void SOdysseyPanel::Receive(const FOdysseyCommandResult& Result)
{Finish(Result.bSuccess,Result.Error+Result.Output+(Result.bTruncated?TEXT("\nOutput truncated. Use a smaller query."):TEXT("")));}
/** Configures the selected game before fetching its resources. */
FReply SOdysseyPanel::Configure()
{
    bBusy=true;bConfigured=false;Status=TEXT("Opening the game catalogue...");
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->ExecuteCommand(UOdysseySubsystem::GameCommand(Game,GameDirectory->GetText().ToString()),FOdysseyResultCallback::CreateSPLambda(this,[this](const FOdysseyCommandResult& Result){Receive(Result);bConfigured=Result.bSuccess;if(bConfigured){Offset=0;Refresh();}}));
    return FReply::Handled();
}
/** Opens the native game-folder picker. */
FReply SOdysseyPanel::BrowseDirectory()
{
    FString Directory;
    if(auto* Desktop=FDesktopPlatformModule::Get())if(Desktop->OpenDirectoryDialog(FSlateApplication::Get().FindBestParentWindowHandleForDialogs(AsShared()),TEXT("Select the KotOR installation folder"),GameDirectory->GetText().ToString(),Directory))GameDirectory->SetText(FText::FromString(Directory));
    return FReply::Handled();
}
/** Changes category and resets pagination. Props/creatures are naming-convention filters. */
FReply SOdysseyPanel::Category(const FString& InKind,const FString& Filter)
{Kind=InKind;Search->SetText(FText::FromString(Filter));Offset=0;Refresh();return FReply::Handled();}
/** Parses a bounded, versioned JSON catalogue page. */
void SOdysseyPanel::Refresh()
{
    if(!bConfigured){Finish(false,TEXT("Connect to a game installation first."));return;}if(bBusy)return;
    bBusy=true;Status=TEXT("Searching game resources...");Selected.Empty();Resources.Empty();List->RequestListRefresh();
    FString Query=TEXT("unreal catalog-json ")+Kind+TEXT(" ")+UOdysseySubsystem::QuoteArgument(Search->GetText().ToString())+FString::Printf(TEXT(" %d"),Offset);
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->ExecuteCommand(Query,FOdysseyResultCallback::CreateSPLambda(this,[this](const FOdysseyCommandResult& Result){
        if(!Result.bSuccess){Receive(Result);return;}
        TSharedPtr<FJsonObject> Data;const TArray<TSharedPtr<FJsonValue>>* Items=nullptr;double Count=0,Schema=0;
        if(Result.bTruncated||!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Result.Output),Data)||!Data.IsValid()||!Data->TryGetNumberField(TEXT("schema"),Schema)||Schema!=1||!Data->TryGetNumberField(TEXT("total"),Count)||Count<0||Count>MAX_int32||!Data->TryGetArrayField(TEXT("items"),Items)||Items->Num()>100)
        {Finish(false,TEXT("Invalid asset catalogue. Update the bundled terminal to match this plugin."));return;}
        for(const auto& Value:*Items){FString Name;if(!Value->TryGetString(Name)){Finish(false,TEXT("Invalid resource name in catalogue."));return;}Resources.Add(MakeShared<FString>(Name));}
        Total=static_cast<int32>(Count);bBusy=false;List->RequestListRefresh();Status=Total?TEXT("Select an asset to import. Search or use the page controls for more."):TEXT("No matches. Try a shorter name.");StatusColor=FLinearColor(0.3f,0.75f,1.0f);
    }));
}
/** Builds a selectable resource row with its import type. */
TSharedRef<ITableRow> SOdysseyPanel::Row(TSharedPtr<FString> Item,const TSharedRef<STableViewBase>& Owner)
{return SNew(STableRow<TSharedPtr<FString>>,Owner).Padding(6)[SNew(SHorizontalBox)+SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(*Item))]+SHorizontalBox::Slot().AutoWidth()[SNew(STextBlock).ColorAndOpacity(FLinearColor(0.6f,0.7f,0.8f)).Text(FText::FromString(Kind==TEXT("model")?TEXT("Static model"):TEXT("Texture")))]];}
/** Converts and imports the selected game resource. */
FReply SOdysseyPanel::ImportSelected()
{bBusy=true;Status=TEXT("Exporting through Odyssey and importing into Unreal...");FOdysseyAssetImporter::ImportResource(Selected,Kind,Destination->GetText().ToString(),FOdysseyAssetsImported::CreateSP(this,&SOdysseyPanel::Imported));return FReply::Handled();}
/** Imports an existing SDK-prepared glTF or PNG. */
FReply SOdysseyPanel::ImportFile()
{
    TArray<FString> Files;
    if(auto* Desktop=FDesktopPlatformModule::Get())if(Desktop->OpenFileDialog(FSlateApplication::Get().FindBestParentWindowHandleForDialogs(AsShared()),TEXT("Import model or texture"),TEXT(""),TEXT(""),TEXT("Models and textures|*.gltf;*.png;*.tpc;*.tga;*.jpg;*.jpeg"),0,Files)&&!Files.IsEmpty())
    {bBusy=true;Status=TEXT("Importing local asset...");FOdysseyAssetImporter::ImportLocalFile(Files[0],Destination->GetText().ToString(),FOdysseyAssetsImported::CreateSP(this,&SOdysseyPanel::Imported));}
    return FReply::Handled();
}
/** Records created objects and selects them in the Content Browser. */
void SOdysseyPanel::Imported(const TArray<UObject*>& Assets,const FString& Message)
{LastImported.Empty();for(UObject* Asset:Assets)if(Asset)LastImported.Add(FAssetData(Asset));Finish(!LastImported.IsEmpty(),Message);if(!LastImported.IsEmpty())ShowAssets();}
/** Focuses the latest imported assets. */
FReply SOdysseyPanel::ShowAssets()
{FModuleManager::LoadModuleChecked<FContentBrowserModule>(TEXT("ContentBrowser")).Get().SyncBrowserToAssets(LastImported);return FReply::Handled();}
/** Opens Odyssey project settings. */
FReply SOdysseyPanel::ShowSettings()
{FModuleManager::LoadModuleChecked<ISettingsModule>(TEXT("Settings")).ShowViewer(TEXT("Project"),TEXT("Plugins"),TEXT("OdysseySettings"));return FReply::Handled();}
/** Discards host state and removes stale resource entries. */
FReply SOdysseyPanel::Disconnect()
{GEngine->GetEngineSubsystem<UOdysseySubsystem>()->Disconnect();bConfigured=false;Selected.Empty();Resources.Empty();Total=0;Offset=0;if(List)List->RequestListRefresh();Finish(true,TEXT("Disconnected. Connect to a game to browse assets."));return FReply::Handled();}
