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

        private const long MaximumDocumentCharacters =
            16L * 1024L * 1024L;

        #endregion

        #region File Serialisation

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

        public static byte[] ToByteArray(MapInfo mapInfo)
        {
            using (MemoryStream stream =
                new MemoryStream())
            {
                Save(stream, mapInfo);

                return stream.ToArray();
            }
        }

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

        public static string ToXml(MapInfo mapInfo)
        {
            return Encoding.UTF8.GetString(
                ToByteArray(mapInfo));
        }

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