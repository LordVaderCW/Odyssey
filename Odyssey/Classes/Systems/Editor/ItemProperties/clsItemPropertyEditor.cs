// Odyssey SDK: clsItemPropertyEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    /// <summary>Provides item property editor functionality in the Odyssey.Classes.Systems.Editor.ItemProperties namespace.</summary>
    public sealed class clsItemPropertyEditor
    {
        #region Constants

        /// <summary>Stores the no selection.</summary>
        public const int NoSelection = -1;
        /// <summary>Stores the default cost table.</summary>
        public const int DefaultCostTable = 0;
        /// <summary>Stores the default upgrade.</summary>
        public const int DefaultUpgrade = -1;

        /// <summary>Stores the undefined value.</summary>
        public const string UndefinedValue = "****";

        #endregion

        #region Backing Fields

        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;

        /// <summary>Stores the resource loader.</summary>
        private readonly Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;

        /// <summary>Stores the table cache.</summary>
        private readonly Dictionary<string, cls2DA> _tableCache;

        /// <summary>Stores the itempropdef.</summary>
        private cls2DA _itempropdef;
        /// <summary>Stores the iprp cost table.</summary>
        private cls2DA _iprpCostTable;
        /// <summary>Stores the iprp param table.</summary>
        private cls2DA _iprpParamTable;
        /// <summary>Stores the upgrade table.</summary>
        private cls2DA _upgradeTable;
        /// <summary>Stores the subtype table.</summary>
        private cls2DA _subtypeTable;

        /// <summary>Stores the properties.</summary>
        private readonly List<ItemPropertyOption> _properties;
        /// <summary>Stores the subtypes.</summary>
        private readonly List<ItemPropertyOption> _subtypes;
        /// <summary>Stores the cost values.</summary>
        private readonly List<ItemPropertyOption> _costValues;
        /// <summary>Stores the param1 values.</summary>
        private readonly List<ItemPropertyOption> _param1Values;
        /// <summary>Stores the param2 values.</summary>
        private readonly List<ItemPropertyOption> _param2Values;
        /// <summary>Stores the upgrades.</summary>
        private readonly List<ItemPropertyOption> _upgrades;

        /// <summary>Stores the property id.</summary>
        private int _propertyID = NoSelection;
        /// <summary>Stores the subtype id.</summary>
        private int _subtypeID = NoSelection;
        /// <summary>Stores the cost table id.</summary>
        private int _costTableID = DefaultCostTable;
        /// <summary>Stores the cost table value.</summary>
        private int _costTableValue = NoSelection;

        /// <summary>Stores the param1 id.</summary>
        private int _param1ID = NoSelection;
        /// <summary>Stores the param1 value.</summary>
        private int _param1Value = NoSelection;

        /// <summary>Stores the param2 id.</summary>
        private int _param2ID = NoSelection;
        /// <summary>Stores the param2 value.</summary>
        private int _param2Value = NoSelection;

        /// <summary>Stores the upgrade id.</summary>
        private int _upgradeID = DefaultUpgrade;

        /// <summary>Stores the has property param1.</summary>
        private bool _hasPropertyParam1;
        /// <summary>Stores the requires subtype.</summary>
        private bool _requiresSubtype;
        /// <summary>Stores the requires cost value.</summary>
        private bool _requiresCostValue;
        /// <summary>Stores the requires param1.</summary>
        private bool _requiresParam1;
        /// <summary>Stores the requires param2.</summary>
        private bool _requiresParam2;

        /// <summary>Stores the cost table name.</summary>
        private string _costTableName = "None";
        /// <summary>Stores the subtype res ref.</summary>
        private string _subtypeResRef = string.Empty;
        /// <summary>Stores the cost table res ref.</summary>
        private string _costTableResRef = string.Empty;
        /// <summary>Stores the param1 table res ref.</summary>
        private string _param1TableResRef = string.Empty;
        /// <summary>Stores the param2 table res ref.</summary>
        private string _param2TableResRef = string.Empty;

        /// <summary>Stores the subtype description.</summary>
        private string _subtypeDescription = "None";
        /// <summary>Stores the param1 description.</summary>
        private string _param1Description = "None";
        /// <summary>Stores the param2 description.</summary>
        private string _param2Description = "None";

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the property changed.</summary>
        public event EventHandler PropertyChanged;

        /// <summary>Notifies subscribers about the subtype changed.</summary>
        public event EventHandler SubtypeChanged;

        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler SelectionChanged;

        /// <summary>Notifies subscribers about the tables loaded.</summary>
        public event EventHandler TablesLoaded;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsItemPropertyEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        public clsItemPropertyEditor(
            int kotorVersionIndex,
            Func<string, byte[]> resourceLoader)
            : this(
                kotorVersionIndex,
                resourceLoader,
                null)
        {
        }

        /// <summary>Initializes a new instance of <c>clsItemPropertyEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceLoader.</exception>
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

        /// <summary>Initializes a new instance of <c>clsItemPropertyEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="selection">The selection value.</param>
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

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        /// <summary>Gets the dialog tlk.</summary>
        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        /// <summary>Gets whether this object has talk table.</summary>
        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        #endregion

        #region Table Properties

        /// <summary>Gets the item property definitions.</summary>
        public cls2DA ItemPropertyDefinitions
        {
            get { return _itempropdef; }
        }

        /// <summary>Gets the cost table definitions.</summary>
        public cls2DA CostTableDefinitions
        {
            get { return _iprpCostTable; }
        }

        /// <summary>Gets the parameter table definitions.</summary>
        public cls2DA ParameterTableDefinitions
        {
            get { return _iprpParamTable; }
        }

        /// <summary>Gets the upgrade definitions.</summary>
        public cls2DA UpgradeDefinitions
        {
            get { return _upgradeTable; }
        }

        /// <summary>Gets the current subtype table.</summary>
        public cls2DA CurrentSubtypeTable
        {
            get { return _subtypeTable; }
        }

        /// <summary>Gets the cached table count.</summary>
        public int CachedTableCount
        {
            get { return _tableCache.Count; }
        }

        #endregion

        #region Selection Properties

        /// <summary>Gets the property id.</summary>
        public int PropertyID
        {
            get { return _propertyID; }
        }

        /// <summary>Gets the subtype id.</summary>
        public int SubtypeID
        {
            get { return _subtypeID; }
        }

        /// <summary>Gets the cost table id.</summary>
        public int CostTableID
        {
            get { return _costTableID; }
        }

        /// <summary>Gets the cost table value.</summary>
        public int CostTableValue
        {
            get { return _costTableValue; }
        }

        /// <summary>Gets the cost value.</summary>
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

        /// <summary>Gets the param1 id.</summary>
        public int Param1ID
        {
            get { return _param1ID; }
        }

        /// <summary>Gets the param1 value.</summary>
        public int Param1Value
        {
            get { return _param1Value; }
        }

        /// <summary>Gets the param2 id.</summary>
        public int Param2ID
        {
            get { return _param2ID; }
        }

        /// <summary>Gets the param2 value.</summary>
        public int Param2Value
        {
            get { return _param2Value; }
        }

        /// <summary>Gets the upgrade id.</summary>
        public int UpgradeID
        {
            get { return _upgradeID; }
        }

        /// <summary>Gets whether this object has selected property.</summary>
        public bool HasSelectedProperty
        {
            get { return _propertyID >= 0; }
        }

        /// <summary>Gets whether this object has selected subtype.</summary>
        public bool HasSelectedSubtype
        {
            get { return _subtypeID >= 0; }
        }

        /// <summary>Gets whether this object has property level param1.</summary>
        public bool HasPropertyLevelParam1
        {
            get { return _hasPropertyParam1; }
        }

        /// <summary>Gets the requires subtype.</summary>
        public bool RequiresSubtype
        {
            get { return _requiresSubtype; }
        }

        /// <summary>Gets the requires cost value.</summary>
        public bool RequiresCostValue
        {
            get { return _requiresCostValue; }
        }

        /// <summary>Gets the requires param1.</summary>
        public bool RequiresParam1
        {
            get { return _requiresParam1; }
        }

        /// <summary>Gets the requires param2.</summary>
        public bool RequiresParam2
        {
            get { return _requiresParam2; }
        }

        /// <summary>Gets whether this object has upgrade.</summary>
        public bool HasUpgrade
        {
            get { return _upgradeID >= 0; }
        }

        /// <summary>Gets whether this object has cost table.</summary>
        public bool HasCostTable
        {
            get { return _costTableID > 0; }
        }

        /// <summary>Gets the uses subtype as cost value.</summary>
        public bool UsesSubtypeAsCostValue
        {
            get
            {
                return _requiresSubtype &&
                    !_requiresCostValue;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return ValidateSelection(); }
        }

        #endregion

        #region Description Properties

        /// <summary>Gets the property name.</summary>
        public string PropertyName
        {
            get
            {
                return GetOptionName(
                    _properties,
                    _propertyID);
            }
        }

        /// <summary>Gets the subtype name.</summary>
        public string SubtypeName
        {
            get
            {
                return GetOptionName(
                    _subtypes,
                    _subtypeID);
            }
        }

        /// <summary>Gets the cost table name.</summary>
        public string CostTableName
        {
            get { return _costTableName; }
        }

        /// <summary>Gets the cost value name.</summary>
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

        /// <summary>Gets the param1 name.</summary>
        public string Param1Name
        {
            get
            {
                return GetOptionName(
                    _param1Values,
                    _param1Value);
            }
        }

        /// <summary>Gets the param2 name.</summary>
        public string Param2Name
        {
            get
            {
                return GetOptionName(
                    _param2Values,
                    _param2Value);
            }
        }

        /// <summary>Gets the upgrade name.</summary>
        public string UpgradeName
        {
            get
            {
                return GetOptionName(
                    _upgrades,
                    _upgradeID);
            }
        }

        /// <summary>Gets the subtype description.</summary>
        public string SubtypeDescription
        {
            get { return _subtypeDescription; }
        }

        /// <summary>Gets the param1 desc.</summary>
        public string Param1Desc
        {
            get { return _param1Description; }
        }

        /// <summary>Gets the param2 desc.</summary>
        public string Param2Desc
        {
            get { return _param2Description; }
        }

        /// <summary>Gets the subtype res ref.</summary>
        public string SubtypeResRef
        {
            get { return _subtypeResRef; }
        }

        /// <summary>Gets the cost table res ref.</summary>
        public string CostTableResRef
        {
            get { return _costTableResRef; }
        }

        /// <summary>Gets the param1 table res ref.</summary>
        public string Param1TableResRef
        {
            get { return _param1TableResRef; }
        }

        /// <summary>Gets the param2 table res ref.</summary>
        public string Param2TableResRef
        {
            get { return _param2TableResRef; }
        }

        #endregion

        #region Option Collection Properties

        /// <summary>Gets the properties.</summary>
        public IList<ItemPropertyOption> Properties
        {
            get { return _properties.AsReadOnly(); }
        }

        /// <summary>Gets the subtypes.</summary>
        public IList<ItemPropertyOption> Subtypes
        {
            get { return _subtypes.AsReadOnly(); }
        }

        /// <summary>Gets the cost values.</summary>
        public IList<ItemPropertyOption> CostValues
        {
            get { return _costValues.AsReadOnly(); }
        }

        /// <summary>Gets the param1 values.</summary>
        public IList<ItemPropertyOption> Param1Values
        {
            get { return _param1Values.AsReadOnly(); }
        }

        /// <summary>Gets the param2 values.</summary>
        public IList<ItemPropertyOption> Param2Values
        {
            get { return _param2Values.AsReadOnly(); }
        }

        /// <summary>Gets the upgrades.</summary>
        public IList<ItemPropertyOption> Upgrades
        {
            get { return _upgrades.AsReadOnly(); }
        }

        /// <summary>Gets the property count.</summary>
        public int PropertyCount
        {
            get { return _properties.Count; }
        }

        /// <summary>Gets the subtype count.</summary>
        public int SubtypeCount
        {
            get { return _subtypes.Count; }
        }

        /// <summary>Gets the cost value count.</summary>
        public int CostValueCount
        {
            get { return _costValues.Count; }
        }

        /// <summary>Gets the param1 value count.</summary>
        public int Param1ValueCount
        {
            get { return _param1Values.Count; }
        }

        /// <summary>Gets the param2 value count.</summary>
        public int Param2ValueCount
        {
            get { return _param2Values.Count; }
        }

        /// <summary>Gets the upgrade count.</summary>
        public int UpgradeCount
        {
            get { return _upgrades.Count; }
        }

        #endregion

        #region 2DA Loading System

        /// <summary>Reads cls2 da.</summary>
        /// <param name="twoDAName">The two da name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="FileNotFoundException">An explicit check fails: The required 2DA resource was not found..</exception>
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

        /// <summary>Performs the load2 d as operation.</summary>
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

        /// <summary>Performs the reload2 d as operation.</summary>
        public void Reload2DAs()
        {
            _tableCache.Clear();

            Load2DAs();
        }

        /// <summary>Evaluates the IsTableCached predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>_tableCache.ContainsKey( NormalizeTableName(tableName))</c>.</returns>
        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName));
        }

        /// <summary>Gets cached table names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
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

        /// <summary>Normalizes table name.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>name.ToLowerInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A 2DA resource name is required.; Invalid 2DA resource name length.; Invalid 2DA resource name..</exception>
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

        /// <summary>Evaluates the IsUndefinedValue predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsUndefinedValue(
            string value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                string.Equals(
                    value.Trim(),
                    UndefinedValue,
                    StringComparison.Ordinal);
        }

        /// <summary>Evaluates the HasColumn predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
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

        /// <summary>Resolves column name.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads table value.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>table.GetIndiceData( rowIndex, actualColumn)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: rowIndex.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Reads optional table value.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Parses table reference.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Resolves display name.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="useTalkTable">The use talk table value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Builds options.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="useTalkTable">The use talk table value.</param>
        /// <returns>The value of <c>options</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Finds option.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="id">The id value.</param>
        /// <returns>The resulting <c>ItemPropertyOption</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Finds option.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>ItemPropertyOption</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets option name.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>option == null ? string.Empty : option.Name</c>.</returns>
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

        /// <summary>Evaluates the ContainsValidOption predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>option != null &amp;&amp; !option.IsUndefined</c>.</returns>
        private static bool ContainsValidOption(
            IList<ItemPropertyOption> options,
            int id)
        {
            ItemPropertyOption option =
                FindOption(options, id);

            return option != null &&
                !option.IsUndefined;
        }

        /// <summary>Validates option.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="id">The id value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets property.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_properties, id)</c>.</returns>
        public ItemPropertyOption GetProperty(int id)
        {
            return FindOption(_properties, id);
        }

        /// <summary>Gets property.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>FindOption(_properties, name)</c>.</returns>
        public ItemPropertyOption GetProperty(string name)
        {
            return FindOption(_properties, name);
        }

        /// <summary>Gets subtype.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_subtypes, id)</c>.</returns>
        public ItemPropertyOption GetSubtype(int id)
        {
            return FindOption(_subtypes, id);
        }

        /// <summary>Gets cost value.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_costValues, id)</c>.</returns>
        public ItemPropertyOption GetCostValue(int id)
        {
            return FindOption(_costValues, id);
        }

        /// <summary>Gets param1 value.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_param1Values, id)</c>.</returns>
        public ItemPropertyOption GetParam1Value(int id)
        {
            return FindOption(_param1Values, id);
        }

        /// <summary>Gets param2 value.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_param2Values, id)</c>.</returns>
        public ItemPropertyOption GetParam2Value(int id)
        {
            return FindOption(_param2Values, id);
        }

        /// <summary>Gets upgrade.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>FindOption(_upgrades, id)</c>.</returns>
        public ItemPropertyOption GetUpgrade(int id)
        {
            return FindOption(_upgrades, id);
        }

        /// <summary>Evaluates the ContainsProperty predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>ContainsValidOption( _properties, id)</c>.</returns>
        public bool ContainsProperty(int id)
        {
            return ContainsValidOption(
                _properties,
                id);
        }

        /// <summary>Performs the search properties operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The resulting <c>List&lt;ItemPropertyOption&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Selects property.</summary>
        /// <param name="propertyName">The property name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The item property was not found..</exception>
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

        /// <summary>Selects property.</summary>
        /// <param name="propertyID">The property id value.</param>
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

        /// <summary>Configures subtype.</summary>
        /// <param name="subtypeReference">The subtype reference value.</param>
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

        /// <summary>Configures cost table.</summary>
        /// <param name="costReference">The cost reference value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Selects subtype.</summary>
        /// <param name="subtypeID">The subtype id value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Selects subtype.</summary>
        /// <param name="subtypeName">The subtype name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The subtype was not found..</exception>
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

        /// <summary>Selects cost value.</summary>
        /// <param name="costValue">The cost value value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Selects cost value.</summary>
        /// <param name="costValueName">The cost value name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The cost value was not found..</exception>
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

        /// <summary>Configures parameter.</summary>
        /// <param name="parameterNumber">The parameter number value.</param>
        /// <param name="parameterReference">The parameter reference value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Clears parameter.</summary>
        /// <param name="parameterNumber">The parameter number value.</param>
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

        /// <summary>Validates parameter number.</summary>
        /// <param name="parameterNumber">The parameter number value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: parameterNumber.</exception>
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

        /// <summary>Selects param1 value.</summary>
        /// <param name="value">The value value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Parameter 1 is not required..</exception>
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

        /// <summary>Selects param1 value.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The parameter value was not found..</exception>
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

        /// <summary>Selects param2 value.</summary>
        /// <param name="value">The value value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Parameter 2 is not required..</exception>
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

        /// <summary>Selects param2 value.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The parameter value was not found..</exception>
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

        /// <summary>Selects parameter value.</summary>
        /// <param name="parameterNumber">The parameter number value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Gets parameter values.</summary>
        /// <param name="parameterNumber">The parameter number value.</param>
        /// <returns>The value of <c>parameterNumber == 1 ? _param1Values.AsReadOnly() : _param2Values.AsReadOnly()</c>.</returns>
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

        /// <summary>Selects upgrade.</summary>
        /// <param name="upgradeID">The upgrade id value.</param>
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

        /// <summary>Selects upgrade.</summary>
        /// <param name="upgradeName">The upgrade name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The upgrade was not found..</exception>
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

        /// <summary>Clears upgrade.</summary>
        public void ClearUpgrade()
        {
            _upgradeID = DefaultUpgrade;

            RaiseEvent(SelectionChanged);
        }

        #endregion

        #region Selection Import System

        /// <summary>Loads selection.</summary>
        /// <param name="selection">The selection value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: selection.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Loads selection.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <param name="subtypeID">The subtype id value.</param>
        /// <param name="costTableID">The cost table id value.</param>
        /// <param name="costTableValue">The cost table value value.</param>
        /// <param name="param1ID">The param1 id value.</param>
        /// <param name="param1Value">The param1 value value.</param>
        /// <param name="param2ID">The param2 id value.</param>
        /// <param name="param2Value">The param2 value value.</param>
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

        /// <summary>Loads selection.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <param name="subtypeID">The subtype id value.</param>
        /// <param name="costTableID">The cost table id value.</param>
        /// <param name="costTableValue">The cost table value value.</param>
        /// <param name="param1ID">The param1 id value.</param>
        /// <param name="param1Value">The param1 value value.</param>
        /// <param name="param2ID">The param2 id value.</param>
        /// <param name="param2Value">The param2 value value.</param>
        /// <param name="upgradeID">The upgrade id value.</param>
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

        /// <summary>Gets selection.</summary>
        /// <returns>The value of <c>selection</c>.</returns>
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

        /// <summary>Builds selection.</summary>
        /// <returns>The value of <c>GetSelection()</c>.</returns>
        public ItemPropertySelection BuildSelection()
        {
            Validate();

            return GetSelection();
        }

        /// <summary>Attempts to build selection.</summary>
        /// <param name="selection">Receives selection when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets validation errors.</summary>
        /// <returns>The resulting <c>List&lt;string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates selection.</summary>
        /// <returns>The value of <c>GetValidationErrors().Count == 0</c>.</returns>
        public bool ValidateSelection()
        {
            return GetValidationErrors().Count == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Checks property selected.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: An item property must be selected first..</exception>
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

        /// <summary>Resets selection state.</summary>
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

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            ResetSelectionState();

            RaiseEvent(PropertyChanged);
            RaiseEvent(SelectionChanged);
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            ClearSelection();
        }

        #endregion

        #region Information System

        /// <summary>Formats table description.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets status.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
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