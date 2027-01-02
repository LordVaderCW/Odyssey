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
    TestTrue(TEXT("Performance opens by default"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestTrue(TEXT("Combined viewport tab opens by default"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Viewports));
    for(int32 I:{SOdysseyToolboxWorkspace::Takes,SOdysseyToolboxWorkspace::GraphManager,SOdysseyToolboxWorkspace::Tools})
        TestTrue(TEXT("Task tabs open by default"),Workspace->IsOpen(I));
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
    Workspace->Close(SOdysseyToolboxWorkspace::Viewports);
    TestFalse(TEXT("The paired viewports close as one tab"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Viewports));
    TestTrue(TEXT("Closing viewports leaves animation available"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    auto Reopened=Workspace->Open(SOdysseyToolboxWorkspace::Viewports);
    TestTrue(TEXT("Reopened viewport tab retains its combined character content"),Reopened->GetContent()->GetChildren()->GetChildAt(0)==Replacement[SOdysseyToolboxWorkspace::Viewports]);
    Workspace->ResetLayout();
    TestTrue(TEXT("Reset restores the combined viewport tab"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Viewports));
    TestTrue(TEXT("Reset restores Performance"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestFalse(TEXT("Reset closes other tools without losing content"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    Workspace.Reset();

    const FString LayoutFile=FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir()/
        (TEXT("OdysseyToolboxTest-")+FGuid::NewGuid().ToString()+TEXT(".ini")));
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Bodies,LayoutFile);
    Workspace->Open(SOdysseyToolboxWorkspace::Character);
    Workspace->Open(SOdysseyToolboxWorkspace::GraphManager);
    Workspace->Close(SOdysseyToolboxWorkspace::Animation);
    Workspace->Close(SOdysseyToolboxWorkspace::Viewports);
    Workspace.Reset();
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Replacement,LayoutFile);
    TestTrue(TEXT("Saved layout restores the open character toolbox"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    TestTrue(TEXT("Saved layout restores the graph manager"),Workspace->IsOpen(SOdysseyToolboxWorkspace::GraphManager));
    Workspace->SwitchLayout();
    TestTrue(TEXT("Classic docking is independent"),Workspace->IsClassic()&&!Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    Workspace->SwitchLayout();
    TestTrue(TEXT("Switching back restores custom tabs"),!Workspace->IsClassic()&&Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    Workspace->Close(SOdysseyToolboxWorkspace::GraphManager);
    TestFalse(TEXT("Graph manager closes independently"),Workspace->IsOpen(SOdysseyToolboxWorkspace::GraphManager));
    TestTrue(TEXT("Closing graph manager preserves character toolbox"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Character));
    TestTrue(TEXT("Graph manager reopens with current character controls"),Workspace->Open(SOdysseyToolboxWorkspace::GraphManager)->GetContent()->GetChildren()->GetChildAt(0)==Replacement[SOdysseyToolboxWorkspace::GraphManager]);
    TestFalse(TEXT("Saved layout retains a closed animation toolbox"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Animation));
    TestFalse(TEXT("Saved layout retains the closed combined viewport tab"),Workspace->IsOpen(SOdysseyToolboxWorkspace::Viewports));
    for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)Workspace->Close(I);
    Workspace.Reset();
    Workspace=SNew(SOdysseyToolboxWorkspace,Owner,Replacement,LayoutFile);
    TestTrue(TEXT("A workspace with every tab closed can reopen its paired viewports"),Workspace->Open(SOdysseyToolboxWorkspace::Viewports).IsValid());
    Workspace.Reset();
    GConfig->UnloadFile(LayoutFile);
    IFileManager::Get().Delete(*LayoutFile);
    return true;
}
