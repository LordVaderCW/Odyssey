// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        private sealed class FieldBinding { internal Control Control; internal string Name, Default, Baseline; internal GFFField Type; internal bool Git; }
        private readonly List<FieldBinding> fields = new List<FieldBinding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private clsDialogTlk talkTable;
        private string displayedName;
        private static readonly string[] AreaEvents = { "OnEnter", "OnExit", "OnHeartbeat", "OnUserDefined" };
        public Func<GFFExoLocString, GFFExoLocString> RequestLocalizations { get; set; }
        private void InitializeFields()
        {
            RequestLocalizations = value => EditorDialogs.LocalizedStrings(this, value);
            BindField(txtAreaTag, "Tag", GFFField.GFF_CExoString, "");
            BindField(chkUnescapable, "Unescapable", GFFField.GFF_byte, "0"); BindField(chkDisableTransit, "DisableTransit", GFFField.GFF_byte, "0");
            chkDisableMap.Text = "Stealth XP enabled"; BindField(chkDisableMap, "StealthXPEnabled", GFFField.GFF_byte, "0");
            nudCameraStyle.Minimum = Int32.MinValue; nudCameraStyle.Maximum = Int32.MaxValue; nudStealthXP.Maximum = UInt32.MaxValue;
            BindField(nudCameraStyle, "CameraStyle", GFFField.GFF_int, "0"); BindField(nudStealthXP, "StealthXPMax", GFFField.GFF_dword, "0");
            BindField(chkEnableFog, "SunFogOn", GFFField.GFF_byte, "0"); BindField(chkEnableShadows, "SunShadows", GFFField.GFF_byte, "0");
            BindColour(pnlAmbientColour, btnAmbientColour, "SunAmbientColor"); BindColour(pnlDiffuseColour, btnDiffuseColour, "SunDiffuseColor"); BindColour(pnlFogColour, btnFogColour, "SunFogColor");
            nudNameStrRef.Minimum = -1; nudNameStrRef.Maximum = Int32.MaxValue; nudNameStrRef.ValueChanged += MarkPending; txtAreaName.TextChanged += MarkPending;
            btnResolveName.Click += delegate { Run(() => { int reference = (int)nudNameStrRef.Value; if (talkTable == null || reference < 0 || reference >= talkTable.StringCount) throw new InvalidOperationException("Select a valid StringRef from the configured game's dialog.tlk, or -1 for inline text."); bool old = rendering; rendering = true; displayedName = txtAreaName.Text = talkTable.GetString(reference); rendering = old; pending.Remove(txtAreaName); }); };
            var translations = new ContextMenuStrip(components); translations.Items.Add("Edit all translations...", null, delegate { Run(() => { RequireWritable(); CommitPending(); var value = RequestLocalizations(ModuleDocument.GetLocalized(Document.ReadAre(), "Name")); if (value != null) { Document.EditAre(model => model.SetOrAddStructureField(model.RootStructure, "Name", GFFField.GFF_CExoLocString, value)); RefreshDocument(); } }); }); txtAreaName.ContextMenuStrip = translations;
            ttpArea.SetToolTip(txtAreaName, "Right-click to edit every language/gender. StringRef -1 uses inline text; otherwise dialog.tlk supplies the display text.");
            Wire(() => AssignEvent(false), tsbAssignScript); Wire(() => AssignEvent(true), tsbCreateScript); Wire(EditEvent, tsbEditScript);
            Wire(() => { string field = SelectedEvent(); if (field == null) return; RequireWritable(); CommitPending(); Document.EditAre(model => ModuleDocument.SetScalar(model, field, GFFField.GFF_CResRef, "")); RefreshDocument(); }, tsbClearScript);
            dgvEvents.ReadOnly = true; dgvEvents.AllowUserToAddRows = false; dgvEvents.SelectionChanged += delegate { string field = SelectedEvent(); rtbEventDescription.Text = field == null ? "Select an area event." : field + " runs the assigned compiled NWScript in game. Source files must be compiled before deployment. No script executes in this preview."; }; dgvEvents.CellDoubleClick += delegate { Run(EditEvent); };
        }
        private void BindField(Control control, string name, GFFField type, string fallback, bool git = false)
        { fields.Add(new FieldBinding { Control = control, Name = name, Type = type, Default = fallback, Git = git }); var number = control as NumericUpDown; var check = control as CheckBox; if (number != null) number.ValueChanged += MarkPending; else if (check != null) check.CheckedChanged += MarkPending; else control.TextChanged += MarkPending; }
        private void BindColour(Panel panel, Button button, string name)
        { fields.Add(new FieldBinding { Control = panel, Name = name, Type = GFFField.GFF_dword, Default = "0" }); button.Click += delegate { Run(() => { RequireWritable(); cldEnvironment.Color = panel.BackColor; if (cldEnvironment.ShowDialog(this) == DialogResult.OK) { panel.BackColor = cldEnvironment.Color; MarkPending(panel, EventArgs.Empty); } }); }; }
        private static string FieldText(Control control)
        { var number = control as NumericUpDown; if (number != null) return number.Value.ToString(CultureInfo.InvariantCulture); var check = control as CheckBox; if (check != null) return check.Checked ? "1" : "0"; var panel = control as Panel; if (panel != null) return ((uint)(panel.BackColor.R | panel.BackColor.G << 8 | panel.BackColor.B << 16)).ToString(CultureInfo.InvariantCulture); var audioChoice = (control as ComboBox)?.SelectedItem as AudioChoice; return audioChoice != null ? audioChoice.Id.ToString(CultureInfo.InvariantCulture) : control.Text; }
        private void MarkPending(object sender, EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); UpdateState(); } }
        private void LoadGameReferences()
        {
            if (talkTable != null) talkTable.Dispose(); talkTable = null;
            if (session != null && Document.GameIndex >= 0) { string path = session.App.GetGame(Document.GameIndex).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Log("Talk table: " + error.Message); } }
            LoadAudioChoices(); StartSoundIndex();
        }
        private string DisplayLocalized(GFFExoLocString value)
        { if (value.StringRef >= 0) return talkTable != null && value.StringRef < talkTable.StringCount ? talkTable.GetString(value.StringRef) : "[TLK " + value.StringRef + ": configure game to resolve]"; var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>(); var text = entries.FirstOrDefault(entry => entry.StringID == 0) ?? entries.FirstOrDefault(); return text == null ? "" : text.value; }
        private static int AreaProperties(clsGFF model, bool create)
        { return AreaDocument.GetAreaProperties(model, create); }
        private void LoadFields()
        {
            pending.Clear(); var are = Document.ReadAre(); var git = Document.ReadGit(); int props = AreaProperties(git, false);
            prgEnvironment.SelectedObject = GffPropertyView.Scalars(Document.ReadAre, 0, !Writable ? null : (Action<string, GFFField, string>)((fieldName, type, text) => { CommitPending(); Document.EditAre(model => DialogueGraph.Set(model, 0, fieldName, type, text)); RefreshDocument(); }));
            var name = ModuleDocument.GetLocalized(are, "Name"); displayedName = txtAreaName.Text = DisplayLocalized(name); nudNameStrRef.Value = name.StringRef;
            foreach (var field in fields) { string text = field.Git ? (props < 0 ? field.Default : DialogueGraph.Get(git, props, field.Name, field.Default)) : ModuleDocument.GetScalar(are, field.Name, field.Default); var number = field.Control as NumericUpDown; var check = field.Control as CheckBox; var panel = field.Control as Panel; var combo = field.Control as ComboBox;
                if (number != null) { decimal value; if (!Decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) value = 0; number.Value = Math.Max(number.Minimum, Math.Min(number.Maximum, value)); }
                else if (check != null) check.Checked = text != "0"; else if (panel != null) { uint value = UInt32.Parse(text, CultureInfo.InvariantCulture); panel.BackColor = Color.FromArgb((int)(value & 255), (int)((value >> 8) & 255), (int)((value >> 16) & 255)); }
                else if (combo != null) { int id = Int32.Parse(text, CultureInfo.InvariantCulture); var choice = combo.Items.Cast<AudioChoice>().FirstOrDefault(item => item.Id == id); if (choice == null) { choice = new AudioChoice { Id = id, Label = "Unresolved row " + id }; combo.Items.Add(choice); } combo.SelectedItem = choice; } else field.Control.Text = text; field.Baseline = FieldText(field.Control);
            }
            foreach (var pair in new[] { Tuple.Create(txtAreaARE, "are"), Tuple.Create(txtAreaGIT, "git"), Tuple.Create(txtAreaLYT, "lyt"), Tuple.Create(txtAreaVIS, "vis"), Tuple.Create(txtAreaPTH, "pth") }) pair.Item1.Text = Document.FindResource(Document.ResRef + "." + pair.Item2) == null ? "Missing" : Document.ResRef + "." + pair.Item2;
            string selectedEvent = SelectedEvent(); dgvEvents.Rows.Clear(); foreach (string field in AreaEvents) { string script = ModuleDocument.GetScalar(are, field, ""); int row = dgvEvents.Rows.Add(field.Substring(2), field, script, String.IsNullOrEmpty(script) ? "Unassigned" : Document.FindResource(script + ".ncs") != null ? "Compiled resource found" : Document.FindResource(script + ".nss") != null ? "Source only — compile before playing" : "Missing compiled script"); dgvEvents.Rows[row].Tag = field; if (field == selectedEvent) dgvEvents.CurrentCell = dgvEvents.Rows[row].Cells[0]; }
        }
        private void CommitPending()
        {
            if (Document == null) return; if (pending.Count > 0) { RequireWritable(); var changes = fields.Where(field => pending.Contains(field.Control) && field.Baseline != FieldText(field.Control)).ToArray(); bool nameChanged = pending.Contains(txtAreaName) && txtAreaName.Text != displayedName, refChanged = pending.Contains(nudNameStrRef) && ModuleDocument.GetLocalized(Document.ReadAre(), "Name").StringRef != (int)nudNameStrRef.Value;
                if (changes.Length > 0 || nameChanged || refChanged) Document.Resources.Apply(edit => { var are = Document.ReadAre(); var git = Document.ReadGit(); foreach (var field in changes) { if (field.Git) DialogueGraph.Set(git, AreaProperties(git, true), field.Name, field.Type, FieldText(field.Control)); else ModuleDocument.SetScalar(are, field.Name, field.Type, FieldText(field.Control)); }
                    if (nameChanged) { var value = ModuleDocument.GetLocalized(are, "Name"); var entries = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); int id = entries.Any(e => e.StringID == 0) ? 0 : entries.Length == 0 ? 0 : entries[0].StringID; ModuleDocument.SetLocalized(are, "Name", (int)nudNameStrRef.Value, id, txtAreaName.Text); } else if (refChanged) { var value = ModuleDocument.GetLocalized(are, "Name"); value.StringRef = (int)nudNameStrRef.Value; are.SetOrAddStructureField(are.RootStructure, "Name", GFFField.GFF_CExoLocString, value); }
                    if (changes.Any(f => !f.Git) || nameChanged || refChanged) edit.Put(ArchiveResource.FromFileName(Document.ResRef + ".are", are.ToByteArray("ARE", false)), true); if (changes.Any(f => f.Git)) edit.Put(ArchiveResource.FromFileName(Document.ResRef + ".git", git.ToByteArray("GIT", false)), true);
                }); pending.Clear(); foreach (var field in fields) field.Baseline = FieldText(field.Control); displayedName = txtAreaName.Text;
            } if (transformPending) ApplyTransform();
        }
        private string SelectedEvent() { return dgvEvents.CurrentRow == null ? null : dgvEvents.CurrentRow.Tag as string; }
        private void AssignEvent(bool create)
        {
            string field = SelectedEvent(); if (field == null) return; RequireWritable(); CommitPending(); string script = RequestText((create ? "Create source for " : "Assign compiled script to ") + field, ModuleDocument.GetScalar(Document.ReadAre(), field, "")); if (script == null) return; script = script.Trim(); var model = Document.ReadAre(); ModuleDocument.SetScalar(model, field, GFFField.GFF_CResRef, script);
            Document.Resources.Apply(edit => { if (create) edit.Put(ArchiveResource.FromFileName(script + ".nss", Encoding.ASCII.GetBytes("void main()\r\n{\r\n    // " + field + "\r\n}\r\n")), false); edit.Put(ArchiveResource.FromFileName(Document.ResRef + ".are", model.ToByteArray("ARE", false)), true); }); RefreshDocument(); if (create) OpenAsset(script + ".nss");
        }
        private void EditEvent() { string field = SelectedEvent(); if (field == null) return; CommitPending(); string script = ModuleDocument.GetScalar(Document.ReadAre(), field, ""); if (String.IsNullOrEmpty(script)) throw new InvalidOperationException("Assign or create a script first."); OpenAsset(script + (Document.FindResource(script + ".nss") == null ? ".ncs" : ".nss")); }
        private void OpenAsset(string name)
        { var resource = Document.FindResource(name); if (resource == null) throw new FileNotFoundException("Resource not found in this area package or the selected game: " + name); bool readOnly = !Writable || Document.Resources.Find(name) == null; OpenResourceEditor(name, resource.GetBytes(), Document.GameIndex, readOnly, bytes => { RequireWritable(); Document.PutResource(ArchiveResource.FromFileName(name, bytes), true); RefreshDocument(); }); }
    }
}
