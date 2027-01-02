// Copyright (C) 2027 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "FacialSetupControl.h"
using namespace OdysseyLipSync::UI;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
static double Bound(double v,double lo,double hi){return Math::Max(lo,Math::Min(hi,v));}
static double Unit(double v){return Bound(v,0,1);}
static double Square(double x){return x*x;}
InterpolationPreview::InterpolationPreview(){
    Height=162;TabStop=true;AccessibleName="Transition curve";
    SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
    selected_=-1;drag_=-1;
    add_=gcnew OdysseyButton();remove_=gcnew OdysseyButton();
    add_->Text="Add point";remove_->Text="Remove point";
    for each(auto button in gcnew array<OdysseyButton^>{add_,remove_}){
        button->CompactHeight=true;button->MinimumSize=Drawing::Size(0,OdysseyThemeManager::Scale(this,24));
        button->AccessibleName=button->Text;button->Click+=gcnew EventHandler(this,&InterpolationPreview::PointAction);
        Controls->Add(button);
    }
    UpdateActions();OnResize(EventArgs::Empty);
}
void InterpolationPreview::OnResize(EventArgs^ e){
    Control::OnResize(e);if(remove_==nullptr)return;
    int gap=OdysseyThemeManager::Scale(this,4),h=OdysseyThemeManager::Scale(this,24);
    int total=Math::Max(1,Math::Min(Width-gap,OdysseyThemeManager::Scale(this,206)));
    int w=total*44/100;
    add_->SetBounds(0,Height-h,w,h);
    remove_->SetBounds(w+gap,Height-h,total-w,h);
}
void InterpolationPreview::UpdateActions(){
    add_->Enabled=Curve!=nullptr&&Curve->Keys->Count<34;
    remove_->Enabled=Curve!=nullptr&&selected_>0&&selected_<Curve->Keys->Count-1;
}
void InterpolationPreview::PointAction(Object^ sender,EventArgs^){
    Focus();
    if(sender==remove_){RemovePoint();return;}
    auto keys=Curve->Keys;
    // Split the widest interval so repeated additions stay easy to pick.
    double widest=0,x=0;
    for(int i=1;i<keys->Count;++i){
        double span=keys[i]->Time-keys[i-1]->Time;
        if(span>widest){widest=span;x=keys[i-1]->Time+span*.5;}
    }
    InsertAt(x,Curve->Evaluate(x));
}
Rectangle InterpolationPreview::Plot(){
    return Rectangle(22,11,Math::Max(1,Width-34),Math::Max(1,Height-OdysseyThemeManager::Scale(this,ShowTimeScale?66:47)));
}
PointF InterpolationPreview::Pixel(double x,double y){
    auto p=Plot();return PointF((float)(p.Left+x*p.Width),(float)(p.Bottom-Unit(y)*p.Height));
}
PointF InterpolationPreview::HandleAt(int i,int side){
    auto k=Curve->Keys[i];
    double dx=(Curve->Keys[i+side]->Time-k->Time)*(side<0?k->InWeight:k->OutWeight);
    return Pixel(k->Time+dx,k->Value+dx*(side<0?k->InTangent:k->OutTangent));
}
void InterpolationPreview::Bind(FacialCurve^ curve){
    if(drag_>=0)return;
    Curve=curve;
    if(selected_>=curve->Keys->Count)selected_=-1;
    UpdateActions();
    Invalidate();
}
void InterpolationPreview::OnPaint(PaintEventArgs^ e){
    auto g=e->Graphics;auto p=OdysseyThemeManager::Palette;g->Clear(p->Panel);
    if(Curve==nullptr||Width<60||Height<54)return;
    auto plot=Plot();g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
    for(int i=0;i<=4;++i){
        int x=plot.Left+plot.Width*i/4,y=plot.Top+plot.Height*i/4;
        g->DrawLine(OdysseyDrawing::Pen(p->Grid),x,plot.Top,x,plot.Bottom);
        g->DrawLine(OdysseyDrawing::Pen(p->Grid),plot.Left,y,plot.Right,y);
    }
    auto samples=gcnew array<PointF>(plot.Width+1);
    for(int i=0;i<=plot.Width;++i){double x=(double)i/plot.Width;samples[i]=Pixel(x,Curve->Evaluate(x));}
    auto pen=gcnew Pen(p->Text,2.f);
    try{g->DrawLines(pen,samples);}finally{delete pen;}
    int n=Curve->Keys->Count;
    for(int i=0;i<n;++i){
        auto k=Curve->Keys[i];auto a=Pixel(k->Time,k->Value);
        for(int side=-1;side<=1;side+=2)if(i+side>=0&&i+side<n){
            auto b=HandleAt(i,side);
            auto color=selected_==i?p->Warning:p->Accent;
            g->DrawLine(OdysseyDrawing::Pen(color),a,b);
            g->FillEllipse(OdysseyDrawing::Brush(p->Panel),b.X-4,b.Y-4,8.f,8.f);
            g->FillEllipse(OdysseyDrawing::Brush(color),b.X-3,b.Y-3,6.f,6.f);
        }
    }
    for(int i=0;i<n;++i){
        auto k=Curve->Keys[i];auto a=Pixel(k->Time,k->Value);
        g->FillRectangle(OdysseyDrawing::Brush(p->Panel),a.X-5,a.Y-5,10.f,10.f);
        g->FillRectangle(OdysseyDrawing::Brush(i==selected_?p->Warning:p->Text),a.X-4,a.Y-4,8.f,8.f);
    }
    TextRenderer::DrawText(g,"1",Font,Point(0,plot.Top-9),p->Muted);
    TextRenderer::DrawText(g,"0",Font,Point(0,plot.Bottom-9),p->Muted);
    if(ShowTimeScale){
        for(int i=0;i<=4;++i){
            int x=plot.Left+i*plot.Width/4;
            auto flags=TextFormatFlags::HorizontalCenter|TextFormatFlags::SingleLine;
            TextRenderer::DrawText(g,(i*25).ToString()+"%",Font,Rectangle(Math::Max(0,Math::Min(Width-52,x-26)),plot.Bottom+5,52,24),p->Muted,flags);
        }
    }
    if(selected_>0&&selected_<n-1&&Width-remove_->Right>=106){
        auto k=Curve->Keys[selected_];
        auto hint=String::Format("{0:0.000} / {1:0.000}",k->Time,k->Value);
        TextRenderer::DrawText(g,hint,Font,Rectangle(remove_->Right,remove_->Top,Width-remove_->Right,remove_->Height),
            p->Muted,TextFormatFlags::VerticalCenter|TextFormatFlags::Right|TextFormatFlags::SingleLine);
    }
    if(Focused&&ShowFocusCues)ControlPaint::DrawFocusRectangle(g,Rectangle::Inflate(ClientRectangle,-1,-1));
}
int InterpolationPreview::Hit(Point location,int% side){
    int best=-1;side=0;double nearest=50;
    for(int i=0;i<Curve->Keys->Count;++i){
        auto k=Curve->Keys[i];
        for(int s=-1;s<=1;++s)if(i+s>=0&&i+s<Curve->Keys->Count){
            auto a=s==0?Pixel(k->Time,k->Value):HandleAt(i,s);
            double d=Square(a.X-location.X)+Square(a.Y-location.Y);
            if(d<nearest){nearest=d;best=i;side=s;}
        }
    }
    return best;
}
void InterpolationPreview::MakeCustom(){
    auto keys=Curve->Keys;
    if(keys[0]->Interpolation==FacialInterpolation::EaseInOut){
        auto mid=gcnew FacialKey();mid->Time=.5;mid->Value=.5;mid->InTangent=3;mid->OutTangent=3;
        keys[0]->OutWeight=1./3;keys[1]->InWeight=1./3;
        keys->Insert(1,mid);
        if(selected_==1)selected_=2;if(drag_==1)drag_=2;
    }
    for each(auto key in keys)key->Interpolation=FacialInterpolation::Bezier;
}
void InterpolationPreview::InsertPoint(Point location){
    auto r=Plot();auto keys=Curve->Keys;
    if(keys->Count>=34||!r.Contains(location))return;
    double x=(location.X-r.Left)/(double)r.Width,y=(r.Bottom-location.Y)/(double)r.Height;
    InsertAt(x,y);
}
void InterpolationPreview::InsertAt(double x,double y){
    auto r=Plot();auto keys=Curve->Keys;
    if(keys->Count>=34)return;
    for each(auto k in keys)if(Math::Abs(x-k->Time)<.003)return;
    MakeCustom();
    int i=1;while(i<keys->Count&&keys[i]->Time<x)++i;
    if(Math::Abs(x-keys[i-1]->Time)<.003)--i;
    if(Math::Abs(x-keys[i]->Time)<.003){
        selected_=i;keys[i]->Value=y;
    }else{
        auto a=keys[i-1];auto b=keys[i];
        double dx=b->Time-a->Time;
        auto k=gcnew FacialKey();k->Interpolation=FacialInterpolation::Bezier;k->Time=x;k->Value=y;
        // Subdivide near-curve clicks with de Casteljau, preserving the old shape.
        if(Math::Abs(y-Curve->Evaluate(x))*r.Height<6){
            double x1=a->Time+a->OutWeight*dx,x2=b->Time-b->InWeight*dx;
            double y1=a->Value+a->OutTangent*a->OutWeight*dx,y2=b->Value-b->InTangent*b->InWeight*dx;
            double lo=0,hi=1;
            for(int step=0;step<42;++step){
                double t=(lo+hi)*.5,q=1-t;
                if(q*q*q*a->Time+3*q*q*t*x1+3*q*t*t*x2+t*t*t*b->Time<x)lo=t;else hi=t;
            }
            double t=(lo+hi)*.5,q=1-t;
            double lx=q*q*a->Time+2*q*t*x1+t*t*x2,rx=q*q*x1+2*q*t*x2+t*t*b->Time;
            double ly=q*q*a->Value+2*q*t*y1+t*t*y2,ry=q*q*y1+2*q*t*y2+t*t*b->Value;
            k->Value=Unit(q*ly+t*ry);
            k->InWeight=Bound((x-lx)/(x-a->Time),.001,1);k->OutWeight=Bound((rx-x)/(b->Time-x),.001,1);
            k->InTangent=Bound((k->Value-ly)/(k->InWeight*(x-a->Time)),-1000,1000);
            k->OutTangent=Bound((ry-k->Value)/(k->OutWeight*(b->Time-x)),-1000,1000);
            a->OutWeight=Bound(t*a->OutWeight*dx/(x-a->Time),.001,1);
            b->InWeight=Bound(q*b->InWeight*dx/(b->Time-x),.001,1);
        }else{
            keys->Insert(i,k);k->InTangent=Curve->AutoTangent(i);k->OutTangent=k->InTangent;keys->RemoveAt(i);
        }
        keys->Insert(i,k);selected_=i;
    }
    Edited(this,EventArgs::Empty);Invalidate();
}
void InterpolationPreview::RemovePoint(){
    if(selected_<=0||selected_>=Curve->Keys->Count-1)return;
    Curve->Keys->RemoveAt(selected_);selected_=-1;Edited(this,EventArgs::Empty);Invalidate();
}
void InterpolationPreview::MenuAction(Object^ sender,EventArgs^){
    if(safe_cast<ToolStripItem^>(sender)->Name=="add")InsertPoint(menuPoint_);else RemovePoint();
}
void InterpolationPreview::OnMouseDown(MouseEventArgs^ e){
    Control::OnMouseDown(e);if(Curve==nullptr||drag_>=0)return;Focus();
    selected_=Hit(e->Location,side_);UpdateActions();SelectionChanged(this,EventArgs::Empty);Invalidate();
    if(e->Button==System::Windows::Forms::MouseButtons::Right){
        menuPoint_=e->Location;
        if(ContextMenuStrip==nullptr){
            auto menu=gcnew OdysseyContextMenu();
            for each(auto id in gcnew array<String^>{"add","delete"}){
                auto item=gcnew OdysseyMenuItem(id=="add"?"Add point":"Delete point");item->Name=id;
                item->Click+=gcnew EventHandler(this,&InterpolationPreview::MenuAction);menu->Items->Add(item);
            }
            ContextMenuStrip=menu;
        }
        ContextMenuStrip->Items[0]->Enabled=selected_<0&&Plot().Contains(menuPoint_)&&Curve->Keys->Count<34;
        ContextMenuStrip->Items[1]->Enabled=selected_>0&&selected_<Curve->Keys->Count-1;
        return;
    }
    if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
    if(selected_<0){if(e->Clicks==2)InsertPoint(e->Location);return;}
    if(side_==0&&(selected_==0||selected_==Curve->Keys->Count-1))return;
    drag_=selected_;original_=FacialAnimationGenerator::Copy(Curve);origin_=e->Location;Capture=true;
}
void InterpolationPreview::OnMouseMove(MouseEventArgs^ e){
    Control::OnMouseMove(e);if(Curve==nullptr)return;
    if(drag_<0){int side;Cursor=Hit(e->Location,side)>=0?Cursors::Hand:Cursors::Cross;return;}
    if(!dirty_&&Math::Abs(e->X-origin_.X)+Math::Abs(e->Y-origin_.Y)<2)return;
    if(!dirty_)MakeCustom();dirty_=true;
    auto r=Plot();double x=(e->X-r.Left)/(double)r.Width,y=Unit((r.Bottom-e->Y)/(double)r.Height);
    auto keys=Curve->Keys;auto k=keys[drag_];
    if(side_==0){
        double low=keys[drag_-1]->Time,high=keys[drag_+1]->Time;
        double gap=Math::Min(.005,(high-low)*.4);
        // Keep tangent lengths stable in graph time as the two intervals change.
        auto initial=original_->Keys[drag_];
        k->Time=Bound(x,low+gap,high-gap);k->Value=y;
        k->InWeight=Bound(initial->InWeight*(initial->Time-low)/(k->Time-low),.001,.98);
        k->OutWeight=Bound(initial->OutWeight*(high-initial->Time)/(high-k->Time),.001,.98);
        k->InTangent=Curve->AutoTangent(drag_);k->OutTangent=k->InTangent;
    }else{
        double span=keys[drag_+side_]->Time-k->Time;
        double weight=Bound((x-k->Time)/span,.001,1);
        bool endpoint=drag_==0||drag_==keys->Count-1;
        double slope=Bound((y-k->Value)/(span*weight),endpoint?0:-1000,endpoint?3:1000);
        if(side_<0){k->InWeight=weight;k->InTangent=slope;}
        else{k->OutWeight=weight;k->OutTangent=slope;}
    }
    Invalidate();SelectionChanged(this,EventArgs::Empty);
}
void InterpolationPreview::Finish(){
    if(drag_<0)return;drag_=-1;original_=nullptr;Capture=false;
    if(dirty_){dirty_=false;Edited(this,EventArgs::Empty);}
}
void InterpolationPreview::OnMouseUp(MouseEventArgs^ e){Finish();Control::OnMouseUp(e);}
void InterpolationPreview::OnMouseCaptureChanged(EventArgs^ e){if(!Capture)Finish();Control::OnMouseCaptureChanged(e);}
bool InterpolationPreview::IsInputKey(Keys key){return key==Keys::Delete||key==Keys::Escape||Control::IsInputKey(key);}
void InterpolationPreview::OnKeyDown(KeyEventArgs^ e){
    if(e->KeyCode==Keys::Escape&&drag_>=0){
        Curve=original_;dirty_=false;selected_=-1;Finish();UpdateActions();SelectionChanged(this,EventArgs::Empty);Invalidate();e->Handled=true;
    }else if(e->KeyCode==Keys::Delete&&drag_<0){RemovePoint();e->Handled=true;}
    else Control::OnKeyDown(e);
}

