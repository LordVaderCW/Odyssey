// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Walkmesh
{
    // BWM V1.0 layout checked against stock K2 data and PyKotor's io_bwm.py.
    // Keep the original document bytes until an explicit edit/rebuild succeeds.
    internal static class WalkmeshBinary
    {
        internal static int Int(byte[] bytes, int offset) { return BitConverter.ToInt32(bytes, offset); }
        internal static void Put(byte[] bytes, int offset, int value) { Buffer.BlockCopy(BitConverter.GetBytes(value), 0, bytes, offset, 4); }
        internal static void Put(byte[] bytes, int offset, float value) { Buffer.BlockCopy(BitConverter.GetBytes(value), 0, bytes, offset, 4); }
        private static clsBWM.vert Vector(byte[] bytes, int offset) { return new clsBWM.vert(BitConverter.ToSingle(bytes, offset), BitConverter.ToSingle(bytes, offset + 4), BitConverter.ToSingle(bytes, offset + 8)); }
        private static void Vector(BinaryWriter writer, clsBWM.vert v) { writer.Write(v.x); writer.Write(v.y); writer.Write(v.z); }
        private static void Vector(byte[] bytes, int offset, clsBWM.vert v) { Put(bytes, offset, v.x); Put(bytes, offset + 4, v.y); Put(bytes, offset + 8, v.z); }
        internal static WalkmeshGeometry Read(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 136 || bytes.Length > 67108864 || Encoding.ASCII.GetString(bytes, 0, 8) != "BWM V1.0") throw new InvalidDataException("Expected a complete BWM V1.0 resource, at most 64 MiB.");
            var spans = new List<Tuple<int, int>> { Tuple.Create(0, 136) }; Action<int, int, int> range = (offset, count, stride) => { if (count < 0 || count > 1000000 || offset < 0 || offset > bytes.Length || (long)count * stride > bytes.Length - offset || count > 0 && offset < 136) throw new InvalidDataException("Walkmesh array lies outside the resource."); if (count > 0) spans.Add(Tuple.Create(offset, checked(offset + count * stride))); };
            int vertices = Int(bytes, 72), faces = Int(bytes, 80); range(Int(bytes, 76), vertices, 12); range(Int(bytes, 84), faces, 12); range(Int(bytes, 88), faces, 4); range(Int(bytes, 92), faces, 12); range(Int(bytes, 96), faces, 4); range(Int(bytes, 104), Int(bytes, 100), 44); range(Int(bytes, 116), Int(bytes, 112), 12); range(Int(bytes, 124), Int(bytes, 120), 8); range(Int(bytes, 132), Int(bytes, 128), 4);
            spans = spans.OrderBy(span => span.Item1).ToList(); for (int i = 1; i < spans.Count; i++) if (spans[i].Item1 < spans[i - 1].Item2) throw new InvalidDataException("Walkmesh arrays overlap.");
            var result = new WalkmeshGeometry { Kind = Int(bytes, 8), Position = Vector(bytes, 60), Header = bytes.Take(136).ToArray() }; for (int i = 0; i < 4; i++) result.Hooks[i] = Vector(bytes, 12 + i * 12);
            for (int i = 0; i < vertices; i++) result.Vertices.Add(Vector(bytes, Int(bytes, 76) + i * 12));
            for (int i = 0; i < faces; i++) { int start = Int(bytes, 84) + i * 12; result.Faces.Add(new WalkmeshTriangle(Int(bytes, start), Int(bytes, start + 4), Int(bytes, start + 8), Int(bytes, Int(bytes, 88) + i * 4))); }
            var used = new HashSet<int>(); for (int i = 0; i < Int(bytes, 120); i++) { int start = Int(bytes, 124) + i * 8, edge = Int(bytes, start), room = Int(bytes, start + 4); if (edge < 0 || edge >= faces * 3 || !used.Add(edge)) throw new InvalidDataException("Invalid or repeated transition boundary edge."); result.Faces[edge / 3].SetTransition(edge % 3, room); }
            using (var opaque = new MemoryStream()) { int previous = 136; foreach (var span in spans.Skip(1)) { if (span.Item1 > previous) opaque.Write(bytes, previous, span.Item1 - previous); previous = span.Item2; } if (previous < bytes.Length) opaque.Write(bytes, previous, bytes.Length - previous); result.Opaque = opaque.ToArray(); }
            result.Validate(); return result;
        }
        internal static bool SameTopology(WalkmeshGeometry first, WalkmeshGeometry second)
        { return first.Kind == second.Kind && first.Vertices.Count == second.Vertices.Count && first.Faces.Count == second.Faces.Count && first.Faces.Zip(second.Faces, (a, b) => a.A == b.A && a.B == b.B && a.C == b.C && a.Material == b.Material && a.Transition0 == b.Transition0 && a.Transition1 == b.Transition1 && a.Transition2 == b.Transition2).All(value => value); }
        internal static bool SameGeometry(WalkmeshGeometry first, WalkmeshGeometry second)
        { return SameTopology(first, second) && first.Position.Equals(second.Position) && first.Hooks.SequenceEqual(second.Hooks) && first.Vertices.SequenceEqual(second.Vertices); }
        // Coordinate-only edits leave navigation, transition, reserved and trailing bytes in place.
        internal static byte[] PatchCoordinates(byte[] original, WalkmeshGeometry model, bool geometryChanged)
        {
            model.Validate(); if (geometryChanged && model.DegenerateFaces().Length > 0) throw new InvalidDataException("Coordinate changes produce a degenerate triangle; repair/delete it before rebuilding.");
            var bytes = (byte[])original.Clone(); for (int i = 0; i < model.Vertices.Count; i++) Vector(bytes, Int(bytes, 76) + i * 12, model.Vertices[i]); Vector(bytes, 60, model.Position); for (int i = 0; i < 4; i++) Vector(bytes, 12 + i * 12, model.Hooks[i]);
            if (!geometryChanged) return bytes;
            for (int i = 0; i < model.Faces.Count; i++) { var n = model.Normal(i); var v = model.Vertices[model.Faces[i].A]; Vector(bytes, Int(bytes, 92) + i * 12, n); float distance = (float)(-((double)n.x * v.x + (double)n.y * v.y + (double)n.z * v.z)); if (Single.IsInfinity(distance) || Single.IsNaN(distance)) throw new InvalidDataException("Face plane distance exceeds float range."); Put(bytes, Int(bytes, 96) + i * 4, distance); }
            int count = Int(bytes, 100), offset = Int(bytes, 104); var active = new HashSet<int>(); var visited = new HashSet<int>(); Func<int, Bounds> update = null;
            update = index => { if (active.Count >= 128 || index < 0 || index >= count || !active.Add(index) || visited.Contains(index)) throw new InvalidDataException("AABB links are invalid or excessively deep. Rebuild the walkmesh before moving geometry."); int at = offset + index * 44, face = Int(bytes, at + 24); Bounds bounds;
                if (face >= 0) { if (face >= model.Faces.Count) throw new InvalidDataException("AABB face is outside the geometry."); bounds = FaceBounds(model, face); } else if (face == -1) bounds = Bounds.Union(update(Int(bytes, at + 36)), update(Int(bytes, at + 40))); else throw new InvalidDataException("Invalid AABB face marker.");
                Vector(bytes, at, bounds.Min); Vector(bytes, at + 12, bounds.Max); active.Remove(index); visited.Add(index); return bounds; };
            if (count > 0) { update(0); if (visited.Count != count) throw new InvalidDataException("Unreachable AABB nodes. Rebuild before moving geometry."); } return bytes;
        }
        private sealed class Bounds
        {
            internal clsBWM.vert Min, Max;
            internal static Bounds Union(Bounds a, Bounds b) { return new Bounds { Min = new clsBWM.vert(Math.Min(a.Min.x, b.Min.x), Math.Min(a.Min.y, b.Min.y), Math.Min(a.Min.z, b.Min.z)), Max = new clsBWM.vert(Math.Max(a.Max.x, b.Max.x), Math.Max(a.Max.y, b.Max.y), Math.Max(a.Max.z, b.Max.z)) }; }
        }
        private sealed class Node { internal Bounds Bounds; internal int Face = -1, Plane, Left = -1, Right = -1; }
        private static Bounds FaceBounds(WalkmeshGeometry model, int index) { var f = model.Faces[index]; var v = new[] { model.Vertices[f.A], model.Vertices[f.B], model.Vertices[f.C] }; return new Bounds { Min = new clsBWM.vert(v.Min(p => p.x), v.Min(p => p.y), v.Min(p => p.z)), Max = new clsBWM.vert(v.Max(p => p.x), v.Max(p => p.y), v.Max(p => p.z)) }; }
        private static double Axis(clsBWM.vert value, int axis) { return axis == 0 ? value.x : axis == 1 ? value.y : value.z; }
        private static List<Node> Tree(WalkmeshGeometry model)
        {
            var nodes = new List<Node>(); if (model.Kind != 1 || model.Faces.Count == 0) return nodes; var bounds = Enumerable.Range(0, model.Faces.Count).Select(index => FaceBounds(model, index)).ToArray(); Func<int[], int> build = null;
            build = faces => { var bound = faces.Select(faceId => bounds[faceId]).Aggregate(Bounds.Union); var node = new Node { Bounds = bound }; int index = nodes.Count; nodes.Add(node); if (faces.Length == 1) { node.Face = faces[0]; return index; } int axis = Enumerable.Range(0, 3).OrderByDescending(a => Axis(bound.Max, a) - Axis(bound.Min, a)).First(); int[] ordered = faces.OrderBy(id => Axis(bounds[id].Min, axis) / 2 + Axis(bounds[id].Max, axis) / 2).ThenBy(id => id).ToArray(); node.Plane = axis + 1; node.Left = build(ordered.Take(ordered.Length / 2).ToArray()); node.Right = build(ordered.Skip(ordered.Length / 2).ToArray()); return index; };
            build(Enumerable.Range(0, model.Faces.Count).ToArray()); return nodes;
        }
        internal static byte[] RecalculateNormals(byte[] original, WalkmeshGeometry model)
        {
            if (model.DegenerateFaces().Length > 0) throw new InvalidDataException("Repair degenerate faces before recalculating normals."); var bytes = (byte[])original.Clone();
            for (int i = 0; i < model.Faces.Count; i++) { var normal = model.Normal(i); var vertex = model.Vertices[model.Faces[i].A]; Vector(bytes, Int(bytes, 92) + i * 12, normal); float distance = (float)(-((double)normal.x * vertex.x + (double)normal.y * vertex.y + (double)normal.z * vertex.z)); if (Single.IsInfinity(distance) || Single.IsNaN(distance)) throw new InvalidDataException("Face plane distance exceeds float range."); Put(bytes, Int(bytes, 96) + i * 4, distance); } return bytes;
        }
        internal static byte[] RebuildBounds(byte[] original, WalkmeshGeometry model)
        {
            var nodes = Tree(model); byte[] payload; using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) { foreach (var node in nodes) { Vector(writer, node.Bounds.Min); Vector(writer, node.Bounds.Max); writer.Write(node.Face); writer.Write(4); writer.Write(node.Plane); writer.Write(node.Left); writer.Write(node.Right); } payload = stream.ToArray(); }
            int offset = nodes.Count == 0 ? 0 : Int(original, 100) == nodes.Count ? Int(original, 104) : original.Length; int length = Math.Max(original.Length, offset + payload.Length); if (length > 67108864) throw new InvalidDataException("AABB rebuild exceeds the 64 MiB resource limit.");
            var bytes = new byte[length]; Buffer.BlockCopy(original, 0, bytes, 0, original.Length); if (payload.Length > 0) Buffer.BlockCopy(payload, 0, bytes, offset, payload.Length); Put(bytes, 100, nodes.Count); Put(bytes, 104, offset); return bytes;
        }
        internal static byte[] Rebuild(WalkmeshGeometry model, IDictionary<int, bool> materials)
        {
            model.Validate(); if (model.DegenerateFaces().Length > 0) throw new InvalidDataException("Delete or repair degenerate triangles before rebuilding.");
            Func<WalkmeshTriangle, bool> walkable = face => { bool value; if (model.Kind == 0) return false; if (materials == null || !materials.TryGetValue(face.Material, out value)) throw new InvalidOperationException("Walkability is unknown for material " + face.Material + ". Load the selected game's surfacemat.2da before rebuilding."); return value; };
            var ordered = model.Faces.Where(walkable).Concat(model.Faces.Where(face => !walkable(face))).ToList(); model.Faces.Clear(); model.Faces.AddRange(ordered); int count = model.Faces.Count(walkable);
            int[] adjacency = Enumerable.Repeat(-1, count * 3).ToArray(); var matches = new Dictionary<long, List<int>>();
            for (int i = 0; i < count; i++) for (int e = 0; e < 3; e++) { var f = model.Faces[i]; long key = WalkmeshGeometry.EdgeKey(f.Vertex(e), f.Vertex((e + 1) % 3)); List<int> edges; if (!matches.TryGetValue(key, out edges)) { edges = new List<int>(); matches.Add(key, edges); } edges.Add(i * 3 + e); }
            foreach (var edges in matches.Values) { if (edges.Count > 2) throw new InvalidDataException("A walkable edge belongs to more than two faces. Repair the non-manifold geometry."); if (edges.Count == 2) { int a = edges[0], b = edges[1]; var fa = model.Faces[a / 3]; var fb = model.Faces[b / 3]; if (fa.Vertex(a % 3) != fb.Vertex((b % 3 + 1) % 3)) throw new InvalidDataException("Adjacent walkable faces have inconsistent winding."); adjacency[a] = b; adjacency[b] = a; } }
            for (int i = 0; i < model.Faces.Count; i++) for (int e = 0; e < 3; e++) if (model.Faces[i].Transition(e) >= 0 && (i >= count || adjacency[i * 3 + e] != -1)) throw new InvalidDataException("Face " + i + " edge " + e + " has a transition on a non-boundary edge. Clear or reassign it before rebuilding.");
            var remaining = new SortedSet<int>(Enumerable.Range(0, adjacency.Length).Where(edge => adjacency[edge] == -1)); var byStart = remaining.GroupBy(edge => model.Faces[edge / 3].Vertex(edge % 3)).ToDictionary(group => group.Key, group => new SortedSet<int>(group)); var boundaries = new List<int>(); var perimeters = new List<int>();
            while (remaining.Count > 0) { int edge = remaining.Min, start = model.Faces[edge / 3].Vertex(edge % 3); while (true) { remaining.Remove(edge); byStart[model.Faces[edge / 3].Vertex(edge % 3)].Remove(edge); boundaries.Add(edge); int end = model.Faces[edge / 3].Vertex((edge % 3 + 1) % 3); if (end == start) break; SortedSet<int> next; if (!byStart.TryGetValue(end, out next) || next.Count == 0) throw new InvalidDataException("Walkable perimeter does not close. Check vertex identities and face winding."); edge = next.Min; } perimeters.Add(boundaries.Count); }
            var tree = Tree(model); byte[] header = (byte[])model.Header.Clone(); Buffer.BlockCopy(Encoding.ASCII.GetBytes("BWM V1.0"), 0, header, 0, 8); Put(header, 8, model.Kind); Vector(header, 60, model.Position); for (int i = 0; i < 4; i++) Vector(header, 12 + i * 12, model.Hooks[i]);
            using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) { writer.Write(header);
                Put(header, 72, model.Vertices.Count); Put(header, 76, (int)stream.Position); foreach (var v in model.Vertices) Vector(writer, v);
                Put(header, 80, model.Faces.Count); Put(header, 84, (int)stream.Position); foreach (var f in model.Faces) { writer.Write(f.A); writer.Write(f.B); writer.Write(f.C); }
                Put(header, 88, (int)stream.Position); foreach (var f in model.Faces) writer.Write(f.Material);
                Put(header, 92, (int)stream.Position); var normals = Enumerable.Range(0, model.Faces.Count).Select(model.Normal).ToArray(); foreach (var normal in normals) Vector(writer, normal);
                Put(header, 96, (int)stream.Position); for (int i = 0; i < model.Faces.Count; i++) { var n = normals[i]; var v = model.Vertices[model.Faces[i].A]; float distance = (float)(-((double)n.x * v.x + (double)n.y * v.y + (double)n.z * v.z)); if (Single.IsInfinity(distance)) throw new InvalidDataException("Face plane distance exceeds float range."); writer.Write(distance); }
                Put(header, 100, tree.Count); Put(header, 104, tree.Count == 0 ? 0 : (int)stream.Position); foreach (var node in tree) { Vector(writer, node.Bounds.Min); Vector(writer, node.Bounds.Max); writer.Write(node.Face); writer.Write(4); writer.Write(node.Plane); writer.Write(node.Left); writer.Write(node.Right); }
                Put(header, 112, count); Put(header, 116, count == 0 ? 0 : (int)stream.Position); foreach (int edge in adjacency) writer.Write(edge);
                Put(header, 120, boundaries.Count); Put(header, 124, boundaries.Count == 0 ? 0 : (int)stream.Position); foreach (int edge in boundaries) { writer.Write(edge); writer.Write(model.Faces[edge / 3].Transition(edge % 3)); }
                Put(header, 128, perimeters.Count); Put(header, 132, perimeters.Count == 0 ? 0 : (int)stream.Position); foreach (int end in perimeters) writer.Write(end);
                writer.Write(model.Opaque); if (stream.Length > 67108864) throw new InvalidDataException("Rebuilt walkmesh exceeds 64 MiB."); stream.Position = 0; writer.Write(header); writer.Flush(); return stream.ToArray();
            }
        }
    }
}
