#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Layout artwork over native containers and progress controls.</summary>
public ref class OdysseyLayoutArtwork abstract sealed
{
public:
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
    static void Frame(Graphics^ graphics,Rectangle bounds,String^ kind,String^ state);
    static void Splitter(Graphics^ graphics,Rectangle bounds,bool vertical,String^ state);
    static void Separator(Graphics^ graphics,Rectangle bounds,bool vertical,bool enabled);
    static void Progress(Graphics^ graphics,Rectangle bounds,bool vertical,bool enabled,int minimum,int maximum,int value,bool marquee,double phase,bool reverse);
};
}}
