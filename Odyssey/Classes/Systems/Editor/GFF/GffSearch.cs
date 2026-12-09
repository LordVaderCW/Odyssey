// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GFF
{
    /// <summary>A field location and searchable display value. Indices refer to the flat GFF structure/field arrays.</summary>
    public sealed class GffSearchResult
    {
        /// <summary>Structure index.</summary>
        public int Structure { get; internal set; }
        /// <summary>Field index within that structure.</summary>
        public int Field { get; internal set; }
        /// <summary>Field label.</summary>
        public string Label { get; internal set; }
        /// <summary>Typed GFF value kind.</summary>
        public GFFField Type { get; internal set; }
        /// <summary>Searchable value, including all localized substrings.</summary>
        public string Value { get; internal set; }
    }
    /// <summary>A structural or typed-value difference between GFF resources.</summary>
    public sealed class GffDifference
    {
        /// <summary>Header or structure/field address.</summary>
        public string Path { get; internal set; }
        /// <summary>Value in the first resource, or null when absent.</summary>
        public string Before { get; internal set; }
        /// <summary>Value in the second resource, or null when absent.</summary>
        public string After { get; internal set; }
    }
    /// <summary>Searches, replaces text and compares complete GFF graphs without traversing references recursively.</summary>
    public static class GffSearch
    {
        /// <summary>Finds confirmed CExoLocString references to a TLK entry; numeric fields and script/table references are not inferred.</summary>
        public static ReadOnlyCollection<GffSearchResult> FindStringReference(clsGFF model, int stringReference)
        {
            var result = new List<GffSearchResult>();
            if (stringReference < 0) return result.AsReadOnly();
            for (int structure = 0; structure < model.StructureCount; structure++)
            {
                var fields = model.GetStructureAt(structure).fields;
                for (int index = 0; index < fields.Length; index++)
                    if (fields[index].Type == GFFField.GFF_CExoLocString && ((GFFExoLocString)fields[index].value).StringRef == stringReference)
                        result.Add(new GffSearchResult { Structure = structure, Field = index, Label = fields[index].label, Type = fields[index].Type, Value = GffValues.Format(fields[index]) });
            }
            return result.AsReadOnly();
        }
        /// <summary>Finds fields by label or value, including localized text and unreferenced structures.</summary>
        public static ReadOnlyCollection<GffSearchResult> Find(clsGFF model, string text, bool matchCase)
        {
            var result = new List<GffSearchResult>(); if (String.IsNullOrEmpty(text)) return result.AsReadOnly();
            var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            for (int structure = 0; structure < model.StructureCount; structure++)
            {
                var fields = model.GetStructureAt(structure).fields;
                for (int index = 0; index < fields.Length; index++)
                {
                    var field = fields[index]; string value = GffValues.Format(field);
                    if (field.Type == GFFField.GFF_CExoLocString) value += ": " + String.Join(" | ", (((GFFExoLocString)field.value).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(s => s.value));
                    if (field.label.IndexOf(text, comparison) >= 0 || value.IndexOf(text, comparison) >= 0)
                        result.Add(new GffSearchResult { Structure = structure, Field = index, Label = field.label, Type = field.Type, Value = value });
                }
            }
            return result.AsReadOnly();
        }
        /// <summary>Replaces ordinal case-sensitive text in CExoString, ResRef and localized substrings. Returns changed value count.</summary>
        public static int ReplaceText(clsGFF model, string from, string to)
        {
            if (String.IsNullOrEmpty(from)) throw new ArgumentException("Enter text to replace.", "from");
            int changed = 0;
            foreach (var structure in model.GetStructures()) foreach (var field in structure.fields)
            {
                if (field.Type == GFFField.GFF_CExoString || field.Type == GFFField.GFF_CResRef)
                { string original = Convert.ToString(field.value); string value = original.Replace(from, to ?? ""); if (value != original) { field.value = value; changed++; } }
                else if (field.Type == GFFField.GFF_CExoLocString)
                    foreach (var sub in (((GFFExoLocString)field.value).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>())
                    { string original = sub.value ?? ""; string value = original.Replace(from, to ?? ""); if (value != original) { sub.value = value; changed++; } }
            }
            return changed;
        }
        /// <summary>Compares headers and all ordered structures/fields, retaining type, exact scalar bits, references and localized text.</summary>
        public static ReadOnlyCollection<GffDifference> Compare(clsGFF first, clsGFF second)
        {
            var result = new List<GffDifference>(); var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            var left = GffInterchange.Describe(first, first.FileType); var right = GffInterchange.Describe(second, second.FileType);
            if (left.FileType != right.FileType) result.Add(new GffDifference { Path = "Header/FileType", Before = left.FileType, After = right.FileType });
            for (int s = 0; s < Math.Max(left.Structures.Count, right.Structures.Count); s++)
            {
                var a = s < left.Structures.Count ? left.Structures[s] : null; var b = s < right.Structures.Count ? right.Structures[s] : null;
                if (a == null || b == null || a.Id != b.Id) result.Add(new GffDifference { Path = "Structure " + s + "/ID", Before = a == null ? null : a.Id.ToString(), After = b == null ? null : b.Id.ToString() });
                for (int f = 0; f < Math.Max(a == null ? 0 : a.Fields.Count, b == null ? 0 : b.Fields.Count); f++)
                {
                    string av = a != null && f < a.Fields.Count ? serializer.Serialize(a.Fields[f]) : null;
                    string bv = b != null && f < b.Fields.Count ? serializer.Serialize(b.Fields[f]) : null;
                    if (av != bv) result.Add(new GffDifference { Path = "Structure " + s + "/Field " + f, Before = av, After = bv });
                }
            }
            return result.AsReadOnly();
        }
    }
}
