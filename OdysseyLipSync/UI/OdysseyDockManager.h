#pragma once
#include "OdysseyUI.h"
#include "DockOverlay.h"
namespace OdysseyLipSync
{
namespace UI
{
ref class OdysseyDockManager;
/// <summary>Floating editors share the owner's transport and text-entry rules.</summary>
public interface class IDockPlaybackHost
{
    bool HandlePlaybackKey(Control^ focusRoot,KeyEventArgs^ e,bool keyUp);
    void ResetPlaybackKey();
};
public
ref class OdysseyDockPanel : UserControl
{
  public:
    OdysseyDockPanel(String ^ id, String ^ title, Control ^ content, OdysseyDockManager ^ manager);
    ~OdysseyDockPanel();
    String ^ Id;
    String ^ Title;
    String ^ Region;
    String ^ Home;
    Form ^ Floating;
    Control ^ Content;
    bool Collapsed;
    bool Fixed;

  private:
    OdysseyDockManager ^ manager_;
    Panel^ body_;
    Panel^ headerGap_;
    OdysseyToolBar ^ header_;
    ToolStripLabel^ title_;
    ToolStripButton^ close_;
    ToolStripButton^ maximize_;
    ToolStripDropDownButton^ menu_;
    ToolStripMenuItem^ dockWith_;
    void ApplyHeaderPreferences(Object^ sender,EventArgs^ e);
    void HeaderLayout(Object^,LayoutEventArgs^);
    void ClipHeader(Object^,EventArgs^);
    void Action(Object ^ sender, EventArgs ^ e);
    void PrepareMenu(Object^ sender,EventArgs^ e);
    Point dragStart_;
    Point dragGrab_;
    bool dragArmed_;
    bool transferringCapture_;
    Drawing::Size expandedSize_;
    void HeaderDown(Object ^ sender, MouseEventArgs ^ e);
    void HeaderMove(Object ^ sender, MouseEventArgs ^ e);
    void HeaderUp(Object ^ sender, MouseEventArgs ^ e);
    void HeaderCaptureChanged(Object^ sender,EventArgs^ e);

  internal:
    void RefreshHeaderState();
    void CaptureHeader(bool capture);
    bool RouteHeaderMouse(Message% message);
    property int VerticalChrome {int get(){return HeaderExtent+body_->Padding.Vertical;}}
    property int HeaderExtent { int get(){return Padding.Top+header_->Height+headerGap_->Height;} }

  public:
    void Float();
    void ToggleCollapse();
};
public
ref class DockPlacement sealed
{
  public:
    property String ^ Id;
    property String ^ Region;
    property bool Hidden;
    property bool Floating;
    property String^ FloatingGroup;
    property bool Collapsed;
    property int X;
    property int Y;
    property int Width;
    property int Height;
};
public ref class WorkspaceSplit sealed {
public:
    property String^ Host;
    property String^ Name;
    property bool Stacked;
    property bool Before;
    property double Ratio;
};
public
ref class DockLayout sealed
{
  public:
    DockLayout();
    property int Version;
    property int LeftWidth;
    property int RightWidth;
    property double DocumentRatio;
    property String ^ Preset;
    property List<DockPlacement ^> ^ Panels;
    property List<WorkspaceSplit^>^ Splits;
    property Dictionary<String ^, String ^> ^ ActiveTabs;
    property double LeftRatio;
    property double RightRatio;
    property double OutputRatio;
    property int PreviewWidth;
    property bool DialogueOutputVisible;
    property bool DialogueOutputPinned;
    property int DialogueOutputHeight;
};
public
ref class OdysseyDockManager : UserControl
{
  public:
    OdysseyDockManager(Control ^ documents, Control ^ animation);
    ~OdysseyDockManager();
    OdysseyDockPanel ^ AddPanel(String ^ id, String ^ title, Control ^ content, String ^ region);
    void SetFixedLeftHeader(Control^ content);
    void SetFixedLeftContent(Control^ content);
    void SetFixedRightContent(Control^ content,int logicalWidth);
    OdysseyDockPanel^ AddFixedPanel(String^ id,String^ title,Control^ content);
    property bool StandaloneAnimation;
    void EnableWorkspaceDocking();
    void Move(String ^ id, String ^ region);
    void ShowPanel(String ^ id);
    void HidePanel(String ^ id);
    void FloatPanel(String ^ id);
    void DockWith(String^ id,String^ targetId);
    void ReturnPanel(String^ id);
    void ReturnFloatingWindow(Form^ window);
    void RegisterDropTarget(Control^ control,String^ destination);
    void BeginPanelDrag(String^ id,Point screenPosition,Point grabOffset);
    void UpdatePanelDrag(Point screenPosition);
    void EndPanelDrag(bool cancel);
    property bool IsDragging { bool get(){return dragging_!=nullptr;} }
    property String^ DockPreviewTarget { String^ get(){return dragTarget_;} }
    property Rectangle DockPreviewBounds { Rectangle get(){return dragPreviewBounds_;} }
    void TogglePanel(String ^ id);
    void CollapseChanged(String ^ id);
    void SetLayout(String ^ name);
    void SaveLayout();
    void RestoreLayout();
    void MaximizePanel(String ^ id);
    property String ^ LayoutPath;
    property bool DialogueOutputVisible;
    property bool DialogueOutputPinned;
    property int DialogueOutputHeight;
    bool IsPanelVisible(String ^ id);
    property bool PersistenceEnabled;
    /// <summary>Disables user rearrangement while retaining the docking implementation.</summary>
    property bool DockingEnabled;
    property String ^ Preset;
    property Dictionary<String ^, OdysseyDockPanel ^> ^ Panels;
  property SplitContainer ^ Documents { SplitContainer ^ get() { return center_; } } private : SplitContainer ^ root_;
    OdysseyPanel ^ upperViewport_;
    SplitContainer ^ right_;
    SplitContainer ^ leftStack_;
    Control^ fixedLeftHeader_;
    Control^ fixedRightContent_;
    int fixedRightWidth_;
    SplitContainer ^ rightStack_;
    SplitContainer ^ center_;
    SplitContainer ^ topWorkspace_;
    SplitContainer ^ lowerLeft_;
    Dictionary<String ^, OdysseyTabControl ^> ^ groups_;
    Dictionary<Form^,OdysseyTabControl^>^ floatingGroups_;
    Dictionary<Form^,String^>^ floatingIds_;
    Dictionary<Control^,String^>^ dropTargets_;
    bool flexible_;
    EditorDockOverlay^ guides_;
    WorkspaceSplit^ proposed_;
    List<SplitContainer^>^ branches_;
    String^ tabDrag_;
    Point tabStart_;
    void BindStrip(OdysseyTabControl^ group);
    void TabDown(Object^,MouseEventArgs^);
    void TabMove(Object^,MouseEventArgs^);
    void TabUp(Object^,MouseEventArgs^);
    String^ AddSplit(WorkspaceSplit^ data);
    void PruneSplits(bool all);
    bool Occupied(Control^ branch);
    bool RegionOccupied(String^ name);
    void WorkspaceTarget(Point point);
    OdysseyDockPanel^ dragging_;
    Form^ dragOriginWindow_;
    String^ dragOriginRegion_;
    String^ dragOriginSelection_;
    int dragOriginIndex_;
    Rectangle dragOriginBounds_;
    FormWindowState dragOriginState_;
    Point dragOffset_;
    String^ dragTarget_;
    Rectangle dragPreviewBounds_;
    Form^ dragPreview_;
    bool creatingDrag_;
    Drawing::Size dragInitialSize_;
    Point dragInitialLocation_;
    void FindDragTarget(Point screenPosition);
    void SetDragTarget(String^ target,Rectangle bounds);
    Rectangle RegionPreview(String^ region,Rectangle workspace);
    void DragAvailabilityChanged(Object^ sender,EventArgs^ e);
    void RemoveFromGroup(OdysseyDockPanel^ panel);
    void AddToGroup(OdysseyDockPanel^ panel,OdysseyTabControl^ group);
    void DockInWindow(String^ id,Form^ window);
    void FloatingClosing(Object^ sender,FormClosingEventArgs^ e);
    void UpdateFloatingTitle(Form^ window);
    void FloatingSizeChanged(Object^ sender,EventArgs^ e);
    bool disposing_;
    Dictionary<String ^, bool> ^ visibility_;
    void DockEnter(Object ^ sender, DragEventArgs ^ e);
    void DockDrop(Object ^ sender, DragEventArgs ^ e);
    void ResizeLayout(Object ^ sender, EventArgs ^ e);
    void Visibility();
    String ^ SettingsPath();
    bool arranging_;
};
} // namespace UI
} // namespace OdysseyLipSync
