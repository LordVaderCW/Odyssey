// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "PreviewController.h"
#include "../Application/ApplicationPaths.h"
#include "../UI/OdysseyUI.h"
using namespace System::IO;
using namespace System::Diagnostics;
using namespace System::Collections::Generic;
using namespace System::Web::Script::Serialization;
namespace OdysseyLipSync { namespace Unreal {
    PreviewSettings::PreviewSettings() {path_=Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/metahuman-preview.json");Load();}
    PreviewSettings::PreviewSettings(String^ path) {path_=path;Load();}
    void PreviewSettings::Load()
    {
        String^ root=Environment::GetEnvironmentVariable("ODYSSEY_UNREAL_ENGINE");
        if(String::IsNullOrEmpty(root))
        {
            auto registry=Microsoft::Win32::RegistryKey::OpenBaseKey(Microsoft::Win32::RegistryHive::LocalMachine,Microsoft::Win32::RegistryView::Registry64);
            auto key=registry->OpenSubKey("SOFTWARE\\EpicGames\\Unreal Engine\\5.6");
            try {if(key!=nullptr)root=dynamic_cast<String^>(key->GetValue("InstalledDirectory"));} finally {delete key;delete registry;}
        }
        Editor=String::IsNullOrEmpty(root)?"":Path::Combine(root,"Engine/Binaries/Win64/UnrealEditor.exe");
        Project=Application::ApplicationPaths::SharedPath("Unreal/FacePreviewHost/OdysseyFacePreview.uproject");
        String^ installedEditor=Editor;String^ installedProject=Project;
        Mesh="/MetaHumanCharacter/Face/SKM_Face.SKM_Face";
        try
        {
            if(!File::Exists(path_))return;
            if((gcnew FileInfo(path_))->Length>65536)throw gcnew FormatException("Preview settings exceed the supported size.");
            auto values=(gcnew JavaScriptSerializer())->Deserialize<Dictionary<String^,String^>^>(File::ReadAllText(path_));
            if(values==nullptr)throw gcnew FormatException("Preview settings are empty.");
            if(values->ContainsKey("Editor"))Editor=values["Editor"];
            if(values->ContainsKey("Project"))Project=values["Project"];
            if(values->ContainsKey("Mesh"))Mesh=values["Mesh"];
            bool relocated=false;
            // Repair only our missing bundled host, never substitute a custom project.
            if(!File::Exists(Project)&&!String::IsNullOrWhiteSpace(Project)&&File::Exists(installedProject)&&
                Project->Replace('\\','/')->EndsWith("/Unreal/FacePreviewHost/OdysseyFacePreview.uproject",StringComparison::OrdinalIgnoreCase))
            {Project=installedProject;relocated=true;}
            if(!File::Exists(Editor)&&File::Exists(installedEditor)&&!String::IsNullOrWhiteSpace(Editor)&&
                Editor->Replace('\\','/')->EndsWith("/Engine/Binaries/Win64/UnrealEditor.exe",StringComparison::OrdinalIgnoreCase))
            {Editor=installedEditor;relocated=true;}
            if(relocated)
            {
                try {Save();LoadWarning="Updated Unreal paths after the installation was moved.";}
                catch(Exception^ error){LoadWarning="Recovered the installed Unreal paths, but could not save them: "+error->Message;}
            }
        }
        catch(Exception^ error){LoadWarning="Preview settings could not be loaded: "+error->Message;}
    }
    PreviewSettings^ PreviewSettings::Copy() {return safe_cast<PreviewSettings^>(MemberwiseClone());}
    void PreviewSettings::Validate()
    {
        for each(String^ value in gcnew array<String^>{Editor,Project,Mesh})
            if(String::IsNullOrWhiteSpace(value)||value->Contains("\"")||value->Contains("\r")||value->Contains("\n"))throw gcnew ArgumentException("Set the Unreal editor, preview project and mesh in Settings > Unreal Engine. Paths must not contain quotes or line breaks.");
        if(!Path::IsPathRooted(Editor)||!File::Exists(Editor)||!String::Equals(Path::GetFileName(Editor),"UnrealEditor.exe",StringComparison::OrdinalIgnoreCase))throw gcnew FileNotFoundException("Choose an existing UnrealEditor.exe in Settings > Unreal Engine.");
        if(!Path::IsPathRooted(Project)||!File::Exists(Project)||!String::Equals(Path::GetExtension(Project),".uproject",StringComparison::OrdinalIgnoreCase))throw gcnew FileNotFoundException("Choose the prepared preview .uproject in Settings > Unreal Engine.");
        if(!Mesh->StartsWith("/"))throw gcnew ArgumentException("The face mesh must be an Unreal object path beginning with /.");
    }
    void PreviewSettings::Save()
    {
        Validate();auto values=gcnew Dictionary<String^,String^>();values["Editor"]=Editor;values["Project"]=Project;values["Mesh"]=Mesh;
        Directory::CreateDirectory(Path::GetDirectoryName(path_));String^ temp=path_+"."+Guid::NewGuid().ToString("N")+".tmp";
        try {File::WriteAllText(temp,(gcnew JavaScriptSerializer())->Serialize(values));if(File::Exists(path_))File::Replace(temp,path_,nullptr);else File::Move(temp,path_);LoadWarning=nullptr;}
        finally {if(File::Exists(temp))File::Delete(temp);}
    }
    PreviewController::PreviewController(Application::DocumentSession^ session,PreviewSettings^ settings)
    {
        session_=session;Settings=settings;bridge_=gcnew FacePreviewBridge();worker_=gcnew BackgroundWorker();
        worker_->DoWork+=gcnew DoWorkEventHandler(this,&PreviewController::Launch);
        worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&PreviewController::Launched);
        session_->TransportPositionChanged+=gcnew EventHandler(this,&PreviewController::PositionChanged);session_->PreviewChanged+=gcnew EventHandler(this,&PreviewController::PositionChanged);
    }
    PreviewController::~PreviewController() {disposed_=true;session_->TransportPositionChanged-=gcnew EventHandler(this,&PreviewController::PositionChanged);session_->PreviewChanged-=gcnew EventHandler(this,&PreviewController::PositionChanged);delete bridge_;delete process_;if(!worker_->IsBusy)delete worker_;}
    void PreviewController::PositionChanged(Object^,EventArgs^) {lastUpdateTick_=0;Update();}
    void PreviewController::LaunchPreview()
    {
        if(disposed_)throw gcnew ObjectDisposedException("PreviewController");
        if(Busy)return;
        Settings->Validate();auto settings=Settings->Copy();failure_=nullptr;started_=DateTime::UtcNow;active_=true;
        if(project_!=nullptr&&!String::Equals(Path::GetFullPath(project_),Path::GetFullPath(settings->Project),StringComparison::OrdinalIgnoreCase))
        {
            // A different host must not share the previous editor's stream endpoint.
            delete bridge_;bridge_=gcnew FacePreviewBridge();delete process_;process_=nullptr;
        }
        project_=settings->Project;
        // Process discovery and editor startup can block; only completion touches UI/session state.
        UI::OdysseyUiDispatcher::StartWorker(worker_,gcnew array<String^>{settings->Editor,settings->Project,settings->Mesh,bridge_->FramePath});
    }
    void PreviewController::Launch(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<String^>^>(e->Argument);String^ endpoint;
        auto process=FacePreviewBridge::FindEditor(args[1],endpoint);
        if(process==nullptr)
        {
            endpoint=args[3];auto start=gcnew ProcessStartInfo(args[0],"\""+args[1]+"\" -OdysseyFaceFrame=\""+endpoint+"\" -OdysseyFaceMesh=\""+args[2]+"\"");
            start->UseShellExecute=false;process=Process::Start(start);
        }
        e->Result=gcnew array<Object^>{process,endpoint};
    }
    void PreviewController::Launched(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(disposed_){if(e->Error==nullptr&&e->Result!=nullptr)delete safe_cast<Process^>(safe_cast<array<Object^>^>(e->Result)[0]);delete worker_;return;}
        if(e->Error!=nullptr){failure_="Unable to open OdysseyDNA: "+e->Error->Message+" Check Settings > Unreal Engine.";return;}
        try
        {
            auto result=safe_cast<array<Object^>^>(e->Result);delete process_;process_=safe_cast<Process^>(result[0]);
            bridge_->Connect(safe_cast<String^>(result[1]));bridge_->RequestOpen();bridge_->Send(session_);
        }
        catch(Exception^ error){failure_=error->Message;}
    }
    void PreviewController::Update() {
        if(disposed_||!active_||Busy||PreviewFailed)return;
        // Pose events are immediate. The heartbeat must not serialize that same
        // pose again when the application's playback timer follows the event.
        long long now=Stopwatch::GetTimestamp();if(lastUpdateTick_!=0&&now-lastUpdateTick_<Stopwatch::Frequency*15/1000)return;
        try{bridge_->Send(session_);lastUpdateTick_=Stopwatch::GetTimestamp();}catch(Exception^ error){failure_=error->Message;}
    }
    String^ PreviewController::PreviewStatus::get()
    {
        if(failure_!=nullptr)return failure_;
        if(Busy)return "Opening OdysseyDNA: locating the linked Unreal preview project…";
        if(PreviewFailed)return "OdysseyDNA exited. Click OdysseyDNA to reopen. Log: "+Path::Combine(Path::GetDirectoryName(project_),"Saved/Logs");
        if(!active_)return "OdysseyDNA is not connected.";
        if(!PreviewReady)return String::Format("Opening OdysseyDNA — {0:F0}s. {1}",(DateTime::UtcNow-started_).TotalSeconds,bridge_->Status);
        return bridge_->Status;
    }
}}
