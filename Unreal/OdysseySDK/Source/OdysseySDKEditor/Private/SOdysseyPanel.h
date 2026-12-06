// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
#pragma once
#include "CoreMinimal.h"
#include "AssetRegistry/AssetData.h"
#include "Widgets/SCompoundWidget.h"
#include "Widgets/Views/SListView.h"
#include "OdysseyTypes.h"
class SEditableTextBox;
class SMultiLineEditableTextBox;
class SSearchBox;
/** Searchable game-asset workbench with a shared SDK command session. */
class SOdysseyPanel : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyPanel) {} SLATE_END_ARGS()
    /** Builds the connection controls, asset browser, import controls and transcript. */
    void Construct(const FArguments& Arguments);
    /** Removes the Content Browser path subscription when this panel closes. */
    virtual ~SOdysseyPanel() override;
private:
    FDelegateHandle BrowserPathHandle;
    FString DetectedKotor1, DetectedKotor2;
    /** Follows the folder selected in the Content Browser, converting virtual paths for import. */
    void BrowserPathChanged(const FString& Path);
    /** Asks the C# SDK to discover both installations without altering the current game session. */
    void DiscoverGames();
    /** Chooses a valid configured directory, otherwise the SDK-discovered installation. */
    void SelectGameDirectory();
    TSharedPtr<SEditableTextBox> Command, GameDirectory, Destination;
    TSharedPtr<SSearchBox> Search;
    TSharedPtr<SMultiLineEditableTextBox> Output;
    TSharedPtr<SListView<TSharedPtr<FString>>> List;
    TArray<TSharedPtr<FString>> Resources;
    TArray<FAssetData> LastImported;
    FString Selected, Kind = TEXT("model"), Transcript;
    FString Status = TEXT("Choose your game folder and connect to browse assets.");
    FLinearColor StatusColor = FLinearColor(0.3f,0.75f,1.0f);
    EOdysseyGame Game = EOdysseyGame::KotOR;
    int32 Offset = 0, Total = 0;
    bool bBusy = false, bConfigured = false;
    /** Appends bounded, readable activity text. */
    void Append(const FString& Text);
    /** Shows a concrete diagnostic in status and records the full message. */
    void Finish(bool bSuccess, const FString& Message);
    /** Submits a terminal command. */
    void Run(const FString& Text);
    /** Displays both output streams, including errors returned on stdout. */
    void Receive(const FOdysseyCommandResult& Result);
    /** Configures the game, then loads its catalogue. */
    FReply Configure();
    /** Opens the native game-folder picker. */
    FReply BrowseDirectory();
    /** Requests and validates one bounded catalogue page. */
    void Refresh();
    /** Selects a category and a name filter. */
    FReply Category(const FString& InKind, const FString& Filter);
    /** Creates a selectable resource row. */
    TSharedRef<ITableRow> Row(TSharedPtr<FString> Item, const TSharedRef<STableViewBase>& Owner);
    /** Imports the selected resource through the SDK. */
    FReply ImportSelected();
    /** Chooses an existing glTF or PNG export to import. */
    FReply ImportFile();
    /** Records created objects and focuses the Content Browser. */
    void Imported(const TArray<UObject*>& Assets, const FString& Message);
    /** Focuses the most recent imported objects. */
    FReply ShowAssets();
    /** Opens plugin settings. */
    FReply ShowSettings();
    /** Discards the SDK session and displayed catalogue. */
    FReply Disconnect();
};
