#pragma once
#include "../UI/OdysseyWindow.h"
#include "../UI/OdysseyUI.h"
#include "../Unreal/PreviewController.h"
namespace OdysseyLipSync { namespace UI { ref class SettingsControlPreview; } namespace Forms {
    public ref class ApplicationSettingsForm sealed : public OdysseyLipSync::UI::OdysseyEditorWindow {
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
        TextBox^ dna_;UI::OdysseyButton^ importDna_;System::ComponentModel::BackgroundWorker^ dnaWorker_;
        void ImportDna(Object^,EventArgs^);void DefaultDna(Object^,EventArgs^);
        void DnaWork(Object^,System::ComponentModel::DoWorkEventArgs^);void DnaReady(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        TextBox^ pluginPackage_;Label^ pluginStatus_;UI::OdysseyButton^ installPlugin_;UI::OdysseyButton^ browsePackage_;
        System::ComponentModel::BackgroundWorker^ pluginWorker_;Timer^ pluginProbe_;
        System::Threading::CancellationTokenSource^ pluginCancellation_;
        bool installingPlugin_,closing_,probePending_,disposed_;
        void QueuePluginProbe(Object^,EventArgs^);void ProbePlugin(Object^,EventArgs^);void BrowsePackage(Object^,EventArgs^);void InstallPlugin(Object^,EventArgs^);
        void PluginWork(Object^,System::ComponentModel::DoWorkEventArgs^);void PluginReady(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        void CancelSettings(Object^,EventArgs^);
        void SettingsClosing(Object^,FormClosingEventArgs^);
        Application::DocumentSession^ session_;
        System::Windows::Forms::ListBox^ groups_;
        System::Drawing::Font^ groupFont_;
        System::Collections::Generic::Dictionary<String^,String^>^ navigation_;
        System::Collections::Generic::HashSet<String^>^ sections_;
        System::Windows::Forms::Panel^ content_;
        System::Collections::Generic::Dictionary<String^,System::Windows::Forms::Control^>^ pages_;
        System::Windows::Forms::ComboBox^ theme_;
        ComboBox^ baseTheme_;TextBox^ themeName_;String^ loadedThemeName_;
        UI::OdysseyThemeDefinition^ originalPalette_;UI::OdysseyThemeDefinition^ draftTheme_;
        System::Collections::Generic::Dictionary<String^,UI::OdysseyThemeDefinition^>^ themeDrafts_;
        System::Collections::Generic::Dictionary<String^,TextBox^>^ colorFields_;
        System::Collections::Generic::Dictionary<String^,Control^>^ colorSwatches_;
        System::Collections::Generic::Dictionary<String^,NumericUpDown^>^ geometryFields_;
        bool bindingTheme_;
        TableLayoutPanel^ BuildThemePage();
        void LoadThemeDraft(UI::OdysseyThemeDefinition^ theme,bool preview);
        UI::OdysseyThemeDefinition^ ReadThemeDraft();
        String^ NewThemeName(String^ baseName);
        void ThemeChanged(Object^,EventArgs^);void NewTheme(Object^,EventArgs^);
        void ThemeNameChanged(Object^,EventArgs^);
        void ThemeColorChanged(Object^,EventArgs^);void PickThemeColor(Object^,EventArgs^);
        void ThemeFile(Object^,EventArgs^);void PreviewTheme();
        CheckBox^ showPanelMaximize_;CheckBox^ showPanelMenus_;CheckBox^ showPanelClose_;CheckBox^ showPanelIcons_;
        String^ originalTheme_;UI::OdysseyControlPreferences^ originalControls_;bool graphicsReady_,graphicsSaved_,graphicsRestored_;
        ComboBox^ titleAlignment_;ComboBox^ iconAlignment_;
        NumericUpDown^ titleHeight_;NumericUpDown^ iconWidth_;NumericUpDown^ iconHeight_;NumericUpDown^ headerPadding_;NumericUpDown^ headerMargin_;
        UI::OdysseyControlPreferences^ ReadControls();
        UI::SettingsControlPreview^ controlPreview_;
        void PreviewControls(Object^,EventArgs^);
        void PreviewDna(Object^,EventArgs^);void RestoreGraphics();void ApplyGraphics(UI::OdysseyThemeDefinition^,UI::OdysseyControlPreferences^);
        ComboBox^ frameRate_;ComboBox^ previewRate_;
        Object^ settingsProject_;int originalFrameRate_;
        Label^ pluginProject_;
        String^ activePage_;
        UI::OdysseyToolTip^ tips_;
        void AddPageNode(String^ group,String^ title,String^ page);
        Odyssey::Classes::Systems::Dialogue::Characters::FacialRigProfile^ rig_;
        UI::OdysseyDataGrid^ bindings_;UI::OdysseyDataGrid^ bones_;ComboBox^ rigPreset_;bool rigDirty_,bindingRig_;
        void BindingError(Object^,DataGridViewDataErrorEventArgs^);void BuildRigPage();void BindRig();void RigChanged(Object^,EventArgs^);void BindingChanged(Object^,DataGridViewCellEventArgs^);void RigFile(Object^,EventArgs^);
        void GroupChanged(Object^ sender,EventArgs^ e);
        void DrawGroup(Object^ sender,DrawItemEventArgs^ e);
        void PathHint(Object^ sender,EventArgs^ e);
        void Browse(Object^ sender,EventArgs^ e);
        void Save(Object^ sender,EventArgs^ e);
    };
}}
