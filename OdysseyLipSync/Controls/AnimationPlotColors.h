#pragma once
#include "../UI/OdysseyUI.h"
namespace OdysseyLipSync { namespace Controls {
    // Plot colors are independent of the surrounding control chrome.
    ref class AnimationPlotColors abstract sealed
    {
    public:
        static property bool Dark { bool get(){return UI::OdysseyThemeManager::Preset=="Dark";} }
        static property System::Drawing::Color Background { System::Drawing::Color get(){return Dark?UI::OdysseyThemeManager::Palette->Viewport:System::Drawing::Color::FromArgb(247,250,252);} }
        static property System::Drawing::Color Grid { System::Drawing::Color get(){return Dark?UI::OdysseyThemeManager::Palette->ViewportGrid:System::Drawing::Color::FromArgb(204,217,227);} }
        static property System::Drawing::Color Text { System::Drawing::Color get(){return Dark?UI::OdysseyThemeManager::Palette->ViewportText:System::Drawing::Color::FromArgb(24,43,58);} }
        static property System::Drawing::Color Primary { System::Drawing::Color get(){return Dark?UI::OdysseyThemeManager::Palette->Geometry:System::Drawing::Color::FromArgb(0,101,140);} }
        static property System::Drawing::Color Playhead { System::Drawing::Color get(){return Dark?UI::OdysseyThemeManager::Palette->Playhead:System::Drawing::Color::FromArgb(140,98,0);} }
        static property System::Drawing::Color Waveform { System::Drawing::Color get(){return UI::OdysseyThemeManager::Palette->Waveform;} }
        static System::Drawing::Color Track(int index)
        {
            if(Dark)return UI::OdysseyThemeManager::Track(index);
            switch(System::Math::Abs(index)%6)
            {
                case 0:return Primary;
                case 1:return System::Drawing::Color::FromArgb(8,122,80);
                case 2:return System::Drawing::Color::FromArgb(139,62,149);
                case 3:return Playhead;
                case 4:return System::Drawing::Color::FromArgb(174,65,35);
                default:return System::Drawing::Color::FromArgb(88,78,164);
            }
        }
    };
}}
