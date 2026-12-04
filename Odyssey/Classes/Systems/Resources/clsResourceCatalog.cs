using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Globalization;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsResourceCatalog
    {
        #region Catalogue Cache

        private sealed class CachedCatalog
        {
            internal long Length;
            internal DateTime LastWriteTimeUtc;
            internal DateTime CreationTimeUtc;
            internal Entry[] Entries;
            internal readonly Dictionary<string, Entry> Names =
                new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
            internal readonly Dictionary<string, Entry> Templates =
                new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
            internal readonly Dictionary<uint, Entry> IDs =
                new Dictionary<uint, Entry>();

            internal bool Matches(FileInfo file)
            {
                return file.Exists && Length == file.Length &&
                    LastWriteTimeUtc == file.LastWriteTimeUtc &&
                    CreationTimeUtc == file.CreationTimeUtc;
            }
        }

        private readonly object cacheLock = new object();
        private readonly Dictionary<string, CachedCatalog> cache =
            new Dictionary<string, CachedCatalog>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Discards parsed KEY, BIF and archive indexes. No resource payloads
        /// or open file handles are cached. Files normally refresh automatically
        /// when their size, creation time or last-write time changes; call this
        /// after an edit that deliberately preserves all of those attributes.
        /// </summary>
        public void ClearCache()
        {
            lock (cacheLock)
                cache.Clear();
        }

        private static string LookupKey(string name, int type)
        {
            return type.ToString(CultureInfo.InvariantCulture) + "\0" + name;
        }

        private CachedCatalog GetCatalog(
            string kind, string path, Func<Entry[]> read)
        {
            string cacheKey = kind + "\0" + Path.GetFullPath(path);
            lock (cacheLock)
            {
                FileInfo file = new FileInfo(path);
                CachedCatalog existing;
                if (cache.TryGetValue(cacheKey, out existing) &&
                    existing.Matches(file))
                    return existing;

                cache.Remove(cacheKey);
                if (!file.Exists)
                    throw new FileNotFoundException("Resource catalogue not found.", path);

                CachedCatalog candidate = new CachedCatalog();
                candidate.Length = file.Length;
                candidate.LastWriteTimeUtc = file.LastWriteTimeUtc;
                candidate.CreationTimeUtc = file.CreationTimeUtc;
                candidate.Entries = read();

                // Never publish a catalogue observed changing during parsing.
                if (!candidate.Matches(new FileInfo(path)))
                    throw new IOException("Resource catalogue changed while being read: " + path);

                foreach (Entry entry in candidate.Entries)
                {
                    string key = LookupKey(entry.ResRef, entry.ResourceType);
                    // Preserve the previous first-match lookup behaviour.
                    if (!candidate.Names.ContainsKey(key))
                        candidate.Names.Add(key, entry);
                    if (String.Equals(Path.GetFileName(entry.ArchivePath),
                        "templates.bif", StringComparison.OrdinalIgnoreCase) &&
                        !candidate.Templates.ContainsKey(key))
                        candidate.Templates.Add(key, entry);
                    if (!candidate.IDs.ContainsKey(entry.ResourceID))
                        candidate.IDs.Add(entry.ResourceID, entry);
                }

                cache.Add(cacheKey, candidate);
                return candidate;
            }
        }

        private CachedCatalog GetKeyCatalog(OdysseyGameContext game)
        {
            if (game == null)
                throw new ArgumentNullException("game");
            return GetCatalog("KEY", game.KeyPath,
                delegate { return ReadKeyCore(game); });
        }

        internal Entry FindKey(
            OdysseyGameContext game, string name, int type, bool templatesOnly)
        {
            CachedCatalog catalog = GetKeyCatalog(game);
            Entry result;
            (templatesOnly ? catalog.Templates : catalog.Names).TryGetValue(
                LookupKey(name, type), out result);
            return result;
        }

        internal Entry FindArchive(string path, string name, int type)
        {
            CachedCatalog catalog = GetArchiveCatalog(path);
            Entry result;
            catalog.Names.TryGetValue(LookupKey(name, type), out result);
            return result;
        }

        private CachedCatalog GetArchiveCatalog(string path)
        {
            path = Path.GetFullPath(path);
            return GetCatalog("Archive", path,
                delegate { return ReadArchiveCore(path); });
        }

        internal Entry GetArchiveEntry(string path, int index)
        {
            Entry[] entries = GetArchiveCatalog(path).Entries;
            if (index < 0 || index >= entries.Length)
                throw new ArgumentOutOfRangeException("index");
            return entries[index];
        }

        internal Entry FindBiff(string path, uint id)
        {
            path = Path.GetFullPath(path);
            CachedCatalog catalog = GetCatalog("BIF", path,
                delegate { return ReadBiffCore(path); });
            Entry result;
            if (!catalog.IDs.TryGetValue(id, out result))
                throw new FileNotFoundException("BIF resource not found.");
            return result;
        }

        private static Entry[] ReadBiffCore(string path)
        {
            using (BinaryReader reader = new BinaryReader(File.OpenRead(path)))
            {
                if (ReadName(reader, 4) != "BIFF" || ReadName(reader, 4) != "V1  ")
                    throw new InvalidDataException("Unsupported BIF header.");

                uint count = reader.ReadUInt32();
                reader.ReadUInt32();
                uint table = reader.ReadUInt32();
                CheckRange(reader.BaseStream, table, 16L * count);
                reader.BaseStream.Position = table;
                Entry[] entries = new Entry[checked((int)count)];
                for (int i = 0; i < entries.Length; i++)
                {
                    uint id = reader.ReadUInt32();
                    uint offset = reader.ReadUInt32();
                    uint length = reader.ReadUInt32();
                    uint type = reader.ReadUInt32();
                    CheckRange(reader.BaseStream, offset, length);
                    entries[i] = new Entry(String.Empty, unchecked((int)type),
                        path, id & 0xFFFFF, offset, length);
                }
                return entries;
            }
        }

        #endregion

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
            // Entries are immutable; clone the array so callers cannot corrupt
            // the cached ordering or replace entries seen by other callers.
            return (Entry[])GetKeyCatalog(game).Entries.Clone();
        }

        private static Entry[] ReadKeyCore(OdysseyGameContext game)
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
            return (Entry[])GetArchiveCatalog(path).Entries.Clone();
        }

        private static Entry[] ReadArchiveCore(string path)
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
