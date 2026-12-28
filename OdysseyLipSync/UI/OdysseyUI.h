#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
namespace OdysseyLipSync
{
namespace UI
{
/// <summary>Batches a control tree's layout and native redraw until resizing completes.</summary>
public ref class OdysseyLayoutBatch sealed
{
public:
    OdysseyLayoutBatch(Control^ root);
    ~OdysseyLayoutBatch();
private:
    Control^ root_;
    List<Control^>^ controls_;
    List<KeyValuePair<Control^,IntPtr>>^ windows_;
    void Collect(Control^ control);
    [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="SendMessageW")]
    static IntPtr SendMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [System::Runtime::InteropServices::DllImport("user32.dll")]
    static bool RedrawWindow(IntPtr window,IntPtr rectangle,IntPtr region,unsigned int flags);
    [System::Runtime::InteropServices::DllImport("user32.dll")]
    static bool ShowWindow(IntPtr window,int command);
};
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
    array<Color> ^ Tracks;
};
/// <summary>Application-wide visibility of optional dock-header controls.</summary>
public ref class OdysseyControlPreferences sealed
{
public:
    OdysseyControlPreferences(){Version=1;ShowPanelIcons=true;TitleAlignment="Left";IconAlignment="Left";TitleHeight=28;IconWidth=16;IconHeight=16;HeaderPadding=4;HeaderMargin=0;}
    property String^ PreviewDnaPath;
    property String^ TitleAlignment;
    property String^ IconAlignment;
    property int TitleHeight;
    property int IconWidth;
    property int IconHeight;
    property int HeaderPadding;
    property int HeaderMargin;
    void Validate();
    property int Version;
    property bool ShowPanelIcons;
    property bool ShowPanelMenus;
    property bool ShowPanelCloseButtons;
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
private:
    static OdysseyControlPreferences^ current_=gcnew OdysseyControlPreferences();
    static String^ Path();
};
public
ref class OdysseyThemeManager abstract sealed
{
  public:
    static property OdysseyPalette ^ Palette { OdysseyPalette ^ get(); } static property Drawing::Font ^
        Font { Drawing::Font ^ get(); } static void Apply(Control ^ root);
    static int Scale(Control ^ control, int logical);
    static Color Track(int index);
    static property String^ Preset {String^ get(){return preset_;}}
    static property int Revision {int get(){return revision_;}}
    static void SetPreset(String^ name);
    static void LoadSettings();
    static void SavePreset(String^ name);

  private:
    static OdysseyPalette ^ palette_;
    static Drawing::Font ^ font_;
    static Drawing::Font ^ toolbarFont_;
    static String^ preset_="Light";
    static int revision_;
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
    property bool Primary;
    property bool PreserveImageColors;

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

  private:
    bool hot_;
    bool pressed_;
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
    virtual void OnPaint(PaintEventArgs ^ e) override;
  private:
    bool commandRibbon_;
    Image^ brandLogo_;
};
public
ref class OdysseyMenuBar : MenuStrip
{
  public:
    OdysseyMenuBar();
};
public
ref class OdysseyTabControl : TabControl
{
  public:
    OdysseyTabControl();
    property bool HideSingleTab;
    property bool AnimationEditorIcons;
    virtual property System::Drawing::Rectangle DisplayRectangle
    {
        System::Drawing::Rectangle get() override;
    }

  protected:
    virtual void OnPaint(PaintEventArgs ^ e) override;
    virtual void OnMouseDown(MouseEventArgs ^ e) override;
    virtual void OnMouseWheel(MouseEventArgs ^ e) override;
    virtual void OnMouseMove(MouseEventArgs ^ e) override;
    virtual void OnMouseLeave(EventArgs ^ e) override;
    virtual void OnSelectedIndexChanged(EventArgs ^ e) override;
    virtual void OnLayout(LayoutEventArgs ^ e) override;

  private:
    int firstTab_;
    int hotTab_ = -1;
    System::Drawing::Rectangle TabBounds(int index);
    Image^ TabIcon(int index);

  protected:
    virtual void OnDrawItem(DrawItemEventArgs ^ e) override;
};
public
ref class OdysseyDataGrid : DataGridView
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
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnHandleDestroyed(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnDrawNode(DrawTreeNodeEventArgs ^ e) override;
    virtual void OnMouseMove(MouseEventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
  private:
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

  private:
    Object ^ target_;
    bool updating_;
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
    bool pendingRows_;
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
