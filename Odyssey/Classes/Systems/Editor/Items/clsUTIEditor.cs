using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.ItemProperties;

namespace Odyssey.Classes.Systems.Editor.Items
{
    public sealed class clsUTIEditor
    {
        public const string ResourceExtension = ".uti";
        public const string ResourceSignature = "UTI";
        public const string PropertiesListName = "PropertiesList";
        public const string XMLDataSetName = "Kotor_ItemProperties_File";
        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;

        #region Fields

        private readonly clsUTI _uti;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(StringComparer.Ordinal);

        private readonly List<UTIItemProperty> _properties =
            new List<UTIItemProperty>();

        private readonly List<UTIItemProperty> _originalProperties =
            new List<UTIItemProperty>();

        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        private readonly List<string> _overrideFiles =
            new List<string>();

        private readonly List<string> _baseItemNames =
            new List<string>();

        private Func<string, byte[]> _resourceLoader;

        private string _gameDirectory = String.Empty;
        private string _editingFilePath = String.Empty;

        private bool _isDirectEdit;
        private bool _useOverrideFiles = true;
        private bool _baseItemsLoaded;

        private int _nameLang;
        private int _unidentDescLang;
        private int _identDescLang;

        private int _originalNameLang;
        private int _originalUnidentDescLang;
        private int _originalIdentDescLang;

        #endregion

        #region Events

        public event EventHandler ItemChanged;
        public event EventHandler ItemLoaded;
        public event EventHandler ItemSaved;

        public event EventHandler PropertiesChanged;
        public event EventHandler BaseItemsLoaded;

        public event EventHandler ChangesApplied;
        public event EventHandler ChangesReset;

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Constructors

        public clsUTIEditor(int kotorVersionIndex)
            : this(
                new clsUTI(kotorVersionIndex),
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex)
            : this(
                uti,
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                uti,
                kotorVersionIndex,
                dialogTlk,
                false,
                String.Empty)
        {
        }

        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                uti,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (uti == null)
                throw new ArgumentNullException("uti");

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (isDirectEdit &&
                String.IsNullOrWhiteSpace(editingPath))
            {
                throw new ArgumentException(
                    "Direct editing requires a file path.",
                    "editingPath");
            }

            _uti = uti;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            if (!String.IsNullOrWhiteSpace(editingPath))
                _editingFilePath = Path.GetFullPath(editingPath);

            Setup();
        }

        public clsUTIEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTI(filePath, kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        public clsUTIEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTI(filePath, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        public clsUTIEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTI(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTIEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTI(data, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        public clsUTIEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTI(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        public clsUTI UTI
        {
            get { return _uti; }
        }

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        public string GameName
        {
            get { return IsKotor1 ? "KotOR I" : "KotOR II"; }
        }

        public string GameDirectory
        {
            get { return _gameDirectory; }
        }

        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }

            set
            {
                if (_useOverrideFiles == value)
                    return;

                _useOverrideFiles = value;
                Clear2DACache();
            }
        }

        #endregion

        #region File Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public string EditingFileName
        {
            get
            {
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                       File.Exists(_editingFilePath);
            }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        public string SuggestedFileName
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(TemplateResRef))
                    return TemplateResRef + ResourceExtension;

                return "item" + ResourceExtension;
            }
        }

        #endregion

        #region Item Properties

        public string TemplateResRef
        {
            get { return GetValue<string>("TemplateResRef"); }
            set { SetValue("TemplateResRef", value ?? String.Empty); }
        }

        public string Tag
        {
            get { return GetValue<string>("Tag"); }
            set { SetValue("Tag", value ?? String.Empty); }
        }

        public string LocalizedName
        {
            get { return GetValue<string>("LocalizedName"); }
            set { SetValue("LocalizedName", value ?? String.Empty); }
        }

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        public int BaseItem
        {
            get { return GetValue<int>("BaseItem"); }
            set { SetValue("BaseItem", value); }
        }

        public int BaseItemID
        {
            get { return BaseItem; }
            set { BaseItem = value; }
        }

        public uint Cost
        {
            get { return GetValue<uint>("Cost"); }
            set { SetValue("Cost", value); }
        }

        public uint AdditionalCost
        {
            get { return GetValue<uint>("AddCost"); }
            set { SetValue("AddCost", value); }
        }

        public uint AddCost
        {
            get { return AdditionalCost; }
            set { AdditionalCost = value; }
        }

        public ulong TotalCost
        {
            get
            {
                return (ulong)Cost + (ulong)AdditionalCost;
            }
        }

        public byte ModelVariation
        {
            get { return GetValue<byte>("ModelVariation"); }
            set { SetValue("ModelVariation", value); }
        }

        public byte TextureVariation
        {
            get { return GetValue<byte>("TextureVar"); }
            set { SetValue("TextureVar", value); }
        }

        public byte BodyVariation
        {
            get { return GetValue<byte>("BodyVariation"); }
            set { SetValue("BodyVariation", value); }
        }

        public byte UpgradeLevel
        {
            get { return GetValue<byte>("UpgradeLevel"); }
            set { SetValue("UpgradeLevel", value); }
        }

        public byte Charges
        {
            get { return GetValue<byte>("Charges"); }
            set { SetValue("Charges", value); }
        }

        public ushort StackSize
        {
            get { return GetValue<ushort>("StackSize"); }
            set { SetValue("StackSize", value); }
        }

        public byte PaletteID
        {
            get { return GetValue<byte>("PaletteID"); }
            set { SetValue("PaletteID", value); }
        }

        public bool Plot
        {
            get { return GetValue<bool>("Plot"); }
            set { SetValue("Plot", value); }
        }

        public bool IsPlotItem
        {
            get { return Plot; }
            set { Plot = value; }
        }

        public bool Stolen
        {
            get { return GetValue<bool>("Stolen"); }
            set { SetValue("Stolen", value); }
        }

        public bool IsStolen
        {
            get { return Stolen; }
            set { Stolen = value; }
        }

        public bool Identified
        {
            get { return GetValue<bool>("Identified"); }
            set { SetValue("Identified", value); }
        }

        public bool IsIdentified
        {
            get { return Identified; }
            set { Identified = value; }
        }

        public string Description
        {
            get { return GetValue<string>("Description"); }

            set
            {
                SetValue(
                    "Description",
                    NormalizeDescription(value));
            }
        }

        public string UnidentifiedDescription
        {
            get { return Description; }
            set { Description = value; }
        }

        public string IdentifiedDescription
        {
            get { return GetValue<string>("DescIdentified"); }

            set
            {
                SetValue(
                    "DescIdentified",
                    NormalizeDescription(value));
            }
        }

        public string ActiveDescription
        {
            get
            {
                return Identified
                    ? IdentifiedDescription
                    : UnidentifiedDescription;
            }
        }

        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set { SetValue("Comment", value ?? String.Empty); }
        }

        #endregion

        #region Optional Field Properties

        public bool HasModelVariation
        {
            get { return HasGFFField("ModelVariation"); }
        }

