#pragma once
#include "OdysseyUI.h"
namespace OdysseyLipSync
{
namespace UI
{
ref class OdysseyDockManager;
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

  private:
    OdysseyDockManager ^ manager_;
    Panel^ body_;
    Panel^ headerGap_;
    OdysseyToolBar ^ header_;
    ToolStripLabel^ title_;
    ToolStripButton^ close_;
    ToolStripDropDownButton^ menu_;
    ToolStripMenuItem^ dockWith_;
    void ApplyHeaderPreferences(Object^ sender,EventArgs^ e);
    void HeaderLayout(Object^,LayoutEventArgs^);
    void ClipHeader(Object^,EventArgs^);
    void Action(Object ^ sender, EventArgs ^ e);
    void PrepareMenu(Object^ sender,EventArgs^ e);
    void ContinueDrag(Object^ sender,QueryContinueDragEventArgs^ e);
    Point dragStart_;
    bool dragCancelled_;
    Drawing::Size expandedSize_;
    void HeaderDown(Object ^ sender, MouseEventArgs ^ e);
    void HeaderMove(Object ^ sender, MouseEventArgs ^ e);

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
    void Move(String ^ id, String ^ region);
    void ShowPanel(String ^ id);
    void HidePanel(String ^ id);
    void FloatPanel(String ^ id);
    void DockWith(String^ id,String^ targetId);
    void ReturnPanel(String^ id);
    void ReturnFloatingWindow(Form^ window);
    void RegisterDropTarget(Control^ control,String^ destination);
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
    SplitContainer ^ rightStack_;
    SplitContainer ^ center_;
    SplitContainer ^ topWorkspace_;
    SplitContainer ^ lowerLeft_;
    Dictionary<String ^, OdysseyTabControl ^> ^ groups_;
    Dictionary<Form^,OdysseyTabControl^>^ floatingGroups_;
    Dictionary<Form^,String^>^ floatingIds_;
    Dictionary<Control^,String^>^ dropTargets_;
    void RemoveFromGroup(OdysseyDockPanel^ panel);
    void AddToGroup(OdysseyDockPanel^ panel,OdysseyTabControl^ group);
    void DockInWindow(String^ id,Form^ window);
    void FloatingClosing(Object^ sender,FormClosingEventArgs^ e);
    void UpdateFloatingTitle(Form^ window);
    bool disposing_;
    String ^ maximized_;
    bool maximizedWasFloating_;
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
