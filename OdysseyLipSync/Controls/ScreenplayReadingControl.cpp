// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#define WIN32_LEAN_AND_MEAN
#include <Windows.h>
#include <Richedit.h>
#include "ScreenplayReadingControl.h"
#include "../UI/OdysseyUI.h"
using namespace System::Drawing;
using namespace System::Text;
using namespace System::Text::RegularExpressions;
using namespace System::Globalization;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
    ScreenplayReadingControl::ScreenplayReadingControl()
    {
        ReadOnly=true; DetectUrls=false; WordWrap=true; ScrollBars=RichTextBoxScrollBars::Vertical;
        BorderStyle=System::Windows::Forms::BorderStyle::None; BackColor=UI::OdysseyThemeManager::Palette->Panel;
        ForeColor=UI::OdysseyThemeManager::Palette->Text; Font=gcnew Drawing::Font("Segoe UI",11.0f);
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
    PreparedScreenplay^ ScreenplayReadingControl::Prepare(String^ source,array<Color>^ paletteColors)
    {return FormatSource(source,paletteColors,false);}
    PreparedScreenplay^ ScreenplayReadingControl::PreparePage(String^ source,array<Color>^ paletteColors)
    {return FormatSource(source,paletteColors,true);}
    PreparedScreenplay^ ScreenplayReadingControl::FormatSource(String^ source,array<Color>^ paletteColors,bool page)
    {
        if(source==nullptr) throw gcnew ArgumentNullException("source");
        if(source->Length>4000000) throw gcnew ArgumentException("Screenplay exceeds four million characters.","source");
        auto prepared=gcnew PreparedScreenplay();prepared->Source=source;prepared->Speech=gcnew List<Tuple<String^,String^,int,int>^>();
        auto background=paletteColors->Length>3?paletteColors[3]:Color::White;
        auto accent=paletteColors[1];
        auto cueBackground=Color::FromArgb((background.R*9+accent.R)/10,(background.G*9+accent.G)/10,(background.B*9+accent.B)/10);
        String^ colors="";for each(Color c in gcnew array<Color>{paletteColors[0],accent,paletteColors[2],cueBackground})colors+="\\red"+c.R+"\\green"+c.G+"\\blue"+c.B+";";
        auto rtf=gcnew StringBuilder("{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0 Segoe UI;}{\\f1 Courier New;}}{\\colortbl;"+colors+"}\\viewkind4\\uc1 ");
        if(page){
            prepared->SourceStarts=gcnew List<int>();prepared->PageStarts=gcnew List<int>();
            prepared->SceneStarts=gcnew List<int>();prepared->Scenes=gcnew List<String^>();
        }
        bool speaker=false; String^ character=""; int offset=0,nextSource=0;
        for each(String^ raw in source->Replace("\r\n","\n")->Replace("\r","\n")->Split('\n'))
        {
            int sourceStart=nextSource;nextSource+=raw->Length+1;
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
            else if(page && (text->EndsWith(" TO:") || text=="FADE OUT." || text=="FADE IN:")) role="transition";
            else if(text->StartsWith("(") && text->EndsWith(")")) role="delivery";
            else if(text->Length<=80 && Regex::IsMatch(text,"^\\p{Lu}[\\p{Lu}\\p{N} ._'’()—–-]*$")) role="speaker";
            else if(speaker) role="speech";
            // Animation metadata has its own typography and must never enter speech ranges.
            // Normalize the tagged spelling for display only; keep Source unchanged.
            if(text->StartsWith("[lipsync] ",StringComparison::OrdinalIgnoreCase))
            { role="lipsync";text="LipSync Directions: "+text->Substring(10)->Trim(); }
            else if(text->StartsWith("LipSync Directions:",StringComparison::OrdinalIgnoreCase))
            { role="lipsync";text="LipSync Directions:"+text->Substring(19); }
            if(text->Length==0) continue;
            if(page){
                prepared->SourceStarts->Add(sourceStart);prepared->PageStarts->Add(offset);
                if(role=="section"||role=="location"){
                    prepared->SceneStarts->Add(sourceStart);prepared->Scenes->Add(text);
                }
            }
            if(role=="speaker") character=text;
            if(role=="speech") prepared->Speech->Add(gcnew Tuple<String^,String^,int,int>(character,text,offset,text->Length));
            String^ style="\\f0\\fs22\\cf1\\li240\\ri240\\sb40\\sa140 ";
            if(role=="section" || role=="location" || role=="branch" || role=="branch-choice")
                style="\\f0\\fs26\\b\\cf2\\li240\\ri240\\sb240\\sa180 ";
            else if(role=="speaker") style="\\f1\\fs22\\b\\cf2\\li600\\ri360\\sb200\\sa40 ";
            else if(role=="speech") style="\\f1\\fs22\\cf1\\li600\\ri600\\sb0\\sa160 ";
            else if(role=="delivery") style="\\f0\\fs21\\i\\cf3\\li600\\ri600\\sb0\\sa80 ";
            else if(role=="stage" || role=="action") style="\\f0\\fs22\\i\\cf3\\li240\\ri240\\sb100\\sa160 ";
            else if(role=="note" || role=="unassigned") style="\\f0\\fs21\\cf3\\li240\\ri240\\sb40\\sa160 ";
            else if(role=="lipsync") style="\\f0\\fs20\\cf1\\highlight4\\li600\\ri600\\sb80\\sa120\\keepn ";
            if(page)
            {
                if(role=="speaker")style="\\f1\\fs23\\cf1\\qc\\sb260\\sa0 ";
                else if(role=="speech")style="\\f1\\fs23\\cf1\\li960\\ri840\\sb0\\sa20 ";
                else if(role=="delivery")style="\\f1\\fs22\\cf1\\li1440\\ri1080\\sb0\\sa0 ";
                else if(role=="transition")style="\\f1\\fs23\\cf1\\qr\\ri240\\sb240\\sa120 ";
                else if(role=="section" || role=="location")style="\\f1\\fs23\\cf1\\b\\li240\\ri240\\sb280\\sa140 ";
                else if(role=="" || role=="action" || role=="stage")style="\\f1\\fs23\\cf1\\li240\\ri240\\sb160\\sa100 ";
            }
            rtf->Append("\\pard\\plain ")->Append(style);
            if(role=="lipsync")rtf->Append("{\\b\\cf2 ")->Append(Escape("LipSync Directions:"))->Append("}")->Append(Escape(text->Substring(19)));
            else rtf->Append(Escape(text));
            rtf->Append("\\par\n");
            offset+=text->Length+1; // RichEdit represents each RTF paragraph break as one LF.
            if(role=="speaker") speaker=true;
            else if(role!="speech" && role!="delivery" && role!="stage" && role!="lipsync") speaker=false;
        }
        rtf->Append("}");prepared->Rtf=rtf->ToString();return prepared;
    }
    void ScreenplayReadingControl::LoadScreenplay(String^ source)
    {
        if(String::Equals(source_,source,StringComparison::Ordinal))return;
        auto colors=UI::OdysseyThemeManager::Palette;
        Install(Prepare(source,gcnew array<Color>{colors->Text,colors->Accent,colors->Muted,colors->Panel}));
    }
    void ScreenplayReadingControl::Install(PreparedScreenplay^ prepared)
    {
        if(prepared==nullptr)throw gcnew ArgumentNullException("prepared");
        pageStyle_=prepared->PageStarts!=nullptr;
        speech_=prepared->Speech;dialogue_=prepared->Dialogue==nullptr?gcnew Dictionary<String^,Tuple<int,int>^>():prepared->Dialogue;highlight_=nullptr;Rtf=prepared->Rtf;source_=prepared->Source;
        marginHeight_=0;Select(0,0);ScrollToCaret();ClearUndo();
    }
    void ScreenplayReadingControl::PrepareDialogue(PreparedScreenplay^ prepared,IList<Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>^ lines)
    {
        prepared->Dialogue=gcnew Dictionary<String^,Tuple<int,int>^>();
        auto occurrences=gcnew Dictionary<Tuple<String^,String^>^,Queue<Tuple<int,int>^>^>();
        for each(auto paragraph in prepared->Speech)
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
                prepared->Dialogue[line->Id]=ranges->Dequeue();
        }
    }
    void ScreenplayReadingControl::BindDialogue(IList<Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>^ lines)
    {auto prepared=gcnew PreparedScreenplay();prepared->Speech=speech_;PrepareDialogue(prepared,lines);dialogue_=prepared->Dialogue;}
    void ScreenplayReadingControl::OnVisibleChanged(EventArgs^ e)
    {
        RichTextBox::OnVisibleChanged(e);
        // Playback may have advanced while the user was viewing curves or matched lines.
        if(Visible && !Disposing && !IsDisposed && highlight_!=nullptr)
        {
            Select(highlight_->Item1,highlight_->Item2);
            CenterDialogue();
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
        Select(range->Item1,range->Item2); SelectionBackColor=UI::OdysseyThemeManager::Palette->Selected; CenterDialogue(); return true;
    }
    void ScreenplayReadingControl::OnResize(EventArgs^ e)
    {RichTextBox::OnResize(e);if(highlight_!=nullptr&&Visible)CenterDialogue();}
    void ScreenplayReadingControl::OnForeColorChanged(EventArgs^ e)
    {
        RichTextBox::OnForeColorChanged(e);if(source_==nullptr)return;
        int start=SelectionStart,length=SelectionLength;auto saved=gcnew Dictionary<String^,Tuple<int,int>^>(dialogue_);auto active=highlight_;auto source=source_;source_=nullptr;
        if(pageStyle_){
            auto p=UI::OdysseyThemeManager::Palette;
            Install(PreparePage(source,gcnew array<Color>{p->Text,p->Accent,p->Muted,p->Panel}));
        }else LoadScreenplay(source);
        dialogue_=saved;highlight_=active;Select(start,length);
        if(highlight_!=nullptr){Select(highlight_->Item1,highlight_->Item2);SelectionBackColor=UI::OdysseyThemeManager::Palette->Selected;CenterDialogue();}
    }
    void ScreenplayReadingControl::UpdateScrollMargins()
    {
        if(marginHeight_==ClientSize.Height||TextLength==0)return;
        marginHeight_=ClientSize.Height;int start=SelectionStart,length=SelectionLength;
        PARAFORMAT2 format={};format.cbSize=sizeof(format);format.dwMask=PFM_SPACEBEFORE;format.dySpaceBefore=ClientSize.Height*720/DeviceDpi;
        auto window=static_cast<HWND>(Handle.ToPointer());Select(0,0);SendMessageW(window,EM_SETPARAFORMAT,0,reinterpret_cast<LPARAM>(&format));
        format.dwMask=PFM_SPACEAFTER;format.dySpaceAfter=format.dySpaceBefore;Select(TextLength,0);SendMessageW(window,EM_SETPARAFORMAT,0,reinterpret_cast<LPARAM>(&format));Select(start,length);
    }
    void ScreenplayReadingControl::CenterDialogue()
    {
        if(highlight_==nullptr||!IsHandleCreated||!Visible||ClientSize.Height<Font->Height)return;
        UpdateScrollMargins();
        // RichEdit scroll coordinates are pixels, so wrapped paragraphs and mixed typography remain centered.
        Select(highlight_->Item1,highlight_->Item2);ScrollToCaret();
        auto first=GetPositionFromCharIndex(highlight_->Item1);
        auto last=GetPositionFromCharIndex(highlight_->Item1+Math::Max(0,highlight_->Item2-1));
        int middle=first.Y+Math::Min(ClientSize.Height-Font->Height,Math::Max(Font->Height,last.Y-first.Y+Font->Height))/2;
        POINT scroll={0,0};auto window=static_cast<HWND>(Handle.ToPointer());
        SendMessageW(window,WM_USER+221,0,reinterpret_cast<LPARAM>(&scroll));
        scroll.y=Math::Max(0,scroll.y+middle-ClientSize.Height/2);
        SendMessageW(window,WM_USER+222,0,reinterpret_cast<LPARAM>(&scroll));
    }
}}
