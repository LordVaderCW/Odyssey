#include "../UI/OdysseyChromeArtwork.h"
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "FacialSetupControl.h"
#include "../UI/OdysseyStandard.h"
using namespace OdysseyLipSync::UI;
using namespace System::Collections::Generic;
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    InterpolationPreview::InterpolationPreview(){Height=144;AccessibleName="Interpolation curve preview";SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint|ControlStyles::ResizeRedraw,true);}
    void InterpolationPreview::OnPaint(PaintEventArgs^ e){
        auto p=OdysseyThemeManager::Palette;auto g=e->Graphics;g->Clear(p->Panel);if(Width<60||Height<50)return;
        auto plot=Rectangle(28,8,Width-40,Height-36);g->SmoothingMode=System::Drawing::Drawing2D::SmoothingMode::AntiAlias;
        auto grid=gcnew Pen(p->Grid);auto line=gcnew Pen(p->Accent,2);
        try{for(int i=0;i<=4;++i){int x=plot.Left+plot.Width*i/4,y=plot.Top+plot.Height*i/4;g->DrawLine(grid,x,plot.Top,x,plot.Bottom);g->DrawLine(grid,plot.Left,y,plot.Right,y);}
            if(Curve!=nullptr){auto points=gcnew array<PointF>(161);for(int i=0;i<points->Length;++i){double t=i/160.0;points[i]=PointF(static_cast<float>(plot.Left+t*plot.Width),static_cast<float>(plot.Bottom-Curve->Evaluate(t)*plot.Height));}g->DrawLines(line,points);}
            TextRenderer::DrawText(g,"1",Font,Point(6,plot.Top),p->Muted);TextRenderer::DrawText(g,"0",Font,Point(6,plot.Bottom-12),p->Muted);TextRenderer::DrawText(g,"0%     Transition time     100%",Font,Rectangle(plot.Left,plot.Bottom+4,plot.Width,22),p->Muted,TextFormatFlags::HorizontalCenter);
        }finally{delete grid;delete line;}
    }
    SpeechCurveEditor::SpeechCurveEditor(){
        Dock=DockStyle::Fill;binding_=true;auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=6;layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,82));Controls->Add(layout);
        mode_=gcnew OdysseyLipSync::UI::OdysseyComboBox();mode_->DropDownStyle=ComboBoxStyle::DropDownList;mode_->Items->AddRange(Enum::GetNames(FacialInterpolation::typeid));mode_->SelectedIndex=1;mode_->Dock=DockStyle::Fill;layout->Controls->Add(mode_,0,0);layout->SetColumnSpan(mode_,2);layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,30));mode_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechCurveEditor::Edited);
        handles_=gcnew array<NumericUpDown^>(4);auto labels=gcnew array<String^>{"Incoming weight","Outgoing weight","Incoming slope","Outgoing slope"};
        for(int i=0;i<4;++i){auto label=gcnew Label();label->Text=labels[i];label->Dock=DockStyle::Fill;layout->Controls->Add(label,0,i+1);auto n=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();n->Minimum=Decimal(i<2?.001:0);n->Maximum=i<2?1:3;n->DecimalPlaces=3;n->Increment=Decimal(.01);n->Dock=DockStyle::Fill;n->AccessibleName=labels[i];handles_[i]=n;layout->Controls->Add(n,1,i+1);layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,30));n->ValueChanged+=gcnew EventHandler(this,&SpeechCurveEditor::Edited);}
        preview_=gcnew InterpolationPreview();preview_->Dock=DockStyle::Fill;layout->Controls->Add(preview_,0,5);layout->SetColumnSpan(preview_,2);layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));Bind(gcnew SpeechCurveSettings());
    }
    void SpeechCurveEditor::Bind(SpeechCurveSettings^ settings){binding_=true;mode_->SelectedIndex=static_cast<int>(settings->Mode);handles_[0]->Value=Decimal(settings->InWeight);handles_[1]->Value=Decimal(settings->OutWeight);handles_[2]->Value=Decimal(settings->InSlope);handles_[3]->Value=Decimal(settings->OutSlope);binding_=false;Edited(nullptr,EventArgs::Empty);}
    SpeechCurveSettings^ SpeechCurveEditor::Settings::get(){auto s=gcnew SpeechCurveSettings();s->Mode=static_cast<FacialInterpolation>(mode_->SelectedIndex);s->InWeight=Decimal::ToDouble(handles_[0]->Value);s->OutWeight=Decimal::ToDouble(handles_[1]->Value);s->InSlope=Decimal::ToDouble(handles_[2]->Value);s->OutSlope=Decimal::ToDouble(handles_[3]->Value);return s;}
    void SpeechCurveEditor::Edited(Object^ sender,EventArgs^){if(binding_)return;auto settings=Settings;for(int i=0;i<4;++i)handles_[i]->Enabled=settings->Mode==FacialInterpolation::Bezier||(i>=2&&settings->Mode==FacialInterpolation::Cubic);preview_->Curve=settings->CreateCurve();preview_->Invalidate();if(sender!=nullptr)Changed(this,EventArgs::Empty);}
    void FacialSetupControl::UpdateCurve(){if(interpolationPreview_==nullptr)return;auto curve=gcnew FacialCurve();curve->Keys->Add(gcnew FacialKey());auto end=gcnew FacialKey();end->Time=1;end->Value=1;curve->Keys->Add(end);FacialAnimationGenerator::ConfigureCurve(curve,Interpolation,GenerationSettings);interpolationPreview_->Curve=curve;interpolationPreview_->Invalidate();bool bezier=Interpolation==FacialInterpolation::Bezier;custom_->Enabled=bezier;for each(Control^ c in gcnew array<Control^>{inWeight_,outWeight_,inSlope_,outSlope_})c->Enabled=bezier&&custom_->Checked;}
    void FacialSetupControl::LinkChanged(Object^ sender,EventArgs^ e){
        if(refreshing_)return;auto link=safe_cast<CheckBox^>(sender);auto row=safe_cast<FacialLayerRow^>(link->Tag);
        refreshing_=true;try{if(row->Pair!=nullptr&&row->Pair->Link!=nullptr)row->Pair->Link->Checked=link->Checked;}finally{refreshing_=false;}
        if(link->Checked){PreviewLayer(sender,e);CommitLayer(sender,e);}
    }
    FacialSymmetryButton::FacialSymmetryButton(){AutoSize=false;Appearance=System::Windows::Forms::Appearance::Button;Text="";Size=Drawing::Size(24,24);AccessibleRole=System::Windows::Forms::AccessibleRole::CheckButton;}
    void FacialSymmetryButton::OnPaint(PaintEventArgs^ e){
        auto p=OdysseyThemeManager::Palette;auto g=e->Graphics;g->Clear(Parent==nullptr?p->Panel:Parent->BackColor);bool hot=ClientRectangle.Contains(PointToClient(Control::MousePosition));
        OdysseyStandardArtwork::Surface(g,ClientRectangle,"Button",!Enabled?"Disabled":Checked?"Selected":hot?"Hovered":Focused?"Focused":"Enabled");
        auto state=g->Save();auto pen=gcnew Pen(!Enabled?p->DisabledText:Checked||hot?p->BrandWhite:p->Text,1.f);
        auto shaded=gcnew SolidBrush(Enabled?p->Navy:p->DisabledText);auto light=gcnew SolidBrush(p->BrandWhite);
        auto letter=gcnew SolidBrush(Enabled?p->Navy:p->DisabledText);auto font=gcnew Drawing::Font("Segoe UI",9.f,FontStyle::Bold,GraphicsUnit::Pixel);
        auto format=gcnew StringFormat();format->Alignment=StringAlignment::Center;format->LineAlignment=StringAlignment::Center;format->FormatFlags=StringFormatFlags::NoWrap;
        try{g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;float side=(float)OdysseyThemeManager::Scale(this,20);g->TranslateTransform((Width-side)/2,(Height-side)/2);g->ScaleTransform(side/20,side/20);
            auto left=gcnew array<PointF>{PointF(1,5),PointF(9,2),PointF(9,18),PointF(1,15)};
            auto right=gcnew array<PointF>{PointF(11,2),PointF(19,5),PointF(19,15),PointF(11,18)};
            g->FillPolygon(shaded,left);g->FillPolygon(light,right);g->DrawPolygon(pen,left);g->DrawPolygon(pen,right);
            g->DrawString("S",font,letter,RectangleF(11,3,8,14),format);
        }finally{delete format;delete font;delete letter;delete light;delete shaded;delete pen;g->Restore(state);}
        if(Focused&&ShowFocusCues)ControlPaint::DrawFocusRectangle(g,Rectangle::Inflate(ClientRectangle,-3,-3));
    }
    OdysseyStrengthSlider::OdysseyStrengthSlider(){Height=24;TabStop=true;AccessibleRole=System::Windows::Forms::AccessibleRole::Slider;SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint|ControlStyles::ResizeRedraw,true);}
    String^ OdysseyStrengthSlider::SetDirectionalLabel(String^ name)
    {
        using namespace System::Text::RegularExpressions;
        LeftCaption=Regex::IsMatch(name,"\\bleft\\b",RegexOptions::IgnoreCase)?"L":"";
        RightCaption=Regex::IsMatch(name,"\\bright\\b",RegexOptions::IgnoreCase)?"R":"";
        Invalidate();return name;
    }
    String^ OdysseyStrengthSlider::SetDirectionalControl(FacialControlDefinition^ control){
        auto label=SetDirectionalLabel(control->Name);auto id=control->Positive->Id;
        bool vertical=id->StartsWith("Eyes_eyeLookUp")||id->StartsWith("Brows_browRaiseIn")||id->StartsWith("Forehead_browRaiseIn")
            ||id->StartsWith("Brows_browRaiseOuter")||id->StartsWith("Forehead_browRaiseOuter")||id->StartsWith("Mouth_mouthCornerPull")
            ||id->StartsWith("Mouth_mouthUpperLipRaise")||id->StartsWith("Mouth_mouthLowerLipDepress")||id->StartsWith("Cheek_eyeCheekRaise")
            ||id->StartsWith("Ears_earUp")||id=="HeadPosition_Up"||id=="HeadDirection_Lookup";
        if(vertical){LeftCaption=control->Negative==nullptr?"":"↓";RightCaption=id->StartsWith("Mouth_mouthLowerLipDepress")?"↓":"↑";}
        Invalidate();return label;
    }
    static void SliderPart(Graphics^ g,Image^ image,RectangleF src,RectangleF dst,Imaging::ImageAttributes^ attributes)
    {
        auto points=gcnew array<PointF>{PointF(dst.Left,dst.Top),PointF(dst.Right,dst.Top),PointF(dst.Left,dst.Bottom)};
        g->DrawImage(image,points,src,GraphicsUnit::Pixel,attributes);
    }
    // Stretch only the middle of a strip; keep the supplied rounded caps proportional.
    static void SliderStrip(Graphics^ g,Image^ image,RectangleF source,RectangleF target,float cap,Imaging::ImageAttributes^ attributes)
    {
        if(target.Width<=0||target.Height<=0)return;
        float edge=Math::Min(target.Width/2,cap*target.Height/source.Height);
        SliderPart(g,image,RectangleF(source.X,source.Y,cap,source.Height),RectangleF(target.X,target.Y,edge,target.Height),attributes);
        if(target.Width>2*edge)SliderPart(g,image,RectangleF(source.X+cap,source.Y,source.Width-2*cap,source.Height),RectangleF(target.X+edge,target.Y,target.Width-2*edge,target.Height),attributes);
        SliderPart(g,image,RectangleF(source.Right-cap,source.Y,cap,source.Height),RectangleF(target.Right-edge,target.Y,edge,target.Height),attributes);
    }
    int OdysseyStrengthSlider::TrackInset(){return Math::Min(Math::Max(1,Width/2),OdysseyThemeManager::Scale(this,String::IsNullOrEmpty(LeftCaption)&&String::IsNullOrEmpty(RightCaption)?6:18));}
    void OdysseyStrengthSlider::OnPaint(PaintEventArgs^ e)
    {
        auto g=e->Graphics;g->Clear(OdysseyThemeManager::Palette->Secondary);
        if(Width<4||Height<4)return;
        auto state=g->Save();auto attributes=gcnew Imaging::ImageAttributes();
        try
        {
            g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
            g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
            if(!Enabled){auto matrix=gcnew Imaging::ColorMatrix();matrix->Matrix33=.35f;attributes->SetColorMatrix(matrix);}
            float scale=Math::Min(OdysseyThemeManager::Scale(this,20)/40.f,(Height-2)/40.f);
            float left=(float)TrackInset(),right=Width-left,span=Math::Max(1.f,right-left),middle=left+span/2,cy=Height/2.f;
            float position=left+span*value_/100.f;
            auto track=OdysseyIconRegistry::GetSliderComponent(Centered?"SliderBipolarTrack":"SliderTrack");
            SliderStrip(g,track,RectangleF(17,120,222,16),RectangleF(left,cy-8*scale,span,16*scale),8,attributes);
            float from=Centered?Math::Min(middle,position):left+3*scale;
            float to=Centered?Math::Max(middle,position):position;
            from=Math::Max(from,left+3*scale);to=Math::Min(to,right-3*scale);
            String^ fill=Centered?(value_<50?"SliderNegativeFill":"SliderPositiveFill"):"SliderLinearFill";
            RectangleF source=Centered?(value_<50?RectangleF(20,124,108,8):RectangleF(128,124,108,8)):RectangleF(20,124,216,8);
            if(to>from)SliderStrip(g,OdysseyIconRegistry::GetSliderComponent(fill),source,RectangleF(from,cy-4*scale,to-from,8*scale),4,attributes);
            if(Centered)SliderStrip(g,OdysseyIconRegistry::GetSliderComponent("SliderCenterMarker"),RectangleF(126,109,4,38),RectangleF(middle-2*scale,cy-19*scale,4*scale,38*scale),2,attributes);
            auto thumb=OdysseyIconRegistry::GetSliderComponent(Enabled&&(dragging_||hot_||Focused)?"SliderThumbActive":"SliderThumb");
            SliderStrip(g,thumb,RectangleF(120,108,16,40),RectangleF(position-8*scale,cy-20*scale,16*scale,40*scale),8,attributes);
        }
        finally{delete attributes;g->Restore(state);}
        int captionWidth=OdysseyThemeManager::Scale(this,14);auto color=Enabled?OdysseyThemeManager::Palette->Text:OdysseyThemeManager::Palette->DisabledText;
        auto flags=TextFormatFlags::HorizontalCenter|TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::NoPadding;
        if(!String::IsNullOrEmpty(LeftCaption))TextRenderer::DrawText(g,LeftCaption,Font,Rectangle(0,0,captionWidth,Height),color,flags);
        if(!String::IsNullOrEmpty(RightCaption))TextRenderer::DrawText(g,RightCaption,Font,Rectangle(Width-captionWidth,0,captionWidth,Height),color,flags);
        if(Focused&&ShowFocusCues)ControlPaint::DrawFocusRectangle(g,ClientRectangle);
        Control::OnPaint(e);
    }
    void OdysseyStrengthSlider::OnMouseEnter(EventArgs^ e){Control::OnMouseEnter(e);hot_=true;Invalidate();}
    void OdysseyStrengthSlider::OnMouseLeave(EventArgs^ e){Control::OnMouseLeave(e);hot_=false;Invalidate();}
    void OdysseyStrengthSlider::OnGotFocus(EventArgs^ e){Control::OnGotFocus(e);Invalidate();}
    void OdysseyStrengthSlider::OnLostFocus(EventArgs^ e){Control::OnLostFocus(e);Invalidate();}
    int OdysseyStrengthSlider::SnapValue(int value){int step=SnapPercent;return Math::Max(0,Math::Min(100,step>0?(int)Math::Round(value/(double)step,MidpointRounding::AwayFromZero)*step:value));}
    void OdysseyStrengthSlider::MoveValue(int x){int next=SnapValue(Math::Max(0,Math::Min(100,(x-TrackInset())*100/Math::Max(1,Width-2*TrackInset()))));if(next==value_)return;Value=next;Update();ValueChanged(this,EventArgs::Empty);}
    void OdysseyStrengthSlider::OnMouseDown(MouseEventArgs^ e){Control::OnMouseDown(e);if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;Focus();dragging_=true;Capture=true;MoveValue(e->X);}
    void OdysseyStrengthSlider::OnMouseMove(MouseEventArgs^ e){Control::OnMouseMove(e);if(dragging_)MoveValue(e->X);}
    void OdysseyStrengthSlider::OnMouseUp(MouseEventArgs^ e){Control::OnMouseUp(e);if(!dragging_)return;MoveValue(e->X);dragging_=false;Capture=false;Committed(this,EventArgs::Empty);}
    void OdysseyStrengthSlider::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(dragging_&&!Capture){dragging_=false;Committed(this,EventArgs::Empty);}}
    bool OdysseyStrengthSlider::IsInputKey(Keys keyData){Keys key=keyData&Keys::KeyCode;return key==Keys::Left||key==Keys::Right||key==Keys::Home||key==Keys::End||Control::IsInputKey(keyData);}
    void OdysseyStrengthSlider::OnKeyDown(KeyEventArgs^ e){Control::OnKeyDown(e);if(e->KeyCode==Keys::Left||e->KeyCode==Keys::Right||e->KeyCode==Keys::Home||e->KeyCode==Keys::End){Value=e->KeyCode==Keys::Home?(Centered?50:0):e->KeyCode==Keys::End?100:SnapPercent>0?(e->KeyCode==Keys::Right?((Value/SnapPercent)+1)*SnapPercent:((Value-1)/SnapPercent)*SnapPercent):Value+(e->KeyCode==Keys::Right?1:-1);Update();ValueChanged(this,EventArgs::Empty);Committed(this,EventArgs::Empty);e->Handled=true;e->SuppressKeyPress=true;}}
    Panel^ FacialSetupControl::Section(String^ title,int height,bool expanded)
    {
        bool saved;if(library_->Sections->TryGetValue(title,saved))expanded=saved;
        auto group=gcnew OdysseyPanel();group->Width=260;group->Height=28+(expanded?height:0);
        group->Margin=System::Windows::Forms::Padding(0,0,0,4);
        // Reveal a full-size body by clipping its parent, keeping child layouts stable during the slide.
        auto body=gcnew OdysseyPanel();body->SetBounds(0,28,group->ClientSize.Width,height);
        body->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;
        body->Padding=System::Windows::Forms::Padding(6);body->Visible=expanded;body->Tag=height;group->Controls->Add(body);
        auto header=gcnew OdysseyButton();header->Dock=DockStyle::Top;header->Height=28;
        header->UseMnemonic=false;header->Text=(expanded?"▾ ":"▸ ")+title;header->TextAlign=ContentAlignment::MiddleLeft;header->Tag=body;
        header->Click+=gcnew EventHandler(this,&FacialSetupControl::Toggle);group->Controls->Add(header);
        auto state=gcnew FacialSectionTransition();state->Header=header;state->Body=body;state->Expanded=expanded;
        sectionStates_->Add(header,state);sections_->Controls->Add(group);group->PerformLayout();return body;
    }
    void FacialSetupControl::Toggle(Object^ sender,EventArgs^)
    {
        if(disposed_)return;
        auto header=safe_cast<Button^>(sender);auto state=sectionStates_[header];auto group=header->Parent;
        state->Expanded=!state->Expanded;library_->Sections[header->Text->Substring(2)]=state->Expanded;SaveLibrary();
        header->Text=(state->Expanded?"▾ ":"▸ ")+header->Text->Substring(2);
        state->StartHeight=group->Height;
        state->TargetHeight=header->Height+(state->Expanded?state->Body->Height:0);
        state->Started=sectionClock_->Elapsed.TotalMilliseconds;
        // Snapshot the configured full-slide time when clicked (default 250ms);
        // reversing a partial slide takes proportionally less time and starts at the current height.
        state->Duration=OdysseyControlSettings::Current->SectionTransitionMs*1.0*Math::Abs(state->TargetHeight-state->StartHeight)/Math::Max(1,state->Body->Height);
        if(state->Expanded){state->Body->Visible=true;RefreshPosition(nullptr,EventArgs::Empty);}
        if(!sectionTransitions_->Contains(state))sectionTransitions_->Add(state);
        if(state->Duration<=0)AnimateSections(nullptr,EventArgs::Empty);else sectionTimer_->Start();
    }
    void FacialSetupControl::AnimateSections(Object^,EventArgs^)
    {
        if(disposed_)return;
        bool facial=false,speech=false,speechChanged=false;
        for each(FacialSectionTransition^ state in sectionTransitions_)
        {
            if(state->Header->IsDisposed)continue;
            if(state->Header->Parent->Parent==speechSections_)speech=true;else facial=true;
        }
        auto facialHost=facial?OdysseyScrollHost::Find(sections_):nullptr;
        auto speechHost=speech?OdysseyScrollHost::Find(speechSections_):nullptr;
        if(facialHost!=nullptr)facialHost->BeginContentUpdate();if(speechHost!=nullptr)speechHost->BeginContentUpdate();
        try
        {
            if(facial)sections_->SuspendLayout();if(speech)speechSections_->SuspendLayout();
            try
            {
                double now=sectionClock_->Elapsed.TotalMilliseconds;
                for(int i=sectionTransitions_->Count-1;i>=0;--i)
                {
                    auto state=sectionTransitions_[i];
                    if(state->Header->IsDisposed||state->Body->IsDisposed){sectionTransitions_->RemoveAt(i);continue;}
                    double t=state->Duration<=0?1:Math::Min(1.0,(now-state->Started)/state->Duration);
                    double eased=t*t*(3.0-2.0*t);
                    int height=t>=1?state->TargetHeight:state->StartHeight+safe_cast<int>(Math::Round((state->TargetHeight-state->StartHeight)*eased));
                    auto group=state->Header->Parent;
                    if(group->Height!=height){group->Height=height;if(group->Parent==speechSections_)speechChanged=true;}
                    if(t>=1){if(!state->Expanded)state->Body->Visible=false;sectionTransitions_->RemoveAt(i);}
                }
            }
            finally{if(facial)sections_->ResumeLayout(true);if(speech)speechSections_->ResumeLayout(true);}
            if(sectionTransitions_->Count==0)sectionTimer_->Stop();
            if(speechChanged)SpeechLayoutChanged(this,EventArgs::Empty);
            if(facial)FacialLayoutChanged(this,EventArgs::Empty);
        }
        finally
        {
            // Restore drawing only after the flow, host height and native bar
            // compensation settle. The preview and unrelated hosts keep drawing.
            try{if(facialHost!=nullptr)facialHost->EndContentUpdate();}
            finally{if(speechHost!=nullptr)speechHost->EndContentUpdate();}
        }
    }
    NumericUpDown^ FacialSetupControl::Number(Control^ parent,String^ label,double value,double min,double max,int decimals,int top){auto row=gcnew OdysseyLipSync::UI::OdysseyPanel();row->SetBounds(6,top,parent->ClientSize.Width-12,OdysseyThemeManager::Scale(this,Math::Max(26,OdysseyControlSettings::Current->FieldHeight)));row->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;auto caption=gcnew Label();caption->Text=label;caption->Dock=DockStyle::Fill;caption->AutoEllipsis=true;row->Controls->Add(caption);auto n=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();n->Minimum=Decimal(min);n->Maximum=Decimal(max);n->DecimalPlaces=decimals;n->Increment=Decimal(decimals==0?1:.01);n->Value=Decimal(value);n->Width=82;n->Dock=DockStyle::Right;row->Controls->Add(n);parent->Controls->Add(row);n->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::Changed);return n;}
    void FacialSetupControl::OnParentEnabledChanged(EventArgs^ e)
    {
        // The dock already blocks input and every child inherits Enabled=false.
        // Avoid synchronous per-widget Refresh calls while enqueuing a load.
        // On unlock, propagate the normal notification, including to any HWND
        // created while disabled. This preserves individual child enable flags.
        if(LockingForLoad&&!Enabled){Invalidate(true);return;}
        UserControl::OnParentEnabledChanged(e);
    }
    FacialSetupControl::FacialSetupControl(Application::DocumentSession^ session){
        libraryWritable_=true;try{library_=FacialAuthoringLibrary::Load();}catch(Exception^ error){library_=gcnew FacialAuthoringLibrary();libraryWritable_=false;libraryError_=error->Message;}
        MigrateLowerFacePoses();
        presetBars_=gcnew List<FacialPresetToolbar^>();influencePreview_=gcnew Dictionary<String^,double>();influenceRows_=gcnew List<FacialInfluenceRow^>();
        sectionStates_=gcnew Dictionary<Button^,FacialSectionTransition^>();sectionTransitions_=gcnew List<FacialSectionTransition^>();
        sectionClock_=System::Diagnostics::Stopwatch::StartNew();sectionTimer_=gcnew System::Windows::Forms::Timer();
        sectionTimer_->Interval=16;sectionTimer_->Tick+=gcnew EventHandler(this,&FacialSetupControl::AnimateSections);
        keyWorker_=gcnew BackgroundWorker();keyWorker_->DoWork+=gcnew DoWorkEventHandler(this,&FacialSetupControl::EditKey);keyWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&FacialSetupControl::KeyEdited);session_=session;Dock=DockStyle::Fill;rows_=gcnew List<FacialLayerRow^>();tips_=gcnew OdysseyLipSync::UI::OdysseyToolTip();sections_=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();sections_->Dock=DockStyle::Fill;sections_->FlowDirection=FlowDirection::TopDown;sections_->WrapContents=false;sections_->AutoScroll=true;sections_->Padding=System::Windows::Forms::Padding(2);sections_->ClientSizeChanged+=gcnew EventHandler(this,&FacialSetupControl::LayoutSections);Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(sections_));refreshing_=true;
        auto toolbar=gcnew OdysseyFlowLayoutPanel();toolbar->Name="Facial tools";toolbar->AccessibleName="Facial animation tools";toolbar->Dock=DockStyle::Top;toolbar->Height=34;toolbar->WrapContents=false;toolbar->Padding=System::Windows::Forms::Padding(4,2,4,2);
        auto snapLabel=gcnew Label();snapLabel->Text="Snap (%)";snapLabel->AutoSize=true;snapLabel->Margin=System::Windows::Forms::Padding(0,6,6,0);toolbar->Controls->Add(snapLabel);
        snap_=gcnew OdysseyComboBox();snap_->AccessibleName="Track percentage snap";snap_->DropDownStyle=ComboBoxStyle::DropDownList;snap_->Width=70;snap_->Items->AddRange(gcnew array<Object^>{"Off","1","2","5","10","20","25"});int snapIndex=snap_->Items->IndexOf(library_->SnapPercent.ToString());snap_->SelectedIndex=Math::Max(0,snapIndex);library_->SnapPercent=snapIndex>0?library_->SnapPercent:0;snap_->SelectedIndexChanged+=gcnew EventHandler(this,&FacialSetupControl::SnapChanged);toolbar->Controls->Add(snap_);Controls->Add(toolbar);
        auto articulationGroup=Section("Facial Articulation",424,false);auto articulation=gcnew OdysseyPanel();articulation->Dock=DockStyle::Top;articulation->Height=80;articulationGroup->Controls->Add(articulation);auto pair=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();pair->Dock=DockStyle::Top;pair->AutoSize=true;pair->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;pair->Height=32;pair->WrapContents=false;
        auto fpsPair=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();fpsPair->Size=Drawing::Size(145,26);fpsPair->WrapContents=false;fpsPair->AutoSize=true;fpsPair->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;fpsPair->Margin=System::Windows::Forms::Padding(0);pair->Controls->Add(fpsPair);auto leadPair=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();leadPair->Size=Drawing::Size(195,26);leadPair->WrapContents=false;leadPair->AutoSize=true;leadPair->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;leadPair->Margin=System::Windows::Forms::Padding(0);pair->Controls->Add(leadPair);auto f=gcnew Label();f->Text="FPS (target):";f->AutoSize=true;f->Margin=System::Windows::Forms::Padding(0,5,2,0);fpsPair->Controls->Add(f);fps_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();fps_->Minimum=30;fps_->Maximum=60;fps_->Increment=30;fps_->Width=52;fps_->Value=60;fpsPair->Controls->Add(fps_);auto l=gcnew Label();l->Text="Speech Lead (ms):";l->AutoSize=true;l->Margin=System::Windows::Forms::Padding(4,5,2,0);leadPair->Controls->Add(l);lead_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();lead_->Minimum=0;lead_->Maximum=200;lead_->Width=58;lead_->Value=80;leadPair->Controls->Add(lead_);articulation->Controls->Add(pair);
        auto modeLabel=gcnew Label();modeLabel->Text="Interpolation Mode:";modeLabel->Dock=DockStyle::Bottom;modeLabel->Height=22;articulation->Controls->Add(modeLabel);mode_=gcnew OdysseyLipSync::UI::OdysseyComboBox();mode_->DropDownStyle=ComboBoxStyle::DropDownList;mode_->Items->AddRange(Enum::GetNames(FacialInterpolation::typeid));mode_->SelectedIndex=1;mode_->Dock=DockStyle::Bottom;mode_->Height=24;articulation->Controls->Add(mode_);
        fps_->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::Changed);lead_->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::Changed);mode_->SelectedIndexChanged+=gcnew EventHandler(this,&FacialSetupControl::Changed);
        auto settings=gcnew OdysseyPanel();settings->Dock=DockStyle::Fill;articulationGroup->Controls->Add(settings);settings->BringToFront();reduction_=Number(settings,"Fitting tolerance",.0025,0,.02,4,6);custom_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();custom_->Text="Custom Bezier handles";custom_->SetBounds(6,35,220,24);custom_->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::Changed);settings->Controls->Add(custom_);inWeight_=Number(settings,"Incoming weight",1.0/3,.001,1,3,66);outWeight_=Number(settings,"Outgoing weight",1.0/3,.001,1,3,96);inSlope_=Number(settings,"Incoming slope",0,0,3,2,126);outSlope_=Number(settings,"Outgoing slope",0,0,3,2,156);
        interpolationPreview_=gcnew InterpolationPreview();interpolationPreview_->SetBounds(6,192,settings->ClientSize.Width-12,144);interpolationPreview_->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;settings->Controls->Add(interpolationPreview_);
        auto vowelBody=Section("Vowel curve",312,false);vowels_=gcnew SpeechCurveEditor();vowelBody->Controls->Add(vowels_);vowels_->Changed+=gcnew EventHandler(this,&FacialSetupControl::Changed);
        auto consonantBody=Section("Consonant curve",312,false);consonants_=gcnew SpeechCurveEditor();consonantBody->Controls->Add(consonants_);consonants_->Changed+=gcnew EventHandler(this,&FacialSetupControl::Changed);
        auto phones=Section("Phoneme configuration",62,false);language_=gcnew OdysseyLipSync::UI::OdysseyComboBox();language_->DropDownStyle=ComboBoxStyle::DropDownList;language_->Items->Add("English (en) — SDK profile");language_->SelectedIndex=0;language_->Dock=DockStyle::Top;phones->Controls->Add(language_);tips_->SetToolTip(language_,"The installed articulation and alignment provider supports English.");speechGroups_=gcnew array<Control^>{vowelBody->Parent,consonantBody->Parent,phones->Parent};
        auto directionBody=Section("Direction Control",226,true);
        directionOverride_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();directionOverride_->Text="Override screenplay timing";directionOverride_->SetBounds(6,5,260,24);directionBody->Controls->Add(directionOverride_);
        directionTimes_=gcnew array<NumericUpDown^>(3);auto directionLabels=gcnew array<String^>{"A - Transition (seconds)","B - Hold (seconds)","C - Release (seconds)"};auto directionDefaults=gcnew array<double>{.6,1.2,.8};
        for(int i=0;i<3;++i){auto n=Number(directionBody,directionLabels[i],directionDefaults[i],i==1?0:.001,60,3,36+i*30);n->AccessibleName=directionLabels[i];n->Increment=Decimal(.050);n->ValueChanged-=gcnew EventHandler(this,&FacialSetupControl::Changed);n->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::DirectionTimingChanged);directionTimes_[i]=n;}
        directionApply_=gcnew OdysseyButton();directionApply_->Text="Apply direction timing";directionApply_->SetBounds(6,132,directionBody->ClientSize.Width-12,28);directionApply_->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;directionApply_->Click+=gcnew EventHandler(this,&FacialSetupControl::ApplyDirectionTiming);directionBody->Controls->Add(directionApply_);
        auto directionHelp=gcnew Label();directionHelp->Text="Seconds: move in, hold, return. Off uses screenplay timing. Apply keeps manual keys.";directionHelp->SetBounds(6,166,directionBody->ClientSize.Width-12,56);directionHelp->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;directionBody->Controls->Add(directionHelp);
        directionOverride_->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::DirectionTimingChanged);
        for each(String^ group in gcnew array<String^>{"Face","Brows & Forehead","Eyes & Eyelids","Ears","Lower Face","Head Direction & Tilt","Head Position"}){
            auto controls=gcnew List<FacialControlDefinition^>();
            for each(auto member in FacialPoseGroups::Members(group))for each(auto c in FacialLayerAuthoring::Controls)if(c->Positive->Group==member)controls->Add(c);
            int contentHeight=36+controls->Count*48;
            bool expanded=false;for each(auto part in FacialPoseGroups::Members(group)){bool saved;auto title=part=="Head Angle"?"Head Tilt":part;if(library_->Sections->TryGetValue(title,saved)&&saved)expanded=true;}
            auto body=Section(group=="Head Position"?"Neck Position":group=="Face"?"Face Expression":group=="Head Angle"?"Head Tilt":group,contentHeight,expanded);
            AddPresetToolbar(body,group);int y=36;
            for each(auto c in controls){
                auto d=c->Positive;bool paired=d->Id->EndsWith("L")||d->Id->EndsWith("R");auto row=gcnew FacialLayerRow();row->Definition=d;row->Control=c;
                auto area=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();area->SetBounds(4,y,body->ClientSize.Width-8,46);area->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;
                area->ColumnCount=8;area->RowCount=2;
                area->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
                for each(int width in gcnew array<int>{44,26,26,26,26,paired?26:0,50})area->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,(float)width));
                for(int i=0;i<area->RowCount;++i)area->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,i==0?18.0f:28.0f));
                auto name=gcnew Label();name->Text=c->Name;name->Tag="small-label";name->AutoEllipsis=true;name->Dock=DockStyle::Fill;name->TextAlign=ContentAlignment::MiddleLeft;name->Margin=System::Windows::Forms::Padding(0,0,4,0);area->Controls->Add(name,0,0);area->SetColumnSpan(name,8);tips_->SetToolTip(name,c->Name);
                row->Slider=gcnew OdysseyStrengthSlider();row->Slider->SnapPercent=library_->SnapPercent;name->Text=row->Slider->SetDirectionalControl(c);row->Slider->Dock=DockStyle::Fill;row->Slider->Margin=System::Windows::Forms::Padding(0);row->Slider->Tag=row;row->Slider->Centered=c->Negative!=nullptr;row->Slider->AccessibleName=c->Name;row->Slider->Value=c->Negative==nullptr?0:50;row->Slider->Committed+=gcnew EventHandler(this,&FacialSetupControl::CommitLayer);row->Slider->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::PreviewLayer);area->Controls->Add(row->Slider,0,1);
                row->Value=gcnew Label();row->Value->Dock=DockStyle::Fill;row->Value->TextAlign=ContentAlignment::MiddleCenter;row->Value->Margin=System::Windows::Forms::Padding(0);area->Controls->Add(row->Value,1,1);
                row->Enabled=gcnew OdysseyLipSync::UI::OdysseyCheckBox();row->Enabled->Text="On";row->Enabled->AccessibleName=c->Name+" on";row->Enabled->Dock=DockStyle::Fill;row->Enabled->Margin=System::Windows::Forms::Padding(6,0,0,0);row->Enabled->CheckAlign=ContentAlignment::MiddleLeft;row->Enabled->TextAlign=ContentAlignment::MiddleLeft;row->Enabled->Tag=row;row->Enabled->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::LayerEnabled);area->Controls->Add(row->Enabled,7,1);
                row->Key=gcnew OdysseyButton();safe_cast<OdysseyButton^>(row->Key)->CompactSquare=true;row->Key->Image=OdysseyIconRegistry::Get("keyframe",16);row->Key->Size=Drawing::Size(24,24);row->Key->Anchor=AnchorStyles::Left;row->Key->AccessibleName=c->Name+" insert key";row->Key->Margin=System::Windows::Forms::Padding(1);row->Key->Tag=row;row->Key->Click+=gcnew EventHandler(this,&FacialSetupControl::KeyLayer);area->Controls->Add(row->Key,2,1);tips_->SetToolTip(row->Key,"Key "+c->Name+" at playhead");
                row->Remove=gcnew OdysseyButton();safe_cast<OdysseyButton^>(row->Remove)->CompactSquare=true;row->Remove->Image=OdysseyIconRegistry::Get("remove-key",16);row->Remove->Size=Drawing::Size(24,24);row->Remove->Anchor=AnchorStyles::Left;row->Remove->AccessibleName=c->Name+" remove key";row->Remove->Margin=System::Windows::Forms::Padding(1);row->Remove->Tag=row;row->Remove->Click+=gcnew EventHandler(this,&FacialSetupControl::RemoveLayer);area->Controls->Add(row->Remove,3,1);tips_->SetToolTip(row->Remove,"Remove both direction keys at playhead");
                auto influence=gcnew OdysseyButton();influence->CompactSquare=true;influence->Image=OdysseyIconRegistry::Get("influence",16);influence->Size=Drawing::Size(24,24);influence->Anchor=AnchorStyles::Left;influence->Margin=System::Windows::Forms::Padding(1);influence->AccessibleName=c->Name+" influence";tips_->SetToolTip(influence,"Edit influence from "+c->Name);influence->Tag=row;influence->Click+=gcnew EventHandler(this,&FacialSetupControl::ShowInfluence);area->Controls->Add(influence,4,1);
                row->Reset=gcnew OdysseyButton();safe_cast<OdysseyButton^>(row->Reset)->CompactSquare=true;row->Reset->Image=OdysseyIconRegistry::Get("reset",16);row->Reset->Size=Drawing::Size(24,24);row->Reset->Anchor=AnchorStyles::Left;row->Reset->Margin=System::Windows::Forms::Padding(1);row->Reset->AccessibleName=c->Name+" reset to default";row->Reset->Tag=row;row->Reset->Click+=gcnew EventHandler(this,&FacialSetupControl::ResetLayer);area->Controls->Add(row->Reset,5,1);tips_->SetToolTip(row->Reset,"Reset to "+(c->Negative==nullptr?"0%":"50%"));
                body->Controls->Add(area);rows_->Add(row);y+=48;
            }
        }
        for each(auto row in rows_)if(row->Definition->Name->EndsWith(" left"))for each(auto other in rows_)if(other->Definition->Group==row->Definition->Group&&other->Definition->Id==row->Definition->Id->Substring(0,row->Definition->Id->Length-1)+"R"){
            row->Pair=other;other->Pair=row;
            for each(auto current in gcnew array<FacialLayerRow^>{row,other}){
                auto area=safe_cast<TableLayoutPanel^>(current->Slider->Parent);auto link=gcnew FacialSymmetryButton();link->Anchor=AnchorStyles::Left;link->Margin=System::Windows::Forms::Padding(1);link->Tag=current;link->AccessibleName=current->Control->Name+" symmetry";link->AccessibleDescription="Link the left and right tracks";area->Controls->Add(link,6,1);current->Link=link;link->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::LinkChanged);tips_->SetToolTip(link,"Symmetry: link both sides for strength, enable, reset and keyframes.");
            }break;
        }
        refreshing_=false;UpdateCurve();session_->CurvesChanged+=gcnew EventHandler(this,&FacialSetupControl::RefreshDirectionTiming);session_->Changed+=gcnew EventHandler(this,&FacialSetupControl::RefreshSession);session_->PositionChanged+=gcnew EventHandler(this,&FacialSetupControl::RefreshPosition);RefreshSession(nullptr,EventArgs::Empty);OdysseyThemeManager::Apply(this);
    }
    FacialSetupControl::~FacialSetupControl(){disposed_=true;if(influenceWindow_!=nullptr)influenceWindow_->Close();sectionTimer_->Stop();delete sectionTimer_;sectionTransitions_->Clear();sectionClock_->Stop();if(!keyWorker_->IsBusy)delete keyWorker_;session_->CurvesChanged-=gcnew EventHandler(this,&FacialSetupControl::RefreshDirectionTiming);session_->Changed-=gcnew EventHandler(this,&FacialSetupControl::RefreshSession);session_->PositionChanged-=gcnew EventHandler(this,&FacialSetupControl::RefreshPosition);session_->LayerPreview=nullptr;delete tips_;}
    Control^ FacialSetupControl::DetachSpeechControls()
    {
        if(speechSections_==nullptr)
        {
            speechSections_=gcnew OdysseyFlowLayoutPanel();speechSections_->Dock=DockStyle::Fill;
            speechSections_->FlowDirection=FlowDirection::TopDown;speechSections_->WrapContents=false;
            speechSections_->AutoScroll=true;speechSections_->Padding=System::Windows::Forms::Padding(2);
            for each(Control^ group in speechGroups_)speechSections_->Controls->Add(group);
            speechSections_->ClientSizeChanged+=gcnew EventHandler(this,&FacialSetupControl::LayoutSections);
            speechHost_=OdysseyScrollHost::Wrap(speechSections_);
            OdysseyThemeManager::Apply(speechHost_);
        }
        LayoutSections(nullptr,EventArgs::Empty);return speechHost_;
    }
    int FacialSetupControl::SpeechPreferredHeight::get()
    {
        if(speechSections_==nullptr)return 0;
        int height=speechSections_->Padding.Vertical;
        for each(Control^ group in speechSections_->Controls)height+=group->Height+group->Margin.Vertical;
        return height;
    }
    int FacialSetupControl::FacialPreferredHeight::get()
    {
        int height=sections_->Padding.Vertical+snap_->Parent->Height;
        for each(Control^ group in sections_->Controls)height+=group->Height+group->Margin.Vertical;
        return height;
    }
    void FacialSetupControl::LayoutSections(Object^,EventArgs^)
    {
        if(layingOutSections_)return;
        layingOutSections_=true;
        try
        {
            for each(FlowLayoutPanel^ list in gcnew array<FlowLayoutPanel^>{sections_,speechSections_})
                if(list!=nullptr)for each(Control^ group in list->Controls)
                {
                    auto host=OdysseyScrollHost::Find(list);
                    int viewportWidth=host==nullptr?list->ClientSize.Width:host->ClientSize.Width-OdysseyThemeManager::Scale(host,OdysseyControlSettings::Current->ScrollBarWidth);
                    int width=Math::Max(1,viewportWidth-list->Padding.Horizontal-group->Margin.Horizontal);
                    if(group->Width!=width)group->Width=width;
                }
        }
        finally{layingOutSections_=false;}
    }
    void FacialSetupControl::OnResize(EventArgs^ e){UserControl::OnResize(e);LayoutSections(nullptr,EventArgs::Empty);}
    void FacialSetupControl::BindGeneration(int fps,double seconds,FacialInterpolation mode,CurveGenerationSettings^ settings){refreshing_=true;fps_->Value=Decimal(Math::Max(30,Math::Min(60,fps)));lead_->Value=Decimal(Math::Max(0.0,Math::Min(200.0,seconds*1000)));mode_->SelectedIndex=static_cast<int>(mode);if(settings==nullptr)settings=gcnew CurveGenerationSettings();reduction_->Value=Decimal(settings->ReductionTolerance);custom_->Checked=settings->CustomBezier;inWeight_->Value=Decimal(settings->InWeight);outWeight_->Value=Decimal(settings->OutWeight);inSlope_->Value=Decimal(settings->InSlope);outSlope_->Value=Decimal(settings->OutSlope);vowels_->Bind(settings->Vowels);consonants_->Bind(settings->Consonants);refreshing_=false;UpdateCurve();}
    CurveGenerationSettings^ FacialSetupControl::GenerationSettings::get(){auto s=gcnew CurveGenerationSettings();s->ReductionTolerance=Decimal::ToDouble(reduction_->Value);s->CustomBezier=custom_->Checked;s->InWeight=Decimal::ToDouble(inWeight_->Value);s->OutWeight=Decimal::ToDouble(outWeight_->Value);s->InSlope=Decimal::ToDouble(inSlope_->Value);s->OutSlope=Decimal::ToDouble(outSlope_->Value);s->Vowels=vowels_->Settings;s->Consonants=consonants_->Settings;return s;}
    void FacialSetupControl::Changed(Object^,EventArgs^){if(refreshing_)return;UpdateCurve();GenerationChanged(this,EventArgs::Empty);}
    void FacialSetupControl::DirectionTimingChanged(Object^,EventArgs^){if(refreshing_)return;try{auto settings=gcnew DirectionTimingSettings();settings->Enabled=directionOverride_->Checked;settings->Transition=Decimal::ToDouble(directionTimes_[0]->Value);settings->Hold=Decimal::ToDouble(directionTimes_[1]->Value);settings->Release=Decimal::ToDouble(directionTimes_[2]->Value);EnsureAuthoring();session_->SetDirectionTiming(settings);StatusChanged("Direction timing saved in the animation. Choose Apply direction timing to rebuild detected directions.");}catch(Exception^ error){StatusChanged(error->Message);RefreshSession(nullptr,EventArgs::Empty);}}
    void FacialSetupControl::ApplyDirectionTiming(Object^,EventArgs^){Command("workflow:directions");}
    void FacialSetupControl::EnsureAuthoring(){if(session_->Animation!=nullptr)return;bool wasEditing=editing_;editing_=true;try{session_->EnsureManualAnimation();}finally{editing_=wasEditing;}PublishPreview();}
    void FacialSetupControl::RefreshSession(Object^,EventArgs^){if(boundProject_!=session_->Project||boundAnimation_!=session_->Animation){boundProject_=session_->Project;boundAnimation_=session_->Animation;if(!editing_){influencePreview_->Clear();if(influenceWindow_!=nullptr)influenceWindow_->Close();for each(auto row in rows_){row->Audition=false;row->AutoPending=false;row->AutoAnimation=nullptr;}session_->LayerPreview=nullptr;}}RefreshDirectionTiming(nullptr,EventArgs::Empty);RefreshPosition(nullptr,EventArgs::Empty);}
    void FacialSetupControl::RefreshDirectionTiming(Object^,EventArgs^){refreshing_=true;auto timing=LipSyncDirectionAuthoring::ReadTiming(session_->Animation);directionOverride_->Checked=timing->Enabled;directionOverride_->Enabled=true;auto times=gcnew array<double>{timing->Transition,timing->Hold,timing->Release};for(int i=0;i<3;++i){directionTimes_[i]->Value=Decimal(times[i]);directionTimes_[i]->Enabled=timing->Enabled;}directionApply_->Enabled=session_->Animation!=nullptr&&!keyWorker_->IsBusy;refreshing_=false;}
    void FacialSetupControl::RefreshPosition(Object^,EventArgs^){
        if(editing_||disposed_)return;refreshing_=true;bool cleared=false;bool moved=Math::Abs(lastLayerPosition_-session_->Position)>1e-8;lastLayerPosition_=session_->Position;auto muted=LipSyncDirectionAuthoring::MutedChannels(session_->Animation);
        auto curves=gcnew Dictionary<String^,FacialCurve^>();if(session_->Animation!=nullptr)for each(auto curve in session_->Animation->Curves)curves[curve->Channel]=curve;
        for each(auto row in rows_){row->Slider->Enabled=true;row->Key->Enabled=!keyWorker_->IsBusy;row->Remove->Enabled=session_->Animation!=nullptr&&!keyWorker_->IsBusy;row->Enabled->Enabled=true;
            if(moved&&session_->AutoKey&&!row->AutoPending&&row->Audition){row->Audition=false;cleared=true;}if(!row->Audition){double positive=0,negative=0;bool enabled=false,authored=false;
                for each(auto d in gcnew array<FacialLayerDefinition^>{row->Definition,row->Control->Negative})if(d!=nullptr){FacialCurve^ curve;double strength=curves->TryGetValue(d->WeightChannel,curve)?curve->Evaluate(session_->Position):0;bool hasEnable=curves->TryGetValue(d->EnabledChannel,curve)&&curve->Keys->Count>0;authored|=hasEnable;bool active=hasEnable&&curve->Evaluate(session_->Position)>=.5;if(muted->Contains(d->WeightChannel)){strength=0;active=false;}enabled|=active;if(d==row->Definition)positive=strength;else negative=strength;}
                row->Slider->Value=static_cast<int>(Math::Round(row->Control->Negative==nullptr?positive*100:50+(positive-negative)*50));row->Enabled->Checked=!authored||enabled;
            }row->Value->Text=row->Slider->Value.ToString()+"%";
        }refreshing_=false;if(cleared)PublishPreview();RefreshInfluences();RefreshPoseStates();
    }
    void FacialSetupControl::PublishPreview(){auto preview=gcnew Dictionary<String^,double>();for each(auto row in rows_)if(row->Audition){double value=row->Slider->Value/100.0;preview[row->Definition->WeightChannel]=row->Enabled->Checked?row->Control->PositiveStrength(value):0;if(row->Control->Negative!=nullptr)preview[row->Control->Negative->WeightChannel]=row->Enabled->Checked?row->Control->NegativeStrength(value):0;}for each(auto entry in influencePreview_)preview[entry.Key]=entry.Value;session_->LayerPreview=preview->Count?preview:nullptr;RefreshPoseStates();}
    void FacialSetupControl::PreviewLayer(Object^ sender,EventArgs^){if(refreshing_)return;auto row=safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag);editing_=true;if(session_->AutoKey){session_->Pause();if(!row->AutoPending){row->AutoTime=session_->Position;row->AutoAnimation=session_->Animation;row->AutoRevision=session_->EditRevision;}row->AutoPending=true;}++row->PreviewRevision;row->Audition=true;row->Value->Text=row->Slider->Value.ToString()+"%";if(row->Pair!=nullptr&&row->Link->Checked){refreshing_=true;auto pair=row->Pair;pair->Slider->Value=row->Slider->Value;pair->Enabled->Checked=row->Enabled->Checked;pair->Audition=true;++pair->PreviewRevision;pair->Value->Text=pair->Slider->Value.ToString()+"%";refreshing_=false;}row->Slider->Update();row->Value->Update();if(row->Pair!=nullptr&&row->Link->Checked){row->Pair->Slider->Update();row->Pair->Value->Update();}try{PublishPreview();}finally{editing_=false;}}
    void FacialSetupControl::WriteLayer(FacialLayerRow^ row,bool remove){if(keyWorker_->IsBusy||(remove&&session_->Animation==nullptr))return;EnsureAuthoring();keyCancelled_=false;auto pair=row->Pair!=nullptr&&row->Link->Checked?row->Pair:nullptr;auto names=gcnew List<String^>();for each(auto current in gcnew array<FacialLayerRow^>{row,pair})if(current!=nullptr)for each(auto name in FacialLayerAuthoring::ControlChannels(current->Control))names->Add(name);auto before=session_->CaptureNamedCurves(names->ToArray());OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(keyWorker_,gcnew array<Object^>{row,session_->Animation,session_->EditRevision,before,session_->Position,row->Slider->Value/100.0,row->Enabled->Checked,Interpolation,remove,row->PreviewRevision,pair,pair==nullptr?0LL:pair->PreviewRevision});RefreshPosition(nullptr,EventArgs::Empty);}
    void FacialSetupControl::EditKey(Object^,DoWorkEventArgs^ e){auto work=safe_cast<array<Object^>^>(e->Argument);auto row=safe_cast<FacialLayerRow^>(work[0]);auto source=safe_cast<FacialAnimation^>(work[1]);auto before=safe_cast<Dictionary<String^,FacialCurve^>^>(work[3]);auto candidate=gcnew FacialAnimation();candidate->Duration=source->Duration;candidate->FramesPerSecond=source->FramesPerSecond;auto muted=LipSyncDirectionAuthoring::MutedChannels(source);for each(auto c in before->Values)if(c!=nullptr&&(safe_cast<bool>(work[8])||!muted->Contains(c->Channel)))candidate->Curves->Add(FacialAnimationGenerator::Copy(c));double time=safe_cast<double>(work[4]);bool removed=false;
        if(safe_cast<bool>(work[8])){for each(auto c in candidate->Curves){if(c->Locked)throw gcnew InvalidOperationException("This expression track is locked.");if(c->Channel->StartsWith("ODYSSEY_axis_"))continue;int nearest=-1;double distance=.5/candidate->FramesPerSecond+1e-9;for(int i=0;i<c->Keys->Count;++i){double delta=Math::Abs(c->Keys[i]->Time-time);if(delta<distance){distance=delta;nearest=i;}}if(nearest>=0){c->Keys->RemoveAt(nearest);removed=true;}}if(!removed)throw gcnew InvalidOperationException("No expression key at the playhead.");}
        else {for each(auto current in gcnew array<FacialLayerRow^>{row,safe_cast<FacialLayerRow^>(work[10])})if(current!=nullptr)FacialLayerAuthoring::SetControlKey(candidate,current->Control,time,safe_cast<double>(work[5]),safe_cast<bool>(work[6]),safe_cast<FacialInterpolation>(work[7]));}
        auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto name in before->Keys)after[name]=nullptr;for each(auto c in candidate->Curves)if(c->Keys->Count>0)after[c->Channel]=c;candidate->Validate();e->Result=gcnew array<Object^>{work,after};}
    void FacialSetupControl::KeyEdited(Object^,RunWorkerCompletedEventArgs^ e){if(!disposed_&&IsHandleCreated&&InvokeRequired){BeginInvoke(gcnew RunWorkerCompletedEventHandler(this,&FacialSetupControl::KeyEdited),gcnew array<Object^>{nullptr,e});return;}if(disposed_){delete keyWorker_;return;}try{if(keyCancelled_)throw gcnew OperationCanceledException("Expression key edit cancelled.");if(e->Error!=nullptr)throw e->Error;auto result=safe_cast<array<Object^>^>(e->Result);auto work=safe_cast<array<Object^>^>(result[0]);if(session_->Animation!=work[1]||session_->EditRevision!=safe_cast<long long>(work[2]))throw gcnew InvalidOperationException("The animation changed during key editing. Please try again.");auto row=safe_cast<FacialLayerRow^>(work[0]);session_->CommitNamedCurves(safe_cast<Dictionary<String^,FacialCurve^>^>(work[3]),safe_cast<Dictionary<String^,FacialCurve^>^>(result[1]));if(row->PreviewRevision==safe_cast<long long>(work[9]))row->Audition=false;auto pair=safe_cast<FacialLayerRow^>(work[10]);if(pair!=nullptr&&pair->PreviewRevision==safe_cast<long long>(work[11]))pair->Audition=false;PublishPreview();StatusChanged((safe_cast<bool>(work[8])?"Removed key: ":"Keyed ")+row->Definition->Name+" at "+safe_cast<double>(work[4]).ToString("F3")+" s.");}catch(Exception^ error){StatusChanged(error->Message);}RefreshPosition(nullptr,EventArgs::Empty);}
    void FacialSetupControl::CommitLayer(Object^ sender,EventArgs^){
        if(refreshing_||!session_->AutoKey)return;
        auto row=safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag);if(!row->AutoPending)return;
        auto pair=row->Pair!=nullptr&&row->Link->Checked?row->Pair:nullptr;
        try{if(session_->Animation!=row->AutoAnimation||session_->EditRevision!=row->AutoRevision)throw gcnew InvalidOperationException("The animation changed during this adjustment. Please try again.");if(keyWorker_->IsBusy)throw gcnew InvalidOperationException("Wait for the pending expression key edit.");
            auto controls=gcnew List<FacialControlDefinition^>();controls->Add(row->Control);if(pair!=nullptr)controls->Add(pair->Control);
            editing_=true;EnsureAuthoring();session_->AutoKeyControls(controls->ToArray(),row->AutoTime,row->Slider->Value/100.0,row->Enabled->Checked,Interpolation);
            row->Audition=false;if(pair!=nullptr)pair->Audition=false;StatusChanged("AutoKey: "+row->Control->Name+" at "+row->AutoTime.ToString("F3")+" s.");
        }catch(Exception^ error){StatusChanged(error->Message);}finally{row->AutoPending=false;editing_=false;PublishPreview();RefreshPosition(nullptr,EventArgs::Empty);}
    }
    void FacialSetupControl::LayerEnabled(Object^ sender,EventArgs^ e){if(refreshing_)return;PreviewLayer(sender,e);CommitLayer(sender,e);}
    void FacialSetupControl::KeyLayer(Object^ sender,EventArgs^){WriteLayer(safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag),false);}
    void FacialSetupControl::RemoveLayer(Object^ sender,EventArgs^){WriteLayer(safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag),true);}
    void FacialSetupControl::InvokeCommand(Object^ sender,EventArgs^){Command(safe_cast<String^>(safe_cast<Control^>(sender)->Tag));}
}}
