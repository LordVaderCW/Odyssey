// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../UI/OdysseyStandard.h"
using namespace System;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Controls {
    public ref class PreparedScreenplay sealed {
    public:
        String^ Source;String^ Rtf;
        // Writer only. These are character offsets, independent of RichEdit wrapping.
        System::Collections::Generic::List<int> ^SourceStarts, ^PageStarts, ^SceneStarts;
        System::Collections::Generic::List<String^>^ Scenes;
        System::Collections::Generic::Dictionary<String^,Tuple<int,int>^>^ Dialogue;
        System::Collections::Generic::List<Tuple<String^,String^,int,int>^>^ Speech;
    };
    /// <summary>Read-only screenplay typography over the original tagged or plain source.</summary>
    public ref class ScreenplayReadingControl sealed : public UI::OdysseyRichTextBox
    {
    public:
        ScreenplayReadingControl();
        /// <summary>Formats paragraph roles without modifying source text or persistent identifiers.</summary>
        void LoadScreenplay(String^ source);
        static PreparedScreenplay^ Prepare(String^ source,array<System::Drawing::Color>^ colors);
        static PreparedScreenplay^ PreparePage(String^ source,array<System::Drawing::Color>^ colors);
        void Install(PreparedScreenplay^ prepared);
        static void PrepareDialogue(PreparedScreenplay^ prepared,System::Collections::Generic::IList<Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>^ lines);
        /// <summary>Associates saved dialogue identities with rendered speech paragraphs in source order.</summary>
        void BindDialogue(System::Collections::Generic::IList<Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>^ lines);
        /// <summary>Highlights and reveals a dialogue paragraph without taking keyboard focus.</summary>
        bool HighlightDialogue(String^ id);
    protected:
        virtual void OnVisibleChanged(EventArgs^ e) override;
        virtual void OnResize(EventArgs^ e) override;
        virtual void OnForeColorChanged(EventArgs^ e) override;
    private:
        String^ source_;
        bool pageStyle_;
        System::Collections::Generic::List<Tuple<String^,String^,int,int>^>^ speech_;
        System::Collections::Generic::Dictionary<String^,Tuple<int,int>^>^ dialogue_;
        Tuple<int,int>^ highlight_;
        void CenterDialogue();
        void UpdateScrollMargins();
        int marginHeight_;
        static PreparedScreenplay^ FormatSource(String^ source,array<System::Drawing::Color>^ colors,bool page);
        static String^ Escape(String^ text);
    };
}}
