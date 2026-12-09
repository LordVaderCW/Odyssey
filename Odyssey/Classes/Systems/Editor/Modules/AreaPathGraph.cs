// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>A PTH path point; Index is its list position, not its underlying GFF structure number.</summary>
    public sealed class AreaPathPoint
    {
        /// <summary>Zero-based point index used by path connections.</summary>
        public int Index { get; internal set; }
        /// <summary>World X coordinate.</summary>
        public float X { get; internal set; }
        /// <summary>World Y coordinate.</summary>
        public float Y { get; internal set; }
    }
    /// <summary>A directed edge between two PTH point indices.</summary>
    public sealed class AreaPathConnection
    {
        /// <summary>Source point index.</summary>
        public int Source { get; internal set; }
        /// <summary>Destination point index.</summary>
        public int Destination { get; internal set; }
        internal int Structure;
    }
    /// <summary>PTH graph operations that retain unknown root, point and connection fields.</summary>
    /// <remarks>Uses the engine's original spellings Path_Conections/Conections/First_Conection. Schema checked against PyKotor's resource/generics/pth.py.</remarks>
    public sealed class AreaPathGraph : IDisposable
    {
        private GffDocument document;
        /// <summary>Loads PTH bytes, validating all outgoing ranges and destination indices.</summary>
        public static AreaPathGraph Parse(byte[] bytes, int gameIndex)
        {
            var value = new AreaPathGraph { document = GffDocument.Load(bytes, "area.pth", gameIndex, false) };
            try { if (value.document.Model.FileType.Trim() != "PTH") throw new InvalidDataException("Expected a PTH resource header."); ReadConnections(value.document.Model); return value; } catch { value.Dispose(); throw; }
        }
        /// <summary>Creates an empty path graph for the selected game.</summary>
        public static AreaPathGraph Create(int gameIndex)
        { var model = new clsGFF(gameIndex); List(model, "Path_Points", true); List(model, "Path_Conections", true); return Parse(model.ToByteArray("PTH", false), gameIndex); }
        private static GFFList List(clsGFF model, string name, bool create)
        { var field = model.FindStructureField(model.RootStructure, name); if (field != null) { if (field.Type != GFFField.GFF_List) throw new InvalidDataException(name + " must be a GFF list."); return (GFFList)field.value; } var list = new GFFList(0); if (create) model.AddFieldToStructure(model.RootStructure, name, GFFField.GFF_List, list); return list; }
        private static uint Index(clsGFF model, GFF_Struct row, string name) { var field = model.FindStructureField(row, name); if (field == null) return 0; uint value; if (!UInt32.TryParse(GffValues.Format(field), out value)) throw new InvalidDataException(name + " must be a nonnegative integer."); return value; }
        private static float Position(clsGFF model, GFF_Struct row, string name) { var field = model.FindStructureField(row, name); float value; if (field == null) return 0; if (!Single.TryParse(GffValues.Format(field), NumberStyles.Float, CultureInfo.InvariantCulture, out value) || Single.IsNaN(value) || Single.IsInfinity(value)) throw new InvalidDataException("Path point " + name + " must be finite."); return value; }
        private static List<AreaPathConnection> ReadConnections(clsGFF model)
        {
            var points = List(model, "Path_Points", false); var links = List(model, "Path_Conections", false); if (points.structIndices.Count > 100000 || links.structIndices.Count > 1000000) throw new InvalidDataException("PTH exceeds supported graph size.");
            var result = new List<AreaPathConnection>(); for (int index = 0; index < points.structIndices.Count; index++) { var row = model.GetStructureAt((int)points.structIndices[index]); Position(model, row, "X"); Position(model, row, "Y"); uint start = Index(model, row, "First_Conection"), count = Index(model, row, "Conections"); if ((ulong)start + count > (ulong)links.structIndices.Count) throw new InvalidDataException("Path point " + index + " has an outgoing connection range outside Path_Conections."); for (uint j = 0; j < count; j++) { int structure = (int)links.structIndices[(int)(start + j)]; uint target = Index(model, model.GetStructureAt(structure), "Destination"); if (target >= points.structIndices.Count) throw new InvalidDataException("Path point " + index + " refers to missing destination " + target + "."); result.Add(new AreaPathConnection { Source = index, Destination = (int)target, Structure = structure }); } } return result;
        }
        /// <summary>Point coordinates in reference order.</summary>
        public ReadOnlyCollection<AreaPathPoint> Points { get { var model = document.Model; return List(model, "Path_Points", false).structIndices.Cast<int>().Select((id, index) => new AreaPathPoint { Index = index, X = Position(model, model.GetStructureAt(id), "X"), Y = Position(model, model.GetStructureAt(id), "Y") }).ToList().AsReadOnly(); } }
        /// <summary>All directed connections in point/list order.</summary>
        public ReadOnlyCollection<AreaPathConnection> Connections { get { return ReadConnections(document.Model).AsReadOnly(); } }
        /// <summary>Current PTH bytes; an unchanged graph returns its exact input representation.</summary>
        public byte[] GetBytes() { return document.GetBytes(); }
        /// <summary>Adds a point with no outgoing connections and returns its index.</summary>
        public int AddPoint(float x, float y)
        {
            CheckPosition(x, y); int index = -1; document.Apply(model => { var edges = ReadConnections(model); var points = List(model, "Path_Points", true); index = points.structIndices.Count; int structure = model.AddStructure(new GFF_Struct(0, 2)); points.structIndices.Add(structure); var row = model.GetStructureAt(structure); model.AddFieldToStructure(row, "X", GFFField.GFF_float, x); model.AddFieldToStructure(row, "Y", GFFField.GFF_float, y); WriteConnections(model, edges); }); return index;
        }
        /// <summary>Changes one point position without rebuilding other point/connection fields.</summary>
        public void SetPosition(int index, float x, float y)
        { CheckPosition(x, y); document.Apply(model => { var row = PointRow(model, index); model.SetOrAddStructureField(row, "X", GFFField.GFF_float, x); model.SetOrAddStructureField(row, "Y", GFFField.GFF_float, y); }); }
        /// <summary>Removes a point and its incident edges, remapping remaining destination indices.</summary>
        public void RemovePoint(int index)
        {
            document.Apply(model => { PointRow(model, index); var edges = ReadConnections(model).Where(edge => edge.Source != index && edge.Destination != index).ToList(); List(model, "Path_Points", true).structIndices.RemoveAt(index); foreach (var edge in edges) { if (edge.Source > index) edge.Source--; if (edge.Destination > index) edge.Destination--; } WriteConnections(model, edges); });
        }
        /// <summary>Adds one directed connection if absent. Call twice for a two-way link.</summary>
        public void Connect(int source, int destination)
        { document.Apply(model => { PointRow(model, source); PointRow(model, destination); var edges = ReadConnections(model); if (edges.Any(edge => edge.Source == source && edge.Destination == destination)) return; edges.Add(new AreaPathConnection { Source = source, Destination = destination, Structure = model.AddStructure(new GFF_Struct(0, 3)) }); WriteConnections(model, edges); }); }
        /// <summary>Removes only the specified directed connection; reverse connections remain.</summary>
        public void Disconnect(int source, int destination)
        { document.Apply(model => { PointRow(model, source); PointRow(model, destination); var edges = ReadConnections(model); if (edges.RemoveAll(edge => edge.Source == source && edge.Destination == destination) > 0) WriteConnections(model, edges); }); }
        private static GFF_Struct PointRow(clsGFF model, int index) { var list = List(model, "Path_Points", false); if (index < 0 || index >= list.structIndices.Count) throw new ArgumentOutOfRangeException("index"); return model.GetStructureAt((int)list.structIndices[index]); }
        private static void CheckPosition(float x, float y) { if (Single.IsNaN(x) || Single.IsInfinity(x) || Single.IsNaN(y) || Single.IsInfinity(y)) throw new ArgumentException("Path point coordinates must be finite."); }
        private static void WriteConnections(clsGFF model, List<AreaPathConnection> edges)
        {
            var links = List(model, "Path_Conections", true); links.structIndices.Clear(); var points = List(model, "Path_Points", true);
            for (int index = 0; index < points.structIndices.Count; index++) { var row = model.GetStructureAt((int)points.structIndices[index]); var outgoing = edges.Where(edge => edge.Source == index).ToArray(); model.SetOrAddStructureField(row, "First_Conection", GFFField.GFF_dword, (uint)links.structIndices.Count); model.SetOrAddStructureField(row, "Conections", GFFField.GFF_dword, (uint)outgoing.Length); foreach (var edge in outgoing) { model.SetOrAddStructureField(model.GetStructureAt(edge.Structure), "Destination", GFFField.GFF_dword, (uint)edge.Destination); links.structIndices.Add(edge.Structure); } } ReadConnections(model);
        }
        /// <summary>Releases retained GFF snapshots.</summary>
        public void Dispose() { if (document != null) document.Dispose(); document = null; }
    }
}
