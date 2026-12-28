#pragma once
#include "OdysseyFields.h"
#include "OdysseyStandard.h"
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
public ref class OdysseyChromeArtwork abstract sealed
{
public:
    static void Surface(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,String^ state);
    static void Symbol(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,String^ state,bool mirror,bool vertical);
    static String^ State(ToolStripItem^ item);
    static Color Foreground(ToolStripItem^ item);
    static void Attach(Control^ control);
    static void AttachToolTip(ToolTip^ tip);
};
/// <summary>Native tooltip timing and placement with supplied owner-drawn artwork.</summary>
public ref class OdysseyToolTip : ToolTip
{
public:
    OdysseyToolTip(){OdysseyChromeArtwork::AttachToolTip(this);}
};
/// <summary>Reusable menu/status components retain native command, focus and hit testing.</summary>
public ref class OdysseyContextMenu : ContextMenuStrip
{
public: OdysseyContextMenu();
protected: virtual ToolStripItem^ CreateDefaultItem(String^ text,System::Drawing::Image^ image,EventHandler^ click) override;
};
public ref class OdysseyDropDownMenu : ToolStripDropDownMenu
{
public: OdysseyDropDownMenu();
protected: virtual ToolStripItem^ CreateDefaultItem(String^ text,System::Drawing::Image^ image,EventHandler^ click) override;
};
public ref class OdysseyStatusBar : StatusStrip
{
public: OdysseyStatusBar();
};
public ref class OdysseyToolbarButton : ToolStripButton
{
public:
    OdysseyToolbarButton(){}
    OdysseyToolbarButton(String^ text):ToolStripButton(text){}
    OdysseyToolbarButton(String^ text,System::Drawing::Image^ image,EventHandler^ click):ToolStripButton(text,image,click){}
};
public ref class OdysseyMenuItem : ToolStripMenuItem
{
public:
    OdysseyMenuItem(){}
    OdysseyMenuItem(String^ text):ToolStripMenuItem(text){}
    OdysseyMenuItem(String^ text,System::Drawing::Image^ image,EventHandler^ click):ToolStripMenuItem(text,image,click){}
protected:
    virtual ToolStripDropDown^ CreateDefaultDropDown() override;
};
public ref class OdysseyToolbarDropDownButton : ToolStripDropDownButton
{
public:
    OdysseyToolbarDropDownButton(){}
    OdysseyToolbarDropDownButton(String^ text):ToolStripDropDownButton(text){}
protected:
    virtual ToolStripDropDown^ CreateDefaultDropDown() override;
};
public ref class OdysseyStatusItem : ToolStripStatusLabel
{
public:
    OdysseyStatusItem(){}
    OdysseyStatusItem(String^ text):ToolStripStatusLabel(text){}
};
public ref class OdysseyMenuSeparator : ToolStripSeparator {};
public ref class OdysseyToolbarComboBox : ToolStripControlHost
{
public:
    OdysseyToolbarComboBox():ToolStripControlHost(gcnew OdysseyComboBox())
    { ComboBox->SelectedIndexChanged+=gcnew EventHandler(this,&OdysseyToolbarComboBox::SelectionChanged); }
    property UI::OdysseyComboBox^ ComboBox { UI::OdysseyComboBox^ get(){return safe_cast<UI::OdysseyComboBox^>(Control);} }
    property System::Windows::Forms::ComboBox::ObjectCollection^ Items { System::Windows::Forms::ComboBox::ObjectCollection^ get(){return ComboBox->Items;} }
    property ComboBoxStyle DropDownStyle { ComboBoxStyle get(){return ComboBox->DropDownStyle;} void set(ComboBoxStyle value){ComboBox->DropDownStyle=value;} }
    property int SelectedIndex { int get(){return ComboBox->SelectedIndex;} void set(int value){ComboBox->SelectedIndex=value;} }
    event EventHandler^ SelectedIndexChanged;
private:
    void SelectionChanged(Object^,EventArgs^ e){SelectedIndexChanged(this,e);}
};
public ref class OdysseyToolbarTextBox : ToolStripControlHost
{
public:
    OdysseyToolbarTextBox():ToolStripControlHost(gcnew OdysseyTextBox()){}
    property UI::OdysseyTextBox^ TextBox { UI::OdysseyTextBox^ get(){return safe_cast<UI::OdysseyTextBox^>(Control);} }
};
}}
