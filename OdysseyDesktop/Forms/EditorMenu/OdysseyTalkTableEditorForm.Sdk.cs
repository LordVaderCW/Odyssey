// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyTalkTableEditorForm : IContainerDocument
    {
        private DesktopSession session;
        private bool rendering, pending, changed;
        private int selected = -1;
        private IList<DialogTlkStrDataElement> entries = new List<DialogTlkStrDataElement>();
        private readonly List<int> visible = new List<int>();
        private readonly HashSet<int> modified = new HashSet<int>();
        private readonly Dictionary<int, string> invalid = new Dictionary<int, string>();
        private static readonly int[] LanguageIds = { 0, 1, 2, 3, 4, 5, 128, 129, 130, 131 };
        private static readonly string[] LanguageNames = { "English", "French", "German", "Italian", "Spanish", "Polish", "Korean", "Traditional Chinese", "Simplified Chinese", "Japanese" };
        private readonly Timer filterTimer = new Timer { Interval = 250 };
        public TalkTableDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<ResourceOpenRequest, bool> OpenResource { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private bool HasEntry { get { return selected >= 0 && selected < entries.Count; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            stpEditorProgress.Visible = false;
            tpgAudio.Layout += delegate { grpAudioResource.Width = grpAudioPreview.Width = Math.Max(300, tpgAudio.ClientSize.Width - 16); };
            tpgFlags.Layout += delegate { grpEntryFlags.Width = grpEntryStorage.Width = Math.Max(300, tpgFlags.ClientSize.Width - 16); };
            foreach (var label in new[] { stlEntryCount, stlFilteredCount, stlModifiedCount, stlLanguage, stlModified }) { label.BorderSides = ToolStripStatusLabelBorderSides.Left; label.Padding = new Padding(4, 0, 4, 0); }
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Unsaved talk table changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            txtResourceName.ReadOnly = true; cboLanguage.Items.Clear(); cboLanguage.Items.AddRange(LanguageNames); cboTargetGame.SelectedIndex = 0;
            cboLanguage.SelectedIndexChanged += delegate { if (!rendering && Document != null && cboLanguage.SelectedIndex >= 0) Run(() => { int language = cboLanguage.SelectedIndex < LanguageIds.Length ? LanguageIds[cboLanguage.SelectedIndex] : Document.Editor.LanguageID; try { CommitPending(); Document.SetLanguage(language); Record("Language", "", language.ToString()); RefreshDocument(); } finally { rendering = true; int index = Array.IndexOf(LanguageIds, Document.Editor.LanguageID); cboLanguage.SelectedIndex = index < 0 ? LanguageIds.Length : index; rendering = false; } }); };
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { int game = cboTargetGame.SelectedIndex - 1; try { CommitPending(); Document.SelectGame(game); RefreshDocument(); StartSoundIndex(); } finally { rendering = true; cboTargetGame.SelectedIndex = Document.GameIndex + 1; rendering = false; } }); };
            cboEntryFilter.SelectedIndex = 0; lvwEntries.VirtualMode = true; lvwEntries.MultiSelect = true;
            lvwEntries.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) { e.Item = EntryItem(e.ItemIndex); };
            lvwEntries.SelectedIndexChanged += delegate { if (rendering || lvwEntries.SelectedIndices.Count == 0) return; int row = lvwEntries.SelectedIndices[0]; if (row >= visible.Count) return; int target = visible[row]; BeginInvoke(new Action(() => { if (!IsDisposed && target < entries.Count) Run(() => SelectEntry(target)); })); };
            lvwEntries.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) { var hit = lvwEntries.HitTest(e.Location); if (hit.Item != null && !hit.Item.Selected) { lvwEntries.SelectedIndices.Clear(); hit.Item.Selected = true; } } };
            txtFilter.TextChanged += delegate { if (!rendering) { filterTimer.Stop(); filterTimer.Start(); } };
            filterTimer.Tick += delegate { filterTimer.Stop(); Run(ApplyFilter); };
            cboEntryFilter.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(ApplyFilter); };
            btnClearFilter.Click += delegate { Run(() => { CommitPending(); rendering = true; txtFilter.Clear(); cboEntryFilter.SelectedIndex = 0; rendering = false; ApplyFilter(); }); };
            btnGoToStringRef.Click += delegate { Run(() => GoTo(txtGoToStringRef.Text)); };
            txtGoToStringRef.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Run(() => GoTo(txtGoToStringRef.Text)); } };
            btnFirstEntry.Click += delegate { Run(() => { if (entries.Count > 0) SelectEntry(0, true); }); };
            btnLastEntry.Click += delegate { Run(() => { if (entries.Count > 0) SelectEntry(entries.Count - 1, true); }); };
            btnPreviousEntry.Click += delegate { Run(() => Navigate(-1)); }; btnNextEntry.Click += delegate { Run(() => Navigate(1)); };
            foreach (var box in new TextBoxBase[] { rtbEntryText, txtSoundResRef, txtSoundLength, txtVolumeVariance, txtPitchVariance, txtRawFlags }) box.TextChanged += DraftChanged;
            txtRawFlags.TextChanged += delegate { if (!rendering) { int flags; if (TryFlags(txtRawFlags.Text, out flags)) SetFlagChecks(flags); } };
            chkTextPresent.CheckedChanged += FlagsChanged; chkSoundPresent.CheckedChanged += FlagsChanged; chkSoundLengthPresent.CheckedChanged += FlagsChanged;
            btnApplyText.Click += delegate { Run(CommitPending); }; btnRevertText.Click += delegate { pending = false; LoadEntry(); UpdateState(); };
            Wire(() => { if (PrepareChange()) SetDocument(TalkTableDocument.Create("new-dialog.tlk", session == null ? -1 : session.GameIndex, 0)); }, tsbNew);
            Wire(() => { if (ofdTalkTable.ShowDialog(this) == DialogResult.OK) LoadFile(ofdTalkTable.FileName, false); }, tsbOpen);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs);
            Wire(Undo, tsbUndo); Wire(() => { CommitPending(); Document.Redo(); Record("Redo", "", ""); RefreshDocument(); }, tsbRedo);
            Wire(() => Edit("Append entry", editor => selected = editor.AddEmptyEntry()), tsbAddEntry, mnuEntryAdd);
            Wire(() => { RequireEntry(); Edit("Duplicate entry", editor => selected = editor.DuplicateEntry(selected)); }, tsbDuplicateEntry, mnuEntryDuplicate);
            Wire(() => { RequireEntry(); Edit("Clear entry (StringRef retained)", editor => editor.ClearEntry(selected)); }, tsbClearEntry, mnuEntryClear);
            Wire(Find, tsbFind); Wire(Replace, tsbReplace); Wire(() => { string input = RequestText("Go to StringRef (zero-based)", selected.ToString()); if (input != null) GoTo(input); }, tsbGoToStringRef);
            Wire(Import, tsbImport); Wire(() => Export(false), tsbExport); Wire(ValidateTable, tsbValidate);
            Wire(() => Copy(selected.ToString(CultureInfo.InvariantCulture)), mnuEntryCopyStringRef);
            Wire(() => { RequireEntry(); Copy(entries[selected].Text); }, mnuEntryCopyText);
            Wire(() => { RequireEntry(); Copy(entries[selected].SoundResRef); }, mnuEntryCopySoundResRef);
            Wire(() => { RequireEntry(); Copy(TalkTableInterchange.ToXml(TalkTableInterchange.Capture(Document.Editor, new[] { selected }))); }, mnuEntryCopyDetails);
            Wire(() => { RequireEntry(); if (Writable && Clipboard.ContainsText()) rtbEntryText.Text = Clipboard.GetText(); }, mnuEntryPasteText);
            Wire(() => { RequireEntry(); var saved = Document.GetSavedEntry(selected); if (saved == null) throw new InvalidOperationException("This entry was appended after the last save. Undo its addition or clear it; deleting it would renumber later StringRefs."); pending = false; Edit("Revert to saved entry", editor => editor.SetEntry(selected, saved)); }, mnuEntryRevert);
            Wire(() => Export(true), mnuEntryExport); Wire(() => tabInspector.SelectedTab = tpgProperties, mnuEntryProperties);
            lvwSearchResults.DoubleClick += delegate { Run(() => { if (lvwSearchResults.SelectedItems.Count == 0) return; object target = lvwSearchResults.SelectedItems[0].Tag; if (target is int) SelectEntry((int)target, true); else if (target is ResourceOpenRequest && OpenResource != null) OpenResource((ResourceOpenRequest)target); }); };
            lvwValidation.DoubleClick += delegate { Run(() => { if (lvwValidation.SelectedItems.Count > 0 && lvwValidation.SelectedItems[0].Tag is int) SelectEntry((int)lvwValidation.SelectedItems[0].Tag, true); }); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { filterTimer.Dispose(); DisposeAudio(); if (Document != null) Document.Dispose(); CommandsChanged = null; };
            InitializeAudio(); SetDocument(TalkTableDocument.Create("new-dialog.tlk", -1, 0));
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); erpEditor.SetError(grpEntryText, error.Message); }
        private void RequireSession() { if (session == null) throw new InvalidOperationException("Open this editor from the Odyssey desktop SDK session."); }
        private void RequireEntry() { if (!HasEntry) throw new InvalidOperationException("Select a StringRef first."); }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); Document.SelectGame(session.GameIndex); RefreshDocument(); StartSoundIndex(); }
        private void SetDocument(TalkTableDocument value)
        {
            if (Document != null) Document.Dispose(); Document = value; pending = false; selected = Document.Editor.EntryCount > 0 ? 0 : -1;
            rendering = true; txtFilter.Clear(); cboEntryFilter.SelectedIndex = 0; rendering = false;
            lvwValidation.Items.Clear(); lvwSearchResults.Items.Clear(); lvwChangeHistory.Items.Clear(); RefreshDocument(); StartSoundIndex();
        }
        private bool PrepareChange() { if (Document == null || (!Document.HasChanges && !pending)) return true; var result = ConfirmUnsavedChanges(); return result == DialogResult.No || (result == DialogResult.Yes && Save(false)); }
        public bool LoadFile(string path, bool readOnly) { return LoadFile(path, readOnly, session == null ? -1 : session.GameIndex); }
        public bool LoadFile(string path, bool readOnly, int gameIndex)
        {
            RequireSession(); try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; }
            return AcceptDocument(TalkTableDocument.LoadFile(path, gameIndex, readOnly));
        }
        public bool LoadResource(byte[] bytes, string name, int gameIndex, bool readOnly) { return AcceptDocument(TalkTableDocument.Load(bytes, name, gameIndex, readOnly)); }
        private bool AcceptDocument(TalkTableDocument next) { try { if (!PrepareChange()) { next.Dispose(); return false; } } catch { next.Dispose(); throw; } SetDocument(next); return true; }
        private bool Save(bool saveAs)
        {
            RequireSession(); CommitPending(); if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForTalkTable(Document, RefreshDocument)); if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath)) return RequestSaveAs(SaveDocumentRequest.ForTalkTable(Document, () => { RefreshDocument(); StartSoundIndex(); }));
            SaveTo(Document.SourcePath, true); return true;
        }
        public void SaveTo(string path, bool overwrite) { RequireSession(); CommitPending(); session.EnsureWritableOutput(path); Document.Save(path, overwrite, false); RefreshDocument(); stlStatus.Text = "Saved " + Path.GetFileName(path); stlStatus.ToolTipText = path; StartSoundIndex(); }
        private void Edit(string description, Action<clsDialogTlkEditor> edit)
        { CommitPending(); Document.Apply(edit); Record(description, "", ""); RefreshDocument(); if (HasEntry) SelectEntry(selected, true); }
        private void Record(string description, string before, string after)
        { lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), selected < 0 ? "" : selected.ToString(), description, before, after })); while (lvwChangeHistory.Items.Count > 1000) lvwChangeHistory.Items.RemoveAt(0); }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; entries = Document.Editor.GetEntries(); changed = Document.HasChanges; modified.Clear(); invalid.Clear();
            for (int i = 0; i < entries.Count; i++) { if (Document.IsEntryModified(i)) modified.Add(i); string error = ValidateEntry(entries[i]); if (error != null) invalid.Add(i, error); }
            selected = entries.Count == 0 ? -1 : Math.Max(0, Math.Min(selected, entries.Count - 1)); pending = false; rendering = true;
            try
            {
                txtResourceName.Text = Document.ResourceName; cboTargetGame.SelectedIndex = Document.GameIndex + 1;
                while (cboLanguage.Items.Count > LanguageIds.Length) cboLanguage.Items.RemoveAt(cboLanguage.Items.Count - 1);
                int language = Array.IndexOf(LanguageIds, Document.Editor.LanguageID); if (language < 0) { cboLanguage.Items.Add("Unknown language " + Document.Editor.LanguageID + " (Windows-1252)"); language = LanguageIds.Length; } cboLanguage.SelectedIndex = language;
                prgTableProperties.SelectedObject = new { Source = Document.SourcePath, Entries = entries.Count, LanguageId = Document.Editor.LanguageID, Encoding = Document.Editor.TextEncoding.WebName, ReadOnly = Document.IsReadOnly, Modified = changed };
            }
            finally { rendering = false; }
            lvwValidation.Items.Clear(); lvwSearchResults.Items.Clear(); ApplyFilterCore(); LoadEntry(); UpdateState();
        }
        private string ValidateEntry(DialogTlkStrDataElement value)
        {
            try { if ((value.Flags & 1) != 0) Document.Editor.TextEncoding.GetByteCount(value.Text ?? ""); if ((value.Flags & 2) != 0) clsDialogTlkEditor.ValidateSoundResRef(value.SoundResRef); if ((value.Flags & 4) != 0) clsDialogTlkEditor.ValidateSoundLength(value.SoundLength); return null; }
            catch (Exception error) { return error.Message; }
        }
        private ListViewItem EntryItem(int row)
        {
            // Native selection notifications may request an old row while a shorter undo snapshot replaces the list.
            if (row < 0 || row >= visible.Count || visible[row] >= entries.Count) return new ListViewItem(""); int index = visible[row]; var entry = entries[index];
            return new ListViewItem(new[] { index.ToString(), OneLine(entry.Text), entry.SoundResRef, "0x" + entry.Flags.ToString("X8"), entry.SoundLength.ToString("R", CultureInfo.InvariantCulture), invalid.ContainsKey(index) ? "Invalid" : index >= Document.OriginalEntryCount ? "New" : modified.Contains(index) ? "Modified" : "Saved" });
        }
        private static string OneLine(string text) { text = (text ?? "").Replace("\r", "").Replace("\n", " / "); return text.Length > 300 ? text.Substring(0, 300) + "..." : text; }
        private void ApplyFilter() { CommitPending(); ApplyFilterCore(); }
        private void ApplyFilterCore()
        {
            string filter = txtFilter.Text; int kind = cboEntryFilter.SelectedIndex;
            rendering = true; lvwEntries.BeginUpdate();
            try
            {
                lvwEntries.SelectedIndices.Clear(); lvwEntries.VirtualListSize = 0; visible.Clear();
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i]; bool match = kind <= 0 || (kind == 1 && !String.IsNullOrEmpty(e.Text)) || (kind == 2 && !String.IsNullOrEmpty(e.SoundResRef)) || (kind == 3 && String.IsNullOrEmpty(e.Text) && String.IsNullOrEmpty(e.SoundResRef)) || (kind == 4 && modified.Contains(i)) || (kind == 5 && i >= Document.OriginalEntryCount) || (kind == 6 && invalid.ContainsKey(i)) || (kind == 7 && soundIndex != null && !String.IsNullOrEmpty(e.SoundResRef) && !soundIndex.Contains(e.SoundResRef));
                    if (match && (filter.Length == 0 || i.ToString().IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || (e.Text ?? "").IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 || (e.SoundResRef ?? "").IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)) visible.Add(i);
                }
                lvwEntries.VirtualListSize = visible.Count; int row = visible.IndexOf(selected); if (row >= 0) lvwEntries.Items[row].Selected = true;
            }
            finally { lvwEntries.EndUpdate(); rendering = false; }
            if (kind == 7) stlStatus.Text = soundIndex == null ? "Audio locations are still being indexed." : "Missing from indexed audio locations" + (soundIndex.Problems.Count == 0 ? "." : "; some locations could not be checked.");
            UpdateState();
        }
        private void SelectEntry(int target, bool reveal = false)
        {
            Document.Editor.ValidateStringReference(target); if (target == selected && !reveal) return; CommitPending(); selected = target;
            if (reveal && !visible.Contains(target)) { rendering = true; txtFilter.Clear(); cboEntryFilter.SelectedIndex = 0; rendering = false; ApplyFilterCore(); }
            rendering = true; try { lvwEntries.SelectedIndices.Clear(); int row = visible.IndexOf(target); if (row >= 0) { lvwEntries.Items[row].Selected = true; lvwEntries.EnsureVisible(row); } } finally { rendering = false; }
            LoadEntry(); UpdateState();
        }
        private void Navigate(int direction) { if (visible.Count == 0) return; int row = visible.IndexOf(selected); SelectEntry(visible[Math.Max(0, Math.Min(visible.Count - 1, row + direction))]); }
        private void GoTo(string text) { int target; if (!Int32.TryParse(text, out target) || target < 0 || target >= entries.Count) throw new ArgumentException("Enter a StringRef from 0 to " + (entries.Count - 1) + "."); SelectEntry(target, true); }
        private void LoadEntry()
        {
            StopAudio(); rendering = true;
            try
            {
                var entry = HasEntry ? entries[selected] : new DialogTlkStrDataElement(); txtStringRef.Text = HasEntry ? selected.ToString() : "";
                rtbEntryText.Text = entry.Text ?? ""; txtSoundResRef.Text = entry.SoundResRef ?? ""; txtSoundLength.Text = entry.SoundLength.ToString("R", CultureInfo.InvariantCulture);
                txtVolumeVariance.Text = entry.VolumeVariance.ToString(CultureInfo.InvariantCulture); txtPitchVariance.Text = entry.PitchVariance.ToString(CultureInfo.InvariantCulture);
                txtRawFlags.Text = "0x" + entry.Flags.ToString("X8"); SetFlagChecks(entry.Flags);
                int[] storage = HasEntry ? Document.GetStorage(selected) : new int[3]; txtTextOffset.Text = storage[0].ToString(); txtTextSize.Text = storage[1].ToString(); txtAbsoluteOffset.Text = storage[2].ToString();
                prgEntryProperties.SelectedObject = HasEntry ? new { StringRef = selected, Text = entry.Text, SoundResRef = entry.SoundResRef, Flags = "0x" + entry.Flags.ToString("X8"), SoundLength = entry.SoundLength, VolumeVariance = entry.VolumeVariance, PitchVariance = entry.PitchVariance, Modified = modified.Contains(selected) } : null;
                lblEntryStatus.Text = HasEntry ? "StringRef " + selected + (Document.IsReadOnly ? " (read-only)" : modified.Contains(selected) ? " — modified" : " — saved") : "No entry selected";
                erpEditor.SetError(grpEntryText, ""); pending = false;
            }
            finally { rendering = false; }
            UpdateCounts();
        }
        private void DraftChanged(object sender, EventArgs e)
        {
            if (rendering || !HasEntry || !Writable) return; pending = true;
            // Text and sound edits mark their payload present without discarding unknown flag bits.
            if (sender == rtbEntryText || sender == txtSoundResRef || sender == txtSoundLength)
            { int flags; if (TryFlags(txtRawFlags.Text, out flags)) { if (sender == rtbEntryText) flags = rtbEntryText.TextLength > 0 ? flags | 1 : flags & ~1; if (sender == txtSoundResRef) flags = txtSoundResRef.TextLength > 0 ? flags | 2 : flags & ~2; if (sender == txtSoundLength) flags |= 4; rendering = true; txtRawFlags.Text = "0x" + flags.ToString("X8"); SetFlagChecks(flags); rendering = false; } }
            UpdateCounts(); UpdateState();
        }
        private static bool TryFlags(string text, out int flags) { return text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? Int32.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out flags) : Int32.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out flags); }
        private void SetFlagChecks(int flags) { bool previous = rendering; rendering = true; chkTextPresent.Checked = (flags & 1) != 0; chkSoundPresent.Checked = (flags & 2) != 0; chkSoundLengthPresent.Checked = (flags & 4) != 0; rendering = previous; }
        private void FlagsChanged(object sender, EventArgs e)
        { if (rendering || !HasEntry || !Writable) return; Run(() => { int flags; if (!TryFlags(txtRawFlags.Text, out flags)) throw new ArgumentException("Raw Flags must be a 32-bit integer or 0x followed by up to eight hexadecimal digits."); txtRawFlags.Text = "0x" + ((flags & ~7) | (chkTextPresent.Checked ? 1 : 0) | (chkSoundPresent.Checked ? 2 : 0) | (chkSoundLengthPresent.Checked ? 4 : 0)).ToString("X8"); }); }
        private void UpdateCounts()
        {
            lblCharacterCount.Text = "Characters: " + rtbEntryText.TextLength; lblLineCount.Text = "Lines: " + (rtbEntryText.TextLength == 0 ? 0 : rtbEntryText.Lines.Length);
            try { lblByteCount.Text = "Encoded bytes: " + Document.Editor.TextEncoding.GetByteCount(rtbEntryText.Text); } catch (EncoderFallbackException) { lblByteCount.Text = "Cannot encode in this language"; }
        }
        public void CommitPending()
        {
            if (!pending || !HasEntry) return; var old = entries[selected]; int flags;
            if (!TryFlags(txtRawFlags.Text, out flags)) throw new ArgumentException("Raw Flags must be a 32-bit integer or a 0x hexadecimal value.");
            var value = new DialogTlkStrDataElement { Flags = flags, Text = rtbEntryText.Text == (old.Text ?? "").Replace("\r\n", "\n").Replace("\r", "\n") ? old.Text : rtbEntryText.Text, SoundResRef = txtSoundResRef.Text.Trim(), VolumeVariance = Int32.Parse(txtVolumeVariance.Text, CultureInfo.InvariantCulture), PitchVariance = Int32.Parse(txtPitchVariance.Text, CultureInfo.InvariantCulture), SoundLength = txtSoundLength.Text == old.SoundLength.ToString("R", CultureInfo.InvariantCulture) ? old.SoundLength : Single.Parse(txtSoundLength.Text, CultureInfo.InvariantCulture) };
            if ((flags & 1) == 0 && !String.IsNullOrEmpty(value.Text)) throw new InvalidOperationException("Enable Text Present to keep this text, or clear the text before disabling the flag.");
            if ((flags & 2) == 0 && !String.IsNullOrEmpty(value.SoundResRef)) throw new InvalidOperationException("Enable Sound Present to keep this sound reference, or clear it first.");
            if ((flags & 4) == 0 && value.SoundLength != 0) throw new InvalidOperationException("Enable Sound Length Present to keep the duration, or set it to zero first.");
            Document.Apply(editor => editor.SetEntry(selected, value)); Record("Entry", OneLine(old.Text), OneLine(value.Text)); pending = false; RefreshDocument();
        }
        private void Undo() { if (pending) { pending = false; LoadEntry(); } else { Document.Undo(); Record("Undo", "", ""); RefreshDocument(); } }
        private void Find()
        {
            CommitPending(); string query = RequestText("Find text or sound reference (case-insensitive)", txtFilter.Text); if (String.IsNullOrEmpty(query)) return;
            lvwSearchResults.Items.Clear(); for (int i = 0; i < entries.Count; i++) { var entry = entries[i]; if ((entry.Text ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) lvwSearchResults.Items.Add(new ListViewItem(new[] { i.ToString(), "Text", OneLine(entry.Text) }) { Tag = i }); if ((entry.SoundResRef ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) lvwSearchResults.Items.Add(new ListViewItem(new[] { i.ToString(), "Sound", entry.SoundResRef }) { Tag = i }); }
            tabDiagnostics.SelectedTab = tpgSearchResults; stlStatus.Text = lvwSearchResults.Items.Count + " matches.";
        }
        private void Replace()
        { string query = RequestText("Replace text in all entries (case-sensitive)", ""); if (String.IsNullOrEmpty(query)) return; string replacement = RequestText("Replacement text", ""); if (replacement == null) return; int count = 0; Edit("Replace text", editor => { for (int i = 0; i < editor.EntryCount; i++) { var entry = editor.GetEntry(i); if ((entry.Text ?? "").Contains(query)) { entry.Text = entry.Text.Replace(query, replacement); editor.SetEntry(i, entry); count++; } } }); stlStatus.Text = "Replaced text in " + count + " entries."; }
        private void ValidateTable()
        {
            CommitPending(); lvwValidation.Items.Clear(); foreach (var problem in invalid) lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "ENTRY", problem.Key.ToString(), problem.Value }) { Tag = problem.Key });
            if (soundIndex != null) for (int i = 0; i < entries.Count; i++) if (!String.IsNullOrEmpty(entries[i].SoundResRef) && !soundIndex.Contains(entries[i].SoundResRef)) lvwValidation.Items.Add(new ListViewItem(new[] { "Warning", "AUDIO", i.ToString(), "Audio was not found in the indexed folders and KEY archives. Check the mod's audio installation." }) { Tag = i });
            lvwValidation.Items.Add(new ListViewItem(new[] { "Info", "SCOPE", "", "Checked entry values and language encoding. " + (soundIndex == null ? "Audio locations have not finished indexing. " : soundIndex.Problems.Count > 0 ? "Some audio locations could not be indexed. " : "") + "In-game playback and script/2DA StringRefs are not validated." }));
            tabDiagnostics.SelectedTab = tpgValidation; stlStatus.Text = invalid.Count + " invalid entries.";
        }
        private void Import()
        {
            if (ofdImport.ShowDialog(this) != DialogResult.OK) return; var mode = MessageBox.Show(this, "Update entries by their StringRef?\nYes: update existing references and append contiguous new references.\nNo: append every imported entry with new StringRefs.\nCancel: do not import.", "Import talk table entries", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question); if (mode == DialogResult.Cancel) return;
            ImportFile(ofdImport.FileName, mode == DialogResult.No);
        }
        public void ImportFile(string path, bool append)
        {
            CommitPending(); string extension = Path.GetExtension(path).ToLowerInvariant(); TalkTableData data;
            if (extension == ".tlk") { using (var source = new clsDialogTlkEditor(File.ReadAllBytes(path))) data = TalkTableInterchange.Capture(source, null); }
            else if (extension == ".xml") data = TalkTableInterchange.FromXml(File.ReadAllText(path), Document.Editor.LanguageID);
            else if (extension == ".csv") data = TalkTableInterchange.FromCsv(File.ReadAllText(path), Document.Editor.LanguageID);
            else if (extension == ".txt") { if (!append) throw new InvalidOperationException("Plain text has no StringRefs. Choose append mode (one UTF-8 line per entry), or use XML/CSV to update references."); data = new TalkTableData { LanguageId = Document.Editor.LanguageID, Entries = File.ReadAllLines(path, Encoding.UTF8).Select((line, index) => new TalkTableRecord { Index = index, Flags = line.Length == 0 ? 0 : 1, Text = line }).ToList() }; }
            else throw new NotSupportedException("Import a TLK, XML, CSV or UTF-8 TXT file.");
            var refs = TalkTableInterchange.Import(Document, data, append); Record("Import " + Path.GetFileName(path), "", refs.Count + " entries"); RefreshDocument();
            rtbOutput.AppendText("Imported " + refs.Count + " entries" + (append && refs.Count > 0 ? "; appended StringRefs " + refs.First() + "–" + refs.Last() : " by StringRef") + ". Language remains " + Document.Editor.LanguageID + ".\r\n");
        }
        private void Export(bool selectedOnly)
        { CommitPending(); int[] refs = selectedOnly ? lvwEntries.SelectedIndices.Cast<int>().Select(row => visible[row]).ToArray() : null; if (selectedOnly && refs.Length == 0) throw new InvalidOperationException("Select entries to export."); if (sfdExport.ShowDialog(this) == DialogResult.OK) ExportTo(sfdExport.FileName, refs, true); }
        public void ExportTo(string path, IEnumerable<int> refs, bool overwrite)
        {
            RequireSession(); CommitPending(); session.EnsureWritableOutput(path); var data = TalkTableInterchange.Capture(Document.Editor, refs); string extension = Path.GetExtension(path).ToLowerInvariant(), output;
            if (extension == ".xml") output = TalkTableInterchange.ToXml(data); else if (extension == ".csv") output = TalkTableInterchange.ToCsv(data);
            else if (extension == ".txt") output = "Talk table text report — use XML or CSV for lossless re-import.\r\n" + String.Join("\r\n\r\n", data.Entries.Select(e => "StringRef " + e.Index + " [" + e.SoundRef + "]\r\n" + e.Text));
            else throw new NotSupportedException("Export to XML, CSV or a TXT report.");
            ResourceFileWriter.Write(path, new UTF8Encoding(false).GetBytes(output), overwrite, false); stlStatus.Text = "Exported " + data.Entries.Count + " entries.";
        }
        private static void Copy(string text) { if (!String.IsNullOrEmpty(text)) Clipboard.SetText(text); }
        private void UpdateState()
        {
            if (Document == null || IsDisposed) return; bool entry = HasEntry;
            Text = "Odyssey Desktop - Talk Table Editor - " + Document.ResourceName + (pending || changed ? " *" : "") + (Document.IsReadOnly ? " [read-only]" : "");
            tsbSave.Enabled = session != null && !Document.IsReadOnly; tsbSaveAs.Enabled = session != null; tsbUndo.Enabled = Writable && (pending || Document.CanUndo); tsbRedo.Enabled = Writable && !pending && Document.CanRedo;
            tsbAddEntry.Enabled = mnuEntryAdd.Enabled = tsbImport.Enabled = tsbReplace.Enabled = cboLanguage.Enabled = Writable;
            tsbClearEntry.Enabled = mnuEntryClear.Enabled = tsbDuplicateEntry.Enabled = mnuEntryDuplicate.Enabled = mnuEntryPasteText.Enabled = mnuEntryRevert.Enabled = Writable && entry;
            btnApplyText.Enabled = Writable && pending; btnRevertText.Enabled = pending; rtbEntryText.ReadOnly = !Writable || !entry;
            foreach (Control control in new Control[] { txtSoundResRef, txtSoundLength, txtVolumeVariance, txtPitchVariance, txtRawFlags, chkTextPresent, chkSoundPresent, chkSoundLengthPresent, btnBrowseSound, btnCalculateDuration }) control.Enabled = Writable && entry;
            foreach (var item in new ToolStripItem[] { mnuEntryCopyStringRef, mnuEntryCopyText, mnuEntryCopySoundResRef, mnuEntryCopyDetails, mnuEntryExport, mnuEntryProperties, mnuEntryPlayAudio, mnuEntryFindReferences }) item.Enabled = entry;
            btnPreviousEntry.Enabled = btnNextEntry.Enabled = entry; stlEntryCount.Text = "Entries: " + entries.Count; stlFilteredCount.Text = "Visible: " + visible.Count; stlModifiedCount.Text = "Modified: " + modified.Count; stlLanguage.Text = cboLanguage.Text; stlModified.Text = Document.IsReadOnly ? "Read-only" : pending ? "Unapplied changes" : changed ? "Modified" : "Saved";
            var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        public bool CanExecute(DocumentCommand command)
        { switch (command) { case DocumentCommand.Save: return session != null && Writable; case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Writable && (pending || Document.CanUndo); case DocumentCommand.Redo: return Writable && !pending && Document.CanRedo; case DocumentCommand.Copy: return HasEntry; default: return Writable && HasEntry; } }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: Undo(); break; case DocumentCommand.Redo: Document.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: Copy(rtbEntryText.SelectionLength > 0 ? rtbEntryText.SelectedText : rtbEntryText.Text); break; case DocumentCommand.Cut: rtbEntryText.Cut(); break; case DocumentCommand.Paste: if (Clipboard.ContainsText()) rtbEntryText.SelectedText = Clipboard.GetText(); break; case DocumentCommand.Delete: Edit("Clear entry (StringRef retained)", editor => editor.ClearEntry(selected)); break; } UpdateState(); return true; }
    }
}
