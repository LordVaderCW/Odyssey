// Odyssey SDK: clsMapInfoSerializer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>
    /// Provides XML serialisation and deserialisation
    /// for Odyssey module map databases.
    /// </summary>
    public static class clsMapInfoSerializer
    {
        #region Constants

        /// <summary>Stores the maximum document characters.</summary>
        private const long MaximumDocumentCharacters =
            16L * 1024L * 1024L;

        #endregion

        #region File Serialisation

        /// <summary>Validates and saves map metadata as XML through a temporary file in the output directory.</summary>
        /// <param name="outputPath">The destination file path. Check this overload's overwrite behaviour before using an existing file.</param>
        /// <param name="mapInfo">The map info value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        /// <remarks>Creates the directory if needed and replaces an existing destination. The temporary file is flushed before replacement and removed on failure when possible. This is an XML writer, not a legacy BFD writer.</remarks>
        public static void Save(
            string outputPath,
            MapInfo mapInfo)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "outputPath");
            }

            Validate(mapInfo);

            string fullPath =
                Path.GetFullPath(outputPath);

            string directory =
                Path.GetDirectoryName(fullPath);

            Directory.CreateDirectory(directory);

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (FileStream stream = new FileStream(
                    temporaryPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    Save(stream, mapInfo);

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
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        /// <summary>Validates and writes map metadata as indented UTF-8 XML.</summary>
        /// <param name="stream">Non-null writable destination stream. Remains open after serialization.</param>
        /// <param name="mapInfo">The map info value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be writable..</exception>
        /// <remarks>The caller's stream remains open. Requires a writable stream; writes at its current position.</remarks>
        public static void Save(
            Stream stream,
            MapInfo mapInfo)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanWrite)
            {
                throw new ArgumentException(
                    "The stream must be writable.",
                    "stream");
            }

            Validate(mapInfo);

            XmlSerializer serializer =
                new XmlSerializer(typeof(MapInfo));

            XmlWriterSettings settings =
                new XmlWriterSettings();

            settings.Encoding = new UTF8Encoding(false);
            settings.Indent = true;
            settings.IndentChars = "    ";
            settings.CloseOutput = false;

            using (XmlWriter writer =
                XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, mapInfo);
            }
        }

        #endregion

        #region File Deserialisation

        /// <summary>Loads and validates an XML map database from a file.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The validated map metadata.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A map database file path is required..</exception>
        /// <remarks>This overload is XML-only. Use clsMapInfoStatus.ReadMapInfoFile for XML/BFD compatibility. The file is closed before returning.</remarks>
        public static MapInfo Load(string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "A map database file path is required.",
                    "filepath");
            }

            using (FileStream stream = new FileStream(
                filepath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                return Load(stream);
            }
        }

        /// <summary>Loads and validates XML map metadata from the current stream position.</summary>
        /// <param name="stream">Non-null readable XML input stream. Remains open; its position advances during parsing.</param>
        /// <returns>The validated map metadata.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be readable..</exception>
        /// <remarks>Leaves the stream open, prohibits DTDs, disables the XML resolver and limits document characters. Does not support BFD input.</remarks>
        public static MapInfo Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (!stream.CanRead)
            {
                throw new ArgumentException(
                    "The stream must be readable.",
                    "stream");
            }

            XmlSerializer serializer =
                new XmlSerializer(typeof(MapInfo));

            XmlReaderSettings settings =
                new XmlReaderSettings();

            settings.DtdProcessing =
                DtdProcessing.Prohibit;

            settings.XmlResolver = null;

            settings.CloseInput = false;

            settings.MaxCharactersInDocument =
                MaximumDocumentCharacters;

            MapInfo mapInfo;

            using (XmlReader reader =
                XmlReader.Create(stream, settings))
            {
                mapInfo =
                    serializer.Deserialize(reader) as MapInfo;
            }

            Validate(mapInfo);

            return mapInfo;
        }

        #endregion

        #region Binary Array Serialisation

        /// <summary>Performs the to byte array operation.</summary>
        /// <param name="mapInfo">The map info value.</param>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        public static byte[] ToByteArray(MapInfo mapInfo)
        {
            using (MemoryStream stream =
                new MemoryStream())
            {
                Save(stream, mapInfo);

                return stream.ToArray();
            }
        }

        /// <summary>Performs the from byte array operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <returns>The value of <c>Load(stream)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public static MapInfo FromByteArray(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            using (MemoryStream stream =
                new MemoryStream(data, false))
            {
                return Load(stream);
            }
        }

        #endregion

        #region XML String Serialisation

        /// <summary>Performs the to xml operation.</summary>
        /// <param name="mapInfo">The map info value.</param>
        /// <returns>The value of <c>Encoding.UTF8.GetString( ToByteArray(mapInfo))</c>.</returns>
        public static string ToXml(MapInfo mapInfo)
        {
            return Encoding.UTF8.GetString(
                ToByteArray(mapInfo));
        }

        /// <summary>Performs the from xml operation.</summary>
        /// <param name="xml">The xml value.</param>
        /// <returns>The value of <c>FromByteArray( Encoding.UTF8.GetBytes(xml))</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: XML map information is required..</exception>
        public static MapInfo FromXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                throw new ArgumentException(
                    "XML map information is required.",
                    "xml");
            }

            return FromByteArray(
                Encoding.UTF8.GetBytes(xml));
        }

        #endregion

        #region Database Validation

        /// <summary>Validates the current object.</summary>
        /// <param name="mapInfo">The map info value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: mapInfo.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The map database contains no map list.; The map database contains a null entry.; A map entry has no resource name..</exception>
        public static void Validate(MapInfo mapInfo)
        {
            if (mapInfo == null)
            {
                throw new ArgumentNullException("mapInfo");
            }

            if (mapInfo.MapList == null)
            {
                throw new InvalidDataException(
                    "The map database contains no map list.");
            }

            HashSet<string> names =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (MapInfo.Map map in mapInfo.MapList)
            {
                if (map == null)
                {
                    throw new InvalidDataException(
                        "The map database contains a null entry.");
                }

                if (string.IsNullOrWhiteSpace(map.MapName))
                {
                    throw new InvalidDataException(
                        "A map entry has no resource name.");
                }

                if (!names.Add(map.MapName))
                {
                    throw new InvalidDataException(
                        "Duplicate map resource name: " +
                        map.MapName);
                }
            }
        }

        #endregion
    }
}