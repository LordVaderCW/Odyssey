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
    array<Color> ^ Tracks;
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
};
public
ref class OdysseyButton : Button
{
  public:
    OdysseyButton();
    property bool Primary;

  protected:
    virtual void OnPaint(PaintEventArgs ^ e) override;
    virtual void OnMouseEnter(EventArgs ^ e) override;
    virtual void OnMouseLeave(EventArgs ^ e) override;

  private:
    bool hot_;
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
    virtual property System::Drawing::Rectangle DisplayRectangle
    {
        System::Drawing::Rectangle get() override;
    }

  protected:
    virtual void OnPaint(PaintEventArgs ^ e) override;
    virtual void OnMouseDown(MouseEventArgs ^ e) override;
    virtual void OnMouseWheel(MouseEventArgs ^ e) override;
    virtual void OnSelectedIndexChanged(EventArgs ^ e) override;
    virtual void OnLayout(LayoutEventArgs ^ e) override;

  private:
    int firstTab_;
    System::Drawing::Rectangle TabBounds(int index);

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

  protected:
    virtual void OnDrawNode(DrawTreeNodeEventArgs ^ e) override;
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

  private:
    static Dictionary<String ^, Image ^> ^ images_ = gcnew Dictionary<String ^, Image ^>();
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
    void CompactFilter(Object ^ sender, EventArgs ^ e);
    bool pendingRows_;
    bool refreshingRows_;
    bool closing_;
    bool ReadyForRows();
    void RefreshWhenVisible(Object ^ sender, EventArgs ^ e);

  private:
    OdysseyDataGrid ^ grid_;
    ComboBox ^ filter_;
    CheckBox ^ follow_;
    List<array<String ^> ^> ^ entries_;
    String ^ log_;
    void Filter(Object ^ sender, EventArgs ^ e);
    void ClearLog(Object ^ sender, EventArgs ^ e);
    void Copy(Object ^ sender, EventArgs ^ e);
};
} // namespace UI
} // namespace OdysseyLipSync
