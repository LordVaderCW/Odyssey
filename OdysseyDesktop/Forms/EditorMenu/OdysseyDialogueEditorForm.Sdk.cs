// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyDialogueEditorForm : IContainerDocument
    {
        private DesktopSession session;
        private object selection;
        private bool rendering, pending;
        private int treeVersion;
        private string displayedText = "", displayedComment = "";
        private readonly Dictionary<Control, string> draftBaseline = new Dictionary<Control, string>();
        private readonly Dictionary<Control, ScalarBinding> scalarBindings = new Dictionary<Control, ScalarBinding>();
        private readonly Dictionary<string, TreeNode> nodeItems = new Dictionary<string, TreeNode>();
        private byte[] copiedBranch; private bool copiedEntry; private int copiedIndex, copiedStructure; private Guid documentId = Guid.NewGuid(), copiedDocument;
        private clsDialogTlk talkTable;
        private static readonly int[] Languages = { 0, 1, 2, 3, 4, 5, 128, 129, 130, 131 };
        private int language, gender;
        private sealed class ScalarBinding { internal string Name, Default; internal GFFField Type; internal int Scope; }
        public GffDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<GFFExoLocString, GFFExoLocString> RequestLocalizations { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private DialogueLinkAddress SelectedLink { get { return selection as DialogueLinkAddress; } }
        private DialogueNodeAddress SelectedNode
        {
            get { if (Document == null) return null; var node = selection as DialogueNodeAddress; if (node != null) return node; var link = SelectedLink; if (link == null) return null; try { return DialogueGraph.Node(Document.Model, link.TargetIsEntry, link.TargetIndex); } catch (ArgumentOutOfRangeException) { return null; } }
        }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            RequestLocalizations = value => EditorDialogs.LocalizedStrings(this, value);
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Unsaved dialogue changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            txtResourceName.ReadOnly = txtNodeIndex.ReadOnly = txtNodeType.ReadOnly = txtLinkIndex.ReadOnly = true; stpEditorProgress.Visible = false;
            cboLanguage.SelectedIndex = cboGender.SelectedIndex = 0; cboConversationType.Items.Clear(); cboConversationType.Items.AddRange(new object[] { "Human (0)", "Computer (1)" });
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { int target = cboTargetGame.SelectedIndex - 1; try { CommitPending(); Document.SelectGame(target); LoadTalkTable(); RefreshDocument(); StartAudioIndex(); } finally { rendering = true; cboTargetGame.SelectedIndex = Document.Model.GameVersionIndex + 1; rendering = false; } }); };
            cboConversationType.SelectedIndexChanged += delegate { if (!rendering && Document != null && cboConversationType.SelectedIndex >= 0 && cboConversationType.SelectedIndex < 2) { int type = cboConversationType.SelectedIndex; Run(() => Edit("Conversation type", g => DialogueGraph.Set(g, 0, "ConversationType", GFFField.GFF_int, type.ToString()))); } };
            cboLanguage.SelectedIndexChanged += LocalizationChanged; cboGender.SelectedIndexChanged += LocalizationChanged;
            tvwDialogue.AfterSelect += delegate(object sender, TreeViewEventArgs e) { if (rendering) return; object target = e.Node.Tag; int version = treeVersion; BeginInvoke(new Action(() => { if (!IsDisposed && version == treeVersion) Run(() => { CommitPending(); selection = target; LoadSelection(); UpdateState(); }); })); };
            tvwDialogue.NodeMouseClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwDialogue.SelectedNode = e.Node; };
            tvwDialogue.NodeMouseDoubleClick += delegate { Run(GoToTarget); };
            txtHierarchyFilter.TextChanged += delegate { if (!rendering) Run(() => { CommitPending(); BuildTree(); }); }; btnClearFilter.Click += delegate { txtHierarchyFilter.Clear(); };
            rtbDialogueText.TextChanged += DraftChanged; rtbComments.TextChanged += DraftChanged; txtStringRef.TextChanged += DraftChanged;
            BindScalar(txtSpeaker, "Speaker", GFFField.GFF_CExoString, ""); BindScalar(txtListener, "Listener", GFFField.GFF_CExoString, "");
            BindScalar(txtScript1, "Script", GFFField.GFF_CResRef, ""); BindScalar(txtScript2, "Script2", GFFField.GFF_CResRef, "");
            BindScalar(txtCondition1, "Active", GFFField.GFF_CResRef, "", 1); BindScalar(txtCondition2, "Active2", GFFField.GFF_CResRef, "", 1);
            BindScalar(chkNegateCondition1, "Not", GFFField.GFF_byte, "0", 1); BindScalar(chkNegateCondition2, "Not2", GFFField.GFF_byte, "0", 1);
            BindScalar(chkIsChildLink, "IsChild", GFFField.GFF_byte, "0", 1); BindScalar(txtLinkTarget, "Index", GFFField.GFF_dword, "0", 1); BindScalar(cboConditionOperator, "Logic", GFFField.GFF_int, "0", 1);
            BindScalar(txtVoiceOver, "VO_ResRef", GFFField.GFF_CResRef, ""); BindScalar(txtSound, "Sound", GFFField.GFF_CResRef, ""); BindScalar(chkSoundExists, "SoundExists", GFFField.GFF_byte, "0");
            BindScalar(txtVoiceOverID, "VO_ID", GFFField.GFF_CExoString, "", 2); BindScalar(txtNodeDelay, "Delay", GFFField.GFF_dword, UInt32.MaxValue.ToString());
            BindScalar(txtCameraID, "CameraID", GFFField.GFF_int, "-1"); BindScalar(txtCameraAngle, "CameraAngle", GFFField.GFF_dword, "0"); BindScalar(txtCameraAnimation, "CameraAnimation", GFFField.GFF_word, "0"); BindScalar(txtCameraVideoEffect, "CamVidEffect", GFFField.GFF_int, "-1");
            lblCameraEffect.Text = "Field of view:"; BindScalar(txtCameraEffect, "CamFieldOfView", GFFField.GFF_float, "0");
            btnApplyText.Click += delegate { Run(CommitPending); }; btnRevertText.Click += delegate { pending = false; LoadSelection(); UpdateState(); };
            btnResolveTLK.Click += delegate { Run(ResolveTalkText); }; btnLocalisedStrings.Click += delegate { Run(EditLocalizations); };
            btnGoToLinkTarget.Click += delegate { Run(GoToTarget); };
            btnBrowseScript1.Click += delegate { BrowseResRef(txtScript1, ofdScript); }; btnBrowseScript2.Click += delegate { BrowseResRef(txtScript2, ofdScript); }; btnBrowseCondition1.Click += delegate { BrowseResRef(txtCondition1, ofdScript); }; btnBrowseCondition2.Click += delegate { BrowseResRef(txtCondition2, ofdScript); };
            Wire(() => { if (PrepareChange()) SetDocument(DialogueGraph.Create("new-dialogue.dlg", session != null && session.GameIndex >= 0 ? session.GameIndex : 1)); }, tsbNew);
            Wire(() => { if (ofdDialogue.ShowDialog(this) == DialogResult.OK) LoadFile(ofdDialogue.FileName, false); }, tsbOpen);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs); Wire(Undo, tsbUndo); Wire(() => { CommitPending(); Document.Redo(); RefreshDocument(); }, tsbRedo);
            Wire(() => AddNode(true), tsbAddEntry, mnuNodeAddEntry); Wire(() => AddNode(false), tsbAddReply, mnuNodeAddReply); Wire(AddLink, tsbAddLink, mnuNodeAddLink);
            Wire(DeleteSelection, tsbDeleteNode, mnuNodeDelete); Wire(DuplicateBranch, mnuNodeDuplicate); mnuNodeDuplicate.Text = "Duplicate Branch";
            Wire(CopyBranch, mnuNodeCopy); Wire(() => { CopyBranch(); DeleteSelection(); }, mnuNodeCut); Wire(PasteBranch, mnuNodePaste); Wire(PasteLink, mnuNodePasteAsLink);
            Wire(() => MoveSelection(-1), tsbMoveUp, mnuNodeMoveUp); Wire(() => MoveSelection(1), tsbMoveDown, mnuNodeMoveDown); Wire(GoToTarget, mnuNodeGoToTarget);
            Wire(() => tvwDialogue.ExpandAll(), tsbExpandAll); Wire(() => tvwDialogue.CollapseAll(), tsbCollapseAll); Wire(() => { if (tvwDialogue.SelectedNode != null) tvwDialogue.SelectedNode.ExpandAll(); }, mnuNodeExpand); Wire(() => { if (tvwDialogue.SelectedNode != null) tvwDialogue.SelectedNode.Collapse(); }, mnuNodeCollapse); Wire(() => tabInspector.SelectedTab = tpgProperties, mnuNodeProperties);
            Wire(Find, tsbFind); Wire(ValidateDialogue, tsbValidate);
            lvwFindResults.DoubleClick += delegate { Run(() => { if (lvwFindResults.SelectedItems.Count > 0) SelectCanonical((DialogueNodeAddress)lvwFindResults.SelectedItems[0].Tag); }); };
            InitializeAnimations(); InitializePreview(); InitializeAudio(); InitializeResponsiveLayout();
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { DisposeAudio(); if (talkTable != null) talkTable.Dispose(); if (Document != null) Document.Dispose(); CommandsChanged = null; };
            SetDocument(DialogueGraph.Create("new-dialogue.dlg", 1));
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + "\r\n"); erpEditor.SetError(grpDialogueText, error.Message); }
        private void RequireSession() { if (session == null) throw new InvalidOperationException("Open this editor from the Odyssey desktop SDK session."); }
        private void RequireNode() { if (SelectedNode == null) throw new InvalidOperationException("Select an NPC entry or player reply first."); }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (session.GameIndex >= 0) Document.SelectGame(session.GameIndex); LoadTalkTable(); RefreshDocument(); StartAudioIndex(); }
        private void SetDocument(GffDocument value)
        { if (Document != null) Document.Dispose(); Document = value; documentId = Guid.NewGuid(); selection = null; pending = false; lvwChangeHistory.Items.Clear(); rendering = true; txtHierarchyFilter.Clear(); rendering = false; LoadTalkTable(); RefreshDocument(); StartAudioIndex(); }
        private bool PrepareChange() { if (Document == null || (!pending && !Document.HasChanges)) return true; var answer = ConfirmUnsavedChanges(); return answer == DialogResult.No || (answer == DialogResult.Yes && Save(false)); }
        public bool LoadFile(string path, bool readOnly) { return LoadFile(path, readOnly, session != null && session.GameIndex >= 0 ? session.GameIndex : 1); }
        public bool LoadFile(string path, bool readOnly, int gameIndex)
        { RequireSession(); try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; } return AcceptDocument(GffDocument.LoadFile(path, gameIndex, readOnly)); }
        public bool LoadResource(byte[] bytes, string name, int gameIndex, bool readOnly) { return AcceptDocument(GffDocument.Load(bytes, name, gameIndex, readOnly)); }
        private bool AcceptDocument(GffDocument next)
        { try { if (next.Model.FileType.Trim() != "DLG") throw new InvalidDataException("The selected resource is not a DLG dialogue."); DialogueGraph.Links(next.Model, null); foreach (var node in DialogueGraph.Nodes(next.Model)) { DialogueGraph.Text(next.Model, node); DialogueGraph.Links(next.Model, node); } if (!PrepareChange()) { next.Dispose(); return false; } } catch { next.Dispose(); throw; } SetDocument(next); return true; }
        private bool Save(bool saveAs)
        { RequireSession(); CommitPending(); if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForDialogue(Document, RefreshDocument)); if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath)) return RequestSaveAs(SaveDocumentRequest.ForDialogue(Document, () => { RefreshDocument(); StartAudioIndex(); })); SaveTo(Document.SourcePath, true); return true; }
        public void SaveTo(string path, bool overwrite)
        { RequireSession(); CommitPending(); session.EnsureWritableOutput(path); var errors = DialogueGraph.Validate(Document.Model); if (errors.Count > 0) throw new InvalidDataException("Fix dialogue reference errors before saving: " + errors[0]); Document.Save(path, overwrite); RefreshDocument(); stlStatus.Text = "Saved " + Path.GetFileName(path); StartAudioIndex(); }
        private void Edit(string description, Action<clsGFF> action)
        { CommitPending(); var before = Document.Model; Document.Apply(action); foreach (var change in GffSearch.Compare(before, Document.Model)) lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), NodeLabel(), description + " / " + change.Path, change.Before ?? "(missing)", change.After ?? "(missing)" })); while (lvwChangeHistory.Items.Count > 1000) lvwChangeHistory.Items.RemoveAt(0); pending = false; RefreshDocument(); stlStatus.Text = description; }
        private string NodeLabel() { return SelectedNode == null ? "Conversation" : SelectedNode.ToString(); }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; pending = false; rendering = true;
            try { txtResourceName.Text = Document.ResourceName; cboTargetGame.SelectedIndex = Document.Model.GameVersionIndex + 1; int type; if (!Int32.TryParse(DialogueGraph.Get(Document.Model, 0, "ConversationType", "0"), out type)) type = 0; while (cboConversationType.Items.Count > 2) cboConversationType.Items.RemoveAt(2); if (type < 0 || type > 1) { cboConversationType.Items.Add("Other (" + type + ")"); cboConversationType.SelectedIndex = 2; } else cboConversationType.SelectedIndex = type; }
            finally { rendering = false; }
            NormalizeSelection(); lvwValidation.Items.Clear(); lvwFindResults.Items.Clear(); StopPreview(); BuildTree(); LoadSelection(); UpdateState();
        }
        private void NormalizeSelection()
        {
            try
            {
                var node = selection as DialogueNodeAddress; if (node != null) selection = DialogueGraph.Node(Document.Model, node.IsEntry, node.Index);
                var link = selection as DialogueLinkAddress; if (link != null) { var parent = link.Owner == 0 ? null : DialogueGraph.Nodes(Document.Model).FirstOrDefault(n => n.Structure == link.Owner); var links = DialogueGraph.Links(Document.Model, parent); selection = links.FirstOrDefault(l => l.Structure == link.Structure); }
            }
            catch (ArgumentOutOfRangeException) { selection = null; }
        }
        private void BuildTree()
        {
            treeVersion++; rendering = true; tvwDialogue.BeginUpdate();
            try
            {
                tvwDialogue.Nodes.Clear(); nodeItems.Clear(); var root = tvwDialogue.Nodes.Add("Conversation"); var starters = root.Nodes.Add("Starting links"); starters.Tag = "Starting";
                foreach (var link in DialogueGraph.Links(Document.Model, null)) starters.Nodes.Add(LinkItem(link));
                foreach (bool entry in new[] { true, false })
                {
                    var group = root.Nodes.Add(entry ? "NPC entries (including unused)" : "Player replies (including unused)"); group.Tag = entry ? "Entries" : "Replies";
                    foreach (var node in DialogueGraph.Nodes(Document.Model).Where(n => n.IsEntry == entry))
                    {
                        string text = DialogueGraph.DisplayText(Document.Model, node, language, gender, talkTable); string label = node + ": " + OneLine(text);
                        if (txtHierarchyFilter.Text.Length > 0 && label.IndexOf(txtHierarchyFilter.Text, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        var item = new TreeNode(label) { Tag = node, ForeColor = entry ? Color.DarkRed : Color.DarkBlue }; group.Nodes.Add(item); nodeItems[node.ToString()] = item;
                        foreach (var link in DialogueGraph.Links(Document.Model, node)) item.Nodes.Add(LinkItem(link));
                    }
                    group.Expand();
                }
                root.Expand(); starters.Expand(); TreeNode current = null; var selectedNode = selection as DialogueNodeAddress;
                if (selectedNode != null) nodeItems.TryGetValue(selectedNode.ToString(), out current); var edge = SelectedLink;
                if (edge != null) current = Flatten(root).FirstOrDefault(n => n.Tag is DialogueLinkAddress && ((DialogueLinkAddress)n.Tag).Owner == edge.Owner && ((DialogueLinkAddress)n.Tag).Index == edge.Index);
                tvwDialogue.SelectedNode = current ?? root;
            }
            finally { tvwDialogue.EndUpdate(); rendering = false; }
        }
        private static IEnumerable<TreeNode> Flatten(TreeNode root) { var pendingNodes = new Queue<TreeNode>(); pendingNodes.Enqueue(root); while (pendingNodes.Count > 0) { var node = pendingNodes.Dequeue(); yield return node; foreach (TreeNode child in node.Nodes) pendingNodes.Enqueue(child); } }
        private TreeNode LinkItem(DialogueLinkAddress link)
        {
            string label = "Link " + link.Index + " → " + (link.TargetIsEntry ? "Entry " : "Reply ") + link.TargetIndex;
            try { label += ": " + OneLine(DialogueGraph.DisplayText(Document.Model, DialogueGraph.Node(Document.Model, link.TargetIsEntry, link.TargetIndex), language, gender, talkTable)); } catch (ArgumentOutOfRangeException) { label += " (invalid target)"; }
            return new TreeNode(label) { Tag = link, ForeColor = Color.DarkGreen, ToolTipText = "Conditions belong to this link. Go To Target opens its shared dialogue node." };
        }
        private static string OneLine(string value) { value = (value ?? "").Replace("\r", "").Replace("\n", " / "); return value.Length > 140 ? value.Substring(0, 140) + "..." : value; }
        private void SelectCanonical(DialogueNodeAddress node) { CommitPending(); selection = DialogueGraph.Node(Document.Model, node.IsEntry, node.Index); rendering = true; txtHierarchyFilter.Clear(); rendering = false; BuildTree(); LoadSelection(); UpdateState(); }
        private void GoToTarget() { var link = SelectedLink; if (link != null) SelectCanonical(DialogueGraph.Node(Document.Model, link.TargetIsEntry, link.TargetIndex)); }
        private void AddNode(bool entry)
        {
            var parent = SelectedNode; if (parent != null && parent.IsEntry == entry) throw new InvalidOperationException("NPC entries lead to replies, and replies lead to NPC entries. Select the conversation root to add a starting entry."); if (parent == null && !entry) throw new InvalidOperationException("Select an NPC entry before adding its player reply.");
            Edit(entry ? "Add NPC entry" : "Add player reply", g => { var node = DialogueGraph.AddNode(g, entry, ""); selection = DialogueGraph.AddLink(g, parent, node, false); });
        }
        private void AddLink()
        {
            var parent = SelectedNode; bool entry = parent == null || !parent.IsEntry; string input = RequestText("Link to " + (entry ? "NPC entry" : "player reply") + " index", "0"); if (input == null) return; int index = Int32.Parse(input, CultureInfo.InvariantCulture);
            Edit("Add link", g => selection = DialogueGraph.AddLink(g, parent, DialogueGraph.Node(g, entry, index), true));
        }
        private void DeleteSelection()
        { var link = SelectedLink; var node = SelectedNode; if (link == null && node == null) throw new InvalidOperationException("Select a node or link to delete."); Edit(link != null ? "Remove link; target retained" : "Delete node and incoming links", g => { if (link != null) DialogueGraph.RemoveLink(g, link); else DialogueGraph.RemoveNode(g, node); selection = null; }); }
        private void CopyBranch() { RequireNode(); CommitPending(); var node = SelectedNode; copiedBranch = Document.GetBytes(); copiedEntry = node.IsEntry; copiedIndex = node.Index; copiedStructure = node.Structure; copiedDocument = documentId; UpdateState(); }
        private void PasteBranch()
        { if (copiedBranch == null) return; var parent = SelectedNode; if (copiedEntry != (parent == null || !parent.IsEntry)) throw new InvalidOperationException("Select a parent of the opposite node type before pasting this branch."); var source = new clsGFF(copiedBranch, Document.Model.GameVersionIndex, false); Edit("Paste branch", g => { var root = DialogueGraph.CopyBranch(source, DialogueGraph.Node(source, copiedEntry, copiedIndex), g); selection = DialogueGraph.AddLink(g, parent, root, false); }); }
        private void PasteLink()
        { if (copiedBranch == null || copiedDocument != documentId) throw new InvalidOperationException("Paste as Link requires a copied node from this open dialogue."); var target = DialogueGraph.Nodes(Document.Model).FirstOrDefault(n => n.IsEntry == copiedEntry && n.Structure == copiedStructure); if (target == null) throw new InvalidOperationException("The copied node was deleted. Paste its branch to create a separate copy."); var parent = SelectedNode; Edit("Paste link", g => selection = DialogueGraph.AddLink(g, parent, target, true)); }
        private void DuplicateBranch()
        { RequireNode(); CommitPending(); var node = SelectedNode; var source = new clsGFF(Document.GetBytes(), Document.Model.GameVersionIndex, false); Edit("Duplicate branch", g => selection = DialogueGraph.CopyBranch(source, node, g)); }
        private void MoveSelection(int direction)
        { var link = SelectedLink; var node = SelectedNode; if (link != null) Edit("Move link", g => DialogueGraph.MoveLink(g, link, link.Index + direction)); else if (node != null) Edit("Move node", g => { DialogueGraph.MoveNode(g, node, node.Index + direction); selection = DialogueGraph.Node(g, node.IsEntry, node.Index + direction); }); }
        private void Undo() { if (pending) { pending = false; LoadSelection(); } else { Document.Undo(); RefreshDocument(); } }
        private void Find()
        { CommitPending(); string query = RequestText("Find dialogue text, speaker, script or comment", ""); if (String.IsNullOrEmpty(query)) return; lvwFindResults.Items.Clear(); var nodes = DialogueGraph.Nodes(Document.Model); foreach (var match in GffSearch.Find(Document.Model, query, false)) { var node = nodes.FirstOrDefault(n => n.Structure == match.Structure); if (node != null) lvwFindResults.Items.Add(new ListViewItem(new[] { node.Index.ToString(), node.IsEntry ? "Entry" : "Reply", match.Label, OneLine(match.Value) }) { Tag = node }); } tabDiagnostics.SelectedTab = tpgFindResults; stlStatus.Text = lvwFindResults.Items.Count + " matches."; }
        private void ValidateDialogue()
        { CommitPending(); lvwValidation.Items.Clear(); foreach (string error in DialogueGraph.Validate(Document.Model)) lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "GRAPH", "", error })); if (lvwValidation.Items.Count == 0) lvwValidation.Items.Add(new ListViewItem(new[] { "Passed", "GRAPH", "", "All dialogue links target valid entries/replies. Unused nodes are preserved." })); lvwValidation.Items.Add(new ListViewItem(new[] { "Info", "SCOPE", "", "Script execution, condition outcomes and in-game camera/animation behaviour are not tested by this check." })); tabDiagnostics.SelectedTab = tpgValidation; }
        private void BrowseResRef(TextBox box, OpenFileDialog dialog) { Run(() => { if (dialog.ShowDialog(this) == DialogResult.OK) { string name = Path.GetFileNameWithoutExtension(dialog.FileName); clsDialogTlkEditor.ValidateSoundResRef(name); box.Text = name; rtbOutput.AppendText("Selected " + dialog.FileName + ". Include this resource in the mod separately.\r\n"); } }); }
        private void UpdateState()
        {
            if (Document == null || IsDisposed) return; bool node = SelectedNode != null, link = SelectedLink != null, writable = Writable, k2 = Document.Model.GameVersionIndex == 1;
            Text = "Odyssey Desktop - Dialogue Editor - " + Document.ResourceName + (Document.HasChanges || pending ? " *" : "") + (Document.IsReadOnly ? " [read-only]" : "");
            tsbSave.Enabled = session != null && writable; tsbSaveAs.Enabled = session != null; tsbUndo.Enabled = writable && (pending || Document.CanUndo); tsbRedo.Enabled = writable && !pending && Document.CanRedo;
            tsbAddEntry.Enabled = mnuNodeAddEntry.Enabled = writable && (!node || !SelectedNode.IsEntry); tsbAddReply.Enabled = mnuNodeAddReply.Enabled = writable && node && SelectedNode.IsEntry;
            tsbAddLink.Enabled = mnuNodeAddLink.Enabled = writable; tsbDeleteNode.Enabled = mnuNodeDelete.Enabled = writable && (node || link); mnuNodeDuplicate.Enabled = mnuNodeCut.Enabled = writable && node; mnuNodeCopy.Enabled = node; mnuNodePaste.Enabled = writable && copiedBranch != null; mnuNodePasteAsLink.Enabled = writable && copiedBranch != null && copiedDocument == documentId;
            tsbMoveUp.Enabled = mnuNodeMoveUp.Enabled = writable && (node || link); tsbMoveDown.Enabled = mnuNodeMoveDown.Enabled = writable && (node || link); mnuNodeGoToTarget.Enabled = btnGoToLinkTarget.Enabled = link;
            rtbDialogueText.ReadOnly = rtbComments.ReadOnly = !writable || !node; txtStringRef.ReadOnly = !writable || !node; btnLocalisedStrings.Enabled = writable && node; btnApplyText.Enabled = writable && pending; btnRevertText.Enabled = pending; btnResolveTLK.Enabled = node; cboConversationType.Enabled = writable;
            foreach (var binding in scalarBindings) binding.Key.Enabled = writable && (binding.Value.Scope == 2 || binding.Value.Scope == 1 && link || binding.Value.Scope == 0 && node);
            grpScript2.Enabled = grpCondition2.Enabled = prgScript1Parameters.Enabled = prgCondition1Parameters.Enabled = k2; chkNegateCondition1.Enabled = writable && link && k2; cboConditionOperator.Enabled = writable && link && k2;
            chkIsChildLink.Enabled = writable && link && SelectedLink.Owner != 0;
            tsbAddAnimation.Enabled = writable && node; tsbEditAnimation.Enabled = tsbRemoveAnimation.Enabled = tsbAnimationMoveUp.Enabled = tsbAnimationMoveDown.Enabled = writable && node && lvwAnimations.SelectedIndices.Count > 0;
            btnBrowseScript1.Enabled = btnBrowseVoiceOver.Enabled = btnBrowseSound.Enabled = writable && node; btnBrowseScript2.Enabled = writable && node && k2; btnBrowseCondition1.Enabled = writable && link; btnBrowseCondition2.Enabled = writable && link && k2;
            stlEntryCount.Text = "Entries: " + DialogueGraph.List(Document.Model, 0, "EntryList").structIndices.Count; stlReplyCount.Text = "Replies: " + DialogueGraph.List(Document.Model, 0, "ReplyList").structIndices.Count; stlStartingCount.Text = "Starts: " + DialogueGraph.Links(Document.Model, null).Count; stlLinkCount.Text = "Links: " + DialogueGraph.Nodes(Document.Model).Sum(n => DialogueGraph.Links(Document.Model, n).Count); stlModified.Text = Document.IsReadOnly ? "Read-only" : pending ? "Unapplied changes" : Document.HasChanges ? "Modified" : "Saved";
            var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        public bool CanExecute(DocumentCommand command)
        { switch (command) { case DocumentCommand.Save: return session != null && Writable; case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Writable && (pending || Document.CanUndo); case DocumentCommand.Redo: return Writable && !pending && Document.CanRedo; case DocumentCommand.Copy: return SelectedNode != null; case DocumentCommand.Paste: return Writable && copiedBranch != null; default: return Writable && SelectedNode != null; } }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: Undo(); break; case DocumentCommand.Redo: Document.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: CopyBranch(); break; case DocumentCommand.Cut: CopyBranch(); DeleteSelection(); break; case DocumentCommand.Paste: PasteBranch(); break; case DocumentCommand.Delete: DeleteSelection(); break; } UpdateState(); return true; }
    }
}
