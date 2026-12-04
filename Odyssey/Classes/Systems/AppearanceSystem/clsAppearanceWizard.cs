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
        public const int LegacyColumnCount = 81;

        public const string EmptyValue = "****";

        private AppearanceDefinition _definition;

        private static readonly string[] SizeNames =
        {
            "SML",
            "MED",
            "LRG"
        };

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

        public clsAppearanceWizard()
            : this(new AppearanceDefinition())
        {
        }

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

        public AppearanceModelSet ModelSet
        {
            get { return _definition.ModelSet; }
        }

        public string AppearanceName
        {
            get { return _definition.AppearanceName; }

            set { _definition.AppearanceName = value; }
        }

        public string BaseModelName
        {
            get { return _definition.BaseModelName; }

            set { _definition.BaseModelName = value; }
        }

        #region Appearance Size System

        /// <summary>
        /// Gets the original appearance size identifier.
        /// </summary>
        public static string GetSizeString(int index)
        {
            if (index < 1 || index > 3)
            {
                return null;
            }

            return SizeNames[index - 1];
        }

        public static string GetSizeString(
            AppearanceSize size)
        {
            return GetSizeString((int)size);
        }

        public static string GetSizeLetter(int index)
        {
            string value = GetSizeString(index);

            if (String.IsNullOrEmpty(value))
            {
                return null;
            }

            return value.Substring(0, 1);
        }

        public static string GetSizeLetter(
            AppearanceSize size)
        {
            return GetSizeLetter((int)size);
        }

        public static string[] GetSupportedSizeStrings()
        {
            return (string[])SizeNames.Clone();
        }

        public static AppearanceSize[] GetSupportedSizes()
        {
            return new AppearanceSize[]
            {
                AppearanceSize.Small,
                AppearanceSize.Medium,
                AppearanceSize.Large
            };
        }

        public static bool IsValidSize(int index)
        {
            return index >= 1 && index <= 3;
        }

        #endregion

        #region Appearance Movement System

        public string GetSpeedString()
        {
            return GetSpeedString(
                _definition.MovementRate);
        }

        public static string GetSpeedString(int index)
        {
            if (index < 0 ||
                index >= MovementRateNames.Length)
            {
                return null;
            }

            return MovementRateNames[index];
        }

        public static string GetSpeedString(
            AppearanceMovementRate movementRate)
        {
            return GetSpeedString((int)movementRate);
        }

        public static string[] GetSupportedSpeedStrings()
        {
            return (string[])MovementRateNames.Clone();
        }

        public static bool IsValidMovementRate(int index)
        {
            return index >= 0 &&
                index < MovementRateNames.Length;
        }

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

        public void GenerateModelStrings()
        {
            GenerateModelStrings(
                _definition.Size);
        }

        public void PropagateBaseModelString()
        {
            SetAllModelStrings(
                _definition.BaseModelName);
        }

        public void ClearAllModelStrings()
        {
            ModelSet.Clear();
        }

        public void SetAllModelStrings(string value)
        {
            ModelSet.SetAllModelStrings(value);
        }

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

        public static bool HasColumn(
            DataTable table,
            string columnName)
        {
            return IndexOfColumnName(
                table,
                columnName) >= 0;
        }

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

        private static string NormalizeValue(
            string value)
        {
            return String.IsNullOrEmpty(value)
                ? EmptyValue
                : value;
        }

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

        public static bool AppearanceExists(
            DataTable table,
            int rowLabel)
        {
            return FindAppearanceRow(
                table,
                rowLabel) != null;
        }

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

        public void Reset()
        {
            _definition.Reset();
        }

        public void Validate()
        {
            _definition.Validate();
        }

        public clsAppearanceWizard Clone()
        {
            return new clsAppearanceWizard(
                _definition.Clone());
        }

        #endregion
    }
}

