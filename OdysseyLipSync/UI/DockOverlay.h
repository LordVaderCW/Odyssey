#pragma once
#include "OdysseyWindow.h"
#include "OdysseyUI.h"
namespace OdysseyLipSync { namespace UI {
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
enum class EditorDrop { Outside, Group, Left, Right, Top, Bottom };

// Non-activating, mouse-transparent surfaces keep capture with the tab or title bar.
ref class EditorDockOverlay sealed : public OdysseyWindow {
    bool guides_;
    int unit_;
    EditorDrop hot_;
    Rectangle Tile(EditorDrop drop){
        int x=1,y=1;
        if(drop==EditorDrop::Left)x=0;
        if(drop==EditorDrop::Right)x=2;
        if(drop==EditorDrop::Top)y=0;
        if(drop==EditorDrop::Bottom)y=2;
        return Rectangle(x*unit_+1,y*unit_+1,unit_-2,unit_-2);
    }
public:
    EditorDockOverlay(bool guides){
        guides_=guides;ShowInTaskbar=false;DoubleBuffered=true;
        FormBorderStyle=System::Windows::Forms::FormBorderStyle::None;
        StartPosition=FormStartPosition::Manual;
        if(guides_){BackColor=Color::Magenta;TransparencyKey=BackColor;Opacity=.95;}
        else{BackColor=Color::FromArgb(32,152,213);Opacity=.32;}
    }
    void Place(Form^ owner,Rectangle area,EditorDrop drop){
        if(Bounds!=area)Bounds=area;
        if(hot_!=drop){hot_=drop;Invalidate();}
        if(!Visible)Show(owner);
    }
    bool sides_,rows_,group_;
    EditorDrop Target(Rectangle area,Point screen,int unit,bool group,bool split,bool compact){
        unit_=unit;
        group_=group;sides_=split&&area.Width>=unit*(compact?13:20);rows_=split&&area.Height>=unit*(compact?10:14);
        Point local=Point(screen.X-area.X,screen.Y-area.Y);
        Point center=Point(local.X-(area.Width-3*unit)/2,local.Y-(area.Height-3*unit)/2);
        if(group&&local.Y<unit)return EditorDrop::Group;
        if(group&&Tile(EditorDrop::Group).Contains(center))return EditorDrop::Group;
        if(sides_&&(Tile(EditorDrop::Left).Contains(center)||local.X<area.Width/6))return EditorDrop::Left;
        if(sides_&&(Tile(EditorDrop::Right).Contains(center)||local.X>=area.Width-area.Width/6))return EditorDrop::Right;
        if(rows_&&(Tile(EditorDrop::Top).Contains(center)||local.Y<area.Height/6))return EditorDrop::Top;
        if(rows_&&(Tile(EditorDrop::Bottom).Contains(center)||local.Y>=area.Height-area.Height/6))return EditorDrop::Bottom;
        return EditorDrop::Outside;
    }
protected:
    virtual property bool ShowWithoutActivation { bool get() override{return true;} }
    virtual property System::Windows::Forms::CreateParams^ CreateParams {
        System::Windows::Forms::CreateParams^ get() override{
            auto value=Form::CreateParams;value->ExStyle|=0x080000A0;return value;
        }
    }
    virtual void WndProc(Message% message) override{
        if(message.Msg==0x84){message.Result=IntPtr(-1);return;}
        Form::WndProc(message);
    }
    virtual void OnPaint(PaintEventArgs^ e) override{
        Form::OnPaint(e);auto g=e->Graphics;
        if(!guides_){
            g->DrawRectangle(OdysseyDrawing::Pen(Color::Navy),0,0,Width-1,Height-1);
            return;
        }
        for(int i=1;i<=5;++i){
            auto drop=static_cast<EditorDrop>(i);
            if((i==1&&!group_)||(i>=2&&i<=3&&!sides_)||(i>=4&&!rows_))continue;
            auto rect=Tile(drop);
            auto edge=OdysseyDrawing::Pen(Color::White);
            g->FillRectangle(OdysseyDrawing::Brush(drop==hot_?Color::FromArgb(0,135,92):Color::FromArgb(15,53,80)),rect);
            g->DrawRectangle(edge,rect);
            rect.Inflate(-unit_/5,-unit_/5);
            auto band=rect;
            if(i==1)band.Height=unit_/7;
            if(i==2||i==3){band.Width/=2;if(i==3)band.X=rect.Right-band.Width;}
            if(i==4||i==5){band.Height/=2;if(i==5)band.Y=rect.Bottom-band.Height;}
            g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(86,232,192)),band);
            g->DrawRectangle(edge,rect);
        }
    }
};

}}
