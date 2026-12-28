#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Supplied standard artwork over native input and selection behavior.</summary>
public ref class OdysseyStandardArtwork abstract sealed
{
public:
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
    static void Surface(Graphics^ graphics,Rectangle bounds,String^ kind,String^ state);
    static Color ListItem(ListBox^ list,DrawItemEventArgs^ e);
};
}}
