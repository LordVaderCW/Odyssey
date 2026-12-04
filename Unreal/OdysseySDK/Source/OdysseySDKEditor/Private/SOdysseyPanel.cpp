// Odyssey Unreal adapter: SOdysseyPanel.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "SOdysseyPanel.h"
#include "OdysseySettings.h"
#include "OdysseySubsystem.h"
#include "OdysseyTextureImporter.h"
#include "Engine/Engine.h"
#include "ISettingsModule.h"
#include "Modules/ModuleManager.h"
#include "Widgets/SBoxPanel.h"
#include "Styling/CoreStyle.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SMultiLineEditableTextBox.h"
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Text/STextBlock.h"

/** Builds the Slate editor controls for game selection, commands and texture import. */
void SOdysseyPanel::Construct(const FArguments& Arguments)
{
    ChildSlot
    [ SNew(SBorder).Padding(12)
      [ SNew(SVerticalBox)
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(STextBlock).Text(FText::FromString(TEXT("Odyssey SDK"))).Font(FCoreStyle::GetDefaultFontStyle("Bold", 18)) ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Browse game data, run SDK commands, and import textures. Commands share a session with Blueprints. Game files are read in place; exports create new files."))) ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,8,0)
          [ SNew(SCheckBox).IsEnabled_Lambda([this] { return !bBusy; })
            .IsChecked_Lambda([this] { return Game == EOdysseyGame::KotOR2 ? ECheckBoxState::Checked : ECheckBoxState::Unchecked; })
            .OnCheckStateChanged_Lambda([this](ECheckBoxState State) {
                Game = State == ECheckBoxState::Checked ? EOdysseyGame::KotOR2 : EOdysseyGame::KotOR;
                const auto* Settings = GetDefault<UOdysseySettings>();
                GameDirectory->SetText(FText::FromString(Game == EOdysseyGame::KotOR ? Settings->KotORDirectory.Path : Settings->KotOR2Directory.Path));
            }) [ SNew(STextBlock).Text(FText::FromString(TEXT("KotOR II (unchecked: KotOR)"))) ] ]
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,8,0)
          [ SAssignNew(GameDirectory, SEditableTextBox).HintText(FText::FromString(TEXT("Game installation directory")))
            .Text(FText::FromString(GetDefault<UOdysseySettings>()->KotORDirectory.Path)) ]
          + SHorizontalBox::Slot().AutoWidth()
          [ SNew(SButton).Text(FText::FromString(TEXT("Use game"))).IsEnabled_Lambda([this] { return !bBusy; }).OnClicked(this, &SOdysseyPanel::Configure) ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,8,0)
          [ SAssignNew(Command, SEditableTextBox).Text(FText::FromString(TEXT("help")))
            .HintText(FText::FromString(TEXT("Enter a terminal command")))
            .OnTextCommitted_Lambda([this](const FText& Text, ETextCommit::Type Commit) { if (Commit == ETextCommit::OnEnter && !bBusy) Run(Text.ToString()); }) ]
          + SHorizontalBox::Slot().AutoWidth()
          [ SNew(SButton).Text(FText::FromString(TEXT("Run"))).IsEnabled_Lambda([this] { return !bBusy; })
            .OnClicked_Lambda([this] { Run(Command->GetText().ToString()); return FReply::Handled(); }) ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().FillWidth(1).Padding(0,0,8,0)
          [ SAssignNew(TextureFile, SEditableTextBox).HintText(FText::FromString(TEXT("Texture file (.tpc, .tga, .png, .jpg)"))) ]
          + SHorizontalBox::Slot().AutoWidth()
          [ SNew(SButton).Text(FText::FromString(TEXT("Import texture"))).IsEnabled_Lambda([this] { return !bBusy; }).OnClicked(this, &SOdysseyPanel::ImportTexture) ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(SHorizontalBox)
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,8,0)
          [ SNew(SButton).Text(FText::FromString(TEXT("Settings"))).OnClicked(this, &SOdysseyPanel::ShowSettings) ]
          + SHorizontalBox::Slot().AutoWidth().Padding(0,0,8,0)
          [ SNew(SButton).Text(FText::FromString(TEXT("Disconnect / discard session"))).OnClicked(this, &SOdysseyPanel::Disconnect) ]
          + SHorizontalBox::Slot().AutoWidth()
          [ SNew(SButton).Text(FText::FromString(TEXT("Clear output"))).OnClicked_Lambda([this] {
                Transcript.Empty(); Output->SetText(FText::GetEmpty()); return FReply::Handled(); }) ] ]
        + SVerticalBox::Slot().AutoHeight().Padding(0,0,0,8)
        [ SNew(STextBlock).AutoWrapText(true).Text_Lambda([this] { return FText::FromString(Status); })
          .ColorAndOpacity_Lambda([this] { return FSlateColor(StatusColor); }) ]
        + SVerticalBox::Slot().FillHeight(1)
        [ SAssignNew(Output, SMultiLineEditableTextBox).IsReadOnly(true).AutoWrapText(false)
          .Font(FCoreStyle::GetDefaultFontStyle("Mono", 10)) ]
      ]
    ];
}

