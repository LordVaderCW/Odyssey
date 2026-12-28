#include "../UI/OdysseyUI.h"
#include "AnimationGenerationForm.h"
using namespace Odyssey::Classes::Systems::Dialogue::Phonetics;
namespace OdysseyLipSync { namespace Forms {
    GenerationCurvePreview::GenerationCurvePreview(){SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);BackColor=UI::OdysseyThemeManager::Palette->Panel;Dock=DockStyle::Fill;Caption="Source track preview";}
    void GenerationCurvePreview::DrawSeries(Graphics^ g,array<double>^ values,Rectangle area,Color color)
    {
        if(values==nullptr||values->Length<2)return;auto points=gcnew array<PointF>(values->Length);
        for(int i=0;i<values->Length;++i)points[i]=PointF(static_cast<float>(area.Left+i*area.Width/(values->Length-1.0)),static_cast<float>(area.Bottom-values[i]*area.Height));
        auto saved=g->Save();g->SetClip(area);auto pen=gcnew Pen(color,1.8f);g->DrawLines(pen,points);delete pen;g->Restore(saved);
    }
    void GenerationCurvePreview::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e);auto g=e->Graphics;g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
        for(int row=0;row<2;++row){Rectangle area(40,40+row*(Height/2),Math::Max(1,Width-62),Math::Max(1,Height/2-72));
            g->DrawString(row==0?"TRANSITION  /  normalized time":Caption,Font,UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->Text),16.0f,static_cast<float>(area.Top-28));
            for(int i=0;i<=4;++i){float x=static_cast<float>(area.Left+area.Width*i/4.0),y=static_cast<float>(area.Bottom-area.Height*i/4.0);g->DrawLine(UI::OdysseyDrawing::Pen(UI::OdysseyThemeManager::Palette->Grid),x,static_cast<float>(area.Top),x,static_cast<float>(area.Bottom));g->DrawLine(UI::OdysseyDrawing::Pen(UI::OdysseyThemeManager::Palette->Grid),static_cast<float>(area.Left),y,static_cast<float>(area.Right),y);g->DrawString((i*.25).ToString("0.##"),Font,UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->Muted),3.0f,y-7);}
            if(row==0)DrawSeries(g,Transition,area,UI::OdysseyThemeManager::Palette->Accent);else{DrawSeries(g,Original,area,UI::OdysseyThemeManager::Palette->Muted);DrawSeries(g,Source,area,UI::OdysseyThemeManager::Palette->Warning);}
        }
    }
    void AnimationGenerationForm::AddRow(TableLayoutPanel^ grid,String^ name,Control^ control)
    {
        int row=grid->RowCount++;grid->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,38));auto label=gcnew Label();label->Text=name;label->Dock=DockStyle::Fill;label->TextAlign=ContentAlignment::MiddleLeft;grid->Controls->Add(label,0,row);control->Dock=DockStyle::Fill;control->Margin=System::Windows::Forms::Padding(3,7,3,5);grid->Controls->Add(control,1,row);
    }
    NumericUpDown^ AnimationGenerationForm::Number(TableLayoutPanel^ grid,String^ name,double value,double min,double max,int decimals)
    {
        auto n=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();n->Minimum=Decimal(min);n->Maximum=Decimal(max);n->DecimalPlaces=decimals;n->Increment=Decimal(decimals==0?5.0:decimals==4?.0005:.05);n->Value=Decimal(value);n->BackColor=UI::OdysseyThemeManager::Palette->Panel;n->ForeColor=UI::OdysseyThemeManager::Palette->Text;n->ValueChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);AddRow(grid,name,n);return n;
    }
    ComboBox^ AnimationGenerationForm::Choice(TableLayoutPanel^ grid,String^ name,array<String^>^ choices,int selected)
    {
        auto c=gcnew OdysseyLipSync::UI::OdysseyComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;c->Items->AddRange(choices);c->SelectedIndex=selected;c->BackColor=UI::OdysseyThemeManager::Palette->Panel;c->ForeColor=UI::OdysseyThemeManager::Palette->Text;c->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);AddRow(grid,name,c);return c;
    }
    AnimationGenerationForm::AnimationGenerationForm(Application::ProductionManifest^ manifest,FacialAnimation^ animation,PhonemeResource^ phonemes)
    {
        if(phonemes!=nullptr){phonemes_=gcnew PhonemeResource();phonemes_->DialogueId=phonemes->DialogueId;phonemes_->Language=phonemes->Language;phonemes_->Provider=phonemes->Provider;phonemes_->Estimated=phonemes->Estimated;for each(auto phone in phonemes->Items){auto copy=gcnew TimedPhoneme();copy->Symbol=phone->Symbol;copy->Start=phone->Start;copy->End=phone->End;copy->Ipa=phone->Ipa;copy->Word=phone->Word;copy->Confidence=phone->Confidence;copy->Manual=phone->Manual;phonemes_->Items->Add(copy);}}
        Text="Animation generation";ClientSize=Drawing::Size(1040,700);MinimumSize=Drawing::Size(950,650);StartPosition=FormStartPosition::CenterParent;BackColor=UI::OdysseyThemeManager::Palette->Background;ForeColor=UI::OdysseyThemeManager::Palette->Text;Font=gcnew Drawing::Font("Segoe UI",9);MinimizeBox=false;
        auto title=gcnew Label();title->Text="SOURCE ANIMATION   /   shape the keys before rig processing";title->Dock=DockStyle::Top;title->Height=48;title->Padding=System::Windows::Forms::Padding(16,14,0,0);Controls->Add(title);
        auto footer=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();footer->Dock=DockStyle::Bottom;footer->Height=48;footer->FlowDirection=FlowDirection::RightToLeft;footer->Padding=System::Windows::Forms::Padding(8);Controls->Add(footer);
        auto cancel=gcnew OdysseyLipSync::UI::OdysseyButton();cancel->Text="Cancel";cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;footer->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyLipSync::UI::OdysseyButton();save->Text="Save settings";save->Width=120;save->DialogResult=System::Windows::Forms::DialogResult::OK;footer->Controls->Add(save);AcceptButton=save;
        auto reset=gcnew OdysseyLipSync::UI::OdysseyButton();reset->Text="Reset";reset->Click+=gcnew EventHandler(this,&AnimationGenerationForm::Reset);footer->Controls->Add(reset);
        auto body=gcnew OdysseyLipSync::UI::OdysseySplitContainer();body->Dock=DockStyle::Fill;body->FixedPanel=FixedPanel::Panel1;body->Size=Drawing::Size(1000,524);body->SplitterDistance=370;body->Panel1MinSize=350;body->Panel2MinSize=400;Controls->Add(body);body->BringToFront();auto settingsScroll=gcnew OdysseyLipSync::UI::OdysseyPanel();settingsScroll->Dock=DockStyle::Fill;settingsScroll->Padding=System::Windows::Forms::Padding(14,0,14,0);settingsScroll->AutoScroll=true;body->Panel1->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(settingsScroll));
        auto grid=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();grid->Dock=DockStyle::Top;grid->AutoSize=true;grid->ColumnCount=2;grid->RowCount=0;grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,55));grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,45));settingsScroll->Controls->Add(grid);
        auto settings=manifest->GenerationSettings==nullptr?gcnew CurveGenerationSettings():manifest->GenerationSettings;
        sourceSettings_=settings->Copy();
        lead_=Number(grid,"Mouth preparation (ms)",manifest->AnticipationSeconds*1000,0,200,0);
        rate_=Choice(grid,"Frame rate",gcnew array<String^>{"60 FPS","30 FPS"},manifest->FramesPerSecond==30?1:0);
        mode_=Choice(grid,"Interpolation",Enum::GetNames(FacialInterpolation::typeid),static_cast<int>(manifest->GenerationInterpolation));
        reduction_=Number(grid,"Key fitting tolerance",settings->ReductionTolerance,0,.02,4);
        custom_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();custom_->Text="Custom handles";custom_->Checked=settings->CustomBezier;custom_->CheckedChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);AddRow(grid,"Bezier",custom_);
        outWeight_=Number(grid,"Outgoing weight",settings->OutWeight,.001,1,3);inWeight_=Number(grid,"Incoming weight",settings->InWeight,.001,1,3);
        outSlope_=Number(grid,"Outgoing slope",settings->OutSlope,0,3,2);inSlope_=Number(grid,"Incoming slope",settings->InSlope,0,3,2);
        tracks_=gcnew List<FacialCurve^>();if(animation!=nullptr)for each(auto curve in animation->Curves)if(!curve->RigBaked)tracks_->Add(FacialAnimationGenerator::Copy(curve));
        auto names=gcnew List<String^>();for each(auto curve in tracks_)names->Add(curve->Channel+(curve->Manual||curve->Locked?" (preserved)":""));if(names->Count==0){if(phonemes_!=nullptr){auto sample=gcnew FacialCurve();sample->Channel="jawOpen";tracks_->Add(sample);names->Add("jawOpen");}else names->Add("Sample pulse");}track_=Choice(grid,"Preview track",names->ToArray(),0);
        auto help=gcnew Label();help->AutoSize=true;help->MaximumSize=Drawing::Size(325,0);help->Text="Tolerance 0 retains every source key. Higher values fit fewer keys while retaining contacts and extrema.\n\nBezier weights are fractions of segment time; slopes are relative to the segment rise.\n\nGray: existing curve. Gold: proposed source fit. Manual and locked tracks stay unchanged.\n\nSave, then choose Create animation to apply. Audio and subtitle timing stay unchanged.";int row=grid->RowCount++;grid->Controls->Add(help,0,row);grid->SetColumnSpan(help,2);
        preview_=gcnew GenerationCurvePreview();body->Panel2->Controls->Add(preview_);state_=gcnew Label();state_->Dock=DockStyle::Bottom;state_->Height=28;body->Panel2->Controls->Add(state_);
        worker_=gcnew BackgroundWorker();worker_->DoWork+=gcnew DoWorkEventHandler(this,&AnimationGenerationForm::Sample);worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&AnimationGenerationForm::Sampled);
        debounce_=gcnew System::Windows::Forms::Timer();debounce_->Interval=60;debounce_->Tick+=gcnew EventHandler(this,&AnimationGenerationForm::StartPreview);ready_=true;Changed(nullptr,EventArgs::Empty);
    }
    CurveGenerationSettings^ AnimationGenerationForm::Settings::get(){auto s=sourceSettings_->Copy();s->ReductionTolerance=Decimal::ToDouble(reduction_->Value);s->InWeight=Decimal::ToDouble(inWeight_->Value);s->OutWeight=Decimal::ToDouble(outWeight_->Value);s->InSlope=Decimal::ToDouble(inSlope_->Value);s->OutSlope=Decimal::ToDouble(outSlope_->Value);s->CustomBezier=custom_->Checked;return s;}
    void AnimationGenerationForm::Changed(Object^,EventArgs^){if(!ready_)return;++revision_;pending_=true;bool bezier=Interpolation==FacialInterpolation::Bezier;custom_->Enabled=bezier;for each(Control^ n in gcnew array<Control^>{inWeight_,outWeight_,inSlope_,outSlope_})n->Enabled=bezier&&custom_->Checked;state_->Text="Updating preview...";debounce_->Stop();debounce_->Start();}
    void AnimationGenerationForm::StartPreview(Object^,EventArgs^)
    {
        debounce_->Stop();if(closed_||!pending_||worker_->IsBusy)return;pending_=false;FacialCurve^ source=nullptr;if(track_->SelectedIndex<tracks_->Count)source=FacialAnimationGenerator::Copy(tracks_[track_->SelectedIndex]);
        UI::OdysseyUiDispatcher::StartWorker(worker_,gcnew array<Object^>{revision_,Interpolation,Settings,source,phonemes_,Anticipation,FrameRate});
    }
    void AnimationGenerationForm::Sample(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<Object^>^>(e->Argument);auto mode=safe_cast<FacialInterpolation>(args[1]);auto settings=safe_cast<CurveGenerationSettings^>(args[2]);auto source=safe_cast<FacialCurve^>(args[3]);
        auto transition=gcnew FacialCurve();auto first=gcnew FacialKey();auto last=gcnew FacialKey();last->Time=1;last->Value=1;transition->Keys->Add(first);transition->Keys->Add(last);FacialAnimationGenerator::ConfigureCurve(transition,mode,settings);
        if(source==nullptr){source=FacialAnimationGenerator::Copy(transition);auto end=gcnew FacialKey();end->Time=2;source->Keys->Add(end);}
        auto proposed=FacialAnimationGenerator::Copy(source);auto phones=safe_cast<PhonemeResource^>(args[4]);
        if(phones!=nullptr&&!source->Manual&&!source->Locked){auto generated=FacialAnimationGenerator::Generate(phones,safe_cast<int>(args[6]),1.0,nullptr,safe_cast<double>(args[5]),mode,settings);bool found=false;for each(auto curve in generated->Curves)if(curve->Channel==source->Channel){proposed=curve;found=true;break;}if(!found)FacialAnimationGenerator::ConfigureCurve(proposed,mode,settings);}else FacialAnimationGenerator::ConfigureCurve(proposed,mode,settings);
        double duration=source->Keys->Count>0?Math::Max(.001,source->Keys[source->Keys->Count-1]->Time):1;
        if(proposed->Keys->Count>0)duration=Math::Max(duration,proposed->Keys[proposed->Keys->Count-1]->Time);
        auto a=gcnew array<double>(600);auto b=gcnew array<double>(600);auto c=gcnew array<double>(600);for(int i=0;i<600;++i){double t=i/599.0;a[i]=transition->Evaluate(t);b[i]=proposed->Evaluate(t*duration);c[i]=source->Evaluate(t*duration);}
        e->Result=gcnew array<Object^>{args[0],a,b,c,source->Keys->Count,proposed->Keys->Count,duration,source->Manual||source->Locked};
    }
    void AnimationGenerationForm::Sampled(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closed_||IsDisposed)return;if(e->Error!=nullptr)state_->Text="Preview failed: "+e->Error->Message;else{auto r=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(r[0])==revision_){preview_->Transition=safe_cast<array<double>^>(r[1]);preview_->Source=safe_cast<array<double>^>(r[2]);preview_->Original=safe_cast<array<double>^>(r[3]);preview_->Caption=String::Format("{0}  /  0–{1:F2} s",track_->Text,r[6]);state_->Text=String::Format("{0} → {1} source keys{2}",r[4],r[5],safe_cast<bool>(r[7])?"  •  manual / locked track preserved":"");preview_->Invalidate();}}StartPreview(nullptr,EventArgs::Empty);
    }
    void AnimationGenerationForm::Reset(Object^,EventArgs^){ready_=false;sourceSettings_=gcnew CurveGenerationSettings();lead_->Value=80;rate_->SelectedIndex=0;mode_->SelectedIndex=static_cast<int>(FacialInterpolation::AutoClamped);reduction_->Value=Decimal(.0025);custom_->Checked=false;inWeight_->Value=Decimal(1.0/3);outWeight_->Value=Decimal(1.0/3);inSlope_->Value=0;outSlope_->Value=0;ready_=true;Changed(nullptr,EventArgs::Empty);}
    void AnimationGenerationForm::OnFormClosed(FormClosedEventArgs^ e){closed_=true;debounce_->Stop();Form::OnFormClosed(e);}
    AnimationGenerationForm::~AnimationGenerationForm(){closed_=true;if(debounce_!=nullptr){debounce_->Stop();delete debounce_;debounce_=nullptr;}}
}}
