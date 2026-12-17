// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Rendering {
    /// <summary>Articulated schematic topology, not a character DNA mesh. Uses the same FDS controls as Unreal.</summary>
    public ref class MouthWireTopology abstract sealed
    {
    public:
        /// <summary>Draws colored, articulated wire edges into a caller-owned GDI+ surface.</summary>
        static void Draw(Graphics^ graphics, Dictionary<String^, double>^ controls, float x, float y, float scale);
        /// <summary>Samples upper/lower lip ribbons for rendering and closure regression checks.</summary>
        static array<PointF>^ Lip(Dictionary<String^, double>^ controls, bool upper);
    private:
        static void Edge(Graphics^ graphics, Pen^ pen, PointF a, PointF b);
        static float Value(Dictionary<String^, double>^ controls, String^ stem);
    };
}}
