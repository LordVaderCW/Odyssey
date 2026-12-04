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

    

    public class clsGFF
    {
        #region Fields

        private int g_StructOffset, g_StructCount;
        private int g_FieldOffset, g_FieldCount;
        private int g_LabelOffset, g_LabelCount;
        private int g_FieldDataOffset, g_FieldDataCount;
        private int g_FieldIndicesOffset, g_FieldIndicesCount;
        private int g_ListIndicesOffset, g_ListIndicesCount;

        private MemoryStream g_ms;
        private BinaryReader g_rdr;

        public Array g_structArr;

        public ArrayList g_gff_ListArr = new ArrayList();

        private int g_tabLevel;

        private StringBuilder g_stringbuilder =
            new StringBuilder();

        private bool g_bRTF_mode = true;

        private string[] NodeSearchPath;
        private int NodeSearchLevel;

        private GFF_Struct root_GFFStruct;

        private clsDialogTlk dialogTlk;

        protected int KotorVersionIndex;

        private const int sizeofGFF_Struct = 12;
        private const int sizeofGFF_Field = 12;

        private static readonly Encoding TextEncoding =
            Encoding.GetEncoding(1252);

        #endregion

        #region Constructors

        public clsGFF(int KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
            CreateRootStruct();
        }

        public clsGFF(
            byte[] bytes,
            int KotorVerIndex,
            bool RTF_Mode = true)
            : this(KotorVerIndex)
        {
            RTFMode = RTF_Mode;
            Parse(bytes);
        }

        public clsGFF(
            FileStream fs,
            int KotorVerIndex,
            bool RTF_Mode = true)
            : this(KotorVerIndex)
        {
            RTFMode = RTF_Mode;
            Parse(fs);
        }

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

        public clsDialogTlk DialogTlk
        {
            get { return dialogTlk; }
            set { dialogTlk = value; }
        }

        public bool RTFMode
        {
            get { return g_bRTF_mode; }
            set { g_bRTF_mode = value; }
        }

        public int GameVersionIndex
        {
            get { return KotorVersionIndex; }
        }

        public GFF_Struct RootStructure
        {
            get { return root_GFFStruct; }
        }

        public int StructureCount
        {
            get
            {
                return g_structArr == null
                    ? 0
                    : g_structArr.Length;
            }
        }

        public int RegisteredListCount
        {
            get { return g_gff_ListArr.Count; }
        }

        public string FileType { get; private set; }

        public string FileVersion { get; private set; }

        #endregion

        #region General Information

        public override string ToString()
        {
            return g_stringbuilder.ToString();
        }

        public int KotorVersIndex()
        {
            return VerifyNodeExists("KTGameVerIndex")
                ? Convert.ToInt32(
                    GetNodeValue("KTGameVerIndex"))
                : -1;
        }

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

        public void Parse(FileStream fs)
        {
            Parse((Stream)fs);
        }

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

        private GFF_Struct StructAt(int index)
        {
            return GetStructureAt(index);
        }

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

                sub.value = TextEncoding.GetString(
                    ReadExactBytes(sub.StringLength));

                loc.subStringArr[i] = sub;
            }

            return loc;
        }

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

        public GFF_Field GetField(string path)
        {
            SearchPath(path);

            return findNode(root_GFFStruct) as GFF_Field;
        }

        public bool TryGetField(
            string path,
            out GFF_Field field)
        {
            field = GetField(path);

            return field != null;
        }

        public object GetNodeValue(string Path)
        {
            GFF_Field field = GetField(Path);

            return field == null
                ? null
                : field.value;
        }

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

        public bool VerifyNodeExists(string Path)
        {
            return GetField(Path) != null;
        }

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

        public void CreateRootStruct()
        {
            g_gff_ListArr.Clear();

            root_GFFStruct = new GFF_Struct(0, -1);

            g_structArr = new GFF_Struct[1];

            g_structArr.SetValue(root_GFFStruct, 0);

            g_stringbuilder.Length = 0;
        }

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

        public int GetStructFieldCount(string Path)
        {
            return GetStruct(Path).fieldCount;
        }

        public int GetStructFieldType(string Path)
        {
            return GetStruct(Path).type;
        }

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

        public GFF_Struct CreateStructure(int structureType)
        {
            GFF_Struct structure =
                new GFF_Struct(0, structureType);

            AddStructure(structure);

            return structure;
        }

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

        public void CreateList(string path, string Label)
        {
            GetOrCreateList(path, Label);
        }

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

        public void RebuildListRegistry()
        {
            g_gff_ListArr.Clear();

            foreach (GFF_Struct structure in g_structArr)
                RegisterStructureLists(structure);
        }

        public int GetListItemCount(string Path)
        {
            return GetListNode(Path).structIndices.Count;
        }

        public int GetListStructureIndex(
            string path,
            int index)
        {
            return GetListStructureIndex(
                GetRequiredList(path),
                index);
        }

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

        public GFF_Struct GetListStructure(
            string path,
            int index)
        {
            return GetListStructure(
                GetRequiredList(path),
                index);
        }

        public GFF_Struct GetListStructure(
            GFFList list,
            int index)
        {
            return GetStructureAt(
                GetListStructureIndex(list, index));
        }

        public void AddListElement(
            string PathToList,
            GFF_Struct structure)
        {
            AddListElement(
                GetRequiredList(PathToList),
                structure);
        }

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

        public int AddListReference(
            string path,
            int structureIndex)
        {
            return AddListReference(
                GetRequiredList(path),
                structureIndex);
        }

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

        public void ClearListElements(string PathToList)
        {
            ClearListElements(
                GetRequiredList(PathToList));
        }

        public void ClearListElements(GFFList List)
        {
            if (List == null)
                throw new ArgumentNullException("List");

            List.structIndices.Clear();
            List.size = 0;
        }

        #endregion

        #region Structure Reference Management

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

        public int RemoveUnreferencedStructures()
        {
            return CompactStructures(true);
        }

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

        private static void RequireMappedIndex(
            Dictionary<int, int> indexMap,
            int index)
        {
            if (!indexMap.ContainsKey(index))
                throw new InvalidDataException(
                    "A GFF reference targets a missing structure.");
        }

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

        public GFFExoLocString GetLocalizedString(
            string path)
        {
            return GetNodeValue(path) as GFFExoLocString;
        }

        public string GetCExoLocStringNodeValue(
            string NodePath)
        {
            return GetCExoLocStringNodeValue(
                NodePath,
                dialogTlk);
        }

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

        public void CreateEnglishCExoLocSubStringEntry(
            string path,
            string Value)
        {
            CreateCExoLocSubStringEntry(path, Value, 0);
        }

        public void SetEnglishCExoLocSubStringEntry(
            string path,
            string Value)
        {
            SetCExoLocSubStringEntry(path, Value, 0);
        }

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

        public void SetLocalizedStringReference(
            string path,
            int stringRef)
        {
            GFFExoLocString loc =
                RequireLocalizedString(path);

            loc.StringRef = stringRef;
        }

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
                        TextEncoding.GetByteCount(
                            sub.value ?? string.Empty);

                    size = checked(
                        size + 8 + sub.StringLength);
                }
            }

            loc.size = size;
        }

        #endregion

        #region Legacy Metadata System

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

        public void AddKTCESFieldToRootGFFStruct(
            string label,
            string value)
        {
            AddSimpleField(
                label,
                GFFField.GFF_CExoString,
                value);
        }

        public void AddKTIntegerFieldToRootGFFStruct(
            string label,
            int value)
        {
            AddSimpleField(
                label,
                GFFField.GFF_int,
                value);
        }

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

        public void WriteFile(
            string path,
            string filetype)
        {
            WriteFile(path, filetype, true);
        }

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

        public byte[] ToByteArray(string filetype)
        {
            return ToByteArray(filetype, false);
        }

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

        private static void WriteSection(
            Stream output,
            MemoryStream section)
        {
            section.Position = 0;
            section.CopyTo(output);
        }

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
                                TextEncoding.GetBytes(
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
                        GetStructureAt(
                            Convert.ToInt32(field.value));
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
                            GetStructureAt(
                                Convert.ToInt32(index));
                        }
                    }
                }
            }
        }

        #endregion

        #region 2DA Integration System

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

        public GFF_Struct GetStructureByIndex(int index)
        {
            return GetStructureAt(index);
        }

        public int AppendStructure(GFF_Struct structure)
        {
            return AddStructure(structure);
        }

        #endregion
    }

    public class GFF_Field
    {
        #region Fields

        public GFFField Type;

        public int labelIndex;

        public string label;

        public object value;

        public int DataOffset;

        #endregion

        #region Constructors

        public GFF_Field()
        {
        }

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

    public class GFF_Struct
    {
        #region Fields

        public int type;

        public int fieldCount;

        public int DataOrDataOffset;

        public GFF_Field[] fields;

        #endregion

        #region Constructors

        public GFF_Struct()
        {
        }

        public GFF_Struct(int InitialFieldCount)
        {
            this.fieldCount = InitialFieldCount;
            this.fields = new GFF_Field[InitialFieldCount];
        }

        public GFF_Struct(
            int InitialFieldCount,
            int StructType)
            : this(InitialFieldCount)
        {
            this.type = StructType;
        }

        #endregion
    }

    public class GFFExoLocString
    {
        #region Fields

        public int size;

        public int StringRef;

        public int StringCount;

        public object[] subStringArr;

        #endregion

        #region Constructors

        public GFFExoLocString()
        {
        }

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

    public class GFFExoLocSubString
    {
        #region Fields

        public int StringID;

        public int StringLength;

        public string value;

        #endregion
    }

    public enum GFFField : int
    {
        GFF_byte = 0,

        GFF_char = 1,

        GFF_word = 2,

        GFF_short = 3,

        GFF_dword = 4,

        GFF_int = 5,

        GFF_dword64 = 6,

        GFF_int64 = 7,

        GFF_float = 8,

        GFF_double = 9,

        GFF_CExoString = 10,

        GFF_CResRef = 11,

        GFF_CExoLocString = 12,

        GFF_Void = 13,

        GFF_Struct = 14,

        GFF_List = 15,

        GFF_Type16 = 16,

        GFF_Type17 = 17
    }

    public class GFFFieldEntry
    {
        #region Fields

        public GFFField Type;

        public int LabelIndex;

        public object DataOrDataOffset;

        public int FieldDataIndex;

        #endregion

        #region Constructors

        public GFFFieldEntry()
        {
            this.FieldDataIndex = -1;
        }

        #endregion
    }

    public class GFFList
    {
        #region Fields

        public int size;

        public ArrayList structIndices;

        #endregion

        #region Constructors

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

    public class GFFStructEntry
    {
        #region Fields

        public GFFField Type;

        public int DataOrDataOffset;

        public int FieldCount;

        #endregion
    }

    public class GFFType16
    {
        #region Fields

        public float f1;

        public float f2;

        public float f3;

        public float f4;

        #endregion

        #region Constructors

        public GFFType16()
        {
        }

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

    public class GFFType17
    {
        #region Fields

        public float f1;

        public float f2;

        public float f3;

        #endregion

        #region Constructors

        public GFFType17()
        {
        }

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

    public class GFFVoid
    {
        #region Fields

        public int size;

        public byte[] bytes;

        #endregion
    }
}
