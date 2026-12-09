// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Supported GIT placement lists.</summary>
    public enum AreaObjectKind
    {
        /// <summary>UTC creature placement.</summary>
        Creature,
        /// <summary>UTD door placement.</summary>
        Door,
        /// <summary>UTP placeable placement.</summary>
        Placeable,
        /// <summary>UTM store placement.</summary>
        Merchant,
        /// <summary>UTT trigger polygon.</summary>
        Trigger,
        /// <summary>UTW waypoint placement.</summary>
        Waypoint,
        /// <summary>UTE encounter polygon and spawn points.</summary>
        Encounter,
        /// <summary>UTS sound placement.</summary>
        Sound,
        /// <summary>Camera position and quaternion.</summary>
        Camera
    }
    /// <summary>A GIT instance address and independent display snapshot.</summary>
    public sealed class AreaInstance
    {
        /// <summary>Placement category.</summary>
        public AreaObjectKind Kind { get; internal set; }
        /// <summary>Position within the category's GIT list.</summary>
        public int Index { get; internal set; }
        /// <summary>Underlying structure index for property inspection.</summary>
        public int Structure { get; internal set; }
        /// <summary>Template resource name; cameras have none.</summary>
        public string Template { get; internal set; }
        /// <summary>Instance tag when stored, or camera identifier.</summary>
        public string Tag { get; internal set; }
        /// <summary>World X coordinate.</summary>
        public float X { get; internal set; }
        /// <summary>World Y coordinate.</summary>
        public float Y { get; internal set; }
        /// <summary>World Z coordinate.</summary>
        public float Z { get; internal set; }
        /// <summary>Game bearing in radians; zero for categories without a scalar bearing.</summary>
        public float Bearing { get; internal set; }
    }
    /// <summary>GIT instance operations for use inside AreaDocument.EditGit, preserving unrelated fields and nested instance data.</summary>
    /// <remarks>Schema checked against stock K2 placements and PyKotor's resource/generics/git.py. Camera quaternion editing is separate from scalar-bearing transforms.</remarks>
    public static class AreaInstances
    {
        private static readonly string[] Lists = { "Creature List", "Door List", "Placeable List", "StoreList", "TriggerList", "WaypointList", "Encounter List", "SoundList", "CameraList" };
        private static readonly string[] Extensions = { "utc", "utd", "utp", "utm", "utt", "utw", "ute", "uts", "" };
        private static readonly int[] StructureTypes = { 4, 8, 9, 11, 1, 5, 7, 6, 14 };
        /// <summary>Returns the selected category's template extension, or empty for cameras.</summary>
        public static string TemplateExtension(AreaObjectKind kind) { CheckKind(kind); return Extensions[(int)kind]; }
        /// <summary>Returns the exact engine list name.</summary>
        public static string ListName(AreaObjectKind kind) { CheckKind(kind); return Lists[(int)kind]; }
        /// <summary>Whether this category stores a scalar/game-facing bearing.</summary>
        public static bool SupportsBearing(AreaObjectKind kind) { return kind == AreaObjectKind.Creature || kind == AreaObjectKind.Door || kind == AreaObjectKind.Placeable || kind == AreaObjectKind.Merchant || kind == AreaObjectKind.Waypoint; }
        private static bool VectorBearing(AreaObjectKind kind) { return kind == AreaObjectKind.Creature || kind == AreaObjectKind.Merchant || kind == AreaObjectKind.Waypoint; }
        private static void CheckKind(AreaObjectKind kind) { if ((int)kind < 0 || (int)kind >= Lists.Length) throw new ArgumentOutOfRangeException("kind"); }
        private static GFFList List(clsGFF model, AreaObjectKind kind, bool create)
        { string name = ListName(kind); var field = model.FindStructureField(model.RootStructure, name); if (field != null) { if (field.Type != GFFField.GFF_List) throw new InvalidDataException(name + " is not a GFF list."); return (GFFList)field.value; } var list = new GFFList(0); if (create) model.AddFieldToStructure(model.RootStructure, name, GFFField.GFF_List, list); return list; }
        /// <summary>Gets the structure index for a checked instance address.</summary>
        public static int StructureIndex(clsGFF model, AreaObjectKind kind, int index) { var list = List(model, kind, false); if (index < 0 || index >= list.structIndices.Count) throw new ArgumentOutOfRangeException("index"); return (int)list.structIndices[index]; }
        private static string String(clsGFF model, GFF_Struct row, string name, string fallback) { var field = model.FindStructureField(row, name); return field == null ? fallback : Convert.ToString(field.value, CultureInfo.InvariantCulture); }
        private static float Number(clsGFF model, GFF_Struct row, string name, float fallback) { var field = model.FindStructureField(row, name); if (field == null) return fallback; float value; if (!Single.TryParse(GffValues.Format(field), NumberStyles.Float, CultureInfo.InvariantCulture, out value) || Single.IsNaN(value) || Single.IsInfinity(value)) throw new InvalidDataException(name + " must contain a finite coordinate."); return value; }
        /// <summary>Lists independent placement snapshots in category/list order.</summary>
        public static ReadOnlyCollection<AreaInstance> Read(clsGFF model)
        {
            var result = new List<AreaInstance>(); foreach (AreaObjectKind kind in Enum.GetValues(typeof(AreaObjectKind))) { var list = List(model, kind, false); for (int index = 0; index < list.structIndices.Count; index++) { int id = (int)list.structIndices[index]; var row = model.GetStructureAt(id); var instance = new AreaInstance { Kind = kind, Index = index, Structure = id, Template = String(model, row, kind == AreaObjectKind.Merchant ? "ResRef" : "TemplateResRef", ""), Tag = String(model, row, kind == AreaObjectKind.Camera ? "CameraID" : "Tag", "") };
                    if (kind == AreaObjectKind.Camera) { var field = model.FindStructureField(row, "Position"); var value = field == null ? new GFFType17(0, 0, 0) : field.value as GFFType17; if (value == null) throw new InvalidDataException("Camera Position must be a GFF vector."); instance.X = value.f1; instance.Y = value.f2; instance.Z = value.f3; }
                    else { bool shortNames = kind == AreaObjectKind.Door || kind == AreaObjectKind.Placeable; instance.X = Number(model, row, shortNames ? "X" : "XPosition", 0); instance.Y = Number(model, row, shortNames ? "Y" : "YPosition", 0); instance.Z = Number(model, row, shortNames ? "Z" : "ZPosition", 0); }
                    if (VectorBearing(kind)) { double angle = Math.Atan2(Number(model, row, "YOrientation", 0), Number(model, row, "XOrientation", 1)) - Math.PI / 2; if (angle < -Math.PI) angle += Math.PI * 2; instance.Bearing = (float)angle; } else if (SupportsBearing(kind)) instance.Bearing = Number(model, row, "Bearing", 0); CheckFinite(instance.X, instance.Y, instance.Z, instance.Bearing); result.Add(instance);
                } } return result.AsReadOnly();
        }
        /// <summary>Creates one placement from an explicit template reference. Polygon instances start without geometry and must be completed before play.</summary>
        public static int Add(clsGFF model, AreaObjectKind kind, string template, float x, float y, float z)
        {
            CheckKind(kind); CheckFinite(x, y, z); if (kind != AreaObjectKind.Camera) ArchiveResource.ValidateName(template); var list = List(model, kind, true); int index = list.structIndices.Count; int id = model.AddStructure(new GFF_Struct(0, StructureTypes[(int)kind])); list.structIndices.Add(id); var row = model.GetStructureAt(id);
            if (kind == AreaObjectKind.Camera) { var ids = Read(model).Where(item => item.Kind == AreaObjectKind.Camera && item.Index != index).Select(item => Int32.Parse(item.Tag)).ToArray(); int next = 0; while (ids.Contains(next)) next++; model.AddFieldToStructure(row, "CameraID", GFFField.GFF_int, next); model.AddFieldToStructure(row, "Orientation", GFFField.GFF_Type16, new GFFType16(1, 0, 0, 0)); model.AddFieldToStructure(row, "FieldOfView", GFFField.GFF_float, 45f); model.AddFieldToStructure(row, "Pitch", GFFField.GFF_float, 0f); model.AddFieldToStructure(row, "Height", GFFField.GFF_float, 0f); model.AddFieldToStructure(row, "MicRange", GFFField.GFF_float, 0f); }
            else model.AddFieldToStructure(row, kind == AreaObjectKind.Merchant ? "ResRef" : "TemplateResRef", GFFField.GFF_CResRef, template);
            if (kind == AreaObjectKind.Trigger || kind == AreaObjectKind.Encounter) model.AddFieldToStructure(row, "Geometry", GFFField.GFF_List, new GFFList(0));
            if (kind == AreaObjectKind.Encounter) model.AddFieldToStructure(row, "SpawnPointList", GFFField.GFF_List, new GFFList(0));
            if (kind == AreaObjectKind.Sound) model.AddFieldToStructure(row, "GeneratedType", GFFField.GFF_dword, (uint)0);
            if (kind == AreaObjectKind.Door || kind == AreaObjectKind.Trigger) { model.AddFieldToStructure(row, "Tag", GFFField.GFF_CExoString, template); model.AddFieldToStructure(row, "LinkedTo", GFFField.GFF_CExoString, ""); model.AddFieldToStructure(row, "LinkedToModule", GFFField.GFF_CResRef, ""); model.AddFieldToStructure(row, "LinkedToFlags", GFFField.GFF_byte, (byte)0); model.AddFieldToStructure(row, "TransitionDestin", GFFField.GFF_CExoLocString, new GFFExoLocString("")); }
            if (kind == AreaObjectKind.Waypoint) { model.AddFieldToStructure(row, "Tag", GFFField.GFF_CExoString, template); foreach (string field in new[] { "LocalizedName", "Description", "MapNote" }) model.AddFieldToStructure(row, field, GFFField.GFF_CExoLocString, new GFFExoLocString("")); model.AddFieldToStructure(row, "HasMapNote", GFFField.GFF_byte, (byte)0); model.AddFieldToStructure(row, "MapNoteEnabled", GFFField.GFF_byte, (byte)0); }
            SetTransform(model, kind, index, x, y, z, SupportsBearing(kind) ? (float?)0 : null); return index;
        }
        /// <summary>Sets position and optionally bearing. Null bearing preserves exact existing orientation values, including camera quaternions.</summary>
        public static void SetTransform(clsGFF model, AreaObjectKind kind, int index, float x, float y, float z, float? bearing)
        {
            CheckFinite(x, y, z); if (bearing.HasValue) { CheckFinite(bearing.Value); if (!SupportsBearing(kind)) throw new InvalidOperationException("This instance has no scalar bearing; edit its geometry/quaternion fields separately."); } var row = model.GetStructureAt(StructureIndex(model, kind, index));
            if (kind == AreaObjectKind.Camera) model.SetOrAddStructureField(row, "Position", GFFField.GFF_Type17, new GFFType17(x, y, z)); else { bool shortNames = kind == AreaObjectKind.Door || kind == AreaObjectKind.Placeable; model.SetOrAddStructureField(row, shortNames ? "X" : "XPosition", GFFField.GFF_float, x); model.SetOrAddStructureField(row, shortNames ? "Y" : "YPosition", GFFField.GFF_float, y); model.SetOrAddStructureField(row, shortNames ? "Z" : "ZPosition", GFFField.GFF_float, z); }
            if (bearing.HasValue) { if (VectorBearing(kind)) { double angle = bearing.Value + Math.PI / 2; model.SetOrAddStructureField(row, "XOrientation", GFFField.GFF_float, (float)Math.Cos(angle)); model.SetOrAddStructureField(row, "YOrientation", GFFField.GFF_float, (float)Math.Sin(angle)); } else model.SetOrAddStructureField(row, "Bearing", GFFField.GFF_float, bearing.Value); }
        }
        /// <summary>Removes the list entry, retaining unreferenced GFF structures so unrelated/shared data is not lost.</summary>
        public static void Remove(clsGFF model, AreaObjectKind kind, int index) { StructureIndex(model, kind, index); List(model, kind, true).structIndices.RemoveAt(index); }
        /// <summary>Duplicates one instance and its nested graph, preserving unknown fields; duplicated cameras receive an unused ID.</summary>
        public static int Duplicate(clsGFF model, AreaObjectKind kind, int index)
        {
            int source = StructureIndex(model, kind, index); var clone = GffValues.CloneField(model, model, new GFF_Field(GFFField.GFF_Struct, "Instance", source)); var list = List(model, kind, true); int result = list.structIndices.Count; int structure = Convert.ToInt32(clone.value);
            if (kind == AreaObjectKind.Camera) { var ids = Read(model).Where(item => item.Kind == kind).Select(item => Int32.Parse(item.Tag)).ToArray(); int next = 0; while (ids.Contains(next)) next++; model.SetOrAddStructureField(model.GetStructureAt(structure), "CameraID", GFFField.GFF_int, next); } list.structIndices.Add(structure); return result;
        }
        /// <summary>Exports one instance with nested fields in a GFF root field named Instance.</summary>
        public static byte[] Export(clsGFF model, AreaObjectKind kind, int index)
        { var output = new clsGFF(model.GameVersionIndex); var field = GffValues.CloneField(model, output, new GFF_Field(GFFField.GFF_Struct, "Instance", StructureIndex(model, kind, index))); output.RootStructure.fields = new[] { field }; output.RootStructure.fieldCount = 1; output.AddFieldToStructure(output.RootStructure, "Kind", GFFField.GFF_int, (int)kind); return output.ToByteArray("GFF", false); }
        /// <summary>Imports an exported placement graph into the appropriate category. Camera IDs are made unique.</summary>
        public static int Import(clsGFF model, byte[] bytes, out AreaObjectKind kind)
        {
            var input = new clsGFF(bytes, model.GameVersionIndex, false); var category = input.FindStructureField(input.RootStructure, "Kind"); var instance = input.FindStructureField(input.RootStructure, "Instance"); if (category == null || instance == null || instance.Type != GFFField.GFF_Struct) throw new InvalidDataException("Import a GFF placement exported with AreaInstances.Export."); kind = (AreaObjectKind)Convert.ToInt32(category.value); CheckKind(kind); var copied = GffValues.CloneField(input, model, instance); int structure = Convert.ToInt32(copied.value); if (model.GetStructureAt(structure).type != StructureTypes[(int)kind]) throw new InvalidDataException("Placement structure type does not match its declared category."); var list = List(model, kind, true); int index = list.structIndices.Count;
            if (kind == AreaObjectKind.Camera) { var ids = Read(model).Where(item => item.Kind == AreaObjectKind.Camera).Select(item => Int32.Parse(item.Tag)).ToArray(); int next = 0; while (ids.Contains(next)) next++; model.SetOrAddStructureField(model.GetStructureAt(structure), "CameraID", GFFField.GFF_int, next); } list.structIndices.Add(structure); Read(model); return index;
        }
        /// <summary>Replaces one placement with an exported/editable Instance graph of the same category.</summary>
        public static void Replace(clsGFF model, AreaObjectKind kind, int index, byte[] bytes)
        {
            StructureIndex(model, kind, index); var input = new clsGFF(bytes, model.GameVersionIndex, false); var category = input.FindStructureField(input.RootStructure, "Kind"); var instance = input.FindStructureField(input.RootStructure, "Instance");
            if (category == null || Convert.ToInt32(category.value) != (int)kind || instance == null || instance.Type != GFFField.GFF_Struct) throw new InvalidDataException("The edited Instance graph must retain its placement category.");
            var copied = GffValues.CloneField(input, model, instance); int structure = Convert.ToInt32(copied.value); if (model.GetStructureAt(structure).type != StructureTypes[(int)kind]) throw new InvalidDataException("Placement structure type does not match the category."); List(model, kind, true).structIndices[index] = structure; Read(model);
        }
        /// <summary>Reports placement issues that require repair/review before gameplay.</summary>
        public static List<string> Validate(clsGFF model)
        {
            var result = new List<string>(); ReadOnlyCollection<AreaInstance> instances; try { instances = Read(model); } catch (Exception error) { result.Add(error.Message); return result; }
            foreach (var item in instances) { if (item.Kind != AreaObjectKind.Camera && System.String.IsNullOrWhiteSpace(item.Template)) result.Add(item.Kind + " " + item.Index + " has no template reference."); if (item.Kind == AreaObjectKind.Trigger || item.Kind == AreaObjectKind.Encounter) { var geometry = model.FindStructureField(model.GetStructureAt(item.Structure), "Geometry"); if (geometry == null || geometry.Type != GFFField.GFF_List || ((GFFList)geometry.value).structIndices.Count < 3) result.Add(item.Kind + " " + item.Index + " needs at least three polygon points before gameplay."); } }
            foreach (var duplicate in instances.Where(item => item.Kind == AreaObjectKind.Camera).GroupBy(item => item.Tag).Where(group => group.Count() > 1)) result.Add("Camera ID " + duplicate.Key + " is used more than once."); return result;
        }
        private static void CheckFinite(params float[] numbers) { if (numbers.Any(number => Single.IsNaN(number) || Single.IsInfinity(number))) throw new ArgumentException("Placement transforms require finite numbers."); }
    }
}
