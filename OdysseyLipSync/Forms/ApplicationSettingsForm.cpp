#include "ApplicationSettingsForm.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace OdysseyLipSync::UI;
namespace OdysseyLipSync { namespace Forms {
    namespace {
        TableLayoutPanel^ SettingsPage(String^ title) {
            auto page=gcnew TableLayoutPanel();page->Dock=DockStyle::Fill;page->AutoScroll=true;page->Padding=Padding(16);page->ColumnCount=3;
            page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,150));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,84));
            auto heading=gcnew Label();heading->Text=title;heading->Dock=DockStyle::Fill;heading->TextAlign=ContentAlignment::MiddleLeft;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));page->Controls->Add(heading,0,0);page->SetColumnSpan(heading,3);return page;
        }
        void SettingRow(TableLayoutPanel^ page,int row,String^ label,Control^ editor){
            page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));auto caption=gcnew Label();caption->Text=label;caption->Anchor=AnchorStyles::Left;caption->AutoSize=true;page->Controls->Add(caption,0,row);editor->Dock=DockStyle::Fill;editor->AccessibleName=label;page->Controls->Add(editor,1,row);
        }
        ComboBox^ Choice(){auto c=gcnew ComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;return c;}
    }
    ApplicationSettingsForm::ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings)
    {
        session_=session;settings_=settings->Copy();Text="Application Settings";Size=Drawing::Size(960,520);MinimumSize=Drawing::Size(760,440);StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto layout=gcnew TableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=2;layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,170));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,76));
        groups_=gcnew ListBox();groups_->Dock=DockStyle::Fill;groups_->BorderStyle=BorderStyle::None;groups_->IntegralHeight=false;groups_->Items->AddRange(gcnew array<String^>{"Playback","Appearance","Unreal Engine"});groups_->AccessibleName="Settings groups";groups_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::GroupChanged);layout->Controls->Add(groups_,0,0);layout->SetRowSpan(groups_,2);
        content_=gcnew Panel();content_->Dock=DockStyle::Fill;layout->Controls->Add(content_,1,0);pages_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();
        auto playback=SettingsPage("Playback and preview");fps_=Choice();fps_->Items->AddRange(gcnew array<String^>{"30 FPS","60 FPS"});fps_->SelectedIndex=session->PreviewFramesPerSecond==30?0:1;SettingRow(playback,1,"Preview frame rate",fps_);
        speed_=Choice();speed_->Items->AddRange(gcnew array<String^>{"0.25×","0.5×","0.75×","1×","1.25×","1.5×","2×"});auto rates=gcnew array<double>{.25,.5,.75,1,1.25,1.5,2};speed_->SelectedIndex=3;for(int i=0;i<rates->Length;++i)if(Math::Abs(rates[i]-session->PlaybackRate)<.001)speed_->SelectedIndex=i;SettingRow(playback,2,"Playback speed",speed_);
        loop_=gcnew CheckBox();loop_->Checked=session->LoopPlayback;SettingRow(playback,3,"Loop playback",loop_);subtitles_=gcnew CheckBox();subtitles_->Checked=session->ShowSubtitles;SettingRow(playback,4,"Show subtitles",subtitles_);pages_["Playback"]=playback;
        auto appearance=SettingsPage("Application appearance");theme_=Choice();theme_->Items->AddRange(gcnew array<String^>{"Light","Dark","Slate"});theme_->SelectedItem=OdysseyThemeManager::Preset;SettingRow(appearance,1,"Theme preset",theme_);
        auto themeNote=gcnew Label();themeNote->Text="Applies to the application, editors and controls when you save. Your theme is restored on the next launch.\r\n\r\nPanel docking is temporarily disabled. Splitters still resize the workspace.";themeNote->Dock=DockStyle::Fill;appearance->Controls->Add(themeNote,0,2);appearance->SetColumnSpan(themeNote,3);appearance->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,110));pages_["Appearance"]=appearance;
        auto unreal=SettingsPage("Unreal Engine / OdysseyDNA");editor_=gcnew TextBox();project_=gcnew TextBox();mesh_=gcnew TextBox();editor_->Text=settings_->Editor;project_->Text=settings_->Project;mesh_->Text=settings_->Mesh;
        auto fields=gcnew array<TextBox^>{editor_,project_,mesh_};auto labels=gcnew array<String^>{"Unreal editor","Preview project","Face mesh asset"};
        for(int i=0;i<3;++i){SettingRow(unreal,i+1,labels[i],fields[i]);if(i<2){auto browse=gcnew OdysseyButton();browse->Text="Browse…";browse->Dock=DockStyle::Fill;browse->Tag=fields[i];browse->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Browse);unreal->Controls->Add(browse,2,i+1);}}
        auto note=gcnew Label();note->Text="OdysseyDNA opens this project or updates its existing Unreal session. Playback and scrubbing use the main application transport.";note->Dock=DockStyle::Fill;unreal->Controls->Add(note,0,4);unreal->SetColumnSpan(note,3);unreal->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,80));pages_["Unreal Engine"]=unreal;
        for each(auto page in pages_->Values){content_->Controls->Add(page);page->Visible=false;}
        auto footer=gcnew Panel();footer->Dock=DockStyle::Fill;error_=gcnew Label();error_->Dock=DockStyle::Fill;error_->Text=settings_->LoadWarning;footer->Controls->Add(error_);
        auto actions=gcnew FlowLayoutPanel();actions->Dock=DockStyle::Bottom;actions->Height=40;actions->Padding=System::Windows::Forms::Padding(4);actions->FlowDirection=FlowDirection::RightToLeft;
        auto cancel=gcnew OdysseyButton();cancel->Text="Cancel";cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;actions->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyButton();save->Text="Save";save->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Save);actions->Controls->Add(save);AcceptButton=save;footer->Controls->Add(actions);layout->Controls->Add(footer,1,1);Controls->Add(layout);
        groups_->DrawMode=DrawMode::OwnerDrawFixed;groups_->ItemHeight=OdysseyThemeManager::Scale(this,36);groups_->DrawItem+=gcnew DrawItemEventHandler(this,&ApplicationSettingsForm::DrawGroup);
        groups_->SelectedIndex=0;OdysseyThemeManager::Apply(this);error_->ForeColor=OdysseyThemeManager::Palette->Error;
    }
    void ApplicationSettingsForm::ShowGroup(String^ name){groups_->SelectedItem=name;}
    void ApplicationSettingsForm::DrawGroup(Object^,DrawItemEventArgs^ e)
    {
        if(e->Index<0)return;auto p=OdysseyThemeManager::Palette;bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(selected?p->Selected:p->Panel),e->Bounds);
        if(selected)e->Graphics->FillRectangle(OdysseyDrawing::Brush(p->Accent),Rectangle(e->Bounds.X,e->Bounds.Y,3,e->Bounds.Height));
        auto bounds=e->Bounds;bounds.X+=12;bounds.Width-=16;TextRenderer::DrawText(e->Graphics,safe_cast<String^>(groups_->Items[e->Index]),groups_->Font,bounds,p->Text,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis);e->DrawFocusRectangle();
    }
    void ApplicationSettingsForm::GroupChanged(Object^,EventArgs^){if(pages_==nullptr||groups_->SelectedItem==nullptr)return;for each(auto pair in pages_)pair.Value->Visible=pair.Key==safe_cast<String^>(groups_->SelectedItem);}
    void ApplicationSettingsForm::Browse(Object^ sender,EventArgs^){auto field=safe_cast<TextBox^>(safe_cast<Control^>(sender)->Tag);auto dialog=gcnew OpenFileDialog();try{dialog->Filter=field==editor_?"Unreal editor|UnrealEditor.exe":"Unreal project|*.uproject";if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)field->Text=dialog->FileName;}finally{delete dialog;}}
    void ApplicationSettingsForm::Save(Object^,EventArgs^)
    {
        try {
            auto next=settings_->Copy();next->Editor=editor_->Text;next->Project=project_->Text;next->Mesh=mesh_->Text;
            if(editor_->Text!=settings_->Editor||project_->Text!=settings_->Project||mesh_->Text!=settings_->Mesh)next->Save();
            String^ theme=safe_cast<String^>(theme_->SelectedItem);OdysseyThemeManager::SavePreset(theme);OdysseyThemeManager::SetPreset(theme);
            session_->PreviewFramesPerSecond=fps_->SelectedIndex==0?30:60;session_->PlaybackRate=(gcnew array<double>{.25,.5,.75,1,1.25,1.5,2})[speed_->SelectedIndex];session_->LoopPlayback=loop_->Checked;session_->ShowSubtitles=subtitles_->Checked;
            settings_=next;DialogResult=System::Windows::Forms::DialogResult::OK;Close();
        }catch(Exception^ error){error_->Text=error->Message;}
    }
}}