typedef Dictionary<String^,SpeechCurveSettings^> CurvePresets;
static String^ CurvePath(){return System::IO::Path::ChangeExtension(FacialAuthoringLibrary::Path(),"curves.json");}
static CurvePresets^ ReadPresets(){
    auto presets=gcnew CurvePresets(StringComparer::OrdinalIgnoreCase);
    if(System::IO::File::Exists(CurvePath())){
        auto json=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
        auto saved=json->Deserialize<CurvePresets^>(System::IO::File::ReadAllText(CurvePath()));
        if(saved==nullptr)throw gcnew FormatException("Invalid curve library.");
        for each(auto pair in saved){pair.Value->Validate();presets->Add(pair.Key,pair.Value);}
    }
    return presets;
}
SpeechCurveEditor::SpeechCurveEditor():SpeechCurveEditor(false){}
SpeechCurveEditor::SpeechCurveEditor(bool source){
    source_=source;binding_=true;Dock=DockStyle::Fill;tips_=gcnew OdysseyToolTip();
    auto grid=gcnew OdysseyTableLayoutPanel();grid->Dock=DockStyle::Fill;grid->ColumnCount=2;grid->RowCount=7;
    grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,88));
    for(int i=0;i<6;++i)grid->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,30));
    grid->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));Controls->Add(grid);
    for(int i=0;i<2;++i){
        auto row=gcnew OdysseyTableLayoutPanel();row->Dock=DockStyle::Fill;row->Margin=System::Windows::Forms::Padding(0);row->RowCount=1;row->ColumnCount=i==0?2:4;
        row->ColumnStyles->Add(gcnew ColumnStyle(SizeType::AutoSize));row->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        auto label=gcnew Label();label->AutoSize=true;label->Anchor=AnchorStyles::Left;label->Text=i==0?(source?"Interpolation Mode":"Mode"):"Preset";
        row->Controls->Add(label,0,0);
        auto combo=gcnew OdysseyComboBox();combo->Dock=DockStyle::Fill;combo->Margin=System::Windows::Forms::Padding(3,2,3,2);combo->AccessibleName=label->Text;
        row->Controls->Add(combo,1,0);grid->Controls->Add(row,0,i);grid->SetColumnSpan(row,2);
        if(i==0){
            mode_=combo;mode_->DropDownStyle=ComboBoxStyle::DropDownList;mode_->Items->AddRange(Enum::GetNames(FacialInterpolation::typeid));mode_->Items->Add("Custom");
            mode_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechCurveEditor::ModeChanged);
        }else{
            names_=combo;names_->DropDownStyle=ComboBoxStyle::DropDown;names_->MaxLength=80;names_->AccessibleName="Interpolation preset";
            names_->DropDown+=gcnew EventHandler(this,&SpeechCurveEditor::LoadNames);
            names_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechCurveEditor::PresetSelected);
            names_->SelectionChangeCommitted+=gcnew EventHandler(this,&SpeechCurveEditor::PresetSelected);
            tips_->SetToolTip(names_,"Choose a curve or type a new name.");
            for(int j=0;j<2;++j){
                row->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,28));
                auto b=gcnew OdysseyButton();b->CompactSquare=true;b->MinimumSize=Drawing::Size(24,24);b->Size=Drawing::Size(24,24);
                b->Margin=System::Windows::Forms::Padding(1,3,1,0);b->Name=j==0?"Save":"Delete";b->AccessibleName=b->Name+" interpolation preset";
                b->Image=OdysseyIconRegistry::Get(j==0?"save":"delete-pose",16);tips_->SetToolTip(b,b->AccessibleName);
                b->Click+=gcnew EventHandler(this,&SpeechCurveEditor::PresetAction);row->Controls->Add(b,j+2,0);
            }
        }
    }
    handles_=gcnew array<NumericUpDown^>(4);
    auto labels=gcnew array<String^>{"Incoming weight","Outgoing weight","Incoming slope","Outgoing slope"};
    for(int i=0;i<4;++i){
        auto label=gcnew Label();label->Text=labels[i];label->Dock=DockStyle::Fill;label->TextAlign=ContentAlignment::MiddleLeft;grid->Controls->Add(label,0,i+2);
        auto n=gcnew OdysseyNumericUpDown();n->Minimum=Decimal(i<2?.001:0);n->Maximum=i<2?1:3;n->DecimalPlaces=3;n->Increment=Decimal(.01);
        // A table cell alone lets UpDownBase restore its smaller native preferred height.
        auto field=gcnew OdysseyPanel();field->Dock=DockStyle::Fill;field->Margin=System::Windows::Forms::Padding(3,2,3,2);
        n->Width=82;n->Height=OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->FieldHeight);
        n->Dock=DockStyle::Right;n->AccessibleName=labels[i];handles_[i]=n;
        auto explanation=gcnew array<String^>{"How far the left handle reaches.","How far the right handle reaches.","How steeply the curve arrives.","How steeply the curve leaves."};
        tips_->SetToolTip(n,explanation[i]);tips_->SetToolTip(label,explanation[i]);
        field->Controls->Add(n);grid->Controls->Add(field,1,i+2);
        n->ValueChanged+=gcnew EventHandler(this,&SpeechCurveEditor::Edited);
    }
    preview_=gcnew InterpolationPreview();preview_->Dock=DockStyle::Fill;grid->Controls->Add(preview_,0,6);grid->SetColumnSpan(preview_,2);
    preview_->Edited+=gcnew EventHandler(this,&SpeechCurveEditor::Edited);
    preview_->SelectionChanged+=gcnew EventHandler(this,&SpeechCurveEditor::DisplayHandles);
    tips_->SetToolTip(preview_,"Drag squares to move points and circles to bend the curve.");
    LoadNames(nullptr,EventArgs::Empty);Bind(gcnew SpeechCurveSettings());
}
SpeechCurveEditor::~SpeechCurveEditor(){delete tips_;}
void SpeechCurveEditor::LoadNames(Object^,EventArgs^){
    auto text=names_->Text;bool prior=binding_;binding_=true;
    try{
        auto saved=ReadPresets();names_->Items->Clear();
        for each(auto name in saved->Keys)names_->Items->Add(name);
        names_->Text=text;
    }catch(Exception^ ex){tips_->SetToolTip(names_,ex->Message);}
    finally{binding_=prior;}
}
void SpeechCurveEditor::PresetAction(Object^ sender,EventArgs^){
    try{
        auto name=names_->Text->Trim();
        if(name->Length==0||name->Length>80){names_->Focus();tips_->Show("Type a preset name first.",names_,0,names_->Height,2500);return;}
        auto saved=ReadPresets();bool remove=safe_cast<Button^>(sender)->Name=="Delete";
        if(remove){if(!saved->Remove(name))return;}
        else{
            auto shape=Settings;
            // Built-in Bezier and Hermite defaults differ for source tracks and phoneme envelopes.
            // Store the displayed shape so the other editor gets identical handles.
            if(!shape->CustomBezier&&(shape->Mode==FacialInterpolation::Bezier||shape->Mode==FacialInterpolation::Cubic)){
                auto keys=preview_->Curve->Keys;auto a=keys[0];auto b=keys[keys->Count-1];
                shape->Mode=FacialInterpolation::Bezier;shape->CustomBezier=true;
                shape->InWeight=b->InWeight;shape->OutWeight=a->OutWeight;
                shape->InSlope=b->InTangent;shape->OutSlope=a->OutTangent;
            }
            saved[name]=shape;
        }
        auto path=CurvePath();System::IO::Directory::CreateDirectory(System::IO::Path::GetDirectoryName(System::IO::Path::GetFullPath(path)));
        auto json=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
        Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(path,json->Serialize(saved));
        LoadNames(nullptr,EventArgs::Empty);binding_=true;
        try{names_->SelectedIndex=remove?-1:names_->FindStringExact(name);if(remove)names_->Text="";}finally{binding_=false;}
    }catch(Exception^ ex){MessageBox::Show(this,ex->Message,"Interpolation presets",MessageBoxButtons::OK,MessageBoxIcon::Warning);}
}
void SpeechCurveEditor::PresetSelected(Object^,EventArgs^){
    if(binding_||names_->SelectedIndex<0)return;
    try{
        SpeechCurveSettings^ shape;
        if(ReadPresets()->TryGetValue(names_->SelectedItem->ToString(),shape)&&!shape_->Matches(shape)){
            Bind(shape);Changed(this,EventArgs::Empty);
        }
    }catch(Exception^ ex){MessageBox::Show(this,ex->Message,"Interpolation presets",MessageBoxButtons::OK,MessageBoxIcon::Warning);}
}
void SpeechCurveEditor::Bind(SpeechCurveSettings^ settings){
    if(shape_!=nullptr&&shape_->Matches(settings))return;
    shape_=settings->Copy();ShowShape();
}
void SpeechCurveEditor::ShowShape(){
    binding_=true;
    try{
        auto mode=shape_->Mode;
        bool custom=mode==FacialInterpolation::Bezier&&shape_->CustomBezier;
        mode_->SelectedIndex=custom?mode_->Items->Count-1:static_cast<int>(mode);
        auto curve=shape_->CreateCurve();
        auto a=curve->Keys[0];auto b=curve->Keys[curve->Keys->Count-1];
        // Display the real endpoint derivatives even for procedural presets.
        if(mode!=FacialInterpolation::Bezier||(!custom&&source_)){
            a->OutWeight=1./3;b->InWeight=1./3;
            if(mode!=FacialInterpolation::Cubic||source_){
                bool linear=mode==FacialInterpolation::Linear||mode==FacialInterpolation::AutoClamped||mode==FacialInterpolation::Bezier||mode==FacialInterpolation::Cubic;
                a->OutTangent=linear?1:mode==FacialInterpolation::EaseOut?3:0;
                b->InTangent=linear?1:mode==FacialInterpolation::EaseIn?3:0;
            }
            if(mode==FacialInterpolation::EaseInOut){a->OutWeight=1./6;b->InWeight=1./6;}
        }
        preview_->Bind(curve);DisplayHandles(nullptr,EventArgs::Empty);
    }finally{binding_=false;}
}
void SpeechCurveEditor::ModeChanged(Object^,EventArgs^){
    if(binding_||mode_->SelectedIndex<0)return;
    if(mode_->SelectedIndex==mode_->Items->Count-1){preview_->MakeCustom();Edited(preview_,EventArgs::Empty);return;}
    shape_=gcnew SpeechCurveSettings();shape_->Mode=static_cast<FacialInterpolation>(mode_->SelectedIndex);
    ShowShape();Changed(this,EventArgs::Empty);
}
void SpeechCurveEditor::DisplayHandles(Object^,EventArgs^){
    bool prior=binding_;binding_=true;
    try{
        auto keys=preview_->Curve->Keys;int i=preview_->Selection;
        bool mid=i>0&&i<keys->Count-1;
        auto a=keys[mid?i:0];auto b=keys[mid?i:keys->Count-1];
        for(int j=2;j<=3;++j){handles_[j]->Minimum=mid?-1000:0;handles_[j]->Maximum=mid?1000:3;}
        handles_[0]->Value=Decimal(b->InWeight);handles_[1]->Value=Decimal(a->OutWeight);
        handles_[2]->Value=Decimal(b->InTangent);handles_[3]->Value=Decimal(a->OutTangent);
    }finally{binding_=prior;}
}
void SpeechCurveEditor::Edited(Object^ sender,EventArgs^){
    if(binding_)return;
    if(sender!=preview_){
        preview_->MakeCustom();
        auto keys=preview_->Curve->Keys;int i=preview_->Selection;
        bool mid=i>0&&i<keys->Count-1;auto a=keys[mid?i:0];auto b=keys[mid?i:keys->Count-1];
        if(sender==handles_[0])b->InWeight=Decimal::ToDouble(handles_[0]->Value);
        if(sender==handles_[1])a->OutWeight=Decimal::ToDouble(handles_[1]->Value);
        if(sender==handles_[2])b->InTangent=Decimal::ToDouble(handles_[2]->Value);
        if(sender==handles_[3])a->OutTangent=Decimal::ToDouble(handles_[3]->Value);
    }
    auto keys=FacialAnimationGenerator::Copy(preview_->Curve)->Keys;
    auto first=keys[0];auto last=keys[keys->Count-1];
    auto s=gcnew SpeechCurveSettings();s->Mode=FacialInterpolation::Bezier;s->CustomBezier=true;
    s->OutWeight=first->OutWeight;s->InWeight=last->InWeight;s->OutSlope=first->OutTangent;s->InSlope=last->InTangent;
    if(keys->Count>2)s->Points=keys->GetRange(1,keys->Count-2);
    shape_=s;ShowShape();Changed(this,EventArgs::Empty);
}
}}
