// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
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
    public partial class OdysseyDialogueEditorForm
    {
        private void BindScalar(Control control, string name, GFFField type, string fallback, int scope = 0)
        {
            scalarBindings.Add(control, new ScalarBinding { Name = name, Type = type, Default = fallback, Scope = scope });
            if (control is CheckBox) ((CheckBox)control).CheckedChanged += DraftChanged; else if (control is ComboBox) ((ComboBox)control).SelectedIndexChanged += DraftChanged; else control.TextChanged += DraftChanged;
        }
        private static string ControlValue(Control control)
        { if (control is CheckBox) return ((CheckBox)control).Checked ? "1" : "0"; if (control is ComboBox) return ((ComboBox)control).SelectedIndex.ToString(CultureInfo.InvariantCulture); return control.Text; }
        private static void SetControlValue(Control control, string value)
        { if (control is CheckBox) ((CheckBox)control).Checked = value != "0"; else if (control is ComboBox) { int index; ((ComboBox)control).SelectedIndex = Int32.TryParse(value, out index) && index >= 0 && index < ((ComboBox)control).Items.Count ? index : -1; } else control.Text = value; }
        private void DraftChanged(object sender, EventArgs e)
        { if (rendering || !Writable) return; pending = true; lblCharacterCount.Text = "Characters: " + rtbDialogueText.TextLength; UpdateState(); }
        private void LocalizationChanged(object sender, EventArgs e)
        {
            if (rendering || Document == null) return; int nextLanguage = cboLanguage.SelectedIndex < 0 ? language : Languages[cboLanguage.SelectedIndex], nextGender = Math.Max(0, cboGender.SelectedIndex);
            Run(() => { try { CommitPending(); language = nextLanguage; gender = nextGender; LoadSelection(); } finally { rendering = true; cboLanguage.SelectedIndex = Array.IndexOf(Languages, language); cboGender.SelectedIndex = gender; rendering = false; } });
        }
        private void LoadTalkTable()
        {
            if (talkTable != null) talkTable.Dispose(); talkTable = null;
            if (session == null || Document == null || Document.Model.GameVersionIndex < 0) return;
            string path = session.App.GetGame(Document.Model.GameVersionIndex).DialogTlkPath;
            if (!File.Exists(path)) return;
            try { talkTable = new clsDialogTlk(); talkTable.Open(File.ReadAllBytes(path)); }
            catch (Exception error) { if (talkTable != null) talkTable.Dispose(); talkTable = null; rtbOutput.AppendText("Talk table could not be loaded: " + error.Message + "\r\n"); }
        }
        private void LoadSelection()
        {
            StopAudio(); var node = SelectedNode; var link = SelectedLink; rendering = true; draftBaseline.Clear();
            try
            {
                txtNodeIndex.Text = node == null ? "" : node.Index.ToString(); txtNodeType.Text = node == null ? "Conversation" : node.IsEntry ? "NPC entry" : "Player reply";
                txtLinkIndex.Text = link == null ? "" : link.Index.ToString();
                var text = node == null ? new GFFExoLocString("") : DialogueGraph.Text(Document.Model, node);
                txtStringRef.Text = text.StringRef.ToString(); displayedText = node == null ? "" : DialogueGraph.DisplayText(Document.Model, node, language, gender, talkTable);
                rtbDialogueText.Text = displayedText; draftBaseline[txtStringRef] = txtStringRef.Text;
                displayedComment = node == null ? "" : DialogueGraph.Get(Document.Model, node.Structure, "Comment", ""); rtbComments.Text = displayedComment;
                foreach (var binding in scalarBindings)
                {
                    int structure = binding.Value.Scope == 2 ? 0 : binding.Value.Scope == 1 ? link == null ? -1 : link.Structure : node == null ? -1 : node.Structure;
                    string value = structure < 0 ? binding.Value.Default : DialogueGraph.Get(Document.Model, structure, binding.Value.Name, binding.Value.Default);
                    if (binding.Value.Name == "Delay" && (value == UInt32.MaxValue.ToString() || value == "-1")) value = "Default";
                    SetControlValue(binding.Key, value); draftBaseline[binding.Key] = ControlValue(binding.Key);
                }
                prgNodeProperties.SelectedObject = node == null ? null : PropertyView(node.Structure, null);
                prgConversationProperties.SelectedObject = PropertyView(0, ConversationProperties());
                prgScript1Parameters.SelectedObject = node == null ? null : PropertyView(node.Structure, Parameters("ActionParam", false));
                prgScript2Parameters.SelectedObject = node == null ? null : PropertyView(node.Structure, Parameters("ActionParam", true));
                prgCondition1Parameters.SelectedObject = link == null ? null : PropertyView(link.Structure, Parameters("Param", false));
                prgCondition2Parameters.SelectedObject = link == null ? null : PropertyView(link.Structure, Parameters("Param", true));
                lblCharacterCount.Text = "Characters: " + rtbDialogueText.TextLength;
                lblCameraPreview.Text = "Camera ID: " + txtCameraID.Text + "\r\nAngle: " + txtCameraAngle.Text + "\r\nAnimation: " + txtCameraAnimation.Text + "\r\nVideo effect: " + txtCameraVideoEffect.Text + "\r\n\r\nA scene and its camera resources are required for a 3D camera preview.";
                pending = false; erpEditor.SetError(grpDialogueText, ""); LoadAnimations();
            }
            finally { rendering = false; }
        }
        private static IEnumerable<GffPropertySpec> Parameters(string prefix, bool second)
        { for (int i = 1; i <= 5; i++) yield return new GffPropertySpec(prefix + i + (second ? "b" : ""), GFFField.GFF_int, "0"); yield return new GffPropertySpec(prefix + "Str" + (second ? "B" : "A"), GFFField.GFF_CExoString, ""); }
        private IEnumerable<GffPropertySpec> ConversationProperties()
        {
            var fields = Document.Model.RootStructure.fields.Where(f => f.Type != GFFField.GFF_List && f.Type != GFFField.GFF_Struct).Select(f => new GffPropertySpec(f.label, f.Type, "")).ToDictionary(f => f.Name);
            foreach (string name in new[] { "EndConversation", "EndConverAbort", "CameraModel", "AmbientTrack" }) if (!fields.ContainsKey(name)) fields.Add(name, new GffPropertySpec(name, GFFField.GFF_CResRef, ""));
            foreach (string name in new[] { "Skippable", "ComputerType", "OldHitCheck", "UnequipItems", "UnequipHItem", "AnimatedCut" }) if (!fields.ContainsKey(name)) fields.Add(name, new GffPropertySpec(name, GFFField.GFF_byte, "0"));
            if (Document.Model.GameVersionIndex == 1) foreach (string name in new[] { "AlienRaceOwner", "PostProcOwner", "RecordNoVO", "NextNodeID" }) if (!fields.ContainsKey(name)) fields.Add(name, new GffPropertySpec(name, GFFField.GFF_int, "0"));
            return fields.Values;
        }
        private GffPropertyView PropertyView(int structure, IEnumerable<GffPropertySpec> properties)
        {
            Action<string, GFFField, string> edit = Writable ? (Action<string, GFFField, string>)((name, type, value) => Edit("Set " + name, g => DialogueGraph.Set(g, structure, name, type, value))) : null;
            return properties == null ? GffPropertyView.Scalars(() => Document.Model, structure, edit) : new GffPropertyView(() => Document.Model, structure, properties, edit);
        }
        public void CommitPending()
        {
            if (!pending) return; var node = SelectedNode; var link = SelectedLink; int stringRef = -1;
            if (node != null && (!Int32.TryParse(txtStringRef.Text, out stringRef) || stringRef < -1)) throw new ArgumentException("String Ref must be -1 for inline text or a nonnegative TLK entry.");
            var edits = scalarBindings.Where(pair => draftBaseline.ContainsKey(pair.Key) && draftBaseline[pair.Key] != ControlValue(pair.Key)).Select(pair => new { Binding = pair.Value, Value = ControlValue(pair.Key) }).ToArray();
            string currentText = rtbDialogueText.Text, comment = rtbComments.Text; bool textChanged = currentText != NormalizeNewlines(displayedText), commentChanged = comment != NormalizeNewlines(displayedComment), refChanged = node != null && txtStringRef.Text != draftBaseline[txtStringRef];
            var before = Document.Model;
            Document.Apply(g => {
                foreach (var edit in edits)
                {
                    int structure = edit.Binding.Scope == 2 ? 0 : edit.Binding.Scope == 1 ? link == null ? -1 : link.Structure : node == null ? -1 : node.Structure;
                    if (structure < 0) continue;
                    if (edit.Binding.Name == "Index" && link != null) DialogueGraph.Node(g, link.TargetIsEntry, Int32.Parse(edit.Value, CultureInfo.InvariantCulture));
                    if (edit.Binding.Type == GFFField.GFF_CResRef) clsDialogTlkEditor.ValidateSoundResRef(edit.Value);
                    string value = edit.Value;
                    if (edit.Binding.Name == "Delay" && (String.Equals(value.Trim(), "Default", StringComparison.OrdinalIgnoreCase) || value.Trim() == "-1")) { var field = DialogueGraph.Field(g, structure, "Delay"); value = field != null && field.Type == GFFField.GFF_int ? "-1" : UInt32.MaxValue.ToString(CultureInfo.InvariantCulture); }
                    DialogueGraph.Set(g, structure, edit.Binding.Name, edit.Binding.Type, value);
                }
                if (node != null && textChanged)
                {
                    if (stringRef >= 0) throw new InvalidOperationException("This node uses a TLK reference. Set String Ref to -1 to use edited inline text, or edit that entry in the Talk Table Editor.");
                    DialogueGraph.SetText(g, node, stringRef, language, gender, currentText);
                }
                else if (node != null && refChanged) { var field = DialogueGraph.Field(g, node.Structure, "Text"); if (field == null) g.AddFieldToStructure(g.GetStructureAt(node.Structure), "Text", GFFField.GFF_CExoLocString, new GFFExoLocString("") { StringRef = stringRef }); else ((GFFExoLocString)field.value).StringRef = stringRef; }
                if (node != null && commentChanged) DialogueGraph.Set(g, node.Structure, "Comment", GFFField.GFF_CExoString, comment);
            });
            foreach (var difference in GffSearch.Compare(before, Document.Model)) lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), NodeLabel(), difference.Path, difference.Before ?? "(missing)", difference.After ?? "(missing)" }));
            pending = false; RefreshDocument();
        }
        private static string NormalizeNewlines(string value) { return (value ?? "").Replace("\r\n", "\n").Replace("\r", "\n"); }
        private void ResolveTalkText()
        {
            RequireNode(); int reference; if (!Int32.TryParse(txtStringRef.Text, out reference) || reference < 0) throw new ArgumentException("Enter a nonnegative StringRef to resolve.");
            if (talkTable == null) throw new InvalidOperationException("Configure the target game's talk table first."); if (reference >= talkTable.StringCount) throw new ArgumentOutOfRangeException("reference", "The StringRef is outside the selected talk table.");
            // Preserve an inline draft rather than replacing it silently with resolved text.
            if (rtbDialogueText.Text != NormalizeNewlines(displayedText)) throw new InvalidOperationException("Apply or revert the current text draft before resolving another TLK entry.");
            rendering = true; displayedText = talkTable.GetString(reference); rtbDialogueText.Text = displayedText; rendering = false; lblCharacterCount.Text = "Characters: " + rtbDialogueText.TextLength; stlStatus.Text = "Resolved TLK " + reference + ". The table itself is unchanged.";
        }
        private void EditLocalizations()
        {
            RequireNode(); CommitPending(); var node = SelectedNode; var field = DialogueGraph.Field(Document.Model, node.Structure, "Text");
            var copy = field == null ? new GFFExoLocString("") : (GFFExoLocString)GffValues.CloneField(Document.Model, new clsGFF(Document.Model.GameVersionIndex), field).value;
            var updated = RequestLocalizations(copy); if (updated == null) return;
            Edit("Edit localizations", g => { var target = DialogueGraph.Field(g, node.Structure, "Text"); if (target == null) g.AddFieldToStructure(g.GetStructureAt(node.Structure), "Text", GFFField.GFF_CExoLocString, updated); else target.value = updated; });
        }
        private void InitializeResponsiveLayout()
        {
            foreach (var page in new[] { tpgScripts, tpgConditions, tpgAudio }) page.Layout += delegate {
                foreach (var group in page.Controls.OfType<GroupBox>()) group.Width = Math.Max(300, page.ClientSize.Width - 16);
            };
            tpgCamera.Layout += delegate { int half = tpgCamera.ClientSize.Width / 2; grpCameraSettings.SetBounds(8, 8, Math.Max(260, half - 12), 180); grpCameraPreview.SetBounds(half + 4, 8, Math.Max(260, tpgCamera.ClientSize.Width - half - 12), Math.Max(180, tpgCamera.ClientSize.Height - 16)); foreach (var box in new[] { txtCameraID, txtCameraAngle, txtCameraAnimation, txtCameraVideoEffect, txtCameraEffect }) box.Width = Math.Max(100, grpCameraSettings.ClientSize.Width - box.Left - 12); };
            cboConditionOperator.Top = lblConditionOperator.Top - 4; pnlCameraPreview.Dock = DockStyle.Fill; lblCameraPreview.Dock = DockStyle.Fill; lblCameraPreview.AutoSize = false; lblCameraPreview.TextAlign = ContentAlignment.TopLeft; lblCameraPreview.Padding = new Padding(8);
            grpCameraPreview.Text = "Camera context"; ttpEditor.SetToolTip(txtNodeDelay, "Enter a delay value or Default (-1). Default is stored as the game's 0xFFFFFFFF sentinel.");
            lblEntryLegend.ForeColor = Color.DarkRed; lblReplyLegend.ForeColor = Color.DarkBlue; lblLinkLegend.ForeColor = Color.DarkGreen;
            pnlNodeInformation.Height = 120;
            pnlNodeInformation.Layout += delegate {
                int width = pnlNodeInformation.ClientSize.Width, half = Math.Max(220, width / 2);
                txtNodeIndex.SetBounds(88, 8, Math.Max(80, half - 100), 20); lblNodeIndex.Location = new Point(8, 12);
                lblNodeType.Location = new Point(half + 4, 12); txtNodeType.SetBounds(half + 78, 8, Math.Max(80, width - half - 90), 20);
                lblSpeaker.Location = new Point(8, 39); txtSpeaker.SetBounds(88, 35, Math.Max(80, half - 100), 20);
                lblListener.Location = new Point(half + 4, 39); txtListener.SetBounds(half + 78, 35, Math.Max(80, width - half - 90), 20);
                lblStringRef.Location = new Point(8, 66); txtStringRef.SetBounds(88, 62, Math.Max(80, half - 100), 20);
                lblLanguage.Location = new Point(half + 4, 66); cboLanguage.SetBounds(half + 78, 62, Math.Max(80, width - half - 90), 21);
                lblGender.Location = new Point(8, 93); cboGender.SetBounds(88, 89, Math.Max(80, half - 100), 21);
            };
            foreach (var label in new[] { stlEntryCount, stlReplyCount, stlLinkCount, stlStartingCount, stlModified }) { label.BorderSides = ToolStripStatusLabelBorderSides.Left; label.Padding = new Padding(4, 0, 4, 0); }
            tvwDialogue.ShowNodeToolTips = true;
        }
    }
}
