#include "../UI/OdysseyUI.h"
#include "AnimationGenerationForm.h"
using namespace Odyssey::Classes::Systems::Dialogue::Phonetics;
using namespace OdysseyLipSync::UI;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Forms {
    GenerationCurvePreview::GenerationCurvePreview(){
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
        BackColor=OdysseyThemeManager::Palette->Panel;Dock=DockStyle::Fill;
        AccessibleName="Track comparison";current_=true;candidate_=true;hover_=-1;span_=1;duration_=1;
    }
    Rectangle GenerationCurvePreview::Plot(){
        int x=OdysseyThemeManager::Scale(this,42),y=OdysseyThemeManager::Scale(this,13);
        return Rectangle(x,y,Math::Max(1,Width-x-2*y),Math::Max(1,Height-y-OdysseyThemeManager::Scale(this,53)));
    }
    void GenerationCurvePreview::ClearSamples(){before_=nullptr;after_=nullptr;Invalidate();}
    void GenerationCurvePreview::OnResize(EventArgs^ e){Control::OnResize(e);ClearSamples();}
    void GenerationCurvePreview::SetCurves(FacialCurve^ original,FacialCurve^ proposed,double duration){
        bool fit=span_>=duration_||original_==nullptr||original_->Channel!=original->Channel;
        original_=original;proposed_=proposed;duration_=Math::Max(.001,duration);
        if(fit)Fit();else View(offset_,span_);
    }
    void GenerationCurvePreview::ShowSeries(bool current,bool proposed){
        current_=current;candidate_=proposed;Invalidate();
    }
    void GenerationCurvePreview::View(double start,double span){
        span_=Math::Min(duration_,Math::Max(.05,span));
        offset_=Math::Max(0.,Math::Min(duration_-span_,start));ClearSamples();
    }
    void GenerationCurvePreview::Fit(){View(0,duration_);}
    void GenerationCurvePreview::OnMouseWheel(MouseEventArgs^ e){
        if((ModifierKeys&Keys::Control)!=Keys::Control){Control::OnMouseWheel(e);return;}
        auto r=Plot();double anchor=Math::Max(0.,Math::Min(1.,(e->X-r.Left)/(double)r.Width));
        double next=Math::Min(duration_,Math::Max(.05,span_*Math::Pow(1.35,-e->Delta/120.)));
        View(offset_+anchor*(span_-next),next);
        auto handled=dynamic_cast<HandledMouseEventArgs^>(e);if(handled!=nullptr)handled->Handled=true;
    }
    void GenerationCurvePreview::OnMouseDown(MouseEventArgs^ e){
        Control::OnMouseDown(e);Focus();
        if(e->Button!=System::Windows::Forms::MouseButtons::Middle)return;
        if(e->Clicks==2){Fit();return;}
        panning_=true;Capture=true;anchor_=e->X;panStart_=offset_;Cursor=Cursors::SizeWE;
    }
    void GenerationCurvePreview::OnMouseUp(MouseEventArgs^ e){if(panning_)Capture=false;Control::OnMouseUp(e);}
    void GenerationCurvePreview::OnMouseCaptureChanged(EventArgs^ e){
        if(!Capture){panning_=false;Cursor=Cursors::Default;}Control::OnMouseCaptureChanged(e);
    }
    void GenerationCurvePreview::OnMouseMove(MouseEventArgs^ e){
        Control::OnMouseMove(e);auto r=Plot();
        if(panning_)View(panStart_+(anchor_-e->X)*span_/r.Width,span_);
        int x=r.Contains(e->Location)?e->X:-1;if(x!=hover_){hover_=x;Invalidate();}
    }
    void GenerationCurvePreview::OnMouseLeave(EventArgs^ e){Control::OnMouseLeave(e);hover_=-1;Invalidate();}
    array<PointF>^ GenerationCurvePreview::SampleLine(FacialCurve^ curve,Rectangle plot){
        // Include subpixel extrema between sampled positions, even at full-clip zoom.
        auto points=gcnew List<PointF>(plot.Width+1);auto keys=curve->Keys;int k=0;
        while(k<keys->Count&&keys[k]->Time<=offset_)++k;
        for(int i=0;i<=plot.Width;++i){
            double time=offset_+span_*i/plot.Width;
            while(k<keys->Count&&keys[k]->Time<=time){
                auto key=keys[k++];
                points->Add(PointF((float)(plot.Left+plot.Width*(key->Time-offset_)/span_),(float)(plot.Bottom-key->Value*plot.Height)));
            }
            points->Add(PointF((float)(plot.Left+i),(float)(plot.Bottom-curve->Evaluate(time)*plot.Height)));
        }
        return points->ToArray();
    }
    void GenerationCurvePreview::OnPaint(PaintEventArgs^ e){
        auto g=e->Graphics;auto p=OdysseyThemeManager::Palette;g->Clear(p->Panel);
        if(Width<120||Height<80||original_==nullptr)return;
        auto r=Plot();auto grid=OdysseyDrawing::Pen(p->Grid);
        for(int i=0;i<=4;++i){
            int y=r.Bottom-r.Height*i/4;g->DrawLine(grid,r.Left,y,r.Right,y);
            TextRenderer::DrawText(g,(i*.25).ToString("0.##"),Font,Rectangle(0,y-12,r.Left-4,24),p->Muted,TextFormatFlags::Right|TextFormatFlags::VerticalCenter);
        }
        int divisions=Math::Max(2,r.Width/OdysseyThemeManager::Scale(this,96));
        for(int i=0;i<=divisions;++i){
            int x=r.Left+r.Width*i/divisions;g->DrawLine(grid,x,r.Top,x,r.Bottom);
            auto label=(offset_+span_*i/divisions).ToString(span_<1?"F3":"F2")+" s";
            TextRenderer::DrawText(g,label,Font,Rectangle(Math::Max(0,Math::Min(Width-96,x-48)),r.Bottom+3,96,Font->Height+4),p->Muted,TextFormatFlags::HorizontalCenter);
        }
        if(before_==nullptr)before_=SampleLine(original_,r);
        if(after_==nullptr)after_=SampleLine(proposed_,r);
        auto saved=g->Save();auto oldPen=gcnew Pen(p->Muted,2.2f);auto newPen=gcnew Pen(p->Warning,1.6f);
        try{
            g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
            if(current_)g->DrawLines(oldPen,before_);
            if(candidate_)g->DrawLines(newPen,after_);
        }finally{delete oldPen;delete newPen;g->Restore(saved);}
        String^ readout="Ctrl + wheel to zoom     Middle-drag to pan";
        if(hover_>=r.Left&&hover_<=r.Right){
            double time=offset_+(hover_-r.Left)*span_/r.Width;
            g->DrawLine(OdysseyDrawing::Pen(p->Accent),hover_,r.Top,hover_,r.Bottom);
            readout=time.ToString("F3")+" s";
            for(int i=0;i<2;++i){
                if(i==0?!current_:!candidate_)continue;
                double v=(i==0?original_:proposed_)->Evaluate(time);
                readout+=(i==0?"     Current  ":"     Proposed  ")+v.ToString("F3");
                g->FillEllipse(OdysseyDrawing::Brush(i==0?p->Muted:p->Warning),hover_-3,r.Bottom-(int)Math::Round(v*r.Height)-3,7,7);
            }
        }
        TextRenderer::DrawText(g,readout,Font,Rectangle(0,Height-Font->Height-6,Width,Font->Height+4),p->Text,TextFormatFlags::HorizontalCenter|TextFormatFlags::SingleLine);
    }
    static OdysseyTableLayoutPanel^ Grid(int columns){
        auto grid=gcnew OdysseyTableLayoutPanel();grid->Dock=DockStyle::Fill;
        grid->Margin=System::Windows::Forms::Padding(0);grid->ColumnCount=columns;grid->RowCount=0;return grid;
    }
    static int Row(TableLayoutPanel^ grid,int height){
        int row=grid->RowCount++;grid->RowStyles->Add(gcnew RowStyle(height?SizeType::Absolute:SizeType::Percent,height?(float)height:100.f));return row;
    }
    static void Place(TableLayoutPanel^ grid,Control^ item,int height){
        grid->Controls->Add(item,0,Row(grid,height));grid->SetColumnSpan(item,grid->ColumnCount);
    }
    static OdysseyButton^ ActionButton(String^ text,int width){
        auto b=gcnew OdysseyButton();b->Text=text;b->Width=width;b->AccessibleName=text;
        return b;
    }
    static Label^ Line(String^ text){
        auto label=gcnew Label();label->Text=text;label->TextAlign=ContentAlignment::MiddleLeft;
        label->Dock=DockStyle::Fill;label->AutoEllipsis=true;return label;
    }
    void AnimationGenerationForm::AddRow(TableLayoutPanel^ grid,String^ name,Control^ control){
        int row=Row(grid,33);
        auto label=Line(name);control->AccessibleName=name;grid->Controls->Add(label,0,row);
        auto slot=gcnew OdysseyPanel();slot->Margin=System::Windows::Forms::Padding(3,4,3,3);slot->Dock=DockStyle::Fill;
        control->Width=OdysseyThemeManager::Scale(this,146);
        control->Dock=DockStyle::Right;slot->Controls->Add(control);grid->Controls->Add(slot,1,row);
    }
    NumericUpDown^ AnimationGenerationForm::Number(TableLayoutPanel^ grid,String^ name,double value,double min,double max,int decimals){
        auto n=gcnew OdysseyNumericUpDown();n->Minimum=Decimal(min);n->Maximum=Decimal(max);
        n->Height=OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->FieldHeight);
        n->DecimalPlaces=decimals;n->Increment=Decimal(decimals==0?5.0:.0005);n->Value=Decimal(value);
        n->ValueChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);AddRow(grid,name,n);return n;
    }
    static OdysseyComboBox^ Choice(array<String^>^ choices,int selected){
        auto c=gcnew OdysseyComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;
        c->Items->AddRange(choices);c->SelectedIndex=selected;return c;
    }
    static CheckBox^ Legend(TableLayoutPanel^ grid,String^ title,Color color,Label^% count){
        auto line=Grid(3);line->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,24));
        line->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        line->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,120));
        Row(line,28);Place(grid,line,28);
        auto swatch=gcnew Label();swatch->Size=Drawing::Size(16,4);swatch->Anchor=AnchorStyles::None;swatch->BackColor=color;
        line->Controls->Add(swatch,0,0);
        auto box=gcnew OdysseyCheckBox();box->Text=title;box->Checked=true;box->Dock=DockStyle::Fill;
        line->Controls->Add(box,1,0);count=Line("");count->TextAlign=ContentAlignment::MiddleRight;line->Controls->Add(count,2,0);
        return box;
    }
    AnimationGenerationForm::AnimationGenerationForm(Application::ProductionManifest^ manifest,FacialAnimation^ animation,PhonemeResource^ phonemes)
    {
        if(phonemes!=nullptr){
            phonemes_=gcnew PhonemeResource();phonemes_->DialogueId=phonemes->DialogueId;phonemes_->Language=phonemes->Language;
            phonemes_->Provider=phonemes->Provider;phonemes_->Estimated=phonemes->Estimated;
            for each(auto phone in phonemes->Items){
                auto copy=gcnew TimedPhoneme();copy->Symbol=phone->Symbol;copy->Start=phone->Start;copy->End=phone->End;
                copy->Ipa=phone->Ipa;copy->Word=phone->Word;copy->Confidence=phone->Confidence;phonemes_->Items->Add(copy);
            }
        }
        SuspendLayout();
        Text="Animation Generation";StartPosition=FormStartPosition::CenterParent;MinimizeBox=false;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
        ClientSize=Drawing::Size(1000,616);MinimumSize=SizeFromClientSize(Drawing::Size(870,568));
        Font=OdysseyThemeManager::Font;tips_=gcnew OdysseyToolTip();
        originalSettings_=manifest->GenerationSettings==nullptr?gcnew CurveGenerationSettings():manifest->GenerationSettings->Copy();
        originalMode_=manifest->GenerationInterpolation;originalRate_=manifest->FramesPerSecond;originalLead_=manifest->AnticipationSeconds;
        auto main=Grid(2);main->Padding=System::Windows::Forms::Padding(10,10,10,6);
        main->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,342));main->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        Row(main,0);Row(main,42);Controls->Add(main);
        auto left=Grid(2);left->Margin=System::Windows::Forms::Padding(0,0,12,0);
        left->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));left->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,152));
        main->Controls->Add(left,0,0);
        Place(left,gcnew OdysseyPanelTitle("Facial articulation"),26);
        rate_=Choice(gcnew array<String^>{"60 FPS","30 FPS"},originalRate_==30?1:0);
        AddRow(left,"Frame rate",rate_);rate_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);
        lead_=Number(left,"Speech lead (ms)",originalLead_*1000,0,200,0);
        reduction_=Number(left,"Fitting tolerance",originalSettings_->ReductionTolerance,0,.02,4);
        tips_->SetToolTip(rate_,"Sets the number of animation frames per second.");
        tips_->SetToolTip(lead_,"Moves the mouth before the sound starts.");
        tips_->SetToolTip(reduction_,"Higher values keep fewer keys.");
        Row(left,8);
        Place(left,gcnew OdysseyPanelTitle("Interpolation"),26);
        editor_=gcnew OdysseyLipSync::Controls::SpeechCurveEditor(true);
        editor_->Bind(originalSettings_->Transition(originalMode_));
        editor_->Changed+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);
        editor_->Margin=System::Windows::Forms::Padding(0,3,0,3);Place(left,editor_,186);
        Row(left,8);
        Place(left,gcnew OdysseyPanelTitle("Track comparison"),26);
        tracks_=gcnew List<FacialCurve^>();
        if(animation!=nullptr)for each(auto curve in animation->Curves)if(!curve->RigBaked)tracks_->Add(FacialAnimationGenerator::Copy(curve));
        auto names=gcnew List<String^>();
        for each(auto curve in tracks_)names->Add(curve->Channel);
        if(names->Count==0){
            if(phonemes_!=nullptr){auto sample=gcnew FacialCurve();sample->Channel="jawOpen";tracks_->Add(sample);names->Add("jawOpen");}
            else names->Add("Sample pulse");
        }
        track_=Choice(names->ToArray(),0);track_->AccessibleName="Preview track";track_->Dock=DockStyle::Fill;
        track_->Margin=System::Windows::Forms::Padding(3,6,3,4);Place(left,track_,36);
        track_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGenerationForm::Changed);
        tips_->SetToolTip(track_,"Choose a track to preview.");
        current_=Legend(left,"Current",OdysseyThemeManager::Palette->Muted,currentCount_);
        proposed_=Legend(left,"Proposed",OdysseyThemeManager::Palette->Warning,proposedCount_);
        current_->CheckedChanged+=gcnew EventHandler(this,&AnimationGenerationForm::ToggleSeries);
        proposed_->CheckedChanged+=gcnew EventHandler(this,&AnimationGenerationForm::ToggleSeries);
        tips_->SetToolTip(current_,"Show the existing animation.");
        tips_->SetToolTip(proposed_,"Show what these settings would generate.");
        state_=Line("");state_->TextAlign=ContentAlignment::TopLeft;state_->Margin=System::Windows::Forms::Padding(4,5,2,0);Place(left,state_,0);
        auto right=Grid(1);main->Controls->Add(right,1,0);
        graphTitle_=gcnew OdysseyPanelTitle("Transition curve");Place(right,graphTitle_,26);
        auto graph=editor_->Graph;graph->ShowTimeScale=true;
        graph->Margin=System::Windows::Forms::Padding(4,4,4,8);Place(right,graph,0);
        trackTitle_=gcnew OdysseyPanelTitle("Track preview");Place(right,trackTitle_,26);
        auto plotRow=Grid(1);Place(right,plotRow,0);
        preview_=gcnew GenerationCurvePreview();preview_->Margin=System::Windows::Forms::Padding(0);
        Place(plotRow,preview_,0);
        auto fit=ActionButton("Fit",60);fit->CompactHeight=true;fit->MinimumSize=Drawing::Size(50,24);fit->Height=24;
        fit->Anchor=AnchorStyles::Bottom|AnchorStyles::Right;fit->Location=Point(preview_->Width-fit->Width-2,preview_->Height-25);
        fit->Click+=gcnew EventHandler(this,&AnimationGenerationForm::FitTrack);tips_->SetToolTip(fit,"Show the whole clip.");
        preview_->Controls->Add(fit);
        auto footer=Grid(5);footer->Padding=System::Windows::Forms::Padding(0,6,0,0);
        main->Controls->Add(footer,0,1);main->SetColumnSpan(footer,2);
        for each(int width in gcnew array<int>{108,82,0,88,132})
            footer->ColumnStyles->Add(gcnew ColumnStyle(width?SizeType::Absolute:SizeType::Percent,width?(float)width:100.f));
        Row(footer,34);
        auto reset=ActionButton("Defaults",100);reset->Click+=gcnew EventHandler(this,&AnimationGenerationForm::Reset);
        tips_->SetToolTip(reset,"Use the default articulation settings.");footer->Controls->Add(reset,0,0);
        revert_=ActionButton("Revert",74);revert_->Click+=gcnew EventHandler(this,&AnimationGenerationForm::Reset);
        tips_->SetToolTip(revert_,"Restore the settings you opened with.");footer->Controls->Add(revert_,1,0);
        auto note=Line("Use Create Animation to apply saved settings.");note->TextAlign=ContentAlignment::MiddleCenter;
        footer->Controls->Add(note,2,0);
        auto cancel=ActionButton("Cancel",80);cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;
        footer->Controls->Add(cancel,3,0);CancelButton=cancel;
        auto save=ActionButton("Save settings",124);save->Primary=true;save->DialogResult=System::Windows::Forms::DialogResult::OK;
        footer->Controls->Add(save,4,0);AcceptButton=save;
        worker_=gcnew BackgroundWorker();worker_->DoWork+=gcnew DoWorkEventHandler(this,&AnimationGenerationForm::Sample);
        worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&AnimationGenerationForm::Sampled);
        debounce_=gcnew System::Windows::Forms::Timer();debounce_->Interval=80;
        debounce_->Tick+=gcnew EventHandler(this,&AnimationGenerationForm::StartPreview);
        OdysseyThemeManager::Apply(this);ResumeLayout(true);ready_=true;Changed(nullptr,EventArgs::Empty);
    }
    CurveGenerationSettings^ AnimationGenerationForm::Settings::get(){
        auto s=originalSettings_->Copy();s->ReductionTolerance=Decimal::ToDouble(reduction_->Value);
        s->SetTransition(editor_->Settings);return s;
    }
    void AnimationGenerationForm::ToggleSeries(Object^ sender,EventArgs^){
        if(!current_->Checked&&!proposed_->Checked){
            (sender==current_?proposed_:current_)->Checked=true;
        }
        preview_->ShowSeries(current_->Checked,proposed_->Checked);
    }
    void AnimationGenerationForm::FitTrack(Object^,EventArgs^){preview_->Fit();}
    void AnimationGenerationForm::Changed(Object^ sender,EventArgs^){
        if(!ready_)return;
        ++revision_;pending_=true;
        auto mode=Interpolation;graphTitle_->Detail=editor_->Settings->CustomBezier&&mode==FacialInterpolation::Bezier?"Custom":mode.ToString();
        revert_->Enabled=FrameRate!=originalRate_||Anticipation!=originalLead_||Interpolation!=originalMode_||!Settings->Matches(originalSettings_);
        if(sender==track_||preview_->Transition==nullptr){
            trackTitle_->Text=track_->Text;trackTitle_->Detail="";currentCount_->Text="";proposedCount_->Text="";
            preview_->Visible=false;
        }
        state_->Text="Updating preview...";debounce_->Stop();debounce_->Start();
    }
    void AnimationGenerationForm::StartPreview(Object^,EventArgs^){
        debounce_->Stop();if(closed_||!pending_||worker_->IsBusy)return;
        pending_=false;running_=revision_;FacialCurve^ source=nullptr;
        if(track_->SelectedIndex>=0&&track_->SelectedIndex<tracks_->Count)source=tracks_[track_->SelectedIndex];
        OdysseyUiDispatcher::StartWorker(worker_,gcnew array<Object^>{revision_,Interpolation,Settings,source,phonemes_,Anticipation,FrameRate});
    }
    void AnimationGenerationForm::Sample(Object^,DoWorkEventArgs^ e){
        auto args=safe_cast<array<Object^>^>(e->Argument);
        auto mode=safe_cast<FacialInterpolation>(args[1]);auto settings=safe_cast<CurveGenerationSettings^>(args[2]);
        auto source=safe_cast<FacialCurve^>(args[3]);auto phones=safe_cast<PhonemeResource^>(args[4]);
        auto transition=gcnew FacialCurve();auto first=gcnew FacialKey();auto last=gcnew FacialKey();last->Time=1;last->Value=1;
        transition->Keys->Add(first);transition->Keys->Add(last);
        if(source==nullptr){
            source=FacialAnimationGenerator::Copy(transition);auto end=gcnew FacialKey();end->Time=2;source->Keys->Add(end);
            for each(auto k in source->Keys)k->Interpolation=FacialInterpolation::Linear;
        }
        FacialAnimationGenerator::ConfigureCurve(transition,mode,settings);
        FacialCurve^ proposed=nullptr;
        if(phones!=nullptr&&!source->Manual&&!source->Locked){
            auto generated=FacialAnimationGenerator::Generate(phones,safe_cast<int>(args[6]),1.0,nullptr,safe_cast<double>(args[5]),mode,settings);
            for each(auto curve in generated->Curves)if(curve->Channel==source->Channel){proposed=curve;break;}
        }
        if(proposed==nullptr){
            proposed=FacialAnimationGenerator::Copy(source);
            FacialAnimationGenerator::ConfigureCurve(proposed,mode,settings);
        }
        double duration=.001;
        for each(auto c in gcnew array<FacialCurve^>{source,proposed})
            if(c->Keys->Count>0)duration=Math::Max(duration,c->Keys[c->Keys->Count-1]->Time);
        auto samples=gcnew array<double>(600);
        for(int i=0;i<samples->Length;++i)samples[i]=transition->Evaluate(i/599.0);
        e->Result=gcnew array<Object^>{samples,source,proposed,duration};
    }
    void AnimationGenerationForm::Sampled(Object^,RunWorkerCompletedEventArgs^ e){
        if(closed_||IsDisposed)return;
        if(running_==revision_){
            if(e->Error!=nullptr){preview_->Visible=false;state_->Text="Preview failed";tips_->SetToolTip(state_,e->Error->Message);}
            else{
                auto r=safe_cast<array<Object^>^>(e->Result);auto current=safe_cast<FacialCurve^>(r[1]);auto next=safe_cast<FacialCurve^>(r[2]);
                preview_->Transition=safe_cast<array<double>^>(r[0]);
                preview_->SetCurves(current,next,safe_cast<double>(r[3]));preview_->Visible=true;
                trackTitle_->Detail=String::Format("{0:F2} s",r[3]);
                int before=current->Keys->Count,after=next->Keys->Count;
                currentCount_->Text=String::Format("{0:N0} keys",before);
                proposedCount_->Text=String::Format("{0:N0} keys",after);
                state_->Text=current->Manual||current->Locked?"Manual or locked track preserved":
                    tracks_->Count==0?"Sample only":after==before?"Same key count":
                    String::Format("{0:N0} {1} keys",Math::Abs(after-before),after>before?"more":"fewer");
                tips_->SetToolTip(state_,"Only generated tracks can change.");
            }
        }
        if(!debounce_->Enabled)StartPreview(nullptr,EventArgs::Empty);
    }
    void AnimationGenerationForm::Reset(Object^ sender,EventArgs^){
        bool revert=sender==revert_;auto s=revert?originalSettings_:gcnew CurveGenerationSettings();
        ready_=false;
        try{
            lead_->Value=Decimal(revert?originalLead_*1000:80.);rate_->SelectedIndex=revert&&originalRate_==30?1:0;
            editor_->Bind(s->Transition(revert?originalMode_:FacialInterpolation::AutoClamped));
            reduction_->Value=Decimal(s->ReductionTolerance);
        }finally{ready_=true;}
        Changed(nullptr,EventArgs::Empty);
    }
    void AnimationGenerationForm::OnShown(EventArgs^ e){
        Form::OnShown(e);
        // Native spin edits reset to their preferred height during handle creation.
        for each(auto field in gcnew array<NumericUpDown^>{lead_,reduction_})
            field->Height=field->Parent->ClientSize.Height;
    }
    void AnimationGenerationForm::OnFormClosed(FormClosedEventArgs^ e){closed_=true;debounce_->Stop();Form::OnFormClosed(e);}
    AnimationGenerationForm::~AnimationGenerationForm(){
        closed_=true;if(debounce_!=nullptr){debounce_->Stop();delete debounce_;debounce_=nullptr;}
        delete tips_;if(worker_!=nullptr&&!worker_->IsBusy)delete worker_;
    }
}}
