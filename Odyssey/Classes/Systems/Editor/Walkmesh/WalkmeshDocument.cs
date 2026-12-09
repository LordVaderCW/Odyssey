// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Walkmesh
{
    /// <summary>Transactional walkmesh editing with exact untouched bytes, preserved navigation for coordinate edits, and explicit complete navigation rebuilding for topology changes.</summary>
    public sealed partial class WalkmeshDocument
    {
        private byte[] current, saved;
        private readonly List<byte[]> undo = new List<byte[]>(), redo = new List<byte[]>();
        private Dictionary<int, bool> materials = new Dictionary<int, bool>();
        /// <summary>Resource filename.</summary>
        public string Name { get; private set; }
        /// <summary>Source/saved absolute path, or empty for an embedded buffer.</summary>
        public string SourcePath { get; private set; }
        /// <summary>K1=0, K2=1, unspecified=-1.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Whether source edits are prohibited until Save As.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Whether bytes differ from the last accepted save.</summary>
        public bool HasChanges { get { return !current.SequenceEqual(saved); } }
        /// <summary>Whether a prior state is available.</summary>
        public bool CanUndo { get { return !IsReadOnly && undo.Count > 0; } }
        /// <summary>Whether a later state is available.</summary>
        public bool CanRedo { get { return !IsReadOnly && redo.Count > 0; } }
        /// <summary>Loads bounded binary geometry and retains all original resource bytes.</summary>
        public static WalkmeshDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            var model = WalkmeshBinary.Read(bytes); var result = new WalkmeshDocument { current = (byte[])bytes.Clone(), saved = (byte[])bytes.Clone(), Name = Path.GetFileName(name), SourcePath = "", IsReadOnly = readOnly }; result.SelectGame(gameIndex);
            // Existing adjacency can identify present materials without guessing absent material IDs.
            int count = WalkmeshBinary.Int(bytes, 112); if (model.Kind == 1 && count > 0 && count <= model.Faces.Count) foreach (var group in model.Faces.Select((face, index) => new { face.Material, Walk = index < count }).GroupBy(item => item.Material)) if (group.Select(item => item.Walk).Distinct().Count() == 1) result.materials[group.Key] = group.First().Walk;
            return result;
        }
        /// <summary>Reads a file without modifying it.</summary>
        public static WalkmeshDocument LoadFile(string path, int gameIndex, bool readOnly)
        { string full = Path.GetFullPath(path); if (new FileInfo(full).Length > 67108864) throw new InvalidDataException("Walkmesh exceeds 64 MiB."); var result = Load(File.ReadAllBytes(full), Path.GetFileName(full), gameIndex, readOnly); result.SourcePath = full; return result; }
        /// <summary>Creates an empty area or door/placeable mesh. Load a surface table before adding area faces.</summary>
        public static WalkmeshDocument Create(string name, int gameIndex, bool area)
        { byte[] bytes = new byte[136]; Buffer.BlockCopy(Encoding.ASCII.GetBytes("BWM V1.0"), 0, bytes, 0, 8); WalkmeshBinary.Put(bytes, 8, area ? 1 : 0); return Load(bytes, name, gameIndex, false); }
        /// <summary>Returns an independent mutable geometry snapshot. Commit it through Apply rather than mutating a previously returned snapshot.</summary>
        public WalkmeshGeometry ReadGeometry() { return WalkmeshBinary.Read(current); }
        /// <summary>Returns an independent copy of the current binary resource.</summary>
        public byte[] GetBytes() { return (byte[])current.Clone(); }
        /// <summary>Changes game context and clears material definitions when the game changes. The host must reload the matching surface table.</summary>
        public void SelectGame(int gameIndex) { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); if (GameIndex != gameIndex) materials.Clear(); GameIndex = gameIndex; }
        /// <summary>Loads authoritative material walkability from numeric row IDs and the walk column.</summary>
        public void SetSurfaceTable(byte[] bytes)
        {
            var next = new Dictionary<int, bool>(); using (var table = TwoDaDocument.Load(bytes, "surfacemat.2da", GameIndex, true)) { if (!table.Editor.Table.Columns.Contains("walk")) throw new InvalidDataException("Surface table has no walk column."); for (int i = 0; i < table.Editor.RowCount; i++) { int id; if (!Int32.TryParse(table.Editor.GetRowLabel(i), out id) || id < 0 || next.ContainsKey(id)) throw new InvalidDataException("Surface row IDs must be unique nonnegative integers."); string walk = Convert.ToString(table.Editor.Table.Rows[i]["walk"]); if (walk != "0" && walk != "1" && walk != "****") throw new InvalidDataException("Surface walk flags must be 0, 1 or ****."); next.Add(id, walk == "1"); } } materials = next;
        }
        /// <summary>Returns known walkability, or null when no supplied or consistent original definition exists.</summary>
        public bool? IsWalkable(int material) { bool value; return materials.TryGetValue(material, out value) ? (bool?)value : null; }
        /// <summary>Commits one independent draft. Coordinate-only edits patch the original resource; topology/material edits rebuild normals, AABB and full area navigation.</summary>
        /// <remarks>Rebuilt area faces are ordered walkable-first; callers refresh selections after topology changes. Failing edits leave history and bytes unchanged.</remarks>
        public void Apply(Action<WalkmeshGeometry> edit)
        {
            Writable(); if (edit == null) throw new ArgumentNullException("edit"); var prior = ReadGeometry(); var next = ReadGeometry(); edit(next); next.Validate(); if (WalkmeshBinary.SameGeometry(prior, next)) return;
            byte[] bytes = WalkmeshBinary.SameTopology(prior, next) ? WalkmeshBinary.PatchCoordinates(current, next, !prior.Vertices.SequenceEqual(next.Vertices)) : WalkmeshBinary.Rebuild(next, materials); WalkmeshBinary.Read(bytes); Commit(bytes);
        }
        /// <summary>Regenerates normals, plane distances, AABB, adjacency, boundary loops and transitions as one transaction. Requires known walkability and valid manifold geometry.</summary>
        public void Rebuild()
        { Writable(); var bytes = WalkmeshBinary.Rebuild(ReadGeometry(), materials); var report = WalkmeshDiagnostics.Inspect(bytes); if (report.Errors.Count > 0) throw new InvalidDataException("Rebuild validation failed: " + report.Errors[0]); Commit(bytes); }
        /// <summary>Recalculates only face normals and plane distances, preserving geometry, navigation, AABB and opaque bytes.</summary>
        public void RecalculateNormals() { Writable(); Commit(WalkmeshBinary.RecalculateNormals(current, ReadGeometry())); }
        /// <summary>Rebuilds only the AABB tree, preserving face order and all original navigation and transition arrays.</summary>
        public void RebuildAabb() { Writable(); var bytes = WalkmeshBinary.RebuildBounds(current, ReadGeometry()); WalkmeshBinary.Read(bytes); Commit(bytes); }
        /// <summary>Runs geometry and original binary navigation diagnostics without modifying the resource.</summary>
        public DiagnosticReport Validate(int? layoutRoomCount = null)
        {
            var report = WalkmeshDiagnostics.Inspect(current, layoutRoomCount); var model = ReadGeometry(); foreach (int face in model.DegenerateFaces()) report.Error("Face " + face + " has zero area. Move vertices or delete the triangle.");
            if (model.Kind == 1) { int rows = WalkmeshBinary.Int(current, 112); bool known = model.Faces.All(face => materials.ContainsKey(face.Material)); if (known) { int expected = model.Faces.Count(face => materials[face.Material]); if (expected != rows) report.Error("This area has " + expected + " walkable faces but " + rows + " adjacency rows. Rebuild navigation using the matching surface table."); if (model.Faces.Where((face, index) => materials[face.Material] != (index < rows)).Any()) report.Error("Walkable faces are not grouped before non-walkable faces. Rebuild navigation to restore the required order."); } else report.SkippedChecks.Add("Some material IDs have unknown walkability. Supply the matching game's surfacemat.2da to check navigation coverage."); }
            int normals = WalkmeshBinary.Int(current, 92), planes = WalkmeshBinary.Int(current, 96);
            for (int i = 0; i < model.Faces.Count; i++) { float x = BitConverter.ToSingle(current, normals + i * 12), y = BitConverter.ToSingle(current, normals + i * 12 + 4), z = BitConverter.ToSingle(current, normals + i * 12 + 8), plane = BitConverter.ToSingle(current, planes + i * 4); if (new[] { x, y, z, plane }.Any(value => Single.IsNaN(value) || Single.IsInfinity(value))) { report.Error("Face " + i + " has a nonfinite normal or plane distance. Recalculate normals."); continue; } double length = Math.Sqrt((double)x * x + (double)y * y + (double)z * z); if (length < .000001) { report.Error("Face " + i + " has no usable normal. Recalculate normals after repairing its geometry."); continue; } var expected = model.Normal(i); var vertex = model.Vertices[model.Faces[i].A]; if (Math.Abs(length - 1) > .002 || Math.Abs(x - expected.x) + Math.Abs(y - expected.y) + Math.Abs(z - expected.z) > .005 || Math.Abs((double)x * vertex.x + (double)y * vertex.y + (double)z * vertex.z + plane) > .01) report.Warn("Face " + i + " has a normal or plane distance that differs from its vertices. Recalculate normals."); }
            return report;
        }
        private void Writable() { if (IsReadOnly) throw new InvalidOperationException("This walkmesh is read-only. Save a separate copy first."); }
        private void Commit(byte[] bytes) { if (current.SequenceEqual(bytes)) return; undo.Add(current); while (undo.Count > 1 && (undo.Count > 50 || undo.Sum(state => (long)state.Length) > 67108864)) undo.RemoveAt(0); current = bytes; redo.Clear(); }
        /// <summary>Restores the prior exact binary state.</summary>
        public bool Undo() { if (!CanUndo) return false; redo.Add(current); current = undo[undo.Count - 1]; undo.RemoveAt(undo.Count - 1); return true; }
        /// <summary>Reapplies a previously undone exact binary state.</summary>
        public bool Redo() { if (!CanRedo) return false; undo.Add(current); current = redo[redo.Count - 1]; redo.RemoveAt(redo.Count - 1); return true; }
        /// <summary>Accepts an embedded save after the containing document has successfully committed; no files are written and history remains.</summary>
        public void AcceptContainerSave() { Writable(); saved = (byte[])current.Clone(); }
        /// <summary>Saves binary with external-change checks and optional replacement backup. A read-only source requires a different destination.</summary>
        /// <remarks>The host enforces protected installation/project paths before calling.</remarks>
        public string Save(string path, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(path); bool same = String.Equals(SourcePath, full, StringComparison.OrdinalIgnoreCase); if (IsReadOnly && same) throw new InvalidOperationException("Choose a separate destination for this read-only walkmesh.");
            if (same && (!File.Exists(full) || !File.ReadAllBytes(full).SequenceEqual(saved))) throw new IOException("The source walkmesh changed outside this editor. Reopen it or save a separate copy.");
            string extension = Path.GetExtension(full).ToLowerInvariant(); int kind = ReadGeometry().Kind; if (extension == ".wok" && kind != 1 || (extension == ".pwk" || extension == ".dwk") && kind != 0) throw new InvalidDataException("The destination extension does not match the walkmesh type.");
            string backup = ResourceFileWriter.Write(full, current, overwrite, backupExisting); SourcePath = full; Name = Path.GetFileName(full); IsReadOnly = false; saved = (byte[])current.Clone(); return backup;
        }
        /// <summary>Exports legacy ASCII geometry. The ASCII representation cannot preserve all binary navigation/transition metadata; keep the binary original.</summary>
        public string ExportAscii(string parentName) { return new clsBWM(current).ToASCII(parentName); }
    }
}
