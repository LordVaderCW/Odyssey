// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../Application/DocumentSession.h"
#include "../UI/OdysseyUI.h"
#include "FacialAuthoringLibrary.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
using namespace Odyssey::Classes::Systems::Dialogue::Expressions;
namespace OdysseyLipSync { namespace Controls {
    public ref class InterpolationPreview sealed : public Control {
    public:
        InterpolationPreview();
        FacialCurve^ Curve;
        event EventHandler^ Edited;
        event EventHandler^ SelectionChanged;
        property bool ShowTimeScale;
        property int Selection { int get(){return selected_;} }
        void Bind(FacialCurve^ curve);
        void MakeCustom();
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
        virtual bool IsInputKey(Keys key) override;
        virtual void OnResize(EventArgs^ e) override;
    private:
        OdysseyLipSync::UI::OdysseyButton^ add_;
        OdysseyLipSync::UI::OdysseyButton^ remove_;
        void UpdateActions();
        void PointAction(Object^ sender,EventArgs^ e);
        void InsertAt(double x,double y);
        Rectangle Plot();
        PointF Pixel(double x,double y);
        PointF HandleAt(int index,int side);
        int Hit(Point location,int% side);
        void InsertPoint(Point location);
        void RemovePoint();
        void Finish();
        void MenuAction(Object^ sender,EventArgs^ e);
        int selected_,side_,drag_;
        Point menuPoint_,origin_;
        FacialCurve^ original_;
        bool dirty_;
    };
    public ref class SpeechCurveEditor sealed : public UserControl {
    public:
        SpeechCurveEditor();
        SpeechCurveEditor(bool source);
        ~SpeechCurveEditor();
        void Bind(SpeechCurveSettings^ settings);
        property SpeechCurveSettings^ Settings {SpeechCurveSettings^ get(){return shape_->Copy();}}
        property FacialInterpolation Mode {FacialInterpolation get(){return shape_->Mode;}}
        property InterpolationPreview^ Graph {InterpolationPreview^ get(){return preview_;}}
        event EventHandler^ Changed;
    private:
        ComboBox^ mode_;ComboBox^ names_;array<NumericUpDown^>^ handles_;InterpolationPreview^ preview_;
        SpeechCurveSettings^ shape_;bool binding_,source_;
        OdysseyLipSync::UI::OdysseyToolTip^ tips_;
        void DisplayHandles(Object^ sender,EventArgs^ e);
        void Edited(Object^ sender,EventArgs^ e);
        void ModeChanged(Object^ sender,EventArgs^ e);
        void PresetSelected(Object^ sender,EventArgs^ e);
        void PresetAction(Object^ sender,EventArgs^ e);
        void LoadNames(Object^ sender,EventArgs^ e);
        void ShowShape();
    };
    public ref class FacialSymmetryButton sealed : public OdysseyLipSync::UI::OdysseyCheckBox {
    public:FacialSymmetryButton();
    protected:virtual void OnPaint(PaintEventArgs^ e) override;
    };
    public ref class OdysseyStrengthSlider sealed : public Control {
    public: OdysseyStrengthSlider();String^ SetDirectionalLabel(String^ name);String^ SetDirectionalControl(FacialControlDefinition^ control);property String^ LeftCaption;property String^ RightCaption;property bool Centered;property int SnapPercent;property int Value {int get(){return value_;}void set(int value){int next=Math::Max(0,Math::Min(100,value));if(next==value_)return;value_=next;Invalidate();}}
        event EventHandler^ ValueChanged;event EventHandler^ Committed;
    protected: virtual bool IsInputKey(Keys keyData) override;virtual void OnPaint(PaintEventArgs^ e) override;virtual void OnMouseDown(MouseEventArgs^ e) override;virtual void OnMouseMove(MouseEventArgs^ e) override;virtual void OnMouseUp(MouseEventArgs^ e) override;virtual void OnKeyDown(KeyEventArgs^ e) override;virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnMouseEnter(EventArgs^ e) override;virtual void OnMouseLeave(EventArgs^ e) override;virtual void OnGotFocus(EventArgs^ e) override;virtual void OnLostFocus(EventArgs^ e) override;
    private:int value_;bool dragging_,hot_;void MoveValue(int x);int TrackInset();int SnapValue(int value);
    };
    ref class FacialLayerRow sealed {
    public:FacialLayerDefinition^ Definition;FacialControlDefinition^ Control;OdysseyStrengthSlider^ Slider;CheckBox^ Enabled;CheckBox^ Link;FacialLayerRow^ Pair;Label^ Caption;Label^ Value;Button^ Key;Button^ Remove;Button^ Reset;bool Audition;bool AutoPending;double AutoTime;FacialAnimation^ AutoAnimation;long long AutoRevision;long long PreviewRevision;
    };
    ref class FacialSectionTransition sealed {
    public: Button^ Header;Panel^ Body;bool Expanded;int StartHeight;int TargetHeight;double Started;double Duration;
    };
    ref class FacialPresetToolbar sealed {
    public:String^ Group;ComboBox^ Names;OdysseyLipSync::UI::OdysseyButton^ Save;bool Updating;
    };
    ref class FacialInfluenceRow sealed {
    public:FacialLayerRow^ Target;OdysseyStrengthSlider^ Slider;NumericUpDown^ Amount;CheckBox^ Enabled;Panel^ Panel;
    };
    public ref class FacialSetupControl sealed : public UserControl {
    public: FacialSetupControl(Application::DocumentSession^ session);~FacialSetupControl();
        property bool IsBusy {bool get(){return keyWorker_->IsBusy;}}
        void KeyAll(){KeyPose(nullptr,false);}
        void CancelPendingKey(){keyCancelled_=true;}
        event EventHandler^ GenerationChanged;
        event Action<String^>^ StatusChanged;
        event Action<String^>^ Command;
        Control^ DetachSpeechControls();
        property int SpeechPreferredHeight {int get();}
        event EventHandler^ SpeechLayoutChanged;
        property int FacialPreferredHeight {int get();}
        event EventHandler^ FacialLayoutChanged;
        void BindGeneration(int fps,double seconds,FacialInterpolation mode,CurveGenerationSettings^ settings);
        property int FrameRate {int get(){return frameRate_;}}
        property double LeadSeconds {double get(){return leadSeconds_;}}
        property FacialInterpolation Interpolation {FacialInterpolation get(){return interpolation_;}}
        property CurveGenerationSettings^ GenerationSettings {CurveGenerationSettings^ get();}
    internal:
        bool LockingForLoad;
    protected:
        virtual void OnParentEnabledChanged(EventArgs^ e) override;
        virtual void OnResize(EventArgs^ e) override;
    private:Application::DocumentSession^ session_;FlowLayoutPanel^ sections_;ToolTip^ tips_;bool refreshing_,editing_,disposed_,keyCancelled_,layingOutSections_;
        FlowLayoutPanel^ speechSections_;Control^ speechHost_;array<Control^>^ speechGroups_;void LayoutSections(Object^,EventArgs^);
        void LayoutTracks();int trackWidth_;
        System::Windows::Forms::Timer^ sectionTimer_;System::Diagnostics::Stopwatch^ sectionClock_;
        System::Collections::Generic::Dictionary<Button^,FacialSectionTransition^>^ sectionStates_;
        System::Collections::Generic::List<FacialSectionTransition^>^ sectionTransitions_;
        void AnimateSections(Object^,EventArgs^);
        SpeechCurveEditor^ vowels_;SpeechCurveEditor^ consonants_;void LinkChanged(Object^,EventArgs^);
        System::ComponentModel::BackgroundWorker^ keyWorker_;FacialAnimation^ boundAnimation_;Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^ boundProject_;
        void EditKey(Object^,System::ComponentModel::DoWorkEventArgs^);void KeyEdited(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);void RemoveLayer(Object^,EventArgs^);void PublishPreview();void EnsureAuthoring();
        System::Collections::Generic::List<FacialLayerRow^>^ rows_;
        FacialAuthoringLibrary^ library_;bool libraryWritable_;double lastLayerPosition_;String^ libraryError_;
        FacialSymmetryButton^ globalSymmetry_;
        void ToggleGlobalSymmetry(Object^,EventArgs^){globalSymmetry_->Checked=!globalSymmetry_->Checked;}
        void GlobalSymmetryChanged(Object^,EventArgs^);
        void UpdateGlobalSymmetry(Object^,EventArgs^);
        ComboBox^ snap_;void SnapChanged(Object^,EventArgs^);void ResetLayer(Object^,EventArgs^);void ResetInfluence(Object^,EventArgs^);
        void RefreshPoseStates();void PoseSelected(Object^,EventArgs^);void PoseNameChanged(Object^,EventArgs^);
        void MigrateLowerFacePoses();void MigratePoseGroup(String^ group);void SaveLibrary();void AddPresetToolbar(Panel^ body,String^ group);void PoseAction(Object^,EventArgs^);void KeyPose(String^ group,bool automatic);
        List<FacialPresetToolbar^>^ presetBars_;
        FacialLayerRow^ influenceSource_;Form^ influenceWindow_;List<FacialInfluenceRow^>^ influenceRows_;
        Dictionary<String^,double>^ influencePreview_;bool bindingInfluence_;CheckBox^ influenceLink_;ComboBox^ influencePresets_;array<RadioButton^>^ influenceSides_;
        void ShowInfluence(Object^,EventArgs^);void InfluenceClosed(Object^,FormClosedEventArgs^);void RefreshInfluences();void InfluenceChanged(Object^,EventArgs^);void InfluenceCommitted(Object^,EventArgs^);void InfluenceFilter(Object^,EventArgs^);void InfluencePreset(Object^,EventArgs^);void KeyInfluences(FacialInfluenceRow^ row);void RecordInfluences(FacialInfluenceRow^ row,bool automatic);void PreviewInfluence(FacialInfluenceRow^ row);void ClearInfluencePreview();
        // Speech edits retain the source settings owned by Animation Generation.
        CurveGenerationSettings^ boundSettings_;int frameRate_;double leadSeconds_;FacialInterpolation interpolation_;
        ComboBox^ language_;
        CheckBox^ smoothVowelEntry_;
        CheckBox^ directionOverride_;array<NumericUpDown^>^ directionTimes_;Button^ directionApply_;void DirectionTimingChanged(Object^,EventArgs^);void RefreshDirectionTiming(Object^,EventArgs^);void ApplyDirectionTiming(Object^,EventArgs^);
        Panel^ Section(String^ title,int height,bool expanded);void Toggle(Object^,EventArgs^);void Changed(Object^,EventArgs^);void RefreshSession(Object^,EventArgs^);void RefreshPosition(Object^,EventArgs^);
        void PreviewLayer(Object^,EventArgs^);void CommitLayer(Object^,EventArgs^);void LayerEnabled(Object^,EventArgs^);void KeyLayer(Object^,EventArgs^);void WriteLayer(FacialLayerRow^ row,bool remove);void InvokeCommand(Object^,EventArgs^);
        NumericUpDown^ Number(Control^ parent,String^ label,double value,double min,double max,int decimals,int top);
    };
}}
