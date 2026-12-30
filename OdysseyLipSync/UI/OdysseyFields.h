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
/// <summary>An editable combo with an owned component surface and custom scrollable popup.</summary>
ref class OdysseyScrollHost;
public ref class OdysseyComboBox : ComboBox
{
public:
    OdysseyComboBox();
    property bool WheelSelectsItems;
    ~OdysseyComboBox();
    property ListBox^ PopupList {ListBox^ get(){return popupList_;}}
    property OdysseyScrollHost^ PopupScrollHost {OdysseyScrollHost^ get();}
    property System::Drawing::Rectangle ButtonBounds { System::Drawing::Rectangle get(); }
protected:
    virtual void WndProc(Message% message) override;
    virtual bool ProcessCmdKey(Message% message,Keys keys) override;
    virtual void OnLayout(LayoutEventArgs^ e) override;
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnHandleDestroyed(EventArgs^ e) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnMouseWheel(MouseEventArgs^ e) override;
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
    ToolStripDropDown^ popup_;ListBox^ popupList_;Control^ popupHost_;
    bool opening_,popupMouse_,updatingPopup_,simpleLayout_;int popupOriginalIndex_;
    void OpenPopup();void ClosePopup(bool commit,bool restore);void PreparePopupList();void LayoutSimple();
    void PopupClosing(Object^ sender,ToolStripDropDownClosingEventArgs^ e);
    void PopupClosed(Object^ sender,ToolStripDropDownClosedEventArgs^ e);
    void PopupSelected(Object^ sender,EventArgs^ e);
    void PopupClicked(Object^ sender,MouseEventArgs^ e);
    void PopupKey(Object^ sender,KeyEventArgs^ e);
    void PopupDraw(Object^ sender,DrawItemEventArgs^ e);
    void PopupWheel(Object^ sender,MouseEventArgs^ e);
    void SelectWheel(int delta);int wheelDelta_;bool suppressNativePaint_;
    int automaticItemHeight_;
    bool printingEdit_,layingOutEdit_;
    void LayoutEditor();
    property System::Drawing::Rectangle TextBounds {System::Drawing::Rectangle get();}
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
    virtual void SetBoundsCore(int x,int y,int width,int height,BoundsSpecified specified) override;
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnFontChanged(EventArgs^ e) override;
    virtual void OnTextBoxResize(Object^ sender,EventArgs^ e) override;
    virtual void OnLayout(LayoutEventArgs^ e) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
private:
    Control^ nativeButtons_;
    OdysseySpinButtons^ buttons_;
    bool arranging_,sizing_;
    int requestedHeight_;
};
}}
