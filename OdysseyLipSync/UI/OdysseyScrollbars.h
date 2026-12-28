#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Supplied scrollbar artwork over native geometry and input handling.</summary>
public ref class OdysseyScrollbarArtwork abstract sealed
{
public:
    static void Install();
    static void Attach(Control^ control);
    static void Draw(Graphics^ graphics, Rectangle bounds, bool vertical, int arrowLength,
        int thumbStart, int thumbLength, bool enabled, bool dragging, bool firstEnabled, bool lastEnabled);
};
}}
