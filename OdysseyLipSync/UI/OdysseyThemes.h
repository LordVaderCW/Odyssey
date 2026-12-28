#pragma once
using namespace System;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace UI {
/// <summary>Versioned Odyssey Markup theme; colors are opaque #RRGGBB role values.</summary>
public ref class OdysseyThemeDefinition sealed
{
public:
    OdysseyThemeDefinition(){Version=1;Name="Light";BasePreset="Light";Colors=gcnew Dictionary<String^,String^>(StringComparer::Ordinal);}
    property int Version;
    property String^ Name;
    property String^ BasePreset;
    property Dictionary<String^,String^>^ Colors;
    OdysseyThemeDefinition^ Copy();
};
}}
