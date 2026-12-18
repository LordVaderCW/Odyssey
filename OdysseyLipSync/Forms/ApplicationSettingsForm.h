#pragma once
#include "../UI/OdysseyUI.h"
#include "../Unreal/PreviewController.h"
namespace OdysseyLipSync { namespace Forms {
    public ref class ApplicationSettingsForm sealed : public System::Windows::Forms::Form {
    public:
        ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings);
        property Unreal::PreviewSettings^ Preview {Unreal::PreviewSettings^ get(){return settings_;}}
        void ShowGroup(String^ name);
    private:
        Unreal::PreviewSettings^ settings_;
        System::Windows::Forms::TextBox^ editor_;
        System::Windows::Forms::TextBox^ project_;
        System::Windows::Forms::TextBox^ mesh_;
        System::Windows::Forms::Label^ error_;
        Application::DocumentSession^ session_;
        System::Windows::Forms::ListBox^ groups_;
        System::Windows::Forms::Panel^ content_;
        System::Collections::Generic::Dictionary<String^,System::Windows::Forms::Control^>^ pages_;
        System::Windows::Forms::ComboBox^ theme_;
        System::Windows::Forms::ComboBox^ fps_;
        System::Windows::Forms::ComboBox^ speed_;
        System::Windows::Forms::CheckBox^ loop_;
        System::Windows::Forms::CheckBox^ subtitles_;
        void GroupChanged(Object^ sender,EventArgs^ e);
        void DrawGroup(Object^ sender,System::Windows::Forms::DrawItemEventArgs^ e);
        void Browse(Object^ sender,EventArgs^ e);
        void Save(Object^ sender,EventArgs^ e);
    };
}}
