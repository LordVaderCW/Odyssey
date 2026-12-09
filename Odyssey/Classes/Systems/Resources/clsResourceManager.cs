// Odyssey SDK: clsResourceManager.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using Odyssey.Classes.Global.Application;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Reads global and archive resource bytes while reusing a parsed catalogue cache.</summary>
    /// <remarks>Payload bytes and open file handles are not retained by the catalogue cache. Keep a manager for related lookups and clear the cache after external replacements that preserve file stamps.</remarks>
    public sealed class clsResourceManager
    {
        #region Fields

        /// <summary>Stores the context.</summary>
        private readonly OdysseyContext context;

        #endregion

        #region Constructor

        /// <summary>Initializes a new instance of <c>clsResourceManager</c>.</summary>
        /// <param name="context">The context value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: context.</exception>
        public clsResourceManager(OdysseyContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            this.context = context;

            Catalog = new clsResourceCatalog();
        }

        #endregion

        #region Properties

        /// <summary>Gets the catalogue used for this manager's KEY, BIF and archive lookups.</summary>
        public clsResourceCatalog Catalog
        {
            get;
            private set;
        }

        #endregion

        #region Validation

        /// <summary>Validates name.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid resource name..</exception>
        internal static void ValidateName(string name)
        {
            if (String.IsNullOrWhiteSpace(name) ||
                name == "." ||
                name == ".." ||
                name.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                name.IndexOfAny(
                    new char[] { '/', '\\', ':' }) >= 0)
            {
                throw new ArgumentException(
                    "Invalid resource name.",
                    "name");
            }
        }

        #endregion

        #region Game Resource Retrieval

        /// <summary>
        /// Clears this manager's parsed resource catalogues and lookup indexes.
        /// Use after edits that preserve file size and timestamps.
        /// </summary>
        public void ClearCache()
        {
            Catalog.ClearCache();
        }

        /// <summary>Reads enabled Override, then KEY/BIF. Textures also fall back to GUI and high/medium/low PC texture packs in the configured texture directory.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>Resource bytes, or null if no matching KEY entry exists after Override lookup.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown resource type..</exception>
        /// <remarks>Rejects empty or path-like resource names and unknown resource extensions. Requires the selected game to be available. I/O and malformed archive errors propagate. No game files are written.</remarks>
        public byte[] GetGameResource(
            int version,
            string resRef,
            string type)
        {
            ValidateName(resRef);

            int id =
                clsResourceTypeRegistry.GetIDForRsrcType(type);

            if (id < 0)
            {
                throw new ArgumentException(
                    "Unknown resource type.",
                    "type");
            }

            OdysseyGameContext game =
                context.GetGame(version);

            game.EnsureAvailable();

            if (context.Settings.bUseOverrideFiles)
            {
                string path = Path.Combine(
                    game.OverridePath,
                    resRef + "." +
                    clsResourceTypeRegistry.GetRsrcTypeForID(id));

                if (File.Exists(path))
                {
                    return File.ReadAllBytes(path);
                }
            }

            byte[] indexed = GetBIFFResourceData(
                version,
                resRef,
                id);
            if (indexed != null) return indexed;
            string extension = clsResourceTypeRegistry.GetRsrcTypeForID(id);
            if (extension == "tpc" || extension == "tga" || extension == "txi")
            {
                // Authoring lookup prefers the highest available PC pack; it does not change the game's texture-quality setting.
                foreach (string pack in new[] { "swpc_tex_gui.erf", "swpc_tex_tpa.erf", "swpc_tex_tpb.erf", "swpc_tex_tpc.erf" })
                {
                    string archive = Path.Combine(game.TextureDirectory, pack); if (!File.Exists(archive)) continue;
                    var entry = Catalog.FindArchive(archive, resRef, id); if (entry == null) continue;
                    if (entry.Length > 134217728) throw new InvalidDataException("Texture resource exceeds 128 MiB: " + resRef);
                    return Read(entry);
                }
            }
            return null;
        }

        /// <summary>Finds a resource in the selected game's KEY catalogue and reads its BIF payload.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resource bytes, or null when no matching catalogue entry exists.</returns>
        public byte[] GetBIFFResourceData(
            int version,
            string resRef,
            int type)
        {
            OdysseyGameContext game =
                context.GetGame(version);

            clsResourceCatalog.Entry entry =
                Catalog.FindKey(game, resRef, type, false);
            return entry == null ? null : Read(entry);
        }

        /// <summary>Finds a resource using the catalogue's template-BIF filter and reads its payload.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resource bytes, or null when no matching entry exists.</returns>
        public byte[] GetTemplateBifResourceData(
            int version,
            string resRef,
            int type)
        {
            OdysseyGameContext game =
                context.GetGame(version);

            clsResourceCatalog.Entry entry =
                Catalog.FindKey(game, resRef, type, true);
            return entry == null ? null : Read(entry);
        }

        #endregion

        #region Resource Entry Reading

        /// <summary>Reads the payload described by a catalogue entry, resolving a BIF entry offset when necessary.</summary>
        /// <param name="entry">The entry value.</param>
        /// <returns>A newly read byte array containing the requested range.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
        /// <remarks>Validates the range against the archive length. Null entries, out-of-range data and premature end-of-file are rejected. The reader is closed before returning.</remarks>
        public byte[] Read(clsResourceCatalog.Entry entry)
        { return Read(entry,Int32.MaxValue); }

        /// <summary>Reads one resource with a byte limit checked after resolving BIF metadata and before allocating its payload.</summary>
        public byte[] Read(clsResourceCatalog.Entry entry,int maximumBytes)
        {
            if (maximumBytes < 1) throw new ArgumentOutOfRangeException("maximumBytes");
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            if (entry.Offset < 0)
            {
                entry = Catalog.FindBiff(entry.ArchivePath, entry.ResourceID);
            }
            if (entry.Length > maximumBytes) throw new InvalidDataException(entry.FileName + " exceeds the " + maximumBytes + " byte resource limit.");

            using (BinaryReader reader =
                new BinaryReader(
                    File.OpenRead(entry.ArchivePath)))
            {
                return ReadRange(
                    reader,
                    entry.Offset,
                    entry.Length);
            }
        }

        /// <summary>Reads range.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        private static byte[] ReadRange(
            BinaryReader reader,
            long offset,
            long length)
        {
            clsResourceCatalog.CheckRange(
                reader.BaseStream,
                offset,
                length);

            reader.BaseStream.Position = offset;

            byte[] data = reader.ReadBytes(
                checked((int)length));

            if (data.LongLength != length)
            {
                throw new EndOfStreamException();
            }

            return data;
        }

        #endregion

        #region BIF Resource Retrieval

        /// <summary>Gets biff resource.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="resourceID">The resource id value.</param>
        /// <returns>The value of <c>ReadRange( reader, offset, length)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceID.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Unsupported BIF header..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: BIF resource not found..</exception>
        public static byte[] GetBIFFResource(
            string path,
            int resourceID)
        {
            if (resourceID < 0 ||
                resourceID > 0xFFFFF)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceID");
            }

            using (BinaryReader reader =
                new BinaryReader(File.OpenRead(path)))
            {
                if (clsResourceCatalog.ReadName(reader, 4) != "BIFF" ||
                    clsResourceCatalog.ReadName(reader, 4) != "V1  ")
                {
                    throw new InvalidDataException(
                        "Unsupported BIF header.");
                }

                uint count = reader.ReadUInt32();

                reader.ReadUInt32();

                uint table = reader.ReadUInt32();

                clsResourceCatalog.CheckRange(
                    reader.BaseStream,
                    table,
                    16L * count);

                reader.BaseStream.Position = table;

                for (uint i = 0; i < count; i++)
                {
                    uint id = reader.ReadUInt32();
                    uint offset = reader.ReadUInt32();
                    uint length = reader.ReadUInt32();

                    reader.ReadUInt32();

                    if ((id & 0xFFFFF) == (uint)resourceID)
                    {
                        return ReadRange(
                            reader,
                            offset,
                            length);
                    }
                }

                throw new FileNotFoundException(
                    "BIF resource not found.");
            }
        }

        #endregion

        #region Archive Resource Retrieval

        /// <summary>Reads an archive resource by its catalogue index.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The selected entry's payload. An out-of-range index throws.</returns>
        public byte[] GetArchiveResource(
            string path,
            int index)
        {
            return Read(Catalog.GetArchiveEntry(path, index));
        }

        /// <summary>Finds an archive resource by reference and numeric type.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The matching resource bytes, or null when no entry matches.</returns>
        public byte[] GetArchiveResource(
            string path,
            string resRef,
            int type)
        {
            clsResourceCatalog.Entry entry = Catalog.FindArchive(path, resRef, type);
            return entry == null ? null : Read(entry);
        }

        #endregion
    }
}
