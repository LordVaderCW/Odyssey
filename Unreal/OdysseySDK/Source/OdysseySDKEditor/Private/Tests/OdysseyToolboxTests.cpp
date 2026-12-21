// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "Misc/Paths.h"
#include "Misc/Guid.h"
#include "Misc/ConfigCacheIni.h"
#include "HAL/FileManager.h"
#include "../SOdysseyToolboxWorkspace.h"
#include "Widgets/Docking/SDockTab.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Text/STextBlock.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyToolboxTest,"Odyssey.DNA.DockableToolboxes",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyToolboxTest::RunTest(const FString&)
{
    auto Owner=SNew(SDockTab).TabRole(ETabRole::NomadTab);
    TArray<TSharedRef<SWidget>> Bodies,Replacement;
    for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)
    {
        Bodies.Add(SNew(STextBlock).Text(FText::FromString(FString::FromInt(I))));
        Replacement.Add(SNew(STextBlock).Text(FText::FromString(TEXT("New character"))));
    }
    TSharedPtr<SOdysseyToolboxWorkspace> Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Bodies,FString());
    TestTrue(TEXT("Animation Suite opens by default"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestTrue(TEXT("Shaded viewport opens by default"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Shaded));
    TestTrue(TEXT("Inspection viewport opens by default"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Inspection));
    TArray<TSharedPtr<SDockTab>> Tabs;
    for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)
    {
        auto Tab=Workspace->Open(I);Tabs.Add(Tab);
        if(!TestTrue(TEXT("Each toolbox opens as a native tab"),Tab.IsValid()))return false;
        TestEqual(TEXT("Each tab has its own title"),Tab->GetTabLabel().ToString(),FString(SOdysseyToolboxWorkspace::Label(I)));
        TestTrue(TEXT("Repeated opening reuses the existing tab"),Workspace->Open(I)==Tab);
        for(int32 J=0;J<I;++J)TestTrue(TEXT("Toolbox tabs are independent"),Tab!=Tabs[J]);
    }
    Workspace->SetBodies(Replacement);
    for(int32 I=0;I<Tabs.Num();++I)
    {
        TestTrue(TEXT("Character reload retains each native tab"),Workspace->Open(I)==Tabs[I]);
        TestTrue(TEXT("Existing tab receives new character controls"),Tabs[I]->GetContent()->GetChildren()->GetChildAt(0)==Replacement[I]);
    }
    Workspace->Close(SOdysseyToolboxWorkspace::Lighting);
    TestFalse(TEXT("Lighting toolbox can close independently"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Lighting));
    TestTrue(TEXT("Closing lighting leaves animation available"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestTrue(TEXT("Closed toolbox reopens"),Workspace->Open(SOdysseyToolboxWorkspace::Lighting).IsValid());
    Workspace->Close(SOdysseyToolboxWorkspace::Shaded);
    TestFalse(TEXT("Shaded viewport can close independently"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Shaded));
    TestTrue(TEXT("Inspection remains open when shaded closes"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Inspection));
    auto Reopened=Workspace->Open(SOdysseyToolboxWorkspace::Shaded);
    TestTrue(TEXT("Reopened viewport retains its character content"),Reopened->GetContent()->GetChildren()->GetChildAt(0)==Replacement[SOdysseyToolboxWorkspace::Shaded]);
    Workspace->ResetLayout();
    TestTrue(TEXT("Reset restores both viewports"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Shaded)&&Workspace->IsOpen(SOdysseyToolboxWorkspace::Inspection));
    TestTrue(TEXT("Reset restores Animation Suite"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestFalse(TEXT("Reset closes other tools without losing content"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    Workspace.Reset();

    const FString LayoutFile=FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir()/
        (TEXT("OdysseyToolboxTest-")+FGuid::NewGuid().ToString()+TEXT(".ini")));
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Bodies,LayoutFile);
    Workspace->Open(SOdysseyToolboxWorkspace::Character);
    Workspace->Close(SOdysseyToolboxWorkspace::Animation);
    Workspace->Close(SOdysseyToolboxWorkspace::Inspection);
    Workspace.Reset();
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Replacement,LayoutFile);
    TestTrue(TEXT("Saved layout restores the open character toolbox"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    TestFalse(TEXT("Saved layout retains a closed animation toolbox"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestFalse(TEXT("Saved layout retains a closed inspection viewport"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Inspection));
    TestTrue(TEXT("Saved layout retains the shaded viewport"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Shaded));
    for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)Workspace->Close(I);
    Workspace.Reset();
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Replacement,LayoutFile);
    TestTrue(TEXT("A workspace with every tab closed can reopen a viewport"),Workspace->Open(SOdysseyToolboxWorkspace::Shaded).IsValid());
    Workspace.Reset();
    GConfig->UnloadFile(LayoutFile);
    IFileManager::Get().Delete(*LayoutFile);
    return true;
}
