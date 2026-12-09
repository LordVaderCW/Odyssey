// Odyssey SDK: cls2DAXMLSerializer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>
    /// Provides XML serialization of editable 2DA resources.
    /// </summary>
    public static class cls2DAXMLSerializer
    {
        /// <summary>Stores the data set name.</summary>
        public const string DataSetName = "Kotor_2DA_File";
        /// <summary>Stores the file extension.</summary>
        public const string FileExtension = "xml";

        #region XML Loading

        /// <summary>Reads file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Read(stream)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public static DataTable ReadFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            using (FileStream stream =
                new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                return Read(stream);
            }
        }

        /// <summary>Deserializes the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>Read(stream)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public static DataTable Deserialize(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                return Read(stream);
            }
        }

        /// <summary>Performs the from xml operation.</summary>
        /// <param name="xml">The xml value.</param>
        /// <returns>The value of <c>ReadTable(reader)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: XML content is required..</exception>
        public static DataTable FromXml(string xml)
        {
            if (String.IsNullOrWhiteSpace(xml))
                throw new ArgumentException(
                    "XML content is required.", "xml");

            using (StringReader textReader =
                new StringReader(xml))
            using (XmlReader reader =
                XmlReader.Create(
                    textReader,
                    CreateReaderSettings()))
            {
                return ReadTable(reader);
            }
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>ReadTable(reader)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream is not readable..</exception>
        public static DataTable Read(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanRead)
                throw new ArgumentException(
                    "The stream is not readable.", "stream");

            using (XmlReader reader =
                XmlReader.Create(
                    stream,
                    CreateReaderSettings()))
            {
                return ReadTable(reader);
            }
        }

        /// <summary>Reads table.</summary>
        /// <param name="reader">The reader value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static DataTable ReadTable(XmlReader reader)
        {
            using (DataSet dataSet = new DataSet())
            {
                dataSet.ReadXml(reader, XmlReadMode.Auto);

                if (dataSet.Tables.Count != 1)
                    throw new InvalidDataException(
                        "A 2DA XML resource must contain " +
                        "exactly one table.");

                DataTable source = dataSet.Tables[0];

                if (source.Columns.Count < 2)
                    throw new InvalidDataException(
                        "The XML resource contains " +
                        "insufficient column definitions.");

                if (source.Columns[0].ColumnName !=
                    cls2DABinarySerializer.RowLabelColumnName)
                {
                    throw new InvalidDataException(
                        "The XML resource does not contain " +
                        "a valid row-label column.");
                }

                string[] names =
                    new string[source.Columns.Count - 1];

                for (int index = 1;
                    index < source.Columns.Count;
                    index++)
                {
                    names[index - 1] =
                        source.Columns[index].ColumnName;
                }

                DataTable result =
                    cls2DABinarySerializer.CreateTable(
                        source.TableName,
                        names);

                try
                {
                    if (source.ExtendedProperties.ContainsKey(cls2DATextSerializer.DefaultProperty))
                        result.ExtendedProperties[cls2DATextSerializer.DefaultProperty] = Convert.ToString(source.ExtendedProperties[cls2DATextSerializer.DefaultProperty]);
                    foreach (DataRow sourceRow in source.Rows)
                    {
                        if (sourceRow.RowState ==
                            DataRowState.Deleted)
                        {
                            continue;
                        }

                        DataRow row = result.NewRow();

                        row[0] =
                            Convert.ToString(sourceRow[0]);

                        for (int column = 1;
                            column < result.Columns.Count;
                            column++)
                        {
                            row[column] =
                                cls2DABinarySerializer
                                    .NormalizeCellValue(
                                        sourceRow[column]);
                        }

                        result.Rows.Add(row);
                    }

                    result.AcceptChanges();

                    return result;
                }
                catch
                {
                    result.Dispose();
                    throw;
                }
            }
        }

        #endregion

        #region XML Serialization

        /// <summary>Serializes the current object.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>Serialize(table, true)</c>.</returns>
        public static byte[] Serialize(DataTable table)
        {
            return Serialize(table, true);
        }

        /// <summary>Serializes the current object.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="includeSchema">The include schema value.</param>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        public static byte[] Serialize(
            DataTable table,
            bool includeSchema)
        {
            cls2DABinarySerializer.ValidateTable(table);

            using (MemoryStream stream =
                new MemoryStream())
            {
                Write(stream, table, includeSchema);

                return stream.ToArray();
            }
        }

        /// <summary>Performs the to xml operation.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>ToXml(table, true)</c>.</returns>
        public static string ToXml(DataTable table)
        {
            return ToXml(table, true);
        }

        /// <summary>Performs the to xml operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="includeSchema">The include schema value.</param>
        /// <returns>The value of <c>Encoding.UTF8.GetString( Serialize(table, includeSchema))</c>.</returns>
        public static string ToXml(
            DataTable table,
            bool includeSchema)
        {
            return Encoding.UTF8.GetString(
                Serialize(table, includeSchema));
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="table">The table value.</param>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream is not writable..</exception>
        public static void Write(
            Stream stream,
            DataTable table,
            bool includeSchema = true)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanWrite)
                throw new ArgumentException(
                    "The stream is not writable.", "stream");

            cls2DABinarySerializer.ValidateTable(table);

            using (DataSet dataSet =
                new DataSet(DataSetName))
            {
                if (!includeSchema && !String.IsNullOrEmpty(Convert.ToString(table.ExtendedProperties[cls2DATextSerializer.DefaultProperty])))
                    throw new InvalidDataException("XML without a schema cannot retain the table DEFAULT. Include the schema or clear the default explicitly.");
                DataTable copy = table.Copy();

                dataSet.Tables.Add(copy);

                XmlWriterSettings settings =
                    new XmlWriterSettings();

                settings.Encoding =
                    new UTF8Encoding(false);

                settings.Indent = true;
                settings.CloseOutput = false;

                using (XmlWriter writer =
                    XmlWriter.Create(stream, settings))
                {
                    dataSet.WriteXml(
                        writer,
                        includeSchema
                            ? XmlWriteMode.WriteSchema
                            : XmlWriteMode.IgnoreSchema);
                }
            }
        }

        /// <summary>Writes file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="table">The table value.</param>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public static void WriteFile(
            string path,
            DataTable table,
            bool includeSchema = true)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            byte[] data =
                Serialize(table, includeSchema);

            cls2DABinarySerializer.WriteFileAtomic(
                path, data);
        }

        #endregion

        #region XML Reader Settings

        /// <summary>Creates reader settings.</summary>
        /// <returns>The value of <c>settings</c>.</returns>
        private static XmlReaderSettings CreateReaderSettings()
        {
            XmlReaderSettings settings =
                new XmlReaderSettings();

            settings.DtdProcessing =
                DtdProcessing.Prohibit;

            settings.XmlResolver = null;

            settings.CloseInput = false;

            settings.MaxCharactersInDocument =
                64L * 1024L * 1024L;

            return settings;
        }

        #endregion
    }
}
