// Odyssey SDK: clsAppearanceWizard.cs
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
using System.Data;
using System.Globalization;

namespace Odyssey.Classes.Systems.AppearanceSystem
{
    /// <summary>
    /// Provides independent appearance generation and
    /// appearance table editing functionality.
    /// </summary>
    public sealed class clsAppearanceWizard
    {
        /// <summary>Stores the legacy column count.</summary>
        public const int LegacyColumnCount = 81;

        /// <summary>Stores the empty value.</summary>
        public const string EmptyValue = "****";

        /// <summary>Stores the definition.</summary>
        private AppearanceDefinition _definition;

        /// <summary>Stores the size names.</summary>
        private static readonly string[] SizeNames =
        {
            "SML",
            "MED",
            "LRG"
        };

        /// <summary>Stores the movement rate names.</summary>
        private static readonly string[] MovementRateNames =
        {
            "NOMOVE",
            "WEE_FOLK",
            "VSLOW",
            "SLOW",
            "NORM",
            "FAST",
            "VFAST",
            "PLAYER",
            "HUGE",
            "GIANT",
            "DFAST"
        };

        /// <summary>Initializes a new instance of <c>clsAppearanceWizard</c>.</summary>
        public clsAppearanceWizard()
            : this(new AppearanceDefinition())
        {
        }

        /// <summary>Initializes a new instance of <c>clsAppearanceWizard</c>.</summary>
        /// <param name="definition">The definition value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: definition.</exception>
        public clsAppearanceWizard(
            AppearanceDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(
                    "definition");
            }

            _definition = definition;
        }

