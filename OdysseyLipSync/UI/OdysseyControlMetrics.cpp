#include "OdysseyUI.h"
namespace OdysseyLipSync { namespace UI {
void OdysseyControlSettings::ApplyControlMetrics(Control^ control)
{
    ApplyControlMetrics(control,current_);
}
void OdysseyControlSettings::ApplyControlMetrics(Control^ control,OdysseyControlPreferences^ p)
{
    if(control==nullptr||control->IsDisposed)return;
    // NumericUpDown owns its native edit and spin-button layout. This guard
    // also applies when theme traversal visits those children independently.
    if(dynamic_cast<NumericUpDown^>(control->Parent)!=nullptr)return;
    auto tag=dynamic_cast<String^>(control->Tag);
    auto tabs=dynamic_cast<OdysseyTabControl^>(control);
    if(tabs!=nullptr)
    {
        auto size=Drawing::Size(tabs->ItemSize.Width,Math::Max(OdysseyThemeManager::Scale(tabs,p->TabHeight),tabs->Font->Height+2*OdysseyThemeManager::Scale(tabs,p->TabPaddingY)));
        if(tabs->ItemSize!=size)tabs->ItemSize=size;
        auto padding=Point(OdysseyThemeManager::Scale(tabs,p->TabPaddingX),OdysseyThemeManager::Scale(tabs,p->TabPaddingY));
        if(tabs->Padding!=padding)tabs->Padding=padding;
        if(!tabs->HideSingleTab)for each(TabPage^ page in tabs->TabPages){auto inset=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(tabs,p->ContentInset));if(page->Padding!=inset)page->Padding=inset;}
    }
    auto strip=dynamic_cast<OdysseyToolBar^>(control);
    if(strip!=nullptr&&tag!="panel-header"&&tag!="active-panel-header")
    {
        bool output=tag=="output-title",preview=tag=="preview-toolbar",ribbon=strip->CommandRibbon;
        int padding=OdysseyThemeManager::Scale(strip,output?p->HeaderPadding:ribbon?p->RibbonPadding:p->ToolbarPadding);
        auto insets=System::Windows::Forms::Padding(padding);if(strip->Padding!=insets)strip->Padding=insets;
        int button=OdysseyThemeManager::Scale(strip,output?p->IconHeight+2*p->HeaderButtonPadding:ribbon?p->RibbonButtonHeight:p->ToolbarButtonSize);
        int height=Math::Max(OdysseyThemeManager::Scale(strip,output?p->TitleHeight:ribbon?p->RibbonButtonHeight+24:p->ToolbarHeight),button+2*padding+(ribbon?OdysseyThemeManager::Scale(strip,20):0));
        if(strip->AutoSize)strip->AutoSize=false;if(strip->Height!=height)strip->Height=height;
        auto imageSize=Drawing::Size(OdysseyThemeManager::Scale(strip,output?p->IconWidth:ribbon?p->RibbonIconSize:p->ToolbarIconSize),OdysseyThemeManager::Scale(strip,output?p->IconHeight:ribbon?p->RibbonIconSize:p->ToolbarIconSize));
        if(strip->ImageScalingSize!=imageSize)strip->ImageScalingSize=imageSize;
        for each(ToolStripItem^ item in strip->Items)
        {
            if(dynamic_cast<ToolStripSeparator^>(item)!=nullptr||dynamic_cast<ToolStripControlHost^>(item)!=nullptr)continue;
            if(output&&item->AccessibleName=="Hide Output")
            {
                item->Image=OdysseyIconRegistry::Get("close",Math::Max(imageSize.Width,imageSize.Height));
                auto size=Drawing::Size(imageSize.Width+2*OdysseyThemeManager::Scale(strip,p->HeaderButtonPadding),button);if(item->Size!=size)item->Size=size;
            }
            else if(dynamic_cast<ToolStripButton^>(item)!=nullptr)
            {
                int textWidth=TextRenderer::MeasureText(item->Text,item->Font).Width;
                if(item->DisplayStyle==ToolStripItemDisplayStyle::ImageAndText&&item->Image!=nullptr){bool stacked=item->TextImageRelation==TextImageRelation::ImageAboveText||item->TextImageRelation==TextImageRelation::TextAboveImage;textWidth=stacked?Math::Max(textWidth,imageSize.Width):textWidth+imageSize.Width+OdysseyThemeManager::Scale(strip,4);}
                int width=preview||item->DisplayStyle==ToolStripItemDisplayStyle::Image?button:Math::Max(button,textWidth+2*padding);
                auto size=Drawing::Size(width,button);item->AutoSize=false;if(item->Size!=size)item->Size=size;
                if(preview&&item->Image!=nullptr){auto name=dynamic_cast<String^>(item->Tag);if(name!=nullptr)item->Image=OdysseyIconRegistry::GetViewport(name,imageSize.Width);}
                item->ImageScaling=ToolStripItemImageScaling::SizeToFit;
            }
        }
    }
    auto button=dynamic_cast<OdysseyButton^>(control);
    if(button!=nullptr)
    {
        int height=OdysseyThemeManager::Scale(button,(button->CompactSquare||button->CompactHeight)?24:p->ButtonHeight);
        auto minimum=Drawing::Size(button->CompactSquare?height:button->MinimumSize.Width,height);if(button->MinimumSize!=minimum)button->MinimumSize=minimum;
        if(button->CompactSquare&&button->Width!=height)button->Width=height;
        if(button->Dock!=DockStyle::Fill&&!button->AutoSize&&button->Height!=height)button->Height=height;
    }
    auto field=dynamic_cast<TextBox^>(control);auto number=dynamic_cast<NumericUpDown^>(control);auto combo=dynamic_cast<ComboBox^>(control);
    int fieldHeight=OdysseyThemeManager::Scale(control,tag=="compact-field"?24:p->FieldHeight);
    if((field!=nullptr&&!field->Multiline)||number!=nullptr)
    {
        if(control->AutoSize)control->AutoSize=false;
        if(control->Dock!=DockStyle::Fill&&control->Height!=fieldHeight)control->Height=fieldHeight;
    }
    if(combo!=nullptr){int row=Math::Max(combo->Font->Height+2,fieldHeight-OdysseyThemeManager::Scale(combo,6));if(combo->ItemHeight!=row)combo->ItemHeight=row;}
    auto list=dynamic_cast<OdysseyListBox^>(control);
    if(list!=nullptr&&tag!="settings-navigation"){int row=OdysseyThemeManager::Scale(list,p->RowHeight);if(list->ItemHeight!=row)list->ItemHeight=row;}
    auto tree=dynamic_cast<OdysseyTreeView^>(control);
    if(tree!=nullptr&&dynamic_cast<OdysseySidebarTreeView^>(tree)==nullptr){int row=OdysseyThemeManager::Scale(tree,p->RowHeight);if(tree->ItemHeight!=row)tree->ItemHeight=row;}
    auto grid=dynamic_cast<DataGridView^>(control);
    if(grid!=nullptr)
    {
        int row=OdysseyThemeManager::Scale(grid,p->RowHeight);
        if(grid->RowTemplate->Height!=row){grid->RowTemplate->Height=row;for each(DataGridViewRow^ item in grid->Rows)if(item->Height!=row)item->Height=row;}
    }
    auto split=dynamic_cast<SplitContainer^>(control);if(split!=nullptr){int width=OdysseyThemeManager::Scale(split,p->SplitterWidth);if(split->SplitterWidth!=width)split->SplitterWidth=width;}
    auto separator=dynamic_cast<Splitter^>(control);if(separator!=nullptr){int width=OdysseyThemeManager::Scale(separator,p->SplitterWidth);if(separator->Dock==DockStyle::Left||separator->Dock==DockStyle::Right)separator->Width=width;else separator->Height=width;}
    auto scrollbar=dynamic_cast<OdysseyScrollBar^>(control);if(scrollbar!=nullptr){int width=OdysseyThemeManager::Scale(scrollbar,p->ScrollBarWidth);if(scrollbar->Vertical)scrollbar->Width=width;else scrollbar->Height=width;}
    if(tag=="header-inset")control->Height=OdysseyThemeManager::Scale(control,p->HeaderInset);
}
void OdysseyControlSettings::ApplyMetrics(Control^ root)
{
    if(root==nullptr||root->IsDisposed||dynamic_cast<NumericUpDown^>(root->Parent)!=nullptr)return;
    ApplyControlMetrics(root);
    if(dynamic_cast<NumericUpDown^>(root)==nullptr)
        for each(Control^ child in root->Controls)ApplyMetrics(child);
    auto inspector=dynamic_cast<OdysseyPropertyInspector^>(root);if(inspector!=nullptr)inspector->ReflowMetrics();
    root->PerformLayout();root->Invalidate();
}
}}
