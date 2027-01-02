#pragma once
#include "OdysseyFields.h"
#include "OdysseyStandard.h"
#include "OdysseyNavigation.h"
#include "OdysseyLayoutArtwork.h"
#include "OdysseyChromeArtwork.h"
#include "OdysseyScrollbars.h"
#include "OdysseyThemes.h"
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
namespace OdysseyLipSync
{
namespace UI
{
public ref class OdysseyUiDispatcher abstract sealed
{
public:
    static void StartWorker(System::ComponentModel::BackgroundWorker^ worker,Object^ input);
};
public
ref class OdysseyPalette sealed
{
  public:
    Color Background, Panel, Secondary, Header, Border, Text, Muted, Accent, Selected, Viewport, Success, Warning,
        Error, Grid, ViewportText;
    Color Navy, BrandWhite, LipSyncGreen, SecondaryText, ActiveText, Icon, Status, Separator,
        Hover, Pressed, Disabled, DisabledText, Focus, ViewportGrid, Wireframe, Geometry, Playhead, Waveform;
    Color AutoKeyOff, AutoKeyOn, PreviewSelected, PlaybackFace, LogSuccess, LogWarning, LogError;
    Color PlotBackground, PlotGrid, PlotText, PlotPrimary, PlotPlayhead;
    Color MeshSurface, MeshLips, MeshTeeth, MeshIris, MeshPupil, MeshHighlight, MeshTongue;
    array<Color> ^ Tracks;
    array<Color> ^ PlotTracks;
};
/// <summary>Application-wide visibility of optional dock-header controls.</summary>
public ref class OdysseyControlPreferences sealed
{
public:
    OdysseyControlPreferences(){Version=4;ShowPanelMaximizeButtons=true;ShowPanelIcons=true;ShowPanelMenus=true;ShowPanelCloseButtons=true;TitleAlignment="Left";IconAlignment="Left";TitleHeight=24;IconWidth=16;IconHeight=16;HeaderPadding=2;HeaderMargin=0;HeaderInset=2;HeaderButtonPadding=4;ToolbarButtonSize=32;ToolbarIconSize=24;ToolbarHeight=40;ToolbarPadding=4;RibbonButtonHeight=56;RibbonIconSize=24;RibbonPadding=4;TabHeight=30;TabPaddingX=12;TabPaddingY=4;ContentInset=4;CommandRowHeight=44;CommandPadding=6;ButtonHeight=28;FieldHeight=26;RowHeight=24;ScrollBarWidth=10;SplitterWidth=10;SectionTransitionMs=250;}
    property String^ PreviewDnaPath;
    property String^ TitleAlignment;
    property String^ IconAlignment;
    property int TitleHeight;
    property int IconWidth;
    property int IconHeight;
    property int HeaderPadding;
    property int HeaderMargin;
    property int HeaderInset;
    property int HeaderButtonPadding;
    property int ToolbarButtonSize;
    property int ToolbarIconSize;
    property int ToolbarHeight;
    property int ToolbarPadding;
    property int RibbonButtonHeight;
    property int RibbonIconSize;
    property int RibbonPadding;
    property int TabHeight;
    property int TabPaddingX;
    property int TabPaddingY;
    property int ContentInset;
    property int CommandRowHeight;
    property int CommandPadding;
    property int ButtonHeight;
    property int FieldHeight;
    property int RowHeight;
    property int ScrollBarWidth;
    property int SplitterWidth;
    property int SectionTransitionMs;
    void Validate();
    property int Version;
    property bool ShowPanelIcons;
    property bool ShowPanelMenus;
    property bool ShowPanelCloseButtons;
    property bool ShowPanelMaximizeButtons;
    OdysseyControlPreferences^ Copy(){return safe_cast<OdysseyControlPreferences^>(MemberwiseClone());}
};
public ref class OdysseyControlSettings abstract sealed
{
public:
    static property OdysseyControlPreferences^ Current {OdysseyControlPreferences^ get(){return current_->Copy();}}
    static property String^ StoragePath;
    static event EventHandler^ Changed;
    static void Load();
    static void Save(OdysseyControlPreferences^ preferences);
    static void Apply(OdysseyControlPreferences^ preferences);
    static void ApplyMetrics(Control^ root);
    static void ApplyControlMetrics(Control^ control);
internal:
    static void ApplyControlMetrics(Control^ control,OdysseyControlPreferences^ preferences);
private:
    static OdysseyControlPreferences^ current_=gcnew OdysseyControlPreferences();
    static String^ Path();
};
public
ref class OdysseyThemeManager abstract sealed
{
  public:
    static property Drawing::Font^ PanelTitleFont { Drawing::Font^ get(); }
    static property OdysseyPalette ^ Palette { OdysseyPalette ^ get(); } static property Drawing::Font ^
        Font { Drawing::Font ^ get(); } static void Apply(Control ^ root);
    static int Scale(Control ^ control, int logical);
    static Color Track(int index);
    static property String^ Preset {String^ get(){return preset_;}}
    static property String^ BasePreset {String^ get(){return basePreset_;}}
    /// <summary>Optional directory override; also isolates startup selection in tests.</summary>
    static property String^ ThemeStorageDirectory;
    static property int Revision {int get(){return revision_;}}
    static OdysseyThemeDefinition^ CaptureTheme();
    static void ApplyTheme(OdysseyThemeDefinition^ definition);
    static OdysseyThemeDefinition^ LoadTheme(String^ path);
    static void SaveTheme(String^ path,OdysseyThemeDefinition^ definition);
    static void SaveCustomTheme(OdysseyThemeDefinition^ definition);
    static array<String^>^ ThemeNames();
    static void SetPreset(String^ name);
    static void LoadSettings();
    static void SavePreset(String^ name);
    static void SetAutoKeyCaption(Form^ form,bool active);

  private:
    static OdysseyPalette ^ palette_;
    static Drawing::Font ^ font_;
    static Drawing::Font ^ panelTitleFont_;
    static Drawing::Font ^ toolbarFont_;
    static String^ preset_="Light";
    static String^ basePreset_="Light";
    static int revision_;
    static OdysseyPalette^ CreatePalette(String^ basePreset);
    static String^ ThemeDirectory();
    static String^ SelectionPath();
    static OdysseyThemeDefinition^ FindTheme(String^ name);
    static System::Runtime::CompilerServices::ConditionalWeakTable<Form^,Object^>^ autoKeyCaptions_=gcnew System::Runtime::CompilerServices::ConditionalWeakTable<Form^,Object^>();
    static void ApplyWindowColors(Object^ sender, EventArgs^ e);
    [System::Runtime::InteropServices::DllImport("dwmapi.dll")]
    static int DwmSetWindowAttribute(IntPtr window, int attribute, int% value, int size);
};
public
ref class OdysseyDrawing abstract sealed
{
  public:
    static SolidBrush ^ Brush(Color color);
    static Drawing::Pen ^ Pen(Color color);

  private:
    static Dictionary<int, SolidBrush ^> ^ brushes_ = gcnew Dictionary<int, SolidBrush ^>();
    static Dictionary<int, Drawing::Pen ^> ^ pens_ = gcnew Dictionary<int, Drawing::Pen ^>();
};
public
ref class OdysseyFlatRenderer sealed : ToolStripProfessionalRenderer
{
  protected:
    virtual void OnRenderToolStripBackground(ToolStripRenderEventArgs ^ e) override;
    virtual void OnRenderToolStripBorder(ToolStripRenderEventArgs ^ e) override;
    virtual void OnRenderButtonBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderImageMargin(ToolStripRenderEventArgs ^ e) override;
    virtual void OnRenderItemText(ToolStripItemTextRenderEventArgs ^ e) override;
    virtual void OnRenderItemImage(ToolStripItemImageRenderEventArgs ^ e) override;
    virtual void OnRenderSeparator(ToolStripSeparatorRenderEventArgs ^ e) override;
    virtual void OnRenderArrow(ToolStripArrowRenderEventArgs ^ e) override;
    virtual void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs ^ e) override;
    virtual void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs ^ e) override;
    virtual void OnRenderItemCheck(ToolStripItemImageRenderEventArgs ^ e) override;
};
public
ref class OdysseyButton : Button
{
  public:
    OdysseyButton();
    static OdysseyButton^ AddMediaTool(ToolStrip^ bar,OdysseyToolTip^ tips,String^ icon,String^ hint,EventHandler^ action);
    property bool Primary;
    property bool PreserveImageColors;
    property bool MediaPlaybackButton;
    property bool SemanticFace;
    property bool CompactSquare;
    property bool CompactHeight;

  protected:
    virtual void OnPaint(PaintEventArgs ^ e) override;
    virtual void OnMouseEnter(EventArgs ^ e) override;
    virtual void OnMouseLeave(EventArgs ^ e) override;
    virtual void OnMouseDown(MouseEventArgs ^ e) override;
    virtual void OnMouseUp(MouseEventArgs ^ e) override;
    virtual void OnMouseCaptureChanged(EventArgs ^ e) override;
    virtual void OnKeyDown(KeyEventArgs ^ e) override;
    virtual void OnKeyUp(KeyEventArgs ^ e) override;
    virtual void OnLostFocus(EventArgs ^ e) override;

    bool hot_;
    bool pressed_;
};
ref class OdysseyPanelTitle sealed : Control
{
  public:
    OdysseyPanelTitle(String^ caption);
    property String^ Detail {String^ get(){return detail_;} void set(String^ value){detail_=value;Invalidate();}}
  protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
  private:
    String^ detail_;
};
ref class OdysseySectionHeader sealed : OdysseyButton
{
  public:
    OdysseySectionHeader();
    property bool Expanded;
  protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
};
/// <summary>Native selection behavior with supplied Odyssey artwork.</summary>
public ref class OdysseyCheckBox : CheckBox
{
public:
    OdysseyCheckBox();
    virtual Drawing::Size GetPreferredSize(Drawing::Size proposedSize) override;
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
};
public ref class OdysseyRadioButton : RadioButton
{
public:
    OdysseyRadioButton();
    virtual Drawing::Size GetPreferredSize(Drawing::Size proposedSize) override;
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
};
public ref class OdysseyToggleSwitch : OdysseyCheckBox
{
public:
    OdysseyToggleSwitch();
    virtual Drawing::Size GetPreferredSize(Drawing::Size proposedSize) override;
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
};
public
ref class OdysseyToolBar : ToolStrip
{
  public:
    OdysseyToolBar();
    ~OdysseyToolBar();
    property bool CommandRibbon {bool get(){return commandRibbon_;} void set(bool value);}

  protected:
    virtual ToolStripItem^ CreateDefaultItem(String^ text,Image^ image,EventHandler^ click) override;
    virtual void OnPaint(PaintEventArgs ^ e) override;
  private:
    bool commandRibbon_;
internal:
    property OdysseyControlPreferences^ PreviewPreferences;
    void SizePanelHeader(OdysseyControlPreferences^ preferences);
private:
    Image^ brandLogo_;
};
public
ref class OdysseyMenuBar : MenuStrip
{
  public:
    OdysseyMenuBar();
  protected:
    virtual ToolStripItem^ CreateDefaultItem(String^ text,Image^ image,EventHandler^ click) override;
};
public
ref class OdysseyTabControl : TabControl
{
  public:
    OdysseyTabControl();
    property bool HideSingleTab;
    property bool AnimationEditorIcons;
    System::Drawing::Rectangle GetHeaderHitBounds(int index);
    virtual property System::Drawing::Rectangle DisplayRectangle
    {
        System::Drawing::Rectangle get() override;
    }

  protected:
    virtual void WndProc(Message% message) override;
    virtual void OnPaint(PaintEventArgs ^ e) override;
    virtual void OnMouseDown(MouseEventArgs ^ e) override;
    virtual void OnMouseWheel(MouseEventArgs ^ e) override;
    virtual void OnMouseMove(MouseEventArgs ^ e) override;
    virtual void OnMouseLeave(EventArgs ^ e) override;
    virtual void OnMouseCaptureChanged(EventArgs^ e) override;
    virtual void OnSelectedIndexChanged(EventArgs ^ e) override;
    virtual void OnLayout(LayoutEventArgs ^ e) override;

  private:
internal:
    property OdysseyControlPreferences^ PreviewPreferences;
private:
    OdysseyControlPreferences^ TabPreferences(){return PreviewPreferences==nullptr?OdysseyControlSettings::Current:PreviewPreferences;}
    int firstTab_;
    int hotTab_ = -1;
    bool headerPressed_;
    int headerClicks_;
      int HeaderAt(Point location);
      int HeaderHeight(){auto p=TabPreferences();return Math::Max(OdysseyThemeManager::Scale(this,p->TabHeight),Font->Height+2*OdysseyThemeManager::Scale(this,p->TabPaddingY));}
    void HideNativeOverflow();
    [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="FindWindowExW",CharSet=System::Runtime::InteropServices::CharSet::Unicode)]
    static IntPtr FindTabChild(IntPtr parent,IntPtr after,String^ className,String^ title);
    [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="ShowWindow")]
    static bool ShowTabChild(IntPtr window,int command);
    System::Drawing::Rectangle OverflowBounds();
    int HeaderWidth(int index);
    System::Drawing::Rectangle TabBounds(int index);
    Image^ TabIcon(int index);

  protected:
    virtual void OnDrawItem(DrawItemEventArgs ^ e) override;
};
public
ref class OdysseyDataGrid : OdysseyGridView
{
  public:
    OdysseyDataGrid();
    ~OdysseyDataGrid();
    void BindVirtual(System::Collections::IList ^ rows);
    Object ^ RowItem(int index);

  protected:
    virtual void OnCellPainting(DataGridViewCellPaintingEventArgs^ e) override;
    virtual void OnCellFormatting(DataGridViewCellFormattingEventArgs ^ e) override;
    virtual void OnDataBindingComplete(DataGridViewBindingCompleteEventArgs ^ e) override;

  protected:
    virtual void OnCellValueNeeded(DataGridViewCellValueEventArgs ^ e) override;

  private:
    System::Collections::IList ^ virtualRows_;
    System::ComponentModel::BackgroundWorker ^ sortWorker_;
    int rowsVersion_;
    bool closing_;
    void SortRows(Object ^ sender, System::ComponentModel::DoWorkEventArgs ^ e);
    void SortedRows(Object ^ sender, System::ComponentModel::RunWorkerCompletedEventArgs ^ e);
    void CopyRows(Object ^ sender, EventArgs ^ e);
    void SortColumn(Object ^ sender, DataGridViewCellMouseEventArgs ^ e);
    bool descending_;
    int sorted_;
};
public
ref class OdysseyTreeView : TreeView
{
  public:
    OdysseyTreeView();
    ~OdysseyTreeView();

  protected:
    virtual void WndProc(Message% message) override;
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnHandleDestroyed(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnDrawNode(DrawTreeNodeEventArgs ^ e) override;
    virtual void OnMouseMove(MouseEventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
    virtual void OnBeforeSelect(TreeViewCancelEventArgs^ e) override;
    virtual void OnAfterSelect(TreeViewEventArgs^ e) override;
  private:
    bool paintingFrame_;
    bool rowMouseSelection_;
    bool updatingNodes_;
    bool refreshingCheckImages_;
    [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="SendMessageW")]
    static IntPtr TreeMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    TreeNode^ hotNode_;
    TreeNode^ recreatingSelection_;
    System::Windows::Forms::ImageList^ checkImages_;
    void RefreshCheckImages();
};
/// <summary>Flat sidebar presentation with native tree navigation and asset events.</summary>
public ref class OdysseySidebarTreeView sealed : OdysseyTreeView
{
public:
    OdysseySidebarTreeView();
    ~OdysseySidebarTreeView();
protected:
    virtual void OnDrawNode(DrawTreeNodeEventArgs^ e) override;
    virtual void OnFontChanged(EventArgs^ e) override;
    virtual property System::Windows::Forms::CreateParams^ CreateParams {
        System::Windows::Forms::CreateParams^ get() override;
    }
private:
    Drawing::Font^ headingFont_;
};
public
ref class OdysseyPropertySections sealed : System::ComponentModel::CustomTypeDescriptor
{
  public:
    OdysseyPropertySections();
    void Add(String ^ category, Object ^ target, array<String ^> ^ names, bool readOnly);
    virtual System::ComponentModel::PropertyDescriptorCollection ^ GetProperties() override;
    virtual System::ComponentModel::PropertyDescriptorCollection ^
        GetProperties(array<Attribute ^> ^ attributes) override;
    virtual Object ^ GetPropertyOwner(System::ComponentModel::PropertyDescriptor ^) override
    {
        return this;
    }

  private:
    List<System::ComponentModel::PropertyDescriptor ^> ^ properties_;
};
public
ref class OdysseyPropertyGrid : PropertyGrid
{
  public:
    OdysseyPropertyGrid();
};
public
ref class OdysseyPropertyInspector : UserControl
{
  public:
    OdysseyPropertyInspector();
    property Object ^
        SelectedObject { Object ^ get() { return target_; } void set(Object ^ value); } event EventHandler ^ BeforeEdit;
    event EventHandler ^ Edited;
    void ExpandCategory(String ^ category);
    void ReflowMetrics();

  private:
    Object ^ target_;
    bool updating_,reflowing_;
    FlowLayoutPanel ^ rows_;
    Dictionary<String ^, Control ^> ^ editors_;
    Dictionary<String ^, System::ComponentModel::PropertyDescriptor ^> ^ descriptors_;
    Dictionary<String ^, Panel ^> ^ bodies_;
    String ^ signature_;
    Dictionary<String ^, bool> ^ expanded_;
    void ResizeRows(Object ^ sender, EventArgs ^ e);
    void ToggleCategory(Object ^ sender, EventArgs ^ e);
    void Commit(Object ^ sender, EventArgs ^ e);
    void EditComplex(Object ^ sender, EventArgs ^ e);
    void RefreshValues();
};
public
ref class OdysseyIconRegistry abstract sealed
{
  public:
    static Image ^ Get(String ^ command, int size);
    static Image ^ GetRibbon(String ^ command, int size);
    static Image ^ GetMedia(String ^ command, int size);
    static Image ^ GetViewport(String ^ command, int size);
    static Image ^ GetEditorTab(String ^ title, int size);
    static Image ^ GetSliderComponent(String ^ name);
    static Image^ GetScrollbarComponent(String^ folder, String^ name);
    static Image^ GetFieldComponent(String^ folder, String^ name);
    static Image^ GetStandardComponent(String^ folder, String^ name);
    static Image^ GetChromeComponent(String^ folder, String^ name);
    static Image^ GetLayoutComponent(String^ folder, String^ name);
    static Image^ GetNavigationComponent(String^ folder, String^ name);
    static Image^ GetSelectionComponent(String^ kind, bool enabled, bool selected);

  private:
    static Dictionary<String ^, Image ^> ^ images_ = gcnew Dictionary<String ^, Image ^>();
    static Image ^ LoadArtwork(String ^ folder, String ^ file, int size);
    static Image ^ LoadComponentArtwork(String^ folder,String^ file,bool neutralFace);
};
public
ref class OdysseyCommand sealed
{
  public:
    String ^ Id;
    String ^ Label;
    Action<String ^> ^ Execute;
    Func<String ^, bool> ^ Available;
};
public
ref class OdysseyCommandManager sealed
{
  public:
    OdysseyCommandManager();
    void Register(String ^ id, String ^ label, Action<String ^> ^ execute, Func<String ^, bool> ^ available);
    void Bind(ToolStripItem ^ item, String ^ id);
    property Func<String ^, bool> ^ Checked;
    void Refresh();
    void Invoke(String ^ id);
    property int Count
    {
        int get()
        {
            return commands_->Count;
        }
    }

  private:
    Dictionary<String ^, OdysseyCommand ^> ^ commands_;
    List<ToolStripItem ^> ^ items_;
    void Click(Object ^ sender, EventArgs ^ e);
};
public
enum class PipelineState
{
    Pending,
    Processing,
    Completed,
    Warning,
    Failed,
    Invalidated
};
public
ref class OdysseyPipeline : Control
{
  public:
    OdysseyPipeline();
    void SetStage(int index, PipelineState state, String ^ detail);
    property array<PipelineState> ^ States;

  protected:
    virtual void OnPaint(PaintEventArgs ^ e) override;

  private:
    array<String ^> ^ labels_;
    array<String ^> ^ details_;
    ToolTip ^ tip_;

  protected:
    virtual void OnMouseMove(MouseEventArgs ^ e) override;

  public:
    ~OdysseyPipeline();
};
public
ref class OdysseyOutputView : UserControl
{
  public:
    OdysseyOutputView();
    ~OdysseyOutputView();
    void Write(String ^ level, String ^ message);
    void LoadLog(String ^ text);
    void SetCompact();

  private:
    bool closing_;
    bool pendingRows_;int outputPaletteRevision_;
    bool ReadyForRows();
    void RefreshWhenVisible(Object^,EventArgs^);
    RichTextBox^ text_;
    ComboBox^ filter_;
    ComboBox^ source_;
    CheckBox^ follow_;
    ToolStripButton^ wrap_;
    ToolStripButton^ pin_;
    List<array<String^>^>^ entries_;
    String^ log_;
    void Filter(Object^,EventArgs^);
    void ClearLog(Object^,EventArgs^);
    void Copy(Object^,EventArgs^);
    void Wrap(Object^,EventArgs^);
    void CloseOutput(Object^,EventArgs^);
    void PinOutput(Object^,EventArgs^);
    void OutputKey(Object^,KeyEventArgs^);
    [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="SendMessageW")]
    static IntPtr ScrollMessage(IntPtr window,int message,IntPtr parameter,Drawing::Point% point);
  public:
    event EventHandler^ CloseRequested;
    event EventHandler^ PinChanged;
    property bool Pinned { bool get(){return pin_->Checked;} void set(bool value){pin_->Checked=value;} }

};
} // namespace UI
} // namespace OdysseyLipSync
