// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm
    {
        private string viewportTool = "Select";
        private double pixelsPerUnit = 30, centerU, centerV, yaw = 45, pitch = 55, cameraDistance = 100;
        private ModelVector3 focus;
        private Point mouseStart, lastMouse;
        private bool pan, orbit, dragging;
        private void InitializeViewport()
        {
            lblViewportPlaceholder.Visible = false; pnlViewport.BackColor = Color.FromArgb(28, 31, 38); pnlViewport.TabStop = true;
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(pnlViewport, true, null);
            tscProjection.SelectedIndex = 0; tscRenderMode.SelectedIndex = 2; tscProjection.SelectedIndexChanged += delegate { if (!rendering && model != null) Frame(true); }; tscRenderMode.SelectedIndexChanged += delegate { pnlViewport.Invalidate(); };
            Wire(() => tscProjection.SelectedIndex = 0, mnuViewPerspective); Wire(() => tscProjection.SelectedIndex = 1, mnuViewTop); Wire(() => tscProjection.SelectedIndex = 3, mnuViewFront); Wire(() => tscProjection.SelectedIndex = 5, mnuViewSide);
            Wire(() => tscRenderMode.SelectedIndex = 0, mnuViewWireframe); Wire(() => tscRenderMode.SelectedIndex = 1, mnuViewSolid); Wire(() => tscRenderMode.SelectedIndex = 2, mnuViewTextured);
            Wire(() => Frame(true), tsbFitAll, mnuViewFitAll); Wire(() => Frame(false), tsbFitSelection, mnuViewFitSelection); Wire(() => { yaw = 45; pitch = 55; Frame(true); }, tsbResetView, mnuViewReset);
            Wire(() => SetTool("Select"), tsbSelect); Wire(() => SetTool("Move"), tsbMove); Wire(() => SetTool("Rotate"), tsbRotate); Wire(() => SetTool("Scale"), tsbScale);
            foreach (var pair in new[] { Tuple.Create(tsbShowGrid, chkShowGrid), Tuple.Create(tsbShowBones, chkShowSkeleton), Tuple.Create(tsbShowWireframe, chkShowWireframe) }) { var tool = pair.Item1; var check = pair.Item2; tool.CheckOnClick = true; tool.CheckedChanged += delegate { check.Checked = tool.Checked; }; check.CheckedChanged += delegate { tool.Checked = check.Checked; pnlViewport.Invalidate(); }; }
            foreach (var check in new[] { chkShowGrid, chkShowAxes, chkShowMeshes, chkShowTextures, chkShowWireframe, chkShowSkeleton, chkShowBoneNames, chkShowDummyNodes, chkShowLights, chkShowEmitters, chkShowReferences, chkShowNormals, chkShowBounds, chkShowCollision, chkBackfaceCulling }) check.CheckedChanged += delegate { pnlViewport.Invalidate(); };
            chkShowGrid.Checked = chkShowAxes.Checked = chkShowMeshes.Checked = chkShowTextures.Checked = chkShowDummyNodes.Checked = true;
            pnlViewport.Paint += PaintViewport; pnlViewport.Resize += delegate { pnlViewport.Invalidate(); };
            pnlViewport.MouseDown += delegate(object sender, MouseEventArgs e) { pnlViewport.Focus(); mouseStart = lastMouse = e.Location; if (e.Button == MouseButtons.Middle) { orbit = tscProjection.SelectedIndex == 0 && (ModifierKeys & Keys.Shift) != 0; pan = !orbit; pnlViewport.Capture = true; } else if (e.Button == MouseButtons.Left) { if (viewportTool == "Select") Run(() => Pick(e.Location)); else { dragging = Writable && selectedNode >= 0; pnlViewport.Capture = dragging; } } };
            pnlViewport.MouseMove += delegate(object sender, MouseEventArgs e) { if (pan) { centerU -= (e.X - lastMouse.X) / pixelsPerUnit; centerV += (e.Y - lastMouse.Y) / pixelsPerUnit; } else if (orbit) { yaw += (e.X - lastMouse.X) * .5; pitch = Math.Max(5, Math.Min(85, pitch + (e.Y - lastMouse.Y) * .5)); } lastMouse = e.Location; if (pan || orbit || dragging) pnlViewport.Invalidate(); };
            pnlViewport.MouseUp += delegate(object sender, MouseEventArgs e) { bool apply = dragging && e.Button == MouseButtons.Left; dragging = pan = orbit = false; pnlViewport.Capture = false; if (apply) Run(() => DragTransform(e.Location)); };
            pnlViewport.MouseWheel += delegate(object sender, MouseEventArgs e) { pixelsPerUnit = Math.Max(1e-10, Math.Min(1000000, pixelsPerUnit * Math.Pow(1.2, e.Delta / 120.0))); pnlViewport.Invalidate(); };
        }
        private void SetTool(string tool) { viewportTool = tool; tsbSelect.Checked = tool == "Select"; tsbMove.Checked = tool == "Move"; tsbRotate.Checked = tool == "Rotate"; tsbScale.Checked = tool == "Scale"; stlStatus.Text = tool + " · wheel zoom · middle drag pan · Shift-middle drag orbit. Edits apply on release."; pnlViewport.Cursor = tool == "Select" ? Cursors.Default : Cursors.Cross; }
        private void Basis(out ModelVector3 u, out ModelVector3 v, out ModelVector3 depth)
        {
            int view = tscProjection.SelectedIndex; if (view == 0) { double y = yaw * Math.PI / 180, p = pitch * Math.PI / 180; u = new ModelVector3(Math.Cos(y), Math.Sin(y), 0); v = new ModelVector3(-Math.Sin(y) * Math.Cos(p), Math.Cos(y) * Math.Cos(p), Math.Sin(p)); depth = new ModelVector3(Math.Sin(y) * Math.Sin(p), -Math.Cos(y) * Math.Sin(p), Math.Cos(p)); }
            else if (view == 1 || view == 2) { u = ModelVector3.UnitX; v = new ModelVector3(0, view == 1 ? 1 : -1, 0); depth = new ModelVector3(0, 0, view == 1 ? 1 : -1); }
            else if (view == 3 || view == 4) { u = new ModelVector3(view == 3 ? 1 : -1, 0, 0); v = ModelVector3.UnitZ; depth = new ModelVector3(0, view == 3 ? -1 : 1, 0); }
            else { u = new ModelVector3(0, view == 5 ? 1 : -1, 0); v = ModelVector3.UnitZ; depth = new ModelVector3(view == 5 ? 1 : -1, 0, 0); }
        }
        private void Project(ModelVector3 point, out double u, out double v, out double depth)
        { ModelVector3 right, up, forward; Basis(out right, out up, out forward); var relative = tscProjection.SelectedIndex == 0 ? point - focus : point; u = ModelVector3.Dot(relative, right); v = ModelVector3.Dot(relative, up); depth = ModelVector3.Dot(relative, forward); if (tscProjection.SelectedIndex == 0) { double scale = cameraDistance / Math.Max(cameraDistance * .05, cameraDistance - depth); u *= scale; v *= scale; } }
        private PointF Screen(ModelVector3 point) { double u, v, d; Project(point, out u, out v, out d); return new PointF((float)Math.Max(-1000000, Math.Min(1000000, pnlViewport.Width / 2.0 + (u - centerU) * pixelsPerUnit)), (float)Math.Max(-1000000, Math.Min(1000000, pnlViewport.Height / 2.0 - (v - centerV) * pixelsPerUnit))); }
        private ModelVector3[] PosedVertices(int index, ModelMatrix4x4[] pose)
        {
            var mesh = model.Nodes[index].Mesh; if (mesh == null) return new ModelVector3[0]; var vertices = new ModelVector3[mesh.VertexCount];
            if (!mesh.HasSkinWeights) { for (int i = 0; i < vertices.Length; i++) vertices[i] = pose[index].TransformPoint(mesh.Vertices[i]); return vertices; }
            var bones = new Dictionary<string, ModelMatrix4x4>(StringComparer.OrdinalIgnoreCase); var meshBind = model.GetWorldMatrix(index); foreach (string name in mesh.SkinWeights.SelectMany(row => row).Select(weight => weight.BoneName).Distinct(StringComparer.OrdinalIgnoreCase)) { int bone = model.FindNodeIndex(name); bones.Add(name, pose[bone] * ModelGeometryMath.CalculateInverseBindMatrix(model.GetWorldMatrix(bone), meshBind)); }
            for (int i = 0; i < vertices.Length; i++) { var value = ModelVector3.Zero; double sum = 0; foreach (var weight in mesh.SkinWeights[i]) { value += bones[weight.BoneName].TransformPoint(mesh.Vertices[i]) * weight.Weight; sum += weight.Weight; } vertices[i] = value / sum; } return vertices;
        }
        private void Frame(bool all)
        {
            if (model == null || preview == null) return; var pose = preview.GetCurrentPose(); var points = new List<ModelVector3>();
            foreach (int index in Enumerable.Range(0, model.NodeCount).Where(index => all || index == selectedNode)) { var vertices = PosedVertices(index, pose); if (vertices.Length == 0) points.Add(pose[index].TransformPoint(ModelVector3.Zero)); else points.AddRange(vertices); } if (points.Count == 0) return;
            var min = points.Aggregate(ModelVector3.Min); var max = points.Aggregate(ModelVector3.Max); focus = (min + max) * .5; cameraDistance = Math.Max(10, (max - min).Length * 4);
            double minU = Double.MaxValue, minV = Double.MaxValue, maxU = Double.MinValue, maxV = Double.MinValue; foreach (var point in points) { double u, v, d; Project(point, out u, out v, out d); minU = Math.Min(minU, u); maxU = Math.Max(maxU, u); minV = Math.Min(minV, v); maxV = Math.Max(maxV, v); }
            centerU = minU / 2 + maxU / 2; centerV = minV / 2 + maxV / 2; pixelsPerUnit = Math.Max(1e-10, Math.Min(1000000, Math.Min(Math.Max(100, pnlViewport.Width - 60) / Math.Max(1, maxU - minU), Math.Max(100, pnlViewport.Height - 60) / Math.Max(1, maxV - minV)))); pnlViewport.Invalidate();
        }
        private void DragTransform(Point end)
        {
            int dx = end.X - mouseStart.X, dy = end.Y - mouseStart.Y; if (dx == 0 && dy == 0) return; ResetTransform(); cboTransformSpace.SelectedIndex = 0;
            if (viewportTool == "Move") { ModelVector3 u, v, depth; Basis(out u, out v, out depth); var delta = (u * dx - v * dy) / pixelsPerUnit; int parent = SelectedNode().ParentIndex; var basis = selectionMode == "Object" ? parent < 0 ? ModelMatrix4x4.Identity : model.GetWorldMatrix(parent) : model.GetWorldMatrix(selectedNode); delta = basis.Inverse().TransformDirection(delta); nudPositionX.Value = (decimal)Math.Max(-1000000, Math.Min(1000000, delta.X)); nudPositionY.Value = (decimal)Math.Max(-1000000, Math.Min(1000000, delta.Y)); nudPositionZ.Value = (decimal)Math.Max(-1000000, Math.Min(1000000, delta.Z)); }
            else if (viewportTool == "Rotate") nudRotationZ.Value = dx; else nudScaleX.Value = nudScaleY.Value = nudScaleZ.Value = (decimal)Math.Exp(Math.Max(-10, Math.Min(10, dx / 150.0)));
            ApplyTransform();
        }
        private static double SegmentDistance(PointF point, PointF a, PointF b) { double x = b.X - a.X, y = b.Y - a.Y, length = x * x + y * y, amount = length == 0 ? 0 : Math.Max(0, Math.Min(1, ((point.X - a.X) * x + (point.Y - a.Y) * y) / length)); double dx = point.X - a.X - amount * x, dy = point.Y - a.Y - amount * y; return dx * dx + dy * dy; }
        private static bool Inside(PointF point, PointF a, PointF b, PointF c) { double det = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y); if (Math.Abs(det) < 1e-8) return false; double u = ((b.Y - c.Y) * (point.X - c.X) + (c.X - b.X) * (point.Y - c.Y)) / det, v = ((c.Y - a.Y) * (point.X - c.X) + (a.X - c.X) * (point.Y - c.Y)) / det; return u >= 0 && v >= 0 && u + v <= 1; }
        private void Pick(Point point)
        {
            var pose = preview.GetCurrentPose(); int hit = -1, nodeHit = selectedNode; double best = selectionMode == "Object" || selectionMode == "Face" ? Double.MinValue : 100;
            foreach (int node in Enumerable.Range(0, model.NodeCount).Where(index => !hiddenNodes.Contains(index) && (selectionMode == "Object" || index == selectedNode))) {
                var mesh = model.Nodes[node].Mesh; if (mesh == null || !mesh.Render) continue; var vertices = PosedVertices(node, pose);
                if (selectionMode == "Vertex") { for (int i = 0; i < vertices.Length; i++) { var p = Screen(vertices[i]); double distance = (p.X - point.X) * (p.X - point.X) + (p.Y - point.Y) * (p.Y - point.Y); if (distance < best) { best = distance; hit = i; } } }
                else for (int i = 0; i < mesh.FaceCount; i++) { var face = mesh.Faces[i]; PointF[] triangle = { Screen(vertices[face.VertexA]), Screen(vertices[face.VertexB]), Screen(vertices[face.VertexC]) }; if (selectionMode == "Edge") { for (int edge = 0; edge < 3; edge++) { double distance = SegmentDistance(point, triangle[edge], triangle[(edge + 1) % 3]); if (distance < best) { best = distance; hit = i * 3 + edge; } } }
                    else if (Inside(point, triangle[0], triangle[1], triangle[2])) { double u, v, depth; Project((vertices[face.VertexA] + vertices[face.VertexB] + vertices[face.VertexC]) / 3, out u, out v, out depth); if (depth > best) { best = depth; hit = i; nodeHit = node; } } }
            }
            if (selectionMode == "Object") { if (hit >= 0) { selectedNode = nodeHit; selection.Clear(); RefreshHierarchy(); RefreshMaterials(); } }
            else { if ((ModifierKeys & Keys.Control) == 0) selection.Clear(); if (hit >= 0 && !selection.Add(hit)) selection.Remove(hit); }
            RefreshSelection(); pnlViewport.Invalidate();
        }
        private sealed class Triangle { internal int Node, Face; internal ModelVector3 A, B, C, Normal; internal double Depth; }
        private void PaintViewport(object sender, PaintEventArgs e)
        {
            if (model == null || preview == null) return; var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; ModelVector3 right, up, forward; Basis(out right, out up, out forward); var pose = preview.GetCurrentPose(); int mode = tscRenderMode.SelectedIndex;
            if (chkShowGrid.Checked) { double step = Math.Pow(10, Math.Ceiling(Math.Log10(20 / pixelsPerUnit))); using (var pen = new Pen(Color.FromArgb(48, 52, 60))) { double left = centerU - pnlViewport.Width / 2.0 / pixelsPerUnit, bottom = centerV - pnlViewport.Height / 2.0 / pixelsPerUnit; for (int i = 0; i < 200; i++) { double value = (Math.Floor(left / step) + i) * step; float x = (float)(pnlViewport.Width / 2.0 + (value - centerU) * pixelsPerUnit); if (x > pnlViewport.Width) break; g.DrawLine(pen, x, 0, x, pnlViewport.Height); } for (int i = 0; i < 200; i++) { double value = (Math.Floor(bottom / step) + i) * step; float y = (float)(pnlViewport.Height / 2.0 - (value - centerV) * pixelsPerUnit); if (y < 0) break; g.DrawLine(pen, 0, y, pnlViewport.Width, y); } } }
            var triangles = new List<Triangle>(); var posed = new Dictionary<int, ModelVector3[]>();
            for (int node = 0; node < model.NodeCount; node++) { if (hiddenNodes.Contains(node)) continue; var mesh = model.Nodes[node].Mesh; if (mesh == null || !chkShowMeshes.Checked) continue; bool collision = model.Nodes[node].NodeType == "aabb"; if (mode == 6 ? !collision : !mesh.Render && !(collision && chkShowCollision.Checked)) continue; var vertices = PosedVertices(node, pose); posed[node] = vertices;
                for (int face = 0; face < mesh.FaceCount; face++) { var f = mesh.Faces[face]; var a = vertices[f.VertexA]; var b = vertices[f.VertexB]; var c = vertices[f.VertexC]; var normal = ModelGeometryMath.CalculateFaceNormal(a, b, c); if (chkBackfaceCulling.Checked && ModelVector3.Dot(normal, forward) <= 0) continue; double u, v, depth; Project((a + b + c) / 3, out u, out v, out depth); triangles.Add(new Triangle { Node = node, Face = face, A = a, B = b, C = c, Normal = ModelGeometryMath.NormaliseNormal(normal, ModelVector3.UnitZ), Depth = depth }); }
            }
            foreach (var triangle in triangles.OrderBy(face => face.Depth)) { var mesh = model.Nodes[triangle.Node].Mesh; var face = mesh.Faces[triangle.Face]; bool chosen = triangle.Node == selectedNode && (selectionMode == "Object" || selectionMode == "Face" && selection.Contains(triangle.Face)); PointF[] points = { Screen(triangle.A), Screen(triangle.B), Screen(triangle.C) }; Color colour = chosen ? Color.FromArgb(230, 183, 70) : mode == 4 ? Color.FromArgb((int)((triangle.Normal.X + 1) * 127), (int)((triangle.Normal.Y + 1) * 127), (int)((triangle.Normal.Z + 1) * 127)) : Colour(mesh.Diffuse, mesh.Alpha);
                if (mode == 5 && mesh.HasSkinWeights) { var dominant = mesh.SkinWeights[face.VertexA].OrderByDescending(weight => weight.Weight).First(); int bone = model.FindNodeIndex(dominant.BoneName); colour = Color.FromArgb(70 + (bone * 67 % 160), 70 + (bone * 103 % 160), 70 + (bone * 139 % 160)); }
                if (mode != 0) { bool textured = false; if ((mode == 2 || mode == 3) && chkShowTextures.Checked && !chosen) { var texture = Texture(mesh.Bitmap); if (texture != null && texture.Bitmap != null && mesh.TextureVertexCount > 0) textured = FillTextured(g, points, mesh, face, texture.Bitmap); } if (!textured) using (var brush = new SolidBrush(colour)) g.FillPolygon(brush, points); }
                if (mode == 0 || mode == 3 || chkShowWireframe.Checked || chosen) using (var pen = new Pen(chosen ? Color.OrangeRed : Color.FromArgb(145, 170, 185))) g.DrawPolygon(pen, points);
                if (chkShowNormals.Checked) { var centre = (triangle.A + triangle.B + triangle.C) / 3; g.DrawLine(Pens.Lime, Screen(centre), Screen(centre + triangle.Normal * (12 / pixelsPerUnit))); }
            }
            if (selectedNode >= 0 && posed.ContainsKey(selectedNode)) { var mesh = SelectedNode().Mesh; var vertices = posed[selectedNode]; if (selectionMode == "Vertex") for (int i = 0; i < vertices.Length; i++) { var point = Screen(vertices[i]); using (var brush = new SolidBrush(selection.Contains(i) ? Color.OrangeRed : Color.Cyan)) g.FillEllipse(brush, point.X - 3, point.Y - 3, 6, 6); } if (selectionMode == "Edge") foreach (int index in selection) { var face = mesh.Faces[index / 3]; using (var pen = new Pen(Color.OrangeRed, 3)) g.DrawLine(pen, Screen(vertices[face.GetVertexIndex(index % 3)]), Screen(vertices[face.GetVertexIndex((index % 3 + 1) % 3)])); } }
            for (int i = 0; i < model.NodeCount; i++) { if (hiddenNodes.Contains(i)) continue; var node = model.Nodes[i]; var position = Screen(pose[i].TransformPoint(ModelVector3.Zero)); if (chkShowSkeleton.Checked && node.ParentIndex >= 0) g.DrawLine(Pens.LightGreen, position, Screen(pose[node.ParentIndex].TransformPoint(ModelVector3.Zero)));
                bool marker = node.NodeType == "light" ? chkShowLights.Checked : node.NodeType == "emitter" ? chkShowEmitters.Checked : node.NodeType == "reference" ? chkShowReferences.Checked : node.NodeType == "dummy" && chkShowDummyNodes.Checked; if (marker || chkShowSkeleton.Checked) { g.DrawEllipse(i == selectedNode ? Pens.OrangeRed : Pens.Cyan, position.X - 4, position.Y - 4, 8, 8); if (chkShowBoneNames.Checked || marker && node.NodeType != "dummy") TextRenderer.DrawText(g, node.Name, Font, Point.Round(position), Color.White); } }
            if (chkShowBounds.Checked) { ModelVector3 min, max; model.GetWorldBounds(out min, out max); DrawBounds(g, min, max); }
            if (chkShowAxes.Checked) { var zero = Screen(ModelVector3.Zero); double length = 40 / pixelsPerUnit; g.DrawLine(Pens.Red, zero, Screen(ModelVector3.UnitX * length)); g.DrawLine(Pens.Lime, zero, Screen(ModelVector3.UnitY * length)); g.DrawLine(Pens.DodgerBlue, zero, Screen(ModelVector3.UnitZ * length)); }
            if (dragging) g.DrawLine(Pens.White, mouseStart, lastMouse); TextRenderer.DrawText(g, tscProjection.Text + " · " + selectionMode + " / " + viewportTool + " · SDK software preview", Font, new Point(8, 8), Color.White);
        }
        private static Color Colour(ModelVector3 colour, double alpha) { return Color.FromArgb((int)Math.Max(0, Math.Min(255, alpha * 255)), (int)Math.Max(0, Math.Min(255, colour.X * 180)), (int)Math.Max(0, Math.Min(255, colour.Y * 180)), (int)Math.Max(0, Math.Min(255, colour.Z * 180))); }
        private static bool FillTextured(Graphics graphics, PointF[] points, ModelMesh mesh, ModelFace face, Bitmap bitmap)
        {
            var a = mesh.TextureVertices[face.TextureA]; var b = mesh.TextureVertices[face.TextureB]; var c = mesh.TextureVertices[face.TextureC]; double ax = a.X * bitmap.Width, ay = (1 - a.Y) * bitmap.Height, bx = b.X * bitmap.Width - ax, by = (1 - b.Y) * bitmap.Height - ay, cx = c.X * bitmap.Width - ax, cy = (1 - c.Y) * bitmap.Height - ay, det = bx * cy - cx * by; if (Math.Abs(det) < 1e-10) return false;
            double px = points[1].X - points[0].X, py = points[1].Y - points[0].Y, qx = points[2].X - points[0].X, qy = points[2].Y - points[0].Y, m11 = (px * cy - qx * by) / det, m12 = (py * cy - qy * by) / det, m21 = (qx * bx - px * cx) / det, m22 = (qy * bx - py * cx) / det;
            if (Math.Abs(m11 * m22 - m12 * m21) < 1e-12) return false; using (var brush = new TextureBrush(bitmap, WrapMode.Tile)) using (var matrix = new Matrix((float)m11, (float)m12, (float)m21, (float)m22, (float)(points[0].X - m11 * ax - m21 * ay), (float)(points[0].Y - m12 * ax - m22 * ay))) { brush.Transform = matrix; graphics.FillPolygon(brush, points); } return true;
        }
        private void DrawBounds(Graphics g, ModelVector3 a, ModelVector3 b)
        { ModelVector3[] corners = { new ModelVector3(a.X,a.Y,a.Z), new ModelVector3(b.X,a.Y,a.Z), new ModelVector3(b.X,b.Y,a.Z), new ModelVector3(a.X,b.Y,a.Z), new ModelVector3(a.X,a.Y,b.Z), new ModelVector3(b.X,a.Y,b.Z), new ModelVector3(b.X,b.Y,b.Z), new ModelVector3(a.X,b.Y,b.Z) }; for (int i = 0; i < 4; i++) { g.DrawLine(Pens.Purple, Screen(corners[i]), Screen(corners[(i+1)%4])); g.DrawLine(Pens.Purple, Screen(corners[i+4]), Screen(corners[4+(i+1)%4])); g.DrawLine(Pens.Purple, Screen(corners[i]), Screen(corners[i+4])); } }
    }
}
