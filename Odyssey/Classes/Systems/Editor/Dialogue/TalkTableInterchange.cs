// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Portable TLK interchange with explicit StringRefs, metadata and exact floating-point duration bits.</summary>
    [XmlRoot("OdysseyTalkTable")]
    public sealed class TalkTableData
    {
        /// <summary>Interchange version, currently 1.</summary>
        [XmlAttribute] public int Version { get; set; }
        /// <summary>Language identifier used to decode text in the source TLK.</summary>
        [XmlAttribute] public int LanguageId { get; set; }
        /// <summary>Ordered exported entries; may be a selected subset.</summary>
        [XmlElement("Entry")] public List<TalkTableRecord> Entries { get; set; }
        /// <summary>Creates an empty version-one interchange document.</summary>
        public TalkTableData() { Version = 1; Entries = new List<TalkTableRecord>(); }
    }
    /// <summary>One table entry with its original StringRef.</summary>
    public sealed class TalkTableRecord
    {
        /// <summary>Original StringRef.</summary>
        [XmlAttribute] public int Index { get; set; }
        /// <summary>All 32 flag bits.</summary>
        [XmlAttribute] public int Flags { get; set; }
        /// <summary>Entry text.</summary>
        public string Text { get; set; }
        /// <summary>Sound resource reference.</summary>
        public string SoundRef { get; set; }
        /// <summary>Eight hexadecimal digits containing the exact IEEE single-precision duration bits.</summary>
        public string SoundLengthBits { get; set; }
        /// <summary>Raw volume variance.</summary>
        public int VolumeVariance { get; set; }
        /// <summary>Raw pitch variance.</summary>
        public int PitchVariance { get; set; }
        /// <summary>Returns an independent SDK entry.</summary>
        public DialogTlkStrDataElement ToEntry()
        { return new DialogTlkStrDataElement { Flags = Flags, Text = Text ?? "", SoundResRef = SoundRef ?? "", SoundLength = BitConverter.ToSingle(BitConverter.GetBytes(UInt32.Parse(SoundLengthBits ?? "00000000", NumberStyles.HexNumber, CultureInfo.InvariantCulture)), 0), VolumeVariance = VolumeVariance, PitchVariance = PitchVariance }; }
    }
    /// <summary>XML/CSV entry exchange and explicit append/update imports, without implicitly renumbering existing StringRefs.</summary>
    public static class TalkTableInterchange
    {
        private static readonly string[] Columns = { "index", "Flags", "Text", "SoundRef", "SoundLengthBits", "VolumeVariance", "PitchVariance" };
        /// <summary>Captures all entries or specified StringRefs with complete metadata.</summary>
        public static TalkTableData Capture(clsDialogTlkEditor editor, IEnumerable<int> references)
        {
            var result = new TalkTableData { LanguageId = editor.LanguageID };
            foreach (int index in references ?? Enumerable.Range(0, editor.EntryCount))
            {
                var entry = editor.GetEntry(index);
                result.Entries.Add(new TalkTableRecord { Index = index, Flags = entry.Flags, Text = entry.Text, SoundRef = entry.SoundResRef,
                    SoundLengthBits = BitConverter.ToUInt32(BitConverter.GetBytes(entry.SoundLength), 0).ToString("X8"), VolumeVariance = entry.VolumeVariance, PitchVariance = entry.PitchVariance });
            }
            return result;
        }
        /// <summary>Serializes XML while retaining carriage returns and line feeds in text.</summary>
        public static string ToXml(TalkTableData data)
        {
            Validate(data);
            using (var output = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(output, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, NewLineHandling = NewLineHandling.Entitize })) new XmlSerializer(typeof(TalkTableData)).Serialize(writer, data);
                return Encoding.UTF8.GetString(output.ToArray());
            }
        }
        /// <summary>Reads SDK interchange XML or legacy clsDialogTlkEditor dataset XML. Legacy exports use the supplied language.</summary>
        public static TalkTableData FromXml(string text, int legacyLanguage)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 67108864 };
            using (var reader = XmlReader.Create(new StringReader(text), settings))
            {
                reader.MoveToContent();
                if (reader.LocalName == "OdysseyTalkTable") { var result = (TalkTableData)new XmlSerializer(typeof(TalkTableData)).Deserialize(reader); Validate(result); return result; }
                if (reader.LocalName != clsDialogTlkEditor.DefaultDataSetName) throw new InvalidDataException("Expected OdysseyTalkTable or DialogTlkFile XML.");
                using (var data = new DataSet())
                {
                    data.ReadXml(reader); var result = new TalkTableData { LanguageId = legacyLanguage };
                    if (!data.Tables.Contains(clsDialogTlkEditor.DefaultTableName)) throw new InvalidDataException("The XML contains no DialogTlk entries.");
                    var table = data.Tables[clsDialogTlkEditor.DefaultTableName];
                    foreach (DataRow row in table.Rows) result.Entries.Add(ReadRecord(table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => Convert.ToString(row[c], CultureInfo.InvariantCulture), StringComparer.OrdinalIgnoreCase)));
                    Validate(result); return result;
                }
            }
        }
        /// <summary>Writes quoted CSV with a version/language metadata record followed by the entry column header.</summary>
        public static string ToCsv(TalkTableData data)
        {
            Validate(data); var result = new StringBuilder();
            result.AppendLine(cls2DACsvSerializer.SerializeRow(new[] { "OdysseyTLK", "1", data.LanguageId.ToString(CultureInfo.InvariantCulture) }));
            result.AppendLine(cls2DACsvSerializer.SerializeRow(Columns));
            foreach (var entry in data.Entries) result.AppendLine(cls2DACsvSerializer.SerializeRow(new[] { entry.Index.ToString(CultureInfo.InvariantCulture), entry.Flags.ToString(CultureInfo.InvariantCulture), entry.Text ?? "", entry.SoundRef ?? "", entry.SoundLengthBits, entry.VolumeVariance.ToString(CultureInfo.InvariantCulture), entry.PitchVariance.ToString(CultureInfo.InvariantCulture) }));
            return result.ToString();
        }
        /// <summary>Reads versioned CSV or legacy index/Text/SoundRef CSV, accepting optional legacy metadata columns.</summary>
        public static TalkTableData FromCsv(string text, int legacyLanguage)
        {
            var rows = cls2DACsvSerializer.DeserializeRecords(text); var result = new TalkTableData { LanguageId = legacyLanguage };
            int header = 0;
            if (rows.Count > 0 && rows[0].Length > 0 && rows[0][0] == "OdysseyTLK")
            { if (rows[0].Length != 3 || rows[0][1] != "1") throw new InvalidDataException("Unsupported Odyssey TLK CSV version."); result.LanguageId = Int32.Parse(rows[0][2], CultureInfo.InvariantCulture); header = 1; }
            if (rows.Count <= header) throw new InvalidDataException("The CSV needs a column header.");
            var names = rows[header]; if (names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Length) throw new InvalidDataException("CSV column names must be unique.");
            for (int i = header + 1; i < rows.Count; i++)
            {
                if (rows[i].Length == 1 && rows[i][0].Length == 0) continue;
                if (rows[i].Length != names.Length) throw new InvalidDataException("CSV row " + (i + 1) + " does not match its header.");
                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); for (int c = 0; c < names.Length; c++) values.Add(names[c], rows[i][c]); result.Entries.Add(ReadRecord(values));
            }
            Validate(result); return result;
        }
        private static TalkTableRecord ReadRecord(IDictionary<string, string> values)
        {
            if (!values.ContainsKey("index") || !values.ContainsKey("Text")) throw new InvalidDataException("Entry data must contain index and Text columns.");
            string text = values["Text"], sound = Get(values, "SoundRef", ""); float length = Single.Parse(Get(values, "SoundLength", "0"), CultureInfo.InvariantCulture);
            return new TalkTableRecord { Index = Int32.Parse(values["index"], CultureInfo.InvariantCulture), Text = text, SoundRef = sound,
                Flags = Int32.Parse(Get(values, "Flags", ((text.Length > 0 ? 1 : 0) | (sound.Length > 0 ? 2 : 0) | (length > 0 ? 4 : 0)).ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture),
                SoundLengthBits = Get(values, "SoundLengthBits", BitConverter.ToUInt32(BitConverter.GetBytes(length), 0).ToString("X8")),
                VolumeVariance = Int32.Parse(Get(values, "VolumeVariance", "0"), CultureInfo.InvariantCulture), PitchVariance = Int32.Parse(Get(values, "PitchVariance", "0"), CultureInfo.InvariantCulture) };
        }
        private static string Get(IDictionary<string, string> values, string name, string fallback) { string value; return values.TryGetValue(name, out value) && value.Length > 0 ? value : fallback; }
        private static void Validate(TalkTableData data)
        {
            if (data == null || data.Version != 1 || data.Entries == null) throw new InvalidDataException("Expected version-one TLK entry data.");
            var seen = new HashSet<int>();
            foreach (var entry in data.Entries)
            { if (entry == null || entry.Index < 0 || !seen.Add(entry.Index)) throw new InvalidDataException("StringRefs must be nonnegative and unique."); entry.ToEntry(); }
        }
        /// <summary>Imports entries in one transaction. Update mode allows existing StringRefs or sequential append; gaps are rejected.</summary>
        /// <returns>Destination StringRefs in input order. Append mode explicitly remaps the imported StringRefs.</returns>
        public static ReadOnlyCollection<int> Import(TalkTableDocument document, TalkTableData data, bool append)
        {
            Validate(data); var destinations = new List<int>();
            document.Apply(editor => {
                foreach (var record in data.Entries)
                {
                    int target = append ? editor.AddEmptyEntry() : record.Index;
                    if (!append && target > editor.EntryCount) throw new InvalidDataException("StringRef " + target + " would leave a gap. Update existing entries, append sequentially or choose append mode.");
                    if (!append && target == editor.EntryCount) editor.AddEmptyEntry();
                    editor.SetEntry(target, record.ToEntry()); destinations.Add(target);
                }
            });
            return destinations.AsReadOnly();
        }
    }
}
