// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Walkmesh
{
    /// <summary>One triangle and its per-edge room transitions. Edge 0 is A→B, 1 B→C, 2 C→A; -1 means no transition.</summary>
    public sealed class WalkmeshTriangle
    {
        /// <summary>First vertex index.</summary>
        public int A { get; set; }
        /// <summary>Second vertex index.</summary>
        public int B { get; set; }
        /// <summary>Third vertex index.</summary>
        public int C { get; set; }
        /// <summary>surfacemat.2da row ID.</summary>
        public int Material { get; set; }
        /// <summary>Room index on A→B, or -1.</summary>
        public int Transition0 { get; set; }
        /// <summary>Room index on B→C, or -1.</summary>
        public int Transition1 { get; set; }
        /// <summary>Room index on C→A, or -1.</summary>
        public int Transition2 { get; set; }
        /// <summary>Creates a triangle without room transitions.</summary>
        public WalkmeshTriangle(int a, int b, int c, int material) { A = a; B = b; C = c; Material = material; Transition0 = Transition1 = Transition2 = -1; }
        /// <summary>Returns an edge start vertex.</summary>
        public int Vertex(int edge) { if (edge < 0 || edge > 2) throw new ArgumentOutOfRangeException("edge"); return edge == 0 ? A : edge == 1 ? B : C; }
        /// <summary>Returns an edge transition.</summary>
        public int Transition(int edge) { if (edge < 0 || edge > 2) throw new ArgumentOutOfRangeException("edge"); return edge == 0 ? Transition0 : edge == 1 ? Transition1 : Transition2; }
        /// <summary>Sets one edge's room transition. Rebuilding rejects transitions on internal or non-walkable edges.</summary>
        public void SetTransition(int edge, int room) { if (room < -1) throw new ArgumentOutOfRangeException("room"); if (edge == 0) Transition0 = room; else if (edge == 1) Transition1 = room; else if (edge == 2) Transition2 = room; else throw new ArgumentOutOfRangeException("edge"); }
        internal WalkmeshTriangle Copy() { return new WalkmeshTriangle(A, B, C, Material) { Transition0 = Transition0, Transition1 = Transition1, Transition2 = Transition2 }; }
    }
    /// <summary>An independent mutable draft used inside WalkmeshDocument.Apply. Vertex identities are indices; equal positions are never implicitly welded.</summary>
    public sealed class WalkmeshGeometry
    {
        /// <summary>Mutable vertex array; callers remap face indices when editing this list directly.</summary>
        public List<clsBWM.vert> Vertices { get; private set; }
        /// <summary>Mutable triangles. Full rebuilding orders walkable faces first, so face ordinals may change.</summary>
        public List<WalkmeshTriangle> Faces { get; private set; }
        /// <summary>0 for PWK/DWK; 1 for area WOK.</summary>
        public int Kind { get; set; }
        /// <summary>Stored header position; no implicit vertex translation is applied.</summary>
        public clsBWM.vert Position { get; set; }
        /// <summary>Relative and absolute use-position vectors in original order.</summary>
        public clsBWM.vert[] Hooks { get; private set; }
        internal byte[] Header, Opaque;
        internal WalkmeshGeometry() { Vertices = new List<clsBWM.vert>(); Faces = new List<WalkmeshTriangle>(); Hooks = new clsBWM.vert[4]; Header = new byte[136]; Opaque = new byte[0]; }
        /// <summary>Adds a finite point and returns its index.</summary>
        public int AddVertex(float x, float y, float z) { var v = new clsBWM.vert(x, y, z); Finite(v); Vertices.Add(v); return Vertices.Count - 1; }
        /// <summary>Adds a triangle; final range/degeneracy checks run before committing the document.</summary>
        public int AddFace(int a, int b, int c, int material) { Faces.Add(new WalkmeshTriangle(a, b, c, material)); return Faces.Count - 1; }
        /// <summary>Deletes vertices and incident faces, remapping surviving indices.</summary>
        public void DeleteVertices(IEnumerable<int> indices)
        {
            var remove = CheckedVertices(indices); var mapping = new int[Vertices.Count]; int next = 0; for (int i = 0; i < mapping.Length; i++) mapping[i] = remove.Contains(i) ? -1 : next++;
            Faces.RemoveAll(face => remove.Contains(face.A) || remove.Contains(face.B) || remove.Contains(face.C));
            foreach (var face in Faces) { face.A = mapping[face.A]; face.B = mapping[face.B]; face.C = mapping[face.C]; }
            for (int i = Vertices.Count - 1; i >= 0; i--) if (remove.Contains(i)) Vertices.RemoveAt(i);
        }
        /// <summary>Deletes selected triangle ordinals.</summary>
        public void DeleteFaces(IEnumerable<int> indices) { var selected = indices.Distinct().OrderByDescending(value => value).ToArray(); foreach (int index in selected) if (index < 0 || index >= Faces.Count) throw new ArgumentOutOfRangeException("indices"); foreach (int index in selected) Faces.RemoveAt(index); }
        private HashSet<int> CheckedVertices(IEnumerable<int> indices) { var selected = new HashSet<int>(indices); if (selected.Any(index => index < 0 || index >= Vertices.Count)) throw new ArgumentOutOfRangeException("indices"); return selected; }
        /// <summary>Reverses winding while keeping transitions attached to the same geometric edges.</summary>
        public void FlipFace(int index) { var face = Faces[index]; int b = face.B; face.B = face.C; face.C = b; int transition = face.Transition0; face.Transition0 = face.Transition2; face.Transition2 = transition; }
        /// <summary>Splits an edge and every incident triangle at its midpoint. Outer transition IDs remain attached to their edges.</summary>
        public int SplitEdge(int faceIndex, int edge)
        {
            var source = Faces[faceIndex]; int a = source.Vertex(edge), b = source.Vertex((edge + 1) % 3); var incident = Incident(a, b); if (incident.Count > 2) throw new InvalidOperationException("Cannot split a non-manifold edge shared by more than two faces.");
            var va = Vertices[a]; var vb = Vertices[b]; int middle = AddVertex((float)(((double)va.x + vb.x) / 2), (float)(((double)va.y + vb.y) / 2), (float)(((double)va.z + vb.z) / 2));
            foreach (var match in incident) { var original = Faces[match.Item1]; int e = match.Item2, first = original.Vertex(e), second = original.Vertex((e + 1) % 3), opposite = original.Vertex((e + 2) % 3); var left = new WalkmeshTriangle(first, middle, opposite, original.Material) { Transition0 = original.Transition(e), Transition2 = original.Transition((e + 2) % 3) }; var right = new WalkmeshTriangle(middle, second, opposite, original.Material) { Transition0 = original.Transition(e), Transition1 = original.Transition((e + 1) % 3) }; Faces[match.Item1] = left; Faces.Add(right); } return middle;
        }
        /// <summary>Flips the shared diagonal of two oppositely wound adjacent triangles; exterior transitions remain attached to their endpoints.</summary>
        public void FlipEdge(int faceIndex, int edge)
        {
            var originalNormal = Normal(faceIndex);
            var first = Faces[faceIndex]; int a = first.Vertex(edge), b = first.Vertex((edge + 1) % 3); var incident = Incident(a, b); if (incident.Count != 2) throw new InvalidOperationException("Flip Edge needs exactly two adjacent triangles."); var other = incident.First(item => item.Item1 != faceIndex); var second = Faces[other.Item1];
            if (second.Vertex(other.Item2) != b || second.Vertex((other.Item2 + 1) % 3) != a) throw new InvalidOperationException("The shared edge has inconsistent winding. Correct the face orientation first.");
            if (first.Transition(edge) != -1 || second.Transition(other.Item2) != -1) throw new InvalidOperationException("Clear the shared edge transition before flipping it.");
            int p = first.Vertex((edge + 2) % 3), q = second.Vertex((other.Item2 + 2) % 3); if (p == q) throw new InvalidOperationException("The two triangles have the same opposite vertex.");
            var transitions = new Dictionary<long, int>(); foreach (var face in new[] { first, second }) for (int e = 0; e < 3; e++) if (face.Transition(e) >= 0) transitions[EdgeKey(face.Vertex(e), face.Vertex((e + 1) % 3))] = face.Transition(e);
            var replacements = new[] { new WalkmeshTriangle(p, q, b, first.Material), new WalkmeshTriangle(q, p, a, second.Material) }; foreach (var face in replacements) for (int e = 0; e < 3; e++) { int transition; if (transitions.TryGetValue(EdgeKey(face.Vertex(e), face.Vertex((e + 1) % 3)), out transition)) face.SetTransition(e, transition); }
            var otherNormal = Normal(other.Item1); Faces[faceIndex] = replacements[0]; Faces[other.Item1] = replacements[1];
            var nextFirst = Normal(faceIndex); var nextSecond = Normal(other.Item1);
            if ((double)originalNormal.x * nextFirst.x + (double)originalNormal.y * nextFirst.y + (double)originalNormal.z * nextFirst.z <= 0 || (double)otherNormal.x * nextSecond.x + (double)otherNormal.y * nextSecond.y + (double)otherNormal.z * nextSecond.z <= 0) throw new InvalidOperationException("Flipping this diagonal would collapse or reverse a face. Choose another edge or edit the topology explicitly.");
        }
        private List<Tuple<int, int>> Incident(int a, int b) { var result = new List<Tuple<int, int>>(); for (int i = 0; i < Faces.Count; i++) for (int e = 0; e < 3; e++) if (EdgeKey(Faces[i].Vertex(e), Faces[i].Vertex((e + 1) % 3)) == EdgeKey(a, b)) result.Add(Tuple.Create(i, e)); return result; }
        internal static long EdgeKey(int a, int b) { return ((long)Math.Min(a, b) << 32) | (uint)Math.Max(a, b); }
        /// <summary>Welds selected vertices within tolerance of the first selected point. Collapsed triangles are removed; transition-bearing collapsed faces are refused.</summary>
        public int Weld(IEnumerable<int> indices, float tolerance)
        {
            if (Single.IsNaN(tolerance) || Single.IsInfinity(tolerance) || tolerance < 0) throw new ArgumentOutOfRangeException("tolerance"); var ordered = indices.Distinct().ToArray(); CheckedVertices(ordered); if (ordered.Length < 2) throw new ArgumentException("Select at least two vertices.");
            int target = ordered[0]; var origin = Vertices[target]; var remove = new HashSet<int>(ordered.Skip(1).Where(index => Distance(origin, Vertices[index]) <= tolerance)); if (remove.Count == 0) return 0;
            foreach (var face in Faces) { if (remove.Contains(face.A)) face.A = target; if (remove.Contains(face.B)) face.B = target; if (remove.Contains(face.C)) face.C = target; }
            foreach (var face in Faces.Where(face => face.A == face.B || face.B == face.C || face.C == face.A)) if (face.Transition0 >= 0 || face.Transition1 >= 0 || face.Transition2 >= 0) throw new InvalidOperationException("Welding would collapse a face with a room transition. Clear or reassign that transition first.");
            Faces.RemoveAll(face => face.A == face.B || face.B == face.C || face.C == face.A); DeleteVertices(remove); return remove.Count;
        }
        /// <summary>Transforms selected vertices around a pivot: scale, Euler X/Y/Z rotation in degrees, then translation. Header position/hooks are independent.</summary>
        public void Transform(IEnumerable<int> indices, clsBWM.vert pivot, clsBWM.vert translation, clsBWM.vert degrees, clsBWM.vert scale)
        {
            Finite(pivot); Finite(translation); Finite(degrees); Finite(scale); var selected = CheckedVertices(indices); double rx = degrees.x * Math.PI / 180, ry = degrees.y * Math.PI / 180, rz = degrees.z * Math.PI / 180;
            foreach (int index in selected) { var v = Vertices[index]; double x = ((double)v.x - pivot.x) * scale.x, y = ((double)v.y - pivot.y) * scale.y, z = ((double)v.z - pivot.z) * scale.z; double yy = y * Math.Cos(rx) - z * Math.Sin(rx), zz = y * Math.Sin(rx) + z * Math.Cos(rx); y = yy; z = zz; double xx = x * Math.Cos(ry) + z * Math.Sin(ry); zz = -x * Math.Sin(ry) + z * Math.Cos(ry); x = xx; z = zz; xx = x * Math.Cos(rz) - y * Math.Sin(rz); yy = x * Math.Sin(rz) + y * Math.Cos(rz); var value = new clsBWM.vert((float)(xx + pivot.x + translation.x), (float)(yy + pivot.y + translation.y), (float)(z + pivot.z + translation.z)); Finite(value); Vertices[index] = value; }
        }
        internal static double Distance(clsBWM.vert a, clsBWM.vert b) { double x = (double)a.x - b.x, y = (double)a.y - b.y, z = (double)a.z - b.z; return Math.Sqrt(x * x + y * y + z * z); }
        internal static void Finite(clsBWM.vert v) { if (new[] { v.x, v.y, v.z }.Any(value => Single.IsNaN(value) || Single.IsInfinity(value))) throw new ArgumentException("Walkmesh coordinates must be finite."); }
        /// <summary>Returns a unit triangle normal; zero indicates a degenerate face.</summary>
        public clsBWM.vert Normal(int index)
        { var face = Faces[index]; var a = Vertices[face.A]; var b = Vertices[face.B]; var c = Vertices[face.C]; double ux = (double)b.x - a.x, uy = (double)b.y - a.y, uz = (double)b.z - a.z, vx = (double)c.x - a.x, vy = (double)c.y - a.y, vz = (double)c.z - a.z; double x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, length = Math.Sqrt(x * x + y * y + z * z); return length <= 1e-15 ? new clsBWM.vert() : new clsBWM.vert((float)(x / length), (float)(y / length), (float)(z / length)); }
        /// <summary>Returns face ordinals with zero area or repeated vertex indices.</summary>
        public int[] DegenerateFaces() { return Enumerable.Range(0, Faces.Count).Where(index => { var n = Normal(index); return n.x == 0 && n.y == 0 && n.z == 0; }).ToArray(); }
        internal void Validate()
        {
            if (Kind < 0 || Kind > 1 || Vertices.Count > 500000 || Faces.Count > 500000) throw new InvalidDataException("Walkmesh type/count exceeds supported bounds."); Finite(Position); foreach (var hook in Hooks) Finite(hook); foreach (var vertex in Vertices) Finite(vertex);
            foreach (var face in Faces) { if (face == null || face.A < 0 || face.B < 0 || face.C < 0 || face.A >= Vertices.Count || face.B >= Vertices.Count || face.C >= Vertices.Count || face.Material < 0) throw new InvalidDataException("A triangle has invalid vertex indices or material ID."); for (int e = 0; e < 3; e++) if (face.Transition(e) < -1) throw new InvalidDataException("Room transitions must be -1 or a nonnegative room index."); }
        }
    }
}
