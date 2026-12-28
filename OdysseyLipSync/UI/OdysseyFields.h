#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
public ref class OdysseyFieldArtwork abstract sealed
{
public:
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
    static void Field(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,int buttonWidth,bool enabled,bool selected);
    static void MenuItem(Graphics^ graphics,System::Drawing::Rectangle bounds,bool enabled,bool selected);
    static void MenuSurface(Graphics^ graphics,System::Drawing::Rectangle bounds,bool enabled);
};
/// <summary>A native combo box with an owned, buffered component surface.</summary>
public ref class OdysseyComboBox : ComboBox
{
public:
    OdysseyComboBox();
    property System::Drawing::Rectangle ButtonBounds { System::Drawing::Rectangle get(); }
protected:
    virtual void WndProc(Message% message) override;
    virtual void OnHandleDestroyed(EventArgs^ e) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnDrawItem(DrawItemEventArgs^ e) override;
    virtual void OnFontChanged(EventArgs^ e) override;
    virtual void OnDropDownStyleChanged(EventArgs^ e) override;
    virtual void OnDropDown(EventArgs^ e) override;
    virtual void OnDropDownClosed(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
private:
    int automaticItemHeight_;
    bool printingEdit_;
    IntPtr editBackgroundBrush_;
    int editBackgroundColor_;
};
ref class OdysseySpinButtons;
/// <summary>Retains the native editor, range validation and spin-repeat engine.</summary>
public ref class OdysseyNumericUpDown : NumericUpDown
{
public:
    OdysseyNumericUpDown();
    property System::Drawing::Rectangle ButtonBounds { System::Drawing::Rectangle get(); }
protected:
    virtual void OnLayout(LayoutEventArgs^ e) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
private:
    Control^ nativeButtons_;
    OdysseySpinButtons^ buttons_;
    bool arranging_;
};
}}
