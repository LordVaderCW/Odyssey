// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GFF
{
    /// <summary>Typed GFF values for UI hosts and lossless interchange. Parsing uses invariant culture.</summary>
    public static class GffValues
    {
        /// <summary>Returns display text, or exact floating-point bit patterns for interchange. Localized text uses separate entries.</summary>
        public static string Format(GFF_Field field, bool exact = false)
        {
            switch (field.Type)
            {
                case GFFField.GFF_char: return unchecked((sbyte)(byte)Convert.ToChar(field.value)).ToString(CultureInfo.InvariantCulture);
                case GFFField.GFF_float: return Float(Convert.ToSingle(field.value), exact);
                case GFFField.GFF_double: return exact ? "bits:" + BitConverter.DoubleToInt64Bits(Convert.ToDouble(field.value)).ToString("X16") : Convert.ToDouble(field.value).ToString("R", CultureInfo.InvariantCulture);
                case GFFField.GFF_Void: return Convert.ToBase64String(((GFFVoid)field.value).bytes ?? new byte[0]);
                case GFFField.GFF_List: return String.Join(",", ((GFFList)field.value).structIndices.Cast<object>().Select(v => Convert.ToInt32(v).ToString(CultureInfo.InvariantCulture)));
                case GFFField.GFF_CExoLocString: var loc = (GFFExoLocString)field.value; return "StrRef " + loc.StringRef + "; " + (loc.subStringArr == null ? 0 : loc.subStringArr.Length) + " localized strings";
                case GFFField.GFF_Type16: var rotation = (GFFType16)field.value; return String.Join(", ", new[] { Float(rotation.f1, exact), Float(rotation.f2, exact), Float(rotation.f3, exact), Float(rotation.f4, exact) });
                case GFFField.GFF_Type17: var vector = (GFFType17)field.value; return String.Join(", ", new[] { Float(vector.f1, exact), Float(vector.f2, exact), Float(vector.f3, exact) });
                default: return Convert.ToString(field.value, CultureInfo.InvariantCulture);
            }
        }
        /// <summary>Parses a scalar, structure index, comma-separated list of indices, base64 blob or vector. Overflows fail before editing.</summary>
        public static object Parse(GFFField type, string value)
        {
            value = value ?? ""; var culture = CultureInfo.InvariantCulture;
            switch (type)
            {
                case GFFField.GFF_byte: return Byte.Parse(value, culture);
                case GFFField.GFF_char: return (char)unchecked((byte)SByte.Parse(value, culture));
                case GFFField.GFF_word: return UInt16.Parse(value, culture);
                case GFFField.GFF_short: return Int16.Parse(value, culture);
                case GFFField.GFF_dword: return UInt32.Parse(value, culture);
                case GFFField.GFF_int: case GFFField.GFF_Struct: return Int32.Parse(value, culture);
                case GFFField.GFF_dword64: return UInt64.Parse(value, culture);
                case GFFField.GFF_int64: return Int64.Parse(value, culture);
                case GFFField.GFF_float: return ParseFloat(value);
                case GFFField.GFF_double: return value.StartsWith("bits:", StringComparison.Ordinal) ? BitConverter.Int64BitsToDouble(unchecked((long)UInt64.Parse(value.Substring(5), NumberStyles.HexNumber, culture))) : Double.Parse(value, culture);
                case GFFField.GFF_CExoString: case GFFField.GFF_CResRef: return value;
                case GFFField.GFF_CExoLocString: return new GFFExoLocString(value) { StringRef = -1 };
                case GFFField.GFF_Void: byte[] bytes = Convert.FromBase64String(value); return new GFFVoid { bytes = bytes, size = bytes.Length };
                case GFFField.GFF_List:
                    var list = new GFFList(0);
                    if (!String.IsNullOrWhiteSpace(value)) foreach (string item in value.Split(',')) list.structIndices.Add(Int32.Parse(item.Trim(), culture));
                    list.size = list.structIndices.Count; return list;
                case GFFField.GFF_Type16: var four = Vector(value, 4); return new GFFType16(four[0], four[1], four[2], four[3]);
                case GFFField.GFF_Type17: var three = Vector(value, 3); return new GFFType17(three[0], three[1], three[2]);
                default: throw new ArgumentOutOfRangeException("type");
            }
        }
        /// <summary>Creates an empty value of the given type. STRUCT creates and registers an empty structure.</summary>
        public static object CreateDefault(clsGFF model, GFFField type)
        {
            switch (type)
            {
                case GFFField.GFF_CExoString: case GFFField.GFF_CResRef: case GFFField.GFF_CExoLocString: case GFFField.GFF_List: case GFFField.GFF_Void: return Parse(type, "");
                case GFFField.GFF_Struct: return model.AddStructure(new GFF_Struct(0, 0));
                case GFFField.GFF_Type16: return new GFFType16(0, 0, 0, 1);
                case GFFField.GFF_Type17: return new GFFType17(0, 0, 0);
                default: return Parse(type, "0");
            }
        }
        /// <summary>Copies a field and every referenced structure into a destination, preserving shared/cyclic references within the copy.</summary>
        public static GFF_Field CloneField(clsGFF source, clsGFF destination, GFF_Field field)
        {
            var map = new Dictionary<int, int>(); var pending = new Queue<int>();
            Func<int, int> reference = index => {
                int mapped;
                if (!map.TryGetValue(index, out mapped))
                { var original = source.GetStructureAt(index); mapped = destination.AddStructure(new GFF_Struct(0, original.type)); map.Add(index, mapped); pending.Enqueue(index); }
                return mapped;
            };
            Func<GFF_Field, GFF_Field> copy = original => {
                object value;
                if (original.Type == GFFField.GFF_Struct) value = reference(Convert.ToInt32(original.value));
                else if (original.Type == GFFField.GFF_List)
                {
                    var list = new GFFList(0);
                    foreach (object index in ((GFFList)original.value).structIndices) list.structIndices.Add(reference(Convert.ToInt32(index)));
                    list.size = list.structIndices.Count; value = list;
                }
                else if (original.Type == GFFField.GFF_CExoLocString)
                {
                    var loc = (GFFExoLocString)original.value;
                    object[] strings = (loc.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(s => (object)new GFFExoLocSubString { StringID = s.StringID, value = s.value, StringLength = s.StringLength }).ToArray();
                    value = new GFFExoLocString { StringRef = loc.StringRef, subStringArr = strings, StringCount = strings.Length };
                }
                else value = Parse(original.Type, Format(original, true));
                return new GFF_Field(original.Type, original.label, value);
            };
            GFF_Field result = copy(field);
            while (pending.Count > 0)
            {
                int index = pending.Dequeue(); var original = source.GetStructureAt(index); var target = destination.GetStructureAt(map[index]);
                target.fields = original.fields.Select(f => copy(f)).ToArray(); target.fieldCount = target.fields.Length;
            }
            return result;
        }
        private static string Float(float value, bool exact)
        { return exact ? "bits:" + BitConverter.ToUInt32(BitConverter.GetBytes(value), 0).ToString("X8") : value.ToString("R", CultureInfo.InvariantCulture); }
        private static float ParseFloat(string value)
        { return value.StartsWith("bits:", StringComparison.Ordinal) ? BitConverter.ToSingle(BitConverter.GetBytes(UInt32.Parse(value.Substring(5), NumberStyles.HexNumber, CultureInfo.InvariantCulture)), 0) : Single.Parse(value, CultureInfo.InvariantCulture); }
        private static float[] Vector(string value, int count)
        {
            string[] parts = value.Split(',');
            if (parts.Length != count) throw new FormatException("Enter " + count + " numbers separated by commas.");
            return parts.Select(p => ParseFloat(p.Trim())).ToArray();
        }
    }
}
