// Odyssey Unreal adapter: SOdysseyPanel.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "Widgets/SCompoundWidget.h"
#include "OdysseyTypes.h"

class SEditableTextBox;
class SMultiLineEditableTextBox;

class SOdysseyPanel : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyPanel) {} SLATE_END_ARGS()
    /** Builds the Slate editor controls for game selection, commands and texture import. */
    void Construct(const FArguments& Arguments);
private:
    TSharedPtr<SEditableTextBox> Command;
    TSharedPtr<SEditableTextBox> GameDirectory;
    TSharedPtr<SEditableTextBox> TextureFile;
    TSharedPtr<SMultiLineEditableTextBox> Output;
    FString Transcript;
    FString Status = TEXT("Ready. Run help or demo all to begin.");
    FLinearColor StatusColor = FLinearColor(0.25f, 0.8f, 1.0f);
    EOdysseyGame Game = EOdysseyGame::KotOR;
    bool bBusy = false;
    /** Submits the command text from the editor panel and marks the panel busy. */
    void Run(const FString& Text);
    /** Displays command results and restores the editor panel to its ready state. */
    void Receive(const FOdysseyCommandResult& Result);
    /** Appends human-readable text to the editor transcript. */
    void Append(const FString& Text);
    /** Submits the selected game directory from the editor controls. */
    FReply Configure();
    /** Starts SDK texture conversion and import from the selected source file. */
    FReply ImportTexture();
    /** Opens the Odyssey plugin section of Unreal Project Settings. */
    FReply ShowSettings();
    /** Disconnects the shared SDK session and discards unsaved host state. */
    FReply Disconnect();
};
