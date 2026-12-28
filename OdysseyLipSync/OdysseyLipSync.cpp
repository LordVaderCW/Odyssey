#include "Forms/MainForm.h"
#include "Version.h"
#include "UI/OdysseyScrollbars.h"
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using namespace System;
using namespace System::Windows::Forms;
[assembly: System::Reflection::AssemblyTitleAttribute("Odyssey LipSync")];
[assembly: System::Reflection::AssemblyProductAttribute("Odyssey LipSync")];
[assembly: System::Reflection::AssemblyVersionAttribute(ODYSSEY_LIPSYNC_VERSION_TEXT)];
[assembly: System::Reflection::AssemblyFileVersionAttribute(ODYSSEY_LIPSYNC_VERSION_TEXT)];
[assembly: System::Reflection::AssemblyInformationalVersionAttribute(ODYSSEY_LIPSYNC_VERSION_TEXT)];
ref class VerificationFailureLog abstract sealed
{
public:
    static String^ Path;
    static void Unhandled(Object^,UnhandledExceptionEventArgs^ e)
    {
        try { if(Path!=nullptr)System::IO::File::WriteAllText(Path,e->ExceptionObject->ToString()); }
        catch(Exception^) { }
    }
};

/// <summary>STA entry point for the C++/CLI desktop host.</summary>
[STAThreadAttribute]
int main(array<String^>^ arguments)
{
    // Verification must fail with a stack trace, never wait in an interactive error dialog.
    if (arguments->Length > 0 && (arguments[0]->StartsWith("--verify-") || arguments[0] == "--run-regressions"))
    {
        Application::SetUnhandledExceptionMode(UnhandledExceptionMode::ThrowException);
        Control::CheckForIllegalCrossThreadCalls=true;
        if(arguments->Length>1)
            VerificationFailureLog::Path=(arguments[0]->StartsWith("--verify-production")||arguments[0]=="--verify-unreal")?System::IO::Path::Combine(arguments[1],"failure.txt"):arguments[1];
        AppDomain::CurrentDomain->UnhandledException+=gcnew UnhandledExceptionEventHandler(&VerificationFailureLog::Unhandled);
    }
    Application::EnableVisualStyles();
    Application::SetCompatibleTextRenderingDefault(false);
    OdysseyLipSync::UI::OdysseyScrollbarArtwork::Install();
    if(arguments->Length==0||(!arguments[0]->StartsWith("--verify-")&&arguments[0]!="--run-regressions"))
    {
        OdysseyLipSync::UI::OdysseyThemeManager::LoadSettings();
        OdysseyLipSync::UI::OdysseyControlSettings::Load();
    }
    // Projects can begin loading before Application.Run installs its message-loop context.
    // BackgroundWorker completions must already target this STA, not the thread pool.
    System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
    Type^ sdkType = Odyssey::Classes::Systems::SoundSystem::Playback::WindowsAudioPlaybackBackend::typeid;
    if (arguments->Length > 0 && arguments[0] == "--interop-test")
    {
        auto backend = gcnew Odyssey::Classes::Systems::SoundSystem::Playback::WindowsAudioPlaybackBackend();
        backend->Initialize();
        bool initialized = backend->IsInitialized;
        delete backend;
        return initialized && sdkType->Assembly->GetName()->Name == "Odyssey" ? 0 : 1;
    }
    try
    {
        if (arguments->Length == 4 && arguments[0] == "--match-transcript")
        {
            auto project = Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::Load(arguments[2]);
            auto words = Odyssey::Classes::Systems::Dialogue::Alignment::WordRecognitionResult::FromJson(System::IO::File::ReadAllText(arguments[3]));
            auto report = Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatcher::Match(project->Lines, words, System::Threading::CancellationToken::None);
            System::IO::File::WriteAllText(arguments[1], report->ToJson()); return 0;
        }
        if (arguments->Length == 3 && arguments[0] == "--inspect-screenplay")
        {
            auto project = gcnew Odyssey::Classes::Systems::Dialogue::Script::DialogueProject();
            project->Name = System::IO::Path::GetFileNameWithoutExtension(arguments[2]);
            project->Screenplay = Odyssey::Classes::Systems::Dialogue::Script::ScreenplayDocumentImporter::Load(arguments[2]);
            project->Lines = Odyssey::Classes::Systems::Dialogue::Script::ScreenplayParser::Parse(project->Screenplay, nullptr);
            Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::Save(project, arguments[1]);
            return 0;
        }
        // Mixed-mode EXEs cannot be loaded by a separate managed executable. Run the
        // separately compiled regression harness in this host only on explicit request.
        if (arguments->Length == 3 && arguments[0] == "--run-regressions")
        {
            auto report = gcnew System::IO::StringWriter();
            System::IO::TextWriter^ originalOutput = Console::Out;
            System::IO::TextWriter^ originalError = Console::Error;
            try
            {
                Console::SetOut(report); Console::SetError(report);
                auto assembly = System::Reflection::Assembly::LoadFrom(System::IO::Path::Combine(System::IO::Path::GetDirectoryName(arguments[1]), "OdysseyLipSync.RegressionTests.exe"));
                auto inputs = gcnew array<String^>{System::IO::Path::GetDirectoryName(arguments[1]), arguments[2]};
                int result = safe_cast<int>(assembly->EntryPoint->Invoke(nullptr, gcnew array<Object^>{inputs}));
                System::IO::File::WriteAllText(arguments[1], report->ToString());
                return result;
            }
            finally { Console::SetOut(originalOutput); Console::SetError(originalError); delete report; }
        }
        if((arguments->Length==3 || arguments->Length==4) && arguments[0]=="--rebuild-production")
        {
            auto model=OdysseyLipSync::Application::ProductionWorkflow::Open(arguments[1]);
            model->SelectCharacter(arguments[2]);
            bool found=false;
            for each(auto clip in model->Manifest->Clips) if(arguments->Length==3 || clip->Id==arguments[3]) { found=true; model->Generate(clip,System::Threading::CancellationToken::None,gcnew Action<String^>(model,&OdysseyLipSync::Application::ProductionWorkflow::Log)); }
            if(!found)throw gcnew ArgumentException("The requested recording is not in this project.");
            return 0;
        }
        if((arguments->Length==4 || arguments->Length==5) && arguments[0]=="--prepare-production")
        {
            auto model=OdysseyLipSync::Application::ProductionWorkflow::Create(arguments[1]);
            auto token=System::Threading::CancellationToken::None;
            model->ImportScript(arguments[2],token); model->AddAudio(gcnew array<String^>{arguments[3]},token);
            if(arguments->Length==5) model->SelectCharacter(arguments[4]);
            model->Generate(model->Manifest->Clips[0],token,gcnew Action<String^>(model,&OdysseyLipSync::Application::ProductionWorkflow::Log)); return 0;
        }
        auto window = gcnew OdysseyLipSync::Forms::MainForm();
        Exception^ operationFailure=nullptr;
        try
        {
            if(arguments->Length==4 && arguments[0]=="--verify-production-sources") window->VerifyProductionSources(arguments[1],arguments[2],arguments[3]);
            else if(arguments->Length==3 && arguments[0]=="--verify-production") window->VerifyProduction(arguments[2],arguments[1]);
            else if(arguments->Length==3 && arguments[0]=="--verify-unreal") window->VerifyUnrealPreview(arguments[2],arguments[1]);
            else if (arguments->Length == 4 && arguments[0] == "--verify-matching") System::IO::File::WriteAllText(arguments[1], window->VerifyMatching(arguments[2], arguments[3])->ToJson());
            else if (arguments->Length > 0 && arguments[0] == "--verify-layout") window->VerifyLayout(arguments->Length > 1 ? System::IO::Path::GetDirectoryName(arguments[1]) : AppDomain::CurrentDomain->BaseDirectory);
            else
            {
                if(arguments->Length==2 && arguments[0]=="--present-production") window->PresentProduction(arguments[1]);
                else if(arguments->Length==2 && arguments[0]=="--open-production") window->OpenProduction(arguments[1]);
                else if(arguments->Length==2 && arguments[0]=="--open-project") window->OpenProject(arguments[1]);
                else if(arguments->Length==1 && System::IO::File::Exists(arguments[0])) window->OpenProject(arguments[0]);
                else if (arguments->Length == 4 && arguments[0] == "--present-recording") window->PresentRecording(arguments[1],arguments[2],arguments[3]);
                else if(arguments->Length==2 && arguments[0]=="--preview-expressions") window->PresentExpressions(arguments[1]);
                else if(arguments->Length==2 && arguments[0]=="--open-editors") window->PresentEditors(arguments[1]);
                else if(arguments->Length==2 && arguments[0]=="--preview-metahuman") window->PresentMetaHuman(arguments[1]);
                else if (arguments->Length > 0) throw gcnew ArgumentException("Unknown command or argument count.");
                Application::Run(window);
            }
        }
        catch(Exception^ error) { operationFailure=error; throw; }
        finally
        {
            try { delete window; }
            catch(Exception^ cleanupError)
            {
                if(operationFailure!=nullptr)
                    throw gcnew AggregateException("Application operation and window cleanup failed.",gcnew array<Exception^>{operationFailure,cleanupError});
                throw;
            }
        }
        return 0;
    }
    catch (Exception^ error)
    {
        if (arguments->Length > 1 && (arguments[0] == "--verify-layout" || arguments[0] == "--verify-matching" || arguments[0] == "--run-regressions" || arguments[0] == "--inspect-screenplay" || arguments[0] == "--match-transcript")) System::IO::File::WriteAllText(arguments[1], error->ToString());
        else if(arguments->Length>1 && (arguments[0]=="--verify-production" || arguments[0]=="--verify-production-sources" || arguments[0]=="--verify-unreal")) System::IO::File::WriteAllText(System::IO::Path::Combine(arguments[1],"failure.txt"),error->ToString());
        else if(arguments->Length>1 && arguments[0]=="--prepare-production") System::IO::File::WriteAllText(System::IO::Path::Combine(arguments[1],"failure.txt"),error->ToString());
        else if(arguments->Length>1 && arguments[0]=="--rebuild-production") System::IO::File::WriteAllText(System::IO::Path::Combine(System::IO::Path::GetDirectoryName(arguments[1]),"rebuild-failure.txt"),error->ToString());
        else MessageBox::Show(error->ToString(), "OdysseyLipSync startup failure");
        return 1;
    }
}
