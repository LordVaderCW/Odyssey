using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>
    /// Provides binary serialization and deserialization
    /// of Odyssey 2DA V2.b resources.
    /// </summary>
    public static class cls2DABinarySerializer
    {
        public const string FileSignature = "2DA V2.b";
        public const string FileExtension = "2da";
        public const string RowLabelColumnName = "(Row Label)";
        public const string EmptyValue = "****";

        public const int MaximumStringDataSize = UInt16.MaxValue;

        private static readonly Encoding TextEncoding =
            Encoding.GetEncoding(
                20127,
                EncoderFallback.ExceptionFallback,
                DecoderFallback.ExceptionFallback);

        #region Resource Loading

        public static DataTable ReadFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            return Deserialize(
                File.ReadAllBytes(path),
                Path.GetFileName(path));
        }

        public static DataTable Read(Stream stream)
        {
            return Read(stream, "2DA");
        }

        public static DataTable Read(
            Stream stream,
            string tableName)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanRead)
                throw new ArgumentException(
                    "The stream is not readable.", "stream");

            using (MemoryStream buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);

                return Deserialize(
                    buffer.ToArray(),
                    tableName);
            }
        }

        public static DataTable Deserialize(byte[] data)
        {
            return Deserialize(data, "2DA");
        }

        public static DataTable Deserialize(
            byte[] data,
            string tableName)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            if (data.Length < 16)
                throw new InvalidDataException(
                    "The 2DA resource is incomplete.");

            using (MemoryStream stream =
                new MemoryStream(data, false))
            using (BinaryReader reader =
                new BinaryReader(stream, TextEncoding))
            {
                byte[] header = reader.ReadBytes(9);

                string signature =
                    TextEncoding.GetString(header);

                if (signature != FileSignature + "\n")
                    throw new InvalidDataException(
                        "Unsupported 2DA resource signature.");

                string columnHeader =
                    ReadTerminatedString(reader, 0);

                if (!columnHeader.EndsWith(
                    "\t", StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "Invalid 2DA column header.");
                }

                columnHeader = columnHeader.Substring(
                    0,
                    columnHeader.Length - 1);

                string[] columnNames =
                    columnHeader.Split('\t');

                ValidateColumnNames(columnNames);

                int rowCount = reader.ReadInt32();

                if (rowCount < 0)
                    throw new InvalidDataException(
                        "Invalid 2DA row count.");

                long cellCount =
                    (long)rowCount * columnNames.Length;

                long minimumRemaining =
                    rowCount + (cellCount * 2L) + 2L;

                if (minimumRemaining >
                    stream.Length - stream.Position)
                {
                    throw new InvalidDataException(
                        "The 2DA resource contains invalid dimensions.");
                }

                if (cellCount > Int32.MaxValue)
                    throw new InvalidDataException(
                        "The 2DA resource contains too many cells.");

                string[] rowLabels = new string[rowCount];

                for (int row = 0; row < rowCount; row++)
                {
                    rowLabels[row] =
                        ReadTerminatedString(reader, 9);
                }

                ushort[] offsets =
                    new ushort[(int)cellCount];

                for (int index = 0;
                    index < offsets.Length;
                    index++)
                {
                    offsets[index] = reader.ReadUInt16();
                }

                ushort stringDataSize =
                    reader.ReadUInt16();

                if (stringDataSize >
                    stream.Length - stream.Position)
                {
                    throw new InvalidDataException(
                        "The 2DA string-data block is incomplete.");
                }

                byte[] stringData =
                    reader.ReadBytes(stringDataSize);

                DataTable table =
                    CreateTable(tableName, columnNames);

                try
                {
                    Dictionary<ushort, string> stringCache =
                        new Dictionary<ushort, string>();

                    int cellIndex = 0;

                    for (int row = 0;
                        row < rowCount;
                        row++)
                    {
                        DataRow dataRow = table.NewRow();

                        dataRow[0] = rowLabels[row];

                        for (int column = 0;
                            column < columnNames.Length;
                            column++)
                        {
                            ushort offset =
                                offsets[cellIndex++];

                            string value;

                            if (!stringCache.TryGetValue(
                                offset, out value))
                            {
                                value = ReadCellString(
                                    stringData, offset);

                                stringCache.Add(
                                    offset, value);
                            }

                            dataRow[column + 1] = value;
                        }

                        table.Rows.Add(dataRow);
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
        }

        #endregion

        #region Resource Serialization

        public static byte[] Serialize(DataTable table)
        {
            ValidateTable(table);

            Dictionary<string, ushort> stringOffsets =
                new Dictionary<string, ushort>(
                    StringComparer.Ordinal);

            List<ushort> cellOffsets =
                new List<ushort>();

            List<DataRow> rows =
                new List<DataRow>();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    rows.Add(row);
            }

            using (MemoryStream stringData =
                new MemoryStream())
            {
                foreach (DataRow row in rows)
                {
                    for (int column = 1;
                        column < table.Columns.Count;
                        column++)
                    {
                        string value =
                            NormalizeCellValue(row[column]);

                        if (value == EmptyValue)
                            value = String.Empty;

                        if (value.IndexOf('\0') >= 0)
                            throw new InvalidDataException(
                                "A cell contains a null character.");

                        ushort offset;

                        if (!stringOffsets.TryGetValue(
                            value, out offset))
                        {
                            byte[] bytes =
                                TextEncoding.GetBytes(value);

                            long requiredSize =
                                stringData.Length +
                                bytes.Length + 1L;

                            if (requiredSize >
                                MaximumStringDataSize)
                            {
                                throw new InvalidDataException(
                                    "The 2DA string-data block " +
                                    "exceeds the 16-bit format limit.");
                            }

                            offset =
                                (ushort)stringData.Length;

                            stringOffsets.Add(
                                value, offset);

                            stringData.Write(
                                bytes, 0, bytes.Length);

                            stringData.WriteByte(0);
                        }

                        cellOffsets.Add(offset);
                    }
                }

                using (MemoryStream output =
                    new MemoryStream())
                using (BinaryWriter writer =
                    new BinaryWriter(output, TextEncoding))
                {
                    WriteRawString(
                        writer,
                        FileSignature + "\n");

                    for (int column = 1;
                        column < table.Columns.Count;
                        column++)
                    {
                        WriteRawString(
                            writer,
                            table.Columns[column].ColumnName);

                        writer.Write((byte)9);
                    }

                    writer.Write((byte)0);

                    writer.Write(rows.Count);

                    foreach (DataRow row in rows)
                    {
                        string label =
                            Convert.ToString(row[0]);

                        ValidateRowLabel(label);

                        WriteRawString(writer, label);

                        writer.Write((byte)9);
                    }

                    foreach (ushort offset in cellOffsets)
                        writer.Write(offset);

                    writer.Write(
                        (ushort)stringData.Length);

                    writer.Write(stringData.ToArray());

                    writer.Flush();

                    return output.ToArray();
                }
            }
        }

        public static void Write(
            Stream stream,
            DataTable table)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanWrite)
                throw new ArgumentException(
                    "The stream is not writable.", "stream");

            byte[] data = Serialize(table);

            stream.Write(data, 0, data.Length);
        }

        public static void WriteFile(
            string path,
            DataTable table)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            byte[] data = Serialize(table);

            WriteFileAtomic(path, data);
        }

        #endregion

        #region Table Creation

        public static DataTable CreateTable(
            string tableName,
            params string[] columnNames)
        {
            ValidateColumnNames(columnNames);

            DataTable table = new DataTable(
                String.IsNullOrWhiteSpace(tableName)
                    ? "2DA"
                    : tableName);

            table.CaseSensitive = true;

            DataColumn labelColumn =
                new DataColumn(
                    RowLabelColumnName,
                    typeof(string));

            labelColumn.DefaultValue = String.Empty;

            table.Columns.Add(labelColumn);

            foreach (string name in columnNames)
            {
                DataColumn column =
                    new DataColumn(name, typeof(string));

                column.DefaultValue = EmptyValue;

                table.Columns.Add(column);
            }

            return table;
        }

        #endregion

        #region Validation

        public static void ValidateTable(DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            if (table.Columns.Count < 2)
                throw new InvalidDataException(
                    "A 2DA table must contain a row-label " +
                    "column and at least one data column.");

            if (table.Columns[0].ColumnName !=
                RowLabelColumnName)
            {
                throw new InvalidDataException(
                    "The first column must be the row-label column.");
            }

            string[] names =
                new string[table.Columns.Count - 1];

            for (int index = 0;
                index < table.Columns.Count;
                index++)
            {
                if (table.Columns[index].DataType !=
                    typeof(string))
                {
                    throw new InvalidDataException(
                        "All 2DA columns must contain strings.");
                }

                if (index > 0)
                    names[index - 1] =
                        table.Columns[index].ColumnName;
            }

            ValidateColumnNames(names);
        }

        public static void ValidateColumnNames(
            string[] columnNames)
        {
            if (columnNames == null)
                throw new ArgumentNullException(
                    "columnNames");

            if (columnNames.Length == 0)
                throw new ArgumentException(
                    "At least one data column is required.",
                    "columnNames");

            HashSet<string> names =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string name in columnNames)
            {
                ValidateColumnName(name);

                if (!names.Add(name))
                    throw new ArgumentException(
                        "Duplicate 2DA column: " + name,
                        "columnNames");
            }
        }

        public static void ValidateColumnName(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "A column name is required.", "name");

            if (String.Equals(
                name,
                RowLabelColumnName,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The row-label column name is reserved.",
                    "name");
            }

            if (name.IndexOfAny(
                new char[] { '\0', '\t', '\r', '\n' }) >= 0)
            {
                throw new ArgumentException(
                    "The column name contains invalid characters.",
                    "name");
            }

            TextEncoding.GetBytes(name);
        }

        public static void ValidateRowLabel(string label)
        {
            if (label == null)
                throw new ArgumentNullException("label");

            if (label.IndexOfAny(
                new char[] { '\0', '\t', '\r', '\n' }) >= 0)
            {
                throw new ArgumentException(
                    "The row label contains invalid characters.",
                    "label");
            }

            TextEncoding.GetBytes(label);
        }

        public static string NormalizeCellValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return EmptyValue;

            string text = Convert.ToString(value);

            return String.IsNullOrEmpty(text)
                ? EmptyValue
                : text;
        }

        #endregion

        #region Internal Binary Functions

        private static string ReadTerminatedString(
            BinaryReader reader,
            byte terminator)
        {
            using (MemoryStream buffer =
                new MemoryStream())
            {
                while (reader.BaseStream.Position <
                    reader.BaseStream.Length)
                {
                    byte value = reader.ReadByte();

                    if (value == terminator)
                        return TextEncoding.GetString(
                            buffer.ToArray());

                    buffer.WriteByte(value);
                }
            }

            throw new InvalidDataException(
                "An unterminated 2DA string was encountered.");
        }

        private static string ReadCellString(
            byte[] data,
            ushort offset)
        {
            if (offset >= data.Length)
                throw new InvalidDataException(
                    "A 2DA string offset is outside " +
                    "the string-data block.");

            int end = offset;

            while (end < data.Length &&
                data[end] != 0)
            {
                end++;
            }

            if (end == data.Length)
                throw new InvalidDataException(
                    "An unterminated cell string was encountered.");

            if (end == offset)
                return EmptyValue;

            return TextEncoding.GetString(
                data,
                offset,
                end - offset);
        }

        private static void WriteRawString(
            BinaryWriter writer,
            string value)
        {
            writer.Write(
                TextEncoding.GetBytes(value));
        }

        internal static void WriteFileAtomic(
            string path,
            byte[] data)
        {
            string fullPath = Path.GetFullPath(path);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(
                    directory);

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (FileStream stream =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                {
                    stream.Write(data, 0, data.Length);

                    stream.Flush(true);
                }

                if (File.Exists(fullPath))
                {
                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        #endregion
    }
}