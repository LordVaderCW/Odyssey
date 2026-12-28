#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
public ref class OdysseyChromeArtwork abstract sealed
{
public:
    static void Surface(Graphics^ graphics,Rectangle bounds,String^ kind,String^ state);
    static void Symbol(Graphics^ graphics,Rectangle bounds,String^ kind,String^ state,bool mirror,bool vertical);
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
}}
