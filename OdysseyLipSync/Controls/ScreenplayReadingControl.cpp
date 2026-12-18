// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "ScreenplayReadingControl.h"
using namespace System::Drawing;
using namespace System::Text;
using namespace System::Text::RegularExpressions;
using namespace System::Globalization;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
    ScreenplayReadingControl::ScreenplayReadingControl()
    {
        ReadOnly=true; DetectUrls=false; WordWrap=true; ScrollBars=RichTextBoxScrollBars::Vertical;
        BorderStyle=System::Windows::Forms::BorderStyle::None; BackColor=Color::White;
        ForeColor=Color::FromArgb(32,38,45); Font=gcnew Drawing::Font("Segoe UI",11.0f);
        HideSelection=false; Dock=DockStyle::Fill; AccessibleName="Formatted screenplay";
        speech_=gcnew List<Tuple<String^,String^,int,int>^>(); dialogue_=gcnew Dictionary<String^,Tuple<int,int>^>();
    }
    String^ ScreenplayReadingControl::Escape(String^ text)
    {
        auto result=gcnew StringBuilder();
        for each(wchar_t c in text)
        {
            if(c=='\\' || c=='{' || c=='}') result->Append("\\")->Append(c);
            else if(c=='\t') result->Append("\\tab ");
            else if(c>127) result->Append("\\u")->Append((c>32767?static_cast<int>(c)-65536:static_cast<int>(c)).ToString(CultureInfo::InvariantCulture))->Append("?");
            else if(c>=32) result->Append(c);
        }
        return result->ToString();
    }
    void ScreenplayReadingControl::LoadScreenplay(String^ source)
    {
        if(source==nullptr) throw gcnew ArgumentNullException("source");
        if(source->Length>4000000) throw gcnew ArgumentException("Screenplay exceeds four million characters.","source");
        if(String::Equals(source_,source,StringComparison::Ordinal)) return;
        speech_->Clear(); dialogue_->Clear(); highlight_=nullptr;
        auto rtf=gcnew StringBuilder("{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0 Segoe UI;}{\\f1 Courier New;}}{\\colortbl;\\red32\\green38\\blue45;\\red38\\green70\\blue105;\\red92\\green99\\blue108;}\\viewkind4\\uc1 ");
        bool speaker=false; String^ character=""; int offset=0;
        for each(String^ raw in source->Replace("\r\n","\n")->Replace("\r","\n")->Split('\n'))
        {
            String^ text=raw->Trim();
            if(text->Length==0) { speaker=false; continue; }
            // Only structural tags at paragraph boundaries are hidden. Brackets in prose remain literal.
            text=Regex::Replace(text,"^\\[id=[0-9a-fA-F-]{36}\\]\\s*","");
            if(text->Length==0) continue;
            auto tag=Regex::Match(text,"^\\[(section|note|unassigned|speaker|speech|stage|action|delivery|location|branch|branch-choice)\\](?:\\s+|$)");
            String^ role="";
            if(tag->Success) { role=tag->Groups[1]->Value; text=text->Substring(tag->Length); }
            else if(text=="#" || text=="##") continue;
            else if(text->StartsWith("## ")) { role="section"; text=text->Substring(3); }
            else if(text->StartsWith("# ")) { role="section"; text=text->Substring(2); }
            else if(Regex::IsMatch(text,"^(INT\\.|EXT\\.|INT/EXT\\.|SCENE |ACT |CHAPTER )",RegexOptions::IgnoreCase)) role="section";
            else if(text->StartsWith("(") && text->EndsWith(")")) role="delivery";
            else if(text->Length<=80 && Regex::IsMatch(text,"^\\p{Lu}[\\p{Lu}\\p{N} ._'’()—–-]*$")) role="speaker";
            else if(speaker) role="speech";
            if(text->Length==0) continue;
            if(role=="speaker") character=text;
            if(role=="speech") speech_->Add(gcnew Tuple<String^,String^,int,int>(character,text,offset,text->Length));
            String^ style="\\f0\\fs22\\cf1\\li240\\ri240\\sb40\\sa140 ";
            if(role=="section" || role=="location" || role=="branch" || role=="branch-choice")
                style="\\f0\\fs26\\b\\cf2\\li240\\ri240\\sb240\\sa180 ";
            else if(role=="speaker") style="\\f1\\fs22\\b\\cf2\\li600\\ri360\\sb200\\sa40 ";
            else if(role=="speech") style="\\f1\\fs22\\cf1\\li600\\ri600\\sb0\\sa160 ";
            else if(role=="delivery") style="\\f0\\fs21\\i\\cf3\\li600\\ri600\\sb0\\sa80 ";
            else if(role=="stage" || role=="action") style="\\f0\\fs22\\i\\cf3\\li240\\ri240\\sb100\\sa160 ";
            else if(role=="note" || role=="unassigned") style="\\f0\\fs21\\cf3\\li240\\ri240\\sb40\\sa160 ";
            rtf->Append("\\pard\\plain ")->Append(style)->Append(Escape(text))->Append("\\par\n");
            offset+=text->Length+1; // RichEdit represents each RTF paragraph break as one LF.
            if(role=="speaker") speaker=true;
            else if(role!="speech" && role!="delivery" && role!="stage") speaker=false;
        }
        rtf->Append("}"); Rtf=rtf->ToString(); source_=source; Select(0,0); ScrollToCaret(); ClearUndo();
    }
    void ScreenplayReadingControl::BindDialogue(IList<Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>^ lines)
    {
        dialogue_->Clear();
        auto occurrences=gcnew Dictionary<Tuple<String^,String^>^,Queue<Tuple<int,int>^>^>();
        for each(auto paragraph in speech_)
        {
            String^ spoken=Regex::Replace(Regex::Replace(paragraph->Item2,"\\[([^\\]\\r\\n]{1,160})\\]",""),"[ \\t]{2,}"," ")->Trim();
            auto key=gcnew Tuple<String^,String^>(paragraph->Item1,spoken);
            Queue<Tuple<int,int>^>^ ranges;
            if(!occurrences->TryGetValue(key,ranges)) { ranges=gcnew Queue<Tuple<int,int>^>(); occurrences->Add(key,ranges); }
            ranges->Enqueue(gcnew Tuple<int,int>(paragraph->Item3,paragraph->Item4));
        }
        for each(auto line in lines)
        {
            Queue<Tuple<int,int>^>^ ranges;
            if(occurrences->TryGetValue(gcnew Tuple<String^,String^>(line->Character,line->Text),ranges) && ranges->Count>0)
                dialogue_[line->Id]=ranges->Dequeue();
        }
    }
    void ScreenplayReadingControl::OnVisibleChanged(EventArgs^ e)
    {
        RichTextBox::OnVisibleChanged(e);
        // Playback may have advanced while the user was viewing curves or matched lines.
        if(Visible && !Disposing && !IsDisposed && highlight_!=nullptr)
        {
            Select(highlight_->Item1,highlight_->Item2);
            ScrollToCaret();
        }
    }
    bool ScreenplayReadingControl::HighlightDialogue(String^ id)
    {
        Tuple<int,int>^ range=nullptr;
        if(id!=nullptr) dialogue_->TryGetValue(id,range);
        if(Object::ReferenceEquals(range,highlight_)) return range!=nullptr;
        if(highlight_!=nullptr) { Select(highlight_->Item1,highlight_->Item2); SelectionBackColor=BackColor; }
        highlight_=range;
        if(range==nullptr) { Select(SelectionStart,0); return false; }
        Select(range->Item1,range->Item2); SelectionBackColor=Color::FromArgb(218,235,252); ScrollToCaret(); return true;
    }
}}
