// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        /// <summary>Selects a checked placement and exposes its instance properties for related-resource navigation.</summary>
        public void SelectPlacement(AreaObjectKind kind, int index)
        {
            CommitPending(); AreaInstances.StructureIndex(Document.ReadGit(),kind,index);
            Select(new Selection { Type = "object",Kind = kind,Index = index });
            RefreshObjectList(); FrameSelection(false); tabProperties.SelectedTab = tpgSelection;
        }
        private byte[] copiedInstance;
        private bool transformPending;
        private readonly decimal[] transformBaseline = new decimal[4];
        private readonly float[] exactTransform = new float[4];
        private void InitializeObjects()
        {
            cboObjectType.Items.Clear(); cboObjectType.Items.Add("All types"); foreach (var kind in Enum.GetValues(typeof(AreaObjectKind))) cboObjectType.Items.Add(kind); cboObjectType.SelectedIndex = 0;
            ConfigureList(lvwObjects, "Type", "Index", "Template", "Tag / camera ID", "X", "Y", "Z");
            txtObjectFilter.TextChanged += delegate { if (!rendering) Run(RefreshObjectList); }; cboObjectType.SelectedIndexChanged += delegate { if (!rendering) Run(RefreshObjectList); }; btnClearObjectFilter.Click += delegate { txtObjectFilter.Clear(); cboObjectType.SelectedIndex = 0; };
            lvwObjects.SelectedIndexChanged += delegate { if (!rendering && lvwObjects.SelectedItems.Count == 1) Run(() => Select((Selection)lvwObjects.SelectedItems[0].Tag)); }; lvwObjects.DoubleClick += delegate { Run(EditInstance); };
            Wire(CreateInstance, tsbAddObject, tsbCreateInstance); Wire(ImportInstance, tsbImportInstance); Wire(EditInstance, tsbEditInstance, mnuObjectEdit); Wire(RemoveInstance, tsbRemoveObject, tsbDeleteInstance, mnuObjectRemove); Wire(DuplicateInstance, tsbDuplicateObject, tsbDuplicateInstance, mnuObjectDuplicate);
            Wire(() => FrameSelection(false), tsbLocateInstance, mnuObjectLocate); Wire(() => { var item = SelectedInstance(); if (item.Kind == AreaObjectKind.Camera) throw new InvalidOperationException("Cameras are stored directly in the GIT; they have no template."); OpenAsset(item.Template + "." + AreaInstances.TemplateExtension(item.Kind)); }, mnuObjectOpenTemplate);
            Wire(() => { string name = SelectedInstance().Template; if (name.Length > 0) Clipboard.SetText(name); }, mnuObjectCopyResRef); Wire(() => { tabProperties.SelectedTab = tpgSelection; }, mnuObjectProperties);
            foreach (var control in new[] { nudPositionX, nudPositionY, nudPositionZ, nudBearing }) { control.Minimum = -1000000000; control.Maximum = 1000000000; control.DecimalPlaces = 6; control.ValueChanged += delegate { if (!rendering && Writable) { transformPending = true; UpdateState(); } }; }
            nudBearing.Minimum = -360; nudBearing.Maximum = 360; nudGridSize.Minimum = .001m; nudRotationStep.Minimum = .001m;
            btnApplyTransform.Click += delegate { Run(() => { CommitPending(); RefreshDocument(); }); }; btnResetTransform.Click += delegate { Run(() => { transformPending = false; LoadSelection(); UpdateState(); }); };
        }
        private static void ConfigureList(ListView list, params string[] columns) { list.Columns.Clear(); foreach (string text in columns) list.Columns.Add(text, text.Length > 10 ? 170 : 100); list.FullRowSelect = true; list.HideSelection = false; list.View = View.Details; }
        private void RefreshObjectList()
        {
            bool old = rendering; rendering = true; lvwObjects.BeginUpdate(); try { lvwObjects.Items.Clear(); foreach (var item in AreaInstances.Read(Document.ReadGit())) { if (cboObjectType.SelectedItem is AreaObjectKind && item.Kind != (AreaObjectKind)cboObjectType.SelectedItem || !Matches(item.Template + " " + item.Tag, txtObjectFilter.Text)) continue; var row = new ListViewItem(new[] { item.Kind.ToString(), item.Index.ToString(), item.Template, item.Tag, F(item.X), F(item.Y), F(item.Z) }) { Tag = new Selection { Type = "object", Kind = item.Kind, Index = item.Index } }; lvwObjects.Items.Add(row); row.Selected = selection != null && selection.Type == "object" && selection.Kind == item.Kind && selection.Index == item.Index; } } finally { lvwObjects.EndUpdate(); rendering = old; }
        }
        private static string F(float value) { return value.ToString("R", CultureInfo.InvariantCulture); }
        private AreaInstance SelectedInstance() { if (selection == null || selection.Type != "object") throw new InvalidOperationException("Select a placed object first."); var item = AreaInstances.Read(Document.ReadGit()).FirstOrDefault(value => value.Kind == selection.Kind && value.Index == selection.Index); if (item == null) throw new InvalidOperationException("This placement no longer exists. Select another object."); return item; }
        private void CreateInstance()
        {
            RequireWritable(); CommitPending(); AreaObjectKind kind = selection != null && (selection.Type == "category" || selection.Type == "object") ? selection.Kind : cboObjectType.SelectedItem is AreaObjectKind ? (AreaObjectKind)cboObjectType.SelectedItem : AreaObjectKind.Creature;
            string category = RequestText("Placement type: " + String.Join(", ", Enum.GetNames(typeof(AreaObjectKind))), kind.ToString()); if (category == null) return; if (!Enum.TryParse(category, true, out kind) || !Enum.IsDefined(typeof(AreaObjectKind), kind)) throw new ArgumentException("Choose one of the listed placement types.");
            string template = kind == AreaObjectKind.Camera ? "" : RequestText("Template ResRef for " + kind + " (without ." + AreaInstances.TemplateExtension(kind) + ")", ""); if (template == null) return; int index = -1; Document.EditGit(model => index = AreaInstances.Add(model, kind, template.Trim(), (float)centerX, (float)centerY, 0)); selection = new Selection { Type = "object", Kind = kind, Index = index }; RefreshDocument(); if (kind == AreaObjectKind.Trigger || kind == AreaObjectKind.Encounter) Log("This placement needs a polygon before play. Edit instance fields → Instance → Geometry; add at least three points.");
        }
        private void ImportInstance()
        {
            RequireWritable(); CommitPending(); ofdResources.Multiselect = false; ofdResources.Filter = "Exported placement (*.gff)|*.gff|Templates (*.utc;*.utd;*.utp;*.utm;*.utt;*.utw;*.ute;*.uts)|*.utc;*.utd;*.utp;*.utm;*.utt;*.utw;*.ute;*.uts"; if (ofdResources.ShowDialog(this) != DialogResult.OK) return;
            byte[] bytes = File.ReadAllBytes(ofdResources.FileName); string name = Path.GetFileName(ofdResources.FileName), extension = Path.GetExtension(name).TrimStart('.'); AreaObjectKind kind = AreaObjectKind.Creature; int index = -1;
            if (extension.Equals("gff", StringComparison.OrdinalIgnoreCase)) Document.EditGit(model => index = AreaInstances.Import(model, bytes, out kind));
            else { kind = Enum.GetValues(typeof(AreaObjectKind)).Cast<AreaObjectKind>().First(value => AreaInstances.TemplateExtension(value).Equals(extension, StringComparison.OrdinalIgnoreCase)); var template = new clsGFF(bytes, Document.GameIndex, false); if (!template.FileType.Trim().Equals(extension, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("The selected template header does not match its extension."); template.ValidateStructures(); if (Document.Resources.Find(name) != null && !ConfirmAction("Replace " + name + " in this area package and add a placement?")) return;
                Document.Resources.Apply(edit => { var git = Document.ReadGit(); index = AreaInstances.Add(git, kind, Path.GetFileNameWithoutExtension(name), (float)centerX, (float)centerY, 0); edit.Put(ArchiveResource.FromFileName(name, bytes), true); edit.Put(ArchiveResource.FromFileName(Document.ResRef + ".git", git.ToByteArray("GIT", false)), true); }); }
            selection = new Selection { Type = "object", Kind = kind, Index = index }; RefreshDocument();
        }
        private void EditInstance() { CommitPending(); var item = SelectedInstance(); OpenResourceEditor("instance.gff", AreaInstances.Export(Document.ReadGit(), item.Kind, item.Index), Document.GameIndex, !Writable, bytes => { RequireWritable(); Document.EditGit(model => AreaInstances.Replace(model, item.Kind, item.Index, bytes)); RefreshDocument(); }); }
        private void RemoveInstance() { RequireWritable(); CommitPending(); var item = SelectedInstance(); if (!ConfirmAction("Remove " + item.Kind + " placement " + item.Index + "? Its shared template remains.")) return; Document.EditGit(model => AreaInstances.Remove(model, item.Kind, item.Index)); selection = null; RefreshDocument(); }
        private void DuplicateInstance() { RequireWritable(); CommitPending(); var item = SelectedInstance(); int index = -1; Document.EditGit(model => index = AreaInstances.Duplicate(model, item.Kind, item.Index)); selection = new Selection { Type = "object", Kind = item.Kind, Index = index }; RefreshDocument(); }
        private void CopyInstance() { CommitPending(); var item = SelectedInstance(); copiedInstance = AreaInstances.Export(Document.ReadGit(), item.Kind, item.Index); UpdateState(); }
        private void PasteInstance() { RequireWritable(); CommitPending(); if (copiedInstance == null) return; AreaObjectKind kind = AreaObjectKind.Creature; int index = -1; Document.EditGit(model => index = AreaInstances.Import(model, copiedInstance, out kind)); selection = new Selection { Type = "object", Kind = kind, Index = index }; RefreshDocument(); }
        private void LoadSelection()
        {
            bool old = rendering; rendering = true; try { transformPending = false; prgSelection.SelectedObject = prgResource.SelectedObject = null; float x = 0, y = 0, z = 0, bearing = 0;
                if (selection != null && selection.Type == "object") { var item = AreaInstances.Read(Document.ReadGit()).FirstOrDefault(value => value.Kind == selection.Kind && value.Index == selection.Index); if (item == null) { selection = null; return; } x = item.X; y = item.Y; z = item.Z; bearing = item.Bearing * 180f / (float)Math.PI; int structure = item.Structure;
                    prgSelection.SelectedObject = GffPropertyView.Scalars(Document.ReadGit, structure, !Writable ? null : (Action<string, GFFField, string>)((name, type, text) => { CommitPending(); Document.EditGit(model => DialogueGraph.Set(model, structure, name, type, text)); RefreshDocument(); }));
                    prgResource.SelectedObject = new { Resource = item.Template + (item.Kind == AreaObjectKind.Camera ? "" : "." + AreaInstances.TemplateExtension(item.Kind)), Placement = AreaInstances.ListName(item.Kind), Index = item.Index, Note = "Edit instance opens nested geometry, translations and camera quaternion fields." };
                } else if (selection != null && selection.Type == "path") { using (var paths = Document.ReadPaths()) { var point = paths.Points.FirstOrDefault(item => item.Index == selection.Index); if (point == null) { selection = null; return; } x = point.X; y = point.Y; prgSelection.SelectedObject = new { point.Index, point.X, point.Y, Note = "PTH coordinates are two-dimensional. Use Transform to move this point." }; } }
                else if (selection != null && selection.Type == "room") { var room = Document.ReadLayout().Rooms.FirstOrDefault(item => item.Name.Equals(selection.Name, StringComparison.OrdinalIgnoreCase)); if (room != null) { x = room.X; y = room.Y; z = room.Z; } int structure = AreaDocument.RoomStructure(Document.ReadAre(), selection.Name); if (structure >= 0) prgSelection.SelectedObject = GffPropertyView.Scalars(Document.ReadAre, structure, !Writable ? null : (Action<string, GFFField, string>)((name, type, text) => { if (name == "RoomName") throw new InvalidOperationException("Use Edit Room to rename ARE/LYT/VIS references together."); CommitPending(); Document.EditAre(model => DialogueGraph.Set(model, structure, name, type, text)); RefreshDocument(); })); LoadVisibleRooms(); }
                else prgSelection.SelectedObject = GffPropertyView.Scalars(Document.ReadAre, 0, !Writable ? null : (Action<string, GFFField, string>)((name, type, text) => { CommitPending(); Document.EditAre(model => DialogueGraph.Set(model, 0, name, type, text)); RefreshDocument(); }));
                float[] values = { x, y, z, bearing }; NumericUpDown[] controls = { nudPositionX, nudPositionY, nudPositionZ, nudBearing }; for (int i = 0; i < 4; i++) { exactTransform[i] = values[i]; controls[i].Value = (decimal)Math.Max((double)controls[i].Minimum, Math.Min((double)controls[i].Maximum, values[i])); transformBaseline[i] = controls[i].Value; }
            } finally { rendering = old; }
        }
        private void ApplyTransform()
        {
            RequireWritable(); if (selection == null) { transformPending = false; return; } NumericUpDown[] controls = { nudPositionX, nudPositionY, nudPositionZ, nudBearing }; float[] values = Enumerable.Range(0, 4).Select(i => controls[i].Value == transformBaseline[i] ? exactTransform[i] : (float)controls[i].Value).ToArray(); bool moved = Enumerable.Range(0, 3).Any(i => controls[i].Value != transformBaseline[i]);
            if (moved && chkSnapToGrid.Checked) { values[0] = Snap(values[0], (float)nudGridSize.Value); values[1] = Snap(values[1], (float)nudGridSize.Value); }
            if (moved && chkSnapToWalkmesh.Checked && selection.Type == "object") values[2] = SurfaceHeight(values[0], values[1], values[2]);
            if (selection.Type == "object") { float? bearing = AreaInstances.SupportsBearing(selection.Kind) && controls[3].Value != transformBaseline[3] ? (float?)(values[3] * Math.PI / 180) : null; if (bearing.HasValue && chkSnapRotation.Checked) bearing = Snap(values[3], (float)nudRotationStep.Value) * (float)Math.PI / 180; Document.EditGit(model => AreaInstances.SetTransform(model, selection.Kind, selection.Index, values[0], values[1], values[2], bearing)); }
            else if (selection.Type == "path") Document.EditPaths(graph => graph.SetPosition(selection.Index, values[0], values[1]));
            else if (selection.Type == "room" && moved) { if (!ConfirmAction("Change the room's LYT placement? Baked WOK vertices and model geometry will remain unchanged and may need to be rebuilt separately.")) { transformPending = false; LoadSelection(); return; } Document.UpdateRoom(selection.Name, selection.Name, values[0], values[1], values[2]); }
            transformPending = false; LoadSelection();
        }
        private static float Snap(float value, float step) { return (float)Math.Round(value / step) * step; }
    }
}
