// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>Reads and writes Aurora 2DA V2.0 text tables, including an optional DEFAULT value.</summary>
    /// <remarks>Based on BioWare's 2DA File Format specification, archived at
    /// https://github.com/xoreos/xoreos-docs/blob/master/specs/bioware/2DA_Format.pdf .
    /// Quotation marks and line breaks inside a cell cannot be represented by this format.</remarks>
    public static class cls2DATextSerializer
    {
        /// <summary>DataTable extended-property key preserving a text-format default.</summary>
        public const string DefaultProperty = "Odyssey2DADefault";
        private static readonly Encoding Encoding = System.Text.Encoding.GetEncoding(20127, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        /// <summary>Reads a text table. Malformed quotes and incomplete/extra columns are rejected with line numbers.</summary>
        public static DataTable Deserialize(byte[] bytes, string name)
        {
            if (bytes == null) throw new ArgumentNullException("bytes");
            using (var reader = new StringReader(Encoding.GetString(bytes)))
            {
                if ((reader.ReadLine() ?? "").Trim() != "2DA V2.0") throw new InvalidDataException("Expected the 2DA V2.0 text header.");
                string line = reader.ReadLine(); int number = 2; string defaultValue = "";
                if (line != null && line.TrimStart().StartsWith("DEFAULT:", StringComparison.Ordinal))
                {
                    var tokens = Tokens(line.TrimStart().Substring(8), number);
                    if (tokens.Count != 1) throw new InvalidDataException("Line 2: DEFAULT requires exactly one value.");
                    defaultValue = tokens[0]; line = reader.ReadLine(); number++;
                }
                while (line != null && String.IsNullOrWhiteSpace(line)) { line = reader.ReadLine(); number++; }
                if (line == null) throw new InvalidDataException("The text table has no column headings.");
                var columns = Tokens(line, number);
                foreach (string column in columns) ValidateColumn(column);
                var table = cls2DABinarySerializer.CreateTable(name, columns.ToArray());
                table.ExtendedProperties[DefaultProperty] = defaultValue;
                try
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        number++; if (String.IsNullOrWhiteSpace(line)) continue;
                        var tokens = Tokens(line, number);
                        if (tokens.Count != table.Columns.Count) throw new InvalidDataException("Line " + number + ": expected a row label and " + columns.Count + " data values, found " + tokens.Count + " values.");
                        table.Rows.Add(tokens.ToArray());
                    }
                    cls2DABinarySerializer.ValidateTable(table); table.AcceptChanges(); return table;
                }
                catch { table.Dispose(); throw; }
            }
        }
        /// <summary>Writes a text table using spaces and quotes. Rejects values that would lose information.</summary>
        public static byte[] Serialize(DataTable table)
        {
            cls2DABinarySerializer.ValidateTable(table);
            var output = new StringBuilder("2DA V2.0\r\n");
            string value = Convert.ToString(table.ExtendedProperties[DefaultProperty]);
            if (value.Length > 0) output.Append("DEFAULT: ").Append(Quote(value));
            output.Append("\r\n");
            for (int column = 1; column < table.Columns.Count; column++) { ValidateColumn(table.Columns[column].ColumnName); output.Append(' ').Append(table.Columns[column].ColumnName); }
            output.Append("\r\n");
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                for (int column = 0; column < table.Columns.Count; column++)
                { if (column > 0) output.Append(' '); output.Append(Quote(Convert.ToString(row[column]))); }
                output.Append("\r\n");
            }
            return Encoding.GetBytes(output.ToString());
        }
        private static void ValidateColumn(string value)
        { if (!Regex.IsMatch(value, "^[A-Za-z0-9_]+$")) throw new InvalidDataException("Text 2DA column names must contain only letters, digits and underscores: " + value); }
        private static string Quote(string value)
        {
            if (value.IndexOfAny(new[] { '"', '\r', '\n', '\0', '\t' }) >= 0) throw new InvalidDataException("Text 2DA values cannot contain quotes, tabs, line breaks or NUL characters. Use binary/XML/CSV for those values where supported.");
            return value.Length == 0 || value.IndexOf(' ') >= 0 ? "\"" + value + "\"" : value;
        }
        private static List<string> Tokens(string line, int number)
        {
            var result = new List<string>(); int i = 0;
            while (i < line.Length)
            {
                while (i < line.Length && Char.IsWhiteSpace(line[i])) i++;
                if (i == line.Length) break;
                var token = new StringBuilder();
                if (line[i] == '"')
                {
                    i++; while (i < line.Length && line[i] != '"') token.Append(line[i++]);
                    if (i == line.Length) throw new InvalidDataException("Line " + number + ": a quoted value is not closed.");
                    i++; if (i < line.Length && !Char.IsWhiteSpace(line[i])) throw new InvalidDataException("Line " + number + ": values must be separated by whitespace.");
                }
                else
                {
                    while (i < line.Length && !Char.IsWhiteSpace(line[i]))
                    { if (line[i] == '"') throw new InvalidDataException("Line " + number + ": quote inside an unquoted value."); token.Append(line[i++]); }
                }
                result.Add(token.ToString());
            }
            return result;
        }
    }
}
