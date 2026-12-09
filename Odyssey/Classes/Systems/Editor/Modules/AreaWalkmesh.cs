// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Read-only triangle queries over the stored coordinates of an area WOK resource.</summary>
    /// <remarks>Stock room WOK vertices are already placed in area space; no LYT/header translation is implicitly added. Surface walkability is supplied from the selected game's surfacemat.2da. Queries do not simulate game collision, doors or scripts.</remarks>
    public sealed class AreaWalkmesh
    {
        private readonly clsBWM mesh;
        private readonly HashSet<int> walkable;
        /// <summary>Resource name used by diagnostics.</summary>
        public string Name { get; private set; }
        /// <summary>Number of stored vertices.</summary>
        public int VertexCount { get { return mesh.VertexCount; } }
        /// <summary>Number of stored triangles.</summary>
        public int FaceCount { get { return mesh.FaceCount; } }
        /// <summary>Parses a bounded binary WOK without changing its resource bytes.</summary>
        public AreaWalkmesh(string name, byte[] bytes, IEnumerable<int> walkableMaterials)
        { if (bytes == null || bytes.Length > 67108864) throw new InvalidDataException("Walkmesh is missing or exceeds 64 MiB."); if (bytes.Length < 12 || BitConverter.ToUInt32(bytes, 8) != 1) throw new InvalidDataException("Area geometry queries require a WOK/BWM of area type 1."); Name = name; mesh = new clsBWM(bytes); walkable = new HashSet<int>(walkableMaterials ?? Enumerable.Empty<int>()); }
        /// <summary>Returns the material IDs marked walk=1 by the selected game's surface table.</summary>
        public static int[] ReadWalkableMaterials(byte[] tableBytes, int gameIndex)
        {
            using (var table = TwoDaDocument.Load(tableBytes, "surfacemat.2da", gameIndex, true)) { if (!table.Editor.Table.Columns.Contains("walk")) throw new InvalidDataException("surfacemat.2da has no walk column."); var result = new List<int>(); for (int index = 0; index < table.Editor.RowCount; index++) { int id; if (!Int32.TryParse(table.Editor.GetRowLabel(index), NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) throw new InvalidDataException("Surface material row labels must be numeric IDs."); if (Convert.ToString(table.Editor.Table.Rows[index]["walk"]) == "1") result.Add(id); } return result.ToArray(); }
        }
        /// <summary>Returns one vertex as an independent value.</summary>
        public clsBWM.vert Vertex(int index) { return mesh.GetVertex(index); }
        /// <summary>Returns one face's three vertex indices.</summary>
        public clsBWM.face Face(int index) { return mesh.GetFace(index); }
        /// <summary>Returns a triangle's surface material ID.</summary>
        public int Material(int index) { return mesh.GetWalkType(index); }
        /// <summary>Whether the selected game's surface table marks the triangle walkable.</summary>
        public bool IsWalkable(int index) { return walkable.Contains(Material(index)); }
        /// <summary>Finds the walkable triangle height at X/Y nearest the supplied Z, allowing multi-level rooms. Returns false outside all eligible triangles.</summary>
        public bool TryHeight(float x, float y, float nearZ, out float z, out int faceIndex)
        {
            z = 0; faceIndex = -1; double best = Double.MaxValue; if (new[] { x, y, nearZ }.Any(number => Single.IsNaN(number) || Single.IsInfinity(number))) throw new ArgumentException("Height queries require finite coordinates.");
            for (int index = 0; index < mesh.FaceCount; index++) { if (!IsWalkable(index)) continue; var face = mesh.GetFace(index); var a = mesh.GetVertex(face.v1); var b = mesh.GetVertex(face.v2); var c = mesh.GetVertex(face.v3); double denominator = ((double)b.y - c.y) * (a.x - c.x) + ((double)c.x - b.x) * (a.y - c.y); if (Math.Abs(denominator) < 1e-12) continue;
                double first = (((double)b.y - c.y) * (x - c.x) + ((double)c.x - b.x) * (y - c.y)) / denominator; double second = (((double)c.y - a.y) * (x - c.x) + ((double)a.x - c.x) * (y - c.y)) / denominator; double third = 1 - first - second; if (first < -1e-6 || second < -1e-6 || third < -1e-6) continue; double height = first * a.z + second * b.z + third * c.z; double distance = Math.Abs(height - nearZ); if (distance < best) { best = distance; z = (float)height; faceIndex = index; }
            } return faceIndex >= 0;
        }
    }
}
