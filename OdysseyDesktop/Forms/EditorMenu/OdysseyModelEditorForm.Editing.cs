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
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm
    {
        private string selectionMode = "Object";
        private readonly HashSet<int> selection = new HashSet<int>();
        private sealed class NodeView { public string Name { get; set; } public string Parent { get; set; } [ReadOnly(true)] public string Type { get; set; } public double PositionX { get; set; } public double PositionY { get; set; } public double PositionZ { get; set; } public double UniformScale { get; set; } }
        private sealed class ModelView { public string Name { get; set; } public string Supermodel { get; set; } public string Classification { get; set; } public double AnimationScale { get; set; } }
        private sealed class VertexView { public double X { get; set; } public double Y { get; set; } public double Z { get; set; } }
        private sealed class FaceView { public int A { get; set; } public int B { get; set; } public int C { get; set; } public int UvA { get; set; } public int UvB { get; set; } public int UvC { get; set; } public int SmoothingGroup { get; set; } public int Material { get; set; } }
        private void InitializeEditing()
        {
            Wire(() => { tabInspector.SelectedTab = tpgModel; }, mnuModelProperties, mnuModelClassification);
            Wire(() => { RequireWritable(); string value = RequestText("Supermodel resource name (NULL for none)", model.Supermodel); if (value != null) { ModelSourceEdit.Identifier(value); Edit(draft => draft.SetHeaderProperty("setsupermodel", model.Name + " " + value)); } }, mnuModelSupermodel);
            foreach (var pair in new[] { Tuple.Create(mnuModelAddDummy, "dummy"), Tuple.Create(mnuModelAddTrimesh, "trimesh"), Tuple.Create(mnuModelAddSkin, "skin"), Tuple.Create(mnuModelAddDangly, "danglymesh"), Tuple.Create(mnuModelAddAABB, "aabb"), Tuple.Create(mnuModelAddSaber, "lightsaber"), Tuple.Create(mnuModelAddLight, "light"), Tuple.Create(mnuModelAddEmitter, "emitter"), Tuple.Create(mnuModelAddReference, "reference") }) { string type = pair.Item2; Wire(() => AddNode(type), pair.Item1); }
            Wire(RenameNode, mnuModelRenameNode, mnuContextRename); Wire(ReparentNode, mnuModelReparentNode, mnuContextReparent); Wire(DuplicateNode, mnuEditDuplicate, mnuContextDuplicate);
            Wire(() => SetSelectionMode("Object"), mnuGeometryObject); Wire(() => SetSelectionMode("Vertex"), mnuGeometryVertex); Wire(() => SetSelectionMode("Edge"), mnuGeometryEdge); Wire(() => SetSelectionMode("Face"), mnuGeometryFace);
            Wire(Weld, mnuGeometryWeld); Wire(() => { var mesh = SelectedMesh(); var normals = ModelMeshAttributes.Normals(mesh); chkShowNormals.Checked = true; Log("Recalculated " + normals.Length + " face-corner preview normals. Binary compilation regenerates stored normals."); }, mnuGeometryNormals);
            Wire(() => { var tangents = ModelMeshAttributes.Tangents(SelectedMesh()); Log("Calculated " + tangents.Length + " face-corner tangents from UVs. Binary compilation regenerates derived tangent data."); foreach (var value in tangents.Take(12)) Log(F(value.X) + ", " + F(value.Y) + ", " + F(value.Z) + " / handedness " + F(value.W)); tabDiagnostics.SelectedTab = tpgOutput; }, mnuGeometryTangents);
            Wire(() => { Frame(false); ModelVector3 min, max; model.GetWorldBounds(out min, out max); Log("World bounds: " + V(min) + " to " + V(max)); }, mnuGeometryBounds);
            Wire(() => Edit(draft => draft.NormalizeSkinWeights(selectedNode)), mnuGeometrySkinWeights);
            mnuGeometry.DropDownItems.Add(new ToolStripSeparator()); mnuGeometry.DropDownItems.Add("Edit selected node source…", null, (sender, e) => Run(EditNodeSource));
            Wire(() => { tabInspector.SelectedTab = tpgProperties; }, mnuContextProperties); Wire(() => Frame(false), mnuContextFocus); Wire(() => { if (selectedNode >= 0) hiddenNodes.Add(selectedNode); pnlViewport.Invalidate(); }, mnuContextHide); Wire(() => { hiddenNodes.Clear(); foreach (int node in Enumerable.Range(0, model.NodeCount).Where(node => node != selectedNode)) hiddenNodes.Add(node); pnlViewport.Invalidate(); }, mnuContextIsolate); Wire(() => { hiddenNodes.Clear(); pnlViewport.Invalidate(); }, mnuContextShowAll);
            tvwModel.AfterSelect += delegate { if (!rendering && tvwModel.SelectedNode != null && tvwModel.SelectedNode.Tag is int) { selectedNode = (int)tvwModel.SelectedNode.Tag; selection.Clear(); RefreshSelection(); RefreshMaterials(); pnlViewport.Invalidate(); } };
            prgNodeProperties.PropertyValueChanged += delegate { Run(ApplyNodeProperties); };
            prgModelProperties.PropertyValueChanged += delegate { Run(() => { var value = (ModelView)prgModelProperties.SelectedObject; Edit(draft => { draft.RenameModel(value.Name); ModelSourceEdit.Identifier(value.Supermodel); draft.SetHeaderProperty("setsupermodel", value.Name + " " + value.Supermodel); ModelSourceEdit.Identifier(value.Classification); draft.SetHeaderProperty("classification", value.Classification); draft.SetHeaderProperty("setanimationscale", F(value.AnimationScale)); }); }); };
            foreach (var numeric in new[] { nudPositionX, nudPositionY, nudPositionZ, nudRotationX, nudRotationY, nudRotationZ, nudScaleX, nudScaleY, nudScaleZ }) { numeric.DecimalPlaces = 6; numeric.Minimum = -1000000; numeric.Maximum = 1000000; }
            cboTransformSpace.Items.Clear(); cboTransformSpace.Items.AddRange(new object[] { "Local node / vertices", "World mesh vertices" }); cboTransformSpace.SelectedIndex = 0;
            btnApplyTransform.Click += delegate { Run(ApplyTransform); }; btnResetTransform.Click += delegate { ResetTransform(); }; chkUniformScale.Checked = true;
            nudScaleX.ValueChanged += delegate { if (!rendering && chkUniformScale.Checked) nudScaleY.Value = nudScaleZ.Value = nudScaleX.Value; };
            ResetTransform();
            ConfigureList(lvwGeometry, "Node", "Type", "Vertices", "Faces", "Texture", "Renderable");
            ConfigureList(lvwSkeleton, "Node", "Name", "Parent", "Position", "Skin references"); ConfigureList(lvwControllers, "Animation / node", "Controller", "Preview", "Keys", "Source");
            ConfigureList(lvwValidation, "Severity", "Explanation"); lvwValidation.Columns[1].Width = 1000;
            foreach (var list in new[] { lvwGeometry, lvwSkeleton }) { list.SelectedIndexChanged += delegate { if (!rendering && list.SelectedItems.Count > 0) { selectedNode = (int)list.SelectedItems[0].Tag; selection.Clear(); RefreshSelection(); RefreshMaterials(); pnlViewport.Invalidate(); } }; list.DoubleClick += delegate { Run(EditNodeSource); }; }
            lvwControllers.DoubleClick += delegate { Run(EditAnimationSource); };
            lvwControllers.SelectedIndexChanged += delegate { if (!rendering && lvwControllers.SelectedItems.Count > 0 && lvwControllers.SelectedItems[0].Tag is string) Run(() => { preview.SelectAnimation((string)lvwControllers.SelectedItems[0].Tag); RefreshTimeline(); pnlViewport.Invalidate(); }); };
        }
        private static string F(double value) { if (Double.IsNaN(value) || Double.IsInfinity(value)) throw new ArgumentException("Use a finite value."); return value.ToString("R", CultureInfo.InvariantCulture); }
        private static string V(ModelVector3 value) { return F(value.X) + " " + F(value.Y) + " " + F(value.Z); }
        private static void ConfigureList(ListView list, params string[] names) { list.Columns.Clear(); foreach (string name in names) list.Columns.Add(name, name.Length > 12 ? 230 : 130); list.View = View.Details; list.FullRowSelect = true; list.HideSelection = false; }
        private ModelNode SelectedNode() { if (selectedNode < 0 || selectedNode >= model.NodeCount) throw new InvalidOperationException("Select a model node."); return model.Nodes[selectedNode]; }
        private ModelMesh SelectedMesh() { var mesh = SelectedNode().Mesh; if (mesh == null || !mesh.HasGeometry) throw new InvalidOperationException("Select a mesh with vertices and faces."); return mesh; }
        private void RefreshHierarchy()
        {
            if (model == null) return; bool old = rendering; rendering = true; tvwModel.BeginUpdate();
            try { tvwModel.Nodes.Clear(); string filter = txtNodeFilter.Text.Trim(); var entries = new Dictionary<int, TreeNode>(); for (int i = 0; i < model.NodeCount; i++) { var node = model.Nodes[i]; if (filter.Length > 0 && (node.Name + " " + node.NodeType).IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue; entries.Add(i, new TreeNode(node.Name + " [" + node.NodeType + "]") { Tag = i }); }
                foreach (var pair in entries) { int parent = model.Nodes[pair.Key].ParentIndex; TreeNode parentNode; if (parent >= 0 && entries.TryGetValue(parent, out parentNode)) parentNode.Nodes.Add(pair.Value); else tvwModel.Nodes.Add(pair.Value); } foreach (TreeNode root in tvwModel.Nodes) root.Expand(); TreeNode selected; if (entries.TryGetValue(selectedNode, out selected)) tvwModel.SelectedNode = selected;
            } finally { tvwModel.EndUpdate(); rendering = old; }
        }
        private void RefreshLists()
        {
            lvwGeometry.Items.Clear(); lvwSkeleton.Items.Clear(); for (int i = 0; i < model.NodeCount; i++) { var node = model.Nodes[i]; var mesh = node.Mesh; if (mesh != null) lvwGeometry.Items.Add(new ListViewItem(new[] { node.Name, node.NodeType, mesh.VertexCount.ToString(), mesh.FaceCount.ToString(), mesh.Bitmap, mesh.Render.ToString() }) { Tag = i }); int influences = model.Nodes.Where(value => value.Mesh != null).Sum(value => value.Mesh.SkinWeights.SelectMany(row => row).Count(weight => String.Equals(weight.BoneName, node.Name, StringComparison.OrdinalIgnoreCase))); lvwSkeleton.Items.Add(new ListViewItem(new[] { i.ToString(), node.Name, node.ParentName, V(node.LocalTransform.Position), influences.ToString() }) { Tag = i }); }
            lvwControllers.Items.Clear(); foreach (var clip in model.Animations) foreach (var track in clip.Tracks) lvwControllers.Items.Add(new ListViewItem(new[] { clip.Name + " / " + track.NodeName, track.TrackType.ToString(), "Transform preview", track.KeyframeCount.ToString(), "Local source" }) { Tag = clip.Name });
        }
        private void SetSelectionMode(string mode) { selectionMode = mode; selection.Clear(); mnuGeometryObject.Checked = mode == "Object"; mnuGeometryVertex.Checked = mode == "Vertex"; mnuGeometryEdge.Checked = mode == "Edge"; mnuGeometryFace.Checked = mode == "Face"; RefreshSelection(); stlStatus.Text = mode + " selection: click the viewport; Ctrl adds/removes."; pnlViewport.Invalidate(); }
        private void RefreshSelection()
        {
            if (model == null || selectedNode < 0) return; var node = SelectedNode(); var mesh = node.Mesh;
            selection.RemoveWhere(index => index < 0 || mesh == null || index >= (selectionMode == "Vertex" ? mesh.VertexCount : selectionMode == "Edge" ? mesh.FaceCount * 3 : mesh.FaceCount));
            if (selection.Count == 1 && selectionMode == "Vertex") { var value = mesh.Vertices[selection.First()]; prgNodeProperties.SelectedObject = new VertexView { X = value.X, Y = value.Y, Z = value.Z }; }
            else if (selection.Count == 1 && selectionMode == "Face") { var face = mesh.Faces[selection.First()]; prgNodeProperties.SelectedObject = new FaceView { A = face.VertexA, B = face.VertexB, C = face.VertexC, UvA = face.TextureA, UvB = face.TextureB, UvC = face.TextureC, SmoothingGroup = face.SmoothingGroup, Material = face.MaterialIndex }; }
            else prgNodeProperties.SelectedObject = new NodeView { Name = node.Name, Parent = node.ParentName, Type = node.NodeType, PositionX = node.LocalTransform.Position.X, PositionY = node.LocalTransform.Position.Y, PositionZ = node.LocalTransform.Position.Z, UniformScale = node.LocalTransform.Scale.X };
            prgModelProperties.SelectedObject = new ModelView { Name = model.Name, Supermodel = model.Supermodel, Classification = model.Classification, AnimationScale = model.AnimationScale }; UpdateState();
        }
        private void ApplyNodeProperties()
        {
            object value = prgNodeProperties.SelectedObject; try { if (value is NodeView) { var node = (NodeView)value; var prior = SelectedNode().LocalTransform; Edit(draft => { draft.RenameNode(selectedNode, node.Name); draft.ReparentNode(selectedNode, node.Parent); if (node.PositionX != prior.Position.X || node.PositionY != prior.Position.Y || node.PositionZ != prior.Position.Z || node.UniformScale != prior.Scale.X) draft.SetNodeTransform(selectedNode, new ModelTransform(new ModelVector3(node.PositionX, node.PositionY, node.PositionZ), prior.Rotation, node.UniformScale)); }); }
                else if (value is VertexView) { var vertex = (VertexView)value; int index = selection.First(); Edit(draft => { var rows = draft.GetNodeRows(selectedNode, "verts"); rows[index] = F(vertex.X) + " " + F(vertex.Y) + " " + F(vertex.Z); draft.SetNodeRows(selectedNode, "verts", rows); }); }
                else if (value is FaceView) { var face = (FaceView)value; int index = selection.First(); Edit(draft => { var rows = draft.GetNodeRows(selectedNode, "faces"); rows[index] = String.Join(" ", new[] { face.A, face.B, face.C, face.SmoothingGroup, face.UvA, face.UvB, face.UvC, face.Material }.Select(number => number.ToString(CultureInfo.InvariantCulture))); draft.SetNodeRows(selectedNode, "faces", rows); }); }
            } finally { RefreshSelection(); }
        }
        private void AddNode(string type)
        { RequireWritable(); string name = RequestText("New " + type + " node name", type + "01"); if (name == null) return; string parent = selectedNode >= 0 ? SelectedNode().Name : "NULL"; Edit(draft => draft.AddNode(type, name, parent)); selectedNode = model.FindNodeIndex(name); RefreshHierarchy(); RefreshSelection(); Log("Created " + type + " node. Add its geometry or specialized properties through Edit selected node source."); }
        private void RenameNode() { RequireWritable(); string value = RequestText("Rename selected node", SelectedNode().Name); if (value != null) Edit(draft => draft.RenameNode(selectedNode, value)); }
        private void ReparentNode() { RequireWritable(); string value = RequestText("Parent node name (NULL for root)", SelectedNode().ParentName); if (value != null) Edit(draft => draft.ReparentNode(selectedNode, value)); }
        private void EditNodeSource() { RequireWritable(); string value = RequestSource("Source for " + SelectedNode().Name, Document.ReadSource().GetNodeSource(selectedNode)); if (value != null) Edit(draft => draft.SetNodeSource(selectedNode, value)); }
        private void CopySelection()
        {
            if (selectionMode == "Object") clipboard = Document.ReadSource().CopyNodes(new[] { selectedNode });
            else { if (selection.Count == 0) throw new InvalidOperationException("Select geometry before copying."); int[] faces = selectionMode == "Face" ? selection.ToArray() : selectionMode == "Edge" ? selection.Select(index => index / 3).Distinct().ToArray() : new int[0]; clipboard = Document.ReadSource().CopyGeometry(selectedNode, SelectedVertices(), faces); }
            if (WriteClipboardText != null) WriteClipboardText(clipboard); Log(selectionMode == "Object" ? "Copied selected node subtree. Animation clips are separate assets." : "Copied selected geometry into a source-node fragment; edge selection includes its incident triangles.");
        }
        private void DuplicateNode() { RequireWritable(); string fragment = Document.ReadSource().CopyNodes(new[] { selectedNode }), parent = SelectedNode().ParentName; Edit(draft => draft.PasteNodes(fragment, parent)); }
        private void DeleteSelection()
        {
            RequireWritable(); if (selectionMode == "Object" || selection.Count == 0) { if (ConfirmAction("Delete this node subtree and its animation channels?")) Edit(draft => draft.DeleteNodes(new[] { selectedNode })); }
            else { var faces = selectionMode == "Face" ? selection.ToArray() : selectionMode == "Edge" ? selection.Select(index => index / 3).Distinct().ToArray() : SelectedMesh().Faces.Select((face, index) => new { face, index }).Where(item => selection.Contains(item.face.VertexA) || selection.Contains(item.face.VertexB) || selection.Contains(item.face.VertexC)).Select(item => item.index).ToArray(); if (ConfirmAction("Delete " + faces.Length + " selected/incident triangles? Unused vertices are retained to preserve other indexed arrays.")) Edit(draft => { var rows = draft.GetNodeRows(selectedNode, "faces"); draft.SetNodeRows(selectedNode, "faces", rows.Where((row, index) => !faces.Contains(index))); }); selection.Clear(); RefreshSelection(); }
        }
        private int[] SelectedVertices()
        {
            var mesh = SelectedMesh(); if (selectionMode == "Object") return Enumerable.Range(0, mesh.VertexCount).ToArray(); if (selectionMode == "Vertex") return selection.OrderBy(index => index).ToArray(); if (selectionMode == "Edge") return selection.SelectMany(index => new[] { mesh.Faces[index / 3].GetVertexIndex(index % 3), mesh.Faces[index / 3].GetVertexIndex((index % 3 + 1) % 3) }).Distinct().ToArray(); return selection.SelectMany(index => new[] { mesh.Faces[index].VertexA, mesh.Faces[index].VertexB, mesh.Faces[index].VertexC }).Distinct().ToArray();
        }
        private void Weld() { RequireWritable(); var vertices = SelectedVertices(); string value = RequestText("Weld tolerance in model units (zero merges exact positions)", "0"); if (value == null) return; double tolerance = Double.Parse(value, CultureInfo.InvariantCulture); int removed = 0; Edit(draft => removed = draft.WeldVertices(selectedNode, vertices, tolerance)); selection.Clear(); Log("Welded " + removed + " vertices; differing skin weights were kept separate."); }
        private void ResetTransform() { nudPositionX.Value = nudPositionY.Value = nudPositionZ.Value = nudRotationX.Value = nudRotationY.Value = nudRotationZ.Value = 0; nudScaleX.Value = nudScaleY.Value = nudScaleZ.Value = 1; }
        private void ApplyTransform()
        {
            RequireWritable(); var position = new ModelVector3((double)nudPositionX.Value, (double)nudPositionY.Value, (double)nudPositionZ.Value); var rotation = ModelQuaternion.FromAxisAngle(ModelVector3.UnitZ, (double)nudRotationZ.Value * Math.PI / 180) * ModelQuaternion.FromAxisAngle(ModelVector3.UnitY, (double)nudRotationY.Value * Math.PI / 180) * ModelQuaternion.FromAxisAngle(ModelVector3.UnitX, (double)nudRotationX.Value * Math.PI / 180); var scale = new ModelVector3((double)nudScaleX.Value, (double)nudScaleY.Value, (double)nudScaleZ.Value);
            if (selectionMode == "Object") { if (cboTransformSpace.SelectedIndex != 0) throw new InvalidOperationException("Choose Local for node transforms, or select mesh vertices for world-space edits."); var prior = SelectedNode().LocalTransform; Edit(draft => draft.SetNodeTransform(selectedNode, new ModelTransform(prior.Position + position, rotation * prior.Rotation, new ModelVector3(prior.Scale.X * scale.X, prior.Scale.Y * scale.Y, prior.Scale.Z * scale.Z)))); }
            else { int[] indices = SelectedVertices(); if (indices.Length == 0) throw new InvalidOperationException("Select vertices, edges or faces before applying a geometry transform."); if (cboTransformSpace.SelectedIndex == 0) Edit(draft => draft.TransformVertices(selectedNode, indices, ModelVector3.Zero, new ModelTransform(position, rotation, scale))); else { var matrix = model.GetWorldMatrix(selectedNode); var inverse = matrix.Inverse(); var transform = new ModelTransform(position, rotation, scale).ToMatrix(); var vertices = SelectedMesh().Vertices.ToArray(); Edit(draft => { var rows = draft.GetNodeRows(selectedNode, "verts"); foreach (int index in indices) rows[index] = V(inverse.TransformPoint(transform.TransformPoint(matrix.TransformPoint(vertices[index])))); draft.SetNodeRows(selectedNode, "verts", rows); }); } } ResetTransform();
        }
        private void InitializeLayout()
        { grpPosition.Text = "Translation delta"; grpRotation.Text = "Rotation delta (degrees)"; grpScale.Text = "Scale factor"; foreach (var tab in new[] { tpgTransform, tpgMaterials, tpgDisplay }) tab.AutoScroll = true; tpgTransform.AutoScrollMinSize = new Size(230, 505); tpgMaterials.AutoScrollMinSize = new Size(230, 620); tpgDisplay.AutoScrollMinSize = new Size(230, 440); }
    }
}