        public bool HasTextureVariation
        {
            get { return HasGFFField("TextureVar"); }
        }

        public bool HasBodyVariation
        {
            get { return HasGFFField("BodyVariation"); }
        }

        public bool HasUpgradeLevel
        {
            get { return HasGFFField("UpgradeLevel"); }
        }

        public bool HasPropertiesList
        {
            get { return HasGFFField(PropertiesListName); }
        }

        public bool HasName
        {
            get { return !String.IsNullOrWhiteSpace(LocalizedName); }
        }

        public bool HasTag
        {
            get { return !String.IsNullOrWhiteSpace(Tag); }
        }

        public bool HasCharges
        {
            get { return Charges > 0; }
        }

        public bool IsStacked
        {
            get { return StackSize > 1; }
        }

        public bool HasDescription
        {
            get { return !String.IsNullOrWhiteSpace(Description); }
        }

        public bool HasIdentifiedDescription
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    IdentifiedDescription);
            }
        }

        public string DisplayName
        {
            get
            {
                if (HasName)
                    return LocalizedName;

                if (HasTag)
                    return Tag;

                return TemplateResRef;
            }
        }

        #endregion

        #region Language Properties

        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguage(ref _nameLang, value); }
        }

        public int UnidentDescLang
        {
            get { return _unidentDescLang; }
            set { SetLanguage(ref _unidentDescLang, value); }
        }

        public int IdentDescLang
        {
            get { return _identDescLang; }
            set { SetLanguage(ref _identDescLang, value); }
        }

        private void SetLanguage(ref int field, int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException("value");

            if (field == value)
                return;

            field = value;

            RaiseEvent(ItemChanged);
        }

        #endregion

        #region Internal Value System

        private T GetValue<T>(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(fieldName, out value))
                return default(T);

            if (value == null)
                return default(T);

            return (T)value;
        }

        private void SetValue(string fieldName, object value)
        {
            object currentValue;

            if (_values.TryGetValue(fieldName, out currentValue))
            {
                if (Object.Equals(currentValue, value))
                    return;
            }

            _values[fieldName] = value;

            RaiseEvent(ItemChanged);
        }

        private string ReadString(string fieldName)
        {
            return Convert.ToString(
                _uti.GetNodeValue(fieldName),
                CultureInfo.InvariantCulture) ?? String.Empty;
        }

        private int ReadInt32(string fieldName, int defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        private uint ReadUInt32(string fieldName, uint defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToUInt32(value, CultureInfo.InvariantCulture);
        }

        private ushort ReadUInt16(
            string fieldName,
            ushort defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        private byte ReadByte(string fieldName, byte defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToByte(value, CultureInfo.InvariantCulture);
        }

        private bool ReadBoolean(string fieldName)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value != null &&
                   Convert.ToBoolean(
                       value,
                       CultureInfo.InvariantCulture);
        }

        private string ReadLocalizedString(string fieldName)
        {
            GFFExoLocString localized =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (localized == null)
                return String.Empty;

            if (localized.StringRef != -1 &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    localized.StringRef) ?? String.Empty;
            }

            if (localized.subStringArr != null &&
                localized.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    localized.subStringArr[0] as GFFExoLocSubString;

                if (substring != null)
                    return substring.value ?? String.Empty;
            }

            return String.Empty;
        }

        private int ReadLanguage(string fieldName)
        {
            GFFExoLocString localized =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (localized == null ||
                localized.subStringArr == null ||
                localized.subStringArr.Length == 0)
            {
                return DefaultLanguageID;
            }

            GFFExoLocSubString substring =
                localized.subStringArr[0] as GFFExoLocSubString;

            return substring == null
                ? DefaultLanguageID
                : Math.Max(0, substring.StringID);
        }

        public static string NormalizeDescription(string value)
        {
            if (value == null)
                return String.Empty;

            return value.Replace("\r\n", "\n").Replace("\r", "\n");
        }

        #endregion

        #region Setup System

        public void Setup()
        {
            _values.Clear();

            _values.Add("TemplateResRef", ReadString("TemplateResRef"));
            _values.Add("Tag", ReadString("Tag"));
            _values.Add("BaseItem", ReadInt32("BaseItem", 0));

            _values.Add("Cost", ReadUInt32("Cost", 0));
            _values.Add("AddCost", ReadUInt32("AddCost", 0));

            _values.Add("ModelVariation", ReadByte("ModelVariation", 0));
            _values.Add("TextureVar", ReadByte("TextureVar", 0));
            _values.Add("BodyVariation", ReadByte("BodyVariation", 0));
            _values.Add("UpgradeLevel", ReadByte("UpgradeLevel", 0));

            _values.Add("Charges", ReadByte("Charges", 0));
            _values.Add("StackSize", ReadUInt16("StackSize", 1));
            _values.Add("PaletteID", ReadByte("PaletteID", 0));

            _values.Add("Plot", ReadBoolean("Plot"));
            _values.Add("Stolen", ReadBoolean("Stolen"));
            _values.Add("Identified", ReadBoolean("Identified"));

            _values.Add(
                "LocalizedName",
                ReadLocalizedString("LocalizedName"));

            _values.Add(
                "Description",
                NormalizeDescription(
                    ReadLocalizedString("Description")));

            _values.Add(
                "DescIdentified",
                NormalizeDescription(
                    ReadLocalizedString("DescIdentified")));

            _values.Add("Comment", ReadString("Comment"));

            _nameLang = ReadLanguage("LocalizedName");
            _unidentDescLang = ReadLanguage("Description");
            _identDescLang = ReadLanguage("DescIdentified");

            ReadProperties();

            CaptureOriginalValues();

            RaiseEvent(ItemLoaded);
        }

        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Resource Loading System

        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader)
        {
            ConfigureResourceLoader(
                gameDirectory,
                resourceLoader,
                true);
        }

        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader,
            bool useOverrideFiles)
        {
            if (resourceLoader == null)
                throw new ArgumentNullException("resourceLoader");

            _gameDirectory = String.IsNullOrWhiteSpace(gameDirectory)
                ? String.Empty
                : Path.GetFullPath(gameDirectory);

            _resourceLoader = resourceLoader;
            _useOverrideFiles = useOverrideFiles;

            Clear2DACache();
        }

        public static string NormalizeTableName(string tableName)
        {
            if (String.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("A 2DA name is required.");

            string name = tableName.Trim();

            if (name.EndsWith(
                ".2da",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - 4);
            }

            if (!IsValidResRef(name))
                throw new ArgumentException("Invalid 2DA resource name.");

            return name.ToLowerInvariant();
        }

        public byte[] Read2DAData(string tableName)
        {
            string name = NormalizeTableName(tableName);

            if (_useOverrideFiles &&
                !String.IsNullOrEmpty(_gameDirectory))
            {
                string overridePath = Path.Combine(
                    _gameDirectory,
                    "override",
                    name + ".2da");

                if (File.Exists(overridePath))
                {
                    byte[] data = File.ReadAllBytes(overridePath);

                    if (!_overrideFiles.Contains(overridePath))
                        _overrideFiles.Add(overridePath);

                    return data;
                }
            }

            if (_resourceLoader == null)
            {
                throw new InvalidOperationException(
                    "No 2DA resource loader has been configured.");
            }

            byte[] result = _resourceLoader(name);

            if (result == null || result.Length == 0)
            {
                throw new FileNotFoundException(
                    "The requested 2DA resource could not be loaded.",
                    name + ".2da");
            }

            return result;
        }

        public cls2DA ReadCls2DA(string tableName)
        {
            return new cls2DA(Read2DAData(tableName));
        }

        public cls2DA GetCls2DA(string tableName)
        {
            string name = NormalizeTableName(tableName);

            cls2DA table;

            if (_tableCache.TryGetValue(name, out table))
                return table;

            table = ReadCls2DA(name);

            _tableCache.Add(name, table);

            return table;
        }

        public void Load2DAs()
        {
            GetCls2DA("itempropdef");
            GetCls2DA("iprp_costtable");
            GetCls2DA("iprp_paramtable");
        }

        public void Clear2DACache()
        {
            _tableCache.Clear();
            _overrideFiles.Clear();
            _baseItemNames.Clear();

            _baseItemsLoaded = false;
        }

        public int Cached2DACount
        {
            get { return _tableCache.Count; }
        }

        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName));
        }

        public string[] GetCached2DANames()
        {
            string[] names = new string[_tableCache.Count];

            _tableCache.Keys.CopyTo(names, 0);

            Array.Sort(names, StringComparer.OrdinalIgnoreCase);

            return names;
        }

        public bool HasOverrideFiles
        {
            get { return _overrideFiles.Count > 0; }
        }

        public string[] GetOverrideFiles()
        {
            return _overrideFiles.ToArray();
        }

        #endregion

        #region Base Item System

        public bool HasBaseItemTable
        {
            get { return _baseItemsLoaded; }
        }

        public int BaseItemCount
        {
            get { return _baseItemNames.Count; }
        }

        public IList<string> BaseItems
        {
            get { return _baseItemNames.AsReadOnly(); }
        }

        public string BaseItemName
        {
            get
            {
                if (BaseItem < 0 ||
                    BaseItem >= _baseItemNames.Count)
                {
                    return "Base Item " + BaseItem.ToString();
                }

                return _baseItemNames[BaseItem];
            }
        }

        public bool IsBaseItemValid
        {
            get
            {
                if (BaseItem < 0)
                    return false;

                return !_baseItemsLoaded ||
                       BaseItem < _baseItemNames.Count;
            }
        }

        public void LoadBaseItems()
        {
            LoadBaseItems(GetCls2DA("baseitems"));
        }

        public void LoadBaseItems(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            LoadBaseItems(new cls2DA(data));
        }

        public void LoadBaseItems(cls2DA table)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            List<string> names = new List<string>();

            for (int i = 0; i < table.RowCount; i++)
            {
                string name = ReadTableCell(table, i, "name");

                if (IsUndefined(name))
                    name = ReadTableCell(table, i, "label");

                name = ResolveDisplayName(name);

                if (IsUndefined(name))
                    name = "Base Item " + i.ToString();

                names.Add(name);
            }

            _baseItemNames.Clear();
            _baseItemNames.AddRange(names);

            _baseItemsLoaded = true;

            RaiseEvent(BaseItemsLoaded);
        }

        public string GetBaseItemName(int index)
        {
            return _baseItemNames[index];
        }

        public int FindBaseItem(string name)
        {
            for (int i = 0; i < _baseItemNames.Count; i++)
            {
                if (String.Equals(
                    _baseItemNames[i],
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public void SetBaseItem(int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException("index");

            if (_baseItemsLoaded &&
                index >= _baseItemNames.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            BaseItem = index;
        }

        public void SetBaseItem(string name)
        {
            int index = FindBaseItem(name);

            if (index < 0)
                throw new ArgumentException("Unknown base item.", "name");

            SetBaseItem(index);
        }

        public bool TrySetBaseItem(string name)
        {
            int index = FindBaseItem(name);

            if (index < 0)
                return false;

            SetBaseItem(index);

            return true;
        }

        public string[] SearchBaseItems(string searchText)
        {
            List<string> results = new List<string>();

            searchText = searchText ?? String.Empty;

            foreach (string name in _baseItemNames)
            {
                if (name.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(name);
                }
            }

            return results.ToArray();
        }

        #endregion

        #region Item Property Collection

        public int PropertyCount
        {
            get { return _properties.Count; }
        }

        public bool HasProperties
        {
            get { return _properties.Count > 0; }
        }

        public IList<UTIItemProperty> Properties
        {
            get
            {
                List<UTIItemProperty> copies =
                    new List<UTIItemProperty>();

                foreach (UTIItemProperty property in _properties)
                    copies.Add(property.Clone());

                return copies.AsReadOnly();
            }
        }

        public int UpgradedPropertyCount
        {
            get
            {
                int count = 0;

                foreach (UTIItemProperty property in _properties)
                {
                    if (property.HasUpgrade)
                        count++;
                }

                return count;
            }
        }

        public bool HasUpgradedProperties
        {
            get { return UpgradedPropertyCount > 0; }
        }

        private void NotifyPropertiesChanged()
        {
            RaiseEvent(PropertiesChanged);
            RaiseEvent(ItemChanged);
        }

        private void ReadProperties()
        {
            _properties.Clear();

            if (!_uti.VerifyNodeExists(PropertiesListName))
                return;

            int count = _uti.GetListItemCount(PropertiesListName);

            for (int i = 0; i < count; i++)
            {
                string path = PropertiesListName +
                    "(" + i.ToString(CultureInfo.InvariantCulture) + ").";

                UTIItemProperty property = new UTIItemProperty();

                property.PropertyID =
                    ReadInt32(path + "PropertyName", -1);

                property.SubtypeID =
                    ReadInt32(path + "Subtype", 0);

                property.CostTableID =
                    ReadInt32(path + "CostTable", 0);

                property.CostValueID =
                    ReadInt32(path + "CostValue", 0);

                property.Param1ID =
                    ReadInt32(path + "Param1", 255);

                property.Param1ValueID =
                    ReadInt32(path + "Param1Value", 0);

                property.Param2ID =
                    ReadInt32(path + "Param2", -1);

                property.Param2ValueID =
                    ReadInt32(path + "Param2Value", -1);

                property.UpgradeID =
                    ReadInt32(path + "UpgradeType", -1);

                property.ChanceAppear =
                    ReadInt32(path + "ChanceAppear", 100);

                _properties.Add(property);
            }
        }

        public UTIItemProperty GetProperty(int index)
        {
            return _properties[index].Clone();
        }

        public int AddProperty(UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties.Add(property.Clone());

            NotifyPropertiesChanged();

            return _properties.Count - 1;
        }

        public int AddProperty(ItemPropertySelection selection)
        {
            return AddProperty(
                new UTIItemProperty(selection));
        }

        public int AddProperty(
            ItemPropertySelection selection,
            int chanceAppear)
        {
            return AddProperty(
                new UTIItemProperty(selection, chanceAppear));
        }

        public int AddProperty(
            clsItemPropertyEditor editor,
            int chanceAppear)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");

            UTIItemProperty property = new UTIItemProperty(
                editor.BuildSelection(),
                chanceAppear);

            property.CostValueID = editor.CostValue;

            return AddProperty(property);
        }

        public int AddProperty(
            int propertyID,
            int subtypeID,
            int costTableID,
            int costValueID)
        {
            return AddProperty(
                new UTIItemProperty(
                    propertyID,
                    subtypeID,
                    costTableID,
                    costValueID));
        }

        public void InsertProperty(
            int index,
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties.Insert(index, property.Clone());

            NotifyPropertiesChanged();
        }

        public void UpdateProperty(
            int index,
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties[index] = property.Clone();

            NotifyPropertiesChanged();
        }

        public void UpdateProperty(
            int index,
            ItemPropertySelection selection,
            int chanceAppear)
        {
            UpdateProperty(
                index,
                new UTIItemProperty(selection, chanceAppear));
        }

        public void RemoveProperty(int index)
        {
            _properties.RemoveAt(index);

            NotifyPropertiesChanged();
        }

        public int RemovePropertiesByID(int propertyID)
        {
            int removed = _properties.RemoveAll(
                delegate(UTIItemProperty property)
                {
                    return property.PropertyID == propertyID;
                });

            if (removed > 0)
                NotifyPropertiesChanged();

            return removed;
        }

        public void ClearProperties()
        {
            if (_properties.Count == 0)
                return;

            _properties.Clear();

            NotifyPropertiesChanged();
        }

        public int DuplicateProperty(int index)
        {
            return AddProperty(_properties[index]);
        }

        public void MoveProperty(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex >= _properties.Count)
                throw new ArgumentOutOfRangeException("oldIndex");

            if (newIndex < 0 || newIndex >= _properties.Count)
                throw new ArgumentOutOfRangeException("newIndex");

            if (oldIndex == newIndex)
                return;

            UTIItemProperty property = _properties[oldIndex];

            _properties.RemoveAt(oldIndex);
            _properties.Insert(newIndex, property);

            NotifyPropertiesChanged();
        }

        public void MovePropertyUp(int index)
        {
            if (index > 0)
                MoveProperty(index, index - 1);
        }

        public void MovePropertyDown(int index)
        {
            if (index < _properties.Count - 1)
                MoveProperty(index, index + 1);
        }

        public int FindProperty(int propertyID)
        {
            for (int i = 0; i < _properties.Count; i++)
            {
                if (_properties[i].PropertyID == propertyID)
                    return i;
            }

            return -1;
        }

        public bool ContainsProperty(int propertyID)
        {
            return FindProperty(propertyID) >= 0;
        }

        public UTIItemProperty[] FindProperties(int propertyID)
        {
            List<UTIItemProperty> results =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
            {
                if (property.PropertyID == propertyID)
                    results.Add(property.Clone());
            }

            return results.ToArray();
        }

        public UTIItemProperty[] GetUpgradedProperties()
        {
            List<UTIItemProperty> results =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
            {
                if (property.HasUpgrade)
                    results.Add(property.Clone());
            }

            return results.ToArray();
        }

        public void SetPropertyChance(int index, int chance)
        {
            _properties[index].SetChance(chance);

            NotifyPropertiesChanged();
        }

        public void SetPropertyUpgrade(int index, int upgradeID)
        {
            _properties[index].SetUpgrade(upgradeID);

            NotifyPropertiesChanged();
        }

        public void ClearPropertyUpgrade(int index)
        {
            _properties[index].ClearUpgrade();

            NotifyPropertiesChanged();
        }

        public void SetPropertyParam1(
            int index,
            int parameterID,
            int valueID)
        {
            _properties[index].SetParam1(parameterID, valueID);

            NotifyPropertiesChanged();
        }

        public void SetPropertyParam2(
            int index,
            int parameterID,
            int valueID)
        {
            _properties[index].SetParam2(parameterID, valueID);

            NotifyPropertiesChanged();
        }

        public void ClearPropertyParameters(int index)
        {
            _properties[index].ClearParameters();

            NotifyPropertiesChanged();
        }

        #endregion

        #region Property Definition System

        public clsItemPropertyEditor CreatePropertyEditor()
        {
            return new clsItemPropertyEditor(
                _kotorVersionIndex,
                delegate(string tableName)
                {
                    return Read2DAData(tableName);
                },
                _dialogTlk);
        }

        public clsItemPropertyEditor CreatePropertyEditor(int index)
        {
            clsItemPropertyEditor editor = CreatePropertyEditor();

            editor.LoadSelection(
                _properties[index].GetSelection());

            return editor;
        }

        private static bool IsUndefined(string value)
        {
            return String.IsNullOrWhiteSpace(value) ||
                   String.Equals(
                       value.Trim(),
                       "****",
                       StringComparison.Ordinal);
        }

        private static string ReadTableCell(
            cls2DA table,
            int row,
            string column)
        {
            if (table == null ||
                row < 0 ||
                row >= table.RowCount)
            {
                return String.Empty;
            }

            return table.GetIndiceData(row, column) ?? String.Empty;
        }

        private string ResolveDisplayName(string value)
        {
            if (IsUndefined(value))
                return String.Empty;

            int stringRef;

            if (Int32.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out stringRef))
            {
                if (_dialogTlk != null && stringRef >= 0)
                {
                    return _dialogTlk.GetString(stringRef)
                        ?? String.Empty;
                }
            }

            return value;
        }

        private void ResolveParameter(
            int parameterID,
            int valueID,
            out string parameterName,
            out string valueName)
        {
            parameterName = "n/a";
            valueName = "n/a";

            if (parameterID < 0 || parameterID == 255)
                return;

            cls2DA parameterTable = GetCls2DA("iprp_paramtable");

            parameterName = ResolveDisplayName(
                ReadTableCell(
                    parameterTable,
                    parameterID,
                    "name"));

            string tableName = ReadTableCell(
                parameterTable,
                parameterID,
                "tableresref");

            if (IsUndefined(tableName) || valueID < 0)
                return;

            valueName = ResolveDisplayName(
                ReadTableCell(
                    GetCls2DA(tableName),
                    valueID,
                    "name"));
        }

        public UTIItemProperty ResolvePropertyNames(
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            UTIItemProperty result = property.Clone();

            cls2DA definitions = GetCls2DA("itempropdef");

            result.PropertyName = ResolveDisplayName(
                ReadTableCell(
                    definitions,
                    result.PropertyID,
                    "name"));

            string subtypeTable = ReadTableCell(
                definitions,
                result.PropertyID,
                "subtyperesref");

            result.SubtypeName = String.Empty;

            if (!IsUndefined(subtypeTable))
            {
                string column = String.Equals(
                    subtypeTable,
                    "appearance",
                    StringComparison.OrdinalIgnoreCase)
                    ? "label"
                    : "name";

                string subtypeName = ReadTableCell(
                    GetCls2DA(subtypeTable),
                    result.SubtypeID,
                    column);

                result.SubtypeName = column == "label"
                    ? subtypeName
                    : ResolveDisplayName(subtypeName);
            }

            cls2DA costTable = GetCls2DA("iprp_costtable");

            result.CostTableName = ReadTableCell(
                costTable,
                result.CostTableID,
                "label");

            string costValueTable = ReadTableCell(
                costTable,
                result.CostTableID,
                "name");

            result.CostValueName = "n/a";

            if (!IsUndefined(costValueTable) &&
                !String.Equals(
                    costValueTable,
                    "IPRP_BASE1",
                    StringComparison.OrdinalIgnoreCase))
            {
                result.CostValueName = ResolveDisplayName(
                    ReadTableCell(
                        GetCls2DA(costValueTable),
                        result.CostValueID,
                        "name"));
            }

            string parameterName;
            string parameterValueName;

            ResolveParameter(
                result.Param1ID,
                result.Param1ValueID,
                out parameterName,
                out parameterValueName);

            result.Param1Name = parameterName;
            result.Param1ValueName = parameterValueName;

            ResolveParameter(
                result.Param2ID,
                result.Param2ValueID,
                out parameterName,
                out parameterValueName);

            result.Param2Name = parameterName;
            result.Param2ValueName = parameterValueName;

            result.UpgradeName = "n/a";

            if (result.HasUpgrade)
            {
                result.UpgradeName = ReadTableCell(
                    GetCls2DA("upgrade"),
                    result.UpgradeID,
                    "label").Replace("_", " ");
            }

            return result;
        }

        public void RefreshPropertyNames()
        {
            List<UTIItemProperty> resolved =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
                resolved.Add(ResolvePropertyNames(property));

            _properties.Clear();
            _properties.AddRange(resolved);

            RaiseEvent(PropertiesChanged);
        }

        public void RefreshPropertyNames(int index)
        {
            _properties[index] =
                ResolvePropertyNames(_properties[index]);

            RaiseEvent(PropertiesChanged);
        }

        #endregion

        #region Item Configuration System

        public void SetItemIdentity(
            string templateResRef,
            string tag,
            string localizedName)
        {
            if (!IsValidResRef(templateResRef))
                throw new ArgumentException("Invalid resource reference.");

            TemplateResRef = templateResRef;
            Tag = tag;
            LocalizedName = localizedName;
        }

        public void SetItemName(string name, int languageID)
        {
            NameLang = languageID;
            LocalizedName = name;
        }

        public void SetDescriptions(
            string unidentifiedDescription,
            string identifiedDescription)
        {
            UnidentifiedDescription = unidentifiedDescription;
            IdentifiedDescription = identifiedDescription;
        }

        public void SetUnidentifiedDescription(
            string description,
            int languageID)
        {
            UnidentDescLang = languageID;
            UnidentifiedDescription = description;
        }

        public void SetIdentifiedDescription(
            string description,
            int languageID)
        {
            IdentDescLang = languageID;
            IdentifiedDescription = description;
        }

        public void SetCosts(uint cost, uint additionalCost)
        {
            Cost = cost;
            AdditionalCost = additionalCost;
        }

        public void SetVariations(
            byte model,
            byte texture,
            byte body)
        {
            ModelVariation = model;
            TextureVariation = texture;
            BodyVariation = body;
        }

        public void IdentifyItem()
        {
            Identified = true;
        }

        public void UnidentifyItem()
        {
            Identified = false;
        }

        public void SetPlotItem(bool value)
        {
            Plot = value;
        }

        public void SetStolenItem(bool value)
        {
            Stolen = value;
        }

        public void SetStackSize(int quantity)
        {
            if (quantity < 1 || quantity > UInt16.MaxValue)
                throw new ArgumentOutOfRangeException("quantity");

            StackSize = (ushort)quantity;
        }

        public void SetCharges(int charges)
        {
            if (charges < 0 || charges > Byte.MaxValue)
                throw new ArgumentOutOfRangeException("charges");

            Charges = (byte)charges;
        }

        public void ClearDescriptions()
        {
            Description = String.Empty;
            IdentifiedDescription = String.Empty;
        }

        public void ClearComment()
        {
            Comment = String.Empty;
        }

        #endregion

        #region DataTable System

        public static DataTable BuildDataTable()
        {
            DataTable table = new DataTable("ItemProperties");

            string[] textColumns =
            {
                "Property",
                "Subtype",
                "CostTable",
                "CostValue",
                "Param1",
                "Param1Value",
                "Param2",
                "Param2Value",
                "Upgrade"
            };

            foreach (string column in textColumns)
            {
                DataColumn dataColumn =
                    table.Columns.Add(column, typeof(string));

                dataColumn.DefaultValue = String.Empty;
            }

            table.Columns.Add(
                "% Chance of Appearance",
                typeof(int)).DefaultValue = 100;

            string[] numericColumns =
            {
                "PropertyID",
                "SubtypeID",
                "CostTableID",
                "CostValueID",
                "Param1ID",
                "Param1ValueID",
                "Param2ID",
                "Param2ValueID",
                "UpgradeID"
            };

            foreach (string column in numericColumns)
            {
                table.Columns.Add(
                    column,
                    typeof(int)).DefaultValue = 0;
            }

            table.Columns["Param1ID"].DefaultValue = 255;
            table.Columns["Param2ID"].DefaultValue = -1;
            table.Columns["Param2ValueID"].DefaultValue = -1;
            table.Columns["UpgradeID"].DefaultValue = -1;

            return table;
        }

        public DataTable GetPropertiesDataTable()
        {
            DataTable table = BuildDataTable();

            foreach (UTIItemProperty property in _properties)
            {
                DataRow row = table.NewRow();

                row["Property"] = property.PropertyName;
                row["Subtype"] = property.SubtypeName;
                row["CostTable"] = property.CostTableName;
                row["CostValue"] = property.CostValueName;

                row["Param1"] = property.Param1Name;
                row["Param1Value"] = property.Param1ValueName;

                row["Param2"] = property.Param2Name;
                row["Param2Value"] = property.Param2ValueName;

                row["Upgrade"] = property.UpgradeName;

                row["% Chance of Appearance"] =
                    property.ChanceAppear;

                row["PropertyID"] = property.PropertyID;
                row["SubtypeID"] = property.SubtypeID;
                row["CostTableID"] = property.CostTableID;
                row["CostValueID"] = property.CostValueID;

                row["Param1ID"] = property.Param1ID;
                row["Param1ValueID"] = property.Param1ValueID;

                row["Param2ID"] = property.Param2ID;
                row["Param2ValueID"] = property.Param2ValueID;

                row["UpgradeID"] = property.UpgradeID;

                table.Rows.Add(row);
            }

            return table;
        }

        private static int ReadRowInteger(
            DataRow row,
            string column,
            int defaultValue)
        {
            if (!row.Table.Columns.Contains(column) ||
                row.IsNull(column))
            {
                return defaultValue;
            }

            string text = Convert.ToString(
                row[column],
                CultureInfo.InvariantCulture);

            if (String.IsNullOrWhiteSpace(text) ||
                String.Equals(
                    text,
                    "n/a",
                    StringComparison.OrdinalIgnoreCase))
            {
                return defaultValue;
            }

            int value;

            if (!Int32.TryParse(
                text,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out value))
            {
                throw new InvalidDataException(
                    "Invalid numeric value in column " + column);
            }

            return value;
        }

        private static string ReadRowString(
            DataRow row,
            string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row.IsNull(column))
            {
                return String.Empty;
            }

            return Convert.ToString(
                row[column],
                CultureInfo.InvariantCulture);
        }

        private static UTIItemProperty ReadPropertyRow(DataRow row)
        {
            UTIItemProperty property = new UTIItemProperty();

            property.PropertyID =
                ReadRowInteger(row, "PropertyID", -1);

            property.SubtypeID =
                ReadRowInteger(row, "SubtypeID", 0);

            property.CostTableID =
                ReadRowInteger(row, "CostTableID", 0);

            property.CostValueID =
                ReadRowInteger(row, "CostValueID", 0);

            property.Param1ID =
                ReadRowInteger(row, "Param1ID", 255);

            property.Param1ValueID =
                ReadRowInteger(row, "Param1ValueID", 0);

            property.Param2ID =
                ReadRowInteger(row, "Param2ID", -1);

            property.Param2ValueID =
                ReadRowInteger(row, "Param2ValueID", -1);

            property.UpgradeID =
                ReadRowInteger(row, "UpgradeID", -1);

            property.ChanceAppear =
                ReadRowInteger(row, "% Chance of Appearance", 100);

            property.PropertyName =
                ReadRowString(row, "Property");

            property.SubtypeName =
                ReadRowString(row, "Subtype");

            property.CostTableName =
                ReadRowString(row, "CostTable");

            property.CostValueName =
                ReadRowString(row, "CostValue");

            property.Param1Name =
                ReadRowString(row, "Param1");

            property.Param1ValueName =
                ReadRowString(row, "Param1Value");

            property.Param2Name =
                ReadRowString(row, "Param2");

            property.Param2ValueName =
                ReadRowString(row, "Param2Value");

            property.UpgradeName =
                ReadRowString(row, "Upgrade");

            property.Validate();

            return property;
        }

        public void LoadPropertiesDataTable(
            DataTable table,
            bool append)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            if (!table.Columns.Contains("PropertyID"))
            {
                throw new InvalidDataException(
                    "The table does not contain a PropertyID column.");
            }

            List<UTIItemProperty> imported =
                new List<UTIItemProperty>();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    imported.Add(ReadPropertyRow(row));
            }

            if (!append)
                _properties.Clear();

            _properties.AddRange(imported);

            NotifyPropertiesChanged();
        }

        public void LoadPropertiesDataTable(DataTable table)
        {
            LoadPropertiesDataTable(table, false);
        }

        #endregion

        #region XML System

        public void SavePropertiesXML(string filePath)
        {
            SavePropertiesXML(filePath, true);
        }

        public void SavePropertiesXML(
            string filePath,
            bool includeSchema)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                dataSet.Tables.Add(GetPropertiesDataTable());

                dataSet.WriteXml(
                    filePath,
                    includeSchema
                        ? XmlWriteMode.WriteSchema
                        : XmlWriteMode.IgnoreSchema);
            }
        }

        public void LoadPropertiesXML(string filePath)
        {
            LoadPropertiesXML(filePath, false);
        }

        public void LoadPropertiesXML(
            string filePath,
            bool append)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            XmlReaderSettings settings = new XmlReaderSettings();

            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.MaxCharactersInDocument = 16777216;

            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                using (XmlReader reader =
                    XmlReader.Create(filePath, settings))
                {
                    dataSet.ReadXml(reader);
                }

                DataTable propertyTable = null;

                foreach (DataTable table in dataSet.Tables)
                {
                    if (table.Columns.Contains("PropertyID"))
                    {
                        propertyTable = table;
                        break;
                    }
                }

                if (propertyTable == null)
                {
                    throw new InvalidDataException(
                        "No valid item property table was found.");
                }

                LoadPropertiesDataTable(propertyTable, append);
            }
        }

        public void AppendPropertiesXML(string filePath)
        {
            LoadPropertiesXML(filePath, true);
        }

        public string GetPropertiesXML()
        {
            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                dataSet.Tables.Add(GetPropertiesDataTable());

                using (StringWriter writer =
                    new StringWriter(CultureInfo.InvariantCulture))
                {
                    dataSet.WriteXml(
                        writer,
                        XmlWriteMode.WriteSchema);

                    return writer.ToString();
                }
            }
        }

        #endregion

        #region Change Tracking System

        public bool HasPropertyChanges
        {
            get
            {
                if (_properties.Count != _originalProperties.Count)
                    return true;

                for (int i = 0; i < _properties.Count; i++)
                {
                    if (!_properties[i].Matches(_originalProperties[i]))
                        return true;
                }

                return false;
            }
        }

        public bool HasLanguageChanges
        {
            get
            {
                return _nameLang != _originalNameLang ||
                       _unidentDescLang != _originalUnidentDescLang ||
                       _identDescLang != _originalIdentDescLang;
            }
        }

        public bool HasChanges
        {
            get
            {
                if (HasPropertyChanges || HasLanguageChanges)
                    return true;

                foreach (string fieldName in _values.Keys)
                {
                    if (IsFieldModified(fieldName))
                        return true;
                }

                return false;
            }
        }

        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (KeyValuePair<string, object> entry in _values)
                _originalValues.Add(entry.Key, entry.Value);

            _originalProperties.Clear();

            foreach (UTIItemProperty property in _properties)
                _originalProperties.Add(property.Clone());

            _originalNameLang = _nameLang;
            _originalUnidentDescLang = _unidentDescLang;
            _originalIdentDescLang = _identDescLang;
        }

        public bool IsFieldModified(string fieldName)
        {
            object current;
            object original;

            if (!_values.TryGetValue(fieldName, out current))
                return false;

            if (!_originalValues.TryGetValue(fieldName, out original))
                return true;

            return !Object.Equals(current, original);
        }

        public string[] GetModifiedFields()
        {
            List<string> fields = new List<string>();

            foreach (string fieldName in _values.Keys)
            {
                if (IsFieldModified(fieldName))
                    fields.Add(fieldName);
            }

            if (HasPropertyChanges)
                fields.Add(PropertiesListName);

            if (HasLanguageChanges)
                fields.Add("LocalizedStringLanguages");

            return fields.ToArray();
        }

        public object GetOriginalFieldValue(string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(fieldName, out value))
                throw new ArgumentException("Unknown field.", "fieldName");

            return value;
        }

        public void ResetField(string fieldName)
        {
            SetValue(
                fieldName,
                GetOriginalFieldValue(fieldName));
        }

        public void ResetProperties()
        {
            _properties.Clear();

            foreach (UTIItemProperty property in _originalProperties)
                _properties.Add(property.Clone());

            NotifyPropertiesChanged();
        }

        public void ResetChanges()
        {
            _values.Clear();

            foreach (KeyValuePair<string, object> entry in _originalValues)
                _values.Add(entry.Key, entry.Value);

            _properties.Clear();

            foreach (UTIItemProperty property in _originalProperties)
                _properties.Add(property.Clone());

            _nameLang = _originalNameLang;
            _unidentDescLang = _originalUnidentDescLang;
            _identDescLang = _originalIdentDescLang;

            RaiseEvent(PropertiesChanged);
            RaiseEvent(ChangesReset);
            RaiseEvent(ItemChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        public static bool IsValidResRef(string value)
        {
            if (String.IsNullOrWhiteSpace(value) ||
                value.Length > MaximumResRefLength)
            {
                return false;
            }

            foreach (char character in value)
            {
                bool valid =
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!valid)
                    return false;
            }

            return true;
        }

        public List<string> GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (!IsValidResRef(TemplateResRef))
                errors.Add("TemplateResRef is invalid.");

            if (!IsBaseItemValid)
                errors.Add("BaseItem is outside the available range.");

            if (StackSize == 0)
                errors.Add("StackSize must be greater than zero.");

            for (int i = 0; i < _properties.Count; i++)
            {
                List<string> propertyErrors =
                    _properties[i].GetValidationErrors();

                foreach (string error in propertyErrors)
                {
                    errors.Add(
                        "Property " + i.ToString() + ": " + error);
                }
            }

            return errors;
        }

        public List<string> GetValidationWarnings()
        {
            List<string> warnings = new List<string>();

            if (!HasBaseItemTable)
                warnings.Add("Base item definitions have not been loaded.");

            if (!HasTalkTable)
                warnings.Add("No dialog.tlk has been supplied.");

            if (!HasTag)
                warnings.Add("The item has no tag.");

            if (!HasName)
                warnings.Add("The item has no resolved localized name.");

            if (IsKotor1 && HasUpgradeLevel)
                warnings.Add("UpgradeLevel exists in a KotOR I resource.");

            return warnings;
        }

        public bool IsValid
        {
            get { return GetValidationErrors().Count == 0; }
        }

        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

        public bool ValidateItem()
        {
            return IsValid;
        }

        public void Validate()
        {
            List<string> errors = GetValidationErrors();

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors.ToArray()));
            }
        }

        public string GetValidationInformation()
        {
            StringBuilder builder = new StringBuilder();

            List<string> errors = GetValidationErrors();
            List<string> warnings = GetValidationWarnings();

            builder.AppendLine(
                errors.Count == 0
                    ? "Item validation passed."
                    : "Item validation failed.");

            foreach (string error in errors)
                builder.AppendLine("ERROR: " + error);

            foreach (string warning in warnings)
                builder.AppendLine("WARNING: " + warning);

            return builder.ToString();
        }

        #endregion

        #region GFF System

        public bool HasGFFField(string fieldName)
        {
            return _uti.VerifyNodeExists(fieldName);
        }

        private void WriteField(
            string fieldName,
            GFFField fieldType,
            object value)
        {
            if (_uti.VerifyNodeExists(fieldName))
            {
                _uti.SetNodeValue(fieldName, value);
            }
            else
            {
                _uti.AddFieldToStruct(
                    String.Empty,
                    fieldName,
                    (int)fieldType,
                    value);
            }
        }

        private void WriteModifiedField(
            string fieldName,
            GFFField fieldType,
            object value,
            bool optional)
        {
            bool exists = HasGFFField(fieldName);

            if (optional && !exists && !IsFieldModified(fieldName))
                return;

            if (!exists || IsFieldModified(fieldName))
                WriteField(fieldName, fieldType, value);
        }

        private void WriteLocalizedField(
            string fieldName,
            string value,
            int languageID,
            bool languageChanged)
        {
            if (!HasGFFField(fieldName))
            {
                WriteField(
                    fieldName,
                    GFFField.GFF_CExoLocString,
                    new GFFExoLocString(value, languageID));

                return;
            }

            if (!IsFieldModified(fieldName) && !languageChanged)
                return;

            GFFExoLocString existing =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (existing == null)
            {
                throw new InvalidDataException(
                    "Invalid localized string field: " + fieldName);
            }

            List<object> substrings = new List<object>();

            if (existing.subStringArr != null)
            {
                foreach (object entry in existing.subStringArr)
                {
                    if (entry != null)
                        substrings.Add(entry);
                }
            }

            GFFExoLocSubString replacement =
                new GFFExoLocSubString();

            replacement.StringID = languageID;
            replacement.value = value ?? String.Empty;

            replacement.StringLength =
                Encoding.GetEncoding(1252).GetByteCount(
                    replacement.value);

            bool replaced = false;

            for (int i = 0; i < substrings.Count; i++)
            {
                GFFExoLocSubString substring =
                    substrings[i] as GFFExoLocSubString;

                if (substring != null &&
                    substring.StringID == languageID)
                {
                    substrings[i] = replacement;
                    replaced = true;
                    break;
                }
            }

            if (!replaced)
                substrings.Add(replacement);

            int size = 8;

            foreach (object entry in substrings)
            {
                GFFExoLocSubString substring =
                    entry as GFFExoLocSubString;

                if (substring == null)
                {
                    throw new InvalidDataException(
                        "Invalid localized substring.");
                }

                size = checked(
                    size + 8 +
                    Encoding.GetEncoding(1252).GetByteCount(
                        substring.value ?? String.Empty));
            }

            existing.StringRef = -1;
            existing.StringCount = substrings.Count;
            existing.subStringArr = substrings.ToArray();
            existing.size = size;

            _uti.SetNodeValue(fieldName, existing);
        }

        private void WriteProperties()
        {
            if (!HasPropertyChanges && HasPropertiesList)
                return;

            List<GFF_Struct> structures = new List<GFF_Struct>();

            foreach (UTIItemProperty property in _properties)
                structures.Add(property.BuildGFFStructure());

            if (!HasPropertiesList)
            {
                _uti.CreateList(
                    String.Empty,
                    PropertiesListName);
            }
            else
            {
                _uti.ClearListElements(PropertiesListName);
            }

            foreach (GFF_Struct structure in structures)
            {
                _uti.AddListElement(
                    PropertiesListName,
                    structure);
            }
        }

        private void SetGFFNodeValues()
        {
            Validate();

            WriteModifiedField(
                "TemplateResRef",
                GFFField.GFF_CResRef,
                TemplateResRef,
                false);

            WriteModifiedField(
                "Tag",
                GFFField.GFF_CExoString,
                Tag,
                false);

            WriteModifiedField(
                "BaseItem",
                GFFField.GFF_int,
                BaseItem,
                false);

            WriteModifiedField(
                "Cost",
                GFFField.GFF_dword,
                Cost,
                false);

            WriteModifiedField(
                "AddCost",
                GFFField.GFF_dword,
                AdditionalCost,
                false);

            WriteModifiedField(
                "ModelVariation",
                GFFField.GFF_byte,
                ModelVariation,
                true);

            WriteModifiedField(
                "TextureVar",
                GFFField.GFF_byte,
                TextureVariation,
                true);

            WriteModifiedField(
                "BodyVariation",
                GFFField.GFF_byte,
                BodyVariation,
                true);

            WriteModifiedField(
                "UpgradeLevel",
                GFFField.GFF_byte,
                UpgradeLevel,
                true);

            WriteModifiedField(
                "Charges",
                GFFField.GFF_byte,
                Charges,
                false);

            WriteModifiedField(
                "StackSize",
                GFFField.GFF_word,
                StackSize,
                false);

            WriteModifiedField(
                "PaletteID",
                GFFField.GFF_byte,
                PaletteID,
                false);

            WriteModifiedField(
                "Plot",
                GFFField.GFF_byte,
                (byte)(Plot ? 1 : 0),
                false);

            WriteModifiedField(
                "Stolen",
                GFFField.GFF_byte,
                (byte)(Stolen ? 1 : 0),
                false);

            WriteModifiedField(
                "Identified",
                GFFField.GFF_byte,
                (byte)(Identified ? 1 : 0),
                false);

            WriteModifiedField(
                "Comment",
                GFFField.GFF_CExoString,
                Comment,
                false);

            WriteLocalizedField(
                "LocalizedName",
                LocalizedName,
                _nameLang,
                _nameLang != _originalNameLang);

            WriteLocalizedField(
                "Description",
                Description,
                _unidentDescLang,
                _unidentDescLang != _originalUnidentDescLang);

            WriteLocalizedField(
                "DescIdentified",
                IdentifiedDescription,
                _identDescLang,
                _identDescLang != _originalIdentDescLang);

            WriteProperties();
        }

        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        public clsUTI BuildResource()
        {
            ApplyChanges();

            return _uti;
        }

        #endregion

        #region File Configuration System

        public void SetEditingFilePath(string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            _editingFilePath = Path.GetFullPath(filePath);
        }

        public void SetDirectEditMode(bool enabled)
        {
            if (enabled && !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "Direct editing requires an editing path.");
            }

            _isDirectEdit = enabled;
        }

        public void SetDirectEditMode(string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;
            _isDirectEdit = false;
        }

        #endregion

        #region Saving System

        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No editing file path has been specified.");
            }

            Save(_editingFilePath, true);
        }

        public void Save(string filePath)
        {
            Save(filePath, true);
        }

        public void Save(string filePath, bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The output file must use the .uti extension.");
            }

            string directory = Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(directory);

            if (File.Exists(fullPath) && !overwrite)
                throw new IOException("The output file already exists.");

            Validate();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _uti.WriteFile(
                    temporaryPath,
                    ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The output file already exists.");
                    }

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

                _editingFilePath = fullPath;

                CaptureOriginalValues();
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }

            RaiseEvent(ItemSaved);
        }

        public void SaveAs(string filePath)
        {
            Save(filePath, false);
        }

        public void SaveAs(string filePath, bool overwrite)
        {
            Save(filePath, overwrite);
        }

        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("A directory is required.");

            string filePath = Path.Combine(
                directory,
                SuggestedFileName);

            Save(filePath, overwrite);

            return Path.GetFullPath(filePath);
        }

        #endregion

        #region Information System

        public string GetEditorTitle()
        {
            return "Item Editor - " + GameName;
        }

        public string GetEditorTitle(string name)
        {
            return "Item Editor - " + name;
        }

        public string GetPropertyInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Item Properties");
            builder.AppendLine(
                "Property Count: " + PropertyCount.ToString());

            for (int i = 0; i < _properties.Count; i++)
            {
                builder.AppendLine();
                builder.AppendLine(
                    "Property Index: " + i.ToString());

                builder.AppendLine(
                    _properties[i].GetInformation());
            }

            return builder.ToString();
        }

        public string GetItemInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Odyssey UTI Item Editor");
            builder.AppendLine("Game: " + GameName);
            builder.AppendLine("Name: " + DisplayName);
            builder.AppendLine("ResRef: " + TemplateResRef);
            builder.AppendLine("Tag: " + Tag);

            builder.AppendLine(
                "Base Item: " + BaseItemName);

            builder.AppendLine(
                "Base Item ID: " + BaseItem.ToString());

            builder.AppendLine("Cost: " + Cost.ToString());

            builder.AppendLine(
                "Additional Cost: " + AdditionalCost.ToString());

            builder.AppendLine(
                "Total Cost: " + TotalCost.ToString());

            builder.AppendLine(
                "Stack Size: " + StackSize.ToString());

            builder.AppendLine(
                "Charges: " + Charges.ToString());

            builder.AppendLine(
                "Model Variation: " + ModelVariation.ToString());

            builder.AppendLine(
                "Texture Variation: " + TextureVariation.ToString());

            builder.AppendLine(
                "Body Variation: " + BodyVariation.ToString());

            builder.AppendLine(
                "Upgrade Level: " + UpgradeLevel.ToString());

            builder.AppendLine(
                "Palette ID: " + PaletteID.ToString());

            builder.AppendLine("Plot: " + Plot.ToString());
            builder.AppendLine("Stolen: " + Stolen.ToString());
            builder.AppendLine("Identified: " + Identified.ToString());

            builder.AppendLine(
                "Properties: " + PropertyCount.ToString());

            builder.AppendLine(
                "Upgraded Properties: " +
                UpgradedPropertyCount.ToString());

            builder.AppendLine(
                "Modified: " + HasChanges.ToString());

            builder.AppendLine(
                "Editing Path: " + EditingFilePath);

            builder.AppendLine();
            builder.AppendLine("Unidentified Description:");
            builder.AppendLine(UnidentifiedDescription);

            builder.AppendLine();
            builder.AppendLine("Identified Description:");
            builder.AppendLine(IdentifiedDescription);

            builder.AppendLine();
            builder.AppendLine("Comment:");
            builder.AppendLine(Comment);

            return builder.ToString();
        }

        public string GetInformation()
        {
            return GetItemInformation() +
                   Environment.NewLine +
                   GetPropertyInformation();
        }

        public string GetGFFInformation()
        {
            return _uti.ToString();
        }

        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
                Encoding.UTF8);
        }

        public void ExportPropertyInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetPropertyInformation(),
                Encoding.UTF8);
        }

        public void ExportGFFInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetItemInformation();
        }

        #endregion
    }
}