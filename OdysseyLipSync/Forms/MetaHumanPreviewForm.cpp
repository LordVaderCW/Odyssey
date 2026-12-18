// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "MetaHumanPreviewForm.h"
using namespace System::IO;
using namespace System::Drawing;
using namespace System::Diagnostics;
using namespace System::Collections::Generic;
using namespace System::Web::Script::Serialization;
namespace OdysseyLipSync { namespace Forms {
    void MetaHumanPreviewForm::PausePlayback(Object^,EventArgs^) { session_->Pause(); }
    void MetaHumanPreviewForm::StopPlayback(Object^,EventArgs^) { session_->Stop(); }
    MetaHumanPreviewForm::MetaHumanPreviewForm(Application::DocumentSession^ session)
    {
        session_=session;bridge_=gcnew Unreal::FacePreviewBridge();
        Text="OdysseyDNA — OdysseyLipSync";Size=Drawing::Size(900,360);MinimumSize=Drawing::Size(700,360);
        StartPosition=FormStartPosition::CenterParent;
        auto layout=gcnew TableLayoutPanel();layout->Dock=DockStyle::Fill;layout->Padding=System::Windows::Forms::Padding(12);layout->ColumnCount=3;layout->RowCount=6;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,130));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,80));
        engine_=gcnew TextBox();project_=gcnew TextBox();mesh_=gcnew TextBox();
        array<TextBox^>^ fields=gcnew array<TextBox^>{engine_,project_,mesh_};
        array<String^>^ labels=gcnew array<String^>{"UE 5.6 editor","Preview .uproject","Face mesh asset"};
        for(int i=0;i<3;++i)
        {
            layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,34));
            auto label=gcnew Label();label->Text=labels[i];label->AutoSize=true;layout->Controls->Add(label,0,i);
            fields[i]->Dock=DockStyle::Fill;layout->Controls->Add(fields[i],1,i);
            if(i<2) {auto button=gcnew Button();button->Text="Browse…";button->Tag=fields[i];button->Click+=gcnew EventHandler(this,&MetaHumanPreviewForm::Browse);layout->Controls->Add(button,2,i);}
        }
        auto note=gcnew Label();note->Dock=DockStyle::Fill;note->Text="Two live Unreal viewports: shaded head and deformed wireframe, evaluated by native RigLogic.\r\nThe template uses its actual mesh and DNA. Initial speech mappings require artistic calibration.\r\nUse playback, timeline scrubbing and expression controls in OdysseyLipSync. Named character and expression profiles can be saved as Unreal assets in OdysseyDNA.";
        layout->Controls->Add(note,0,3);layout->SetColumnSpan(note,3);layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,80));
        auto actions=gcnew FlowLayoutPanel();actions->Dock=DockStyle::Fill;
        auto launch=gcnew Button();launch->Text="Open OdysseyDNA";launch->AutoSize=true;launch->Click+=gcnew EventHandler(this,&MetaHumanPreviewForm::Launch);actions->Controls->Add(launch);
        auto play=gcnew Button();play->Text="Play";play->AutoSize=true;play->Click+=gcnew EventHandler(this,&MetaHumanPreviewForm::Play);actions->Controls->Add(play);
        auto pause=gcnew Button();pause->Text="Pause";pause->AutoSize=true;pause->Click+=gcnew EventHandler(this,&MetaHumanPreviewForm::PausePlayback);actions->Controls->Add(pause);
        auto stop=gcnew Button();stop->Text="Stop";stop->AutoSize=true;stop->Click+=gcnew EventHandler(this,&MetaHumanPreviewForm::StopPlayback);actions->Controls->Add(stop);
        layout->Controls->Add(actions,0,4);layout->SetColumnSpan(actions,3);layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));
        status_=gcnew Label();status_->Dock=DockStyle::Fill;layout->Controls->Add(status_,0,5);layout->SetColumnSpan(status_,3);layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));Controls->Add(layout);
        LoadSettings();timer_=gcnew Timer();timer_->Interval=16;timer_->Tick+=gcnew EventHandler(this,&MetaHumanPreviewForm::Tick);timer_->Start();
    }
    MetaHumanPreviewForm::~MetaHumanPreviewForm() {delete timer_;delete bridge_;delete process_;}
    String^ MetaHumanPreviewForm::SettingsPath() {return Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/metahuman-preview.json");}
    void MetaHumanPreviewForm::LoadSettings()
    {
        String^ root=Environment::GetEnvironmentVariable("ODYSSEY_UNREAL_ENGINE");
        if(String::IsNullOrEmpty(root))
        {
            auto registry=Microsoft::Win32::RegistryKey::OpenBaseKey(Microsoft::Win32::RegistryHive::LocalMachine,Microsoft::Win32::RegistryView::Registry64);
            auto key=registry->OpenSubKey("SOFTWARE\\EpicGames\\Unreal Engine\\5.6");
            try {if(key!=nullptr)root=dynamic_cast<String^>(key->GetValue("InstalledDirectory"));} finally {delete key;delete registry;}
        }
        engine_->Text=String::IsNullOrEmpty(root)?"":Path::Combine(root,"Engine/Binaries/Win64/UnrealEditor.exe");
        project_->Text=Path::GetFullPath(Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"../Unreal/FacePreviewHost/OdysseyFacePreview.uproject"));
        mesh_->Text="/MetaHumanCharacter/Face/SKM_Face.SKM_Face";
        try
        {
            if(!File::Exists(SettingsPath()) || (gcnew FileInfo(SettingsPath()))->Length>65536)return;
            auto json=gcnew JavaScriptSerializer();auto values=json->Deserialize<Dictionary<String^,String^>^>(File::ReadAllText(SettingsPath()));
            if(values->ContainsKey("Editor"))engine_->Text=values["Editor"];if(values->ContainsKey("Project"))project_->Text=values["Project"];if(values->ContainsKey("Mesh"))mesh_->Text=values["Mesh"];
        }
        catch(Exception^ error){status_->Text="Preview settings ignored: "+error->Message;}
    }
    void MetaHumanPreviewForm::SaveSettings()
    {
        auto values=gcnew Dictionary<String^,String^>();values["Editor"]=engine_->Text;values["Project"]=project_->Text;values["Mesh"]=mesh_->Text;
        Directory::CreateDirectory(Path::GetDirectoryName(SettingsPath()));File::WriteAllText(SettingsPath(),(gcnew JavaScriptSerializer())->Serialize(values));
    }
    void MetaHumanPreviewForm::LaunchPreview()
    {
        if(!File::Exists(engine_->Text) || !File::Exists(project_->Text))throw gcnew FileNotFoundException("Select the UE 5.6 editor and a prepared Odyssey preview project. Run Unreal/BuildFacePreview.ps1 to prepare the local host.");
        for each(String^ value in gcnew array<String^>{project_->Text,mesh_->Text,bridge_->FramePath}) if(value->Contains("\"") || value->Contains("\r") || value->Contains("\n"))throw gcnew ArgumentException("Preview arguments contain invalid characters.");
        if(!mesh_->Text->StartsWith("/"))throw gcnew ArgumentException("Use an Unreal skeletal-mesh object path, starting with /.");
        String^ endpoint;auto running=Unreal::FacePreviewBridge::FindEditor(project_->Text,endpoint);
        SaveSettings();launchStarted_=DateTime::UtcNow;
        if(running!=nullptr)
        {
            bridge_->Connect(endpoint);delete process_;process_=running;
            bridge_->RequestOpen();bridge_->Send(session_);
            status_->Text="Connected to the running Unreal project. Updating its dialogue stream…";return;
        }
        bridge_->RequestOpen();bridge_->Send(session_);
        auto start=gcnew ProcessStartInfo(engine_->Text,"\""+project_->Text+"\" -NoLiveCoding -OdysseyFaceFrame=\""+bridge_->FramePath+"\" -OdysseyFaceMesh=\""+mesh_->Text+"\"");
        start->UseShellExecute=false;delete process_;process_=nullptr;process_=Process::Start(start);status_->Text="Starting Unreal and loading the MetaHuman head…";
    }
    String^ MetaHumanPreviewForm::PreviewStatus::get()
    {
        if(PreviewFailed)return String::Format("Unreal preview exited (code {0}). Press Open OdysseyDNA to retry. Log: {1}",process_->ExitCode,Path::Combine(Path::GetDirectoryName(project_->Text),"Saved/Logs"));
        if(process_!=nullptr && !bridge_->ReadyForPlayback && !bridge_->Status->StartsWith("MetaHuman:",StringComparison::Ordinal) && !bridge_->Status->StartsWith("Preview transport:",StringComparison::Ordinal))
            return String::Format("Opening OdysseyDNA — {0:F0}s. Unreal may need several minutes to load the head and hair. {1}",(DateTime::UtcNow-launchStarted_).TotalSeconds,bridge_->Status);
        return bridge_->Status;
    }
    void MetaHumanPreviewForm::Launch(Object^,EventArgs^) {try{LaunchPreview();}catch(Exception^ error){MessageBox::Show(this,error->Message,"OdysseyDNA");}}
    void MetaHumanPreviewForm::Browse(Object^ sender,EventArgs^)
    {
        auto field=safe_cast<TextBox^>(safe_cast<Button^>(sender)->Tag);auto dialog=gcnew OpenFileDialog();
        try{dialog->Filter=field==engine_?"Unreal editor|UnrealEditor.exe":"Unreal project|*.uproject";if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)field->Text=dialog->FileName;}finally{delete dialog;}
    }
    void MetaHumanPreviewForm::Tick(Object^,EventArgs^) {timer_->Interval=session_->PreviewFramesPerSecond==30?33:16;try{bridge_->Send(session_);status_->Text=PreviewStatus;}catch(Exception^ error){status_->Text=error->Message;}}
    void MetaHumanPreviewForm::Play(Object^,EventArgs^) {try{session_->Play();}catch(Exception^ error){status_->Text=error->Message;}}
}}
