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
    void Run(const FString& Text);
    void Receive(const FOdysseyCommandResult& Result);
    void Append(const FString& Text);
    FReply Configure();
    FReply ImportTexture();
    FReply ShowSettings();
    FReply Disconnect();
};
