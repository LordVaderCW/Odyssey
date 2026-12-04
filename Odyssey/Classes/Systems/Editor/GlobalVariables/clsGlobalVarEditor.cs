// Odyssey SDK: clsGlobalVarEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Data;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.GlobalVariables
{
    /// <summary>Provides global var editor functionality in the Odyssey.Classes.Systems.Editor.GlobalVariables namespace.</summary>
    public class clsGlobalVarEditor
    {
        #region Private Fields

        /// <summary>Stores the m globals.</summary>
        private clsGlobalVars m_globals;

        /// <summary>Stores the m globals compare.</summary>
        private clsGlobalVars m_globalsCompare;

        /// <summary>Stores the m dt bool.</summary>
        private DataTable m_dtBool;

        /// <summary>Stores the m dt numeric.</summary>
        private DataTable m_dtNumeric;

        /// <summary>Stores the m dt string.</summary>
        private DataTable m_dtString;

        /// <summary>Stores the m file path.</summary>
        private string m_filePath;

        /// <summary>Stores the m compare file path.</summary>
        private string m_compareFilePath;

        /// <summary>Stores the m kotor version index.</summary>
        private int m_kotorVersionIndex;

        /// <summary>Stores the m show only differences.</summary>
        private bool m_showOnlyDifferences;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsGlobalVarEditor</c>.</summary>
        public clsGlobalVarEditor()
            : this(0)
        {
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVarEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsGlobalVarEditor(int kotorVersionIndex)
        {
            this.m_kotorVersionIndex = kotorVersionIndex;

            this.m_filePath = string.Empty;
            this.m_compareFilePath = string.Empty;

            this.m_dtBool = CreateBooleanTable();
            this.m_dtNumeric = CreateNumericTable();
            this.m_dtString = CreateStringTable();
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVarEditor</c>.</summary>
        /// <param name="globals">The globals value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsGlobalVarEditor(
            clsGlobalVars globals,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            this.Load(globals);
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVarEditor</c>.</summary>
        /// <param name="globals">The globals value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsGlobalVarEditor(
            clsGlobalVars globals,
            string filePath,
            int kotorVersionIndex)
            : this(globals, kotorVersionIndex)
        {
            this.m_filePath = filePath ?? string.Empty;
        }

        /// <summary>Initializes a new instance of <c>clsGlobalVarEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsGlobalVarEditor(
            string filePath,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            this.Open(filePath);
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the globals.</summary>
        public clsGlobalVars Globals
        {
            get
            {
                return this.m_globals;
            }
        }

        /// <summary>Gets the globals compare.</summary>
        public clsGlobalVars Globals_Compare
        {
            get
            {
                return this.m_globalsCompare;
            }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get
            {
                return this.m_kotorVersionIndex;
            }
        }

        /// <summary>Gets the file path.</summary>
        public string FilePath
        {
            get
            {
                return this.m_filePath;
            }
        }

        /// <summary>Gets the compare file path.</summary>
        public string CompareFilePath
        {
            get
            {
                return this.m_compareFilePath;
            }
        }

        /// <summary>Gets whether the loaded condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLoaded
        {
            get
            {
                return this.m_globals != null;
            }
        }

        /// <summary>Gets whether this object has comparison.</summary>
        public bool HasComparison
        {
            get
            {
                return this.m_globalsCompare != null;
            }
        }

        #endregion

        #region DataTable Properties

        /// <summary>Gets the boolean table.</summary>
        public DataTable BooleanTable
        {
            get
            {
                return this.m_dtBool;
            }
        }

        /// <summary>Gets the numeric table.</summary>
        public DataTable NumericTable
        {
            get
            {
                return this.m_dtNumeric;
            }
        }

        /// <summary>Gets the string table.</summary>
        public DataTable StringTable
        {
            get
            {
                return this.m_dtString;
            }
        }

        /// <summary>Gets the boolean view.</summary>
        public DataView BooleanView
        {
            get
            {
                return this.m_dtBool.DefaultView;
            }
        }

        /// <summary>Gets the numeric view.</summary>
        public DataView NumericView
        {
            get
            {
                return this.m_dtNumeric.DefaultView;
            }
        }

        /// <summary>Gets the string view.</summary>
        public DataView StringView
        {
            get
            {
                return this.m_dtString.DefaultView;
            }
        }

        #endregion

        #region Count Properties

        /// <summary>Gets the boolean count.</summary>
        public int BooleanCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtBool);
            }
        }

        /// <summary>Gets the numeric count.</summary>
        public int NumericCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtNumeric);
            }
        }

        /// <summary>Gets the string count.</summary>
        public int StringCount
        {
            get
            {
                return CountPrimaryRows(this.m_dtString);
            }
        }

        /// <summary>Gets the total variable count.</summary>
        public int TotalVariableCount
        {
            get
            {
                return this.BooleanCount +
                    this.NumericCount +
                    this.StringCount;
            }
        }

        /// <summary>Gets the boolean difference count.</summary>
        public int BooleanDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtBool);
            }
        }

        /// <summary>Gets the numeric difference count.</summary>
        public int NumericDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtNumeric);
            }
        }

        /// <summary>Gets the string difference count.</summary>
        public int StringDifferenceCount
        {
            get
            {
                return CountDifferences(this.m_dtString);
            }
        }

        /// <summary>Gets the total difference count.</summary>
        public int TotalDifferenceCount
        {
            get
            {
                return this.BooleanDifferenceCount +
                    this.NumericDifferenceCount +
                    this.StringDifferenceCount;
            }
        }

        /// <summary>Gets the are resources identical.</summary>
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

        /// <summary>Gets or sets the show only differences.</summary>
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

        /// <summary>Creates boolean table.</summary>
        /// <returns>The value of <c>CreateVariableTable( &quot;BooleanGlobals&quot;, &quot;Active&quot;, typeof(bool))</c>.</returns>
        private static DataTable CreateBooleanTable()
        {
            return CreateVariableTable(
                "BooleanGlobals",
                "Active",
                typeof(bool));
        }

        /// <summary>Creates numeric table.</summary>
        /// <returns>The value of <c>CreateVariableTable( &quot;NumericGlobals&quot;, &quot;Value&quot;, typeof(byte))</c>.</returns>
        private static DataTable CreateNumericTable()
        {
            return CreateVariableTable(
                "NumericGlobals",
                "Value",
                typeof(byte));
        }

        /// <summary>Creates string table.</summary>
        /// <returns>The value of <c>CreateVariableTable( &quot;StringGlobals&quot;, &quot;Value&quot;, typeof(string))</c>.</returns>
        private static DataTable CreateStringTable()
        {
            return CreateVariableTable(
                "StringGlobals",
                "Value",
                typeof(string));
        }

        /// <summary>Creates variable table.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="valueColumn">The value column value.</param>
        /// <param name="dataType">The data type value.</param>
        /// <returns>The value of <c>table</c>.</returns>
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

        /// <summary>Opens the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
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

        /// <summary>Loads the current object.</summary>
        /// <param name="globals">The globals value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: globals.</exception>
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

        /// <summary>Reloads the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No source file has been assigned..</exception>
        public void Reload()
        {
            if (string.IsNullOrEmpty(this.m_filePath))
            {
                throw new InvalidOperationException(
                    "No source file has been assigned.");
            }

            this.Open(this.m_filePath);
        }

        /// <summary>Refreshes the current object.</summary>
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

        /// <summary>Performs the fill resource tables operation.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="booleanTable">The boolean table value.</param>
        /// <param name="numericTable">The numeric table value.</param>
        /// <param name="stringTable">The string table value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The Boolean value array is too small.; The numeric value array is too small.; String category and value counts do not match..</exception>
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

        /// <summary>Adds primary row.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="valueColumn">The value column value.</param>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Reads variable name.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="category">The category value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>name</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets node path.</summary>
        /// <param name="listName">The list name value.</param>
        /// <param name="index">The index value.</param>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads resource bytes.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="nodePath">The node path value.</param>
        /// <returns>The value of <c>(byte[])value.bytes.Clone()</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Writes resource bytes.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="nodePath">The node path value.</param>
        /// <param name="bytes">The bytes bytes.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets bit.</summary>
        /// <param name="bitNumber">The bit number value.</param>
        /// <param name="booleanArray">The boolean array bytes.</param>
        /// <returns>The value of <c>(booleanArray[byteIndex] &amp; mask) != 0</c>.</returns>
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

        /// <summary>Sets bit.</summary>
        /// <param name="bitNumber">The bit number value.</param>
        /// <param name="state">The state value.</param>
        /// <param name="booleanArray">The boolean array bytes.</param>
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

        /// <summary>Validates bit index.</summary>
        /// <param name="bitNumber">The bit number value.</param>
        /// <param name="booleanArray">The boolean array bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: booleanArray.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bitNumber.</exception>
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

        /// <summary>Gets boolean.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>(bool)this.GetRequiredRow( this.m_dtBool, variableName)[&quot;Active&quot;]</c>.</returns>
        public bool GetBoolean(string variableName)
        {
            return (bool)this.GetRequiredRow(
                this.m_dtBool,
                variableName)["Active"];
        }

        /// <summary>Gets numeric.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>(byte)this.GetRequiredRow( this.m_dtNumeric, variableName)[&quot;Value&quot;]</c>.</returns>
        public byte GetNumeric(string variableName)
        {
            return (byte)this.GetRequiredRow(
                this.m_dtNumeric,
                variableName)["Value"];
        }

        /// <summary>Gets string.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>(string)this.GetRequiredRow( this.m_dtString, variableName)[&quot;Value&quot;]</c>.</returns>
        public string GetString(string variableName)
        {
            return (string)this.GetRequiredRow(
                this.m_dtString,
                variableName)["Value"];
        }

        /// <summary>Gets boolean.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>(bool)this.GetRequiredRow( this.m_dtBool, resourceIndex)[&quot;Active&quot;]</c>.</returns>
        public bool GetBoolean(int resourceIndex)
        {
            return (bool)this.GetRequiredRow(
                this.m_dtBool,
                resourceIndex)["Active"];
        }

        /// <summary>Gets numeric.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>(byte)this.GetRequiredRow( this.m_dtNumeric, resourceIndex)[&quot;Value&quot;]</c>.</returns>
        public byte GetNumeric(int resourceIndex)
        {
            return (byte)this.GetRequiredRow(
                this.m_dtNumeric,
                resourceIndex)["Value"];
        }

        /// <summary>Gets string.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>(string)this.GetRequiredRow( this.m_dtString, resourceIndex)[&quot;Value&quot;]</c>.</returns>
        public string GetString(int resourceIndex)
        {
            return (string)this.GetRequiredRow(
                this.m_dtString,
                resourceIndex)["Value"];
        }

        #endregion

        #region Variable Modification

        /// <summary>Sets boolean.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="value">The value value.</param>
        public void SetBoolean(
            string variableName,
            bool value)
        {
            this.GetRequiredRow(
                this.m_dtBool,
                variableName)["Active"] = value;
        }

        /// <summary>Sets numeric.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="value">The value value.</param>
        public void SetNumeric(
            string variableName,
            byte value)
        {
            this.GetRequiredRow(
                this.m_dtNumeric,
                variableName)["Value"] = value;
        }

        /// <summary>Sets numeric.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: value.</exception>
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

        /// <summary>Sets string.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="value">The value value.</param>
        public void SetString(
            string variableName,
            string value)
        {
            this.GetRequiredRow(
                this.m_dtString,
                variableName)["Value"] =
                value ?? string.Empty;
        }

        /// <summary>Sets boolean.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="value">The value value.</param>
        public void SetBoolean(
            int resourceIndex,
            bool value)
        {
            this.GetRequiredRow(
                this.m_dtBool,
                resourceIndex)["Active"] = value;
        }

        /// <summary>Sets numeric.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="value">The value value.</param>
        public void SetNumeric(
            int resourceIndex,
            byte value)
        {
            this.GetRequiredRow(
                this.m_dtNumeric,
                resourceIndex)["Value"] = value;
        }

        /// <summary>Sets string.</summary>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <param name="value">The value value.</param>
        public void SetString(
            int resourceIndex,
            string value)
        {
            this.GetRequiredRow(
                this.m_dtString,
                resourceIndex)["Value"] =
                value ?? string.Empty;
        }

        /// <summary>Performs the toggle boolean operation.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        public bool ToggleBoolean(string variableName)
        {
            bool value = !this.GetBoolean(variableName);

            this.SetBoolean(variableName, value);

            return value;
        }

        #endregion

        #region Variable Searching

        /// <summary>Evaluates the ContainsBoolean predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>FindPrimaryRow( this.m_dtBool, variableName) != null</c>.</returns>
        public bool ContainsBoolean(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtBool,
                variableName) != null;
        }

        /// <summary>Evaluates the ContainsNumeric predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>FindPrimaryRow( this.m_dtNumeric, variableName) != null</c>.</returns>
        public bool ContainsNumeric(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtNumeric,
                variableName) != null;
        }

        /// <summary>Evaluates the ContainsString predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>FindPrimaryRow( this.m_dtString, variableName) != null</c>.</returns>
        public bool ContainsString(string variableName)
        {
            return FindPrimaryRow(
                this.m_dtString,
                variableName) != null;
        }

        /// <summary>Gets boolean names.</summary>
        /// <returns>The value of <c>GetVariableNames(this.m_dtBool)</c>.</returns>
        public string[] GetBooleanNames()
        {
            return GetVariableNames(this.m_dtBool);
        }

        /// <summary>Gets numeric names.</summary>
        /// <returns>The value of <c>GetVariableNames(this.m_dtNumeric)</c>.</returns>
        public string[] GetNumericNames()
        {
            return GetVariableNames(this.m_dtNumeric);
        }

        /// <summary>Gets string names.</summary>
        /// <returns>The value of <c>GetVariableNames(this.m_dtString)</c>.</returns>
        public string[] GetStringNames()
        {
            return GetVariableNames(this.m_dtString);
        }

        /// <summary>Gets variable names.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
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

        /// <summary>Finds primary row.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The resulting <c>DataRow</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets required row.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="variableName">The variable name value.</param>
        /// <returns>The value of <c>row</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets required row.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="resourceIndex">The resource index value.</param>
        /// <returns>The value of <c>row</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: resourceIndex.</exception>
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

        /// <summary>Opens comparison.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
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

        /// <summary>Loads comparison.</summary>
        /// <param name="comparison">The comparison value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: comparison.</exception>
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

        /// <summary>Compares tables.</summary>
        /// <param name="primary">The primary value.</param>
        /// <param name="comparison">The comparison value.</param>
        /// <param name="valueColumn">The value column value.</param>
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

        /// <summary>Clears comparison.</summary>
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

        /// <summary>Clears comparison table.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="valueColumn">The value column value.</param>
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

        /// <summary>Sets filter state.</summary>
        /// <param name="active">The active value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: No comparison resource is loaded..</exception>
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

        /// <summary>Shows differences.</summary>
        public void ShowDifferences()
        {
            this.SetFilterState(true);
        }

        /// <summary>Shows all variables.</summary>
        public void ShowAllVariables()
        {
            this.SetFilterState(false);
        }

        /// <summary>Performs the count primary rows operation.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>table.Select( &quot;ExistsInPrimary = TRUE&quot;).Length</c>.</returns>
        private static int CountPrimaryRows(
            DataTable table)
        {
            return table.Select(
                "ExistsInPrimary = TRUE").Length;
        }

        /// <summary>Performs the count differences operation.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int CountDifferences(DataTable table)
        {
            if (!this.HasComparison)
            {
                return 0;
            }

            return table.Select(
                "IsDifferent = TRUE").Length;
        }

        /// <summary>Gets boolean differences.</summary>
        /// <returns>The value of <c>this.GetDifferences(this.m_dtBool)</c>.</returns>
        public DataRow[] GetBooleanDifferences()
        {
            return this.GetDifferences(this.m_dtBool);
        }

        /// <summary>Gets numeric differences.</summary>
        /// <returns>The value of <c>this.GetDifferences(this.m_dtNumeric)</c>.</returns>
        public DataRow[] GetNumericDifferences()
        {
            return this.GetDifferences(this.m_dtNumeric);
        }

        /// <summary>Gets string differences.</summary>
        /// <returns>The value of <c>this.GetDifferences(this.m_dtString)</c>.</returns>
        public DataRow[] GetStringDifferences()
        {
            return this.GetDifferences(this.m_dtString);
        }

        /// <summary>Gets differences.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The resulting <c>DataRow[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Copies comparison boolean.</summary>
        /// <param name="variableName">The variable name value.</param>
        public void CopyComparisonBoolean(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtBool,
                variableName,
                "Active");
        }

        /// <summary>Copies comparison numeric.</summary>
        /// <param name="variableName">The variable name value.</param>
        public void CopyComparisonNumeric(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtNumeric,
                variableName,
                "Value");
        }

        /// <summary>Copies comparison string.</summary>
        /// <param name="variableName">The variable name value.</param>
        public void CopyComparisonString(
            string variableName)
        {
            this.CopyComparisonValue(
                this.m_dtString,
                variableName,
                "Value");
        }

        /// <summary>Copies comparison value.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="variableName">The variable name value.</param>
        /// <param name="valueColumn">The value column value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: No comparison resource is loaded..</exception>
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

        /// <summary>Copies all comparison values.</summary>
        /// <returns>The value of <c>count</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No comparison resource is loaded..</exception>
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

        /// <summary>Copies matching values.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="valueColumn">The value column value.</param>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Validates the current object.</summary>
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

        /// <summary>Validates table.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="valueColumn">The value column value.</param>
        /// <param name="resource">The resource value.</param>
        /// <param name="category">The category value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Global variable deletion is not supported..</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid comparison-only resource index..</exception>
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

        /// <summary>Validates unique names.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: A global variable has no valid name..</exception>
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

        /// <summary>Evaluates the IsValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Checks loaded.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No global variable resource is loaded..</exception>
        private void EnsureLoaded()
        {
            if (!this.IsLoaded)
            {
                throw new InvalidOperationException(
                    "No global variable resource is loaded.");
            }
        }

        /// <summary>Validates input file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The global variable resource was not found..</exception>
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

        /// <summary>Applies changes.</summary>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid Boolean value array length.; Invalid numeric value array length..</exception>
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

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No output file has been assigned..</exception>
        public void Save()
        {
            if (string.IsNullOrWhiteSpace(this.m_filePath))
            {
                throw new InvalidOperationException(
                    "No output file has been assigned.");
            }

            this.SaveAs(this.m_filePath, true);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(string filePath)
        {
            this.SaveAs(filePath, false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwriteExisting">The overwrite existing value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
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

        /// <summary>Performs the discard changes operation.</summary>
        public void DiscardChanges()
        {
            this.Refresh();
        }

        /// <summary>Closes the current object.</summary>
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

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets comparison information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.GetInformation()</c>.</returns>
        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion
    }
}