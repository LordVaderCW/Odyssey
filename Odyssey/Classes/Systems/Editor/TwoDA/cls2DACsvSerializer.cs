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
        public const string FileExtension = "csv";

        #region Row Serialization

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

        public static string SerializeTable(
            DataTable table,
            bool includeHeader = true)
        {
            cls2DABinarySerializer.ValidateTable(table);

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

        public static DataTable ReadFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            return DeserializeTable(
                File.ReadAllText(path, Encoding.UTF8),
                Path.GetFileNameWithoutExtension(path));
        }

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

        public static List<string[]> DeserializeRecords(
            string csv)
        {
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
                    character != ',' &&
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
                else if (character == ',')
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