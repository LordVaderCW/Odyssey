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
    static void Field(Graphics^ graphics,Rectangle bounds,String^ kind,int buttonWidth,bool enabled,bool selected);
    static void MenuItem(Graphics^ graphics,Rectangle bounds,bool enabled,bool selected);
    static void MenuSurface(Graphics^ graphics,Rectangle bounds,bool enabled);
};
}}
