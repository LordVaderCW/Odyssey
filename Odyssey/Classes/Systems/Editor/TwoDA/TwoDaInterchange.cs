// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>Portable table JSON and quoted tab-separated interchange, independent of Windows Forms.</summary>
    public static class TwoDaInterchange
    {
        /// <summary>Version-one JSON schema. Columns include the SDK row-label heading at position zero.</summary>
        public sealed class JsonTable
        {
            /// <summary>Schema version, currently 1.</summary>
            public int Version { get; set; }
            /// <summary>Table name.</summary>
            public string Name { get; set; }
            /// <summary>Optional text-format default.</summary>
            public string Default { get; set; }
            /// <summary>Ordered headings including the row label.</summary>
            public string[] Columns { get; set; }
            /// <summary>Ordered rows, each including its label.</summary>
            public string[][] Rows { get; set; }
        }
        /// <summary>Serializes the table to versioned JSON, retaining its default value.</summary>
        public static string ToJson(DataTable table)
        {
            cls2DABinarySerializer.ValidateTable(table);
            return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Serialize(new JsonTable {
                Version = 1, Name = table.TableName, Default = Convert.ToString(table.ExtendedProperties[cls2DATextSerializer.DefaultProperty]),
                Columns = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                Rows = table.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).Select(r => r.ItemArray.Select(Convert.ToString).ToArray()).ToArray()
            });
        }
        /// <summary>Reads versioned SDK table JSON and validates headings and row widths before returning.</summary>
        public static DataTable FromJson(string json)
        {
            var value = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Deserialize<JsonTable>(json);
            if (value == null || value.Version != 1 || value.Columns == null || value.Rows == null || value.Columns.Length < 2 || value.Columns[0] != cls2DAEditor.RowLabelColumnName)
                throw new InvalidDataException("Expected version-one SDK table JSON with Columns (including the row label) and Rows.");
            var table = cls2DABinarySerializer.CreateTable(value.Name, value.Columns.Skip(1).ToArray());
            try
            {
                foreach (var row in value.Rows)
                { if (row == null || row.Length != value.Columns.Length || row.Any(v => v == null)) throw new InvalidDataException("JSON table rows must have a string for every column, including the row label."); table.Rows.Add(row); }
                table.ExtendedProperties[cls2DATextSerializer.DefaultProperty] = value.Default ?? "";
                cls2DABinarySerializer.ValidateTable(table); table.AcceptChanges(); return table;
            }
            catch { table.Dispose(); throw; }
        }
        /// <summary>Serializes a table to quoted TSV. A nonempty table default is rejected because TSV cannot represent it.</summary>
        public static string ToTsv(DataTable table)
        {
            if (!String.IsNullOrEmpty(Convert.ToString(table.ExtendedProperties[cls2DATextSerializer.DefaultProperty]))) throw new InvalidDataException("TSV cannot store a table DEFAULT. Clear it explicitly or use text/XML/JSON.");
            cls2DABinarySerializer.ValidateTable(table);
            var output = new StringBuilder();
            output.AppendLine(String.Join("\t", table.Columns.Cast<DataColumn>().Select(c => Quote(c.ColumnName))));
            foreach (DataRow row in table.Rows) if (row.RowState != DataRowState.Deleted) output.AppendLine(String.Join("\t", row.ItemArray.Select(v => Quote(Convert.ToString(v)))));
            return output.ToString();
        }
        /// <summary>Reads quoted TSV through the SDK record parser, retaining row labels.</summary>
        public static DataTable FromTsv(string tsv, string name)
        {
            string csv = String.Join("\r\n", cls2DACsvSerializer.DeserializeRecords(tsv, '\t').Select(r => cls2DACsvSerializer.SerializeRow(r)));
            return cls2DACsvSerializer.DeserializeTable(csv, name);
        }
        private static string Quote(string value)
        { return value.IndexOfAny(new[] { '\t', '\r', '\n', '"' }) < 0 ? value : "\"" + value.Replace("\"", "\"\"") + "\""; }
    }
}
