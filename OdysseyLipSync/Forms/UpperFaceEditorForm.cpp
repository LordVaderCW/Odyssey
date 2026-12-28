#include "UpperFaceEditorForm.h"
#include "../UI/OdysseyUI.h"
using namespace System::IO;
using namespace System::Drawing;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Expressions;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Forms {
    namespace {
        NumericUpDown^ Number(double value,double maximum,int places)
        { auto input=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown(); input->DecimalPlaces=places; input->Maximum=Decimal(maximum); input->Value=Decimal(value); input->Increment=Decimal(.05); input->Width=85; return input; }
        void Labelled(FlowLayoutPanel^ panel,String^ label,Control^ control)
        { auto text=gcnew Label(); text->Text=label; text->AutoSize=true; text->Margin=Padding(6,7,2,0); panel->Controls->Add(text); panel->Controls->Add(control); }
    }
    UpperFaceEditorForm::UpperFaceEditorForm(Application::DocumentSession^ session)
    {
        session_=session; Text="MetaHuman eyes and eyebrows — OdysseyLipSync"; Size=Drawing::Size(1280,800); MinimumSize=Drawing::Size(1000,700); StartPosition=FormStartPosition::CenterScreen;
        auto split=gcnew OdysseyLipSync::UI::OdysseySplitContainer(); split->Size=Drawing::Size(1250,580); split->SplitterDistance=650; split->Panel1MinSize=400; split->Panel2MinSize=440; split->Dock=DockStyle::Fill;
        split->Panel1->Controls->Add(gcnew OdysseyLipSync::Controls::FacialPreviewControl(session_));
        auto tabs=gcnew OdysseyLipSync::UI::OdysseyTabControl(); tabs->Dock=DockStyle::Fill;
        auto controls=gcnew TabPage("Eye / eyebrow controls"); auto bones=gcnew TabPage("MetaHuman bone map"); tabs->TabPages->Add(controls); tabs->TabPages->Add(bones);
        grid_=gcnew OdysseyLipSync::UI::OdysseyGridView(); grid_->Dock=DockStyle::Fill; grid_->AllowUserToAddRows=false; grid_->AllowUserToDeleteRows=false; grid_->RowHeadersVisible=false;
        grid_->Columns->Add("Control","Expression control"); grid_->Columns->Add("L","Character L (0–1)"); grid_->Columns->Add("R","Character R (0–1)");
        grid_->Columns[0]->ReadOnly=true; grid_->Columns[0]->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;
        grid_->Columns[1]->Width=125; grid_->Columns[2]->Width=125;
        for each(String^ stem in MetaHumanFaceMap::ControlStems) grid_->Rows->Add(gcnew array<Object^>{stem,0.0,0.0});
        grid_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&UpperFaceEditorForm::PoseChanged); grid_->DataError+=gcnew DataGridViewDataErrorEventHandler(this,&UpperFaceEditorForm::InvalidCell);
        controls->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(grid_));
        auto map=gcnew OdysseyLipSync::UI::OdysseyGridView(); map->Dock=DockStyle::Fill; map->ReadOnly=true; map->AllowUserToAddRows=false; map->RowHeadersVisible=false;
        map->Columns->Add("Joint","MetaHuman joint"); map->Columns->Add("Role","Region"); map->Columns->Add("Controls","Related FDS controls (DNA determines deformation)");
        map->Columns[0]->Width=200; map->Columns[1]->Width=100; map->Columns[2]->Width=450;
        for each(auto bone in MetaHumanFaceMap::CreateProfile()->Bones) map->Rows->Add(gcnew array<Object^>{bone->Name,bone->Region,String::Join(", ",bone->Controls)});
        bones->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(map)); split->Panel2->Controls->Add(tabs);
        auto top=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); top->Dock=DockStyle::Top; top->Height=42;
        emotion_=gcnew OdysseyLipSync::UI::OdysseyComboBox(); emotion_->DropDownStyle=ComboBoxStyle::DropDownList; emotion_->DataSource=Enum::GetNames(FacialEmotion::typeid); emotion_->Width=150;
        intensity_=Number(.8,1,2); Labelled(top,"Preset",emotion_); Labelled(top,"Intensity",intensity_);
        auto ranges=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); ranges->Dock=DockStyle::Top; ranges->Height=42;
        start_=Number(session_->Position,86400,3); end_=Number(Math::Min(session_->Duration,session_->Position+4),86400,3); fade_=Number(.25,60,3);
        Labelled(ranges,"From (s)",start_); Labelled(ranges,"To (s)",end_); Labelled(ranges,"Transition (s)",fade_);
        loop_=gcnew OdysseyLipSync::UI::OdysseyCheckBox(); loop_->Text="Loop selected range"; loop_->AutoSize=true; ranges->Controls->Add(loop_);
        auto buttons=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); buttons->Dock=DockStyle::Bottom; buttons->Height=42;
        array<String^>^ labels=gcnew array<String^>{"Apply to range","Clear audition","Blink here","Undo","Redo","Save + export","Play / pause"};
        array<String^>^ actions=gcnew array<String^>{"apply","clear","blink","undo","redo","save","playpause"};
        for(int i=0;i<labels->Length;++i) { auto button=gcnew OdysseyLipSync::UI::OdysseyButton(); button->Text=labels[i]; button->Tag=actions[i]; button->AutoSize=true; button->Click+=gcnew EventHandler(this,&UpperFaceEditorForm::ButtonClick); buttons->Controls->Add(button); }
        auto wave=gcnew OdysseyLipSync::Controls::TimelineControl(session_,"Audio / expression timing",true); wave->Dock=DockStyle::Bottom; wave->Height=130;
        state_=gcnew Label(); state_->Dock=DockStyle::Bottom; state_->Height=40; state_->Padding=System::Windows::Forms::Padding(8);
        state_->Text="26 independent controls / 22 bone references. Presets are artistic choices. Apply records curves; Clear audition returns to playback.";
        Controls->Add(split); Controls->Add(ranges); Controls->Add(top); Controls->Add(wave); Controls->Add(buttons); Controls->Add(state_);
        emotion_->SelectedIndexChanged+=gcnew EventHandler(this,&UpperFaceEditorForm::PresetChanged); intensity_->ValueChanged+=gcnew EventHandler(this,&UpperFaceEditorForm::PresetChanged);
        commands_=gcnew Timer(); commands_->Interval=300; commands_->Tick+=gcnew EventHandler(this,&UpperFaceEditorForm::Tick); commands_->Start();
        FormClosing+=gcnew FormClosingEventHandler(this,&UpperFaceEditorForm::Closing);
    }
    UpperFaceEditorForm::~UpperFaceEditorForm() { delete commands_; session_->SetUpperFacePreview(nullptr); while(Controls->Count>0) delete Controls[0]; }
    Dictionary<String^,double>^ UpperFaceEditorForm::ReadPose()
    {
        auto pose=gcnew Dictionary<String^,double>();
        for each(DataGridViewRow^ row in grid_->Rows) for(int i=1;i<=2;++i)
        { double value=Convert::ToDouble(row->Cells[i]->Value,Globalization::CultureInfo::InvariantCulture); if(Double::IsNaN(value)||Double::IsInfinity(value)||value<0||value>1) throw gcnew ArgumentException("Eye/brow values must be from 0 to 1."); pose[safe_cast<String^>(row->Cells[0]->Value)+(i==1?"L":"R")]=value; }
        return pose;
    }
    void UpperFaceEditorForm::PresetChanged(Object^,EventArgs^)
    {
        auto pose=UpperFaceAuthoring::Preset(safe_cast<FacialEmotion>(Enum::Parse(FacialEmotion::typeid,safe_cast<String^>(emotion_->SelectedItem))),Decimal::ToDouble(intensity_->Value));
        updating_=true; try { for each(DataGridViewRow^ row in grid_->Rows) { String^ stem=safe_cast<String^>(row->Cells[0]->Value); row->Cells[1]->Value=pose[stem+"L"]; row->Cells[2]->Value=pose[stem+"R"]; } } finally { updating_=false; }
        session_->SetUpperFacePreview(pose); state_->Text="Audition: "+emotion_->Text+". Apply to range to record this expression.";
    }
    void UpperFaceEditorForm::PoseChanged(Object^,DataGridViewCellEventArgs^)
    { if(updating_)return; try { session_->SetUpperFacePreview(ReadPose()); state_->Text="Auditioning edited controls; apply to range to record."; } catch(Exception^ error) { state_->Text=error->Message; } }
    void UpperFaceEditorForm::InvalidCell(Object^,DataGridViewDataErrorEventArgs^ e) { e->ThrowException=false; state_->Text="Use numeric control values from 0 to 1."; }
    void UpperFaceEditorForm::AuthorPose()
    {
        if(session_->Animation==nullptr) throw gcnew InvalidOperationException("Select a dialogue with generated animation first.");
        auto pose=ReadPose(); String^ before=session_->Snapshot();
        UpperFaceAuthoring::Apply(session_->Animation,pose,Decimal::ToDouble(start_->Value),Decimal::ToDouble(end_->Value),Decimal::ToDouble(fade_->Value));
        if(session_->Project->Rig==nullptr) session_->Project->Rig=MetaHumanFaceMap::CreateProfile();
        session_->CommitProperties(before); session_->SetUpperFacePreview(nullptr); state_->Text="Authored eye/brow range. Speech, locked curves and keys outside the range retained.";
    }
    void UpperFaceEditorForm::Save()
    {
        if(session_->FilePath->Length==0 || session_->Animation==nullptr) throw gcnew InvalidOperationException("Save the project and generate animation first.");
        String^ directory=Path::GetDirectoryName(session_->FilePath); auto profile=MetaHumanFaceMap::CreateProfile();
        auto exported=gcnew FacialAnimation(); exported->Format="ofac"; exported->DialogueId=session_->Animation->DialogueId; exported->Duration=session_->Animation->Duration; exported->FramesPerSecond=session_->Animation->FramesPerSecond;
        for each(auto binding in profile->Bindings) for each(auto source in session_->Animation->Curves) if(source->Channel==binding->Source)
        { auto curve=gcnew FacialCurve(); curve->Channel=binding->Target; curve->Keys=source->Keys; curve->Manual=source->Manual; curve->Locked=source->Locked; exported->Curves->Add(curve); }
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory,"metahuman-upper-face-rig.json"),PerformanceResourceSerializer::WriteRig(profile));
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory,"metahuman-upper-face.json"),PerformanceResourceSerializer::WriteAnimation(exported));
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory,"recording-animation.json"),PerformanceResourceSerializer::WriteAnimation(session_->Animation));
        session_->Save(session_->FilePath); state_->Text="Saved project, combined animation, MetaHuman upper-face curves and bone map.";
    }
    void UpperFaceEditorForm::ButtonClick(Object^ sender,EventArgs^)
    { try { ExecuteCommand(safe_cast<String^>(safe_cast<Button^>(sender)->Tag)); } catch(Exception^ error) { state_->Text=error->Message; } }
    void UpperFaceEditorForm::ExecuteCommand(String^ command)
    {
        if(command=="apply") AuthorPose();
        else if(command=="clear") { session_->SetUpperFacePreview(nullptr); state_->Text="Playing authored curves."; }
        else if(command=="save") Save();
        else if(command=="playpause") session_->PlayPause();
        else if(command=="play") { if(!session_->IsPlaying) session_->PlayPause(); }
        else if(command=="pause") { if(session_->IsPlaying) session_->PlayPause(); }
        else if(command=="undo"||command=="redo") { auto audio=session_->Audio; if(command=="undo")session_->Undo();else session_->Redo(); session_->SetAudio(audio); session_->SetUpperFacePreview(nullptr); }
        else if(command=="blink")
        {
            if(session_->Animation==nullptr) throw gcnew InvalidOperationException("Generate animation first.");
            double start=session_->Position,end=Math::Min(start+.24,session_->Animation->Duration); auto pose=gcnew Dictionary<String^,double>(); pose["eyeBlinkL"]=1;pose["eyeBlinkR"]=1;
            String^ before=session_->Snapshot(); UpperFaceAuthoring::Apply(session_->Animation,pose,start,end,.1); session_->CommitProperties(before); session_->SetUpperFacePreview(nullptr); state_->Text="Authored bilateral blink at playhead.";
        }
        else if(command->StartsWith("preset ")) { if(!Enum::IsDefined(FacialEmotion::typeid,command->Substring(7))) throw gcnew ArgumentException("Unknown emotion."); emotion_->SelectedItem=command->Substring(7); PresetChanged(this,EventArgs::Empty); }
        else if(command=="loop on") loop_->Checked=true;
        else if(command=="loop off") loop_->Checked=false;
        else if(command->StartsWith("intensity ")) { intensity_->Value=Decimal::Parse(command->Substring(10),Globalization::CultureInfo::InvariantCulture); }
        else if(command->StartsWith("seek ")) session_->Seek(Double::Parse(command->Substring(5),Globalization::CultureInfo::InvariantCulture));
        else if(command->StartsWith("range ")) { auto parts=command->Substring(6)->Split(' '); if(parts->Length!=2)throw gcnew ArgumentException("Use range start end."); start_->Value=Decimal::Parse(parts[0],Globalization::CultureInfo::InvariantCulture);end_->Value=Decimal::Parse(parts[1],Globalization::CultureInfo::InvariantCulture); }
        else if(command=="capture") Capture(Path::Combine(Path::GetDirectoryName(session_->FilePath),"upper-face-preview.png"));
        else throw gcnew ArgumentException("Unknown expression command.");
    }
    void UpperFaceEditorForm::Capture(String^ path)
    { auto bitmap=gcnew Bitmap(Width,Height); try { DrawToBitmap(bitmap,Rectangle(0,0,Width,Height));bitmap->Save(path,Imaging::ImageFormat::Png); } finally { delete bitmap; } }
    void UpperFaceEditorForm::Tick(Object^,EventArgs^)
    {
        if(session_->FilePath->Length==0)return;
        String^ directory=Path::GetDirectoryName(session_->FilePath); String^ path=Path::Combine(directory,"expression.command");
        try
        {
            if(loop_->Checked && session_->IsPlaying && session_->Position>=Decimal::ToDouble(end_->Value) && end_->Value>start_->Value) session_->Seek(Decimal::ToDouble(start_->Value));
            if(File::Exists(path)) { String^ command=File::ReadAllText(path)->Trim();File::Delete(path);ExecuteCommand(command); }
            auto sampled=MetaHumanFaceMap::Evaluate(session_->Animation,session_->Position,session_->UpperFacePreview);
            File::WriteAllText(Path::Combine(directory,"expression-status.txt"),"Position: "+session_->Position.ToString("F3",Globalization::CultureInfo::InvariantCulture)+"\r\nPlaying: "+session_->IsPlaying+"\r\nAudition: "+(session_->UpperFacePreview!=nullptr)+"\r\nInner brow L: "+sampled["CTRL_expressions_browRaiseInL"]+"\r\nBlink L: "+sampled["CTRL_expressions_eyeBlinkL"]+"\r\n"+state_->Text);
        }
        catch(Exception^ error) { state_->Text=error->Message; }
    }
    void UpperFaceEditorForm::Closing(Object^,FormClosingEventArgs^) { session_->SetUpperFacePreview(nullptr); }
}}
