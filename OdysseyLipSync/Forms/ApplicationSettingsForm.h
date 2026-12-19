#pragma once
#include "../UI/OdysseyUI.h"
#include "../Unreal/PreviewController.h"
namespace OdysseyLipSync { namespace Forms {
    public ref class ApplicationSettingsForm sealed : public System::Windows::Forms::Form {
    public:
        ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings);
        ~ApplicationSettingsForm();
        property Unreal::PreviewSettings^ Preview {Unreal::PreviewSettings^ get(){return settings_;}}
        void ShowGroup(String^ name);
    private:
        Unreal::PreviewSettings^ settings_;
        System::Windows::Forms::TextBox^ editor_;
        System::Windows::Forms::TextBox^ project_;
        System::Windows::Forms::TextBox^ mesh_;
        System::Windows::Forms::Label^ error_;
        TextBox^ pluginPackage_;Label^ pluginStatus_;UI::OdysseyButton^ installPlugin_;UI::OdysseyButton^ browsePackage_;
        System::ComponentModel::BackgroundWorker^ pluginWorker_;Timer^ pluginProbe_;
        System::Threading::CancellationTokenSource^ pluginCancellation_;
        bool installingPlugin_,closing_,probePending_;
        void QueuePluginProbe(Object^,EventArgs^);void ProbePlugin(Object^,EventArgs^);void BrowsePackage(Object^,EventArgs^);void InstallPlugin(Object^,EventArgs^);
        void PluginWork(Object^,System::ComponentModel::DoWorkEventArgs^);void PluginReady(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        void SettingsClosing(Object^,FormClosingEventArgs^);
        Application::DocumentSession^ session_;
        System::Windows::Forms::ListBox^ groups_;
        System::Windows::Forms::Panel^ content_;
        System::Collections::Generic::Dictionary<String^,System::Windows::Forms::Control^>^ pages_;
        System::Windows::Forms::ComboBox^ theme_;
        System::Windows::Forms::ComboBox^ fps_;
        System::Windows::Forms::ComboBox^ speed_;
        System::Windows::Forms::CheckBox^ loop_;
        System::Windows::Forms::CheckBox^ subtitles_;
        Odyssey::Classes::Systems::Dialogue::Characters::FacialRigProfile^ rig_;
        UI::OdysseyDataGrid^ bindings_;UI::OdysseyDataGrid^ bones_;ComboBox^ rigPreset_;bool rigDirty_,bindingRig_;
        void BindingError(Object^,DataGridViewDataErrorEventArgs^);void BuildRigPage();void BindRig();void RigChanged(Object^,EventArgs^);void BindingChanged(Object^,DataGridViewCellEventArgs^);void RigFile(Object^,EventArgs^);
        void GroupChanged(Object^ sender,EventArgs^ e);
        void DrawGroup(Object^ sender,System::Windows::Forms::DrawItemEventArgs^ e);
        void Browse(Object^ sender,EventArgs^ e);
        void Save(Object^ sender,EventArgs^ e);
    };
}}
