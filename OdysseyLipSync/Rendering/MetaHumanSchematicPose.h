#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Rendering {
    /// <summary>Normalized front projection of MetaHuman landmarks; coordinates are schematic, not DNA transforms.</summary>
    public ref class MetaHumanSchematicPose abstract sealed
    {
    public:
        static Dictionary<String^, PointF>^ Sample(Dictionary<String^, double>^ controls);
    };
}}
