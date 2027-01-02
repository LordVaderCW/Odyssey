#pragma once
#include "OdysseyUI.h"

namespace OdysseyLipSync { namespace UI {
    // A local set of examples. No application commands, project bindings or
    // dock targets are registered by the sample controls.
    ref class SettingsControlPreview sealed : OdysseyPanel {
        // Keep all examples in view as the settings page scrolls. Each column
        // has a fixed vertical budget even at the largest saved dimensions.
        bool arranging_;
        OdysseyControlPreferences^ draft_;
        OdysseyToolBar ^header_, ^toolbar_, ^ribbon_;
        ToolStripLabel^ title_;
        OdysseyTabControl^ tabs_;
        OdysseyPanel^ commands_;
        OdysseyButton^ action_;
        OdysseyTextBox^ field_;
        OdysseySplitContainer^ split_;
        OdysseyScrollHost^ listHost_;
        OdysseyListBox^ list_;
        OdysseySectionHeader^ section_;
        OdysseyPanel^ body_;
        Timer^ timer_;
        System::Diagnostics::Stopwatch^ clock_;
        int from_,to_,duration_;

        int Px(int amount){return OdysseyThemeManager::Scale(this,amount);}
        OdysseyToolBar^ Tools(bool ribbon){
            auto bar=gcnew OdysseyToolBar();bar->CommandRibbon=ribbon;bar->CanOverflow=false;
            auto names=ribbon?gcnew array<String^>{"New","Open"}:gcnew array<String^>{"New","Open","Save"};
            for each(String^ name in names){
                auto button=gcnew OdysseyToolbarButton(name);auto key=name->ToLowerInvariant();
                button->Tag=key;button->Image=ribbon?OdysseyIconRegistry::GetRibbon(key,24):OdysseyIconRegistry::Get(key,24);
                button->DisplayStyle=ribbon?ToolStripItemDisplayStyle::ImageAndText:ToolStripItemDisplayStyle::Image;
                button->TextImageRelation=TextImageRelation::ImageAboveText;
                button->ToolTipText=name+" (preview)";button->Margin=System::Windows::Forms::Padding(1,0,1,0);
                bar->Items->Add(button);
            }
            return bar;
        }
        void BuildHeader(){
            header_=gcnew OdysseyToolBar();header_->Tag="active-panel-header";
            header_->CanOverflow=false;header_->AutoSize=false;
            title_=gcnew ToolStripLabel("Control preview");title_->AutoSize=false;
            title_->ToolTipText="Examples are scaled to fit. Save applies the full sizes.";
            title_->Font=OdysseyThemeManager::PanelTitleFont;title_->Margin=System::Windows::Forms::Padding(0);
            header_->Items->Add(title_);
            for each(String^ key in gcnew array<String^>{"close","maximize","panel-options"}){
                auto b=gcnew OdysseyToolbarButton();b->Alignment=ToolStripItemAlignment::Right;
                b->Tag=key;b->AutoSize=false;b->DisplayStyle=ToolStripItemDisplayStyle::Image;
                b->ImageScaling=ToolStripItemImageScaling::None;b->Margin=System::Windows::Forms::Padding(0);
                header_->Items->Add(b);
            }
            header_->Layout+=gcnew LayoutEventHandler(this,&SettingsControlPreview::SizeTitle);
        }
        void SizeTitle(Object^,LayoutEventArgs^){
            if(draft_==nullptr)return;
            int width=header_->DisplayRectangle.Width-Px(draft_->HeaderButtonPadding);
            for(int i=1;i<header_->Items->Count;++i)if(header_->Items[i]->Available)width-=header_->Items[i]->Width;
            title_->Size=Drawing::Size(Math::Max(1,width),Math::Max(1,header_->Height-header_->Padding.Vertical));
        }
        void UpdateHeader(){
            auto p=draft_;header_->SuspendLayout();
            try{
                header_->PreviewPreferences=p;header_->SizePanelHeader(p);
                int size=Px(Math::Max(p->IconWidth,p->IconHeight));
                title_->Image=OdysseyIconRegistry::Get("dna",size);
                title_->DisplayStyle=p->ShowPanelIcons?ToolStripItemDisplayStyle::ImageAndText:ToolStripItemDisplayStyle::Text;
                for(int i=1;i<4;++i){
                    auto item=header_->Items[i];
                    item->Image=OdysseyIconRegistry::Get(safe_cast<String^>(item->Tag),size);
                    item->Size=Drawing::Size(Px(p->IconWidth+2*p->HeaderButtonPadding),Px(p->IconHeight+2*p->HeaderButtonPadding));
                    item->Available=i==1?p->ShowPanelCloseButtons:i==2?p->ShowPanelMaximizeButtons:p->ShowPanelMenus;
                }
            }finally{header_->ResumeLayout(true);}
        }
        void BuildTabs(){
            tabs_=gcnew OdysseyTabControl();
            for each(String^ name in gcnew array<String^>{"Poses","Tracks"}){
                auto tab=gcnew TabPage(name);
                auto choice=gcnew OdysseyComboBox();choice->DropDownStyle=ComboBoxStyle::DropDownList;
                choice->Items->AddRange(name=="Poses"?gcnew array<String^>{"Neutral","Smile","Frown"}:
                    gcnew array<String^>{"Linear","SmoothStep","Bezier"});
                choice->AccessibleName=name+" preview";choice->SelectedIndex=0;choice->Dock=DockStyle::Top;
                tab->Controls->Add(choice);tabs_->TabPages->Add(tab);
            }
        }
        void BuildCommands(){
            commands_=gcnew OdysseyPanel();
            field_=gcnew OdysseyTextBox();field_->Text="Frame 24";field_->ReadOnly=true;
            action_=gcnew OdysseyButton();action_->Text="Set key";
            commands_->Controls->Add(field_);commands_->Controls->Add(action_);
        }
        void BuildList(){
            split_=gcnew OdysseySplitContainer();split_->Width=Px(210);split_->SplitterDistance=Px(102);
            list_=gcnew OdysseyListBox();list_->IntegralHeight=false;
            list_->Items->AddRange(gcnew array<String^>{"Jaw","Lips","Tongue","Brows","Eyes","Cheeks","Nose","Chin"});
            list_->SelectedIndex=0;listHost_=gcnew OdysseyScrollHost(list_);listHost_->Dock=DockStyle::Fill;
            split_->Panel1->Controls->Add(listHost_);
            split_->Panel1MinSize=Px(78);split_->Panel2MinSize=Px(78);
        }
        void BuildDropdown(){
            section_=gcnew OdysseySectionHeader();section_->AccessibleName="Face";section_->Expanded=true;
            section_->Dock=DockStyle::Top;section_->Click+=gcnew EventHandler(this,&SettingsControlPreview::Toggle);
            body_=gcnew OdysseyPanel();body_->Dock=DockStyle::Top;body_->Height=Px(52);
            for each(String^ name in gcnew array<String^>{"Smile","Blink"}){
                auto toggle=gcnew OdysseyCheckBox();toggle->Text=name;toggle->Checked=name=="Blink";
                toggle->Dock=DockStyle::Top;toggle->Height=Px(25);body_->Controls->Add(toggle);
            }
            split_->Panel2->Controls->Add(body_);split_->Panel2->Controls->Add(section_);
            timer_=gcnew Timer();timer_->Interval=16;clock_=gcnew System::Diagnostics::Stopwatch();
            timer_->Tick+=gcnew EventHandler(this,&SettingsControlPreview::Animate);
        }
        void Toggle(Object^,EventArgs^){
            section_->Expanded=!section_->Expanded;section_->Invalidate();
            from_=body_->Height;to_=section_->Expanded?Px(52):0;
            duration_=draft_->SectionTransitionMs*Math::Abs(to_-from_)/Math::Max(1,Px(52));
            clock_->Restart();timer_->Start();Animate(nullptr,EventArgs::Empty);
        }
        void Animate(Object^,EventArgs^){
            double t=duration_==0?1:Math::Min(1.0,clock_->Elapsed.TotalMilliseconds/duration_);
            body_->Height=from_+safe_cast<int>(Math::Round((to_-from_)*t*t*(3-2*t)));
            if(t>=1)timer_->Stop();
        }
        // Project each allowed range into a smaller range for the examples
        // only. Keep text readable and the transition duration at actual speed.
        static int Fit(int value,int low,int high,int small,int large){
            return small+((value-low)*(large-small)+(high-low)/2)/(high-low);
        }
        static OdysseyControlPreferences^ Miniature(OdysseyControlPreferences^ source){
            auto p=source->Copy();
            p->TitleHeight=Fit(p->TitleHeight,24,96,24,30);
            p->IconWidth=Fit(p->IconWidth,8,64,12,26);
            p->IconHeight=Fit(p->IconHeight,8,64,12,24);
            p->HeaderPadding=Fit(p->HeaderPadding,0,24,0,4);
            p->HeaderMargin=Fit(p->HeaderMargin,0,16,0,3);
            p->HeaderInset=Fit(p->HeaderInset,0,24,0,3);
            p->HeaderButtonPadding=Fit(p->HeaderButtonPadding,0,24,1,4);
            p->ToolbarButtonSize=Fit(p->ToolbarButtonSize,16,72,18,32);
            p->ToolbarIconSize=Fit(p->ToolbarIconSize,8,64,12,28);
            p->ToolbarHeight=Fit(p->ToolbarHeight,20,120,24,38);
            p->ToolbarPadding=Fit(p->ToolbarPadding,0,24,0,3);
            p->RibbonButtonHeight=Fit(p->RibbonButtonHeight,32,100,36,48);
            p->RibbonIconSize=Fit(p->RibbonIconSize,8,64,12,26);
            p->RibbonPadding=Fit(p->RibbonPadding,0,24,0,4);
            p->TabHeight=Fit(p->TabHeight,18,72,23,30);
            p->TabPaddingX=Fit(p->TabPaddingX,0,40,0,18);
            p->TabPaddingY=Fit(p->TabPaddingY,0,24,0,6);
            p->ContentInset=Fit(p->ContentInset,0,24,0,6);
            p->CommandRowHeight=Fit(p->CommandRowHeight,24,100,28,46);
            p->CommandPadding=Fit(p->CommandPadding,0,24,1,6);
            p->ButtonHeight=Fit(p->ButtonHeight,20,72,21,34);
            p->FieldHeight=Fit(p->FieldHeight,20,64,21,32);
            p->RowHeight=Fit(p->RowHeight,16,72,18,40);
            p->ScrollBarWidth=Fit(p->ScrollBarWidth,10,40,10,22);
            p->SplitterWidth=Fit(p->SplitterWidth,3,24,3,14);
            return p;
        }
        void Arrange(){
            if(arranging_||draft_==nullptr||ClientSize.Width<Px(490))return;
            arranging_=true;
            try{
                int gap=Px(5),w=ClientSize.Width-2*gap;
                int left=w/4,center=w*35/100,right=w-left-center-2*gap;
                int top=Px(2+draft_->HeaderInset);
                header_->SetBounds(gap,top,w,header_->Height);
                int y=top+header_->Height+Px(4+draft_->HeaderInset);
                ribbon_->SetBounds(gap,y,left,ribbon_->Height);
                toolbar_->SetBounds(gap,y+ribbon_->Height+gap,left,toolbar_->Height);
                int x=left+2*gap;
                tabs_->SetBounds(x,y,center,tabs_->Height);
                commands_->SetBounds(x,y+tabs_->Height+gap,center,commands_->Height);
                int pad=Px(draft_->CommandPadding),button=Px(70);
                field_->SetBounds(pad,(commands_->Height-field_->Height)/2,center-2*pad-button-gap,field_->Height);
                action_->SetBounds(center-button-pad,(commands_->Height-action_->Height)/2,button,action_->Height);
                split_->SetBounds(x+center+gap,y,right,Px(104));
            }finally{arranging_=false;}
        }
    protected:
        virtual void OnLayout(LayoutEventArgs^ e) override{
            OdysseyPanel::OnLayout(e);Arrange();
        }
    public:
        SettingsControlPreview(){
            SuspendLayout();Dock=DockStyle::Bottom;Height=Px(174);
            BuildHeader();toolbar_=Tools(false);ribbon_=Tools(true);BuildTabs();BuildCommands();BuildList();BuildDropdown();
            for each(Control^ sample in gcnew array<Control^>{header_,toolbar_,ribbon_,tabs_,commands_,split_}){
                sample->Dock=DockStyle::None;Controls->Add(sample);
            }
            ResumeLayout(false);
        }
        ~SettingsControlPreview(){delete timer_;}
        void RefreshSample(){
            // A theme change may have reapplied the saved sizes to every window.
            if(draft_!=nullptr)UpdateExamples(nullptr);
        }
        void ShowDraft(OdysseyControlPreferences^ preferences,String^ field){
            draft_=Miniature(preferences);
            UpdateExamples(field);
        }
    private:
        void UpdateExamples(String^ field){
            bool all=field==nullptr;
            auto p=draft_;
            SuspendLayout();
            try{
                if(all||field->StartsWith("Header")||field->StartsWith("Title")||field->StartsWith("Icon")){
                    UpdateHeader();header_->Invalidate();
                }
                if(all||field->StartsWith("Toolbar"))OdysseyControlSettings::ApplyControlMetrics(toolbar_,p);
                if(all||field->StartsWith("Ribbon"))OdysseyControlSettings::ApplyControlMetrics(ribbon_,p);
                if(all||field->StartsWith("Tab")||field=="ContentInset"||field=="FieldHeight"){
                    tabs_->PreviewPreferences=p;OdysseyControlSettings::ApplyControlMetrics(tabs_,p);
                    for each(TabPage^ tab in tabs_->TabPages)OdysseyControlSettings::ApplyControlMetrics(tab->Controls[0],p);
                    tabs_->Height=tabs_->ItemSize.Height+Px(5+2*p->ContentInset)+tabs_->TabPages[0]->Controls[0]->Height;
                    tabs_->Invalidate();
                }
                if(all||field->StartsWith("Command")||field=="ButtonHeight"||field=="FieldHeight"){
                    commands_->BackColor=OdysseyThemeManager::Palette->Background;
                    OdysseyControlSettings::ApplyControlMetrics(field_,p);OdysseyControlSettings::ApplyControlMetrics(action_,p);
                    commands_->Height=Math::Max(Px(p->CommandRowHeight),Px(2*p->CommandPadding)+Math::Max(action_->Height,field_->Height));
                }
                if(all||field=="RowHeight"||field=="ScrollBarWidth"||field=="SplitterWidth"){
                    listHost_->PreviewBarWidth=p->ScrollBarWidth;
                    OdysseyControlSettings::ApplyControlMetrics(split_,p);OdysseyControlSettings::ApplyControlMetrics(list_,p);
                    listHost_->SyncFromContent();
                }
                // Set the dock extent before the parent arranges the scrolling
                // page. Changing it inside OnLayout can leave the two overlapping.
                int tools=ribbon_->Height+Px(5)+toolbar_->Height;
                int inputs=tabs_->Height+Px(5)+commands_->Height;
                int examples=Math::Max(Px(104),Math::Max(tools,inputs));
                Height=Px(2+p->HeaderInset)+header_->Height+Px(4+p->HeaderInset)+examples+Px(5);
            }finally{ResumeLayout(true);}
            Arrange();
        }
    };
}}
