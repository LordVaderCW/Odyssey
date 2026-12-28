#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
public ref class OdysseyNavigationArtwork abstract sealed
{
public:
    static void Surface(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,String^ state);
    static void Symbol(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,bool alternate,String^ state);
    static void Header(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ text,Drawing::Font^ font,String^ state,SortOrder sort,HorizontalAlignment alignment);
    static Color Foreground(String^ state);
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
};
/// <summary>Buffered grid preserving native cells, editing, navigation and accessibility.</summary>
public ref class OdysseyGridView : DataGridView
{
public:
    OdysseyGridView();
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
};
/// <summary>Details presentation over the native list view selection, sorting and editing engine.</summary>
public ref class OdysseyListView : ListView
{
public:
    OdysseyListView();
protected:
    virtual void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs^ e) override;
    virtual void OnDrawItem(DrawListViewItemEventArgs^ e) override;
    virtual void OnDrawSubItem(DrawListViewSubItemEventArgs^ e) override;
    virtual void OnMouseMove(MouseEventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void WndProc(Message% m) override;
private:
    int hotItem_;
    bool paintingFrame_;
    String^ ItemState(ListViewItem^ item);
};
}}
