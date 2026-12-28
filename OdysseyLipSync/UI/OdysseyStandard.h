#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Shared component drawing used by the derived standard controls.</summary>
public ref class OdysseyStandardArtwork abstract sealed
{
public:
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
    static void Surface(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,String^ state);
    static Color ListItem(ListBox^ list,DrawItemEventArgs^ e);
    static void Frame(Control^ control,Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,int edge);
    static void InvalidateFrame(Control^ control);
};
public ref class OdysseyTextBox : TextBox
{
public:
    OdysseyTextBox();
protected:
    virtual void WndProc(Message% m) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
private: bool paintingFrame_;
};
public ref class OdysseyRichTextBox : RichTextBox
{
public:
    OdysseyRichTextBox();
protected:
    virtual void WndProc(Message% m) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnVScroll(EventArgs^ e) override;
    virtual void OnHScroll(EventArgs^ e) override;
private: bool paintingFrame_;
};
public ref class OdysseyListBox : ListBox
{
public:
    OdysseyListBox();
    ~OdysseyListBox();
protected:
    virtual void WndProc(Message% m) override;
    virtual void OnDrawItem(DrawItemEventArgs^ e) override;
    virtual void OnFontChanged(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnMouseMove(MouseEventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
private: bool paintingFrame_,paintingClient_,printingClient_; int hotItem_,automaticItemHeight_; BufferedGraphicsContext^ clientBuffer_;
};
}}
