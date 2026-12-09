// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Walkmesh
{
    /// <summary>One directed triangle edge and its stored navigation relationship.</summary>
    public sealed class WalkmeshEdge
    {
        /// <summary>Face * 3 + local edge index.</summary>
        public int Index { get; internal set; }
        /// <summary>Start vertex index.</summary>
        public int Start { get; internal set; }
        /// <summary>End vertex index.</summary>
        public int End { get; internal set; }
        /// <summary>Adjacent directed edge; -1 is an open boundary, -2 means this face has no stored navigation row.</summary>
        public int Adjacent { get; internal set; }
        /// <summary>Destination room index, or -1.</summary>
        public int Transition { get; internal set; }
    }
    public sealed partial class WalkmeshDocument
    {
        /// <summary>Lists directed edges using the original adjacency rows, including malformed adjacency values for diagnostics.</summary>
        public ReadOnlyCollection<WalkmeshEdge> Edges()
        {
            var model = ReadGeometry(); var result = new List<WalkmeshEdge>(); int count = WalkmeshBinary.Int(current, 112), offset = WalkmeshBinary.Int(current, 116);
            for (int face = 0; face < model.Faces.Count; face++) for (int edge = 0; edge < 3; edge++) { var triangle = model.Faces[face]; result.Add(new WalkmeshEdge { Index = face * 3 + edge, Start = triangle.Vertex(edge), End = triangle.Vertex((edge + 1) % 3), Adjacent = face < count ? WalkmeshBinary.Int(current, offset + face * 12 + edge * 4) : -2, Transition = triangle.Transition(edge) }); } return result.AsReadOnly();
        }
        /// <summary>Imports legacy ASCII geometry into a new modified binary document and rebuilds supported navigation. Binary-only transition metadata cannot be recovered from ASCII.</summary>
        public static WalkmeshDocument ImportAscii(string text, string name, int gameIndex, bool area, byte[] surfaceTable)
        {
            if (text == null || text.Length > 16777216) throw new InvalidDataException("ASCII walkmesh is missing or exceeds 16 MiB."); var legacy = new clsBWM(); using (var reader = new StringReader(text)) legacy.ParseASCIIWalkMesh(reader); legacy.ValidateGeometry();
            var result = Create(name, gameIndex, area); if (surfaceTable != null) result.SetSurfaceTable(surfaceTable);
            result.Apply(model => { model.Vertices.AddRange(legacy.verts); for (int i = 0; i < legacy.FaceCount; i++) { var face = legacy.GetFace(i); model.AddFace(face.v1, face.v2, face.v3, legacy.GetWalkType(i)); } model.Position = legacy.Position; }); return result;
        }
        /// <summary>Serializes selected vertices/faces as an SDK XML fragment. Face vertices are included once by identity; coordinates are invariant round-trip strings.</summary>
        public string CopyFragment(IEnumerable<int> vertexIndices, IEnumerable<int> faceIndices)
        {
            var model = ReadGeometry(); int[] faces = faceIndices.Distinct().OrderBy(value => value).ToArray(); if (faces.Any(index => index < 0 || index >= model.Faces.Count)) throw new ArgumentOutOfRangeException("faceIndices"); int[] vertices = vertexIndices.Concat(faces.SelectMany(index => new[] { model.Faces[index].A, model.Faces[index].B, model.Faces[index].C })).Distinct().OrderBy(value => value).ToArray(); if (vertices.Any(index => index < 0 || index >= model.Vertices.Count)) throw new ArgumentOutOfRangeException("vertexIndices");
            var map = vertices.Select((index, next) => new { index, next }).ToDictionary(item => item.index, item => item.next); var xml = new XmlDocument(); var root = xml.CreateElement("OdysseyWalkmeshFragment"); root.SetAttribute("version", "1"); xml.AppendChild(root);
            foreach (int index in vertices) { var v = model.Vertices[index]; var row = xml.CreateElement("Vertex"); row.SetAttribute("x", v.x.ToString("R", CultureInfo.InvariantCulture)); row.SetAttribute("y", v.y.ToString("R", CultureInfo.InvariantCulture)); row.SetAttribute("z", v.z.ToString("R", CultureInfo.InvariantCulture)); root.AppendChild(row); }
            foreach (int index in faces) { var f = model.Faces[index]; var row = xml.CreateElement("Face"); row.SetAttribute("a", map[f.A].ToString(CultureInfo.InvariantCulture)); row.SetAttribute("b", map[f.B].ToString(CultureInfo.InvariantCulture)); row.SetAttribute("c", map[f.C].ToString(CultureInfo.InvariantCulture)); row.SetAttribute("material", f.Material.ToString(CultureInfo.InvariantCulture)); for (int edge = 0; edge < 3; edge++) row.SetAttribute("transition" + edge, f.Transition(edge).ToString(CultureInfo.InvariantCulture)); root.AppendChild(row); } return xml.OuterXml;
        }
        /// <summary>Appends an SDK XML fragment as a single undoable edit. Returns new vertex indices. No external XML resources are read.</summary>
        public int[] PasteFragment(string text, clsBWM.vert translation)
        {
            if (text == null || text.Length > 16777216) throw new InvalidDataException("Walkmesh fragment is missing or exceeds 16 MiB."); WalkmeshGeometry.Finite(translation);
            var xml = new XmlDocument { XmlResolver = null }; using (var reader = XmlReader.Create(new StringReader(text), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 16777216 })) xml.Load(reader);
            if (xml.DocumentElement == null || xml.DocumentElement.Name != "OdysseyWalkmeshFragment" || xml.DocumentElement.GetAttribute("version") != "1") throw new InvalidDataException("Expected an Odyssey walkmesh fragment, version 1.");
            var draft = new WalkmeshGeometry(); foreach (XmlElement row in xml.DocumentElement.ChildNodes.OfType<XmlElement>()) { if (row.Name == "Vertex") draft.AddVertex(Single.Parse(row.GetAttribute("x"), CultureInfo.InvariantCulture), Single.Parse(row.GetAttribute("y"), CultureInfo.InvariantCulture), Single.Parse(row.GetAttribute("z"), CultureInfo.InvariantCulture)); else if (row.Name == "Face") { var f = new WalkmeshTriangle(Int32.Parse(row.GetAttribute("a"), CultureInfo.InvariantCulture), Int32.Parse(row.GetAttribute("b"), CultureInfo.InvariantCulture), Int32.Parse(row.GetAttribute("c"), CultureInfo.InvariantCulture), Int32.Parse(row.GetAttribute("material"), CultureInfo.InvariantCulture)); for (int e = 0; e < 3; e++) f.SetTransition(e, Int32.Parse(row.GetAttribute("transition" + e), CultureInfo.InvariantCulture)); draft.Faces.Add(f); } else throw new InvalidDataException("Unknown walkmesh fragment element: " + row.Name); }
            draft.Validate(); draft.Transform(Enumerable.Range(0, draft.Vertices.Count), new clsBWM.vert(), translation, new clsBWM.vert(), new clsBWM.vert(1, 1, 1)); int[] added = null;
            Apply(model => { int start = model.Vertices.Count; added = Enumerable.Range(start, draft.Vertices.Count).ToArray(); model.Vertices.AddRange(draft.Vertices); foreach (var face in draft.Faces) { var copy = face.Copy(); copy.A += start; copy.B += start; copy.C += start; model.Faces.Add(copy); } }); return added;
        }
    }
}
