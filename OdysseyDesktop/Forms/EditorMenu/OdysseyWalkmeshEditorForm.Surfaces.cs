// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.TwoDA;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyWalkmeshEditorForm
    {
        private sealed class Surface { internal int Id; internal string Label; public override string ToString() { return Id + " — " + Label; } }
        private byte[] surfaceBytes;
        private readonly List<Tuple<string, string>> validation = new List<Tuple<string, string>>();
        private void InitializeSurfaces()
        {
            cboSurfaceMaterial.Items.Clear(); cboSurfaceMaterial.DropDownStyle = ComboBoxStyle.DropDownList; cboSurfaceMaterial.SelectedIndexChanged += delegate { if (!rendering) RefreshSurface(); };
            txtMaterialID.ReadOnly = txtWalkability.ReadOnly = true; btnAssignMaterial.Click += delegate { Run(AssignMaterial); }; btnSelectByMaterial.Click += delegate { Run(SelectByMaterial); }; btnMaterialReference.Click += delegate { Run(MaterialReference); };
            Wire(AssignMaterial, mnuSurfaceAssignMaterial); Wire(() => SelectWalkability(true), mnuSurfaceSelectWalkable); Wire(() => SelectWalkability(false), mnuSurfaceSelectNonWalkable); Wire(MaterialReference, mnuSurfaceMaterialReference);
            ConfigureList(lvwValidation, "Severity", "Explanation"); lvwValidation.Columns[1].Width = 900;
        }
        private void LoadSurfaces()
        {
            if (Document == null) return; surfaceBytes = null; bool old = rendering; rendering = true; try { cboSurfaceMaterial.Items.Clear();
                if (session != null && Document.GameIndex >= 0 && session.App.GetGame(Document.GameIndex).IsAvailable) surfaceBytes = session.App.Resources.GetGameResource(Document.GameIndex, "surfacemat", "2da");
                if (surfaceBytes != null) { Document.SetSurfaceTable(surfaceBytes); using (var table = TwoDaDocument.Load(surfaceBytes, "surfacemat.2da", Document.GameIndex, true)) for (int i = 0; i < table.Editor.RowCount; i++) { int id = Int32.Parse(table.Editor.GetRowLabel(i), CultureInfo.InvariantCulture); string label = table.Editor.Table.Columns.Contains("label") ? Convert.ToString(table.Editor.Table.Rows[i]["label"]) : "Material " + id; cboSurfaceMaterial.Items.Add(new Surface { Id = id, Label = label }); } }
                else foreach (int id in Document.ReadGeometry().Faces.Select(face => face.Material).Distinct().OrderBy(id => id)) cboSurfaceMaterial.Items.Add(new Surface { Id = id, Label = "Original resource material" });
                if (cboSurfaceMaterial.Items.Count > 0) cboSurfaceMaterial.SelectedIndex = 0;
            } finally { rendering = old; } RefreshSurface();
        }
        private int SelectedMaterial() { var surface = cboSurfaceMaterial.SelectedItem as Surface; if (surface == null) { string value = RequestText("Surface material row ID (configure the game's surfacemat.2da for area navigation)", "10"); if (value == null) throw new OperationCanceledException("Material selection cancelled."); return Int32.Parse(value, CultureInfo.InvariantCulture); } return surface.Id; }
        private string Walkability(int id) { bool? value = Document.IsWalkable(id); return !value.HasValue ? "Unknown" : value.Value ? "Walkable" : "Non-walkable"; }
        private static Color SurfaceColour(int id) { return Color.FromArgb(65 + (int)((uint)id * 67 % 160), 65 + (int)((uint)id * 101 % 160), 65 + (int)((uint)id * 137 % 160)); }
        private void RefreshSurface() { var surface = cboSurfaceMaterial.SelectedItem as Surface; txtMaterialID.Text = surface == null ? "" : surface.Id.ToString(); txtWalkability.Text = surface == null ? "No surface table" : Walkability(surface.Id); pnlSurfaceColour.BackColor = surface == null ? Color.Gray : SurfaceColour(surface.Id); lblSurfaceDescription.Text = surfaceBytes == null ? "Configure the selected game for its material table. Existing adjacency can identify some original material IDs; other IDs remain unknown." : "Material IDs and walkability come from this game's surfacemat.2da. Preview colours are editor colours."; }
        private void AssignMaterial() { RequireWritable(); int[] faces = SelectedFaces(); if (faces.Length == 0) throw new InvalidOperationException("Select one or more faces (or the whole object)."); int material = SelectedMaterial(); Mutate(model => { foreach (int index in faces) model.Faces[index].Material = material; }, true); }
        private void SelectByMaterial() { int material = SelectedMaterial(); SetSelectionMode("Face"); selected.Clear(); selected.UnionWith(Enumerable.Range(0, geometry.Faces.Count).Where(index => geometry.Faces[index].Material == material)); RefreshSelection(); UpdateState(); }
        private void SelectWalkability(bool walkable) { SetSelectionMode("Face"); selected.Clear(); selected.UnionWith(Enumerable.Range(0, geometry.Faces.Count).Where(index => Document.IsWalkable(geometry.Faces[index].Material) == walkable)); RefreshSelection(); UpdateState(); }
        private void MaterialReference() { if (surfaceBytes == null) throw new InvalidOperationException("Configure the matching game to open its surfacemat.2da reference."); EmbeddedResourceEditor.Open(this, session, "surfacemat.2da", surfaceBytes, Document.GameIndex, true, null); }
        private void Rebuild() { RequireWritable(); Document.Rebuild(); selected.Clear(); RefreshDocument(); ValidateMesh(); Log("Rebuilt face normals/planes, AABB and applicable area adjacency, boundaries and perimeters. Transitions were retained or invalid edits refused."); }
        private void ValidateMesh()
        { var report = Document.Validate(); validation.Clear(); foreach (string text in report.Errors) validation.Add(Tuple.Create("Error", text)); foreach (string text in report.Warnings) validation.Add(Tuple.Create("Warning", text)); foreach (string text in report.SkippedChecks) validation.Add(Tuple.Create("Not checked", text)); foreach (string text in report.Checks) validation.Add(Tuple.Create("Checked", text)); foreach (string text in report.Notes) validation.Add(Tuple.Create("Note", text)); RefreshValidation(); tabDiagnostics.SelectedTab = tpgValidation; }
        private void RefreshValidation() { lvwValidation.Items.Clear(); foreach (var row in validation) lvwValidation.Items.Add(new ListViewItem(new[] { row.Item1, row.Item2 })); stlErrorCount.Text = validation.Count(row => row.Item1 == "Error") + " errors"; }
        private void ExportReport() { ValidateMesh(); if (sfdValidationReport.ShowDialog(this) == DialogResult.OK) WriteText(sfdValidationReport.FileName, Document.Name + Environment.NewLine + String.Join(Environment.NewLine, validation.Select(row => row.Item1 + ": " + row.Item2))); }
        private void FindDegenerate() { SetSelectionMode("Face"); selected.Clear(); selected.UnionWith(geometry.DegenerateFaces()); RefreshSelection(); Log("Found " + selected.Count + " zero-area triangles."); }
        private void FindDuplicates() { SetSelectionMode("Vertex"); selected.Clear(); foreach (var group in geometry.Vertices.Select((vertex, index) => new { vertex, index }).GroupBy(item => item.vertex).Where(group => group.Count() > 1)) selected.UnionWith(group.Select(item => item.index)); RefreshSelection(); Log("Found " + selected.Count + " vertices at exactly repeated coordinates. Equal positions can represent intentional separate seams; welding is explicit."); }
        private void FindOpenEdges() { SetSelectionMode("Edge"); selected.Clear(); selected.UnionWith(edges.Where(edge => edge.Adjacent == -1).Select(edge => edge.Index)); RefreshSelection(); Log("Selected " + selected.Count + " stored open navigation edges. Boundary edges can be intentional."); }
        private void FindInvalidAdjacency() { ValidateMesh(); SetSelectionMode("Edge"); selected.Clear(); foreach (var edge in edges) if (edge.Adjacent < -2 || edge.Adjacent >= edges.Length || edge.Adjacent >= 0 && (edges[edge.Adjacent].Adjacent != edge.Index || edge.Adjacent / 3 == edge.Index / 3)) selected.Add(edge.Index); RefreshSelection(); Log("Selected " + selected.Count + " edges with invalid adjacency indices/reciprocity. Validation also checks shared geometry."); }
        private void InitializeLayout()
        {
            tpgTransform.AutoScroll = tpgDisplay.AutoScroll = tpgSurface.AutoScroll = true; tpgTransform.AutoScrollMinSize = new Size(225, 465); tpgDisplay.AutoScrollMinSize = new Size(225, 450); nudGridSpacing.Minimum = .001m; nudGridSpacing.Maximum = 1000000; if (nudGridSpacing.Value < .001m) nudGridSpacing.Value = 1;
            lblSurfaceDescription.AutoSize = false; lblSurfaceDescription.Height = 95;
            Action arrange = () => { int width = Math.Max(205, tpgSurface.ClientSize.Width - 24); foreach (Control control in new Control[] { cboSurfaceMaterial, pnlSurfaceColour, btnAssignMaterial, btnSelectByMaterial, btnMaterialReference, lblSurfaceDescription }) { control.Anchor = AnchorStyles.Left | AnchorStyles.Top; control.Width = width; } };
            tpgSurface.Resize += delegate { arrange(); }; tabProperties.SelectedIndexChanged += delegate { arrange(); }; Shown += delegate { arrange(); }; arrange();
        }
    }
}
