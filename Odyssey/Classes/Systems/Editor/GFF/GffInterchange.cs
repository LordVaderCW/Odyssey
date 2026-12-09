// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GFF
{
    /// <summary>Versioned, flat GFF interchange. Structure positions preserve references, aliases and otherwise unreferenced structures.</summary>
    [XmlRoot("OdysseyGff")]
    public sealed class GffResourceData
    {
        /// <summary>Interchange schema version, currently one.</summary>
        [XmlAttribute] public int SchemaVersion { get; set; }
        /// <summary>GFF resource header type.</summary>
        [XmlAttribute] public string FileType { get; set; }
        /// <summary>Binary GFF version, V3.2.</summary>
        [XmlAttribute] public string FileVersion { get; set; }
        /// <summary>All structures, with root at position zero.</summary>
        public List<GffStructureData> Structures { get; set; }
    }
    /// <summary>A structure's type ID and ordered typed fields.</summary>
    public sealed class GffStructureData
    {
        /// <summary>Raw signed representation of the structure's 32-bit type ID.</summary>
        [XmlAttribute] public int Id { get; set; }
        /// <summary>Fields in their original order.</summary>
        public List<GffFieldData> Fields { get; set; }
    }
    /// <summary>A typed GFF field. Floating-point values use bits:HEX to retain exact values, including negative zero.</summary>
    public sealed class GffFieldData
    {
        /// <summary>ASCII field label, at most 16 bytes.</summary>
        [XmlAttribute] public string Label { get; set; }
        /// <summary>Explicit GFF field type.</summary>
        [XmlAttribute] public GFFField Type { get; set; }
        /// <summary>Scalar text, base64 blob, vector components or structure/list indices.</summary>
        public string Value { get; set; }
        /// <summary>Talk-table reference for a localized-string field; ignored for other types.</summary>
        public int StringReference { get; set; }
        /// <summary>Localized substrings; IDs encode language and gender.</summary>
        public List<GffLocalizedText> Strings { get; set; }
    }
    /// <summary>One localized string identified by its raw language/gender ID.</summary>
    public sealed class GffLocalizedText
    {
        /// <summary>Raw string ID, normally language ID times two plus gender.</summary>
        [XmlAttribute] public int Id { get; set; }
        /// <summary>Localized text, including line breaks.</summary>
        public string Text { get; set; }
    }
    /// <summary>Readable XML/JSON GFF interchange that retains all 18 SDK field types and every structure.</summary>
    public static class GffInterchange
    {
        /// <summary>Captures all structures without removing unreferenced data.</summary>
        public static GffResourceData Describe(clsGFF model, string fileType)
        {
            model.ValidateStructures();
            return new GffResourceData { SchemaVersion = 1, FileType = fileType, FileVersion = "V3.2", Structures = model.GetStructures().Select(s => new GffStructureData {
                Id = s.type, Fields = s.fields.Select(f => {
                    var value = new GffFieldData { Label = f.label, Type = f.Type, Value = f.Type == GFFField.GFF_CExoLocString ? "" : GffValues.Format(f, true) };
                    if (f.Type == GFFField.GFF_CExoLocString)
                    { var loc = (GFFExoLocString)f.value; value.StringReference = loc.StringRef; value.Strings = (loc.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(t => new GffLocalizedText { Id = t.StringID, Text = t.value }).ToList(); }
                    return value;
                }).ToList()
            }).ToList() };
        }
        /// <summary>Builds and validates a complete GFF from explicit interchange data. References must point to existing structures.</summary>
        public static clsGFF Restore(GffResourceData data, int gameIndex)
        {
            if (data == null || data.SchemaVersion != 1 || data.FileVersion != "V3.2" || data.Structures == null || data.Structures.Count == 0)
                throw new InvalidDataException("Expected version-one Odyssey GFF interchange containing a V3.2 resource and its root structure.");
            var model = new clsGFF(gameIndex); model.RTFMode = false;
            for (int i = 0; i < data.Structures.Count; i++)
            {
                if (data.Structures[i] == null || data.Structures[i].Fields == null) throw new InvalidDataException("Every GFF structure needs a fields collection.");
                if (i > 0) model.AddStructure(new GFF_Struct(0, data.Structures[i].Id)); else model.RootStructure.type = data.Structures[i].Id;
            }
            for (int i = 0; i < data.Structures.Count; i++)
            {
                var structure = model.GetStructureAt(i);
                structure.fields = data.Structures[i].Fields.Select(f => {
                    if (f == null) throw new InvalidDataException("A GFF field cannot be null.");
                    object value;
                    if (f.Type == GFFField.GFF_CExoLocString)
                    {
                        var strings = (f.Strings ?? new List<GffLocalizedText>()).Select(t => { if (t == null) throw new InvalidDataException("A localized string cannot be null."); return (object)new GFFExoLocSubString { StringID = t.Id, value = t.Text ?? "" }; }).ToArray();
                        value = new GFFExoLocString { StringRef = f.StringReference, StringCount = strings.Length, subStringArr = strings };
                    }
                    else value = GffValues.Parse(f.Type, f.Value);
                    return new GFF_Field(f.Type, f.Label, value);
                }).ToArray();
                structure.fieldCount = structure.fields.Length;
            }
            // Parsing the serialized result also verifies that the interchange builds a readable resource.
            return new clsGFF(model.ToByteArray(data.FileType, false), gameIndex, false);
        }
        /// <summary>Serializes readable XML with explicit field types and structure references.</summary>
        public static string ToXml(clsGFF model, string fileType)
        {
            using (var output = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(output, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, NewLineHandling = NewLineHandling.Entitize })) new XmlSerializer(typeof(GffResourceData)).Serialize(writer, Describe(model, fileType));
                return Encoding.UTF8.GetString(output.ToArray());
            }
        }
        /// <summary>Loads SDK GFF XML with external entities disabled.</summary>
        public static clsGFF FromXml(string xml, int gameIndex)
        {
            using (var text = new StringReader(xml))
            using (var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 67108864 }))
                return Restore((GffResourceData)new XmlSerializer(typeof(GffResourceData)).Deserialize(reader), gameIndex);
        }
        /// <summary>Serializes typed JSON; integers remain strings and floating-point bits remain exact.</summary>
        public static string ToJson(clsGFF model, string fileType)
        { return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Serialize(Describe(model, fileType)); }
        /// <summary>Loads SDK GFF JSON and validates types, ranges and structure references.</summary>
        public static clsGFF FromJson(string json, int gameIndex)
        { return Restore(new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Deserialize<GffResourceData>(json), gameIndex); }
    }
}
