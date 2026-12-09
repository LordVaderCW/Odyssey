// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GFF
{
    /// <summary>Graph-aware GFF structure and field operations for use inside GffDocument.Apply.</summary>
    public static class GffEditing
    {
        /// <summary>Removes exactly one field by ordinal, preserving all other fields and referenced structures.</summary>
        public static void RemoveField(clsGFF model, int structureIndex, int fieldIndex)
        {
            var structure = model.GetStructureAt(structureIndex);
            if (fieldIndex < 0 || fieldIndex >= structure.fields.Length) throw new ArgumentOutOfRangeException("fieldIndex");
            structure.fields = structure.fields.Where((field, i) => i != fieldIndex).ToArray(); structure.fieldCount = structure.fields.Length;
            model.RebuildListRegistry();
        }
        /// <summary>Renames one field, refusing duplicate labels in its containing structure.</summary>
        public static void RenameField(clsGFF model, int structureIndex, int fieldIndex, string label)
        {
            var structure = model.GetStructureAt(structureIndex);
            if (structure.fields.Where((f, i) => i != fieldIndex).Any(f => f.label == label)) throw new InvalidOperationException("This structure already has a field named " + label + ".");
            structure.fields[fieldIndex].label = label; model.ValidateStructures();
        }
        /// <summary>Moves a field within its containing structure without changing its type or value.</summary>
        public static void MoveField(clsGFF model, int structureIndex, int from, int to)
        {
            var structure = model.GetStructureAt(structureIndex);
            if (from < 0 || from >= structure.fields.Length || to < 0 || to >= structure.fields.Length) throw new ArgumentOutOfRangeException("to");
            var fields = structure.fields.ToList(); var item = fields[from]; fields.RemoveAt(from); fields.Insert(to, item); structure.fields = fields.ToArray();
        }
        /// <summary>Deletes a non-root structure only when no other structure references it. Remaining references are remapped.</summary>
        public static void RemoveStructure(clsGFF model, int index)
        {
            if (index <= 0 || index >= model.StructureCount) throw new InvalidOperationException("The root structure cannot be deleted. Select a non-root structure.");
            foreach (var structure in model.GetStructures().Where((s, i) => i != index))
                foreach (var field in structure.fields)
                    if ((field.Type == GFFField.GFF_Struct && Convert.ToInt32(field.value) == index) ||
                        (field.Type == GFFField.GFF_List && ((GFFList)field.value).structIndices.Cast<object>().Any(v => Convert.ToInt32(v) == index)))
                        throw new InvalidOperationException("Structure " + index + " is still referenced. Remove its STRUCT field or list entry before deleting the structure itself.");
            var retained = model.GetStructures().Where((s, i) => i != index).ToArray();
            model.g_structArr = retained; Remap(model, old => old > index ? old - 1 : old);
        }
        /// <summary>Reorders a non-root structure and remaps every STRUCT/list reference to preserve the graph.</summary>
        public static void MoveStructure(clsGFF model, int from, int to)
        {
            if (from <= 0 || from >= model.StructureCount || to <= 0 || to >= model.StructureCount) throw new InvalidOperationException("Move structures within positions 1 through " + (model.StructureCount - 1) + "; the root stays at zero.");
            var old = model.GetStructures(); var reordered = old.ToList(); var item = reordered[from]; reordered.RemoveAt(from); reordered.Insert(to, item);
            var map = Enumerable.Range(0, old.Length).ToDictionary(i => i, i => reordered.IndexOf(old[i]));
            model.g_structArr = reordered.ToArray(); Remap(model, index => map[index]);
        }
        private static void Remap(clsGFF model, Func<int, int> map)
        {
            foreach (var structure in model.GetStructures()) foreach (var field in structure.fields)
            {
                if (field.Type == GFFField.GFF_Struct) field.value = map(Convert.ToInt32(field.value));
                else if (field.Type == GFFField.GFF_List)
                {
                    var list = (GFFList)field.value;
                    for (int i = 0; i < list.structIndices.Count; i++) list.structIndices[i] = map(Convert.ToInt32(list.structIndices[i]));
                }
            }
            model.RebuildListRegistry(); model.ValidateStructures();
        }
        /// <summary>Creates an independent document containing one field and all its referenced structures, for clipboard interchange.</summary>
        public static clsGFF CopyField(clsGFF source, int structureIndex, int fieldIndex)
        {
            var result = new clsGFF(source.GameVersionIndex);
            var field = GffValues.CloneField(source, result, source.GetStructureAt(structureIndex).fields[fieldIndex]);
            result.RootStructure.fields = new[] { field }; result.RootStructure.fieldCount = 1;
            return new clsGFF(result.ToByteArray("GFF", false), source.GameVersionIndex, false);
        }
    }
}
