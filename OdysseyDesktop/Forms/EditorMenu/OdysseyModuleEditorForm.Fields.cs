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
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModuleEditorForm
    {
        private sealed class FieldBinding { internal Control Control; internal string Name, Default, Baseline; internal GFFField Type; }
        private readonly List<FieldBinding> fields = new List<FieldBinding>();
        private readonly HashSet<Control> pending = new HashSet<Control>();
        private clsDialogTlk talkTable;
        private string displayedName = "", displayedDescription = "";
        private int descriptionRef = -1;
        private bool pickingPosition;
        private void InitializeModuleLayout()
        {
            rtbModuleDescription.Dock = DockStyle.None;
            foreach (var group in new[] { grpEntryArea, grpEntryPosition, grpEntryOrientation, grpEntryPreview }) group.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tpgEntryPoint.AutoScrollMinSize = new Size(575, 468);
            Action arrange = () => { int width = Math.Max(560, tpgEntryPoint.ClientSize.Width - 28); foreach (var group in new[] { grpEntryArea, grpEntryPosition, grpEntryOrientation, grpEntryPreview }) group.Width = width; cboEntryArea.Width = Math.Max(150, width - cboEntryArea.Left - 132); cboEntryWaypoint.Width = Math.Max(150, width - cboEntryWaypoint.Left - 12); btnOpenEntryArea.Left = width - 120; pnlEntryPreview.Width = width - 24; rtbModuleDescription.SetBounds(10, 45, Math.Max(40, grpDescription.ClientSize.Width - 20), Math.Max(20, grpDescription.ClientSize.Height - 55)); };
            tpgEntryPoint.Resize += delegate { arrange(); }; tabModule.SelectedIndexChanged += delegate { arrange(); }; Shown += delegate { arrange(); }; arrange();
        }
        private readonly List<Waypoint> waypoints = new List<Waypoint>();
        private sealed class Waypoint { internal string Name; internal decimal X, Y, Z, DX, DY; public override string ToString() { return Name; } }
        public Func<GFFExoLocString, GFFExoLocString> RequestLocalizations { get; set; }
        private void InitializeFields()
        {
            RequestLocalizations = value => EditorDialogs.LocalizedStrings(this, value);
            BindField(txtModuleTag, "Mod_Tag", GFFField.GFF_CExoString, ""); BindField(txtModuleVersion, "Mod_Version", GFFField.GFF_dword, "3");
            BindField(nudDawnHour, "Mod_DawnHour", GFFField.GFF_byte, "6"); BindField(nudDuskHour, "Mod_DuskHour", GFFField.GFF_byte, "18"); BindField(nudMinutesPerHour, "Mod_MinPerHour", GFFField.GFF_byte, "2"); BindField(nudStartHour, "Mod_StartHour", GFFField.GFF_byte, "13");
            BindField(cboEntryArea, "Mod_Entry_Area", GFFField.GFF_CResRef, "");
            BindField(nudPositionX, "Mod_Entry_X", GFFField.GFF_float, "0"); BindField(nudPositionY, "Mod_Entry_Y", GFFField.GFF_float, "0"); BindField(nudPositionZ, "Mod_Entry_Z", GFFField.GFF_float, "0"); BindField(nudDirectionX, "Mod_Entry_Dir_X", GFFField.GFF_float, "1"); BindField(nudDirectionY, "Mod_Entry_Dir_Y", GFFField.GFF_float, "0");
            foreach (var control in new[] { nudPositionX, nudPositionY, nudPositionZ, nudDirectionX, nudDirectionY }) { control.Minimum = -1000000000; control.Maximum = 1000000000; }
            nudMinutesPerHour.Maximum = 255; nudMinutesPerHour.Minimum = 0; nudModuleNameStrRef.Minimum = -1; nudModuleNameStrRef.Maximum = Int32.MaxValue;
            txtModuleName.TextChanged += MarkPending; rtbModuleDescription.TextChanged += MarkPending; nudModuleNameStrRef.ValueChanged += MarkPending;
            btnResolveModuleName.Click += delegate { Run(() => { int reference = (int)nudModuleNameStrRef.Value; if (reference < 0 || talkTable == null || reference >= talkTable.StringCount) throw new InvalidOperationException("Select a valid StringRef in the configured game's talk table. Use -1 for inline text."); rendering = true; displayedName = talkTable.GetString(reference); txtModuleName.Text = displayedName; rendering = false; pending.Remove(txtModuleName); UpdateState(); }); };
            var localized = new ContextMenuStrip(components); localized.Items.Add("Edit name translations...", null, delegate { Run(() => EditLocalized("Mod_Name")); }); localized.Items.Add("Edit description translations...", null, delegate { Run(() => EditLocalized("Mod_Description")); }); localized.Items.Add("Description StringRef...", null, delegate { Run(() => { RequireWritable(); CommitPending(); string text = RequestText("Description StringRef (-1 for inline text)", descriptionRef.ToString()); if (text == null) return; int reference = Int32.Parse(text, CultureInfo.InvariantCulture); if (reference < -1) throw new ArgumentOutOfRangeException("StringRef"); Document.EditInfo(info => { var value = ModuleDocument.GetLocalized(info, "Mod_Description"); value.StringRef = reference; info.SetOrAddStructureField(info.RootStructure, "Mod_Description", GFFField.GFF_CExoLocString, value); }); RefreshDocument(); }); });
            txtModuleName.ContextMenuStrip = rtbModuleDescription.ContextMenuStrip = localized;
            var localizedButton = new Button { Text = "Localized text...", Width = 125, Height = 24, Anchor = AnchorStyles.Top | AnchorStyles.Right }; grpDescription.Controls.Add(localizedButton); localizedButton.Click += delegate { localized.Show(localizedButton, 0, localizedButton.Height); };
            grpDescription.Resize += delegate { localizedButton.Location = new Point(Math.Max(4, grpDescription.ClientSize.Width - 135), 16); rtbModuleDescription.SetBounds(10, 45, Math.Max(40, grpDescription.ClientSize.Width - 20), Math.Max(20, grpDescription.ClientSize.Height - 55)); }; grpDescription.PerformLayout();
            ttpModule.SetToolTip(txtModuleName, "Shown text: English/male, then the first available translation. Right-click or use Localized text for all languages. A nonnegative StringRef uses dialog.tlk.");
            cboEntryArea.SelectedIndexChanged += delegate { if (!rendering) Run(LoadWaypoints); };
            cboEntryWaypoint.SelectedIndexChanged += delegate { if (rendering || cboEntryWaypoint.SelectedItem == null) return; var point = cboEntryWaypoint.SelectedItem as Waypoint; if (point == null) return; Run(() => { RequireWritable(); nudPositionX.Value = point.X; nudPositionY.Value = point.Y; nudPositionZ.Value = point.Z; nudDirectionX.Value = point.DX; nudDirectionY.Value = point.DY; UpdateBearing(); }); };
            btnOpenEntryArea.Click += delegate { Run(() => EditResource(cboEntryArea.Text + ".are", false)); };
            nudBearing.Minimum = -360; nudBearing.Maximum = 360; nudBearing.ValueChanged += delegate { if (!rendering) { double angle = (double)nudBearing.Value * Math.PI / 180; bool old = rendering; rendering = true; nudDirectionX.Value = (decimal)Math.Cos(angle); nudDirectionY.Value = (decimal)Math.Sin(angle); rendering = old; pending.Add(nudDirectionX); pending.Add(nudDirectionY); pnlEntryPreview.Invalidate(); UpdateState(); } };
            nudDirectionX.ValueChanged += delegate { if (!rendering) UpdateBearing(); }; nudDirectionY.ValueChanged += delegate { if (!rendering) UpdateBearing(); };
            lblEntryPreview.Visible = false; pnlEntryPreview.Paint += PaintEntry; pnlEntryPreview.MouseClick += PickEntry;
            grpEntryPreview.Text = "Top-down waypoint positions (not a walkmesh or room preview)";
            grpEntryPreview.Resize += delegate { pnlEntryPreview.SetBounds(12, 20, Math.Max(80, grpEntryPreview.ClientSize.Width - 24), Math.Max(50, grpEntryPreview.ClientSize.Height - 64)); };
            btnSelectEntryPosition.Text = "Pick X/Y on preview"; btnSelectEntryPosition.Click += delegate { pickingPosition = !pickingPosition; pnlEntryPreview.Cursor = pickingPosition ? Cursors.Cross : Cursors.Default; stlStatus.Text = pickingPosition ? "Click the plot to set X/Y. Z is unchanged; check the actual walkmesh before playing." : "Position picking stopped."; };
            btnResetEntryPosition.Text = "Restore saved entry"; btnResetEntryPosition.Click += delegate { Run(ResetEntry); };
            dgvEvents.SelectionChanged += delegate { if (!rendering) DescribeEvent(); };
            Wire(() => AssignEvent(false), tsbAssignEventScript); Wire(() => AssignEvent(true), tsbCreateEventScript); Wire(() => { string field = SelectedEvent(); if (field == null) return; RequireWritable(); CommitPending(); Document.EditInfo(info => ModuleDocument.SetScalar(info, field, GFFField.GFF_CResRef, "")); RefreshDocument(); }, tsbClearEventScript);
            Wire(EditEvent, tsbEditEventScript); dgvEvents.CellDoubleClick += delegate { Run(EditEvent); };
        }
        private void BindField(Control control, string name, GFFField type, string fallback)
        { fields.Add(new FieldBinding { Control = control, Name = name, Type = type, Default = fallback }); var number = control as NumericUpDown; if (number != null) number.ValueChanged += MarkPending; else control.TextChanged += MarkPending; }
        private static string FieldText(Control control) { var number = control as NumericUpDown; return number == null ? control.Text : number.Value.ToString(CultureInfo.InvariantCulture); }
        private void MarkPending(object sender, EventArgs e) { if (!rendering && Writable) { pending.Add((Control)sender); pnlEntryPreview.Invalidate(); UpdateState(); } }
        private void LoadTalkTable()
        { if (talkTable != null) talkTable.Dispose(); talkTable = null; if (session == null || Document == null || Document.GameIndex < 0) return; string path = session.App.GetGame(Document.GameIndex).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Log("Talk table unavailable: " + error.Message); } }
        private string DisplayLocalized(GFFExoLocString value)
        { if (value.StringRef >= 0) return talkTable != null && value.StringRef < talkTable.StringCount ? talkTable.GetString(value.StringRef) : "[TLK " + value.StringRef + ": configure the game to resolve]"; var strings = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); var text = strings.FirstOrDefault(s => s.StringID == 0) ?? strings.FirstOrDefault(); return text == null ? "" : text.value; }
        private void LoadFields()
        {
            pending.Clear(); lvwAreas.Items.Clear(); dgvEvents.Rows.Clear(); cboEntryArea.Items.Clear(); cboEntryArea.Items.Add("");
            if (Document.Archive.Find("module.ifo") == null) { txtModuleName.Clear(); txtModuleTag.Clear(); rtbModuleDescription.Text = "This is a partial archive without module.ifo. Import the base module resources to edit metadata or build a complete module."; cboEntryArea.SelectedIndex = 0; LoadWaypoints(); return; }
            var info = Document.ReadInfo(); var name = ModuleDocument.GetLocalized(info, "Mod_Name"); displayedName = DisplayLocalized(name); txtModuleName.Text = displayedName; nudModuleNameStrRef.Value = name.StringRef; var description = ModuleDocument.GetLocalized(info, "Mod_Description"); descriptionRef = description.StringRef; displayedDescription = DisplayLocalized(description); rtbModuleDescription.Text = displayedDescription;
            var areas = Document.GetAreaNames(); foreach (string area in areas) { cboEntryArea.Items.Add(area); var resource = Document.Archive.Find(area + ".are"); string title = area; if (resource != null) try { title = DisplayLocalized(ModuleDocument.GetLocalized(new clsGFF(resource.GetBytes(), Document.GameIndex, false), "Name")); } catch (Exception error) { title = "Invalid ARE: " + error.Message; } bool hasGit = Document.Archive.Find(area + ".git") != null; lvwAreas.Items.Add(new ListViewItem(new[] { title, area, resource == null ? "Missing" : "Present", hasGit ? "Present" : "Missing", ModuleDocument.GetScalar(info, "Mod_Entry_Area", "").Equals(area, StringComparison.OrdinalIgnoreCase) ? "Yes" : "", resource == null || !hasGit ? "Incomplete" : "Structure present; validate geometry separately" }) { Tag = area }); }
            string entry = ModuleDocument.GetScalar(info, "Mod_Entry_Area", ""); if (!cboEntryArea.Items.Contains(entry)) cboEntryArea.Items.Add(entry);
            foreach (var field in fields) { string text = ModuleDocument.GetScalar(info, field.Name, field.Default); var number = field.Control as NumericUpDown; if (number != null) { decimal value; if (!Decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) value = 0; number.Value = Math.Max(number.Minimum, Math.Min(number.Maximum, value)); } else field.Control.Text = text; field.Baseline = FieldText(field.Control); }
            foreach (string field in ModuleDocument.EventFields) { string script = ModuleDocument.GetScalar(info, field, ""); int row = dgvEvents.Rows.Add(EventName(field), field, script, String.IsNullOrEmpty(script) ? "Unassigned" : Document.Archive.Find(script + ".ncs") != null ? "Compiled in module" : Document.Archive.Find(script + ".nss") != null ? "Source only; compile before playing" : "External; check Dependencies"); dgvEvents.Rows[row].Tag = field; }
            UpdateBearing(); LoadWaypoints(); DescribeEvent();
        }
        private static string Normalized(string text) { return (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n'); }
        private void CommitPending()
        {
            if (pending.Count == 0) return; RequireWritable(); var changes = fields.Where(f => pending.Contains(f.Control) && f.Baseline != FieldText(f.Control)).ToArray(); bool changedName = pending.Contains(txtModuleName) && Normalized(displayedName) != Normalized(txtModuleName.Text), changedDescription = pending.Contains(rtbModuleDescription) && Normalized(displayedDescription) != Normalized(rtbModuleDescription.Text); int reference = (int)nudModuleNameStrRef.Value;
            if (changedName && reference >= 0) throw new InvalidOperationException("Set the module name StringRef to -1 before editing inline text, or edit the referenced talk table entry.");
            if (changedDescription && descriptionRef >= 0) throw new InvalidOperationException("Set Description StringRef to -1 through Localized text before editing inline text.");
            if (changes.Length == 0 && !changedName && !changedDescription && (!pending.Contains(nudModuleNameStrRef) || ModuleDocument.GetLocalized(Document.ReadInfo(), "Mod_Name").StringRef == reference)) { pending.Clear(); UpdateState(); return; }
            Document.EditInfo(info => { foreach (var field in changes) ModuleDocument.SetScalar(info, field.Name, field.Type, FieldText(field.Control)); var name = ModuleDocument.GetLocalized(info, "Mod_Name"); if (changedName) { int id = PreferredId(name); ModuleDocument.SetLocalized(info, "Mod_Name", reference, id, txtModuleName.Text); } else if (pending.Contains(nudModuleNameStrRef) && name.StringRef != reference) { name.StringRef = reference; info.SetOrAddStructureField(info.RootStructure, "Mod_Name", GFFField.GFF_CExoLocString, name); } if (changedDescription) ModuleDocument.SetLocalized(info, "Mod_Description", descriptionRef, PreferredId(ModuleDocument.GetLocalized(info, "Mod_Description")), rtbModuleDescription.Text); });
            pending.Clear(); erpModule.Clear(); bool old = rendering; rendering = true; try { LoadFields(); } finally { rendering = old; } UpdateState();
        }
        private static int PreferredId(GFFExoLocString value) { var strings = (value.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().ToArray(); return strings.Any(s => s.StringID == 0) || strings.Length == 0 ? 0 : strings[0].StringID; }
        private void EditLocalized(string field) { RequireWritable(); CommitPending(); var value = RequestLocalizations(ModuleDocument.GetLocalized(Document.ReadInfo(), field)); if (value == null) return; Document.EditInfo(info => info.SetOrAddStructureField(info.RootStructure, field, GFFField.GFF_CExoLocString, value)); RefreshDocument(); }
        private static string EventName(string field)
        { switch (field) { case "Mod_OnHeartbeat": return "Heartbeat"; case "Mod_OnModLoad": return "Module loaded"; case "Mod_OnModStart": return "Module started"; case "Mod_OnClientEntr": return "Player enters"; case "Mod_OnClientLeav": return "Player leaves"; case "Mod_OnActvtItem": return "Item activated"; case "Mod_OnAcquirItem": return "Item acquired"; case "Mod_OnUnAqreItem": return "Item lost"; case "Mod_OnUsrDefined": return "User-defined event"; case "Mod_OnPlrDeath": return "Player dies"; case "Mod_OnPlrDying": return "Player dying"; case "Mod_OnPlrLvlUp": return "Player levels up"; case "Mod_OnSpawnBtnDn": return "Respawn button"; case "Mod_OnPlrRest": return "Player rests"; default: return field; } }
        private string SelectedEvent() { return dgvEvents.CurrentRow == null ? null : dgvEvents.CurrentRow.Tag as string; }
        private void DescribeEvent() { string field = SelectedEvent(); rtbEventDescription.Text = field == null ? "Select an event to assign or inspect a script." : EventName(field) + " (" + field + "). The engine calls the assigned compiled NCS resource for this event. Assign uses a resource name without extension; Create adds NSS source that must be compiled. Event availability depends on the game. No script is executed by this editor."; }
        private void AssignEvent(bool create)
        { string field = SelectedEvent(); if (field == null) return; RequireWritable(); CommitPending(); string name = RequestText(create ? "New event script name, without extension" : "Event script resource name, without extension (empty clears)", ModuleDocument.GetScalar(Document.ReadInfo(), field, "")); if (name == null) return;
            var info = Document.ReadInfo(); ModuleDocument.SetScalar(info, field, GFFField.GFF_CResRef, name); Document.Archive.Apply(edit => { if (create) edit.Put(new ArchiveResource(name, 2009, Encoding.ASCII.GetBytes("void main()\r\n{\r\n    // " + EventName(field) + "\r\n}\r\n")), false); edit.Put(new ArchiveResource("module", 2014, info.ToByteArray("IFO", false)), true); }); RefreshDocument(); if (create) EditResource(name + ".nss", false);
        }
        private void EditEvent() { string field = SelectedEvent(); if (field == null) return; CommitPending(); string name = ModuleDocument.GetScalar(Document.ReadInfo(), field, ""); if (String.IsNullOrEmpty(name)) return; string file = Document.Archive.Find(name + ".nss") != null ? name + ".nss" : name + ".ncs"; if (Document.Archive.Find(file) != null) EditResource(file, false); else { var resource = ResolveGameResource(file); if (resource == null) throw new FileNotFoundException("No " + file + " exists in the module or configured game. Import source or assign an existing script."); OpenResourceEditor(file, resource.GetBytes(), Document.GameIndex, true, null); } }
        private static decimal Coordinate(clsGFF model, GFF_Struct row, string field, decimal fallback) { var value = model.FindStructureField(row, field); decimal number; return value != null && Decimal.TryParse(Convert.ToString(value.value, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && number >= -1000000000 && number <= 1000000000 ? number : fallback; }
        private void LoadWaypoints()
        {
            bool old = rendering; rendering = true; try { waypoints.Clear(); cboEntryWaypoint.Items.Clear(); cboEntryWaypoint.Items.Add("Choose a waypoint to copy its position"); cboEntryWaypoint.SelectedIndex = 0; var resource = Document.Archive.Find(cboEntryArea.Text + ".git"); if (resource == null) return; var model = new clsGFF(resource.GetBytes(), Document.GameIndex, false); var field = model.FindStructureField(model.RootStructure, "WaypointList"); if (field == null || field.Type != GFFField.GFF_List) return;
                foreach (int index in ((GFFList)field.value).structIndices) { var row = model.GetStructureAt(index); var tag = model.FindStructureField(row, "Tag"); var point = new Waypoint { Name = (tag == null ? "Waypoint" : Convert.ToString(tag.value)) + " [" + index + "]", X = Coordinate(model, row, "XPosition", 0), Y = Coordinate(model, row, "YPosition", 0), Z = Coordinate(model, row, "ZPosition", 0), DX = Coordinate(model, row, "XOrientation", 1), DY = Coordinate(model, row, "YOrientation", 0) }; waypoints.Add(point); cboEntryWaypoint.Items.Add(point); }
            } finally { rendering = old; pnlEntryPreview.Invalidate(); }
        }
        private void UpdateBearing() { bool old = rendering; rendering = true; nudBearing.Value = (decimal)(Math.Atan2((double)nudDirectionY.Value, (double)nudDirectionX.Value) * 180 / Math.PI); rendering = old; pnlEntryPreview.Invalidate(); }
        private void ResetEntry() { RequireWritable(); var resource = Document.Archive.GetSavedResource("module.ifo"); if (resource == null) throw new InvalidOperationException("The saved baseline has no module.ifo entry position."); var info = new clsGFF(resource.GetBytes(), Document.GameIndex, false); foreach (var field in fields.Where(f => f.Name.StartsWith("Mod_Entry_", StringComparison.Ordinal))) { string value = ModuleDocument.GetScalar(info, field.Name, field.Default); var number = field.Control as NumericUpDown; if (number != null) number.Value = Math.Max(number.Minimum, Math.Min(number.Maximum, Decimal.Parse(value, CultureInfo.InvariantCulture))); else { if (!cboEntryArea.Items.Contains(value)) cboEntryArea.Items.Add(value); field.Control.Text = value; } } }
        private RectangleF PlotBounds() { float x = (float)nudPositionX.Value, y = (float)nudPositionY.Value; float minX = Math.Min(x, waypoints.Count == 0 ? x - 10 : (float)waypoints.Min(p => p.X)), maxX = Math.Max(x, waypoints.Count == 0 ? x + 10 : (float)waypoints.Max(p => p.X)), minY = Math.Min(y, waypoints.Count == 0 ? y - 10 : (float)waypoints.Min(p => p.Y)), maxY = Math.Max(y, waypoints.Count == 0 ? y + 10 : (float)waypoints.Max(p => p.Y)); float margin = Math.Max(2, Math.Max(maxX - minX, maxY - minY) * .1f); return RectangleF.FromLTRB(minX - margin, minY - margin, maxX + margin, maxY + margin); }
        private PointF PlotPoint(float x, float y, RectangleF bounds) { return new PointF(12 + (x - bounds.Left) / bounds.Width * Math.Max(1, pnlEntryPreview.Width - 24), pnlEntryPreview.Height - 12 - (y - bounds.Top) / bounds.Height * Math.Max(1, pnlEntryPreview.Height - 24)); }
        private void PaintEntry(object sender, PaintEventArgs e) { var bounds = PlotBounds(); foreach (var point in waypoints) { var p = PlotPoint((float)point.X, (float)point.Y, bounds); e.Graphics.FillEllipse(Brushes.SkyBlue, p.X - 3, p.Y - 3, 6, 6); } var entry = PlotPoint((float)nudPositionX.Value, (float)nudPositionY.Value, bounds); e.Graphics.DrawLine(Pens.LimeGreen, entry.X - 6, entry.Y, entry.X + 6, entry.Y); e.Graphics.DrawLine(Pens.LimeGreen, entry.X, entry.Y - 6, entry.X, entry.Y + 6); double angle = (double)nudBearing.Value * Math.PI / 180; e.Graphics.DrawLine(Pens.LimeGreen, entry.X, entry.Y, entry.X + (float)Math.Cos(angle) * 16, entry.Y - (float)Math.Sin(angle) * 16); e.Graphics.DrawString("Green: entry   Blue: waypoints\nX →   Y ↑   No walkability check", Font, Brushes.Gainsboro, 6, 6); }
        private void PickEntry(object sender, MouseEventArgs e) { if (!pickingPosition || !Writable || e.Button != MouseButtons.Left) return; var bounds = PlotBounds(); nudPositionX.Value = Math.Max(nudPositionX.Minimum, Math.Min(nudPositionX.Maximum, (decimal)(bounds.Left + (e.X - 12f) / Math.Max(1, pnlEntryPreview.Width - 24) * bounds.Width))); nudPositionY.Value = Math.Max(nudPositionY.Minimum, Math.Min(nudPositionY.Maximum, (decimal)(bounds.Top + (pnlEntryPreview.Height - 12f - e.Y) / Math.Max(1, pnlEntryPreview.Height - 24) * bounds.Height))); pickingPosition = false; pnlEntryPreview.Cursor = Cursors.Default; }
    }
}
