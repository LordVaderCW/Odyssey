using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsResourceCatalog
    {
        #region Resource Entry

        public sealed class Entry
        {
            internal Entry(
                string name,
                int type,
                string path,
                uint id,
                long offset,
                long length)
            {
                ResRef = name;
                ResourceType = type;
                ArchivePath = path;
                ResourceID = id;
                Offset = offset;
                Length = length;
            }

            public string ResRef
            {
                get;
                private set;
            }

            public int ResourceType
            {
                get;
                private set;
            }

            public string ArchivePath
            {
                get;
                private set;
            }

            public uint ResourceID
            {
                get;
                private set;
            }

            public long Offset
            {
                get;
                private set;
            }

            public long Length
            {
                get;
                private set;
            }

            public string FileName
            {
                get
                {
                    return ResRef + "." +
                        clsResourceTypeRegistry.GetRsrcTypeForID(
                            ResourceType);
                }
            }
        }

        #endregion

        #region Binary Validation

        internal static void CheckRange(
            Stream stream,
            long offset,
            long length)
        {
            if (offset < 0 ||
                length < 0 ||
                offset > stream.Length ||
                length > stream.Length - offset)
            {
                throw new InvalidDataException(
                    "Invalid archive range.");
            }
        }

        internal static string ReadName(
            BinaryReader reader,
            int count)
        {
            byte[] bytes = reader.ReadBytes(count);

            if (bytes.Length != count)
            {
                throw new EndOfStreamException();
            }

            return Encoding.ASCII
                .GetString(bytes)
                .TrimEnd('\0');
        }

        internal static void Header(
            BinaryReader reader,
            string signature)
        {
            if (ReadName(reader, 4) != signature ||
                ReadName(reader, 4) != "V1.0")
            {
                throw new InvalidDataException(
                    "Unsupported archive header: " + signature);
            }
        }

        #endregion

        #region KEY Resource Catalogue

        public Entry[] ReadKey(OdysseyGameContext game)
        {
            if (game == null)
            {
                throw new ArgumentNullException("game");
            }

            game.EnsureAvailable();

            using (BinaryReader reader =
                new BinaryReader(File.OpenRead(game.KeyPath)))
            {
                if (ReadName(reader, 4) != "KEY " ||
                    ReadName(reader, 4) != "V1  ")
                {
                    throw new InvalidDataException(
                        "Unsupported KEY header.");
                }

                uint bifCount = reader.ReadUInt32();
                uint keyCount = reader.ReadUInt32();

                uint bifOffset = reader.ReadUInt32();
                uint keyOffset = reader.ReadUInt32();

                Stream stream = reader.BaseStream;

                CheckRange(
                    stream,
                    bifOffset,
                    12L * bifCount);

                CheckRange(
                    stream,
                    keyOffset,
                    22L * keyCount);

                string[] paths =
                    new string[checked((int)bifCount)];

                string root =
                    game.DirectoryPath.TrimEnd(
                        Path.DirectorySeparatorChar,
                        Path.AltDirectorySeparatorChar) +
                    Path.DirectorySeparatorChar;

                for (int i = 0; i < paths.Length; i++)
                {
                    stream.Position = bifOffset + 12L * i;

                    reader.ReadUInt32();

                    uint nameOffset = reader.ReadUInt32();
                    ushort nameLength = reader.ReadUInt16();

                    reader.ReadUInt16();

                    CheckRange(
                        stream,
                        nameOffset,
                        nameLength);

                    stream.Position = nameOffset;

                    string name = ReadName(
                        reader,
                        nameLength);

                    name = name.Replace(
                        '\\',
                        Path.DirectorySeparatorChar);

                    name = name.Replace(
                        '/',
                        Path.DirectorySeparatorChar);

                    string full = Path.GetFullPath(
                        Path.Combine(root, name));

                    if (!full.StartsWith(
                        root,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException(
                            "BIF path escapes game directory.");
                    }

                    paths[i] = full;
                }

                List<Entry> entries = new List<Entry>();

                stream.Position = keyOffset;

                for (uint i = 0; i < keyCount; i++)
                {
                    string name = ReadName(reader, 16);

                    int type = reader.ReadUInt16();

                    uint id = reader.ReadUInt32();

                    uint index = id >> 20;

                    if (index >= bifCount)
                    {
                        throw new InvalidDataException(
                            "Invalid BIF index.");
                    }

                    entries.Add(
                        new Entry(
                            name,
                            type,
                            paths[index],
                            id & 0xFFFFF,
                            -1,
                            -1));
                }

                return entries.ToArray();
            }
        }

        #endregion

        #region Archive Resource Catalogue

        public Entry[] ReadArchive(string path)
        {
            path = Path.GetFullPath(path);

            using (BinaryReader reader =
                new BinaryReader(File.OpenRead(path)))
            {
                string signature = ReadName(reader, 4);
                string version = ReadName(reader, 4);

                Stream stream = reader.BaseStream;

                List<Entry> entries = new List<Entry>();

                if (signature == "RIM " &&
                    version == "V1.0")
                {
                    reader.ReadUInt32();

                    uint count = reader.ReadUInt32();
                    uint offset = reader.ReadUInt32();

                    CheckRange(
                        stream,
                        offset,
                        32L * count);

                    stream.Position = offset;

                    for (uint i = 0; i < count; i++)
                    {
                        string name = ReadName(reader, 16);

                        int type = reader.ReadInt32();

                        uint id = reader.ReadUInt32();
                        uint start = reader.ReadUInt32();
                        uint length = reader.ReadUInt32();

                        CheckRange(
                            stream,
                            start,
                            length);

                        entries.Add(
                            new Entry(
                                name,
                                type,
                                path,
                                id,
                                start,
                                length));
                    }
                }
                else if (
                    (signature == "ERF " ||
                     signature == "MOD " ||
                     signature == "SAV " ||
                     signature == "HAK ") &&
                    version == "V1.0")
                {
                    reader.ReadUInt32();
                    reader.ReadUInt32();

                    uint count = reader.ReadUInt32();

                    reader.ReadUInt32();

                    uint keys = reader.ReadUInt32();
                    uint resources = reader.ReadUInt32();

                    CheckRange(
                        stream,
                        keys,
                        24L * count);

                    CheckRange(
                        stream,
                        resources,
                        8L * count);

                    for (uint i = 0; i < count; i++)
                    {
                        stream.Position = keys + 24L * i;

                        string name = ReadName(reader, 16);

                        uint id = reader.ReadUInt32();

                        int type = reader.ReadUInt16();

                        if (id >= count)
                        {
                            throw new InvalidDataException(
                                "Invalid ERF resource ID.");
                        }

                        stream.Position =
                            resources + 8L * id;

                        uint start = reader.ReadUInt32();
                        uint length = reader.ReadUInt32();

                        CheckRange(
                            stream,
                            start,
                            length);

                        entries.Add(
                            new Entry(
                                name,
                                type,
                                path,
                                id,
                                start,
                                length));
                    }
                }
                else
                {
                    throw new InvalidDataException(
                        "Unsupported archive format.");
                }

                return entries.ToArray();
            }
        }

        #endregion
    }
}