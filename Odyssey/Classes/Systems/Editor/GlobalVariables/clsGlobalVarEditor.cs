using System;
using System.Data;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GlobalVariables
{
    public class clsGlobalVarEditor
    {
        #region Private Fields

        private clsGlobalVars m_globals;

        private clsGlobalVars m_globalsCompare;

        private DataTable m_dtBool;

        private DataTable m_dtNumeric;

        private DataTable m_dtString;

        private string m_filePath;

        private string m_compareFilePath;

        private int m_kotorVersionIndex;

        private bool m_showOnlyDifferences;

        #endregion

        #region Constructors

        public clsGlobalVarEditor()
            : this(0)
        {
        }

        public clsGlobalVarEditor(int kotorVersionIndex)
        {
            this.m_kotorVersionIndex = kotorVersionIndex;

            this.m_filePath = string.Empty;
            this.m_compareFilePath = string.Empty;

            this.m_dtBool = CreateBooleanTable();
            this.m_dtNumeric = CreateNumericTable();
            this.m_dtString = CreateStringTable();
        }

        public clsGlobalVarEditor(
            clsGlobalVars globals,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            this.Load(globals);
        }

        public clsGlobalVarEditor(
            clsGlobalVars globals,
            string filePath,
            int kotorVersionIndex)
            : this(globals, kotorVersionIndex)
        {
            this.m_filePath = filePath ?? string.Empty;
        }

        public clsGlobalVarEditor(
            string filePath,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            this.Open(filePath);
        }

        #endregion

        #region Resource Properties

        public clsGlobalVars Globals
        {
            get
            {
                return this.m_globals;
            }
        }

        public clsGlobalVars Globals_Compare
        {
            get
            {
                return this.m_globalsCompare;
            }
        }

        public int KotorVersionIndex
        {
            get
            {
                return this.m_kotorVersionIndex;
            }
        }

        public string FilePath
        {
            get
            {
                return this.m_filePath;
            }
        }

        public string CompareFilePath
        {
            get
            {
                return this.m_compareFilePath;
            }
        }

        public bool IsLoaded
        {
            get
            {
                return this.m_globals != null;
            }
        }

        public bool HasComparison
        {
            get
            {
                return this.m_globalsCompare != null;
            }
        }

        #endregion

        #region DataTable Properties

        public DataTable BooleanTable
        {
            get
            {
                return this.m_dtBool;
            }
        }

        public DataTable NumericTable
        {
            get
            {
                return this.m_dtNumeric;
            }
        }

        public DataTable StringTable
        {
            get
            {
                return this.m_dtString;
            }
        }

        public DataView BooleanView
        {
            get
            {
                return this.m_dtBool.DefaultView;
            }
        }

        public DataView NumericView
        {
            get
            {
                return this.m_dtNumeric.DefaultView;
            }
        }

        public DataView StringView
        {
            get
            {
                return this.m_dtString.DefaultView;
            }
        }

        #endregion

        #region Count Properties

        public int BooleanCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtBool);
            }
        }

        public int NumericCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtNumeric);
            }
        }

        public int StringCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtString);
            }
        }

        public int TotalVariableCount
        {
            get
            {
                return this.BooleanCount +
                    this.NumericCount +
                    this.StringCount;
            }
        }

        public int BooleanDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtBool);
            }
        }

        public int NumericDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtNumeric);
            }
        }

        public int StringDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtString);
            }
        }

        public int TotalDifferenceCount
        {
            get
            {
                return this.BooleanDifferenceCount +
                    this.NumericDifferenceCount +
                    this.StringDifferenceCount;
            }
        }

        public bool AreResourcesIdentical
        {
            get
            {
                return this.IsLoaded &&
                    this.HasComparison &&
                    this.TotalDifferenceCount == 0;
            }
        }

        #endregion

        #region Comparison Properties

        public bool ShowOnlyDifferences
        {
            get
            {
                return this.m_showOnlyDifferences;
            }

            set
            {
                this.SetFilterState(value);
            }
        }

        #endregion

        #region Table Construction

        private static DataTable CreateBooleanTable()
        {
            return CreateVariableTable(
                "BooleanGlobals",
                "Active",
                typeof(bool));
        }

        private static DataTable CreateNumericTable()
        {
            return CreateVariableTable(
                "NumericGlobals",
                "Value",
                typeof(byte));
        }

        private static DataTable CreateStringTable()
        {
            return CreateVariableTable(
                "StringGlobals",
                "Value",
                typeof(string));
        }

        private static DataTable CreateVariableTable(
            string tableName,
            string valueColumn,
            Type dataType)
        {
            DataTable table = new DataTable(tableName);

            table.Locale = CultureInfo.InvariantCulture;
            table.CaseSensitive = true;

            DataColumn indexColumn =
                new DataColumn("ResourceIndex", typeof(int));

            indexColumn.DefaultValue = -1;

            table.Columns.Add(indexColumn);

            table.Columns.Add(
                new DataColumn("Variable", typeof(string)));

            table.Columns.Add(
                new DataColumn(valueColumn, dataType));

            table.Columns.Add(
                new DataColumn(
                    valueColumn + "_Compare",
                    dataType));

            DataColumn primaryColumn =
                new DataColumn("ExistsInPrimary", typeof(bool));

            primaryColumn.DefaultValue = true;

            table.Columns.Add(primaryColumn);

            DataColumn compareColumn =
                new DataColumn(
                    "ExistsInComparison",
                    typeof(bool));

            compareColumn.DefaultValue = false;

            table.Columns.Add(compareColumn);

            DataColumn differenceColumn =
                new DataColumn("IsDifferent", typeof(bool));

            differenceColumn.Expression =
                "IIF(ExistsInPrimary <> ExistsInComparison, " +
                "TRUE, IIF(ExistsInPrimary = FALSE, FALSE, " +
                "ISNULL(" + valueColumn + " <> " +
                valueColumn + "_Compare, TRUE)))";

            table.Columns.Add(differenceColumn);

            table.DefaultView.AllowNew = false;
            table.DefaultView.AllowDelete = false;
            table.DefaultView.AllowEdit = true;

            return table;
        }

        #endregion

        #region Resource Loading

        public void Open(string filePath)
        {
            ValidateInputFile(filePath);

            string fullPath = Path.GetFullPath(filePath);

            clsGlobalVars resource;

            using (FileStream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                resource = new clsGlobalVars(
                    stream,
                    this.m_kotorVersionIndex);
            }

            this.Load(resource);

            this.m_filePath = fullPath;
        }

        public void Load(clsGlobalVars globals)
        {
            if (globals == null)
            {
                throw new ArgumentNullException("globals");
            }

            DataTable booleanTable = CreateBooleanTable();
            DataTable numericTable = CreateNumericTable();
            DataTable stringTable = CreateStringTable();

            FillResourceTables(
                globals,
                booleanTable,
                numericTable,
                stringTable);

            this.m_globals = globals;

            this.m_dtBool = booleanTable;
            this.m_dtNumeric = numericTable;
            this.m_dtString = stringTable;

            this.m_filePath = string.Empty;
            this.m_compareFilePath = string.Empty;

            this.m_globalsCompare = null;
            this.m_showOnlyDifferences = false;
        }

        public void Reload()
        {
            if (string.IsNullOrEmpty(this.m_filePath))
            {
                throw new InvalidOperationException(
                    "No source file has been assigned.");
            }

            this.Open(this.m_filePath);
        }

        public void Refresh()
        {
            this.EnsureLoaded();

            string filePath = this.m_filePath;
            string comparePath = this.m_compareFilePath;

            clsGlobalVars comparison =
                this.m_globalsCompare;

            bool showDifferences =
                this.m_showOnlyDifferences;

            this.Load(this.m_globals);

            this.m_filePath = filePath;

            if (comparison != null)
            {
                this.LoadComparison(comparison);

                this.m_compareFilePath = comparePath;

                this.SetFilterState(showDifferences);
            }
        }

        #endregion

        #region Resource Table Population

        private static void FillResourceTables(
            clsGlobalVars resource,
            DataTable booleanTable,
            DataTable numericTable,
            DataTable stringTable)
        {
            byte[] booleanArray =
                ReadResourceBytes(resource, "ValBoolean");

            byte[] numericArray =
                ReadResourceBytes(resource, "ValNumber");

            int booleanCount =
                resource.GetListItemCount("CatBoolean");

            int numericCount =
                resource.GetListItemCount("CatNumber");

            int stringCount =
                resource.GetListItemCount("CatString");

            int stringValueCount =
                resource.GetListItemCount("ValString");

            if ((long)booleanCount >
                (long)booleanArray.Length * 8L)
            {
                throw new InvalidDataException(
                    "The Boolean value array is too small.");
            }

            if (numericCount > numericArray.Length)
            {
                throw new InvalidDataException(
                    "The numeric value array is too small.");
            }

            if (stringCount != stringValueCount)
            {
                throw new InvalidDataException(
                    "String category and value counts do not match.");
            }

            for (int i = 0; i < booleanCount; i++)
            {
                AddPrimaryRow(
                    booleanTable,
                    "Active",
                    i,
                    ReadVariableName(
                        resource,
                        "CatBoolean",
                        i),
                    GetBit(i, booleanArray));
            }

            for (int i = 0; i < numericCount; i++)
            {
                AddPrimaryRow(
                    numericTable,
                    "Value",
                    i,
                    ReadVariableName(
                        resource,
                        "CatNumber",
                        i),
                    numericArray[i]);
            }

            for (int i = 0; i < stringCount; i++)
            {
                string value = resource.GetNodeValue(
                    GetNodePath(
                        "ValString",
                        i,
                        "String")) as string;

                if (value == null)
                {
                    throw new InvalidDataException(
                        "Invalid string global at index " +
                        i.ToString());
                }

                AddPrimaryRow(
                    stringTable,
                    "Value",
                    i,
                    ReadVariableName(
                        resource,
                        "CatString",
                        i),
                    value);
            }

            ValidateUniqueNames(booleanTable);
            ValidateUniqueNames(numericTable);
            ValidateUniqueNames(stringTable);

            booleanTable.AcceptChanges();
            numericTable.AcceptChanges();
            stringTable.AcceptChanges();
        }

        private static void AddPrimaryRow(
            DataTable table,
            string valueColumn,
            int resourceIndex,
            string variableName,
            object value)
        {
            DataRow row = table.NewRow();

            row["ResourceIndex"] = resourceIndex;
            row["Variable"] = variableName;
            row[valueColumn] = value;

            row["ExistsInPrimary"] = true;
            row["ExistsInComparison"] = false;

            table.Rows.Add(row);
        }

        private static string ReadVariableName(
            clsGlobalVars resource,
            string category,
            int index)
        {
            string name = resource.GetNodeValue(
                GetNodePath(category, index, "Name"))
                as string;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidDataException(
                    "Invalid global variable name in " +
                    category + " at index " +
                    index.ToString());
            }

            return name;
        }

        private static string GetNodePath(
            string listName,
            int index,
            string fieldName)
        {
            return listName +
                "(" +
                index.ToString(
                    CultureInfo.InvariantCulture) +
                ")." +
                fieldName;
        }

        #endregion

        #region Binary Value Access

        private static byte[] ReadResourceBytes(
            clsGlobalVars resource,
            string nodePath)
        {
            GFFVoid value =
                resource.GetNodeValue(nodePath) as GFFVoid;

            if (value == null || value.bytes == null)
            {
                throw new InvalidDataException(
                    "Missing or invalid binary field: " +
                    nodePath);
            }

            return (byte[])value.bytes.Clone();
        }

        private static void WriteResourceBytes(
            clsGlobalVars resource,
            string nodePath,
            byte[] bytes)
        {
            GFFVoid value =
                resource.GetNodeValue(nodePath) as GFFVoid;

            if (value == null)
            {
                throw new InvalidDataException(
                    "Invalid binary field: " + nodePath);
            }

            value.bytes = (byte[])bytes.Clone();
            value.size = bytes.Length;

            resource.SetNodeValue(nodePath, value);
        }

        #endregion

        #region Boolean Bit Management

        public static bool GetBit(
            int bitNumber,
            byte[] booleanArray)
        {
            ValidateBitIndex(bitNumber, booleanArray);

            int byteIndex = bitNumber / 8;
            int bitIndex = bitNumber % 8;

            int mask = 1 << bitIndex;

            return (booleanArray[byteIndex] & mask) != 0;
        }

        public static void SetBit(
            int bitNumber,
            bool state,
            byte[] booleanArray)
        {
            ValidateBitIndex(bitNumber, booleanArray);

            int byteIndex = bitNumber / 8;
            int bitIndex = bitNumber % 8;

            int mask = 1 << bitIndex;

            if (state)
            {
                booleanArray[byteIndex] = (byte)
                    (booleanArray[byteIndex] | mask);
            }
            else
            {
                booleanArray[byteIndex] = (byte)
                    (booleanArray[byteIndex] & ~mask);
            }
        }

        private static void ValidateBitIndex(
            int bitNumber,
            byte[] booleanArray)
        {
            if (booleanArray == null)
            {
                throw new ArgumentNullException(
                    "booleanArray");
            }

            if (bitNumber < 0 ||
                (long)bitNumber >=
                (long)booleanArray.Length * 8L)
            {
                throw new ArgumentOutOfRangeException(
                    "bitNumber");
            }
        }

        #endregion

        #region Variable Retrieval

        public bool GetBoolean(string variableName)
        {
            return (bool)this.GetRequiredRow(
                this.m_dtBool,
                variableName)["Active"];
        }

        public byte GetNumeric(string variableName)
        {
            return (byte)this.GetRequiredRow(
                this.m_dtNumeric,
                variableName)["Value"];
        }

        public string GetString(string variableName)
        {
            return (string)this.GetRequiredRow(
                this.m_dtString,
                variableName)["Value"];
        }

        public bool GetBoolean(int resourceIndex)
        {
            return (bool)this.GetRequiredRow(
                this.m_dtBool,
                resourceIndex)["Active"];
        }

        public byte GetNumeric(int resourceIndex)
        {
            return (byte)this.GetRequiredRow(
                this.m_dtNumeric,
                resourceIndex)["Value"];
        }

        public string GetString(int resourceIndex)
        {
            return (string)this.GetRequiredRow(
                this.m_dtString,
                resourceIndex)["Value"];
        }

        #endregion

        #region Variable Modification

        public void SetBoolean(
            string variableName,
            bool value)
        {
            this.GetRequiredRow(
                this.m_dtBool,
                variableName)["Active"] = value;
        }

        public void SetNumeric(
            string variableName,
            byte value)
        {
            this.GetRequiredRow(
                this.m_dtNumeric,
                variableName)["Value"] = value;
        }

        public void SetNumeric(
            string variableName,
            int value)
        {
            if (value < byte.MinValue ||
                value > byte.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "value",
                    "Numeric globals must be between 0 and 255.");
            }

            this.SetNumeric(variableName, (byte)value);
        }

        public void SetString(
            string variableName,
            string value)
        {
            this.GetRequiredRow(
                this.m_dtString,
                variableName)["Value"] =
                value ?? string.Empty;
        }

        public void SetBoolean(
            int resourceIndex,
            bool value)
        {
            this.GetRequiredRow(
                this.m_dtBool,
                resourceIndex)["Active"] = value;
        }

        public void SetNumeric(
            int resourceIndex,
            byte value)
        {
            this.GetRequiredRow(
                this.m_dtNumeric,
                resourceIndex)["Value"] = value;
        }

        public void SetString(
            int resourceIndex,
            string value)
        {
            this.GetRequiredRow(
                this.m_dtString,
                resourceIndex)["Value"] =
                value ?? string.Empty;
        }

        public bool ToggleBoolean(string variableName)
        {
            bool value = !this.GetBoolean(variableName);

            this.SetBoolean(variableName, value);

            return value;
        }

        #endregion

        #region Variable Searching

        public bool ContainsBoolean(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtBool,
                variableName) != null;
        }

        public bool ContainsNumeric(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtNumeric,
                variableName) != null;
        }

        public bool ContainsString(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtString,
                variableName) != null;
        }

        public string[] GetBooleanNames()
        {
            return GetVariableNames(this.m_dtBool);
        }

        public string[] GetNumericNames()
        {
            return GetVariableNames(this.m_dtNumeric);
        }

        public string[] GetStringNames()
        {
            return GetVariableNames(this.m_dtString);
        }

        private static string[] GetVariableNames(
            DataTable table)
        {
            List<string> names = new List<string>();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted &&
                    (bool)row["ExistsInPrimary"])
                {
                    names.Add((string)row["Variable"]);
                }
            }

            return names.ToArray();
        }

        private static DataRow FindPrimaryRow(
            DataTable table,
            string variableName)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (!(bool)row["ExistsInPrimary"])
                {
                    continue;
                }

                if (string.Equals(
                    (string)row["Variable"],
                    variableName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }

            return null;
        }

        private DataRow GetRequiredRow(
            DataTable table,
            string variableName)
        {
            this.EnsureLoaded();

            DataRow row =
                FindPrimaryRow(table, variableName);

            if (row == null)
            {
                throw new KeyNotFoundException(
                    "Global variable not found: " +
                    variableName);
            }

            return row;
        }

        private DataRow GetRequiredRow(
            DataTable table,
            int resourceIndex)
        {
            this.EnsureLoaded();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if ((bool)row["ExistsInPrimary"] &&
                    (int)row["ResourceIndex"] ==
                    resourceIndex)
                {
                    return row;
                }
            }

            throw new ArgumentOutOfRangeException(
                "resourceIndex");
        }

        #endregion

        #region Comparison Loading

        public void OpenComparison(string filePath)
        {
            this.EnsureLoaded();

            ValidateInputFile(filePath);

            string fullPath = Path.GetFullPath(filePath);

            clsGlobalVars resource;

            using (FileStream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read))
            {
                resource = new clsGlobalVars(
                    stream,
                    this.m_kotorVersionIndex);
            }

            this.LoadComparison(resource);

            this.m_compareFilePath = fullPath;
        }

        public void LoadComparison(
            clsGlobalVars comparison)
        {
            this.EnsureLoaded();

            if (comparison == null)
            {
                throw new ArgumentNullException(
                    "comparison");
            }

            DataTable booleanTable = CreateBooleanTable();
            DataTable numericTable = CreateNumericTable();
            DataTable stringTable = CreateStringTable();

            FillResourceTables(
                comparison,
                booleanTable,
                numericTable,
                stringTable);

            this.ClearComparison();

            CompareTables(
                this.m_dtBool,
                booleanTable,
                "Active");

            CompareTables(
                this.m_dtNumeric,
                numericTable,
                "Value");

            CompareTables(
                this.m_dtString,
                stringTable,
                "Value");

            this.m_globalsCompare = comparison;

            this.SetFilterState(true);
        }

        private static void CompareTables(
            DataTable primary,
            DataTable comparison,
            string valueColumn)
        {
            string compareColumn =
                valueColumn + "_Compare";

            Dictionary<string, DataRow> primaryRows =
                new Dictionary<string, DataRow>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in primary.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if ((bool)row["ExistsInPrimary"])
                {
                    primaryRows.Add(
                        (string)row["Variable"],
                        row);
                }
            }

            foreach (DataRow compareRow in comparison.Rows)
            {
                string name =
                    (string)compareRow["Variable"];

                DataRow primaryRow;

                if (primaryRows.TryGetValue(
                    name,
                    out primaryRow))
                {
                    primaryRow[compareColumn] =
                        compareRow[valueColumn];

                    primaryRow["ExistsInComparison"] =
                        true;
                }
                else
                {
                    DataRow row = primary.NewRow();

                    row["ResourceIndex"] = -1;
                    row["Variable"] = name;

                    row[valueColumn] = DBNull.Value;

                    row[compareColumn] =
                        compareRow[valueColumn];

                    row["ExistsInPrimary"] = false;
                    row["ExistsInComparison"] = true;

                    primary.Rows.Add(row);
                }
            }
        }

        #endregion

        #region Comparison Removal

        public void ClearComparison()
        {
            this.SetFilterState(false);

            ClearComparisonTable(
                this.m_dtBool,
                "Active");

            ClearComparisonTable(
                this.m_dtNumeric,
                "Value");

            ClearComparisonTable(
                this.m_dtString,
                "Value");

            this.m_globalsCompare = null;
            this.m_compareFilePath = string.Empty;
        }

        private static void ClearComparisonTable(
            DataTable table,
            string valueColumn)
        {
            for (int i = table.Rows.Count - 1;
                i >= 0;
                i--)
            {
                DataRow row = table.Rows[i];

                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (!(bool)row["ExistsInPrimary"])
                {
                    table.Rows.RemoveAt(i);
                }
                else
                {
                    row[valueColumn + "_Compare"] =
                        DBNull.Value;

                    row["ExistsInComparison"] = false;
                }
            }
        }

        #endregion

        #region Comparison Filtering

        public void SetFilterState(bool active)
        {
            if (active && !this.HasComparison)
            {
                throw new InvalidOperationException(
                    "No comparison resource is loaded.");
            }

            this.m_showOnlyDifferences = active;

            string filter = active
                ? "IsDifferent = TRUE"
                : string.Empty;

            this.BooleanView.RowFilter = filter;
            this.NumericView.RowFilter = filter;
            this.StringView.RowFilter = filter;
        }

        public void ShowDifferences()
        {
            this.SetFilterState(true);
        }

        public void ShowAllVariables()
        {
            this.SetFilterState(false);
        }

        private static int CountPrimaryRows(
            DataTable table)
        {
            return table.Select(
                "ExistsInPrimary = TRUE").Length;
        }

        private int CountDifferences(DataTable table)
        {
            if (!this.HasComparison)
            {
                return 0;
            }

            return table.Select(
                "IsDifferent = TRUE").Length;
        }

        public DataRow[] GetBooleanDifferences()
        {
            return this.GetDifferences(this.m_dtBool);
        }

        public DataRow[] GetNumericDifferences()
        {
            return this.GetDifferences(this.m_dtNumeric);
        }

        public DataRow[] GetStringDifferences()
        {
            return this.GetDifferences(this.m_dtString);
        }

        private DataRow[] GetDifferences(DataTable table)
        {
            if (!this.HasComparison)
            {
                return new DataRow[0];
            }

            return table.Select("IsDifferent = TRUE");
        }

        #endregion

        #region Comparison Value Transfer

        public void CopyComparisonBoolean(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtBool,
                variableName,
                "Active");
        }

        public void CopyComparisonNumeric(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtNumeric,
                variableName,
                "Value");
        }

        public void CopyComparisonString(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtString,
                variableName,
                "Value");
        }

        private void CopyComparisonValue(
            DataTable table,
            string variableName,
            string valueColumn)
        {
            if (!this.HasComparison)
            {
                throw new InvalidOperationException(
                    "No comparison resource is loaded.");
            }

            DataRow row =
                this.GetRequiredRow(table, variableName);

            if (!(bool)row["ExistsInComparison"])
            {
                throw new InvalidOperationException(
                    "The variable does not exist in the " +
                    "comparison resource.");
            }

            row[valueColumn] =
                row[valueColumn + "_Compare"];
        }

        public int CopyAllComparisonValues()
        {
            if (!this.HasComparison)
            {
                throw new InvalidOperationException(
                    "No comparison resource is loaded.");
            }

            int count = 0;

            count += CopyMatchingValues(
                this.m_dtBool,
                "Active");

            count += CopyMatchingValues(
                this.m_dtNumeric,
                "Value");

            count += CopyMatchingValues(
                this.m_dtString,
                "Value");

            return count;
        }

        private static int CopyMatchingValues(
            DataTable table,
            string valueColumn)
        {
            int count = 0;

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (!(bool)row["ExistsInPrimary"] ||
                    !(bool)row["ExistsInComparison"])
                {
                    continue;
                }

                object value =
                    row[valueColumn + "_Compare"];

                if (!object.Equals(row[valueColumn], value))
                {
                    row[valueColumn] = value;

                    count++;
                }
            }

            return count;
        }

        #endregion

        #region Validation

        public void Validate()
        {
            this.EnsureLoaded();

            ValidateTable(
                this.m_dtBool,
                "Active",
                this.m_globals,
                "CatBoolean");

            ValidateTable(
                this.m_dtNumeric,
                "Value",
                this.m_globals,
                "CatNumber");

            ValidateTable(
                this.m_dtString,
                "Value",
                this.m_globals,
                "CatString");
        }

        private static void ValidateTable(
            DataTable table,
            string valueColumn,
            clsGlobalVars resource,
            string category)
        {
            int expectedCount =
                resource.GetListItemCount(category);

            HashSet<int> indices =
                new HashSet<int>();

            ValidateUniqueNames(table);

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    throw new InvalidOperationException(
                        "Global variable deletion is not supported.");
                }

                row.EndEdit();

                if (!(bool)row["ExistsInPrimary"])
                {
                    if ((int)row["ResourceIndex"] != -1)
                    {
                        throw new InvalidDataException(
                            "Invalid comparison-only resource index.");
                    }

                    continue;
                }

                int index = (int)row["ResourceIndex"];

                if (index < 0 || index >= expectedCount)
                {
                    throw new InvalidDataException(
                        "Invalid resource index in " + category);
                }

                if (!indices.Add(index))
                {
                    throw new InvalidDataException(
                        "Duplicate resource index in " + category);
                }

                string expectedName =
                    ReadVariableName(
                        resource,
                        category,
                        index);

                if (!string.Equals(
                    expectedName,
                    (string)row["Variable"],
                    StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "The original variable name has changed: " +
                        expectedName);
                }

                if (row.IsNull(valueColumn))
                {
                    throw new InvalidDataException(
                        "Missing value for variable: " +
                        row["Variable"].ToString());
                }

                if (row.HasErrors)
                {
                    throw new InvalidDataException(
                        "The variable contains validation errors: " +
                        row["Variable"].ToString());
                }
            }

            if (indices.Count != expectedCount)
            {
                throw new InvalidDataException(
                    "The variable table no longer matches " +
                    "the original resource.");
            }
        }

        private static void ValidateUniqueNames(
            DataTable table)
        {
            HashSet<string> names =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                string name = row["Variable"] as string;

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new InvalidDataException(
                        "A global variable has no valid name.");
                }

                if (!names.Add(name))
                {
                    throw new InvalidDataException(
                        "Duplicate global variable: " + name);
                }
            }
        }

        public bool IsValid()
        {
            try
            {
                this.Validate();

                return true;
            }
            catch (InvalidDataException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private void EnsureLoaded()
        {
            if (!this.IsLoaded)
            {
                throw new InvalidOperationException(
                    "No global variable resource is loaded.");
            }
        }

        private static void ValidateInputFile(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The global variable resource was not found.",
                    filePath);
            }
        }

        #endregion

        #region Resource Synchronization

        public void ApplyChanges()
        {
            this.Validate();

            byte[] booleanArray =
                ReadResourceBytes(
                    this.m_globals,
                    "ValBoolean");

            byte[] numericArray =
                ReadResourceBytes(
                    this.m_globals,
                    "ValNumber");

            if ((long)this.BooleanCount >
                (long)booleanArray.Length * 8L)
            {
                throw new InvalidDataException(
                    "Invalid Boolean value array length.");
            }

            if (this.NumericCount > numericArray.Length)
            {
                throw new InvalidDataException(
                    "Invalid numeric value array length.");
            }

            foreach (DataRow row in this.m_dtBool.Rows)
            {
                if (!(bool)row["ExistsInPrimary"])
                {
                    continue;
                }

                SetBit(
                    (int)row["ResourceIndex"],
                    (bool)row["Active"],
                    booleanArray);
            }

            foreach (DataRow row in this.m_dtNumeric.Rows)
            {
                if (!(bool)row["ExistsInPrimary"])
                {
                    continue;
                }

                numericArray[(int)row["ResourceIndex"]] =
                    (byte)row["Value"];
            }

            WriteResourceBytes(
                this.m_globals,
                "ValBoolean",
                booleanArray);

            WriteResourceBytes(
                this.m_globals,
                "ValNumber",
                numericArray);

            foreach (DataRow row in this.m_dtString.Rows)
            {
                if (!(bool)row["ExistsInPrimary"])
                {
                    continue;
                }

                int index = (int)row["ResourceIndex"];

                this.m_globals.SetNodeValue(
                    GetNodePath(
                        "ValString",
                        index,
                        "String"),
                    (string)row["Value"]);
            }
        }

        #endregion

        #region File Saving

        public void Save()
        {
            if (string.IsNullOrWhiteSpace(this.m_filePath))
            {
                throw new InvalidOperationException(
                    "No output file has been assigned.");
            }

            this.SaveAs(this.m_filePath, true);
        }

        public void SaveAs(string filePath)
        {
            this.SaveAs(filePath, false);
        }

        public void SaveAs(
            string filePath,
            bool overwriteExisting)
        {
            this.EnsureLoaded();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (File.Exists(fullPath) &&
                !overwriteExisting)
            {
                throw new IOException(
                    "The output file already exists: " +
                    fullPath);
            }

            this.ApplyChanges();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                this.m_globals.WriteFile(
                    temporaryPath,
                    "GVT");

                if (File.Exists(fullPath))
                {
                    if (!overwriteExisting)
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

                this.m_filePath = fullPath;

                this.m_dtBool.AcceptChanges();
                this.m_dtNumeric.AcceptChanges();
                this.m_dtString.AcceptChanges();
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        #endregion

        #region Change Management

        public void DiscardChanges()
        {
            this.Refresh();
        }

        public void Close()
        {
            this.m_globals = null;
            this.m_globalsCompare = null;

            this.m_filePath = string.Empty;
            this.m_compareFilePath = string.Empty;

            this.m_showOnlyDifferences = false;

            this.m_dtBool = CreateBooleanTable();
            this.m_dtNumeric = CreateNumericTable();
            this.m_dtString = CreateStringTable();
        }

        #endregion

        #region Information

        public string GetInformation()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "Global Variable Editor\r\n" +
                "Game version index: {0}\r\n" +
                "File: {1}\r\n" +
                "Boolean variables: {2}\r\n" +
                "Numeric variables: {3}\r\n" +
                "String variables: {4}\r\n" +
                "Total variables: {5}\r\n" +
                "Comparison loaded: {6}",
                this.KotorVersionIndex,
                this.FilePath,
                this.BooleanCount,
                this.NumericCount,
                this.StringCount,
                this.TotalVariableCount,
                this.HasComparison);
        }

        public string GetComparisonInformation()
        {
            if (!this.HasComparison)
            {
                return "No comparison resource is loaded.";
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                "Global Variable Comparison\r\n" +
                "Primary file: {0}\r\n" +
                "Comparison file: {1}\r\n" +
                "Boolean differences: {2}\r\n" +
                "Numeric differences: {3}\r\n" +
                "String differences: {4}\r\n" +
                "Total differences: {5}\r\n" +
                "Identical: {6}",
                this.FilePath,
                this.CompareFilePath,
                this.BooleanDifferenceCount,
                this.NumericDifferenceCount,
                this.StringDifferenceCount,
                this.TotalDifferenceCount,
                this.AreResourcesIdentical);
        }

        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion
    }
}