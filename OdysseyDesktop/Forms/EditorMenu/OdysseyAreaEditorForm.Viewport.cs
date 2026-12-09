// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Modules;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        private readonly List<AreaWalkmesh> meshes = new List<AreaWalkmesh>();
        private readonly List<string> geometryProblems = new List<string>();
        private AreaInstance[] plottedObjects = new AreaInstance[0];
        private AreaPathPoint[] plottedPaths = new AreaPathPoint[0];
        private AreaPathConnection[] plottedEdges = new AreaPathConnection[0];
        private readonly List<Tuple<string, float, float>> plottedRooms = new List<Tuple<string, float, float>>();
        private double centerX, centerY, pixelsPerUnit = 12;
        private bool geometryFramed, panning;
        private Point lastMouse;
        private string viewportTool = "Select";
        private void InitializeViewport()
        {
            lblViewportPlaceholder.Visible = false; pnlViewport.BackColor = Color.FromArgb(25, 28, 34); pnlViewport.TabStop = true;
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlViewport, true, null);
            cboViewportMode.Items.Clear(); cboViewportMode.Items.Add("Top-down (XY)"); cboViewportMode.SelectedIndex = 0; cboViewportMode.DropDownStyle = ComboBoxStyle.DropDownList;
            stlViewportRenderer.Text = "2D WOK geometry / placements"; stlViewportMode.Text = "Select · wheel zoom · middle-drag pan";
            Wire(() => SetViewportTool("Select"), tsbSelect, mnuViewportSelect); Wire(() => SetViewportTool("Move"), tsbMove, mnuViewportMove); Wire(() => SetViewportTool("Rotate"), tsbRotate, mnuViewportRotate);
            foreach (var item in new[] { tsbShowGrid, tsbShowWalkmesh, tsbShowObjects, tsbShowRooms, tsbShowPathfinding }) { item.CheckOnClick = true; item.Checked = true; item.CheckedChanged += delegate { pnlViewport.Invalidate(); }; }
            Wire(() => FrameSelection(false), tsbFrameSelected, mnuViewportFrameSelected); Wire(() => FrameSelection(true), tsbFrameAll, mnuViewportFrameAll); Wire(() => { pixelsPerUnit = 12; centerX = centerY = 0; FrameSelection(true); }, tsbResetCamera, mnuViewportResetCamera);
            pnlViewport.Paint += PaintViewport; pnlViewport.Resize += delegate { pnlViewport.Invalidate(); };
            pnlViewport.MouseDown += delegate(object sender, MouseEventArgs e) { pnlViewport.Focus(); if (e.Button == MouseButtons.Middle) { panning = true; lastMouse = e.Location; pnlViewport.Capture = true; } else if (e.Button == MouseButtons.Left) Run(() => ClickViewport(e.Location)); };
            pnlViewport.MouseUp += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Middle) { panning = false; pnlViewport.Capture = false; } };
            pnlViewport.MouseMove += delegate(object sender, MouseEventArgs e) { if (panning) { centerX -= (e.X - lastMouse.X) / pixelsPerUnit; centerY += (e.Y - lastMouse.Y) / pixelsPerUnit; lastMouse = e.Location; pnlViewport.Invalidate(); } var point = World(e.Location); stlViewportCoordinates.Text = "X " + point.X.ToString("0.###") + "  Y " + point.Y.ToString("0.###"); };
            pnlViewport.MouseWheel += delegate(object sender, MouseEventArgs e) { var before = World(e.Location); pixelsPerUnit = Math.Max(.001, Math.Min(1000, pixelsPerUnit * Math.Pow(1.2, e.Delta / 120.0))); var after = World(e.Location); centerX += before.X - after.X; centerY += before.Y - after.Y; pnlViewport.Invalidate(); };
        }
        private void SetViewportTool(string tool) { viewportTool = tool; tsbSelect.Checked = tool == "Select"; tsbMove.Checked = tool == "Move"; tsbRotate.Checked = tool == "Rotate"; stlViewportMode.Text = tool == "Select" ? "Select · wheel zoom · middle-drag pan" : tool + ": click destination / facing direction"; pnlViewport.Cursor = tool == "Select" ? Cursors.Default : Cursors.Cross; }
        private PointF Screen(float x, float y) { return new PointF((float)(pnlViewport.ClientSize.Width / 2.0 + (x - centerX) * pixelsPerUnit), (float)(pnlViewport.ClientSize.Height / 2.0 - (y - centerY) * pixelsPerUnit)); }
        private PointF World(Point point) { return new PointF((float)(centerX + (point.X - pnlViewport.ClientSize.Width / 2.0) / pixelsPerUnit), (float)(centerY - (point.Y - pnlViewport.ClientSize.Height / 2.0) / pixelsPerUnit)); }
        private void RefreshGeometry()
        {
            meshes.Clear(); geometryProblems.Clear(); lvwWalkmeshes.Items.Clear(); plottedRooms.Clear(); int[] walkable = new int[0]; var surface = Document.FindResource("surfacemat.2da"); if (surface != null) try { walkable = AreaWalkmesh.ReadWalkableMaterials(surface.GetBytes(), Document.GameIndex); } catch (Exception error) { geometryProblems.Add(error.Message); } else geometryProblems.Add("Configure the matching game or import surfacemat.2da to enable walkable-surface snapping.");
            foreach (var room in Document.ReadLayout().Rooms) plottedRooms.Add(Tuple.Create(room.Name, room.X, room.Y));
            foreach (string name in RoomNames().Select(name => name + ".wok").Union(Document.Resources.Resources.Where(resource => resource.Extension == "wok").Select(resource => resource.Name), StringComparer.OrdinalIgnoreCase)) { var resource = Document.FindResource(name); if (resource == null) { lvwWalkmeshes.Items.Add(new ListViewItem(new[] { name, "", "", "Missing" }) { Tag = name }); continue; }
                try { var mesh = new AreaWalkmesh(name, resource.GetBytes(), walkable); meshes.Add(mesh); lvwWalkmeshes.Items.Add(new ListViewItem(new[] { name, mesh.VertexCount.ToString(), mesh.FaceCount.ToString(), Document.Resources.Find(name) == null ? "Game fallback (read-only)" : "Area buffer" }) { Tag = name }); } catch (Exception error) { geometryProblems.Add(name + ": " + error.Message); lvwWalkmeshes.Items.Add(new ListViewItem(new[] { name, "", "", error.Message }) { Tag = name }); }
            }
            plottedObjects = AreaInstances.Read(Document.ReadGit()).ToArray(); using (var graph = Document.ReadPaths()) { plottedPaths = graph.Points.ToArray(); plottedEdges = graph.Connections.ToArray(); }
            if (!geometryFramed && (meshes.Count > 0 || plottedObjects.Length > 0 || plottedRooms.Count > 0 || plottedPaths.Length > 0)) { FrameSelection(true); geometryFramed = true; }
            stlViewportRenderer.Text = "2D WOK / placements" + (geometryProblems.Count == 0 ? "" : " · " + geometryProblems.Count + " geometry notes"); pnlViewport.Invalidate();
        }
        private float SurfaceHeight(float x, float y, float nearZ)
        { float best = nearZ; double distance = Double.MaxValue; foreach (var mesh in meshes) { float z; int face; if (mesh.TryHeight(x, y, nearZ, out z, out face) && Math.Abs(z - nearZ) < distance) { distance = Math.Abs(z - nearZ); best = z; } } if (distance == Double.MaxValue) throw new InvalidOperationException("No walkable triangle at this position. Check the matching game's surface table and WOK resources, or turn off Snap to walkmesh."); return best; }
        private void FrameSelection(bool all)
        {
            var points = new List<PointF>(); if (all) { foreach (var mesh in meshes) for (int i = 0; i < mesh.VertexCount; i++) { var v = mesh.Vertex(i); points.Add(new PointF(v.x, v.y)); } points.AddRange(plottedObjects.Select(item => new PointF(item.X, item.Y))); points.AddRange(plottedPaths.Select(item => new PointF(item.X, item.Y))); points.AddRange(plottedRooms.Select(item => new PointF(item.Item2, item.Item3))); }
            else if (selection != null) { if (selection.Type == "room") { var mesh = meshes.FirstOrDefault(item => item.Name.Equals(selection.Name + ".wok", StringComparison.OrdinalIgnoreCase)); if (mesh != null) for (int i = 0; i < mesh.VertexCount; i++) { var v = mesh.Vertex(i); points.Add(new PointF(v.x, v.y)); } else { var room = plottedRooms.FirstOrDefault(item => item.Item1 == selection.Name); if (room != null) points.Add(new PointF(room.Item2, room.Item3)); } } else if (selection.Type == "object") { var item = SelectedInstance(); points.Add(new PointF(item.X, item.Y)); } else if (selection.Type == "path") { var item = plottedPaths.FirstOrDefault(value => value.Index == selection.Index); if (item != null) points.Add(new PointF(item.X, item.Y)); } }
            if (points.Count > 0) { double minX = points.Min(point => point.X), maxX = points.Max(point => point.X), minY = points.Min(point => point.Y), maxY = points.Max(point => point.Y); centerX = (minX + maxX) / 2; centerY = (minY + maxY) / 2; pixelsPerUnit = Math.Max(.001, Math.Min(1000, Math.Min(Math.Max(100, pnlViewport.Width - 60) / Math.Max(10, maxX - minX), Math.Max(100, pnlViewport.Height - 60) / Math.Max(10, maxY - minY)))); } tabArea.SelectedTab = tpgViewport; pnlViewport.Invalidate();
        }
        private void ClickViewport(Point location)
        {
            var world = World(location);
            if (viewportTool == "Move" || viewportTool == "Rotate") { RequireWritable(); if (selection == null || selection.Type != "object" && selection.Type != "path") throw new InvalidOperationException("Select a placed object or path point before moving it."); if (viewportTool == "Move") { nudPositionX.Value = (decimal)world.X; nudPositionY.Value = (decimal)world.Y; } else { var item = SelectedInstance(); if (!AreaInstances.SupportsBearing(item.Kind)) throw new InvalidOperationException("This object uses geometry/quaternion orientation, not a scalar bearing."); nudBearing.Value = (decimal)(Math.Atan2(world.Y - item.Y, world.X - item.X) * 180 / Math.PI - 90); } CommitPending(); RefreshDocument(); return; }
            Selection closest = null; double distance = 144; Action<float, float, Selection> consider = (x, y, item) => { var point = Screen(x, y); double value = (point.X - location.X) * (point.X - location.X) + (point.Y - location.Y) * (point.Y - location.Y); if (value < distance) { distance = value; closest = item; } };
            if (tsbShowRooms.Checked) foreach (var room in plottedRooms) consider(room.Item2, room.Item3, new Selection { Type = "room", Name = room.Item1 });
            if (tsbShowPathfinding.Checked) foreach (var point in plottedPaths) consider(point.X, point.Y, new Selection { Type = "path", Index = point.Index });
            if (tsbShowObjects.Checked) foreach (var item in plottedObjects) consider(item.X, item.Y, new Selection { Type = "object", Kind = item.Kind, Index = item.Index }); Select(closest);
        }
        private void PaintViewport(object sender, PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (tsbShowGrid.Checked) { double step = Math.Pow(10, Math.Ceiling(Math.Log10(30 / pixelsPerUnit))); var top = World(Point.Empty); var bottom = World(new Point(pnlViewport.Width, pnlViewport.Height)); using (var pen = new Pen(Color.FromArgb(42, 47, 55))) { for (double x = Math.Floor(top.X / step) * step; x < bottom.X && x < top.X + step * 200; x += step) { var p = Screen((float)x, 0); g.DrawLine(pen, p.X, 0, p.X, pnlViewport.Height); } for (double y = Math.Floor(bottom.Y / step) * step; y < top.Y && y < bottom.Y + step * 200; y += step) { var p = Screen(0, (float)y); g.DrawLine(pen, 0, p.Y, pnlViewport.Width, p.Y); } } }
            if (tsbShowWalkmesh.Checked) using (var edge = new Pen(Color.FromArgb(75, 108, 124))) using (var floor = new SolidBrush(Color.FromArgb(35, 65, 60))) using (var blocked = new SolidBrush(Color.FromArgb(62, 42, 48))) foreach (var mesh in meshes) for (int i = 0; i < mesh.FaceCount; i++) { var face = mesh.Face(i); var a = mesh.Vertex(face.v1); var b = mesh.Vertex(face.v2); var c = mesh.Vertex(face.v3); PointF[] triangle = { Screen(a.x, a.y), Screen(b.x, b.y), Screen(c.x, c.y) }; g.FillPolygon(mesh.IsWalkable(i) ? floor : blocked, triangle); g.DrawPolygon(edge, triangle); }
            if (tsbShowPathfinding.Checked) { using (var pen = new Pen(Color.Goldenrod)) { pen.CustomEndCap = new AdjustableArrowCap(2, 3); foreach (var edge in plottedEdges) { var a = plottedPaths[edge.Source]; var b = plottedPaths[edge.Destination]; if (a.X != b.X || a.Y != b.Y) g.DrawLine(pen, Screen(a.X, a.Y), Screen(b.X, b.Y)); } } foreach (var point in plottedPaths) DrawMarker(g, point.X, point.Y, Color.Gold, point.Index.ToString(), selection != null && selection.Type == "path" && selection.Index == point.Index); }
            if (tsbShowRooms.Checked) foreach (var room in plottedRooms) DrawMarker(g, room.Item2, room.Item3, Color.LightSteelBlue, room.Item1, selection != null && selection.Type == "room" && selection.Name == room.Item1);
            if (tsbShowObjects.Checked) foreach (var item in plottedObjects) { DrawMarker(g, item.X, item.Y, Color.Cyan, "", selection != null && selection.Type == "object" && selection.Kind == item.Kind && selection.Index == item.Index); if (AreaInstances.SupportsBearing(item.Kind)) { var a = Screen(item.X, item.Y); using (var pen = new Pen(Color.Cyan)) g.DrawLine(pen, a, new PointF(a.X + (float)Math.Cos(item.Bearing + Math.PI / 2) * 11, a.Y - (float)Math.Sin(item.Bearing + Math.PI / 2) * 11)); } }
            TextRenderer.DrawText(g, "Top-down WOK triangles and placement markers · no 3D model rendering", Font, new Point(8, 8), Color.White);
        }
        private void DrawMarker(Graphics graphics, float x, float y, Color colour, string label, bool selected)
        { var p = Screen(x, y); if (p.X < -200 || p.Y < -30 || p.X > pnlViewport.Width + 30 || p.Y > pnlViewport.Height + 30) return; using (var brush = new SolidBrush(selected ? Color.OrangeRed : colour)) graphics.FillEllipse(brush, p.X - 4, p.Y - 4, 8, 8); if (selected) graphics.DrawEllipse(Pens.White, p.X - 6, p.Y - 6, 12, 12); if (label.Length > 0) TextRenderer.DrawText(graphics, label, Font, new Point((int)p.X + 6, (int)p.Y + 4), colour); }
    }
}
