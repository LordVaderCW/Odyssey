#pragma once
#include "../Application/DocumentSession.h"
#include "../Controls/FacialPreviewControl.h"
#include "../Controls/TimelineControl.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent MetaHuman eye/brow audition and range-authoring surface.</summary>
    public ref class UpperFaceEditorForm sealed : public Form
    {
    public:
        UpperFaceEditorForm(Application::DocumentSession^ session);
        ~UpperFaceEditorForm();
        /// <summary>Dispatches the same validated operations used by the UI; no mouse automation.</summary>
        void ExecuteCommand(String^ command);
    private:
        Application::DocumentSession^ session_;
        ComboBox^ emotion_;
        NumericUpDown^ intensity_;
        NumericUpDown^ start_;
        NumericUpDown^ end_;
        NumericUpDown^ fade_;
        DataGridView^ grid_;
        Label^ state_;
        CheckBox^ loop_;
        Timer^ commands_;
        bool updating_;
        System::Collections::Generic::Dictionary<String^, double>^ ReadPose();
        void PresetChanged(Object^ sender, EventArgs^ e);
        void PoseChanged(Object^ sender, DataGridViewCellEventArgs^ e);
        void InvalidCell(Object^ sender, DataGridViewDataErrorEventArgs^ e);
        void ButtonClick(Object^ sender, EventArgs^ e);
        void Tick(Object^ sender, EventArgs^ e);
        void Closing(Object^ sender, FormClosingEventArgs^ e);
        void AuthorPose();
        void Save();
        void Capture(String^ path);
    };
}}
