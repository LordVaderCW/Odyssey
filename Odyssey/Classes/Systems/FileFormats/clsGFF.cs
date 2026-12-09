// Odyssey SDK: clsGFF.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.IO;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.FileFormats
{
    // GENERAL FILE FORMAT SYSTEM

    

    /// <summary>Provides gff functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class clsGFF
    {
        #region Fields

        /// <summary>Stores the g struct offset, g struct count.</summary>
        private int g_StructOffset, g_StructCount;
        /// <summary>Stores the g field offset, g field count.</summary>
        private int g_FieldOffset, g_FieldCount;
        /// <summary>Stores the g label offset, g label count.</summary>
        private int g_LabelOffset, g_LabelCount;
        /// <summary>Stores the g field data offset, g field data count.</summary>
        private int g_FieldDataOffset, g_FieldDataCount;
        /// <summary>Stores the g field indices offset, g field indices count.</summary>
        private int g_FieldIndicesOffset, g_FieldIndicesCount;
        /// <summary>Stores the g list indices offset, g list indices count.</summary>
        private int g_ListIndicesOffset, g_ListIndicesCount;

        /// <summary>Stores the g ms.</summary>
        private MemoryStream g_ms;
        /// <summary>Stores the g rdr.</summary>
        private BinaryReader g_rdr;

        /// <summary>Stores the g struct arr.</summary>
        public Array g_structArr;

        /// <summary>Stores the g gff list arr.</summary>
        public ArrayList g_gff_ListArr = new ArrayList();

        /// <summary>Stores the g tab level.</summary>
        private int g_tabLevel;

        /// <summary>Stores the g stringbuilder.</summary>
        private StringBuilder g_stringbuilder =
            new StringBuilder();

        /// <summary>Stores the g b rtf mode.</summary>
        private bool g_bRTF_mode = true;

        /// <summary>Stores the node search path.</summary>
        private string[] NodeSearchPath;
        /// <summary>Stores the node search level.</summary>
        private int NodeSearchLevel;

        /// <summary>Stores the root gff struct.</summary>
        private GFF_Struct root_GFFStruct;

        /// <summary>Stores the dialog tlk.</summary>
        private clsDialogTlk dialogTlk;

        /// <summary>Stores the kotor version index.</summary>
        protected int KotorVersionIndex;

        /// <summary>Stores the sizeof gff struct.</summary>
        private const int sizeofGFF_Struct = 12;
        /// <summary>Stores the sizeof gff field.</summary>
        private const int sizeofGFF_Field = 12;

        /// <summary>Stores the text encoding.</summary>
        private static readonly Encoding TextEncoding =
            Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsGFF</c>.</summary>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        public clsGFF(int KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
            CreateRootStruct();
        }

        /// <summary>Initializes a new instance of <c>clsGFF</c>.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        /// <param name="RTF_Mode">The rtf mode value. The default is true.</param>
        public clsGFF(
            byte[] bytes,
            int KotorVerIndex,
            bool RTF_Mode = true)
            : this(KotorVerIndex)
        {
            RTFMode = RTF_Mode;
            Parse(bytes);
        }

        /// <summary>Initializes a new instance of <c>clsGFF</c>.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        /// <param name="RTF_Mode">The rtf mode value. The default is true.</param>
        public clsGFF(
            FileStream fs,
            int KotorVerIndex,
            bool RTF_Mode = true)
            : this(KotorVerIndex)
        {
            RTFMode = RTF_Mode;
            Parse(fs);
        }

        /// <summary>Initializes a new instance of <c>clsGFF</c>.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <param name="KotorVerIndex">The kotor ver index value.</param>
        /// <param name="RTF_Mode">The rtf mode value. The default is true.</param>
        public clsGFF(
            string filepath,
            int KotorVerIndex,
            bool RTF_Mode = true)
            : this(
                File.ReadAllBytes(filepath),
                KotorVerIndex,
                RTF_Mode)
        {
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the dialog tlk.</summary>
        public clsDialogTlk DialogTlk
        {
            get { return dialogTlk; }
            set { dialogTlk = value; }
        }

        /// <summary>Gets or sets the rtf mode.</summary>
        public bool RTFMode
        {
            get { return g_bRTF_mode; }
            set { g_bRTF_mode = value; }
        }

        /// <summary>Gets the game version index.</summary>
        public int GameVersionIndex
        {
            get { return KotorVersionIndex; }
        }

        /// <summary>Gets the root structure.</summary>
        public GFF_Struct RootStructure
        {
            get { return root_GFFStruct; }
        }

        /// <summary>Gets the structure count.</summary>
        public int StructureCount
        {
            get
            {
                return g_structArr == null
                    ? 0
                    : g_structArr.Length;
            }
        }

        /// <summary>Gets the registered list count.</summary>
        public int RegisteredListCount
        {
            get { return g_gff_ListArr.Count; }
        }

        /// <summary>Gets the file type.</summary>
        public string FileType { get; private set; }

        /// <summary>Gets the file version.</summary>
        public string FileVersion { get; private set; }

        #endregion

        #region General Information

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>g_stringbuilder.ToString()</c>.</returns>
        public override string ToString()
        {
            return g_stringbuilder.ToString();
        }

        /// <summary>Performs the kotor vers index operation.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int KotorVersIndex()
        {
            return VerifyNodeExists("KTGameVerIndex")
                ? Convert.ToInt32(
                    GetNodeValue("KTGameVerIndex"))
                : -1;
        }

        /// <summary>Gets field type str.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The value of <c>type &gt;= 0 &amp;&amp; type &lt; names.Length ? names[type] : &quot;Unknown type: &quot; + type</c>.</returns>
        public string getFieldTypeStr(int type)
        {
            string[] names =
            {
                "byte",
                "char",
                "word",
                "short",
                "dword",
                "int",
                "dword64",
                "int64",
                "float",
                "double",
                "CExoString",
                "CResRef",
                "CExoLocString",
                "void",
                "Struct",
                "List",
                "GFF Type 16",
                "GFF Type 17"
            };

            return type >= 0 && type < names.Length
                ? names[type]
                : "Unknown type: " + type;
        }

        #endregion

        #region Parsing System

        /// <summary>Parses the current object.</summary>
        /// <param name="fs">The fs used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Parse(FileStream fs)
        {
            Parse((Stream)fs);
        }

        /// <summary>Parses the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream must be readable..</exception>
        public void Parse(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (!stream.CanRead)
                throw new ArgumentException(
                    "The stream must be readable.",
                    "stream");

            using (MemoryStream buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);
                Parse(buffer.ToArray());
            }
        }

        /// <summary>Parses the current object.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Incomplete GFF header..</exception>
        public void Parse(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException("bytes");

            if (bytes.Length < 56)
                throw new InvalidDataException(
                    "Incomplete GFF header.");

            g_gff_ListArr.Clear();

            g_stringbuilder.Length = 0;
            g_tabLevel = 0;

            NodeSearchPath = null;
            NodeSearchLevel = 0;

            try
            {
                using (g_ms = new MemoryStream(bytes, false))
                using (g_rdr = new BinaryReader(
                    g_ms,
                    Encoding.ASCII))
                {
                    FileType = Encoding.ASCII.GetString(
                        ReadExactBytes(4)).Trim();

                    FileVersion = Encoding.ASCII.GetString(
                        ReadExactBytes(4));

                    if (FileVersion != "V3.2")
                        throw new InvalidDataException(
                            "Unsupported GFF version: " +
                            FileVersion);

                    g_StructOffset = g_rdr.ReadInt32();
                    g_StructCount = g_rdr.ReadInt32();

                    g_FieldOffset = g_rdr.ReadInt32();
                    g_FieldCount = g_rdr.ReadInt32();

                    g_LabelOffset = g_rdr.ReadInt32();
                    g_LabelCount = g_rdr.ReadInt32();

                    g_FieldDataOffset = g_rdr.ReadInt32();
                    g_FieldDataCount = g_rdr.ReadInt32();

                    g_FieldIndicesOffset = g_rdr.ReadInt32();
                    g_FieldIndicesCount = g_rdr.ReadInt32();

                    g_ListIndicesOffset = g_rdr.ReadInt32();
                    g_ListIndicesCount = g_rdr.ReadInt32();

                    ValidateHeader(bytes.Length);

                    g_structArr =
                        new GFF_Struct[g_StructCount];

                    if (RTFMode)
                    {
                        PrintMsg(
                            @"{\rtf1\ansi\ansicpg1252\deff0" +
                            @"{\fonttbl{\f0\fmodern Lucida Console;}}",
                            false);

                        PrintMsg(
                            @"{\colortbl ;" +
                            @"\red0\green0\blue255;" +
                            @"\red0\green120\blue0;" +
                            @"\red255\green0\blue0;" +
                            @"\red255\green0\blue255;}",
                            false);

                        PrintMsg(
                            @"\viewkind4\uc1\pard\f0\fs16",
                            false);
                    }

                    root_GFFStruct = ReadStructAt(0);

                    // Preserve disconnected structures as well.
                    for (int i = 0; i < g_StructCount; i++)
                    {
                        if (g_structArr.GetValue(i) == null)
                            ReadStructAt(i);
                    }

                    RebuildListRegistry();

                    if (RTFMode)
                        PrintMsg(@"\par}", false);
                }
            }
            finally
            {
                g_rdr = null;
                g_ms = null;
            }
        }

        /// <summary>Validates header.</summary>
        /// <param name="fileLength">The file length value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The GFF contains no root structure..</exception>
        private void ValidateHeader(long fileLength)
        {
            if (g_StructCount <= 0)
                throw new InvalidDataException(
                    "The GFF contains no root structure.");

            ValidateSection(
                g_StructOffset,
                (long)g_StructCount * sizeofGFF_Struct,
                fileLength);

            ValidateSection(
                g_FieldOffset,
                (long)g_FieldCount * sizeofGFF_Field,
                fileLength);

            ValidateSection(
                g_LabelOffset,
                (long)g_LabelCount * 16,
                fileLength);

            ValidateSection(
                g_FieldDataOffset,
                g_FieldDataCount,
                fileLength);

            ValidateSection(
                g_FieldIndicesOffset,
                g_FieldIndicesCount,
                fileLength);

            ValidateSection(
                g_ListIndicesOffset,
                g_ListIndicesCount,
                fileLength);
        }

        /// <summary>Validates section.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="fileLength">The file length value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF section boundaries..</exception>
        private static void ValidateSection(
            long offset,
            long length,
            long fileLength)
        {
            if (offset < 0 ||
                length < 0 ||
                offset > fileLength ||
                length > fileLength - offset)
            {
                throw new InvalidDataException(
                    "Invalid GFF section boundaries.");
            }
        }

        /// <summary>Reads exact bytes.</summary>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>bytes</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF data length..</exception>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        private byte[] ReadExactBytes(int count)
        {
            if (count < 0 ||
                count > g_ms.Length - g_ms.Position)
            {
                throw new InvalidDataException(
                    "Invalid GFF data length.");
            }

            byte[] bytes = g_rdr.ReadBytes(count);

            if (bytes.Length != count)
                throw new EndOfStreamException();

            return bytes;
        }

        #endregion

        #region Structure Reading System

        /// <summary>Performs the struct at operation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetStructureAt(index)</c>.</returns>
        private GFF_Struct StructAt(int index)
        {
            return GetStructureAt(index);
        }

        /// <summary>Gets structure at.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The requested GFF structure is empty..</exception>
        public GFF_Struct GetStructureAt(int index)
        {
            if (index < 0 || index >= StructureCount)
                throw new ArgumentOutOfRangeException("index");

            GFF_Struct result =
                (GFF_Struct)g_structArr.GetValue(index);

            if (result == null)
                throw new InvalidDataException(
                    "The requested GFF structure is empty.");

            return result;
        }

        /// <summary>Reads struct at.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>GFF_Struct</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF structure index.; Invalid GFF structure field count..</exception>
        private GFF_Struct ReadStructAt(int index)
        {
            if (index < 0 || index >= g_StructCount)
                throw new InvalidDataException(
                    "Invalid GFF structure index.");

            GFF_Struct existing =
                (GFF_Struct)g_structArr.GetValue(index);

            if (existing != null)
                return existing;

            g_ms.Seek(
                checked(g_StructOffset + index * 12),
                SeekOrigin.Begin);

            GFFStructEntry entry = new GFFStructEntry();

            entry.Type = (GFFField)g_rdr.ReadInt32();
            entry.DataOrDataOffset = g_rdr.ReadInt32();
            entry.FieldCount = g_rdr.ReadInt32();

            if (entry.FieldCount < 0 ||
                entry.FieldCount > g_FieldCount)
            {
                throw new InvalidDataException(
                    "Invalid GFF structure field count.");
            }

            GFF_Struct result = new GFF_Struct(
                entry.FieldCount,
                (int)entry.Type);

            result.DataOrDataOffset =
                entry.DataOrDataOffset;

            // Register before reading nested structures.
            // This prevents recursive references from
            // repeatedly loading the same structure.
            g_structArr.SetValue(result, index);

            ReadStructureFields(result, entry);

            return result;
        }

        /// <summary>Performs the gff read struct operation.</summary>
        /// <param name="structEntry">The struct entry value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: structEntry.</exception>
        public GFF_Struct GFFReadStruct(
            ref GFFStructEntry structEntry)
        {
            if (structEntry == null)
                throw new ArgumentNullException("structEntry");

            GFF_Struct result = new GFF_Struct(
                structEntry.FieldCount,
                (int)structEntry.Type);

            result.DataOrDataOffset =
                structEntry.DataOrDataOffset;

            ReadStructureFields(result, structEntry);

            return result;
        }

        /// <summary>Reads structure fields.</summary>
        /// <param name="result">The result value.</param>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF field index..</exception>
        private void ReadStructureFields(
            GFF_Struct result,
            GFFStructEntry entry)
        {
            PrintMsg(
                "Struct - Type: " + result.type +
                " Field count: " + result.fieldCount +
                Environment.NewLine,
                true);

            g_tabLevel++;

            try
            {
                for (int i = 0; i < result.fieldCount; i++)
                {
                    int index = entry.DataOrDataOffset;

                    if (result.fieldCount != 1)
                    {
                        long relativeOffset =
                            (long)index + i * 4L;

                        ValidateSection(
                            relativeOffset,
                            4,
                            g_FieldIndicesCount);

                        g_ms.Seek(
                            g_FieldIndicesOffset +
                            relativeOffset,
                            SeekOrigin.Begin);

                        index = g_rdr.ReadInt32();
                    }

                    if (index < 0 || index >= g_FieldCount)
                        throw new InvalidDataException(
                            "Invalid GFF field index.");

                    g_ms.Seek(
                        checked(g_FieldOffset + index * 12),
                        SeekOrigin.Begin);

                    GFFFieldEntry fieldEntry =
                        new GFFFieldEntry();

                    fieldEntry.Type =
                        (GFFField)g_rdr.ReadInt32();

                    fieldEntry.LabelIndex =
                        g_rdr.ReadInt32();

                    result.fields[i] =
                        (GFF_Field)GFFReadField(fieldEntry);
                }
            }
            finally
            {
                g_tabLevel--;
            }

            PrintMsg(
                "End of struct" + Environment.NewLine,
                true);
        }

        /// <summary>Sorts struct names.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public ArrayList SortStructNames()
        {
            ArrayList result = new ArrayList();

            foreach (GFF_Field field in RootStructure.fields)
                result.Add(field.label);

            result.Sort();

            return result;
        }

        #endregion

        #region Field Reading System

        /// <summary>Performs the gff read field operation.</summary>
        /// <param name="fieldEntry">The field entry value.</param>
        /// <returns>The value of <c>field</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: fieldEntry.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid GFF label index..</exception>
        public object GFFReadField(GFFFieldEntry fieldEntry)
        {
            if (fieldEntry == null)
                throw new ArgumentNullException("fieldEntry");

            if (fieldEntry.LabelIndex < 0 ||
                fieldEntry.LabelIndex >= g_LabelCount)
            {
                throw new InvalidDataException(
                    "Invalid GFF label index.");
            }

            GFF_Field field = new GFF_Field();

            long position = g_ms.Position;

            g_ms.Seek(
                checked(
                    g_LabelOffset +
                    fieldEntry.LabelIndex * 16),
                SeekOrigin.Begin);

            field.label = Encoding.ASCII.GetString(
                ReadExactBytes(16)).Split('\0')[0];

            field.labelIndex = fieldEntry.LabelIndex;
            field.Type = fieldEntry.Type;

            g_ms.Seek(position, SeekOrigin.Begin);

            int type = (int)fieldEntry.Type;

            switch (type)
            {
                case 6:
                case 7:
                case 9:
                case 10:
                case 11:
                case 12:
                case 13:
                case 16:
                case 17:

                    fieldEntry.DataOrDataOffset =
                        g_rdr.ReadInt32();

                    field.DataOffset =
                        Convert.ToInt32(
                            fieldEntry.DataOrDataOffset);

                    ValidateSection(
                        field.DataOffset,
                        1,
                        g_FieldDataCount);

                    g_ms.Seek(
                        checked(
                            g_FieldDataOffset +
                            field.DataOffset),
                        SeekOrigin.Begin);

                    break;

                case 14:
                case 15:

                    fieldEntry.DataOrDataOffset =
                        g_rdr.ReadInt32();

                    break;
            }

            switch (type)
            {
                case 0:
                    field.value = g_rdr.ReadByte();
                    break;

                case 1:
                    field.value = (char)g_rdr.ReadByte();
                    break;

                case 2:
                    field.value = g_rdr.ReadUInt16();
                    break;

                case 3:
                    field.value = g_rdr.ReadInt16();
                    break;

                case 4:
                    field.value = g_rdr.ReadUInt32();
                    break;

                case 5:
                    field.value = g_rdr.ReadInt32();
                    break;

                case 6:
                    field.value = g_rdr.ReadUInt64();
                    break;

                case 7:
                    field.value = g_rdr.ReadInt64();
                    break;

                case 8:
                    field.value = g_rdr.ReadSingle();
                    break;

                case 9:
                    field.value = g_rdr.ReadDouble();
                    break;

                case 10:
                    field.value = TextEncoding.GetString(
                        ReadExactBytes(g_rdr.ReadInt32()));
                    break;

                case 11:
                    field.value = TextEncoding.GetString(
                        ReadExactBytes(g_rdr.ReadByte()));
                    break;

                case 12:
                    field.value = ReadLocalizedString();
                    break;

                case 13:

                    GFFVoid data = new GFFVoid();

                    data.size = g_rdr.ReadInt32();
                    data.bytes = ReadExactBytes(data.size);

                    field.value = data;

                    break;

                case 14:

                    int structureIndex = Convert.ToInt32(
                        fieldEntry.DataOrDataOffset);

                    ReadStructAt(structureIndex);

                    field.value = structureIndex;

                    break;

                case 15:

                    field.value = ReadList(
                        Convert.ToInt32(
                            fieldEntry.DataOrDataOffset));

                    break;

                case 16:

                    field.value = new GFFType16(
                        g_rdr.ReadSingle(),
                        g_rdr.ReadSingle(),
                        g_rdr.ReadSingle(),
                        g_rdr.ReadSingle());

                    break;

                case 17:

                    field.value = new GFFType17(
                        g_rdr.ReadSingle(),
                        g_rdr.ReadSingle(),
                        g_rdr.ReadSingle());

                    break;

                default:

                    throw new InvalidDataException(
                        "Unknown GFF field type: " + type);
            }

            PrintMsg(
                "Label: " + field.label.PadRight(16) +
                " Type: " + getFieldTypeStr(type) +
                " ",
                true);

            PrintViewableFieldValue(field);

            return field;
        }

        /// <summary>Reads localized string.</summary>
        /// <returns>The value of <c>loc</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid localized string size.; Invalid localized string count.; Invalid localized substring length..</exception>
        private GFFExoLocString ReadLocalizedString()
        {
            GFFExoLocString loc = new GFFExoLocString();

            loc.size = g_rdr.ReadInt32();

            if (loc.size < 8 ||
                loc.size > g_ms.Length - g_ms.Position)
            {
                throw new InvalidDataException(
                    "Invalid localized string size.");
            }

            long end = g_ms.Position + loc.size;

            loc.StringRef = g_rdr.ReadInt32();
            loc.StringCount = g_rdr.ReadInt32();

            if (loc.StringCount < 0 ||
                loc.StringCount > (end - g_ms.Position) / 8)
            {
                throw new InvalidDataException(
                    "Invalid localized string count.");
            }

            loc.subStringArr =
                new object[loc.StringCount];

            for (int i = 0; i < loc.StringCount; i++)
            {
                GFFExoLocSubString sub =
                    new GFFExoLocSubString();

                sub.StringID = g_rdr.ReadInt32();
                sub.StringLength = g_rdr.ReadInt32();

                if (sub.StringLength < 0 ||
                    sub.StringLength > end - g_ms.Position)
                {
                    throw new InvalidDataException(
                        "Invalid localized substring length.");
                }

                sub.value = TalkTableEncoding.ForLanguage(sub.StringID < 0 ? -1 : sub.StringID / 2).GetString(
                    ReadExactBytes(sub.StringLength));

                loc.subStringArr[i] = sub;
            }

            return loc;
        }

        /// <summary>Reads list.</summary>
        /// <param name="relativeOffset">The relative offset value.</param>
        /// <returns>The value of <c>list</c>.</returns>
        private GFFList ReadList(int relativeOffset)
        {
            ValidateSection(
                relativeOffset,
                4,
                g_ListIndicesCount);

            g_ms.Seek(
                checked(g_ListIndicesOffset + relativeOffset),
                SeekOrigin.Begin);

            int count = g_rdr.ReadInt32();

            ValidateSection(
                (long)relativeOffset + 4,
                (long)count * 4,
                g_ListIndicesCount);

            GFFList list = new GFFList(count);

            for (int i = 0; i < count; i++)
                list.structIndices[i] = g_rdr.ReadInt32();

            RegisterList(list);

            foreach (object index in list.structIndices)
                ReadStructAt(Convert.ToInt32(index));

            return list;
        }

        /// <summary>Prints viewable field value.</summary>
        /// <param name="field">The field value.</param>
        private void PrintViewableFieldValue(GFF_Field field)
        {
            string text;

            switch (field.Type)
            {
                case GFFField.GFF_CExoLocString:

                    GFFExoLocString loc =
                        (GFFExoLocString)field.value;

                    if (loc.StringRef != -1)
                    {
                        text = dialogTlk == null
                            ? "StringRef: " + loc.StringRef
                            : dialogTlk.GetString(loc.StringRef);
                    }
                    else
                    {
                        text = GetFirstLocalizedSubstring(loc);
                    }

                    break;

                case GFFField.GFF_Void:

                    text = "(Data: Size = " +
                        ((GFFVoid)field.value).bytes.Length +
                        ")";

                    break;

                case GFFField.GFF_Struct:
                case GFFField.GFF_List:
                case GFFField.GFF_Type16:
                case GFFField.GFF_Type17:

                    text = "(Complex)";

                    break;

                default:

                    text = field.value == null
                        ? "(Nothing)"
                        : field.value.ToString();

                    break;
            }

            PrintMsg(
                "Value: " + text + Environment.NewLine,
                false);
        }

        #endregion

        #region Node Path System

        /// <summary>Performs the search path operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        private void SearchPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                NodeSearchPath = new string[0];
            }
            else
            {
                NodeSearchPath = path
                    .Replace("(", ".")
                    .Replace(")", "")
                    .Split('.');
            }

            NodeSearchLevel = 0;
        }

        /// <summary>Finds node.</summary>
        /// <param name="aNode">The a node value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public object findNode(GFF_Struct aNode)
        {
            if (aNode == null ||
                aNode.fields == null ||
                NodeSearchPath == null ||
                NodeSearchLevel >= NodeSearchPath.Length)
            {
                return null;
            }

            foreach (GFF_Field field in aNode.fields)
            {
                if (field == null ||
                    field.label !=
                    NodeSearchPath[NodeSearchLevel])
                {
                    continue;
                }

                if (NodeSearchLevel ==
                    NodeSearchPath.Length - 1)
                {
                    return field;
                }

                NodeSearchLevel++;

                if (field.Type == GFFField.GFF_Struct)
                {
                    return findNode(
                        StructAt(
                            Convert.ToInt32(field.value)));
                }

                if (field.Type == GFFField.GFF_List)
                {
                    GFFList list = (GFFList)field.value;

                    int index;

                    if (!int.TryParse(
                        NodeSearchPath[NodeSearchLevel],
                        out index))
                    {
                        return null;
                    }

                    if (index < 0 ||
                        index >= list.structIndices.Count)
                    {
                        return null;
                    }

                    if (NodeSearchLevel ==
                        NodeSearchPath.Length - 1)
                    {
                        return field;
                    }

                    return findNode(findListElement(list));
                }

                return null;
            }

            return null;
        }

        /// <summary>Finds list element.</summary>
        /// <param name="List">The list value.</param>
        /// <returns>The value of <c>GetListStructure(List, index)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: List.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: No list element index was specified..</exception>
        public GFF_Struct findListElement(GFFList List)
        {
            if (List == null)
                throw new ArgumentNullException("List");

            if (NodeSearchPath == null ||
                NodeSearchLevel >= NodeSearchPath.Length)
            {
                throw new InvalidOperationException(
                    "No list element index was specified.");
            }

            int index = Convert.ToInt32(
                NodeSearchPath[NodeSearchLevel++]);

            return GetListStructure(List, index);
        }

        /// <summary>Gets field.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>findNode(root_GFFStruct) as GFF_Field</c>.</returns>
        public GFF_Field GetField(string path)
        {
            SearchPath(path);

            return findNode(root_GFFStruct) as GFF_Field;
        }

        /// <summary>Attempts to get field.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="field">Receives field when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>field != null</c>.</returns>
        public bool TryGetField(
            string path,
            out GFF_Field field)
        {
            field = GetField(path);

            return field != null;
        }

        /// <summary>Gets node value.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>field == null ? null : field.value</c>.</returns>
        public object GetNodeValue(string Path)
        {
            GFF_Field field = GetField(Path);

            return field == null
                ? null
                : field.value;
        }

        /// <summary>Sets node value.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <param name="value">The value value.</param>
        public void SetNodeValue(string Path, object value)
        {
            GFF_Field field = GetField(Path);

            // Preserve legacy behaviour for missing fields.
            if (field == null)
                return;

            if (field.Type == GFFField.GFF_List &&
                NodeSearchLevel < NodeSearchPath.Length)
            {
                GFFList list = (GFFList)field.value;

                int index = Convert.ToInt32(
                    NodeSearchPath[NodeSearchLevel]);

                int structureIndex = Convert.ToInt32(value);

                GetStructureAt(structureIndex);

                list.structIndices[index] = structureIndex;
            }
            else
            {
                field.value = value;

                if (field.Type == GFFField.GFF_List)
                    RebuildListRegistry();
            }
        }

        /// <summary>Performs the verify node exists operation.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetField(Path) != null</c>.</returns>
        public bool VerifyNodeExists(string Path)
        {
            return GetField(Path) != null;
        }

        /// <summary>Gets node field type.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>field.Type</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: The GFF field does not exist..</exception>
        public GFFField GetNodeFieldType(string path)
        {
            GFF_Field field = GetField(path);

            if (field == null)
                throw new ArgumentException(
                    "The GFF field does not exist.",
                    "path");

            return field.Type;
        }

        #endregion

        #region Structure Management System

        /// <summary>Creates root struct.</summary>
        public void CreateRootStruct()
        {
            g_gff_ListArr.Clear();

            root_GFFStruct = new GFF_Struct(0, -1);

            g_structArr = new GFF_Struct[1];

            g_structArr.SetValue(root_GFFStruct, 0);

            g_stringbuilder.Length = 0;
        }

        /// <summary>Gets struct.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>GFF_Struct</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: The GFF structure does not exist..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The requested field is not a structure..</exception>
        public GFF_Struct GetStruct(string Path)
        {
            if (string.IsNullOrEmpty(Path))
                return root_GFFStruct;

            GFF_Field field = GetField(Path);

            if (field == null)
                throw new ArgumentException(
                    "The GFF structure does not exist.",
                    "Path");

            if (field.Type == GFFField.GFF_Struct)
                return StructAt(Convert.ToInt32(field.value));

            if (field.Type == GFFField.GFF_List)
                return findListElement((GFFList)field.value);

            throw new InvalidOperationException(
                "The requested field is not a structure.");
        }

        /// <summary>Gets struct field count.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetStruct(Path).fieldCount</c>.</returns>
        public int GetStructFieldCount(string Path)
        {
            return GetStruct(Path).fieldCount;
        }

        /// <summary>Gets struct field type.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetStruct(Path).type</c>.</returns>
        public int GetStructFieldType(string Path)
        {
            return GetStruct(Path).type;
        }

        /// <summary>Gets structure index.</summary>
        /// <param name="structure">The structure value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int GetStructureIndex(GFF_Struct structure)
        {
            if (structure == null)
                return -1;

            for (int i = 0; i < StructureCount; i++)
            {
                if (object.ReferenceEquals(
                    g_structArr.GetValue(i),
                    structure))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Gets structures.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public GFF_Struct[] GetStructures()
        {
            GFF_Struct[] result =
                new GFF_Struct[StructureCount];

            Array.Copy(
                g_structArr,
                result,
                result.Length);

            return result;
        }

        /// <summary>Adds structure.</summary>
        /// <param name="structure">The structure value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: structure.</exception>
        public int AddStructure(GFF_Struct structure)
        {
            if (structure == null)
                throw new ArgumentNullException("structure");

            int existing = GetStructureIndex(structure);

            if (existing >= 0)
                return existing;

            if (structure.fields == null)
                structure.fields = new GFF_Field[0];

            structure.fieldCount = structure.fields.Length;

            int index = StructureCount;

            GFF_Struct[] structures =
                new GFF_Struct[index + 1];

            Array.Copy(
                g_structArr,
                structures,
                index);

            structures[index] = structure;

            g_structArr = structures;

            RegisterStructureLists(structure);

            return index;
        }

        /// <summary>Creates structure.</summary>
        /// <param name="structureType">The structure type value.</param>
        /// <returns>The value of <c>structure</c>.</returns>
        public GFF_Struct CreateStructure(int structureType)
        {
            GFF_Struct structure =
                new GFF_Struct(0, structureType);

            AddStructure(structure);

            return structure;
        }

        /// <summary>Adds field to struct.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <param name="Label">The label value.</param>
        /// <param name="Type">The type value.</param>
        /// <param name="Value">The value value.</param>
        public void AddFieldToStruct(
            string Path,
            string Label,
            int Type,
            object Value)
        {
            AddFieldToStructure(
                GetStruct(Path),
                Label,
                (GFFField)Type,
                Value);
        }

        /// <summary>Adds field to structure.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: structure.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: type.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void AddFieldToStructure(
            GFF_Struct structure,
            string label,
            GFFField type,
            object value)
        {
            if (structure == null)
                throw new ArgumentNullException("structure");

            ValidateLabel(label);

            if (!Enum.IsDefined(typeof(GFFField), type))
                throw new ArgumentOutOfRangeException("type");

            if (FindStructureField(structure, label) != null)
                throw new InvalidOperationException(
                    "The field already exists: " + label);

            GFF_Field[] fields =
                structure.fields ?? new GFF_Field[0];

            Array.Resize(ref fields, fields.Length + 1);

            fields[fields.Length - 1] =
                new GFF_Field(type, label, value);

            structure.fields = fields;
            structure.fieldCount = fields.Length;

            if (type == GFFField.GFF_List)
                RegisterList((GFFList)value);
        }

        /// <summary>Finds structure field.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>GFF_Field</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public GFF_Field FindStructureField(
            GFF_Struct structure,
            string label)
        {
            if (structure == null ||
                structure.fields == null)
            {
                return null;
            }

            foreach (GFF_Field field in structure.fields)
            {
                if (field != null &&
                    string.Equals(
                        field.label,
                        label,
                        StringComparison.Ordinal))
                {
                    return field;
                }
            }

            return null;
        }

        /// <summary>Sets or add field.</summary>
        /// <param name="structurePath">The structure path value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        public void SetOrAddField(
            string structurePath,
            string label,
            GFFField type,
            object value)
        {
            SetOrAddStructureField(
                GetStruct(structurePath),
                label,
                type,
                value);
        }

        /// <summary>Sets or add structure field.</summary>
        /// <param name="structure">The structure value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void SetOrAddStructureField(
            GFF_Struct structure,
            string label,
            GFFField type,
            object value)
        {
            GFF_Field field =
                FindStructureField(structure, label);

            if (field == null)
            {
                AddFieldToStructure(
                    structure,
                    label,
                    type,
                    value);

                return;
            }

            if (field.Type != type)
                throw new InvalidOperationException(
                    "The existing field has a different type: " +
                    label);

            field.value = value;

            if (type == GFFField.GFF_List)
                RebuildListRegistry();
        }

        /// <summary>Removes field.</summary>
        /// <param name="structurePath">The structure path value.</param>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveField(
            string structurePath,
            string label)
        {
            GFF_Struct structure =
                GetStruct(structurePath);

            List<GFF_Field> fields =
                new List<GFF_Field>(structure.fields);

            int removed = fields.RemoveAll(
                delegate(GFF_Field field)
                {
                    return field.label == label;
                });

            if (removed == 0)
                return false;

            structure.fields = fields.ToArray();
            structure.fieldCount = fields.Count;

            RebuildListRegistry();

            return true;
        }

        /// <summary>Adds simple field.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="FieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
        public void AddSimpleField(
            string label,
            GFFField FieldType,
            object value)
        {
            AddFieldToStructure(
                root_GFFStruct,
                label,
                FieldType,
                value);
        }

        /// <summary>Validates label.</summary>
        /// <param name="label">The label value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A GFF label is required.; GFF labels cannot exceed 16 bytes.; GFF labels must contain ASCII characters..</exception>
        private static void ValidateLabel(string label)
        {
            if (string.IsNullOrEmpty(label))
                throw new ArgumentException(
                    "A GFF label is required.",
                    "label");

            if (label.Length > 16)
                throw new ArgumentException(
                    "GFF labels cannot exceed 16 bytes.",
                    "label");

            foreach (char character in label)
            {
                if (character == '\0' || character > 127)
                    throw new ArgumentException(
                        "GFF labels must contain ASCII characters.",
                        "label");
            }
        }

        #endregion

        #region List Management System

        /// <summary>Gets list node.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>GFFList</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The requested field is not a GFF list..</exception>
        public GFFList GetListNode(string Path)
        {
            GFF_Field field = GetField(Path);

            // Preserve compatibility with existing classes.
            if (field == null)
                return new GFFList(0);

            if (field.Type != GFFField.GFF_List)
                throw new InvalidOperationException(
                    "The requested field is not a GFF list.");

            return (GFFList)field.value;
        }

        /// <summary>Gets required list.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>(GFFList)field.value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: The requested GFF list does not exist..</exception>
        public GFFList GetRequiredList(string path)
        {
            GFF_Field field = GetField(path);

            if (field == null ||
                field.Type != GFFField.GFF_List ||
                !(field.value is GFFList))
            {
                throw new ArgumentException(
                    "The requested GFF list does not exist.",
                    "path");
            }

            return (GFFList)field.value;
        }

        /// <summary>Gets or create list.</summary>
        /// <param name="structurePath">The structure path value.</param>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>GFFList</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The field is not a GFF list..</exception>
        public GFFList GetOrCreateList(
            string structurePath,
            string label)
        {
            GFF_Struct structure =
                GetStruct(structurePath);

            GFF_Field field =
                FindStructureField(structure, label);

            if (field != null)
            {
                if (field.Type != GFFField.GFF_List)
                    throw new InvalidOperationException(
                        "The field is not a GFF list.");

                return (GFFList)field.value;
            }

            GFFList list = new GFFList(0);

            AddFieldToStructure(
                structure,
                label,
                GFFField.GFF_List,
                list);

            return list;
        }

        /// <summary>Creates list.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="Label">The label value.</param>
        public void CreateList(string path, string Label)
        {
            GetOrCreateList(path, Label);
        }

        /// <summary>Registers list.</summary>
        /// <param name="list">The list value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: list.</exception>
        public void RegisterList(GFFList list)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            if (list.structIndices == null)
                list.structIndices = new ArrayList();

            list.size = list.structIndices.Count;

            if (!g_gff_ListArr.Contains(list))
                g_gff_ListArr.Add(list);
        }

        /// <summary>Registers structure lists.</summary>
        /// <param name="structure">The structure value.</param>
        private void RegisterStructureLists(
            GFF_Struct structure)
        {
            if (structure == null ||
                structure.fields == null)
            {
                return;
            }

            foreach (GFF_Field field in structure.fields)
            {
                if (field != null &&
                    field.Type == GFFField.GFF_List)
                {
                    RegisterList((GFFList)field.value);
                }
            }
        }

        /// <summary>Rebuilds list registry.</summary>
        public void RebuildListRegistry()
        {
            g_gff_ListArr.Clear();

            foreach (GFF_Struct structure in g_structArr)
                RegisterStructureLists(structure);
        }

        /// <summary>Gets list item count.</summary>
        /// <param name="Path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetListNode(Path).structIndices.Count</c>.</returns>
        public int GetListItemCount(string Path)
        {
            return GetListNode(Path).structIndices.Count;
        }

        /// <summary>Gets list structure index.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetListStructureIndex( GetRequiredList(path), index)</c>.</returns>
        public int GetListStructureIndex(
            string path,
            int index)
        {
            return GetListStructureIndex(
                GetRequiredList(path),
                index);
        }

        /// <summary>Gets list structure index.</summary>
        /// <param name="list">The list value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>Convert.ToInt32( list.structIndices[index])</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: list.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public int GetListStructureIndex(
            GFFList list,
            int index)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            if (index < 0 ||
                index >= list.structIndices.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return Convert.ToInt32(
                list.structIndices[index]);
        }

        /// <summary>Gets list structure.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetListStructure( GetRequiredList(path), index)</c>.</returns>
        public GFF_Struct GetListStructure(
            string path,
            int index)
        {
            return GetListStructure(
                GetRequiredList(path),
                index);
        }

        /// <summary>Gets list structure.</summary>
        /// <param name="list">The list value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetStructureAt( GetListStructureIndex(list, index))</c>.</returns>
        public GFF_Struct GetListStructure(
            GFFList list,
            int index)
        {
            return GetStructureAt(
                GetListStructureIndex(list, index));
        }

        /// <summary>Adds list element.</summary>
        /// <param name="PathToList">The path to list value.</param>
        /// <param name="structure">The structure value.</param>
        public void AddListElement(
            string PathToList,
            GFF_Struct structure)
        {
            AddListElement(
                GetRequiredList(PathToList),
                structure);
        }

        /// <summary>Adds list element.</summary>
        /// <param name="list">The list value.</param>
        /// <param name="structure">The structure value.</param>
        /// <returns>The value of <c>list.structIndices.Count - 1</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: list.</exception>
        public int AddListElement(
            GFFList list,
            GFF_Struct structure)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            int structureIndex = AddStructure(structure);

            list.structIndices.Add(structureIndex);

            RegisterList(list);

            return list.structIndices.Count - 1;
        }

        /// <summary>Adds list reference.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="structureIndex">The structure index value.</param>
        /// <returns>The value of <c>AddListReference( GetRequiredList(path), structureIndex)</c>.</returns>
        public int AddListReference(
            string path,
            int structureIndex)
        {
            return AddListReference(
                GetRequiredList(path),
                structureIndex);
        }

        /// <summary>Adds list reference.</summary>
        /// <param name="list">The list value.</param>
        /// <param name="structureIndex">The structure index value.</param>
        /// <returns>The value of <c>list.structIndices.Count - 1</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: list.</exception>
        public int AddListReference(
            GFFList list,
            int structureIndex)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            GetStructureAt(structureIndex);

            list.structIndices.Add(structureIndex);

            RegisterList(list);

            return list.structIndices.Count - 1;
        }

        /// <summary>Inserts list element.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <param name="structure">The structure value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void InsertListElement(
            string path,
            int index,
            GFF_Struct structure)
        {
            GFFList list = GetRequiredList(path);

            if (index < 0 ||
                index > list.structIndices.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            int structureIndex = AddStructure(structure);

            list.structIndices.Insert(index, structureIndex);

            RegisterList(list);
        }

        /// <summary>Moves list element.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="oldIndex">The old index value.</param>
        /// <param name="newIndex">The new index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: oldIndex; newIndex.</exception>
        public void MoveListElement(
            string path,
            int oldIndex,
            int newIndex)
        {
            GFFList list = GetRequiredList(path);

            if (oldIndex < 0 ||
                oldIndex >= list.structIndices.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "oldIndex");
            }

            if (newIndex < 0 ||
                newIndex >= list.structIndices.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "newIndex");
            }

            object value = list.structIndices[oldIndex];

            list.structIndices.RemoveAt(oldIndex);
            list.structIndices.Insert(newIndex, value);

            list.size = list.structIndices.Count;
        }

        /// <summary>Deletes list element.</summary>
        /// <param name="PathToList">The path to list value.</param>
        /// <param name="index">The index value.</param>
        public void DeleteListElement(
            string PathToList,
            int index)
        {
            GFFList list = GetRequiredList(PathToList);

            list.structIndices.RemoveAt(index);
            list.size = list.structIndices.Count;

            // Do not delete the underlying structure here.
            // Other fields or lists may still reference it.
        }

        /// <summary>Clears list elements.</summary>
        /// <param name="PathToList">The path to list value.</param>
        public void ClearListElements(string PathToList)
        {
            ClearListElements(
                GetRequiredList(PathToList));
        }

        /// <summary>Clears list elements.</summary>
        /// <param name="List">The list value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: List.</exception>
        public void ClearListElements(GFFList List)
        {
            if (List == null)
                throw new ArgumentNullException("List");

            List.structIndices.Clear();
            List.size = 0;
        }

        #endregion

        #region Structure Reference Management

        /// <summary>Performs the fix gff list refs operation.</summary>
        /// <param name="removedStructIndex">The removed struct index value. The default is -1.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: removedStructIndex.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The specified structure has not been removed..</exception>
        public void FixGffListRefs(
            int removedStructIndex = -1)
        {
            if (removedStructIndex >= StructureCount)
                throw new ArgumentOutOfRangeException(
                    "removedStructIndex");

            if (removedStructIndex >= 0 &&
                g_structArr.GetValue(removedStructIndex) != null)
            {
                throw new InvalidOperationException(
                    "The specified structure has not been removed.");
            }

            CompactStructures(false);
        }

        /// <summary>Removes unreferenced structures.</summary>
        /// <returns>The value of <c>CompactStructures(true)</c>.</returns>
        public int RemoveUnreferencedStructures()
        {
            return CompactStructures(true);
        }

        /// <summary>Performs the compact structures operation.</summary>
        /// <param name="removeUnreferenced">The remove unreferenced value.</param>
        /// <returns>The value of <c>originalCount - structures.Count</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The root structure cannot be removed..</exception>
        private int CompactStructures(
            bool removeUnreferenced)
        {
            int originalCount = StructureCount;

            HashSet<int> retained = new HashSet<int>();

            if (removeUnreferenced)
            {
                CollectReferencedStructures(0, retained);
            }
            else
            {
                for (int i = 0; i < originalCount; i++)
                {
                    if (g_structArr.GetValue(i) != null)
                        retained.Add(i);
                }
            }

            if (!retained.Contains(0))
                throw new InvalidDataException(
                    "The root structure cannot be removed.");

            Dictionary<int, int> indexMap =
                new Dictionary<int, int>();

            List<GFF_Struct> structures =
                new List<GFF_Struct>();

            for (int i = 0; i < originalCount; i++)
            {
                if (!retained.Contains(i))
                    continue;

                indexMap.Add(i, structures.Count);

                structures.Add(GetStructureAt(i));
            }

            // Validate every reference before modifying any.
            foreach (GFF_Struct structure in structures)
            {
                foreach (GFF_Field field in structure.fields)
                {
                    if (field.Type == GFFField.GFF_Struct)
                    {
                        RequireMappedIndex(
                            indexMap,
                            Convert.ToInt32(field.value));
                    }
                    else if (field.Type == GFFField.GFF_List)
                    {
                        GFFList list = (GFFList)field.value;

                        foreach (object index in list.structIndices)
                        {
                            RequireMappedIndex(
                                indexMap,
                                Convert.ToInt32(index));
                        }
                    }
                }
            }

            HashSet<GFFList> processedLists =
                new HashSet<GFFList>();

            HashSet<GFF_Field> processedFields =
                new HashSet<GFF_Field>();

            foreach (GFF_Struct structure in structures)
            {
                foreach (GFF_Field field in structure.fields)
                {
                    if (!processedFields.Add(field))
                        continue;

                    if (field.Type == GFFField.GFF_Struct)
                    {
                        field.value = indexMap[
                            Convert.ToInt32(field.value)];
                    }
                    else if (field.Type == GFFField.GFF_List)
                    {
                        GFFList list = (GFFList)field.value;

                        if (!processedLists.Add(list))
                            continue;

                        for (int i = 0;
                            i < list.structIndices.Count;
                            i++)
                        {
                            list.structIndices[i] = indexMap[
                                Convert.ToInt32(
                                    list.structIndices[i])];
                        }

                        list.size = list.structIndices.Count;
                    }
                }
            }

            g_structArr = structures.ToArray();

            root_GFFStruct = structures[0];

            RebuildListRegistry();

            return originalCount - structures.Count;
        }

        /// <summary>Performs the require mapped index operation.</summary>
        /// <param name="indexMap">The index map value.</param>
        /// <param name="index">The index value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: A GFF reference targets a missing structure..</exception>
        private static void RequireMappedIndex(
            Dictionary<int, int> indexMap,
            int index)
        {
            if (!indexMap.ContainsKey(index))
                throw new InvalidDataException(
                    "A GFF reference targets a missing structure.");
        }

        /// <summary>Performs the collect referenced structures operation.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="visited">The visited value.</param>
        private void CollectReferencedStructures(
            int index,
            HashSet<int> visited)
        {
            if (!visited.Add(index))
                return;

            GFF_Struct structure = GetStructureAt(index);

            foreach (GFF_Field field in structure.fields)
            {
                if (field.Type == GFFField.GFF_Struct)
                {
                    CollectReferencedStructures(
                        Convert.ToInt32(field.value),
                        visited);
                }
                else if (field.Type == GFFField.GFF_List)
                {
                    GFFList list = (GFFList)field.value;

                    foreach (object child in list.structIndices)
                    {
                        CollectReferencedStructures(
                            Convert.ToInt32(child),
                            visited);
                    }
                }
            }
        }

        #endregion

        #region Localized String System

        /// <summary>Gets first localized substring.</summary>
        /// <param name="loc">The loc value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string GetFirstLocalizedSubstring(
            GFFExoLocString loc)
        {
            if (loc == null ||
                loc.subStringArr == null ||
                loc.subStringArr.Length == 0)
            {
                return null;
            }

            GFFExoLocSubString sub =
                loc.subStringArr[0] as GFFExoLocSubString;

            return sub == null ? null : sub.value;
        }

        /// <summary>Gets localized string.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>GetNodeValue(path) as GFFExoLocString</c>.</returns>
        public GFFExoLocString GetLocalizedString(
            string path)
        {
            return GetNodeValue(path) as GFFExoLocString;
        }

        /// <summary>Gets c exo loc string node value.</summary>
        /// <param name="NodePath">The node path value.</param>
        /// <returns>The value of <c>GetCExoLocStringNodeValue( NodePath, dialogTlk)</c>.</returns>
        public string GetCExoLocStringNodeValue(
            string NodePath)
        {
            return GetCExoLocStringNodeValue(
                NodePath,
                dialogTlk);
        }

        /// <summary>Gets c exo loc string node value.</summary>
        /// <param name="NodePath">The node path value.</param>
        /// <param name="talkTable">The talk table value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: A talk table is required..</exception>
        public string GetCExoLocStringNodeValue(
            string NodePath,
            clsDialogTlk talkTable)
        {
            GFFExoLocString loc =
                GetLocalizedString(NodePath);

            if (loc == null)
                return null;

            if (loc.StringRef != -1)
            {
                if (talkTable == null)
                    throw new InvalidOperationException(
                        "A talk table is required.");

                return talkTable.GetString(loc.StringRef);
            }

            return GetFirstLocalizedSubstring(loc);
        }

        /// <summary>Gets localized substring.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="languageID">The language id value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetLocalizedSubstring(
            string path,
            int languageID)
        {
            GFFExoLocString loc =
                GetLocalizedString(path);

            if (loc == null || loc.subStringArr == null)
                return null;

            foreach (GFFExoLocSubString sub in loc.subStringArr)
            {
                if (sub != null &&
                    sub.StringID == languageID)
                {
                    return sub.value;
                }
            }

            return null;
        }

        /// <summary>Gets c exo loc string language.</summary>
        /// <param name="NodePath">The node path value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public object GetCExoLocStringLanguage(
            string NodePath)
        {
            GFFExoLocString loc =
                GetLocalizedString(NodePath);

            if (loc == null)
                return null;

            if (loc.StringRef != -1)
                return -1;

            if (loc.subStringArr == null ||
                loc.subStringArr.Length == 0)
            {
                return null;
            }

            return ((GFFExoLocSubString)
                loc.subStringArr[0]).StringID;
        }

        /// <summary>Creates english c exo loc sub string entry.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="Value">The value value.</param>
        public void CreateEnglishCExoLocSubStringEntry(
            string path,
            string Value)
        {
            CreateCExoLocSubStringEntry(path, Value, 0);
        }

        /// <summary>Sets english c exo loc sub string entry.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="Value">The value value.</param>
        public void SetEnglishCExoLocSubStringEntry(
            string path,
            string Value)
        {
            SetCExoLocSubStringEntry(path, Value, 0);
        }

        /// <summary>Creates c exo loc sub string entry.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="Value">The value value.</param>
        /// <param name="LanguageID">The language id value. The default is 0.</param>
        public void CreateCExoLocSubStringEntry(
            string path,
            string Value,
            int LanguageID = 0)
        {
            GFFExoLocString loc =
                RequireLocalizedString(path);

            loc.StringRef = -1;
            loc.subStringArr = new object[0];

            SetLocalizedSubstring(
                loc,
                Value,
                LanguageID);
        }

        /// <summary>Sets c exo loc sub string entry.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="Value">The value value.</param>
        /// <param name="LanguageID">The language id value. The default is 0.</param>
        public void SetCExoLocSubStringEntry(
            string path,
            string Value,
            int LanguageID = 0)
        {
            GFFExoLocString loc =
                RequireLocalizedString(path);

            loc.StringRef = -1;

            SetLocalizedSubstring(
                loc,
                Value,
                LanguageID);
        }

        /// <summary>Sets c exo loc string node value.</summary>
        /// <param name="NodePath">The node path value.</param>
        /// <param name="text">The text value.</param>
        /// <param name="LanguageID">The language id value. The default is 0.</param>
        public void SetCExoLocStringNodeValue(
            string NodePath,
            string text,
            int LanguageID = 0)
        {
            SetCExoLocSubStringEntry(
                NodePath,
                text,
                LanguageID);
        }

        /// <summary>Sets localized string reference.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="stringRef">The string ref value.</param>
        public void SetLocalizedStringReference(
            string path,
            int stringRef)
        {
            GFFExoLocString loc =
                RequireLocalizedString(path);

            loc.StringRef = stringRef;
        }

        /// <summary>Sets localized substring.</summary>
        /// <param name="loc">The loc value.</param>
        /// <param name="text">The text value.</param>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: loc; text.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        public void SetLocalizedSubstring(
            GFFExoLocString loc,
            string text,
            int languageID)
        {
            if (loc == null)
                throw new ArgumentNullException("loc");

            if (text == null)
                throw new ArgumentNullException("text");

            if (languageID < 0)
                throw new ArgumentOutOfRangeException(
                    "languageID");

            List<object> substrings =
                new List<object>(
                    loc.subStringArr ?? new object[0]);

            GFFExoLocSubString target = null;

            foreach (GFFExoLocSubString sub in substrings)
            {
                if (sub != null &&
                    sub.StringID == languageID)
                {
                    target = sub;
                    break;
                }
            }

            if (target == null)
            {
                target = new GFFExoLocSubString();

                target.StringID = languageID;

                substrings.Add(target);
            }

            target.value = text;

            target.StringLength =
                TextEncoding.GetByteCount(text);

            loc.subStringArr = substrings.ToArray();

            UpdateLocalizedStringSize(loc);
        }

        /// <summary>Performs the require localized string operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>loc</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Localized string field not found..</exception>
        private GFFExoLocString RequireLocalizedString(
            string path)
        {
            GFFExoLocString loc =
                GetLocalizedString(path);

            if (loc == null)
                throw new ArgumentException(
                    "Localized string field not found.",
                    "path");

            return loc;
        }

        /// <summary>Updates localized string size.</summary>
        /// <param name="loc">The loc value.</param>
        private static void UpdateLocalizedStringSize(
            GFFExoLocString loc)
        {
            loc.StringCount = loc.subStringArr == null
                ? 0
                : loc.subStringArr.Length;

            int size = 8;

            if (loc.subStringArr != null)
            {
                foreach (GFFExoLocSubString sub in loc.subStringArr)
                {
                    sub.StringLength =
                        TalkTableEncoding.ForLanguage(sub.StringID < 0 ? -1 : sub.StringID / 2).GetByteCount(
                            sub.value ?? string.Empty);

                    size = checked(
                        size + 8 + sub.StringLength);
                }
            }

            loc.size = size;
        }

        #endregion

        #region Legacy Metadata System

        /// <summary>Adds kt info to gff.</summary>
        public void AddKTInfoToGFF()
        {
            SetOrAdd(
                "KTInfoVersion",
                GFFField.GFF_CExoString,
                typeof(clsGFF).Assembly
                    .GetName().Version.ToString());

            SetOrAdd(
                "KTInfoDate",
                GFFField.GFF_CExoString,
                DateTime.Now.ToLongDateString() +
                " " +
                DateTime.Now.ToLongTimeString());

            SetOrAdd(
                "KTGameVerIndex",
                GFFField.GFF_int,
                KotorVersionIndex);
        }

        /// <summary>Sets or add.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="type">The type value.</param>
        /// <param name="value">The value value.</param>
        private void SetOrAdd(
            string label,
            GFFField type,
            object value)
        {
            SetOrAddStructureField(
                root_GFFStruct,
                label,
                type,
                value);
        }

        /// <summary>Adds ktces field to root gff struct.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="value">The value value.</param>
        public void AddKTCESFieldToRootGFFStruct(
            string label,
            string value)
        {
            AddSimpleField(
                label,
                GFFField.GFF_CExoString,
                value);
        }

        /// <summary>Adds kt integer field to root gff struct.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="value">The value value.</param>
        public void AddKTIntegerFieldToRootGFFStruct(
            string label,
            int value)
        {
            AddSimpleField(
                label,
                GFFField.GFF_int,
                value);
        }

        /// <summary>Adds kt node.</summary>
        public void AddKTNode()
        {
            SetOrAdd(
                "KTInfoMaj",
                GFFField.GFF_CResRef,
                typeof(clsGFF).Assembly
                    .GetName().Version.ToString());
        }

        #endregion

        #region Serialization System

        /// <summary>Writes file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="filetype">The filetype value.</param>
        public void WriteFile(
            string path,
            string filetype)
        {
            WriteFile(path, filetype, true);
        }

        /// <summary>Writes file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="filetype">The filetype value.</param>
        /// <param name="includeLegacyMetadata">The include legacy metadata value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output path is required..</exception>
        public void WriteFile(
            string path,
            string filetype,
            bool includeLegacyMetadata)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException(
                    "An output path is required.",
                    "path");

            byte[] bytes = ToByteArray(
                filetype,
                includeLegacyMetadata);

            File.WriteAllBytes(path, bytes);
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <param name="filetype">The filetype value.</param>
        /// <returns>The value of <c>ToByteArray(filetype, false)</c>.</returns>
        public byte[] ToByteArray(string filetype)
        {
            return ToByteArray(filetype, false);
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <param name="filetype">The filetype value.</param>
        /// <param name="includeLegacyMetadata">The include legacy metadata value.</param>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        public byte[] ToByteArray(
            string filetype,
            bool includeLegacyMetadata)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                Write(
                    stream,
                    filetype,
                    includeLegacyMetadata);

                return stream.ToArray();
            }
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="output">The output used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="filetype">The filetype value.</param>
        /// <param name="includeLegacyMetadata">The include legacy metadata value. The default is false.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: output.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The output stream must be writable..</exception>
        public void Write(
            Stream output,
            string filetype,
            bool includeLegacyMetadata = false)
        {
            if (output == null)
                throw new ArgumentNullException("output");

            if (!output.CanWrite)
                throw new ArgumentException(
                    "The output stream must be writable.",
                    "output");

            byte[] header = BuildFileHeader(filetype);

            if (includeLegacyMetadata)
                AddKTInfoToGFF();

            ValidateStructures();

            RebuildListRegistry();

            using (MemoryStream structs = new MemoryStream())
            using (MemoryStream fields = new MemoryStream())
            using (MemoryStream labels = new MemoryStream())
            using (MemoryStream data = new MemoryStream())
            using (MemoryStream indices = new MemoryStream())
            using (MemoryStream lists = new MemoryStream())
            using (BinaryWriter sw = new BinaryWriter(structs))
            using (BinaryWriter fw = new BinaryWriter(fields))
            using (BinaryWriter lw = new BinaryWriter(labels))
            using (BinaryWriter dw = new BinaryWriter(data))
            using (BinaryWriter iw = new BinaryWriter(indices))
            using (BinaryWriter liw = new BinaryWriter(lists))
            {
                Dictionary<string, int> labelMap =
                    new Dictionary<string, int>(
                        StringComparer.Ordinal);

                int fieldIndex = 0;

                foreach (GFF_Struct item in g_structArr)
                {
                    item.DataOrDataOffset =
                        item.fieldCount == 1
                            ? fieldIndex
                            : checked((int)indices.Position);

                    sw.Write(item.type);
                    sw.Write(item.DataOrDataOffset);
                    sw.Write(item.fieldCount);

                    foreach (GFF_Field field in item.fields)
                    {
                        int labelIndex;

                        if (!labelMap.TryGetValue(
                            field.label,
                            out labelIndex))
                        {
                            ValidateLabel(field.label);

                            byte[] name =
                                Encoding.ASCII.GetBytes(
                                    field.label);

                            labelIndex = labelMap.Count;

                            labelMap.Add(
                                field.label,
                                labelIndex);

                            lw.Write(name);

                            lw.Write(
                                new byte[16 - name.Length]);
                        }

                        field.labelIndex = labelIndex;

                        if (item.fieldCount > 1)
                            iw.Write(fieldIndex);

                        fw.Write((int)field.Type);
                        fw.Write(field.labelIndex);

                        switch (field.Type)
                        {
                            case GFFField.GFF_byte:

                                fw.Write(
                                    (uint)Convert.ToByte(
                                        field.value));

                                break;

                            case GFFField.GFF_char:

                                fw.Write(
                                    (uint)Convert.ToByte(
                                        Convert.ToChar(
                                            field.value)));

                                break;

                            case GFFField.GFF_word:

                                fw.Write(
                                    (uint)Convert.ToUInt16(
                                        field.value));

                                break;

                            case GFFField.GFF_short:

                                fw.Write(
                                    (int)Convert.ToInt16(
                                        field.value));

                                break;

                            case GFFField.GFF_dword:

                                fw.Write(
                                    Convert.ToUInt32(
                                        field.value));

                                break;

                            case GFFField.GFF_int:

                                fw.Write(
                                    Convert.ToInt32(
                                        field.value));

                                break;

                            case GFFField.GFF_float:

                                fw.Write(
                                    Convert.ToSingle(
                                        field.value));

                                break;

                            case GFFField.GFF_Struct:

                                fw.Write(
                                    Convert.ToInt32(
                                        field.value));

                                break;

                            case GFFField.GFF_List:

                                field.DataOffset =
                                    checked((int)lists.Position);

                                fw.Write(field.DataOffset);

                                GFFList list =
                                    (GFFList)field.value;

                                list.size =
                                    list.structIndices.Count;

                                liw.Write(list.size);

                                foreach (object index
                                    in list.structIndices)
                                {
                                    liw.Write(
                                        Convert.ToInt32(index));
                                }

                                break;

                            default:

                                field.DataOffset =
                                    checked((int)data.Position);

                                fw.Write(field.DataOffset);

                                WriteFieldData(dw, field);

                                break;
                        }

                        fieldIndex++;
                    }
                }

                // Use a temporary header stream so the
                // caller's output stream remains open.
                using (MemoryStream headerStream =
                    new MemoryStream())
                using (BinaryWriter writer =
                    new BinaryWriter(headerStream))
                {
                    writer.Write(header);

                    int offset = 56;

                    writer.Write(offset);
                    writer.Write(StructureCount);

                    offset = checked(
                        offset + (int)structs.Length);

                    writer.Write(offset);
                    writer.Write(fieldIndex);

                    offset = checked(
                        offset + (int)fields.Length);

                    writer.Write(offset);
                    writer.Write(labelMap.Count);

                    offset = checked(
                        offset + (int)labels.Length);

                    writer.Write(offset);
                    writer.Write(
                        checked((int)data.Length));

                    offset = checked(
                        offset + (int)data.Length);

                    writer.Write(offset);
                    writer.Write(
                        checked((int)indices.Length));

                    offset = checked(
                        offset + (int)indices.Length);

                    writer.Write(offset);
                    writer.Write(
                        checked((int)lists.Length));

                    writer.Flush();

                    WriteSection(output, headerStream);
                }

                WriteSection(output, structs);
                WriteSection(output, fields);
                WriteSection(output, labels);
                WriteSection(output, data);
                WriteSection(output, indices);
                WriteSection(output, lists);
            }
        }

        /// <summary>Writes section.</summary>
        /// <param name="output">The output used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="section">The section value.</param>
        private static void WriteSection(
            Stream output,
            MemoryStream section)
        {
            section.Position = 0;
            section.CopyTo(output);
        }

        /// <summary>Builds file header.</summary>
        /// <param name="filetype">The filetype value.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetBytes( type.PadRight(4, &apos; &apos;) + &quot;V3.2&quot;)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A resource type is required.; filetype; Invalid GFF resource type..</exception>
        private static byte[] BuildFileHeader(
            string filetype)
        {
            if (string.IsNullOrEmpty(filetype))
                throw new ArgumentException(
                    "A resource type is required.",
                    "filetype");

            string type =
                filetype.Trim().ToUpperInvariant();

            if (type.Length < 1 || type.Length > 4)
                throw new ArgumentException(
                    "A GFF resource type must contain " +
                    "between one and four characters.",
                    "filetype");

            foreach (char character in type)
            {
                if (character < 32 || character > 126)
                    throw new ArgumentException(
                        "Invalid GFF resource type.",
                        "filetype");
            }

            return Encoding.ASCII.GetBytes(
                type.PadRight(4, ' ') + "V3.2");
        }

        /// <summary>Writes field data.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="field">The field value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Resource reference exceeds 255 bytes..</exception>
        private void WriteFieldData(
            BinaryWriter writer,
            GFF_Field field)
        {
            switch (field.Type)
            {
                case GFFField.GFF_dword64:

                    writer.Write(
                        Convert.ToUInt64(field.value));

                    break;

                case GFFField.GFF_int64:

                    writer.Write(
                        Convert.ToInt64(field.value));

                    break;

                case GFFField.GFF_double:

                    writer.Write(
                        Convert.ToDouble(field.value));

                    break;

                case GFFField.GFF_CExoString:

                    byte[] text = TextEncoding.GetBytes(
                        Convert.ToString(field.value));

                    writer.Write(text.Length);
                    writer.Write(text);

                    break;

                case GFFField.GFF_CResRef:

                    byte[] resref = TextEncoding.GetBytes(
                        Convert.ToString(field.value));

                    if (resref.Length > byte.MaxValue)
                        throw new InvalidDataException(
                            "Resource reference exceeds 255 bytes.");

                    writer.Write((byte)resref.Length);
                    writer.Write(resref);

                    break;

                case GFFField.GFF_CExoLocString:

                    GFFExoLocString loc =
                        (GFFExoLocString)field.value;

                    UpdateLocalizedStringSize(loc);

                    writer.Write(loc.size);
                    writer.Write(loc.StringRef);
                    writer.Write(loc.StringCount);

                    if (loc.subStringArr != null)
                    {
                        foreach (GFFExoLocSubString sub
                            in loc.subStringArr)
                        {
                            byte[] encoded =
                                TalkTableEncoding.ForLanguage(sub.StringID < 0 ? -1 : sub.StringID / 2).GetBytes(
                                    sub.value ?? string.Empty);

                            writer.Write(sub.StringID);
                            writer.Write(encoded.Length);
                            writer.Write(encoded);
                        }
                    }

                    break;

                case GFFField.GFF_Void:

                    GFFVoid blob =
                        (GFFVoid)field.value;

                    byte[] bytes =
                        blob.bytes ?? new byte[0];

                    blob.size = bytes.Length;

                    writer.Write(blob.size);
                    writer.Write(bytes);

                    break;

                case GFFField.GFF_Type16:

                    GFFType16 v4 =
                        (GFFType16)field.value;

                    writer.Write(v4.f1);
                    writer.Write(v4.f2);
                    writer.Write(v4.f3);
                    writer.Write(v4.f4);

                    break;

                case GFFField.GFF_Type17:

                    GFFType17 v3 =
                        (GFFType17)field.value;

                    writer.Write(v3.f1);
                    writer.Write(v3.f2);
                    writer.Write(v3.f3);

                    break;

                default:

                    throw new InvalidDataException(
                        "Unknown field type: " +
                        (int)field.Type);
            }
        }

        /// <summary>Clones the current object.</summary>
        /// <param name="filetype">The filetype value.</param>
        /// <returns>The value of <c>clone</c>.</returns>
        public clsGFF Clone(string filetype)
        {
            clsGFF clone = new clsGFF(
                ToByteArray(filetype, false),
                KotorVersionIndex,
                RTFMode);

            clone.DialogTlk = DialogTlk;

            return clone;
        }

        #endregion

        #region Validation System

        /// <summary>Validates structures.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: The GFF contains no root structure.; The root structure reference is invalid.; A GFF structure has no field array..</exception>
        public void ValidateStructures()
        {
            if (StructureCount == 0)
                throw new InvalidDataException(
                    "The GFF contains no root structure.");

            if (!object.ReferenceEquals(
                root_GFFStruct,
                g_structArr.GetValue(0)))
            {
                throw new InvalidDataException(
                    "The root structure reference is invalid.");
            }

            for (int i = 0; i < StructureCount; i++)
            {
                GFF_Struct structure = GetStructureAt(i);

                if (structure.fields == null)
                    throw new InvalidDataException(
                        "A GFF structure has no field array.");

                if (structure.fieldCount !=
                    structure.fields.Length)
                {
                    throw new InvalidDataException(
                        "A GFF structure has an invalid field count.");
                }

                foreach (GFF_Field field in structure.fields)
                {
                    if (field == null)
                        throw new InvalidDataException(
                            "A GFF structure contains an empty field.");

                    ValidateLabel(field.label);

                    if (!Enum.IsDefined(
                        typeof(GFFField),
                        field.Type))
                    {
                        throw new InvalidDataException(
                            "Unsupported GFF field type.");
                    }

                    if (field.Type == GFFField.GFF_Struct)
                    {
                        int target = Convert.ToInt32(field.value);
                        if (target < 0 || target >= StructureCount)
                            throw new InvalidDataException("Structure " + i + ", field '" + field.label + "' references structure " + target + "; valid structure indices are 0 through " + (StructureCount - 1) + ".");
                        GetStructureAt(target);
                    }
                    else if (field.Type == GFFField.GFF_List)
                    {
                        GFFList list =
                            field.value as GFFList;

                        if (list == null ||
                            list.structIndices == null)
                        {
                            throw new InvalidDataException(
                                "Invalid GFF list.");
                        }

                        foreach (object index
                            in list.structIndices)
                        {
                            int target = Convert.ToInt32(index);
                            if (target < 0 || target >= StructureCount)
                                throw new InvalidDataException("Structure " + i + ", list '" + field.label + "' references structure " + target + "; valid structure indices are 0 through " + (StructureCount - 1) + ".");
                            GetStructureAt(target);
                        }
                    }
                }
            }
        }

        #endregion

        #region 2DA Integration System

        /// <summary>Performs the get2 da column values operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="talkTable">The talk table value. The default is null.</param>
        /// <returns>The value of <c>values</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public List<string> Get2DAColumnValues(
            cls2DA table,
            string columnName,
            clsDialogTlk talkTable = null)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            List<string> values = new List<string>();

            for (int i = 0; i <= table.RowsUpperBound; i++)
            {
                string value =
                    table.GetIndiceData(i, columnName);

                int reference;

                values.Add(
                    talkTable != null &&
                    int.TryParse(value, out reference)
                        ? talkTable.GetString(reference)
                        : value);
            }

            return values;
        }

        /// <summary>Performs the get2 da value operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowNumber">The row number value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="talkTable">The talk table value. The default is null.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public string Get2DAValue(
            cls2DA table,
            int rowNumber,
            string columnName,
            clsDialogTlk talkTable = null)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            string value =
                table.GetIndiceData(
                    rowNumber,
                    columnName);

            int reference;

            return talkTable == null
                ? value
                : int.TryParse(value, out reference)
                    ? talkTable.GetString(reference)
                    : "0";
        }

        #endregion

        #region Information Output System

        /// <summary>Prints msg.</summary>
        /// <param name="msg">The msg value.</param>
        /// <param name="indented">The indented value.</param>
        private void PrintMsg(
            string msg,
            bool indented)
        {
            if (indented)
                g_stringbuilder.Append(
                    ' ',
                    checked(g_tabLevel * 3));

            if (!RTFMode)
            {
                g_stringbuilder.Append(msg);
                return;
            }

            // Header and closing RTF control sequences.
            if (!indented &&
                (msg.StartsWith(@"{\rtf") ||
                 msg.StartsWith(@"{\colortbl") ||
                 msg.StartsWith(@"\viewkind") ||
                 msg == @"\par}"))
            {
                g_stringbuilder.Append(msg);
                return;
            }

            foreach (char character in msg)
            {
                switch (character)
                {
                    case '\\':
                    case '{':
                    case '}':

                        g_stringbuilder.Append('\\');
                        g_stringbuilder.Append(character);

                        break;

                    case '\r':
                        break;

                    case '\n':

                        g_stringbuilder.Append(@"\par ");
                        break;

                    default:

                        if (character > 127)
                        {
                            g_stringbuilder.Append(@"\u");

                            g_stringbuilder.Append(
                                unchecked((short)character));

                            g_stringbuilder.Append('?');
                        }
                        else
                        {
                            g_stringbuilder.Append(character);
                        }

                        break;
                }
            }
        }

        #endregion

        #region Backward Compatibility System

        /// <summary>Gets structure by index.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetStructureAt(index)</c>.</returns>
        public GFF_Struct GetStructureByIndex(int index)
        {
            return GetStructureAt(index);
        }

        /// <summary>Appends structure.</summary>
        /// <param name="structure">The structure value.</param>
        /// <returns>The value of <c>AddStructure(structure)</c>.</returns>
        public int AppendStructure(GFF_Struct structure)
        {
            return AddStructure(structure);
        }

        #endregion
    }

    /// <summary>Provides gff field functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFF_Field
    {
        #region Fields

        /// <summary>Stores the type.</summary>
        public GFFField Type;

        /// <summary>Stores the label index.</summary>
        public int labelIndex;

        /// <summary>Stores the label.</summary>
        public string label;

        /// <summary>Stores the value.</summary>
        public object value;

        /// <summary>Stores the data offset.</summary>
        public int DataOffset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFF_Field</c>.</summary>
        public GFF_Field()
        {
        }

        /// <summary>Initializes a new instance of <c>GFF_Field</c>.</summary>
        /// <param name="FieldType">The field type value.</param>
        /// <param name="FieldLabel">The field label value.</param>
        /// <param name="FieldValue">The field value value.</param>
        public GFF_Field(
            GFFField FieldType,
            string FieldLabel,
            object FieldValue)
        {
            this.Type = FieldType;
            this.label = FieldLabel;
            this.value = FieldValue;
        }

        #endregion
    }

    /// <summary>Provides gff struct functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFF_Struct
    {
        #region Fields

        /// <summary>Stores the type.</summary>
        public int type;

        /// <summary>Stores the field count.</summary>
        public int fieldCount;

        /// <summary>Stores the data or data offset.</summary>
        public int DataOrDataOffset;

        /// <summary>Stores the fields.</summary>
        public GFF_Field[] fields;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFF_Struct</c>.</summary>
        public GFF_Struct()
        {
        }

        /// <summary>Initializes a new instance of <c>GFF_Struct</c>.</summary>
        /// <param name="InitialFieldCount">The initial field count value.</param>
        public GFF_Struct(int InitialFieldCount)
        {
            this.fieldCount = InitialFieldCount;
            this.fields = new GFF_Field[InitialFieldCount];
        }

        /// <summary>Initializes a new instance of <c>GFF_Struct</c>.</summary>
        /// <param name="InitialFieldCount">The initial field count value.</param>
        /// <param name="StructType">The struct type value.</param>
        public GFF_Struct(
            int InitialFieldCount,
            int StructType)
            : this(InitialFieldCount)
        {
            this.type = StructType;
        }

        #endregion
    }

    /// <summary>Provides gff exo loc string functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFExoLocString
    {
        #region Fields

        /// <summary>Stores the size.</summary>
        public int size;

        /// <summary>Stores the string ref.</summary>
        public int StringRef;

        /// <summary>Stores the string count.</summary>
        public int StringCount;

        /// <summary>Stores the sub string arr.</summary>
        public object[] subStringArr;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFFExoLocString</c>.</summary>
        public GFFExoLocString()
        {
        }

        /// <summary>Initializes a new instance of <c>GFFExoLocString</c>.</summary>
        /// <param name="Text">The text value.</param>
        /// <param name="LanguageID">The language id value. The default is 0.</param>
        public GFFExoLocString(
            string Text,
            int LanguageID = 0)
        {
            if (string.IsNullOrEmpty(Text))
            {
                this.StringCount = 0;
                this.StringRef = -1;
            }
            else
            {
                this.StringCount = 1;
                this.StringRef = -1;

                this.subStringArr = new object[1];

                GFFExoLocSubString gffexoLocSubString =
                    new GFFExoLocSubString();

                gffexoLocSubString.StringID = LanguageID;
                gffexoLocSubString.StringLength = Text.Length;
                gffexoLocSubString.value = Text;

                this.subStringArr[0] = gffexoLocSubString;

                this.size = 16 + Text.Length;
            }
        }

        #endregion
    }

    /// <summary>Provides gff exo loc sub string functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFExoLocSubString
    {
        #region Fields

        /// <summary>Stores the string id.</summary>
        public int StringID;

        /// <summary>Stores the string length.</summary>
        public int StringLength;

        /// <summary>Stores the value.</summary>
        public string value;

        #endregion
    }

    /// <summary>Defines the available gff field values.</summary>
    public enum GFFField : int
    {
        /// <summary>Selects gff byte (0).</summary>
        GFF_byte = 0,

        /// <summary>Selects gff char (1).</summary>
        GFF_char = 1,

        /// <summary>Selects gff word (2).</summary>
        GFF_word = 2,

        /// <summary>Selects gff short (3).</summary>
        GFF_short = 3,

        /// <summary>Selects gff dword (4).</summary>
        GFF_dword = 4,

        /// <summary>Selects gff int (5).</summary>
        GFF_int = 5,

        /// <summary>Selects gff dword64 (6).</summary>
        GFF_dword64 = 6,

        /// <summary>Selects gff int64 (7).</summary>
        GFF_int64 = 7,

        /// <summary>Selects gff float (8).</summary>
        GFF_float = 8,

        /// <summary>Selects gff double (9).</summary>
        GFF_double = 9,

        /// <summary>Selects gff c exo string (10).</summary>
        GFF_CExoString = 10,

        /// <summary>Selects gff c res ref (11).</summary>
        GFF_CResRef = 11,

        /// <summary>Selects gff c exo loc string (12).</summary>
        GFF_CExoLocString = 12,

        /// <summary>Selects gff void (13).</summary>
        GFF_Void = 13,

        /// <summary>Selects gff struct (14).</summary>
        GFF_Struct = 14,

        /// <summary>Selects gff list (15).</summary>
        GFF_List = 15,

        /// <summary>Selects gff type16 (16).</summary>
        GFF_Type16 = 16,

        /// <summary>Selects gff type17 (17).</summary>
        GFF_Type17 = 17
    }

    /// <summary>Provides gff field entry functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFFieldEntry
    {
        #region Fields

        /// <summary>Stores the type.</summary>
        public GFFField Type;

        /// <summary>Stores the label index.</summary>
        public int LabelIndex;

        /// <summary>Stores the data or data offset.</summary>
        public object DataOrDataOffset;

        /// <summary>Stores the field data index.</summary>
        public int FieldDataIndex;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFFFieldEntry</c>.</summary>
        public GFFFieldEntry()
        {
            this.FieldDataIndex = -1;
        }

        #endregion
    }

    /// <summary>Provides gff list functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFList
    {
        #region Fields

        /// <summary>Stores the size.</summary>
        public int size;

        /// <summary>Stores the struct indices.</summary>
        public ArrayList structIndices;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFFList</c>.</summary>
        /// <param name="count">The count value.</param>
        public GFFList(int count)
        {
            this.size = count;

            this.structIndices = new ArrayList(count);

            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    this.structIndices.Add(-1);
                }
            }
        }

        #endregion
    }

    /// <summary>Provides gff struct entry functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFStructEntry
    {
        #region Fields

        /// <summary>Stores the type.</summary>
        public GFFField Type;

        /// <summary>Stores the data or data offset.</summary>
        public int DataOrDataOffset;

        /// <summary>Stores the field count.</summary>
        public int FieldCount;

        #endregion
    }

    /// <summary>Provides gff type16 functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFType16
    {
        #region Fields

        /// <summary>Stores the f1.</summary>
        public float f1;

        /// <summary>Stores the f2.</summary>
        public float f2;

        /// <summary>Stores the f3.</summary>
        public float f3;

        /// <summary>Stores the f4.</summary>
        public float f4;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFFType16</c>.</summary>
        public GFFType16()
        {
        }

        /// <summary>Initializes a new instance of <c>GFFType16</c>.</summary>
        /// <param name="field1">The field1 value.</param>
        /// <param name="field2">The field2 value.</param>
        /// <param name="field3">The field3 value.</param>
        /// <param name="field4">The field4 value.</param>
        public GFFType16(
            float field1,
            float field2,
            float field3,
            float field4)
        {
            this.f1 = field1;
            this.f2 = field2;
            this.f3 = field3;
            this.f4 = field4;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the w.</summary>
        public float W
        {
            get
            {
                return this.f1;
            }
            set
            {
                this.f1 = value;
            }
        }

        /// <summary>Gets or sets the x.</summary>
        public float X
        {
            get
            {
                return this.f2;
            }
            set
            {
                this.f2 = value;
            }
        }

        /// <summary>Gets or sets the y.</summary>
        public float Y
        {
            get
            {
                return this.f3;
            }
            set
            {
                this.f3 = value;
            }
        }

        /// <summary>Gets or sets the z.</summary>
        public float Z
        {
            get
            {
                return this.f4;
            }
            set
            {
                this.f4 = value;
            }
        }

        #endregion
    }

    /// <summary>Provides gff type17 functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFType17
    {
        #region Fields

        /// <summary>Stores the f1.</summary>
        public float f1;

        /// <summary>Stores the f2.</summary>
        public float f2;

        /// <summary>Stores the f3.</summary>
        public float f3;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>GFFType17</c>.</summary>
        public GFFType17()
        {
        }

        /// <summary>Initializes a new instance of <c>GFFType17</c>.</summary>
        /// <param name="field1">The field1 value.</param>
        /// <param name="field2">The field2 value.</param>
        /// <param name="field3">The field3 value.</param>
        public GFFType17(
            float field1,
            float field2,
            float field3)
        {
            this.f1 = field1;
            this.f2 = field2;
            this.f3 = field3;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the x.</summary>
        public float X
        {
            get
            {
                return this.f1;
            }
            set
            {
                this.f1 = value;
            }
        }

        /// <summary>Gets or sets the y.</summary>
        public float Y
        {
            get
            {
                return this.f2;
            }
            set
            {
                this.f2 = value;
            }
        }

        /// <summary>Gets or sets the z.</summary>
        public float Z
        {
            get
            {
                return this.f3;
            }
            set
            {
                this.f3 = value;
            }
        }

        #endregion
    }

    /// <summary>Provides gff void functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class GFFVoid
    {
        #region Fields

        /// <summary>Stores the size.</summary>
        public int size;

        /// <summary>Stores the bytes.</summary>
        public byte[] bytes;

        #endregion
    }
}
