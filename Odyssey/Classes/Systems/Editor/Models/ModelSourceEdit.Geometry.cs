// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace Odyssey.Classes.Systems.Editor.Models
{
    public sealed partial class ModelSourceEdit
    {
        private static string Number(double value) { if (Double.IsNaN(value) || Double.IsInfinity(value) || Math.Abs(value) > 1e12) throw new ArgumentException("Model values must be finite and within 1e12."); return value.ToString("R", CultureInfo.InvariantCulture); }
        private static string Vector(ModelVector3 value) { return Number(value.X) + " " + Number(value.Y) + " " + Number(value.Z); }
        /// <summary>Copies selected mesh geometry as one source-node XML fragment, remapping vertex identities and retaining UVs and matching skin weights. Specialized indexed arrays require explicit source editing.</summary>
        public string CopyGeometry(int index, IEnumerable<int> vertices, IEnumerable<int> faces)
        {
            var model = AsciiModel.Parse(Text); var node = model.Nodes[index]; var mesh = node.Mesh; if (mesh == null) throw new InvalidOperationException("Select a mesh node.");
            if (node.NodeType != "trimesh" && node.NodeType != "skin" || node.Properties.Keys.Any(key => new[] { "constraints", "normals", "colors", "tangents", "texindices1", "texindices2", "texindices3", "vertskey" }.Contains(key))) throw new InvalidOperationException("Partial copying of specialized indexed payloads requires explicit source editing.");
            int[] chosenFaces = faces.Distinct().OrderBy(value => value).ToArray(); if (chosenFaces.Any(face => face < 0 || face >= mesh.FaceCount)) throw new ArgumentOutOfRangeException("faces");
            int[] chosenVertices = vertices.Concat(chosenFaces.SelectMany(face => new[] { mesh.Faces[face].VertexA, mesh.Faces[face].VertexB, mesh.Faces[face].VertexC })).Distinct().OrderBy(value => value).ToArray(); if (chosenVertices.Any(vertex => vertex < 0 || vertex >= mesh.VertexCount)) throw new ArgumentOutOfRangeException("vertices");
            var mapping = chosenVertices.Select((vertex, target) => new { vertex, target }).ToDictionary(item => item.vertex, item => item.target); var copy = new ModelSourceEdit(Text); string[] sourceVertices = GetNodeRows(index, "verts"), weights = GetNodeRows(index, "weights");
            copy.SetNodeRows(index, "verts", chosenVertices.Select(vertex => sourceVertices[vertex])); if (weights.Length > 0) copy.SetNodeRows(index, "weights", chosenVertices.Select(vertex => weights[vertex]));
            copy.SetNodeRows(index, "faces", chosenFaces.Select(face => { var f = mesh.Faces[face]; return String.Join(" ", new[] { mapping[f.VertexA], mapping[f.VertexB], mapping[f.VertexC], f.SmoothingGroup, f.TextureA, f.TextureB, f.TextureC, f.MaterialIndex }.Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray()); }));
            var builder = new StringBuilder(); using (var writer = XmlWriter.Create(builder, new XmlWriterSettings { OmitXmlDeclaration = true })) { writer.WriteStartElement("OdysseyModelNodes"); writer.WriteAttributeString("version", "1"); writer.WriteElementString("Node", copy.GetNodeSource(index)); writer.WriteEndElement(); } return builder.ToString();
        }
        /// <summary>Sets a local node transform. ASCII nodes support uniform scale; nonuniform scaling belongs to explicit mesh vertex edits.</summary>
        public void SetNodeTransform(int index, ModelTransform transform)
        {
            if (transform.Scale.X != transform.Scale.Y || transform.Scale.X != transform.Scale.Z) throw new ArgumentException("ASCII node scale is uniform. Select mesh vertices for nonuniform scaling.");
            var q = transform.Rotation.Normalized(); double angle = 2 * Math.Acos(Math.Max(-1, Math.Min(1, q.W))), sin = Math.Sqrt(Math.Max(0, 1 - q.W * q.W)); var axis = sin < 1e-10 ? ModelVector3.UnitZ : new ModelVector3(q.X / sin, q.Y / sin, q.Z / sin);
            SetNodeProperty(index, "position", Vector(transform.Position)); SetNodeProperty(index, "orientation", Vector(axis) + " " + Number(angle)); SetNodeProperty(index, "scale", Number(transform.Scale.X));
        }
        /// <summary>Transforms chosen mesh vertices around a pivot, in stored node-local coordinates. UVs, faces, weights and unknown source remain unchanged.</summary>
        public void TransformVertices(int index, IEnumerable<int> selected, ModelVector3 pivot, ModelTransform transform)
        {
            var mesh = AsciiModel.Parse(Text).Nodes[index].Mesh; if (mesh == null) throw new InvalidOperationException("The node has no mesh."); var indices = new HashSet<int>(selected); if (indices.Any(vertex => vertex < 0 || vertex >= mesh.VertexCount)) throw new ArgumentOutOfRangeException("selected");
            var matrix = transform.ToMatrix(); string[] rows = GetNodeRows(index, "verts"); foreach (int vertex in indices) rows[vertex] = Vector(matrix.TransformPoint(mesh.Vertices[vertex] - pivot) + pivot); SetNodeRows(index, "verts", rows);
        }
        /// <summary>Normalizes explicit skin weights without changing bone identities or geometry.</summary>
        public void NormalizeSkinWeights(int index)
        {
            var mesh = AsciiModel.Parse(Text).Nodes[index].Mesh; if (mesh == null || !mesh.HasSkinWeights) throw new InvalidOperationException("This node has no explicit skin weights."); mesh.NormaliseSkinWeights();
            SetNodeRows(index, "weights", mesh.SkinWeights.Select(row => String.Join(" ", row.Select(weight => weight.BoneName + " " + Number(weight.Weight)).ToArray())));
        }
        /// <summary>Welds coincident selected vertices within a tolerance. Differing skin weights and specialized vertex-indexed payloads are refused; UV seams remain separate texture indices.</summary>
        public int WeldVertices(int index, IEnumerable<int> selected, double tolerance)
        {
            if (tolerance < 0 || Double.IsNaN(tolerance) || Double.IsInfinity(tolerance)) throw new ArgumentException("Use a finite nonnegative weld tolerance.");
            var model = AsciiModel.Parse(Text); var node = model.Nodes[index]; var mesh = node.Mesh; if (mesh == null) throw new InvalidOperationException("This node has no mesh.");
            if (node.NodeType != "trimesh" && node.NodeType != "skin") throw new InvalidOperationException("Welding specialized nodes may invalidate their vertex-indexed payloads. Edit their source explicitly.");
            string[] specialized = { "constraints", "normals", "colors", "tangents", "texindices1", "texindices2", "texindices3", "vertskey" }; Block block = Node(index); if (lines.Skip(block.Start).Take(block.End - block.Start).Any(line => line.Words.Length > 0 && specialized.Contains(line.Words[0].ToLowerInvariant()))) throw new InvalidOperationException("This node contains additional vertex-indexed arrays. Welding requires remapping those payloads first.");
            var chosen = new HashSet<int>(selected); if (chosen.Any(vertex => vertex < 0 || vertex >= mesh.VertexCount)) throw new ArgumentOutOfRangeException("selected");
            if (chosen.Count > 10000) throw new InvalidOperationException("Select at most 10,000 vertices per weld operation.");
            string[] vertices = GetNodeRows(index, "verts"), weights = GetNodeRows(index, "weights"); var survivors = new List<int>(); int[] map = new int[mesh.VertexCount]; int removed = 0;
            for (int i = 0; i < mesh.VertexCount; i++) { int representative = -1; if (chosen.Contains(i)) foreach (int prior in survivors) if (chosen.Contains(prior) && (mesh.Vertices[i] - mesh.Vertices[prior]).Length <= tolerance && (weights.Length == 0 || weights[i] == weights[prior])) { representative = prior; break; } if (representative < 0) { map[i] = survivors.Count; survivors.Add(i); } else { map[i] = map[representative]; removed++; } }
            if (removed == 0) return 0; var faces = new List<string>(); foreach (var face in mesh.Faces) { int a = map[face.VertexA], b = map[face.VertexB], c = map[face.VertexC]; if (a == b || b == c || a == c) continue; faces.Add(String.Join(" ", new[] { a, b, c, face.SmoothingGroup, face.TextureA, face.TextureB, face.TextureC, face.MaterialIndex }.Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray())); }
            SetNodeRows(index, "verts", survivors.Select(vertex => vertices[vertex])); if (weights.Length > 0) SetNodeRows(index, "weights", survivors.Select(vertex => weights[vertex])); SetNodeRows(index, "faces", faces); return removed;
        }
    }

    /// <summary>Derived mesh attributes for diagnostics and previews; model compilation regenerates its binary normals/tangent data.</summary>
    public static class ModelMeshAttributes
    {
        /// <summary>Calculates one smoothing-aware normal per face corner.</summary>
        public static ModelVector3[] Normals(ModelMesh mesh)
        { if (mesh == null) throw new ArgumentNullException("mesh"); mesh.Validate(); return ModelGeometryMath.CalculateCornerNormals(mesh.Vertices, mesh.Faces.Select(face => new[] { face.VertexA, face.VertexB, face.VertexC }).ToArray(), mesh.Faces.Select(face => face.SmoothingGroup).ToArray()); }
        /// <summary>Calculates face-corner tangent XYZ and handedness W from source UVs. Zero-area UV triangles are explicitly rejected.</summary>
        public static ModelVector4[] Tangents(ModelMesh mesh)
        {
            var normals = Normals(mesh); if (mesh.TextureVertexCount == 0) throw new InvalidOperationException("Tangent calculation requires texture coordinates."); var result = new ModelVector4[mesh.FaceCount * 3];
            for (int i = 0; i < mesh.FaceCount; i++) { var face = mesh.Faces[i]; var a = mesh.Vertices[face.VertexA]; var b = mesh.Vertices[face.VertexB]; var c = mesh.Vertices[face.VertexC]; var uvA = mesh.TextureVertices[face.TextureA]; var uvB = mesh.TextureVertices[face.TextureB]; var uvC = mesh.TextureVertices[face.TextureC]; var edge1 = b - a; var edge2 = c - a; double u1 = uvB.X - uvA.X, v1 = uvB.Y - uvA.Y, u2 = uvC.X - uvA.X, v2 = uvC.Y - uvA.Y, determinant = u1 * v2 - u2 * v1;
                if (Math.Abs(determinant) < 1e-15) throw new InvalidDataException("Face " + i + " has degenerate UVs; tangents cannot be calculated."); var tangent = (edge1 * v2 - edge2 * v1) / determinant; var bitangent = (edge2 * u1 - edge1 * u2) / determinant;
                for (int corner = 0; corner < 3; corner++) { var n = normals[i * 3 + corner]; var t = (tangent - n * ModelVector3.Dot(n, tangent)).Normalized(); double sign = ModelVector3.Dot(ModelVector3.Cross(n, t), bitangent) < 0 ? -1 : 1; result[i * 3 + corner] = new ModelVector4(t.X, t.Y, t.Z, sign); }
            } return result;
        }
    }
}
