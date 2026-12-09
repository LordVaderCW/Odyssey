// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.Editor.Journal;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyJournalEditorForm : IContainerDocument
    {
        private DesktopSession session;
        private bool rendering;
        private int questIndex = -1,entryIndex = -1;
        public GffDocument Document { get; private set; }
        public Func<string,byte[]> ResourceResolver { get; set; }
        public Func<IEnumerable<ArchiveResource>> ContextResources { get; set; }
        public Func<string,string,string> RequestText { get; set; }
        public Func<string,bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest,bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest,bool> SaveToContainer { get; set; }
        public Func<GFFExoLocString,GFFExoLocString> RequestLocalizations { get; set; }
        public Action<string,byte[],int> OpenReferenceEditor { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable => Document != null && !Document.IsReadOnly;
        private int Game => Document == null ? -1 : Document.Model.GameVersionIndex;
        private int QuestAddress => questIndex < 0 ? -1 : JournalEditing.Quest(Document.Model,questIndex);
        private int EntryAddress => entryIndex < 0 || questIndex < 0 ? -1 : JournalEditing.Entry(Document.Model,questIndex,entryIndex);
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title,value) => EditorDialogs.Prompt(this,title,value); ConfirmAction = text => MessageBox.Show(this,text,"Journal Editor",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this,"Save changes to " + Document.ResourceName + "?","Journal Editor",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question); RequestSaveAs = request => EditorDialogs.SaveAs(this,session,request); RequestLocalizations = value => EditorDialogs.LocalizedStrings(this,value);
            OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve);
            txtResourceName.ReadOnly = txtResourceSource.ReadOnly = true; cmbTargetGame.Items.Clear(); cmbTargetGame.Items.AddRange(new object[] { "Unspecified","KOTOR I","KOTOR II" }); cmbTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { try { CommitPending(); Document.SelectGame(cmbTargetGame.SelectedIndex-1); LoadReferences(); RefreshDocument(); } catch { rendering = true; try { cmbTargetGame.SelectedIndex = Game+1; } finally { rendering = false; } throw; } }); };
            Wire(NewJournal,tsbNew,mnuFileNew); Wire(() => OpenFile(false),tsbOpen,mnuFileOpen); Wire(() => OpenFile(true),mnuFileImport); Wire(() => Save(false),tsbSave,mnuFileSave); Wire(() => Save(true),tsbSaveAs,mnuFileSaveAs); Wire(Export,tsbExport,mnuFileExport); Wire(Close,mnuFileClose);
            Wire(() => Execute(DocumentCommand.Undo),tsbUndo,mnuEditUndo); Wire(() => Execute(DocumentCommand.Redo),tsbRedo,mnuEditRedo); Wire(() => Execute(DocumentCommand.Copy),mnuEditCopy); Wire(() => Execute(DocumentCommand.Cut),mnuEditCut); Wire(() => Execute(DocumentCommand.Paste),mnuEditPaste); Wire(() => Execute(DocumentCommand.Delete),mnuEditDelete); Wire(RemoveSelected,tsbDelete);
            Wire(() => DuplicateSelected(),tsbDuplicate,mnuEditDuplicate); Wire(AddQuest,tsbAddQuest,mnuQuestAdd,cmsQuestAdd); Wire(AddEntry,tsbAddEntry,mnuEntryAdd,cmsQuestAddEntry,tsbEntryAdd,cmsEntryAdd); Wire(DuplicateQuest,mnuQuestDuplicate,cmsQuestDuplicate); Wire(DuplicateEntry,mnuEntryDuplicate,tsbEntryDuplicate,cmsEntryDuplicate); Wire(RemoveQuest,mnuQuestRemove,cmsQuestRemove); Wire(RemoveEntry,mnuEntryRemove,tsbEntryRemove,cmsEntryRemove);
            Wire(() => MoveQuest(-1),mnuQuestMoveUp,cmsQuestMoveUp); Wire(() => MoveQuest(1),mnuQuestMoveDown,cmsQuestMoveDown); Wire(() => MoveEntry(-1),mnuEntryMoveUp,tsbEntryMoveUp,cmsEntryMoveUp); Wire(() => MoveEntry(1),mnuEntryMoveDown,tsbEntryMoveDown,cmsEntryMoveDown); Wire(SortEntries,mnuEntrySort,tsbEntrySort);
            Wire(() => { tabJournal.SelectedTab = tpgQuest; tabInspector.SelectedTab = tpgInspectorQuest; },mnuQuestProperties,cmsQuestProperties); Wire(() => { tabJournal.SelectedTab = tpgEntry; tabInspector.SelectedTab = tpgInspectorEntry; },tsbEntryEdit,cmsEntryEdit,cmsEntryProperties); Wire(RenameQuest,cmsQuestRename);
            Wire(() => tvwQuests.ExpandAll(),tsbExpandAll,mnuViewExpandAll); Wire(() => tvwQuests.CollapseAll(),tsbCollapseAll,mnuViewCollapseAll); Wire(() => { CommitPending(); LoadReferences(); RefreshDocument(); },tsbRefreshQuests,mnuToolsResolveStrings);
            Wire(() => { CommitPending(); tabJournal.SelectedTab = tpgProgression; RefreshProgression(); },mnuViewProgression,tsbRefreshProgression); Wire(() => spcWorkspace.Panel2Collapsed = !spcWorkspace.Panel2Collapsed,mnuViewProperties); Wire(() => tabDiagnostics.SelectedTab = tpgOutput,mnuViewOutput); Wire(PreviewSelected,tsbPreview,cmsEntryPreview);
            Wire(() => rtbOutput.Clear(),tsbClearOutput); Wire(() => ExportText(rtbOutput.Text,sfdOutput,"journal-output.txt"),tsbSaveOutput);
            InitializeNavigation(); InitializeFields(); InitializeLocalizedStrings(); InitializeDiagnostics();
            tabJournal.Selecting += delegate(object sender,TabControlCancelEventArgs e) { if (!rendering) try { CommitPending(); } catch (Exception error) { e.Cancel = true; Report(error); } };
            tabJournal.SelectedIndexChanged += delegate { if (!rendering) Run(RefreshDocument); };
            FormClosing += delegate(object sender,FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { e.Cancel = true; Report(error); } };
            Disposed += delegate { Document?.Dispose(); references?.Dispose(); talkTable?.Dispose(); CommandsChanged = null; }; KeyPreview = true; KeyDown += delegate(object sender,KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.Handled = e.SuppressKeyPress = true; } };
            SetDocument(JournalEditing.Create("global.jrl",-1));
        }
        private void Wire(Action action,params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { sslStatus.Text = error.Message; sslStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("Save and open a separate journal working copy before editing this read-only resource."); }
        public void BindSession(DesktopSession value) { CommitPending(); session = value ?? throw new ArgumentNullException(nameof(value)); if (Document != null) Document.SelectGame(session.GameIndex); LoadReferences(); RefreshDocument(); }
        private void SetDocument(GffDocument value)
        { JournalEditing.RequireJournal(value.Model); Document?.Dispose(); Document = value; Document.Changed += delegate { InvalidateDiagnostics(); }; questIndex = JournalEditing.Quests(Document.Model).Length == 0 ? -1 : 0; entryIndex = -1; pending.Clear(); localizedDirty = false; lvwChangeHistory.Items.Clear(); InvalidateDiagnostics(); LoadReferences(); RefreshDocument(); }
        private bool PrepareChange() { if (Document == null || (!Document.HasChanges && pending.Count == 0 && !localizedDirty)) return true; var answer = ConfirmUnsavedChanges(); return answer == DialogResult.No || answer == DialogResult.Yes && Save(false); }
        private void NewJournal() { if (!PrepareChange()) return; ResourceResolver = null; ContextResources = null; SaveToContainer = null; SetDocument(JournalEditing.Create("global.jrl",session == null ? -1 : session.GameIndex)); }
        public bool LoadResource(byte[] bytes,string name,int game,bool readOnly)
        { var value = GffDocument.Load(bytes,name,game,readOnly); try { JournalEditing.RequireJournal(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } SetDocument(value); return true; }
        public bool LoadFile(string path,bool readOnly,int game)
        { if (session != null) try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; } var value = GffDocument.LoadFile(path,game,readOnly); try { JournalEditing.RequireJournal(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } ResourceResolver = null; ContextResources = null; SaveToContainer = null; SetDocument(value); return true; }
        public bool LoadFile(string path,bool readOnly) { return LoadFile(path,readOnly,session == null ? -1 : session.GameIndex); }
        private void OpenFile(bool import) { var dialog = import ? ofdImport : ofdJournal; dialog.Filter = "Journal (*.jrl)|*.jrl|SDK GFF interchange (*.xml;*.json)|*.xml;*.json"; if (dialog.ShowDialog(this) == DialogResult.OK) LoadFile(dialog.FileName,false); }
        public bool Save(bool saveAs)
        { CommitPending(); var request = SaveDocumentRequest.ForGff(Document,RefreshDocument); if (!saveAs && SaveToContainer != null && String.IsNullOrEmpty(Document.SourcePath) && Writable) return SaveToContainer(request); if (saveAs || String.IsNullOrEmpty(Document.SourcePath) || !Writable) return RequestSaveAs(request); Guard(Document.SourcePath); Document.SaveWithBackup(Document.SourcePath,true,true); RefreshDocument(); return true; }
        private void Guard(string path) { if (session == null) throw new InvalidOperationException("Bind a desktop SDK session before writing."); session.EnsureWritableOutput(path); }
        private void Export() { CommitPending(); sfdExport.Filter = "SDK GFF XML (*.xml)|*.xml|SDK GFF JSON (*.json)|*.json|Field report (*.txt)|*.txt"; sfdExport.FileName = Path.GetFileNameWithoutExtension(Document.ResourceName) + ".xml"; if (sfdExport.ShowDialog(this) == DialogResult.OK) { Guard(sfdExport.FileName); Document.Export(sfdExport.FileName,true); } }
        private void ExportText(string text,SaveFileDialog dialog,string name) { dialog.Filter = "Text report (*.txt)|*.txt"; dialog.FileName = name; if (dialog.ShowDialog(this) == DialogResult.OK) { Guard(dialog.FileName); Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(dialog.FileName,new UTF8Encoding(false).GetBytes(text),true,true); } }
        private void Edit(string action,Action<clsGFF> edit)
        { RequireWritable(); CommitPending(); Document.Apply(edit); lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"),questIndex.ToString(),entryIndex.ToString(),action,"Previous state in Undo","Committed" })); RefreshDocument(); }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; rendering = true; try { int count = JournalEditing.Quests(Document.Model).Length; if (questIndex >= count) questIndex = count-1; if (questIndex < 0) entryIndex = -1; else if (entryIndex >= JournalEditing.Entries(Document.Model,questIndex).Length) entryIndex = JournalEditing.Entries(Document.Model,questIndex).Length-1;
                cmbTargetGame.SelectedIndex = Game+1; txtResourceName.Text = Document.ResourceName; txtResourceSource.Text = String.IsNullOrEmpty(Document.SourcePath) ? "Resource buffer" : Document.SourcePath; RefreshExplorer(); LoadFields(); RefreshEntries(); LoadLocalizedStrings(); RefreshReferenceRows(); RefreshProgression(); RefreshPreview(); RefreshInspectors();
            } finally { rendering = false; } UpdateState();
        }
        private Control FocusedControl() { Control control = ActiveControl; while (control is ContainerControl && ((ContainerControl)control).ActiveControl != null) control = ((ContainerControl)control).ActiveControl; return control; }
        private void UpdateState()
        {
            if (Document == null) return; bool changed = Document.HasChanges || pending.Count > 0 || localizedDirty,quest = questIndex >= 0,entry = quest && entryIndex >= 0; Text = "Journal Editor — " + Document.ResourceName + (changed ? " *" : "") + (Document.IsReadOnly ? " (read-only)" : ""); sslModified.Text = changed ? "Modified" : "Saved"; sslQuestCount.Text = "Quests: " + JournalEditing.Quests(Document.Model).Length; sslEntryCount.Text = "Entries: " + Enumerable.Range(0,JournalEditing.Quests(Document.Model).Length).Sum(q => JournalEditing.Entries(Document.Model,q).Length);
            foreach (var field in fields) field.Control.Enabled = Writable && (field.Entry ? entry : quest); txtQuestName.ReadOnly = rtbEntryText.ReadOnly = !Writable; txtQuestName.Enabled = quest; grpEntryText.Enabled = entry; btnApplyEntry.Enabled = btnRevertEntry.Enabled = Writable && entry; btnEditQuestName.Enabled = Writable && quest;
            tsbSave.Enabled = mnuFileSave.Enabled = Writable; tsbUndo.Enabled = mnuEditUndo.Enabled = CanExecute(DocumentCommand.Undo); tsbRedo.Enabled = mnuEditRedo.Enabled = CanExecute(DocumentCommand.Redo);
            foreach (ToolStripItem item in new ToolStripItem[] { tsbAddQuest,mnuQuestAdd,cmsQuestAdd }) item.Enabled = Writable;
            foreach (ToolStripItem item in new ToolStripItem[] { tsbAddEntry,mnuEntryAdd,tsbEntryAdd,cmsEntryAdd,cmsQuestAddEntry,mnuQuestDuplicate,cmsQuestDuplicate,mnuQuestRemove,cmsQuestRemove,mnuQuestMoveUp,cmsQuestMoveUp,mnuQuestMoveDown,cmsQuestMoveDown,cmsQuestRename,mnuEntrySort,tsbEntrySort }) item.Enabled = Writable && quest;
            foreach (ToolStripItem item in new ToolStripItem[] { mnuEntryDuplicate,tsbEntryDuplicate,cmsEntryDuplicate,mnuEntryRemove,tsbEntryRemove,cmsEntryRemove,mnuEntryMoveUp,tsbEntryMoveUp,cmsEntryMoveUp,mnuEntryMoveDown,tsbEntryMoveDown,cmsEntryMoveDown }) item.Enabled = Writable && entry;
            tsbDuplicate.Enabled = mnuEditDuplicate.Enabled = tsbDelete.Enabled = mnuEditDelete.Enabled = Writable && quest; mnuEditCopy.Enabled = CanExecute(DocumentCommand.Copy); mnuEditCut.Enabled = CanExecute(DocumentCommand.Cut); mnuEditPaste.Enabled = CanExecute(DocumentCommand.Paste);
            UpdateLocalizedState(); CommandsChanged?.Invoke(this,EventArgs.Empty);
        }
        public bool CanExecute(DocumentCommand command)
        { if (Document == null) return false; if (command == DocumentCommand.SaveAs) return true; if (command == DocumentCommand.Save) return Writable; if (command == DocumentCommand.Undo) return Writable && (Document.CanUndo || pending.Count > 0 || localizedDirty); if (command == DocumentCommand.Redo) return Writable && Document.CanRedo; if (FocusedControl() is TextBoxBase) return command == DocumentCommand.Copy || Writable; return command == DocumentCommand.Copy ? questIndex >= 0 : Writable && (command == DocumentCommand.Paste || questIndex >= 0); }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false; if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs);
            if (command == DocumentCommand.Undo || command == DocumentCommand.Redo) { CommitPending(); if (command == DocumentCommand.Undo) Document.Undo(); else Document.Redo(); RefreshDocument(); return true; }
            var text = FocusedControl() as TextBoxBase; if (text != null) { if (command == DocumentCommand.Copy) text.Copy(); else if (command == DocumentCommand.Cut) text.Cut(); else if (command == DocumentCommand.Paste) text.Paste(); else if (command == DocumentCommand.Delete) text.SelectedText = ""; return true; }
            if (command == DocumentCommand.Copy || command == DocumentCommand.Cut) { CommitPending(); Clipboard.SetText(JournalEditing.CopyXml(Document.Model,questIndex,entryIndex < 0 ? (int?)null : entryIndex)); if (command == DocumentCommand.Cut) RemoveSelected(); return true; }
            if (command == DocumentCommand.Paste) { PasteClipboard(); return true; } if (command == DocumentCommand.Delete) { RemoveSelected(); return true; } return false;
        }
    }
}
