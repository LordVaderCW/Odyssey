// Odyssey SDK: cls2DACsvSerializer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>
    /// Provides CSV serialization for 2DA rows and tables.
    /// </summary>
    public static class cls2DACsvSerializer
    {
        /// <summary>Stores the file extension.</summary>
        public const string FileExtension = "csv";

        #region Row Serialization

        /// <summary>Serializes row.</summary>
        /// <param name="values">The values value.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: values.</exception>
        public static string SerializeRow(
            IEnumerable<string> values)
        {
            if (values == null)
                throw new ArgumentNullException("values");

            StringBuilder builder =
                new StringBuilder();

            bool first = true;

            foreach (string value in values)
            {
                if (!first)
                    builder.Append(',');

                builder.Append(EscapeValue(value));

                first = false;
            }

            return builder.ToString();
        }

        /// <summary>Serializes row.</summary>
        /// <param name="row">The row value.</param>
        /// <returns>The value of <c>SerializeRow(values)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: row.</exception>
        public static string SerializeRow(DataRow row)
        {
            if (row == null)
                throw new ArgumentNullException("row");

            string[] values =
                new string[row.Table.Columns.Count];

            for (int index = 0;
                index < values.Length;
                index++)
            {
                values[index] =
                    Convert.ToString(row[index]);
            }

            return SerializeRow(values);
        }

        /// <summary>Deserializes row.</summary>
        /// <param name="csv">The csv value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: csv.</exception>
        /// <exception cref="FormatException">An explicit check fails: Exactly one CSV record is required..</exception>
        public static string[] DeserializeRow(string csv)
        {
            if (csv == null)
                throw new ArgumentNullException("csv");

            if (csv.Length == 0)
                return new string[] { String.Empty };

            List<string[]> records =
                DeserializeRecords(csv);

            if (records.Count != 1)
                throw new FormatException(
                    "Exactly one CSV record is required.");

            return records[0];
        }

        #endregion

        #region Table Serialization

        /// <summary>Serializes table.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="includeHeader">The include header value. The default is true.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public static string SerializeTable(
            DataTable table,
            bool includeHeader = true)
        {
            cls2DABinarySerializer.ValidateTable(table);
            if (!String.IsNullOrEmpty(Convert.ToString(table.ExtendedProperties[cls2DATextSerializer.DefaultProperty])))
                throw new InvalidDataException("CSV cannot store a table DEFAULT. Clear it explicitly or use text/XML/JSON.");

            StringBuilder builder =
                new StringBuilder();

            if (includeHeader)
            {
                string[] names =
                    new string[table.Columns.Count];

                for (int index = 0;
                    index < names.Length;
                    index++)
                {
                    names[index] =
                        table.Columns[index].ColumnName;
                }

                builder.AppendLine(
                    SerializeRow(names));
            }

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;

                builder.AppendLine(
                    SerializeRow(row));
            }

            return builder.ToString();
        }

        /// <summary>Deserializes table.</summary>
        /// <param name="csv">The csv value.</param>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>table</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: csv.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The CSV resource is empty..</exception>
        public static DataTable DeserializeTable(
            string csv,
            string tableName)
        {
            if (csv == null)
                throw new ArgumentNullException("csv");

            List<string[]> records =
                DeserializeRecords(csv);

            if (records.Count == 0)
                throw new InvalidDataException(
                    "The CSV resource is empty.");

            string[] header = records[0];

            if (header.Length < 2 ||
                header[0] !=
                    cls2DABinarySerializer.RowLabelColumnName)
            {
                throw new InvalidDataException(
                    "The CSV resource does not contain " +
                    "a valid 2DA header.");
            }

            string[] columns =
                new string[header.Length - 1];

            Array.Copy(
                header,
                1,
                columns,
                0,
                columns.Length);

            DataTable table =
                cls2DABinarySerializer.CreateTable(
                    tableName,
                    columns);

            try
            {
                for (int index = 1;
                    index < records.Count;
                    index++)
                {
                    string[] values = records[index];

                    if (values.Length != header.Length)
                        throw new InvalidDataException(
                            "Invalid CSV column count at record " +
                            index.ToString() + ".");

                    DataRow row = table.NewRow();

                    row[0] = values[0];

                    for (int column = 1;
                        column < values.Length;
                        column++)
                    {
                        row[column] =
                            cls2DABinarySerializer
                                .NormalizeCellValue(
                                    values[column]);
                    }

                    table.Rows.Add(row);
                }

                table.AcceptChanges();

                return table;
            }
            catch
            {
                table.Dispose();
                throw;
            }
        }

        /// <summary>Reads file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>DataTable</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public static DataTable ReadFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            return DeserializeTable(
                File.ReadAllText(path, Encoding.UTF8),
                Path.GetFileNameWithoutExtension(path));
        }

        /// <summary>Writes file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="table">The table value.</param>
        /// <param name="includeHeader">The include header value. The default is true.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public static void WriteFile(
            string path,
            DataTable table,
            bool includeHeader = true)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            string csv =
                SerializeTable(table, includeHeader);

            byte[] data =
                new UTF8Encoding(false).GetBytes(csv);

            cls2DABinarySerializer.WriteFileAtomic(
                path, data);
        }

        #endregion

        #region CSV Parsing

        /// <summary>Deserializes records.</summary>
        /// <param name="csv">The csv value.</param>
        /// <returns>The value of <c>records</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: csv.</exception>
        /// <exception cref="FormatException">An explicit check fails: Unexpected content after a quoted CSV field.; Unexpected quotation mark in CSV data.; An unterminated quoted CSV field was encountered..</exception>
        public static List<string[]> DeserializeRecords(
            string csv)
        { return DeserializeRecords(csv, ','); }

        /// <summary>Parses quoted records separated by comma or tab, preserving embedded delimiters and newlines.</summary>
        public static List<string[]> DeserializeRecords(string csv, char delimiter)
        {
            if (delimiter != ',' && delimiter != '\t') throw new ArgumentException("Use comma or tab as the delimiter.", "delimiter");
            if (csv == null)
                throw new ArgumentNullException("csv");

            List<string[]> records =
                new List<string[]>();

            List<string> fields =
                new List<string>();

            StringBuilder field =
                new StringBuilder();

            bool inQuotes = false;
            bool closedQuote = false;
            bool recordStarted = false;

            for (int index = 0;
                index < csv.Length;
                index++)
            {
                char character = csv[index];

                if (inQuotes)
                {
                    if (character == '"')
                    {
                        if (index + 1 < csv.Length &&
                            csv[index + 1] == '"')
                        {
                            field.Append('"');
                            index++;
                        }
                        else
                        {
                            inQuotes = false;
                            closedQuote = true;
                        }
                    }
                    else
                    {
                        field.Append(character);
                    }

                    continue;
                }

                if (closedQuote &&
                    character != delimiter &&
                    character != '\r' &&
                    character != '\n')
                {
                    throw new FormatException(
                        "Unexpected content after a quoted CSV field.");
                }

                if (character == '"')
                {
                    if (field.Length != 0)
                        throw new FormatException(
                            "Unexpected quotation mark in CSV data.");

                    inQuotes = true;
                    recordStarted = true;
                }
                else if (character == delimiter)
                {
                    fields.Add(field.ToString());

                    field.Length = 0;

                    closedQuote = false;
                    recordStarted = true;
                }
                else if (character == '\r' ||
                    character == '\n')
                {
                    fields.Add(field.ToString());

                    records.Add(fields.ToArray());

                    fields.Clear();

                    field.Length = 0;

                    closedQuote = false;
                    recordStarted = false;

                    if (character == '\r' &&
                        index + 1 < csv.Length &&
                        csv[index + 1] == '\n')
                    {
                        index++;
                    }
                }
                else
                {
                    field.Append(character);

                    recordStarted = true;
                }
            }

            if (inQuotes)
                throw new FormatException(
                    "An unterminated quoted CSV field was encountered.");

            if (recordStarted ||
                fields.Count > 0 ||
                field.Length > 0 ||
                closedQuote)
            {
                fields.Add(field.ToString());

                records.Add(fields.ToArray());
            }

            return records;
        }

        /// <summary>Performs the escape value operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string EscapeValue(string value)
        {
            if (value == null)
                return String.Empty;

            if (value.IndexOfAny(
                new char[] { ',', '"', '\r', '\n' }) >= 0)
            {
                return "\"" +
                    value.Replace("\"", "\"\"") +
                    "\"";
            }

            return value;
        }

        #endregion
    }
}
