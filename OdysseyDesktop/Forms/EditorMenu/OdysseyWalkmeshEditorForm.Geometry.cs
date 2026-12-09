// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Walkmesh;
using Odyssey.Classes.Systems.Walkmesh;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyWalkmeshEditorForm
    {
        [TypeConverter(typeof(ExpandableObjectConverter))]
        private sealed class VertexView { public float X { get; set; } public float Y { get; set; } public float Z { get; set; } public override string ToString() { return X + ", " + Y + ", " + Z; } }
        private sealed class FaceView { public int A { get; set; } public int B { get; set; } public int C { get; set; } public int Material { get; set; } public int Transition0 { get; set; } public int Transition1 { get; set; } public int Transition2 { get; set; } }
        private sealed class EdgeView { [ReadOnly(true)] public int Start { get; set; } [ReadOnly(true)] public int End { get; set; } [ReadOnly(true)] public int Adjacent { get; set; } public int Transition { get; set; } }
        private sealed class HeaderView { [ReadOnly(true)] public int Type { get; set; } public float PositionX { get; set; } public float PositionY { get; set; } public float PositionZ { get; set; } public VertexView RelativeHook1 { get; set; } public VertexView RelativeHook2 { get; set; } public VertexView AbsoluteHook1 { get; set; } public VertexView AbsoluteHook2 { get; set; } }
        private static VertexView HookView(clsBWM.vert value) { return new VertexView { X = value.x, Y = value.y, Z = value.z }; }
        private static clsBWM.vert HookValue(VertexView value) { if (value == null) throw new ArgumentException("A hook must contain finite X, Y and Z coordinates."); return new clsBWM.vert(value.X, value.Y, value.Z); }
        private void InitializeGeometry()
        {
            ConfigureList(lvwVertices, "Index", "X", "Y", "Z"); ConfigureList(lvwFaces, "Index", "A", "B", "C", "Material", "Walkability"); ConfigureList(lvwEdges, "Edge", "From", "To", "Adjacent", "Transition"); ConfigureList(lvwAdjacency, "Face", "Edge 0", "Edge 1", "Edge 2");
            lvwVertices.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) { var v = geometry.Vertices[e.ItemIndex]; e.Item = new ListViewItem(new[] { e.ItemIndex.ToString(), F(v.x), F(v.y), F(v.z) }); };
            lvwFaces.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) { var f = geometry.Faces[e.ItemIndex]; e.Item = new ListViewItem(new[] { e.ItemIndex.ToString(), f.A.ToString(), f.B.ToString(), f.C.ToString(), f.Material.ToString(), Walkability(f.Material) }); };
            lvwEdges.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) { var edge = edges[e.ItemIndex]; e.Item = new ListViewItem(new[] { edge.Index.ToString(), edge.Start.ToString(), edge.End.ToString(), edge.Adjacent == -2 ? "No navigation row" : edge.Adjacent == -1 ? "Boundary" : edge.Adjacent.ToString(), edge.Transition < 0 ? "None" : edge.Transition.ToString() }); };
            lvwAdjacency.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) { int i = e.ItemIndex; e.Item = new ListViewItem(new[] { i.ToString(), edges[i * 3].Adjacent.ToString(), edges[i * 3 + 1].Adjacent.ToString(), edges[i * 3 + 2].Adjacent.ToString() }); };
            foreach (var pair in new[] { Tuple.Create(lvwVertices, "Vertex"), Tuple.Create(lvwFaces, "Face"), Tuple.Create(lvwEdges, "Edge"), Tuple.Create(lvwAdjacency, "Face") }) { var list = pair.Item1; string mode = pair.Item2; list.VirtualMode = true; list.SelectedIndexChanged += delegate { if (rendering || list.SelectedIndices.Count == 0) return; Run(() => { selectionMode = mode; selected.Clear(); selected.UnionWith(list.SelectedIndices.Cast<int>()); RefreshSelection(); UpdateState(); }); }; list.DoubleClick += delegate { tabProperties.SelectedTab = tpgProperties; }; }
            tvwWalkmesh.AfterSelect += delegate { if (rendering || tvwWalkmesh.SelectedNode == null) return; var tag = tvwWalkmesh.SelectedNode.Tag as Tuple<string, int>; if (tag != null) { SetSelectionMode(tag.Item1); selected.Clear(); if (tag.Item2 >= 0) selected.Add(tag.Item2); RefreshSelection(); UpdateState(); } };
            prgProperties.PropertyValueChanged += delegate { Run(ApplyProperty); };
            Wire(AddVertex, mnuGeometryAddVertex); Wire(CreateFace, mnuGeometryCreateFace); Wire(WeldVertices, mnuGeometryWeldVertices);
            Wire(() => { int edge = OneEdge(); Mutate(model => model.SplitEdge(edge / 3, edge % 3), true); }, mnuGeometrySplitEdge);
            Wire(() => { int edge = OneEdge(); Mutate(model => model.FlipEdge(edge / 3, edge % 3), true); }, mnuGeometryFlipEdge);
            Wire(() => { int[] faces = SelectedFaces(); if (faces.Length == 0) throw new InvalidOperationException("Select one or more faces."); Mutate(model => { foreach (int index in faces) model.FlipFace(index); }, true); }, mnuGeometryFlipFace);
            foreach (var number in new[] { nudPositionX, nudPositionY, nudPositionZ, nudRotationX, nudRotationY, nudRotationZ, nudScaleX, nudScaleY, nudScaleZ }) { number.Minimum = -1000000000; number.Maximum = 1000000000; number.DecimalPlaces = 6; }
            grpPosition.Text = "Translation"; cboTransformSpace.Items.Clear(); cboTransformSpace.Items.AddRange(new object[] { "World origin", "Stored mesh position", "Selection centre" }); cboTransformSpace.SelectedIndex = 2;
            btnApplyTransform.Click += delegate { Run(ApplyTransform); }; btnResetTransform.Click += delegate { ResetTransform(); };
            nudScaleX.ValueChanged += delegate { if (!rendering && chkUniformScale.Checked) { nudScaleY.Value = nudScaleX.Value; nudScaleZ.Value = nudScaleX.Value; } }; chkUniformScale.CheckedChanged += delegate { if (chkUniformScale.Checked) { nudScaleY.Value = nudScaleX.Value; nudScaleZ.Value = nudScaleX.Value; } }; ResetTransform();
        }
        private static void ConfigureList(ListView list, params string[] columns) { list.Columns.Clear(); foreach (string text in columns) list.Columns.Add(text, text.Length > 9 ? 150 : 95); list.View = View.Details; list.FullRowSelect = true; list.HideSelection = false; list.MultiSelect = true; }
        private void RefreshLists()
        {
            lvwVertices.VirtualListSize = geometry.Vertices.Count; lvwFaces.VirtualListSize = lvwAdjacency.VirtualListSize = geometry.Faces.Count; lvwEdges.VirtualListSize = edges.Length;
            foreach (var list in new[] { lvwVertices, lvwFaces, lvwEdges, lvwAdjacency }) list.Invalidate();
        }
        private void RefreshTree()
        {
            tvwWalkmesh.BeginUpdate(); try { tvwWalkmesh.Nodes.Clear(); var root = tvwWalkmesh.Nodes.Add(Document.Name); root.Tag = Tuple.Create("Object", 0); var vertices = root.Nodes.Add("Vertices (" + geometry.Vertices.Count + ")"); vertices.Tag = Tuple.Create("Vertex", -1); var faces = root.Nodes.Add("Faces (" + geometry.Faces.Count + ")"); faces.Tag = Tuple.Create("Face", -1); var group = root.Nodes.Add("Directed edges (" + edges.Length + ")"); group.Tag = Tuple.Create("Edge", -1);
                // Detailed selection is virtualised by the lists; keep the tree bounded on large room meshes.
                for (int i = 0; i < Math.Min(200, geometry.Vertices.Count); i++) vertices.Nodes.Add("Vertex " + i).Tag = Tuple.Create("Vertex", i); for (int i = 0; i < Math.Min(200, geometry.Faces.Count); i++) faces.Nodes.Add("Face " + i).Tag = Tuple.Create("Face", i); root.Expand();
            } finally { tvwWalkmesh.EndUpdate(); }
        }
        private void RefreshSelection()
        {
            if (geometry == null) return; bool old = rendering; rendering = true; try {
                radObject.Checked = selectionMode == "Object"; radVertex.Checked = selectionMode == "Vertex"; radEdge.Checked = selectionMode == "Edge"; radFace.Checked = selectionMode == "Face";
                if (selected.Count == 1 && selectionMode == "Vertex") { var v = geometry.Vertices[selected.First()]; prgProperties.SelectedObject = new VertexView { X = v.x, Y = v.y, Z = v.z }; }
                else if (selected.Count == 1 && selectionMode == "Face") { var f = geometry.Faces[selected.First()]; prgProperties.SelectedObject = new FaceView { A = f.A, B = f.B, C = f.C, Material = f.Material, Transition0 = f.Transition0, Transition1 = f.Transition1, Transition2 = f.Transition2 }; }
                else if (selected.Count == 1 && selectionMode == "Edge") { var e = edges[selected.First()]; prgProperties.SelectedObject = new EdgeView { Start = e.Start, End = e.End, Adjacent = e.Adjacent, Transition = e.Transition }; }
                else if (selectionMode == "Object") prgProperties.SelectedObject = new HeaderView { Type = geometry.Kind, PositionX = geometry.Position.x, PositionY = geometry.Position.y, PositionZ = geometry.Position.z, RelativeHook1 = HookView(geometry.Hooks[0]), RelativeHook2 = HookView(geometry.Hooks[1]), AbsoluteHook1 = HookView(geometry.Hooks[2]), AbsoluteHook2 = HookView(geometry.Hooks[3]) };
                else prgProperties.SelectedObject = new { Selection = selectionMode, Count = selected.Count, Note = "Select one element for properties; Transform applies to the whole selection." };
                foreach (var pair in new[] { Tuple.Create(lvwVertices, "Vertex"), Tuple.Create(lvwFaces, "Face"), Tuple.Create(lvwEdges, "Edge"), Tuple.Create(lvwAdjacency, "Face") }) { pair.Item1.SelectedIndices.Clear(); if (selectionMode == pair.Item2) foreach (int index in selected) pair.Item1.SelectedIndices.Add(index); }
            } finally { rendering = old; } pnlViewport.Invalidate();
        }
        private void ApplyProperty()
        {
            RequireWritable(); int index = selected.Count == 1 ? selected.First() : -1; object view = prgProperties.SelectedObject;
            try { var vertex = view as VertexView; var face = view as FaceView; var edge = view as EdgeView; var header = view as HeaderView;
                if (vertex != null) Mutate(model => model.Vertices[index] = new clsBWM.vert(vertex.X, vertex.Y, vertex.Z), false);
                else if (face != null) Mutate(model => { var f = model.Faces[index]; f.A = face.A; f.B = face.B; f.C = face.C; f.Material = face.Material; f.Transition0 = face.Transition0; f.Transition1 = face.Transition1; f.Transition2 = face.Transition2; }, true);
                else if (edge != null) Mutate(model => model.Faces[index / 3].SetTransition(index % 3, edge.Transition), true);
                else if (header != null) Mutate(model => { model.Position = new clsBWM.vert(header.PositionX, header.PositionY, header.PositionZ); model.Hooks[0] = HookValue(header.RelativeHook1); model.Hooks[1] = HookValue(header.RelativeHook2); model.Hooks[2] = HookValue(header.AbsoluteHook1); model.Hooks[3] = HookValue(header.AbsoluteHook2); }, false);
            } finally { RefreshSelection(); }
        }
        private void Mutate(Action<WalkmeshGeometry> edit, bool topology) { RequireWritable(); Document.Apply(edit); if (topology) selected.Clear(); RefreshDocument(); }
        private void AddVertex()
        { RequireWritable(); string text = RequestText("Vertex X, Y, Z (invariant decimal numbers)", "0, 0, 0"); if (text == null) return; var xyz = ParseNumbers(text, 3); int index = -1; Mutate(model => index = model.AddVertex(xyz[0], xyz[1], xyz[2]), true); SetSelectionMode("Vertex"); selected.Add(index); RefreshSelection(); }
        private void CreateFace()
        {
            RequireWritable(); int[] vertices = selectionMode == "Vertex" ? selected.OrderBy(index => index).ToArray() : new int[0]; string text = RequestText("Triangle vertex indices A, B, C (counter-clockwise for upward-facing floor)", vertices.Length == 3 ? String.Join(", ", vertices) : "0, 1, 2"); if (text == null) return; string[] values = text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); if (values.Length != 3) throw new ArgumentException("Enter three vertex indices."); int a = Int32.Parse(values[0], CultureInfo.InvariantCulture), b = Int32.Parse(values[1], CultureInfo.InvariantCulture), c = Int32.Parse(values[2], CultureInfo.InvariantCulture); int material = SelectedMaterial(); Mutate(model => model.AddFace(a, b, c, material), true);
        }
        private void DeleteSelection()
        { RequireWritable(); if (selected.Count == 0) return; if (!ConfirmAction("Delete the selected " + selectionMode.ToLowerInvariant() + " elements? Deleting vertices or edges also removes their incident faces.")) return; if (selectionMode == "Object") Mutate(model => { model.Vertices.Clear(); model.Faces.Clear(); }, true); else if (selectionMode == "Vertex") { int[] vertices = SelectedVertices(); Mutate(model => model.DeleteVertices(vertices), true); } else { int[] faces = SelectedFaces(); Mutate(model => model.DeleteFaces(faces), true); } }
        private int OneEdge() { if (selectionMode != "Edge" || selected.Count != 1) throw new InvalidOperationException("Select one directed edge."); return selected.First(); }
        private void WeldVertices()
        { RequireWritable(); int[] indices = SelectedVertices(); if (indices.Length < 2) throw new InvalidOperationException("Select at least two vertices."); string text = RequestText("Weld tolerance from the first selected vertex (0 matches identical positions)", "0"); if (text == null) return; int count = 0; Mutate(model => count = model.Weld(indices, Single.Parse(text, CultureInfo.InvariantCulture)), true); Log("Welded " + count + " vertices."); }
        private static float[] ParseNumbers(string text, int count) { string[] parts = text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); if (parts.Length != count) throw new ArgumentException("Enter " + count + " comma-separated numbers."); return parts.Select(part => Single.Parse(part, CultureInfo.InvariantCulture)).ToArray(); }
        private static string F(float number) { return number.ToString("R", CultureInfo.InvariantCulture); }
        private void ResetTransform() { nudPositionX.Value = nudPositionY.Value = nudPositionZ.Value = nudRotationX.Value = nudRotationY.Value = nudRotationZ.Value = 0; nudScaleX.Value = nudScaleY.Value = nudScaleZ.Value = 1; }
        private void ApplyTransform()
        {
            RequireWritable(); int[] indices = SelectedVertices(); if (indices.Length == 0) throw new InvalidOperationException("Select geometry before applying a transform."); var pivot = new clsBWM.vert();
            if (cboTransformSpace.SelectedIndex == 1) pivot = geometry.Position; else if (cboTransformSpace.SelectedIndex == 2) pivot = new clsBWM.vert((float)indices.Average(index => (double)geometry.Vertices[index].x), (float)indices.Average(index => (double)geometry.Vertices[index].y), (float)indices.Average(index => (double)geometry.Vertices[index].z));
            var translation = new clsBWM.vert((float)nudPositionX.Value, (float)nudPositionY.Value, (float)nudPositionZ.Value); var rotation = new clsBWM.vert((float)nudRotationX.Value, (float)nudRotationY.Value, (float)nudRotationZ.Value); var scale = new clsBWM.vert((float)nudScaleX.Value, (float)nudScaleY.Value, (float)nudScaleZ.Value);
            Mutate(model => { model.Transform(indices, pivot, translation, rotation, scale); if (chkSnapToGrid.Checked) { float step = (float)nudGridSpacing.Value; foreach (int index in indices) { var v = model.Vertices[index]; model.Vertices[index] = new clsBWM.vert((float)Math.Round(v.x / step) * step, (float)Math.Round(v.y / step) * step, (float)Math.Round(v.z / step) * step); } } }, false); ResetTransform();
        }
        private void SelectConnected()
        {
            var vertices = new HashSet<int>(SelectedVertices()); if (vertices.Count == 0) return; var incident = new Dictionary<int, List<int>>(); for (int i = 0; i < geometry.Faces.Count; i++) foreach (int v in new[] { geometry.Faces[i].A, geometry.Faces[i].B, geometry.Faces[i].C }) { List<int> faces; if (!incident.TryGetValue(v, out faces)) incident[v] = faces = new List<int>(); faces.Add(i); }
            var visitedFaces = new HashSet<int>(); var queue = new Queue<int>(vertices); while (queue.Count > 0) { int v = queue.Dequeue(); List<int> adjacent; if (!incident.TryGetValue(v, out adjacent)) continue; foreach (int index in adjacent) if (visitedFaces.Add(index)) { var f = geometry.Faces[index]; foreach (int next in new[] { f.A, f.B, f.C }) if (vertices.Add(next)) queue.Enqueue(next); } }
            selected.Clear(); if (selectionMode == "Vertex") selected.UnionWith(vertices); else if (selectionMode == "Face") selected.UnionWith(visitedFaces); else if (selectionMode == "Edge") selected.UnionWith(visitedFaces.SelectMany(index => new[] { index * 3, index * 3 + 1, index * 3 + 2 })); else selected.Add(0); RefreshSelection(); UpdateState();
        }
    }
}
