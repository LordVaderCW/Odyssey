using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    public sealed class clsItemPropertyEditor
    {
        #region Constants

        public const int NoSelection = -1;
        public const int DefaultCostTable = 0;
        public const int DefaultUpgrade = -1;

        public const string UndefinedValue = "****";

        #endregion

        #region Backing Fields

        private readonly int _kotorVersionIndex;

        private readonly Func<string, byte[]> _resourceLoader;

        private readonly clsDialogTlk _dialogTlk;

        private readonly Dictionary<string, cls2DA> _tableCache;

        private cls2DA _itempropdef;
        private cls2DA _iprpCostTable;
        private cls2DA _iprpParamTable;
        private cls2DA _upgradeTable;
        private cls2DA _subtypeTable;

        private readonly List<ItemPropertyOption> _properties;
        private readonly List<ItemPropertyOption> _subtypes;
        private readonly List<ItemPropertyOption> _costValues;
        private readonly List<ItemPropertyOption> _param1Values;
        private readonly List<ItemPropertyOption> _param2Values;
        private readonly List<ItemPropertyOption> _upgrades;

        private int _propertyID = NoSelection;
        private int _subtypeID = NoSelection;
        private int _costTableID = DefaultCostTable;
        private int _costTableValue = NoSelection;

        private int _param1ID = NoSelection;
        private int _param1Value = NoSelection;

        private int _param2ID = NoSelection;
        private int _param2Value = NoSelection;

        private int _upgradeID = DefaultUpgrade;

        private bool _hasPropertyParam1;
        private bool _requiresSubtype;
        private bool _requiresCostValue;
        private bool _requiresParam1;
        private bool _requiresParam2;

        private string _costTableName = "None";
        private string _subtypeResRef = string.Empty;
        private string _costTableResRef = string.Empty;
        private string _param1TableResRef = string.Empty;
        private string _param2TableResRef = string.Empty;

        private string _subtypeDescription = "None";
        private string _param1Description = "None";
        private string _param2Description = "None";

        #endregion

        #region Events

        public event EventHandler PropertyChanged;

        public event EventHandler SubtypeChanged;

        public event EventHandler SelectionChanged;

        public event EventHandler TablesLoaded;

        #endregion

        #region Constructors

        public clsItemPropertyEditor(
            int kotorVersionIndex,
            Func<string, byte[]> resourceLoader)
            : this(
                kotorVersionIndex,
                resourceLoader,
                null)
        {
        }

        public clsItemPropertyEditor(
            int kotorVersionIndex,
            Func<string, byte[]> resourceLoader,
            clsDialogTlk dialogTlk)
        {
            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (resourceLoader == null)
            {
                throw new ArgumentNullException(
                    "resourceLoader");
            }

            _kotorVersionIndex = kotorVersionIndex;
            _resourceLoader = resourceLoader;
            _dialogTlk = dialogTlk;

            _tableCache =
                new Dictionary<string, cls2DA>(
                    StringComparer.OrdinalIgnoreCase);

            _properties = new List<ItemPropertyOption>();
            _subtypes = new List<ItemPropertyOption>();
            _costValues = new List<ItemPropertyOption>();
            _param1Values = new List<ItemPropertyOption>();
            _param2Values = new List<ItemPropertyOption>();
            _upgrades = new List<ItemPropertyOption>();

            Load2DAs();
        }

        public clsItemPropertyEditor(
            int kotorVersionIndex,
            Func<string, byte[]> resourceLoader,
            clsDialogTlk dialogTlk,
            ItemPropertySelection selection)
            : this(
                kotorVersionIndex,
                resourceLoader,
                dialogTlk)
        {
            LoadSelection(selection);
        }

        #endregion

        #region Game Properties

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

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        #endregion

        #region Table Properties

        public cls2DA ItemPropertyDefinitions
        {
            get { return _itempropdef; }
        }

        public cls2DA CostTableDefinitions
        {
            get { return _iprpCostTable; }
        }

        public cls2DA ParameterTableDefinitions
        {
            get { return _iprpParamTable; }
        }

        public cls2DA UpgradeDefinitions
        {
            get { return _upgradeTable; }
        }

        public cls2DA CurrentSubtypeTable
        {
            get { return _subtypeTable; }
        }

        public int CachedTableCount
        {
            get { return _tableCache.Count; }
        }

        #endregion

        #region Selection Properties

        public int PropertyID
        {
            get { return _propertyID; }
        }

        public int SubtypeID
        {
            get { return _subtypeID; }
        }

        public int CostTableID
        {
            get { return _costTableID; }
        }

        public int CostTableValue
        {
            get { return _costTableValue; }
        }

        public int CostValue
        {
            get
            {
                if (_requiresCostValue)
                {
                    return _costTableValue;
                }

                if (_requiresSubtype)
                {
                    return _subtypeID;
                }

                return 0;
            }
        }

        public int Param1ID
        {
            get { return _param1ID; }
        }

        public int Param1Value
        {
            get { return _param1Value; }
        }

        public int Param2ID
        {
            get { return _param2ID; }
        }

        public int Param2Value
        {
            get { return _param2Value; }
        }

        public int UpgradeID
        {
            get { return _upgradeID; }
        }

        public bool HasSelectedProperty
        {
            get { return _propertyID >= 0; }
        }

        public bool HasSelectedSubtype
        {
            get { return _subtypeID >= 0; }
        }

        public bool HasPropertyLevelParam1
        {
            get { return _hasPropertyParam1; }
        }

        public bool RequiresSubtype
        {
            get { return _requiresSubtype; }
        }

        public bool RequiresCostValue
        {
            get { return _requiresCostValue; }
        }

        public bool RequiresParam1
        {
            get { return _requiresParam1; }
        }

        public bool RequiresParam2
        {
            get { return _requiresParam2; }
        }

        public bool HasUpgrade
        {
            get { return _upgradeID >= 0; }
        }

        public bool HasCostTable
        {
            get { return _costTableID > 0; }
        }

        public bool UsesSubtypeAsCostValue
        {
            get
            {
                return _requiresSubtype &&
                    !_requiresCostValue;
            }
        }

        public bool IsValid
        {
            get { return ValidateSelection(); }
        }

        #endregion

        #region Description Properties

        public string PropertyName
        {
            get
            {
                return GetOptionName(
                    _properties,
                    _propertyID);
            }
        }

        public string SubtypeName
        {
            get
            {
                return GetOptionName(
                    _subtypes,
                    _subtypeID);
            }
        }

        public string CostTableName
        {
            get { return _costTableName; }
        }

        public string CostValueName
        {
            get
            {
                if (UsesSubtypeAsCostValue)
                {
                    return SubtypeName;
                }

                return GetOptionName(
                    _costValues,
                    _costTableValue);
            }
        }

        public string Param1Name
        {
            get
            {
                return GetOptionName(
                    _param1Values,
                    _param1Value);
            }
        }

        public string Param2Name
        {
            get
            {
                return GetOptionName(
                    _param2Values,
                    _param2Value);
            }
        }

        public string UpgradeName
        {
            get
            {
                return GetOptionName(
                    _upgrades,
                    _upgradeID);
            }
        }

        public string SubtypeDescription
        {
            get { return _subtypeDescription; }
        }

        public string Param1Desc
        {
            get { return _param1Description; }
        }

        public string Param2Desc
        {
            get { return _param2Description; }
        }

        public string SubtypeResRef
        {
            get { return _subtypeResRef; }
        }

        public string CostTableResRef
        {
            get { return _costTableResRef; }
        }

        public string Param1TableResRef
        {
            get { return _param1TableResRef; }
        }

        public string Param2TableResRef
        {
            get { return _param2TableResRef; }
        }

        #endregion

        #region Option Collection Properties

        public IList<ItemPropertyOption> Properties
        {
            get { return _properties.AsReadOnly(); }
        }

        public IList<ItemPropertyOption> Subtypes
        {
            get { return _subtypes.AsReadOnly(); }
        }

        public IList<ItemPropertyOption> CostValues
        {
            get { return _costValues.AsReadOnly(); }
        }

        public IList<ItemPropertyOption> Param1Values
        {
            get { return _param1Values.AsReadOnly(); }
        }

        public IList<ItemPropertyOption> Param2Values
        {
            get { return _param2Values.AsReadOnly(); }
        }

        public IList<ItemPropertyOption> Upgrades
        {
            get { return _upgrades.AsReadOnly(); }
        }

        public int PropertyCount
        {
            get { return _properties.Count; }
        }

        public int SubtypeCount
        {
            get { return _subtypes.Count; }
        }

        public int CostValueCount
        {
            get { return _costValues.Count; }
        }

        public int Param1ValueCount
        {
            get { return _param1Values.Count; }
        }

        public int Param2ValueCount
        {
            get { return _param2Values.Count; }
        }

        public int UpgradeCount
        {
            get { return _upgrades.Count; }
        }

        #endregion

        #region 2DA Loading System

        public cls2DA ReadCls2DA(string twoDAName)
        {
            string resourceName =
                NormalizeTableName(twoDAName);

            cls2DA table;

            if (_tableCache.TryGetValue(
                resourceName,
                out table))
            {
                return table;
            }

            byte[] data =
                _resourceLoader(resourceName);

            if (data == null || data.Length == 0)
            {
                throw new FileNotFoundException(
                    "The required 2DA resource was not found.",
                    resourceName + ".2da");
            }

            table = new cls2DA(data);

            _tableCache.Add(
                resourceName,
                table);

            return table;
        }

        public void Load2DAs()
        {
            cls2DA propertyDefinitions =
                ReadCls2DA("itempropdef");

            cls2DA costDefinitions =
                ReadCls2DA("iprp_costtable");

            cls2DA parameterDefinitions =
                ReadCls2DA("iprp_paramtable");

            cls2DA upgradeDefinitions =
                ReadCls2DA("upgrade");

            List<ItemPropertyOption> propertyOptions =
                BuildOptions(
                    propertyDefinitions,
                    "name",
                    true);

            List<ItemPropertyOption> upgradeOptions =
                BuildOptions(
                    upgradeDefinitions,
                    "label",
                    false);

            _itempropdef = propertyDefinitions;
            _iprpCostTable = costDefinitions;
            _iprpParamTable = parameterDefinitions;
            _upgradeTable = upgradeDefinitions;

            _properties.Clear();
            _properties.AddRange(propertyOptions);

            _upgrades.Clear();

            _upgrades.Add(
                new ItemPropertyOption(
                    DefaultUpgrade,
                    "(None - default)",
                    string.Empty));

            _upgrades.AddRange(upgradeOptions);

            ResetSelectionState();

            RaiseEvent(TablesLoaded);
            RaiseEvent(SelectionChanged);
        }

        public void Reload2DAs()
        {
            _tableCache.Clear();

            Load2DAs();
        }

        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName));
        }

        public string[] GetCachedTableNames()
        {
            string[] names =
                new string[_tableCache.Count];

            _tableCache.Keys.CopyTo(names, 0);

            Array.Sort(
                names,
                StringComparer.OrdinalIgnoreCase);

            return names;
        }

        public static string NormalizeTableName(
            string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
            {
                throw new ArgumentException(
                    "A 2DA resource name is required.",
                    "tableName");
            }

            string name = tableName.Trim();

            if (name.EndsWith(
                ".2da",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(
                    0,
                    name.Length - 4);
            }

            if (name.Length == 0 ||
                name.Length > 16)
            {
                throw new ArgumentException(
                    "Invalid 2DA resource name length.",
                    "tableName");
            }

            foreach (char character in name)
            {
                bool valid =
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!valid)
                {
                    throw new ArgumentException(
                        "Invalid 2DA resource name.",
                        "tableName");
                }
            }

            return name.ToLowerInvariant();
        }

        #endregion

        #region 2DA Utility System

        public static bool IsUndefinedValue(
            string value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                string.Equals(
                    value.Trim(),
                    UndefinedValue,
                    StringComparison.Ordinal);
        }

        public static bool HasColumn(
            cls2DA table,
            string columnName)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            if (string.IsNullOrWhiteSpace(columnName))
            {
                return false;
            }

            foreach (string name in table.ColNames)
            {
                if (string.Equals(
                    name,
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string ResolveColumnName(
            cls2DA table,
            string columnName)
        {
            foreach (string name in table.ColNames)
            {
                if (string.Equals(
                    name,
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return name;
                }
            }

            return null;
        }

        public static string ReadTableValue(
            cls2DA table,
            int rowIndex,
            string columnName)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            if (rowIndex < 0 ||
                rowIndex >= table.RowCount)
            {
                throw new ArgumentOutOfRangeException(
                    "rowIndex");
            }

            string actualColumn =
                ResolveColumnName(
                    table,
                    columnName);

            if (actualColumn == null)
            {
                throw new InvalidDataException(
                    "The 2DA column does not exist: " +
                    columnName);
            }

            return table.GetIndiceData(
                rowIndex,
                actualColumn);
        }

        private static string ReadOptionalTableValue(
            cls2DA table,
            int rowIndex,
            string columnName)
        {
            if (!HasColumn(table, columnName))
            {
                return UndefinedValue;
            }

            return ReadTableValue(
                table,
                rowIndex,
                columnName);
        }

        private static int ParseTableReference(
            string value,
            int defaultValue)
        {
            if (IsUndefinedValue(value))
            {
                return defaultValue;
            }

            int result;

            if (!int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out result) ||
                result < 0)
            {
                throw new InvalidDataException(
                    "Invalid 2DA table reference: " +
                    value);
            }

            return result;
        }

        public string ResolveDisplayName(
            string value,
            bool useTalkTable)
        {
            if (IsUndefinedValue(value))
            {
                return UndefinedValue;
            }

            if (!useTalkTable ||
                _dialogTlk == null)
            {
                return value;
            }

            int stringReference;

            if (!int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out stringReference) ||
                stringReference < 0)
            {
                return value;
            }

            string resolved =
                _dialogTlk.GetString(stringReference);

            if (string.IsNullOrWhiteSpace(resolved))
            {
                return value;
            }

            return resolved;
        }

        public List<ItemPropertyOption> BuildOptions(
            cls2DA table,
            string columnName,
            bool useTalkTable)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            if (!HasColumn(table, columnName))
            {
                throw new InvalidDataException(
                    "The required 2DA column is missing: " +
                    columnName);
            }

            List<ItemPropertyOption> options =
                new List<ItemPropertyOption>();

            for (int row = 0;
                row < table.RowCount;
                row++)
            {
                string rawValue =
                    ReadTableValue(
                        table,
                        row,
                        columnName);

                string name =
                    ResolveDisplayName(
                        rawValue,
                        useTalkTable);

                options.Add(
                    new ItemPropertyOption(
                        row,
                        name,
                        rawValue));
            }

            return options;
        }

        #endregion

        #region Option Lookup System

        private static ItemPropertyOption FindOption(
            IList<ItemPropertyOption> options,
            int id)
        {
            foreach (ItemPropertyOption option in options)
            {
                if (option.ID == id)
                {
                    return option;
                }
            }

            return null;
        }

        private static ItemPropertyOption FindOption(
            IList<ItemPropertyOption> options,
            string name)
        {
            foreach (ItemPropertyOption option in options)
            {
                if (string.Equals(
                    option.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return option;
                }
            }

            return null;
        }

        private static string GetOptionName(
            IList<ItemPropertyOption> options,
            int id)
        {
            ItemPropertyOption option =
                FindOption(options, id);

            return option == null
                ? string.Empty
                : option.Name;
        }

        private static bool ContainsValidOption(
            IList<ItemPropertyOption> options,
            int id)
        {
            ItemPropertyOption option =
                FindOption(options, id);

            return option != null &&
                !option.IsUndefined;
        }

        private static void ValidateOption(
            IList<ItemPropertyOption> options,
            int id,
            string parameterName)
        {
            if (!ContainsValidOption(options, id))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "The selected option does not exist " +
                    "or is undefined.");
            }
        }

        public ItemPropertyOption GetProperty(int id)
        {
            return FindOption(_properties, id);
        }

        public ItemPropertyOption GetProperty(string name)
        {
            return FindOption(_properties, name);
        }

        public ItemPropertyOption GetSubtype(int id)
        {
            return FindOption(_subtypes, id);
        }

        public ItemPropertyOption GetCostValue(int id)
        {
            return FindOption(_costValues, id);
        }

        public ItemPropertyOption GetParam1Value(int id)
        {
            return FindOption(_param1Values, id);
        }

        public ItemPropertyOption GetParam2Value(int id)
        {
            return FindOption(_param2Values, id);
        }

        public ItemPropertyOption GetUpgrade(int id)
        {
            return FindOption(_upgrades, id);
        }

        public bool ContainsProperty(int id)
        {
            return ContainsValidOption(
                _properties,
                id);
        }

        public List<ItemPropertyOption> SearchProperties(
            string searchText)
        {
            List<ItemPropertyOption> results =
                new List<ItemPropertyOption>();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                results.AddRange(_properties);

                return results;
            }

            foreach (ItemPropertyOption option in _properties)
            {
                if (option.Name.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(option);
                }
            }

            return results;
        }

        #endregion

        #region Property Selection System

        public void SelectProperty(string propertyName)
        {
            ItemPropertyOption option =
                GetProperty(propertyName);

            if (option == null)
            {
                throw new ArgumentException(
                    "The item property was not found.",
                    "propertyName");
            }

            SelectProperty(option.ID);
        }

        public void SelectProperty(int propertyID)
        {
            ValidateOption(
                _properties,
                propertyID,
                "propertyID");

            ResetSelectionState();

            try
            {
                _propertyID = propertyID;

                string subtypeReference =
                    ReadOptionalTableValue(
                        _itempropdef,
                        propertyID,
                        "subtyperesref");

                string costReference =
                    ReadOptionalTableValue(
                        _itempropdef,
                        propertyID,
                        "costtableresref");

                string param1Reference =
                    ReadOptionalTableValue(
                        _itempropdef,
                        propertyID,
                        "param1resref");

                string param2Reference =
                    ReadOptionalTableValue(
                        _itempropdef,
                        propertyID,
                        "param2resref");

                ConfigureSubtype(subtypeReference);

                ConfigureCostTable(costReference);

                _hasPropertyParam1 =
                    !IsUndefinedValue(param1Reference);

                ConfigureParameter(
                    1,
                    param1Reference);

                ConfigureParameter(
                    2,
                    param2Reference);

                _upgradeID = DefaultUpgrade;
            }
            catch
            {
                ResetSelectionState();

                throw;
            }

            RaiseEvent(PropertyChanged);
            RaiseEvent(SelectionChanged);
        }

        private void ConfigureSubtype(
            string subtypeReference)
        {
            _subtypes.Clear();
            _subtypeID = NoSelection;
            _subtypeTable = null;
            _subtypeResRef = string.Empty;
            _subtypeDescription = "None";
            _requiresSubtype = false;

            if (IsUndefinedValue(subtypeReference))
            {
                return;
            }

            cls2DA table =
                ReadCls2DA(subtypeReference);

            bool isAppearance =
                string.Equals(
                    subtypeReference,
                    "appearance",
                    StringComparison.OrdinalIgnoreCase);

            List<ItemPropertyOption> options =
                BuildOptions(
                    table,
                    isAppearance ? "label" : "name",
                    !isAppearance);

            _subtypeTable = table;
            _subtypeResRef = subtypeReference;

            _subtypeDescription =
                FormatTableDescription(
                    subtypeReference);

            _subtypes.AddRange(options);
            _requiresSubtype = true;
        }

        private void ConfigureCostTable(
            string costReference)
        {
            _costValues.Clear();

            _costTableID =
                ParseTableReference(
                    costReference,
                    DefaultCostTable);

            _costTableValue = NoSelection;
            _costTableName = "None";
            _costTableResRef = string.Empty;
            _requiresCostValue = false;

            if (_costTableID == DefaultCostTable)
            {
                return;
            }

            string tableName =
                ReadTableValue(
                    _iprpCostTable,
                    _costTableID,
                    "name");

            if (IsUndefinedValue(tableName))
            {
                throw new InvalidDataException(
                    "The item property references an " +
                    "undefined cost table.");
            }

            cls2DA table =
                ReadCls2DA(tableName);

            List<ItemPropertyOption> options =
                BuildOptions(
                    table,
                    "name",
                    true);

            _costTableName =
                ReadTableValue(
                    _iprpCostTable,
                    _costTableID,
                    "label");

            _costTableResRef = tableName;

            _costValues.AddRange(options);

            _requiresCostValue = true;
        }

        #endregion

        #region Subtype Selection System

        public void SelectSubtype(int subtypeID)
        {
            EnsurePropertySelected();

            if (!_requiresSubtype ||
                _subtypeTable == null)
            {
                throw new InvalidOperationException(
                    "The selected property does not " +
                    "require a subtype.");
            }

            ValidateOption(
                _subtypes,
                subtypeID,
                "subtypeID");

            string propertyParam1 =
                ReadOptionalTableValue(
                    _itempropdef,
                    _propertyID,
                    "param1resref");

            string propertyParam2 =
                ReadOptionalTableValue(
                    _itempropdef,
                    _propertyID,
                    "param2resref");

            string param1Reference =
                _hasPropertyParam1
                    ? propertyParam1
                    : ReadOptionalTableValue(
                        _subtypeTable,
                        subtypeID,
                        "param1resref");

            string param2Reference =
                !IsUndefinedValue(propertyParam2)
                    ? propertyParam2
                    : ReadOptionalTableValue(
                        _subtypeTable,
                        subtypeID,
                        "param2resref");

            int previousParam1ID = _param1ID;
            int previousParam1Value = _param1Value;

            int previousParam2ID = _param2ID;
            int previousParam2Value = _param2Value;

            try
            {
                ConfigureParameter(
                    1,
                    param1Reference);

                ConfigureParameter(
                    2,
                    param2Reference);

                _subtypeID = subtypeID;

                if (_param1ID == previousParam1ID &&
                    ContainsValidOption(
                        _param1Values,
                        previousParam1Value))
                {
                    _param1Value = previousParam1Value;
                }

                if (_param2ID == previousParam2ID &&
                    ContainsValidOption(
                        _param2Values,
                        previousParam2Value))
                {
                    _param2Value = previousParam2Value;
                }
            }
            catch
            {
                _subtypeID = NoSelection;

                ClearParameter(1);
                ClearParameter(2);

                throw;
            }

            RaiseEvent(SubtypeChanged);
            RaiseEvent(SelectionChanged);
        }

        public void SelectSubtype(string subtypeName)
        {
            ItemPropertyOption option =
                FindOption(
                    _subtypes,
                    subtypeName);

            if (option == null)
            {
                throw new ArgumentException(
                    "The subtype was not found.",
                    "subtypeName");
            }

            SelectSubtype(option.ID);
        }

        #endregion

        #region Cost Value Selection System

        public void SelectCostValue(int costValue)
        {
            EnsurePropertySelected();

            if (UsesSubtypeAsCostValue)
            {
                SelectSubtype(costValue);

                return;
            }

            if (!_requiresCostValue)
            {
                throw new InvalidOperationException(
                    "The selected property does not " +
                    "require a cost value.");
            }

            ValidateOption(
                _costValues,
                costValue,
                "costValue");

            _costTableValue = costValue;

            RaiseEvent(SelectionChanged);
        }

        public void SelectCostValue(string costValueName)
        {
            IList<ItemPropertyOption> options =
                UsesSubtypeAsCostValue
                    ? (IList<ItemPropertyOption>)_subtypes
                    : _costValues;

            ItemPropertyOption option =
                FindOption(
                    options,
                    costValueName);

            if (option == null)
            {
                throw new ArgumentException(
                    "The cost value was not found.",
                    "costValueName");
            }

            SelectCostValue(option.ID);
        }

        #endregion

        #region Parameter Configuration System

        private void ConfigureParameter(
            int parameterNumber,
            string parameterReference)
        {
            ValidateParameterNumber(parameterNumber);

            if (IsUndefinedValue(parameterReference))
            {
                ClearParameter(parameterNumber);

                return;
            }

            int parameterID =
                ParseTableReference(
                    parameterReference,
                    NoSelection);

            string tableName =
                ReadTableValue(
                    _iprpParamTable,
                    parameterID,
                    "tableresref");

            string description =
                ReadTableValue(
                    _iprpParamTable,
                    parameterID,
                    "label");

            if (IsUndefinedValue(tableName))
            {
                throw new InvalidDataException(
                    "The item property references an " +
                    "undefined parameter table.");
            }

            cls2DA table =
                ReadCls2DA(tableName);

            List<ItemPropertyOption> options =
                BuildOptions(
                    table,
                    "name",
                    true);

            ClearParameter(parameterNumber);

            if (parameterNumber == 1)
            {
                _param1ID = parameterID;
                _param1TableResRef = tableName;
                _param1Description = description;

                _param1Values.AddRange(options);

                _requiresParam1 = true;
            }
            else
            {
                _param2ID = parameterID;
                _param2TableResRef = tableName;
                _param2Description = description;

                _param2Values.AddRange(options);

                _requiresParam2 = true;
            }
        }

        private void ClearParameter(int parameterNumber)
        {
            ValidateParameterNumber(parameterNumber);

            if (parameterNumber == 1)
            {
                _param1ID = NoSelection;
                _param1Value = NoSelection;

                _param1Description = "None";
                _param1TableResRef = string.Empty;

                _param1Values.Clear();

                _requiresParam1 = false;
            }
            else
            {
                _param2ID = NoSelection;
                _param2Value = NoSelection;

                _param2Description = "None";
                _param2TableResRef = string.Empty;

                _param2Values.Clear();

                _requiresParam2 = false;
            }
        }

        private static void ValidateParameterNumber(
            int parameterNumber)
        {
            if (parameterNumber != 1 &&
                parameterNumber != 2)
            {
                throw new ArgumentOutOfRangeException(
                    "parameterNumber");
            }
        }

        #endregion

        #region Parameter Selection System

        public void SelectParam1Value(int value)
        {
            EnsurePropertySelected();

            if (!_requiresParam1)
            {
                throw new InvalidOperationException(
                    "Parameter 1 is not required.");
            }

            ValidateOption(
                _param1Values,
                value,
                "value");

            _param1Value = value;

            RaiseEvent(SelectionChanged);
        }

        public void SelectParam1Value(string name)
        {
            ItemPropertyOption option =
                FindOption(
                    _param1Values,
                    name);

            if (option == null)
            {
                throw new ArgumentException(
                    "The parameter value was not found.",
                    "name");
            }

            SelectParam1Value(option.ID);
        }

        public void SelectParam2Value(int value)
        {
            EnsurePropertySelected();

            if (!_requiresParam2)
            {
                throw new InvalidOperationException(
                    "Parameter 2 is not required.");
            }

            ValidateOption(
                _param2Values,
                value,
                "value");

            _param2Value = value;

            RaiseEvent(SelectionChanged);
        }

        public void SelectParam2Value(string name)
        {
            ItemPropertyOption option =
                FindOption(
                    _param2Values,
                    name);

            if (option == null)
            {
                throw new ArgumentException(
                    "The parameter value was not found.",
                    "name");
            }

            SelectParam2Value(option.ID);
        }

        public void SelectParameterValue(
            int parameterNumber,
            int value)
        {
            ValidateParameterNumber(parameterNumber);

            if (parameterNumber == 1)
            {
                SelectParam1Value(value);
            }
            else
            {
                SelectParam2Value(value);
            }
        }

        public IList<ItemPropertyOption> GetParameterValues(
            int parameterNumber)
        {
            ValidateParameterNumber(parameterNumber);

            return parameterNumber == 1
                ? _param1Values.AsReadOnly()
                : _param2Values.AsReadOnly();
        }

        #endregion

        #region Upgrade Selection System

        public void SelectUpgrade(int upgradeID)
        {
            EnsurePropertySelected();

            if (upgradeID != DefaultUpgrade)
            {
                ValidateOption(
                    _upgrades,
                    upgradeID,
                    "upgradeID");
            }

            _upgradeID = upgradeID;

            RaiseEvent(SelectionChanged);
        }

        public void SelectUpgrade(string upgradeName)
        {
            ItemPropertyOption option =
                FindOption(
                    _upgrades,
                    upgradeName);

            if (option == null)
            {
                throw new ArgumentException(
                    "The upgrade was not found.",
                    "upgradeName");
            }

            SelectUpgrade(option.ID);
        }

        public void ClearUpgrade()
        {
            _upgradeID = DefaultUpgrade;

            RaiseEvent(SelectionChanged);
        }

        #endregion

        #region Selection Import System

        public void LoadSelection(
            ItemPropertySelection selection)
        {
            if (selection == null)
            {
                throw new ArgumentNullException(
                    "selection");
            }

            SelectProperty(selection.PropertyID);

            if (_requiresSubtype)
            {
                SelectSubtype(selection.SubtypeID);
            }

            if (selection.CostTableID != _costTableID)
            {
                throw new InvalidDataException(
                    "The supplied cost table ID does not " +
                    "match the item property definition.");
            }

            if (_requiresCostValue)
            {
                SelectCostValue(
                    selection.CostTableValue);
            }

            if (_requiresParam1)
            {
                if (selection.Param1ID != _param1ID)
                {
                    throw new InvalidDataException(
                        "Parameter 1 table ID does not " +
                        "match the property definition.");
                }

                SelectParam1Value(
                    selection.Param1Value);
            }

            if (_requiresParam2)
            {
                if (selection.Param2ID != _param2ID)
                {
                    throw new InvalidDataException(
                        "Parameter 2 table ID does not " +
                        "match the property definition.");
                }

                SelectParam2Value(
                    selection.Param2Value);
            }

            SelectUpgrade(selection.UpgradeID);

            Validate();
        }

        public void LoadSelection(
            int propertyID,
            int subtypeID,
            int costTableID,
            int costTableValue,
            int param1ID,
            int param1Value,
            int param2ID,
            int param2Value)
        {
            LoadSelection(
                propertyID,
                subtypeID,
                costTableID,
                costTableValue,
                param1ID,
                param1Value,
                param2ID,
                param2Value,
                DefaultUpgrade);
        }

        public void LoadSelection(
            int propertyID,
            int subtypeID,
            int costTableID,
            int costTableValue,
            int param1ID,
            int param1Value,
            int param2ID,
            int param2Value,
            int upgradeID)
        {
            ItemPropertySelection selection =
                new ItemPropertySelection();

            selection.PropertyID = propertyID;
            selection.SubtypeID = subtypeID;
            selection.CostTableID = costTableID;
            selection.CostTableValue = costTableValue;

            selection.Param1ID = param1ID;
            selection.Param1Value = param1Value;

            selection.Param2ID = param2ID;
            selection.Param2Value = param2Value;

            selection.UpgradeID = upgradeID;

            LoadSelection(selection);
        }

        #endregion

        #region Selection Export System

        public ItemPropertySelection GetSelection()
        {
            ItemPropertySelection selection =
                new ItemPropertySelection();

            selection.PropertyID = _propertyID;

            selection.SubtypeID =
                _requiresSubtype
                    ? _subtypeID
                    : 0;

            selection.CostTableID = _costTableID;

            selection.CostTableValue =
                _requiresCostValue
                    ? _costTableValue
                    : 0;

            selection.Param1ID = _param1ID;

            selection.Param1Value =
                _requiresParam1
                    ? _param1Value
                    : 0;

            selection.Param2ID = _param2ID;

            selection.Param2Value =
                _requiresParam2
                    ? _param2Value
                    : 0;

            selection.UpgradeID = _upgradeID;

            selection.PropertyName = PropertyName;
            selection.SubtypeName = SubtypeName;
            selection.CostTableName = CostTableName;
            selection.CostValueName = CostValueName;

            selection.Param1Name = Param1Name;
            selection.Param2Name = Param2Name;

            selection.UpgradeName = UpgradeName;

            return selection;
        }

        public ItemPropertySelection BuildSelection()
        {
            Validate();

            return GetSelection();
        }

        public bool TryBuildSelection(
            out ItemPropertySelection selection)
        {
            selection = null;

            if (!ValidateSelection())
            {
                return false;
            }

            selection = GetSelection();

            return true;
        }

        #endregion

        #region Validation System

        public List<string> GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (!ContainsValidOption(
                _properties,
                _propertyID))
            {
                errors.Add(
                    "An item property must be selected.");

                return errors;
            }

            if (_requiresSubtype &&
                !ContainsValidOption(
                    _subtypes,
                    _subtypeID))
            {
                errors.Add(
                    "A valid subtype must be selected.");
            }

            if (_requiresCostValue &&
                !ContainsValidOption(
                    _costValues,
                    _costTableValue))
            {
                errors.Add(
                    "A valid cost value must be selected.");
            }

            if (_requiresParam1 &&
                !ContainsValidOption(
                    _param1Values,
                    _param1Value))
            {
                errors.Add(
                    "A valid parameter 1 value must " +
                    "be selected.");
            }

            if (_requiresParam2 &&
                !ContainsValidOption(
                    _param2Values,
                    _param2Value))
            {
                errors.Add(
                    "A valid parameter 2 value must " +
                    "be selected.");
            }

            if (_upgradeID != DefaultUpgrade &&
                !ContainsValidOption(
                    _upgrades,
                    _upgradeID))
            {
                errors.Add(
                    "The selected upgrade is invalid.");
            }

            return errors;
        }

        public bool ValidateSelection()
        {
            return GetValidationErrors().Count == 0;
        }

        public void Validate()
        {
            List<string> errors =
                GetValidationErrors();

            if (errors.Count == 0)
            {
                return;
            }

            throw new InvalidOperationException(
                string.Join(
                    Environment.NewLine,
                    errors.ToArray()));
        }

        public string GetValidationInformation()
        {
            List<string> errors =
                GetValidationErrors();

            if (errors.Count == 0)
            {
                return "The item property is valid.";
            }

            return string.Join(
                Environment.NewLine,
                errors.ToArray());
        }

        private void EnsurePropertySelected()
        {
            if (!HasSelectedProperty)
            {
                throw new InvalidOperationException(
                    "An item property must be selected first.");
            }
        }

        #endregion

        #region Reset System

        private void ResetSelectionState()
        {
            _propertyID = NoSelection;
            _subtypeID = NoSelection;

            _costTableID = DefaultCostTable;
            _costTableValue = NoSelection;

            _upgradeID = DefaultUpgrade;

            _subtypeTable = null;

            _requiresSubtype = false;
            _requiresCostValue = false;

            _hasPropertyParam1 = false;

            _subtypeResRef = string.Empty;
            _costTableResRef = string.Empty;

            _subtypeDescription = "None";
            _costTableName = "None";

            _subtypes.Clear();
            _costValues.Clear();

            ClearParameter(1);
            ClearParameter(2);
        }

        public void ClearSelection()
        {
            ResetSelectionState();

            RaiseEvent(PropertyChanged);
            RaiseEvent(SelectionChanged);
        }

        public void Reset()
        {
            ClearSelection();
        }

        #endregion

        #region Information System

        public static string FormatTableDescription(
            string tableName)
        {
            if (IsUndefinedValue(tableName))
            {
                return "None";
            }

            string description = tableName.Trim();

            if (description.StartsWith(
                "iprp_",
                StringComparison.OrdinalIgnoreCase))
            {
                description =
                    description.Substring(5);
            }

            description =
                description.Replace('_', ' ');

            if (description.Length == 0)
            {
                return "None";
            }

            return CultureInfo.InvariantCulture
                .TextInfo
                .ToTitleCase(
                    description.ToLowerInvariant());
        }

        public string GetStatus()
        {
            if (!HasSelectedProperty)
            {
                return "No item property selected.";
            }

            if (UsesSubtypeAsCostValue)
            {
                return "The subtype specifies the cost value.";
            }

            if (_requiresCostValue)
            {
                return "A separate cost value is required.";
            }

            return "No cost value is required.";
        }

        public string GetInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Odyssey Item Property Editor");

            information.AppendLine(
                "Game: " +
                (IsKotor1 ? "KOTOR I" : "KOTOR II"));

            information.AppendLine(
                "Property count: " + PropertyCount);

            information.AppendLine(
                "Cached tables: " + CachedTableCount);

            information.AppendLine(
                "Talk table available: " + HasTalkTable);

            information.AppendLine(
                "Valid selection: " + IsValid);

            information.AppendLine();
            information.AppendLine(GetStatus());

            if (HasSelectedProperty)
            {
                information.AppendLine();

                information.Append(
                    GetSelection().GetInformation());
            }

            return information.ToString();
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion
    }
}