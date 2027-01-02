#pragma once
#include "../UI/OdysseyUI.h"
namespace OdysseyLipSync { namespace Controls {
    // Plot colors are independent of the surrounding control chrome.
    ref class AnimationPlotColors abstract sealed
    {
    public:
        static property bool Dark { bool get(){return UI::OdysseyThemeManager::BasePreset=="Dark";} }
        static property System::Drawing::Color Background { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->PlotBackground;} }
        static property System::Drawing::Color Grid { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->PlotGrid;} }
        static property System::Drawing::Color Text { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->PlotText;} }
        static property System::Drawing::Color Primary { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->PlotPrimary;} }
        static property System::Drawing::Color Playhead { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->PlotPlayhead;} }
        static property System::Drawing::Color Waveform { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->Waveform;} }
        static property System::Drawing::Color Ruler { System::Drawing::Color get(){return System::Drawing::Color::FromArgb(54,69,84);} }
        static property System::Drawing::Color RulerEdge { System::Drawing::Color get(){return System::Drawing::Color::FromArgb(40,52,65);} }
        static property System::Drawing::Color RulerTick { System::Drawing::Color get(){return System::Drawing::Color::FromArgb(163,183,201);} }
        static property System::Drawing::Color RulerText { System::Drawing::Color get(){return System::Drawing::Color::WhiteSmoke;} }
        static property System::Drawing::Color RulerHead { System::Drawing::Color get(){return System::Drawing::Color::FromArgb(255,191,50);} }
        static System::Drawing::Color Track(int index)
        {
            auto colors=UI::OdysseyThemeManager::Palette->PlotTracks;
            return colors[System::Math::Abs(index)%colors->Length];
        }
    };
}}
