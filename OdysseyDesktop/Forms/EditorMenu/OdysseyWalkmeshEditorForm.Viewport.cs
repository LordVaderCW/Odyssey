// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Walkmesh;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyWalkmeshEditorForm
    {
        private string viewportTool = "Select";
        private double pixelsPerUnit = 30, centerU, centerV, yaw = 45, pitch = 55, cameraDistance = 100;
        private clsBWM.vert focus;
        private Point mouseStart, lastMouse;
        private bool pan, orbit, dragging;
        private void InitializeViewport()
        {
            lblViewportPlaceholder.Visible = false; pnlViewport.BackColor = Color.FromArgb(28, 31, 38); pnlViewport.TabStop = true;
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(pnlViewport, true, null);
            tscProjection.SelectedIndex = 1; tscRenderMode.SelectedIndex = 3; tscProjection.SelectedIndexChanged += delegate { if (!rendering && geometry != null) Frame(true); }; tscRenderMode.SelectedIndexChanged += delegate { pnlViewport.Invalidate(); };
            Wire(() => { tscProjection.SelectedIndex = 0; }, mnuViewPerspective); Wire(() => { tscProjection.SelectedIndex = 1; }, mnuViewTop); Wire(() => { tscProjection.SelectedIndex = 3; }, mnuViewFront); Wire(() => { tscProjection.SelectedIndex = 5; }, mnuViewSide);
            Wire(() => { tscRenderMode.SelectedIndex = 0; }, mnuViewWireframe); Wire(() => { tscRenderMode.SelectedIndex = 1; }, mnuViewSolid); Wire(() => { tscRenderMode.SelectedIndex = 3; }, mnuViewSurfaceMaterials);
            Wire(() => Frame(true), tsbFitAll, mnuViewFitAll); Wire(() => Frame(false), tsbFitSelection, mnuViewFitSelection); Wire(() => { yaw = 45; pitch = 55; Frame(true); }, tsbResetView, mnuViewReset);
            Wire(() => SetTool("Select"), tsbSelect); Wire(() => SetTool("Move"), tsbMove); Wire(() => SetTool("Rotate"), tsbRotate); Wire(() => SetTool("Scale"), tsbScale);
            foreach (var pair in new[] { Tuple.Create(tsbShowGrid, chkDisplayGrid), Tuple.Create(tsbShowVertices, chkDisplayVertices), Tuple.Create(tsbShowNormals, chkDisplayNormals), Tuple.Create(tsbShowBoundaries, chkDisplayBoundaries) }) { var tool = pair.Item1; var check = pair.Item2; tool.CheckOnClick = true; tool.Checked = check.Checked; tool.CheckedChanged += delegate { if (!rendering) check.Checked = tool.Checked; }; check.CheckedChanged += delegate { tool.Checked = check.Checked; pnlViewport.Invalidate(); }; }
            foreach (var check in new[] { chkDisplayGrid, chkDisplayAxes, chkDisplayVertices, chkDisplayEdges, chkDisplayFaces, chkDisplayNormals, chkDisplayFaceIndices, chkDisplayVertexIndices, chkDisplaySurfaceColours, chkDisplayBoundaries, chkDisplayTransitions, chkDisplayAABB, chkBackfaceCulling }) check.CheckedChanged += delegate { pnlViewport.Invalidate(); };
            chkDisplayFaces.Checked = chkDisplayEdges.Checked = chkDisplayGrid.Checked = chkDisplayAxes.Checked = true; nudGridSpacing.ValueChanged += delegate { pnlViewport.Invalidate(); };
            pnlViewport.Paint += PaintViewport; pnlViewport.Resize += delegate { pnlViewport.Invalidate(); };
            pnlViewport.MouseDown += delegate(object sender, MouseEventArgs e) { pnlViewport.Focus(); mouseStart = lastMouse = e.Location; if (e.Button == MouseButtons.Middle) { orbit = tscProjection.SelectedIndex == 0 && (ModifierKeys & Keys.Shift) != 0; pan = !orbit; pnlViewport.Capture = true; } else if (e.Button == MouseButtons.Left) { if (viewportTool == "Select") Run(() => Pick(e.Location)); else { dragging = Writable && selected.Count > 0; pnlViewport.Capture = dragging; } } };
            pnlViewport.MouseMove += delegate(object sender, MouseEventArgs e) { if (pan) { centerU -= (e.X - lastMouse.X) / pixelsPerUnit; centerV += (e.Y - lastMouse.Y) / pixelsPerUnit; } else if (orbit) { yaw += (e.X - lastMouse.X) * .5; pitch = Math.Max(5, Math.Min(85, pitch + (e.Y - lastMouse.Y) * .5)); } else if (dragging) stlStatus.Text = viewportTool + " preview: release to apply one undoable edit."; lastMouse = e.Location; if (pan || orbit || dragging) pnlViewport.Invalidate(); };
            pnlViewport.MouseUp += delegate(object sender, MouseEventArgs e) { bool apply = dragging && e.Button == MouseButtons.Left; dragging = pan = orbit = false; pnlViewport.Capture = false; if (apply) Run(() => DragTransform(e.Location)); };
            pnlViewport.MouseWheel += delegate(object sender, MouseEventArgs e) { double beforeU = centerU + (e.X - pnlViewport.Width / 2.0) / pixelsPerUnit, beforeV = centerV - (e.Y - pnlViewport.Height / 2.0) / pixelsPerUnit; pixelsPerUnit = Math.Max(1e-30, Math.Min(1000000, pixelsPerUnit * Math.Pow(1.2, e.Delta / 120.0))); centerU = beforeU - (e.X - pnlViewport.Width / 2.0) / pixelsPerUnit; centerV = beforeV + (e.Y - pnlViewport.Height / 2.0) / pixelsPerUnit; pnlViewport.Invalidate(); };
        }
        private void SetTool(string tool) { viewportTool = tool; tsbSelect.Checked = tool == "Select"; tsbMove.Checked = tool == "Move"; tsbRotate.Checked = tool == "Rotate"; tsbScale.Checked = tool == "Scale"; stlStatus.Text = tool == "Select" ? "Click geometry; Ctrl adds/removes selection. Wheel zoom; middle-drag pan; Shift-middle orbits perspective." : tool + ": drag the selection; release applies one change. Perspective rotation uses world Z."; pnlViewport.Cursor = tool == "Select" ? Cursors.Default : Cursors.Cross; }
        private void Basis(out clsBWM.vert u, out clsBWM.vert v, out clsBWM.vert depth)
        {
            int view = tscProjection.SelectedIndex; if (view == 0) { double y = yaw * Math.PI / 180, p = pitch * Math.PI / 180; u = new clsBWM.vert((float)Math.Cos(y), (float)Math.Sin(y), 0); v = new clsBWM.vert((float)(-Math.Sin(y) * Math.Cos(p)), (float)(Math.Cos(y) * Math.Cos(p)), (float)Math.Sin(p)); depth = new clsBWM.vert((float)(Math.Sin(y) * Math.Sin(p)), (float)(-Math.Cos(y) * Math.Sin(p)), (float)Math.Cos(p)); }
            else if (view == 1 || view == 2) { u = new clsBWM.vert(1, 0, 0); v = new clsBWM.vert(0, view == 1 ? 1 : -1, 0); depth = new clsBWM.vert(0, 0, view == 1 ? 1 : -1); }
            else if (view == 3 || view == 4) { u = new clsBWM.vert(view == 3 ? 1 : -1, 0, 0); v = new clsBWM.vert(0, 0, 1); depth = new clsBWM.vert(0, view == 3 ? -1 : 1, 0); }
            else { u = new clsBWM.vert(0, view == 5 ? 1 : -1, 0); v = new clsBWM.vert(0, 0, 1); depth = new clsBWM.vert(view == 5 ? 1 : -1, 0, 0); }
        }
        private static double Dot(clsBWM.vert a, clsBWM.vert b) { return (double)a.x * b.x + (double)a.y * b.y + (double)a.z * b.z; }
        private static bool Finite(clsBWM.vert value) { return !new[] { value.x, value.y, value.z }.Any(number => Single.IsNaN(number) || Single.IsInfinity(number)); }
        private void Project(clsBWM.vert point, out double u, out double v, out double depth)
        { clsBWM.vert right, up, forward; Basis(out right, out up, out forward); bool perspective = tscProjection.SelectedIndex == 0; double x = (double)point.x - (perspective ? focus.x : 0), y = (double)point.y - (perspective ? focus.y : 0), z = (double)point.z - (perspective ? focus.z : 0); u = x * right.x + y * right.y + z * right.z; v = x * up.x + y * up.y + z * up.z; depth = x * forward.x + y * forward.y + z * forward.z; if (perspective) { double scale = cameraDistance / Math.Max(cameraDistance * .05, cameraDistance - depth); u *= scale; v *= scale; } }
        private PointF Screen(clsBWM.vert point) { double u, v, depth; Project(point, out u, out v, out depth); return new PointF((float)Math.Max(-1000000, Math.Min(1000000, pnlViewport.Width / 2.0 + (u - centerU) * pixelsPerUnit)), (float)Math.Max(-1000000, Math.Min(1000000, pnlViewport.Height / 2.0 - (v - centerV) * pixelsPerUnit))); }
        private void Frame(bool all)
        {
            if (geometry == null || geometry.Vertices.Count == 0) { centerU = centerV = 0; pixelsPerUnit = 30; pnlViewport.Invalidate(); return; } int[] indices = all ? Enumerable.Range(0, geometry.Vertices.Count).ToArray() : SelectedVertices(); if (indices.Length == 0) return;
            if (tscProjection.SelectedIndex == 0) { focus = new clsBWM.vert((float)indices.Average(index => (double)geometry.Vertices[index].x), (float)indices.Average(index => (double)geometry.Vertices[index].y), (float)indices.Average(index => (double)geometry.Vertices[index].z)); double span = Math.Max(indices.Max(index => (double)geometry.Vertices[index].x) - indices.Min(index => (double)geometry.Vertices[index].x), Math.Max(indices.Max(index => (double)geometry.Vertices[index].y) - indices.Min(index => (double)geometry.Vertices[index].y), indices.Max(index => (double)geometry.Vertices[index].z) - indices.Min(index => (double)geometry.Vertices[index].z))); cameraDistance = Math.Max(10, span * 4); }
            double minU = Double.MaxValue, minV = Double.MaxValue, maxU = Double.MinValue, maxV = Double.MinValue; foreach (int index in indices) { double u, v, d; Project(geometry.Vertices[index], out u, out v, out d); minU = Math.Min(minU, u); maxU = Math.Max(maxU, u); minV = Math.Min(minV, v); maxV = Math.Max(maxV, v); } centerU = minU / 2 + maxU / 2; centerV = minV / 2 + maxV / 2; pixelsPerUnit = Math.Max(1e-30, Math.Min(1000000, Math.Min(Math.Max(100, pnlViewport.Width - 60) / Math.Max(1, maxU - minU), Math.Max(100, pnlViewport.Height - 60) / Math.Max(1, maxV - minV)))); pnlViewport.Invalidate();
        }
        private void DragTransform(Point end)
        {
            int dx = end.X - mouseStart.X, dy = end.Y - mouseStart.Y; if (dx == 0 && dy == 0) return; int[] indices = SelectedVertices(); if (indices.Length == 0) return; var pivot = new clsBWM.vert((float)indices.Average(index => (double)geometry.Vertices[index].x), (float)indices.Average(index => (double)geometry.Vertices[index].y), (float)indices.Average(index => (double)geometry.Vertices[index].z)); var translation = new clsBWM.vert(); var rotation = new clsBWM.vert(); var scale = new clsBWM.vert(1, 1, 1);
            if (viewportTool == "Move") { clsBWM.vert u, v, depth; Basis(out u, out v, out depth); translation = new clsBWM.vert((float)((dx * u.x - dy * v.x) / pixelsPerUnit), (float)((dx * u.y - dy * v.y) / pixelsPerUnit), (float)((dx * u.z - dy * v.z) / pixelsPerUnit)); if (chkSnapToGrid.Checked) { float step = (float)nudGridSpacing.Value; translation = new clsBWM.vert((float)Math.Round(translation.x / step) * step, (float)Math.Round(translation.y / step) * step, (float)Math.Round(translation.z / step) * step); } }
            else if (viewportTool == "Rotate") { int view = tscProjection.SelectedIndex; if (view == 3 || view == 4) rotation.y = dx; else if (view == 5 || view == 6) rotation.x = dx; else rotation.z = dx; }
            else { float amount = (float)Math.Exp(Math.Max(-10, Math.Min(10, dx / 150.0))); scale = new clsBWM.vert(amount, amount, amount); }
            Mutate(model => model.Transform(indices, pivot, translation, rotation, scale), false);
        }
        private static double DistanceToSegment(PointF p, PointF a, PointF b) { double x = b.X - a.X, y = b.Y - a.Y, length = x * x + y * y; double t = length == 0 ? 0 : Math.Max(0, Math.Min(1, ((p.X - a.X) * x + (p.Y - a.Y) * y) / length)); double dx = p.X - a.X - t * x, dy = p.Y - a.Y - t * y; return dx * dx + dy * dy; }
        private static bool Inside(PointF p, PointF a, PointF b, PointF c) { double d = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y); if (Math.Abs(d) < 1e-8) return false; double u = ((b.Y - c.Y) * (p.X - c.X) + (c.X - b.X) * (p.Y - c.Y)) / d, v = ((c.Y - a.Y) * (p.X - c.X) + (a.X - c.X) * (p.Y - c.Y)) / d; return u >= 0 && v >= 0 && u + v <= 1; }
        private void Pick(Point point)
        {
            int hit = -1; double best = selectionMode == "Face" || selectionMode == "Object" ? Double.MinValue : 100;
            if (selectionMode == "Vertex") for (int i = 0; i < geometry.Vertices.Count; i++) { var p = Screen(geometry.Vertices[i]); double distance = (p.X - point.X) * (p.X - point.X) + (p.Y - point.Y) * (p.Y - point.Y); if (distance < best) { best = distance; hit = i; } }
            else if (selectionMode == "Edge") foreach (var edge in edges) { double distance = DistanceToSegment(point, Screen(geometry.Vertices[edge.Start]), Screen(geometry.Vertices[edge.End])); if (distance < best) { best = distance; hit = edge.Index; } }
            else for (int i = 0; i < geometry.Faces.Count; i++) { var f = geometry.Faces[i]; if (!Inside(point, Screen(geometry.Vertices[f.A]), Screen(geometry.Vertices[f.B]), Screen(geometry.Vertices[f.C]))) continue; double u, v, depth; Project(Centre(i), out u, out v, out depth); if (depth > best) { best = depth; hit = selectionMode == "Object" ? 0 : i; } }
            if ((ModifierKeys & Keys.Control) == 0) selected.Clear(); if (hit >= 0 && !selected.Add(hit)) selected.Remove(hit); RefreshSelection(); UpdateState();
        }
        private clsBWM.vert Centre(int face) { var f = geometry.Faces[face]; var a = geometry.Vertices[f.A]; var b = geometry.Vertices[f.B]; var c = geometry.Vertices[f.C]; return new clsBWM.vert((float)(((double)a.x + b.x + c.x) / 3), (float)(((double)a.y + b.y + c.y) / 3), (float)(((double)a.z + b.z + c.z) / 3)); }
        private void PaintViewport(object sender, PaintEventArgs e)
        {
            if (geometry == null) return; var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; int mode = tscRenderMode.SelectedIndex; clsBWM.vert right, up, forward; Basis(out right, out up, out forward);
            if (chkDisplayGrid.Checked) { double step = Math.Max((double)nudGridSpacing.Value, Math.Pow(10, Math.Ceiling(Math.Log10(20 / pixelsPerUnit)))); using (var pen = new Pen(Color.FromArgb(48, 52, 60))) { double left = centerU - pnlViewport.Width / 2.0 / pixelsPerUnit, bottom = centerV - pnlViewport.Height / 2.0 / pixelsPerUnit; for (int i = 0; i <= 200; i++) { double u = (Math.Floor(left / step) + i) * step; float x = (float)(pnlViewport.Width / 2.0 + (u - centerU) * pixelsPerUnit); if (x > pnlViewport.Width) break; g.DrawLine(pen, x, 0, x, pnlViewport.Height); } for (int i = 0; i <= 200; i++) { double v = (Math.Floor(bottom / step) + i) * step; float y = (float)(pnlViewport.Height / 2.0 - (v - centerV) * pixelsPerUnit); if (y < 0) break; g.DrawLine(pen, 0, y, pnlViewport.Width, y); } } }
            var selectedFaces = new HashSet<int>(SelectedFaces()); var faceOrder = Enumerable.Range(0, geometry.Faces.Count).OrderBy(index => Dot(Centre(index), forward));
            foreach (int i in faceOrder) { var f = geometry.Faces[i]; var normal = geometry.Normal(i); if (chkBackfaceCulling.Checked && Dot(normal, forward) <= 0) continue; PointF[] triangle = { Screen(geometry.Vertices[f.A]), Screen(geometry.Vertices[f.B]), Screen(geometry.Vertices[f.C]) };
                Color colour = selectedFaces.Contains(i) ? Color.Orange : mode == 4 ? Document.IsWalkable(f.Material) == true ? Color.SeaGreen : Document.IsWalkable(f.Material) == false ? Color.IndianRed : Color.Gray : mode == 5 ? Color.FromArgb((int)((normal.x + 1) * 127), (int)((normal.y + 1) * 127), (int)((normal.z + 1) * 127)) : mode == 3 || chkDisplaySurfaceColours.Checked ? SurfaceColour(f.Material) : Color.SlateGray;
                if (chkDisplayFaces.Checked && mode != 0) using (var brush = new SolidBrush(colour)) g.FillPolygon(brush, triangle);
                if (chkDisplayEdges.Checked || mode == 0 || mode == 2) using (var pen = new Pen(selectedFaces.Contains(i) ? Color.White : Color.FromArgb(155, 185, 200))) g.DrawPolygon(pen, triangle);
                var centre = Centre(i); var screen = Screen(centre); if (chkDisplayFaceIndices.Checked) TextRenderer.DrawText(g, i.ToString(), Font, Point.Round(screen), Color.White);
                if (chkDisplayNormals.Checked || mode == 5) { float length = (float)(12 / pixelsPerUnit); g.DrawLine(Pens.Lime, screen, Screen(new clsBWM.vert(centre.x + normal.x * length, centre.y + normal.y * length, centre.z + normal.z * length))); }
                if (mode == 6) for (int edge = 0; edge < 3; edge++) if (edges[i * 3 + edge].Adjacent >= 0 && edges[i * 3 + edge].Adjacent / 3 < geometry.Faces.Count) g.DrawLine(Pens.Gold, screen, Screen(Centre(edges[i * 3 + edge].Adjacent / 3)));
            }
            foreach (var edge in edges) { bool chosen = selectionMode == "Edge" && selected.Contains(edge.Index); if (chosen || chkDisplayBoundaries.Checked && edge.Adjacent == -1 || chkDisplayTransitions.Checked && edge.Transition >= 0) { using (var pen = new Pen(chosen ? Color.OrangeRed : edge.Transition >= 0 && chkDisplayTransitions.Checked ? Color.Magenta : Color.Yellow, chosen ? 3 : 2)) g.DrawLine(pen, Screen(geometry.Vertices[edge.Start]), Screen(geometry.Vertices[edge.End])); if (chkDisplayTransitions.Checked && edge.Transition >= 0) { var a = geometry.Vertices[edge.Start]; var b = geometry.Vertices[edge.End]; TextRenderer.DrawText(g, "room " + edge.Transition, Font, Point.Round(Screen(new clsBWM.vert((float)(((double)a.x + b.x) / 2), (float)(((double)a.y + b.y) / 2), (float)(((double)a.z + b.z) / 2)))), Color.Magenta); } } }
            if (chkDisplayVertices.Checked || selectionMode == "Vertex" || chkDisplayVertexIndices.Checked) for (int i = 0; i < geometry.Vertices.Count; i++) { var point = Screen(geometry.Vertices[i]); bool chosen = selectionMode == "Vertex" && selected.Contains(i); using (var brush = new SolidBrush(chosen ? Color.OrangeRed : Color.Cyan)) g.FillEllipse(brush, point.X - 3, point.Y - 3, 6, 6); if (chkDisplayVertexIndices.Checked) TextRenderer.DrawText(g, i.ToString(), Font, new Point((int)point.X + 4, (int)point.Y + 4), Color.White); }
            if (chkDisplayAxes.Checked) { var zero = Screen(new clsBWM.vert()); float length = (float)(40 / pixelsPerUnit); g.DrawLine(Pens.Red, zero, Screen(new clsBWM.vert(length, 0, 0))); g.DrawLine(Pens.Lime, zero, Screen(new clsBWM.vert(0, length, 0))); g.DrawLine(Pens.DodgerBlue, zero, Screen(new clsBWM.vert(0, 0, length))); }
            if (chkDisplayAABB.Checked) { foreach (var node in previewBounds) { var a = node.BBox_Min; var b = node.BBox_Max; clsBWM.vert[] corners = { new clsBWM.vert(a.x,a.y,a.z), new clsBWM.vert(b.x,a.y,a.z), new clsBWM.vert(b.x,b.y,a.z), new clsBWM.vert(a.x,b.y,a.z), new clsBWM.vert(a.x,a.y,b.z), new clsBWM.vert(b.x,a.y,b.z), new clsBWM.vert(b.x,b.y,b.z), new clsBWM.vert(a.x,b.y,b.z) }; for (int j = 0; j < 4; j++) { g.DrawLine(Pens.Purple, Screen(corners[j]), Screen(corners[(j + 1) % 4])); g.DrawLine(Pens.Purple, Screen(corners[4 + j]), Screen(corners[4 + (j + 1) % 4])); g.DrawLine(Pens.Purple, Screen(corners[j]), Screen(corners[4 + j])); } } }
            if (dragging) g.DrawLine(Pens.White, mouseStart, lastMouse); TextRenderer.DrawText(g, tscProjection.Text + " · " + viewportTool + " · wheel zoom / middle pan / Shift-middle orbit", Font, new Point(8, 8), Color.White);
        }
    }
}
