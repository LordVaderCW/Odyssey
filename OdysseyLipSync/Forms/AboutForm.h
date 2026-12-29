#pragma once
#include "../UI/OdysseyUI.h"
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Product and SDK branding with independently owned image resources.</summary>
    public ref class AboutForm sealed : System::Windows::Forms::Form
    {
    public:
        AboutForm()
        {
            using namespace System;using namespace System::Drawing;using namespace System::Windows::Forms;
            using namespace Odyssey::Classes::Global::Application;
            Text="About OdysseyLipSync";Icon=SdkBranding::CreateIcon(OdysseyBrandAsset::LipSyncIcon);
            AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
            ClientSize=Drawing::Size(560,290);MinimumSize=Drawing::Size(480,320);MaximizeBox=false;MinimizeBox=false;
            StartPosition=FormStartPosition::CenterParent;ShowInTaskbar=false;
            auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();layout->Dock=DockStyle::Fill;layout->Padding=System::Windows::Forms::Padding(16);layout->ColumnCount=1;layout->RowCount=4;
            layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,54));
            layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,34));
            lip_=SdkBranding::CreateImage(OdysseyBrandAsset::LipSyncLogo);sdk_=SdkBranding::CreateImage(OdysseyBrandAsset::SdkLogo);
            auto logo=gcnew PictureBox();logo->Image=lip_;logo->Dock=DockStyle::Fill;logo->SizeMode=PictureBoxSizeMode::Zoom;logo->AccessibleName="Odyssey LipSync";
            auto sdk=gcnew PictureBox();sdk->Image=sdk_;sdk->Dock=DockStyle::Left;sdk->Width=220;sdk->SizeMode=PictureBoxSizeMode::Zoom;sdk->AccessibleName="Odyssey SDK";
            auto information=gcnew Label();information->Dock=DockStyle::Fill;information->TextAlign=ContentAlignment::MiddleLeft;
            information->Text="LipSync: "+System::Reflection::Assembly::GetExecutingAssembly()->GetName()->Version->ToString(3)+"  |  SDK: "+SdkBranding::typeid->Assembly->GetName()->Version->ToString(3)+"\r\nCopyright © 2026 LordVaderCW. GPL-3.0-only.";
            auto close=gcnew UI::OdysseyButton();close->Text="Close";close->DialogResult=System::Windows::Forms::DialogResult::OK;close->Dock=DockStyle::Right;close->Width=88;
            layout->Controls->Add(logo,0,0);layout->Controls->Add(sdk,0,1);layout->Controls->Add(information,0,2);layout->Controls->Add(close,0,3);
            Controls->Add(layout);AcceptButton=close;CancelButton=close;UI::OdysseyThemeManager::Apply(this);
        }
        ~AboutForm(){delete lip_;delete sdk_;auto icon=Icon;Icon=nullptr;delete icon;}
    private:
        System::Drawing::Image^ lip_;System::Drawing::Image^ sdk_;
    };
}}