/** Appends human-readable text to the editor transcript. */
void SOdysseyPanel::Append(const FString& Text)
{
    Transcript += Text;
    if (Transcript.Len() > 200000) Transcript = TEXT("[Earlier output omitted]\n") + Transcript.Right(180000);
    Output->SetText(FText::FromString(Transcript));
}

/** Opens the Odyssey plugin section of Unreal Project Settings. */
FReply SOdysseyPanel::ShowSettings()
{
    FModuleManager::LoadModuleChecked<ISettingsModule>(TEXT("Settings")).ShowViewer(TEXT("Project"), TEXT("Plugins"), TEXT("OdysseySettings"));
    return FReply::Handled();
}

/** Disconnects the shared SDK session and discards unsaved host state. */
FReply SOdysseyPanel::Disconnect()
{
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->Disconnect();
    Status = TEXT("Disconnected. In-memory SDK state was discarded."); StatusColor = FLinearColor::Yellow;
    return FReply::Handled();
}

/** Submits the command text from the editor panel and marks the panel busy. */
void SOdysseyPanel::Run(const FString& Text)
{
    bBusy = true; Status = TEXT("Running command..."); StatusColor = FLinearColor(0.25f, 0.8f, 1.0f);
    /** Appends human-readable text to the editor transcript. */
    Append(TEXT("\nodyssey> ") + Text + TEXT("\n"));
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->ExecuteCommand(Text, FOdysseyResultCallback::CreateSP(this, &SOdysseyPanel::Receive));
}

/** Displays command results and restores the editor panel to its ready state. */
void SOdysseyPanel::Receive(const FOdysseyCommandResult& Result)
{
    bBusy = false;
    /** Appends human-readable text to the editor transcript. */
    Append(Result.Output + Result.Error + (Result.bTruncated ? TEXT("\n[Output truncated; use a smaller limit.]\n") : TEXT("")));
    Status = Result.bSuccess ? TEXT("Command completed.") : TEXT("Command failed. See the message below.");
    StatusColor = Result.bSuccess ? FLinearColor::Green : FLinearColor(1.0f, 0.3f, 0.25f);
}

/** Submits the selected game directory from the editor controls. */
FReply SOdysseyPanel::Configure()
{
    /** Submits the command text from the editor panel and marks the panel busy. */
    Run(UOdysseySubsystem::GameCommand(Game, GameDirectory->GetText().ToString()));
    return FReply::Handled();
}

/** Starts SDK texture conversion and import from the selected source file. */
FReply SOdysseyPanel::ImportTexture()
{
    bBusy = true; Status = TEXT("Decoding and importing texture...");
    const TWeakPtr<SOdysseyPanel> Weak = SharedThis(this);
    /** Converts through the SDK, then creates a new unsaved texture asset; reports completion on the game thread. */
    FOdysseyTextureImporter::Import(TextureFile->GetText().ToString(), FOdysseyTextureImported::CreateLambda(
        [Weak](UTexture2D* Texture, const FString& Message) {
            if (const auto Panel = Weak.Pin())
            {
                Panel->bBusy = false; Panel->Status = Message;
                Panel->StatusColor = Texture ? FLinearColor::Green : FLinearColor::Red;
                Panel->Append(TEXT("\n") + Message + TEXT("\n"));
            }
        }));
    return FReply::Handled();
}
