// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Modules;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        private void InitializeRoomsAndPaths()
        {
            ConfigureList(lvwRooms, "Room model", "X", "Y", "Z", "Model", "Walkmesh", "Metadata"); ConfigureList(lvwPathPoints, "Index", "X", "Y", "Outgoing points"); ConfigureList(lvwWalkmeshes, "Resource", "Vertices", "Triangles", "Source / status");
            lvwRooms.MultiSelect = false; lvwPathPoints.MultiSelect = true;
            lvwRooms.SelectedIndexChanged += delegate { if (!rendering && lvwRooms.SelectedItems.Count == 1) Run(() => Select((Selection)lvwRooms.SelectedItems[0].Tag)); }; lvwRooms.DoubleClick += delegate { Run(EditRoom); };
            lvwPathPoints.SelectedIndexChanged += delegate { if (!rendering) Run(() => { if (lvwPathPoints.SelectedItems.Count > 0) Select((Selection)lvwPathPoints.SelectedItems[0].Tag); UpdateState(); }); };
            Wire(AddRoom, tsbAddRoom); Wire(EditRoom, tsbEditRoom); Wire(RemoveRoom, tsbRemoveRoom); Wire(() => FrameSelection(false), tsbLocateRoom);
            ofdLayout.Filter = "Room layout (*.lyt)|*.lyt"; Wire(() => { RequireWritable(); CommitPending(); if (ofdLayout.ShowDialog(this) == DialogResult.OK) { Document.ImportLayout(File.ReadAllBytes(ofdLayout.FileName)); RefreshDocument(); Log("Imported layout. Existing ARE-only room metadata was retained; review room validation."); } }, tsbImportLayout);
            ofdVisibility.Filter = "Room visibility (*.vis)|*.vis"; Wire(() => { RequireWritable(); CommitPending(); if (ofdVisibility.ShowDialog(this) == DialogResult.OK) { Document.PutResource(ArchiveResource.FromFileName(Document.ResRef + ".vis", File.ReadAllBytes(ofdVisibility.FileName)), true); RefreshDocument(); } }, tsbImportVisibility);
            clbVisibleRooms.ItemCheck += delegate(object sender, ItemCheckEventArgs e) { if (!rendering && Writable && selection != null && selection.Type == "room") { string room = selection.Name, target = Convert.ToString(clbVisibleRooms.Items[e.Index]); try { CommitPending(); Document.EditVisibility(graph => { graph.AddRoom(room); graph.AddRoom(target); graph.SetVisible(room, target, e.NewValue == CheckState.Checked); }); UpdateState(); } catch (Exception error) { e.NewValue = e.CurrentValue; Report(error); } } };
            btnCheckVisibleRooms.Click += delegate { Run(() => SetAllVisible(true)); }; btnClearVisibleRooms.Click += delegate { Run(() => SetAllVisible(false)); };
            Wire(AddPathPoint, tsbAddPathPoint); Wire(RemovePathPoint, tsbRemovePathPoint); Wire(() => ConnectPoints(true), tsbConnectPathPoints); Wire(() => ConnectPoints(false), tsbDisconnectPathPoints);
            tsbConnectPathPoints.ToolTipText = "Connect each selected point to every other selected point (both directions)."; tsbDisconnectPathPoints.ToolTipText = "Remove connections between the selected points (both directions).";
            Wire(OpenWalkmesh, tsbOpenWalkmesh); lvwWalkmeshes.DoubleClick += delegate { Run(OpenWalkmesh); }; Wire(() => { if (lvwWalkmeshes.SelectedItems.Count == 0) return; selection = new Selection { Type = "room", Name = Path.GetFileNameWithoutExtension(Convert.ToString(lvwWalkmeshes.SelectedItems[0].Tag)) }; FrameSelection(false); }, tsbLocateWalkmesh);
            ofdWalkmesh.Filter = "Area walkmesh (*.wok)|*.wok"; Wire(() => { RequireWritable(); CommitPending(); if (ofdWalkmesh.ShowDialog(this) != DialogResult.OK) return; string name = Path.GetFileName(ofdWalkmesh.FileName); byte[] bytes = File.ReadAllBytes(ofdWalkmesh.FileName); new AreaWalkmesh(name, bytes, null); if (Document.Resources.Find(name) != null && !ConfirmAction("Replace " + name + " in this area buffer?")) return; Document.PutResource(ArchiveResource.FromFileName(name, bytes), true); RefreshDocument(); }, tsbImportWalkmesh);
        }
        private string[] RoomNames()
        { var model = Document.ReadAre(); return Document.ReadLayout().Rooms.Select(room => room.Name).Union(AreaDocument.RoomMetadata(model, false).structIndices.Cast<int>().Select(index => { var field = model.FindStructureField(model.GetStructureAt(index), "RoomName"); return field == null ? "" : Convert.ToString(field.value); }), StringComparer.OrdinalIgnoreCase).Where(name => name.Length > 0).ToArray(); }
        private void RefreshRoomsAndPaths()
        {
            lvwRooms.Items.Clear(); var layout = Document.ReadLayout(); var model = Document.ReadAre(); foreach (string name in RoomNames()) { var room = layout.Rooms.FirstOrDefault(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); var row = new ListViewItem(new[] { name, room == null ? "—" : F(room.X), room == null ? "—" : F(room.Y), room == null ? "—" : F(room.Z), Document.FindResource(name + ".mdl") == null ? "Missing" : "Found", Document.FindResource(name + ".wok") == null ? "Missing" : "Found", AreaDocument.RoomStructure(model, name) < 0 ? "Missing ARE metadata" : room == null ? "Missing LYT placement" : "ARE + LYT" }) { Tag = new Selection { Type = "room", Name = name } }; lvwRooms.Items.Add(row); row.Selected = selection != null && selection.Type == "room" && selection.Name.Equals(name, StringComparison.OrdinalIgnoreCase); }
            var selectedPoints = lvwPathPoints.SelectedItems.Cast<ListViewItem>().Select(row => ((Selection)row.Tag).Index).ToArray(); lvwPathPoints.Items.Clear(); using (var graph = Document.ReadPaths()) { var connections = graph.Connections; foreach (var point in graph.Points) { var row = new ListViewItem(new[] { point.Index.ToString(), F(point.X), F(point.Y), String.Join(", ", connections.Where(edge => edge.Source == point.Index).Select(edge => edge.Destination)) }) { Tag = new Selection { Type = "path", Index = point.Index } }; lvwPathPoints.Items.Add(row); row.Selected = selectedPoints.Contains(point.Index) || selection != null && selection.Type == "path" && selection.Index == point.Index; } } LoadVisibleRooms();
        }
        private void LoadVisibleRooms()
        { bool old = rendering; rendering = true; try { clbVisibleRooms.Items.Clear(); if (selection == null || selection.Type != "room") return; var graph = Document.ReadVisibility(); var visible = graph.Rooms.Contains(selection.Name, StringComparer.OrdinalIgnoreCase) ? graph.VisibleFrom(selection.Name) : new List<string>().AsReadOnly(); foreach (string name in RoomNames().Where(name => !name.Equals(selection.Name, StringComparison.OrdinalIgnoreCase))) clbVisibleRooms.Items.Add(name, visible.Contains(name, StringComparer.OrdinalIgnoreCase)); } finally { rendering = old; } }
        private void SetAllVisible(bool visible)
        { RequireWritable(); CommitPending(); if (selection == null || selection.Type != "room") return; string room = selection.Name; var others = RoomNames().Where(name => !name.Equals(room, StringComparison.OrdinalIgnoreCase)).ToArray(); Document.EditVisibility(graph => { graph.AddRoom(room); foreach (string other in others) { graph.AddRoom(other); graph.SetVisible(room, other, visible); } }); LoadVisibleRooms(); UpdateState(); }
        private void AddRoom() { RequireWritable(); CommitPending(); string name = RequestText("Room model ResRef (provide matching MDL/MDX/WOK separately)", "newroom"); if (name == null) return; Document.AddRoom(name.Trim(), (float)centerX, (float)centerY, 0); selection = new Selection { Type = "room", Name = name.Trim() }; RefreshDocument(); }
        private void EditRoom()
        { if (selection == null || selection.Type != "room") return; if (!Writable) { tabProperties.SelectedTab = tpgSelection; return; } CommitPending(); string name = RequestText("Room model ResRef (updates ARE, LYT and VIS; model files keep their names)", selection.Name); if (name == null) return; var room = Document.ReadLayout().Rooms.FirstOrDefault(item => item.Name.Equals(selection.Name, StringComparison.OrdinalIgnoreCase)); if (room == null) throw new InvalidOperationException("This ARE room has no LYT placement. Import a complete layout first."); Document.UpdateRoom(selection.Name, name.Trim(), room.X, room.Y, room.Z); selection.Name = name.Trim(); RefreshDocument(); }
        private void RemoveRoom() { RequireWritable(); CommitPending(); if (selection == null || selection.Type != "room") return; if (!ConfirmAction("Remove " + selection.Name + " from ARE, LYT and VIS? Shared model and WOK resources remain.")) return; Document.RemoveRoom(selection.Name); selection = null; RefreshDocument(); }
        private int FieldSelectedPathCount() { return lvwPathPoints.SelectedItems.Count; }
        private void AddPathPoint() { RequireWritable(); CommitPending(); int index = -1; Document.EditPaths(graph => index = graph.AddPoint((float)centerX, (float)centerY)); selection = new Selection { Type = "path", Index = index }; RefreshDocument(); }
        private void RemovePathPoint() { RequireWritable(); CommitPending(); if (selection == null || selection.Type != "path") return; if (!ConfirmAction("Remove path point " + selection.Index + " and its incoming/outgoing connections?")) return; Document.EditPaths(graph => graph.RemovePoint(selection.Index)); selection = null; RefreshDocument(); }
        private void ConnectPoints(bool connect)
        { RequireWritable(); CommitPending(); int[] points = lvwPathPoints.SelectedItems.Cast<ListViewItem>().Select(row => ((Selection)row.Tag).Index).Distinct().ToArray(); if (points.Length < 2) throw new InvalidOperationException("Select at least two path points using Ctrl or Shift."); Document.EditPaths(graph => { foreach (int from in points) foreach (int to in points) if (from != to) { if (connect) graph.Connect(from, to); else graph.Disconnect(from, to); } }); RefreshDocument(); }
        private void OpenWalkmesh() { if (lvwWalkmeshes.SelectedItems.Count == 0) return; CommitPending(); OpenAsset(Convert.ToString(lvwWalkmeshes.SelectedItems[0].Tag)); }
    }
}