        /// <summary>Gets or sets the definition.</summary>
        public AppearanceDefinition Definition
        {
            get { return _definition; }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                _definition = value;
            }
        }

        /// <summary>Gets the model set.</summary>
        public AppearanceModelSet ModelSet
        {
            get { return _definition.ModelSet; }
        }

        /// <summary>Gets or sets the appearance name.</summary>
        public string AppearanceName
        {
            get { return _definition.AppearanceName; }

            set { _definition.AppearanceName = value; }
        }

        /// <summary>Gets or sets the base model name.</summary>
        public string BaseModelName
        {
            get { return _definition.BaseModelName; }

            set { _definition.BaseModelName = value; }
        }

        #region Appearance Size System

        /// <summary>
        /// Gets the original appearance size identifier.
        /// </summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetSizeString(int index)
        {
            if (index < 1 || index > 3)
            {
                return null;
            }

            return SizeNames[index - 1];
        }

        /// <summary>Gets size string.</summary>
        /// <param name="size">The size value.</param>
        /// <returns>The value of <c>GetSizeString((int)size)</c>.</returns>
        public static string GetSizeString(
            AppearanceSize size)
        {
            return GetSizeString((int)size);
        }

        /// <summary>Gets size letter.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetSizeLetter(int index)
        {
            string value = GetSizeString(index);

            if (String.IsNullOrEmpty(value))
            {
                return null;
            }

            return value.Substring(0, 1);
        }

        /// <summary>Gets size letter.</summary>
        /// <param name="size">The size value.</param>
        /// <returns>The value of <c>GetSizeLetter((int)size)</c>.</returns>
        public static string GetSizeLetter(
            AppearanceSize size)
        {
            return GetSizeLetter((int)size);
        }

        /// <summary>Gets supported size strings.</summary>
        /// <returns>The value of <c>(string[])SizeNames.Clone()</c>.</returns>
        public static string[] GetSupportedSizeStrings()
        {
            return (string[])SizeNames.Clone();
        }

        /// <summary>Gets supported sizes.</summary>
        /// <returns>The resulting <c>AppearanceSize[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static AppearanceSize[] GetSupportedSizes()
        {
            return new AppearanceSize[]
            {
                AppearanceSize.Small,
                AppearanceSize.Medium,
                AppearanceSize.Large
            };
        }

        /// <summary>Evaluates the IsValidSize predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 1 &amp;&amp; index &lt;= 3</c>.</returns>
        public static bool IsValidSize(int index)
        {
            return index >= 1 && index <= 3;
        }

        #endregion

        #region Appearance Movement System

        /// <summary>Gets speed string.</summary>
        /// <returns>The value of <c>GetSpeedString( _definition.MovementRate)</c>.</returns>
        public string GetSpeedString()
        {
            return GetSpeedString(
                _definition.MovementRate);
        }

        /// <summary>Gets speed string.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetSpeedString(int index)
        {
            if (index < 0 ||
                index >= MovementRateNames.Length)
            {
                return null;
            }

            return MovementRateNames[index];
        }

        /// <summary>Gets speed string.</summary>
        /// <param name="movementRate">The movement rate value.</param>
        /// <returns>The value of <c>GetSpeedString((int)movementRate)</c>.</returns>
        public static string GetSpeedString(
            AppearanceMovementRate movementRate)
        {
            return GetSpeedString((int)movementRate);
        }

        /// <summary>Gets supported speed strings.</summary>
        /// <returns>The value of <c>(string[])MovementRateNames.Clone()</c>.</returns>
        public static string[] GetSupportedSpeedStrings()
        {
            return (string[])MovementRateNames.Clone();
        }

        /// <summary>Evaluates the IsValidMovementRate predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; MovementRateNames.Length</c>.</returns>
        public static bool IsValidMovementRate(int index)
        {
            return index >= 0 &&
                index < MovementRateNames.Length;
        }

        /// <summary>Attempts to get movement rate.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="movementRate">Receives movement rate when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryGetMovementRate(
            string value,
            out AppearanceMovementRate movementRate)
        {
            movementRate = AppearanceMovementRate.Normal;

            if (String.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            for (int i = 0;
                i < MovementRateNames.Length;
                i++)
            {
                if (String.Equals(
                    MovementRateNames[i],
                    value.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    movementRate =
                        (AppearanceMovementRate)i;

                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Appearance Model Generation

        /// <summary>
        /// Generates sequential model and texture names
        /// for slots A through J.
        /// </summary>
        /// <param name="size">The size value.</param>
        public void GenerateModelStrings(int size)
        {
            if (!IsValidSize(size))
            {
                throw new ArgumentOutOfRangeException(
                    "size");
            }

            GenerateModelStrings(
                (AppearanceSize)size);
        }

        /// <summary>Performs the generate model strings operation.</summary>
        /// <param name="size">The size value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: A base model name must be specified..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: size.</exception>
        public void GenerateModelStrings(
            AppearanceSize size)
        {
            if (!_definition.HasBaseModelName)
            {
                throw new InvalidOperationException(
                    "A base model name must be specified.");
            }

            string sizeLetter = GetSizeLetter(size);

            if (sizeLetter == null)
            {
                throw new ArgumentOutOfRangeException(
                    "size");
            }

            string baseName =
                _definition.BaseModelName.Trim();

            for (int i = 0;
                i < AppearanceModelSet.SlotCount;
                i++)
            {
                string slot =
                    AppearanceModelSet.GetSlotLetter(i)
                    .ToString();

                string model =
                    baseName + slot + sizeLetter;

                string texture =
                    baseName + slot;

                ModelSet.SetSlot(
                    i,
                    model,
                    texture);
            }

            _definition.Size = size;
        }

        /// <summary>Performs the generate model strings operation.</summary>
        public void GenerateModelStrings()
        {
            GenerateModelStrings(
                _definition.Size);
        }

        /// <summary>Performs the propagate base model string operation.</summary>
        public void PropagateBaseModelString()
        {
            SetAllModelStrings(
                _definition.BaseModelName);
        }

        /// <summary>Clears all model strings.</summary>
        public void ClearAllModelStrings()
        {
            ModelSet.Clear();
        }

        /// <summary>Sets all model strings.</summary>
        /// <param name="value">The value value.</param>
        public void SetAllModelStrings(string value)
        {
            ModelSet.SetAllModelStrings(value);
        }

        /// <summary>Performs the generate appearance models operation.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: Unsupported model naming method..</exception>
        public void GenerateAppearanceModels()
        {
            switch (_definition.ModelNaming)
            {
                case AppearanceModelNaming.Uniform:

                    PropagateBaseModelString();

                    break;

                case AppearanceModelNaming.Sequential:

                    GenerateModelStrings();

                    break;

                default:

                    throw new InvalidOperationException(
                        "Unsupported model naming method.");
            }
        }

        /// <summary>
        /// Generates an independent sequential model set.
        /// </summary>
        /// <param name="baseModelName">The base model name value.</param>
        /// <param name="size">The size value.</param>
        /// <returns>The value of <c>wizard.ModelSet.Clone()</c>.</returns>
        public static AppearanceModelSet CreateModelSet(
            string baseModelName,
            AppearanceSize size)
        {
            clsAppearanceWizard wizard =
                new clsAppearanceWizard();

            wizard.BaseModelName = baseModelName;

            wizard.GenerateModelStrings(size);

            return wizard.ModelSet.Clone();
        }

        #endregion

        #region Legacy Appearance Template

        /// <summary>
        /// Returns the original 81-column appearance
        /// template supplied by the legacy wizard.
        /// </summary>
        /// <returns>The value of <c>values</c>.</returns>
        public static string[] GetDefaultRowValues()
        {
            string[] values =
                new string[LegacyColumnCount];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = EmptyValue;
            }

            values[0] = "512";
            values[1] = "placeholder for name";

            values[4] = "1.813";
            values[5] = "3.96";
            values[6] = "1.813";
            values[7] = "3.96";

            values[9] = "B";
            values[10] = "77";
            values[11] = "PMBAL";

            for (int i = 12; i <= 31; i++)
            {
                values[i] = String.Empty;
            }

            values[38] = "DEFAULT";
            values[39] = "R";

            values[41] = "1";
            values[42] = "NORM";
            values[43] = "50";
            values[44] = "5.4";
            values[45] = "0.25";
            values[46] = "0.35";
            values[47] = "0.4";

            values[49] = "1.6";
            values[50] = "l";
            values[51] = "0";
            values[52] = "20";
            values[53] = "1";
            values[54] = "1";

            values[57] = "1";
            values[58] = "3";

            values[63] = "9";
            values[64] = "0";
            values[65] = "0";
            values[66] = "1";
            values[67] = "30";
            values[68] = "15";

            values[70] = "1";
            values[71] = "0.5";
            values[72] = "0";
            values[73] = "2";

            return values;
        }

        /// <summary>
        /// Populates a row using the original positional
        /// appearance template.
        ///
        /// The caller must ensure that the column ordering
        /// corresponds to the original appearance schema.
        /// </summary>
        /// <param name="row">The row value.</param>
        public void FillRowCommonInfo(DataRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException("row");
            }

            if (row.Table.Columns.Count <
                LegacyColumnCount)
            {
                throw new ArgumentException(
                    "The legacy appearance template " +
                    "requires at least 81 columns.",
                    "row");
            }

            string[] values = GetDefaultRowValues();

            for (int i = 0; i < values.Length; i++)
            {
                row[i] = values[i];
            }
        }

        #endregion

        #region Appearance Table Schema

        /// <summary>Performs the index of column name operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A column name must be specified..</exception>
        public static int IndexOfColumnName(
            DataTable table,
            string columnName)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            if (String.IsNullOrWhiteSpace(columnName))
            {
                throw new ArgumentException(
                    "A column name must be specified.",
                    "columnName");
            }

            for (int i = 0;
                i < table.Columns.Count;
                i++)
            {
                if (String.Equals(
                    table.Columns[i].ColumnName,
                    columnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Evaluates the HasColumn predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>IndexOfColumnName( table, columnName) &gt;= 0</c>.</returns>
        public static bool HasColumn(
            DataTable table,
            string columnName)
        {
            return IndexOfColumnName(
                table,
                columnName) >= 0;
        }

        /// <summary>Evaluates the IsAppearanceTable predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsAppearanceTable(
            DataTable table)
        {
            if (table == null ||
                table.Columns.Count == 0)
            {
                return false;
            }

            return HasColumn(table, "(Row Label)") &&
                HasColumn(table, "label") &&
                HasColumn(table, "modela") &&
                HasColumn(table, "texa") &&
                HasColumn(table, "modeltype");
        }

        /// <summary>Validates appearance table.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: table.</exception>
        public static void ValidateAppearanceTable(
            DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            if (!IsAppearanceTable(table))
            {
                throw new ArgumentException(
                    "The supplied table does not contain " +
                    "the required appearance columns.",
                    "table");
            }
        }

        /// <summary>
        /// Performs a partial compatibility check against
        /// the original positional template.
        /// </summary>
        /// <param name="table">The table value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsLegacyAppearanceTable(
            DataTable table)
        {
            if (!IsAppearanceTable(table))
            {
                return false;
            }

            if (table.Columns.Count < LegacyColumnCount)
            {
                return false;
            }

            return
                IndexOfColumnName(table, "(Row Label)") == 0 &&
                IndexOfColumnName(table, "label") == 1 &&
                IndexOfColumnName(table, "modeltype") == 9 &&
                IndexOfColumnName(table, "normalhead") == 10 &&
                IndexOfColumnName(table, "race") == 11 &&
                IndexOfColumnName(table, "modela") == 12 &&
                IndexOfColumnName(table, "texa") == 13 &&
                IndexOfColumnName(table, "modelj") == 30 &&
                IndexOfColumnName(table, "texj") == 31 &&
                IndexOfColumnName(table, "envmap") == 38 &&
                IndexOfColumnName(table, "moverate") == 42 &&
                IndexOfColumnName(table, "hitradius") == 45 &&
                IndexOfColumnName(table, "perspace") == 46 &&
                IndexOfColumnName(table, "creperspace") == 47 &&
                IndexOfColumnName(table, "prefatckdist") == 71;
        }

        #endregion

        #region Appearance Row Processing

        /// <summary>Normalizes value.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>String.IsNullOrEmpty(value) ? EmptyValue : value</c>.</returns>
        private static string NormalizeValue(
            string value)
        {
            return String.IsNullOrEmpty(value)
                ? EmptyValue
                : value;
        }

        /// <summary>Sets column value.</summary>
        /// <param name="row">The row value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
        private static void SetColumnValue(
            DataRow row,
            string columnName,
            string value)
        {
            int index = IndexOfColumnName(
                row.Table,
                columnName);

            if (index >= 0)
            {
                row[index] = NormalizeValue(value);
            }
        }

        /// <summary>Formats number.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value.ToString( &quot;G&quot;, CultureInfo.InvariantCulture)</c>.</returns>
        private static string FormatNumber(float value)
        {
            return value.ToString(
                "G",
                CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Applies the current appearance definition
        /// to an existing appearance row.
        /// </summary>
        /// <param name="row">The row value.</param>
        public void ApplyDefinition(DataRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException("row");
            }

            ValidateAppearanceTable(row.Table);

            _definition.Validate();

            SetColumnValue(
                row,
                "(Row Label)",
                _definition.RowLabel.ToString(
                    CultureInfo.InvariantCulture));

            SetColumnValue(
                row,
                "label",
                _definition.AppearanceName);

            SetColumnValue(
                row,
                "race",
                _definition.Race);

            SetColumnValue(
                row,
                "modeltype",
                _definition.ModelType);

            SetColumnValue(
                row,
                "normalhead",
                _definition.NormalHead);

            SetColumnValue(
                row,
                "gender",
                _definition.Gender);

            SetColumnValue(
                row,
                "envmap",
                _definition.EnvironmentMap);

            SetColumnValue(
                row,
                "moverate",
                GetSpeedString());

            SetColumnValue(
                row,
                "hitradius",
                FormatNumber(_definition.HitRadius));

            SetColumnValue(
                row,
                "perspace",
                FormatNumber(_definition.PersonalSpace));

            SetColumnValue(
                row,
                "creperspace",
                FormatNumber(
                    _definition.CreaturePersonalSpace));

            SetColumnValue(
                row,
                "prefatckdist",
                FormatNumber(
                    _definition.PreferredAttackDistance));

            ApplyModelSet(row);
        }

        /// <summary>
        /// Applies model and texture slots to a row
        /// using column names rather than fixed indices.
        /// </summary>
        /// <param name="row">The row value.</param>
        public void ApplyModelSet(DataRow row)
        {
            if (row == null)
            {
                throw new ArgumentNullException("row");
            }

            for (int i = 0;
                i < AppearanceModelSet.SlotCount;
                i++)
            {
                string slot = Char.ToLowerInvariant(
                    AppearanceModelSet.GetSlotLetter(i))
                    .ToString();

                SetColumnValue(
                    row,
                    "model" + slot,
                    ModelSet.GetModel(i));

                SetColumnValue(
                    row,
                    "tex" + slot,
                    ModelSet.GetTexture(i));
            }
        }

        /// <summary>
        /// Creates a detached appearance row.
        /// </summary>
        /// <param name="table">The table value.</param>
        /// <param name="useLegacyDefaults">The use legacy defaults value. The default is false.</param>
        /// <returns>The value of <c>row</c>.</returns>
        public DataRow CreateAppearanceRow(
            DataTable table,
            bool useLegacyDefaults = false)
        {
            ValidateAppearanceTable(table);

            _definition.Validate();

            DataRow row = table.NewRow();

            if (useLegacyDefaults)
            {
                if (!IsLegacyAppearanceTable(table))
                {
                    throw new InvalidOperationException(
                        "The appearance table does not match " +
                        "the expected legacy column layout.");
                }

                FillRowCommonInfo(row);
            }
            else
            {
                foreach (DataColumn column in table.Columns)
                {
                    if (!column.ReadOnly &&
                        column.DataType == typeof(string))
                    {
                        row[column] = EmptyValue;
                    }
                }
            }

            ApplyDefinition(row);

            return row;
        }

        /// <summary>
        /// Creates a new appearance by copying an existing
        /// row and applying the current definition.
        /// </summary>
        /// <param name="templateRow">The template row value.</param>
        /// <returns>The value of <c>row</c>.</returns>
        public DataRow CreateAppearanceFromTemplate(
            DataRow templateRow)
        {
            if (templateRow == null)
            {
                throw new ArgumentNullException(
                    "templateRow");
            }

            ValidateAppearanceTable(templateRow.Table);

            DataRow row = templateRow.Table.NewRow();

            row.ItemArray =
                (object[])templateRow.ItemArray.Clone();

            ApplyDefinition(row);

            return row;
        }

        /// <summary>Adds appearance.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="useLegacyDefaults">The use legacy defaults value. The default is false.</param>
        /// <returns>The value of <c>row</c>.</returns>
        public DataRow AddAppearance(
            DataTable table,
            bool useLegacyDefaults = false)
        {
            ValidateAppearanceTable(table);

            EnsureUniqueRowLabel(
                table,
                _definition.RowLabel);

            DataRow row = CreateAppearanceRow(
                table,
                useLegacyDefaults);

            table.Rows.Add(row);

            return row;
        }

        /// <summary>Adds appearance from template.</summary>
        /// <param name="templateRow">The template row value.</param>
        /// <returns>The value of <c>row</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: templateRow.</exception>
        public DataRow AddAppearanceFromTemplate(
            DataRow templateRow)
        {
            if (templateRow == null)
            {
                throw new ArgumentNullException(
                    "templateRow");
            }

            EnsureUniqueRowLabel(
                templateRow.Table,
                _definition.RowLabel);

            DataRow row =
                CreateAppearanceFromTemplate(templateRow);

            templateRow.Table.Rows.Add(row);

            return row;
        }

        #endregion

        #region Appearance Row Identification

        /// <summary>Finds appearance row.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowLabel">The row label value.</param>
        /// <returns>The resulting <c>DataRow</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static DataRow FindAppearanceRow(
            DataTable table,
            int rowLabel)
        {
            ValidateAppearanceTable(table);

            int index = IndexOfColumnName(
                table,
                "(Row Label)");

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                int value;

                if (Int32.TryParse(
                    Convert.ToString(
                        row[index],
                        CultureInfo.InvariantCulture),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out value))
                {
                    if (value == rowLabel)
                    {
                        return row;
                    }
                }
            }

            return null;
        }

        /// <summary>Performs the appearance exists operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowLabel">The row label value.</param>
        /// <returns>The value of <c>FindAppearanceRow( table, rowLabel) != null</c>.</returns>
        public static bool AppearanceExists(
            DataTable table,
            int rowLabel)
        {
            return FindAppearanceRow(
                table,
                rowLabel) != null;
        }

        /// <summary>Gets next row label.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>checked(maximum + 1)</c>.</returns>
        public static int GetNextRowLabel(DataTable table)
        {
            ValidateAppearanceTable(table);

            int index = IndexOfColumnName(
                table,
                "(Row Label)");

            int maximum = -1;

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                int value;

                if (Int32.TryParse(
                    Convert.ToString(
                        row[index],
                        CultureInfo.InvariantCulture),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out value))
                {
                    if (value > maximum)
                    {
                        maximum = value;
                    }
                }
            }

            return checked(maximum + 1);
        }

        /// <summary>Finds appearance by name.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="appearanceName">The appearance name value.</param>
        /// <returns>The resulting <c>DataRow</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An appearance name must be specified..</exception>
        public static DataRow FindAppearanceByName(
            DataTable table,
            string appearanceName)
        {
            ValidateAppearanceTable(table);

            if (String.IsNullOrWhiteSpace(appearanceName))
            {
                throw new ArgumentException(
                    "An appearance name must be specified.",
                    "appearanceName");
            }

            int index = IndexOfColumnName(
                table,
                "label");

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                string value = Convert.ToString(
                    row[index],
                    CultureInfo.InvariantCulture);

                if (String.Equals(
                    value,
                    appearanceName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }

            return null;
        }

        /// <summary>Checks unique row label.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="rowLabel">The row label value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static void EnsureUniqueRowLabel(
            DataTable table,
            int rowLabel)
        {
            if (AppearanceExists(table, rowLabel))
            {
                throw new InvalidOperationException(
                    "Appearance row label " +
                    rowLabel.ToString(
                        CultureInfo.InvariantCulture) +
                    " already exists.");
            }
        }

        #endregion

        #region Sequential Appearance Generation

        /// <summary>
        /// Creates independent small, medium and large
        /// appearance definitions.
        /// </summary>
        /// <param name="startingRowLabel">The starting row label value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public AppearanceDefinition[]
            GenerateSequentialDefinitions(
                int startingRowLabel)
        {
            if (startingRowLabel < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "startingRowLabel");
            }

            if (!_definition.HasBaseModelName)
            {
                throw new InvalidOperationException(
                    "A base model name must be specified.");
            }

            AppearanceSize[] sizes =
                GetSupportedSizes();

            AppearanceDefinition[] result =
                new AppearanceDefinition[sizes.Length];

            for (int i = 0; i < sizes.Length; i++)
            {
                AppearanceDefinition definition =
                    _definition.Clone();

                definition.RowLabel =
                    checked(startingRowLabel + i);

                definition.Size = sizes[i];

                definition.ModelNaming =
                    AppearanceModelNaming.Sequential;

                definition.AutoCreateSequentialEntries =
                    false;

                definition.AppearanceName =
                    _definition.AppearanceName +
                    "_" +
                    GetSizeString(sizes[i]);

                clsAppearanceWizard wizard =
                    new clsAppearanceWizard(definition);

                wizard.GenerateModelStrings(sizes[i]);

                definition.Validate();

                result[i] = definition;
            }

            return result;
        }

        /// <summary>
        /// Generates detached appearance rows for all
        /// three supported model sizes.
        /// </summary>
        /// <param name="table">The table value.</param>
        /// <param name="startingRowLabel">The starting row label value.</param>
        /// <param name="useLegacyDefaults">The use legacy defaults value. The default is false.</param>
        /// <returns>The value of <c>rows</c>.</returns>
        public DataRow[] CreateSequentialAppearanceRows(
            DataTable table,
            int startingRowLabel,
            bool useLegacyDefaults = false)
        {
            ValidateAppearanceTable(table);

            AppearanceDefinition[] definitions =
                GenerateSequentialDefinitions(
                    startingRowLabel);

            DataRow[] rows =
                new DataRow[definitions.Length];

            for (int i = 0;
                i < definitions.Length;
                i++)
            {
                EnsureUniqueRowLabel(
                    table,
                    definitions[i].RowLabel);

                clsAppearanceWizard wizard =
                    new clsAppearanceWizard(
                        definitions[i]);

                rows[i] = wizard.CreateAppearanceRow(
                    table,
                    useLegacyDefaults);
            }

            return rows;
        }

        /// <summary>
        /// Generates and appends small, medium and large
        /// appearance rows.
        /// </summary>
        /// <param name="table">The table value.</param>
        /// <param name="startingRowLabel">The starting row label value.</param>
        /// <param name="useLegacyDefaults">The use legacy defaults value. The default is false.</param>
        /// <returns>The value of <c>rows</c>.</returns>
        public DataRow[] AddSequentialAppearances(
            DataTable table,
            int startingRowLabel,
            bool useLegacyDefaults = false)
        {
            DataRow[] rows =
                CreateSequentialAppearanceRows(
                    table,
                    startingRowLabel,
                    useLegacyDefaults);

            List<DataRow> addedRows =
                new List<DataRow>();

            try
            {
                foreach (DataRow row in rows)
                {
                    table.Rows.Add(row);

                    addedRows.Add(row);
                }
            }
            catch
            {
                for (int i = addedRows.Count - 1;
                    i >= 0;
                    i--)
                {
                    table.Rows.Remove(addedRows[i]);
                }

                throw;
            }

            return rows;
        }

        #endregion

        #region Appearance Wizard Management

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            _definition.Reset();
        }

        /// <summary>Validates the current object.</summary>
        public void Validate()
        {
            _definition.Validate();
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>clsAppearanceWizard</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsAppearanceWizard Clone()
        {
            return new clsAppearanceWizard(
                _definition.Clone());
        }

        #endregion
    }
}

