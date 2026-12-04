// Odyssey SDK: clsFilterDesigner.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Data;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.Editor.Filtering
{
    /// <summary>Provides filter designer functionality in the Odyssey.Classes.Systems.Editor.Filtering namespace.</summary>
    public sealed class clsFilterDesigner
    {
        #region Fields

        /// <summary>Stores the column list.</summary>
        private readonly List<ColumnEntry> columnList =
            new List<ColumnEntry>();

        /// <summary>Stores the row filter.</summary>
        private RowFilter rowFilter;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsFilterDesigner</c>.</summary>
        public clsFilterDesigner()
        {
            rowFilter = new RowFilter();
        }

        /// <summary>Initializes a new instance of <c>clsFilterDesigner</c>.</summary>
        /// <param name="columns">The columns value.</param>
        public clsFilterDesigner(
            ColumnEntryList columns)
            : this()
        {
            SetColumns(columns);
        }

        /// <summary>Initializes a new instance of <c>clsFilterDesigner</c>.</summary>
        /// <param name="columns">The columns value.</param>
        /// <param name="filter">The filter value.</param>
        public clsFilterDesigner(
            ColumnEntryList columns,
            RowFilter filter)
            : this(columns)
        {
            LoadFilter(filter);
        }

        /// <summary>Initializes a new instance of <c>clsFilterDesigner</c>.</summary>
        /// <param name="table">The table value.</param>
        public clsFilterDesigner(
            DataTable table)
            : this()
        {
            LoadColumns(table);
        }

        /// <summary>Initializes a new instance of <c>clsFilterDesigner</c>.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="filter">The filter value.</param>
        public clsFilterDesigner(
            DataTable table,
            RowFilter filter)
            : this(table)
        {
            LoadFilter(filter);
        }

        #endregion

        #region Properties

        /// <summary>Gets the rf.</summary>
        public RowFilter RF
        {
            get
            {
                return rowFilter;
            }
        }

        /// <summary>Gets the filter string.</summary>
        public string FilterString
        {
            get
            {
                return rowFilter.FilterString();
            }
        }

        /// <summary>Gets the active filter string.</summary>
        public string ActiveFilterString
        {
            get
            {
                return rowFilter.GetActiveFilterString();
            }
        }

        /// <summary>Gets the filter count.</summary>
        public int FilterCount
        {
            get
            {
                return rowFilter.FilterParts.Count;
            }
        }

        /// <summary>Gets the column count.</summary>
        public int ColumnCount
        {
            get
            {
                return columnList.Count;
            }
        }

        /// <summary>Gets whether this object has filters.</summary>
        public bool HasFilters
        {
            get
            {
                return FilterCount > 0;
            }
        }

        /// <summary>Gets whether this object has columns.</summary>
        public bool HasColumns
        {
            get
            {
                return ColumnCount > 0;
            }
        }

        /// <summary>Gets or sets the active.</summary>
        public bool Active
        {
            get
            {
                return rowFilter.active;
            }

            set
            {
                rowFilter.active = value;
            }
        }

        /// <summary>Gets or sets the filter type.</summary>
        public string FilterType
        {
            get
            {
                return rowFilter.GD_type;
            }

            set
            {
                rowFilter.GD_type =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        #endregion

        #region Column Management System

        /// <summary>Sets columns.</summary>
        /// <param name="columns">The columns value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: columns.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: columns.</exception>
        public void SetColumns(
            ColumnEntryList columns)
        {
            if (columns == null)
            {
                throw new ArgumentNullException(
                    "columns");
            }

            List<ColumnEntry> newColumns =
                new List<ColumnEntry>();

            foreach (ColumnEntry column in columns)
            {
                ValidateColumnDefinition(column);

                foreach (ColumnEntry existing in newColumns)
                {
                    if (string.Equals(
                        existing.nativeColName,
                        column.nativeColName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ArgumentException(
                            "Duplicate column name: " +
                            column.nativeColName,
                            "columns");
                    }
                }

                newColumns.Add(column);
            }

            columnList.Clear();

            columnList.AddRange(newColumns);
        }

        /// <summary>Adds column.</summary>
        /// <param name="column">The column value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: column.</exception>
        public void AddColumn(
            ColumnEntry column)
        {
            ValidateColumnDefinition(column);

            if (ContainsColumn(column.nativeColName))
            {
                throw new ArgumentException(
                    "The column already exists: " +
                    column.nativeColName,
                    "column");
            }

            columnList.Add(column);
        }

        /// <summary>Adds column.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="displayColumnName">The display column name value.</param>
        /// <param name="dataType">The data type value.</param>
        public void AddColumn(
            string nativeColumnName,
            string displayColumnName,
            Type dataType)
        {
            ColumnEntry column =
                new ColumnEntry();

            column.nativeColName =
                nativeColumnName;

            column.displayColName =
                displayColumnName;

            column.data_type =
                dataType;

            AddColumn(column);
        }

        /// <summary>Loads columns.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: table.</exception>
        public void LoadColumns(
            DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(
                    "table");
            }

            List<ColumnEntry> newColumns =
                new List<ColumnEntry>();

            foreach (DataColumn dataColumn
                in table.Columns)
            {
                ColumnEntry column =
                    new ColumnEntry();

                column.nativeColName =
                    dataColumn.ColumnName;

                column.displayColName =
                    dataColumn.Caption;

                column.data_type =
                    dataColumn.DataType;

                ValidateColumnDefinition(column);

                foreach (ColumnEntry existing in newColumns)
                {
                    if (string.Equals(
                        existing.nativeColName,
                        column.nativeColName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ArgumentException(
                            "Ambiguous column name: " +
                            column.nativeColName,
                            "table");
                    }
                }

                newColumns.Add(column);
            }

            columnList.Clear();

            columnList.AddRange(newColumns);
        }

        /// <summary>Gets columns.</summary>
        /// <returns>The value of <c>columnList.ToArray()</c>.</returns>
        public ColumnEntry[] GetColumns()
        {
            return columnList.ToArray();
        }

        /// <summary>Gets column.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>columnList[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public ColumnEntry GetColumn(
            int index)
        {
            if (index < 0 ||
                index >= columnList.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return columnList[index];
        }

        /// <summary>Gets column.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>ColumnEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ColumnEntry GetColumn(
            string nativeColumnName)
        {
            if (string.IsNullOrWhiteSpace(
                nativeColumnName))
            {
                return null;
            }

            foreach (ColumnEntry column
                in columnList)
            {
                if (string.Equals(
                    column.nativeColName,
                    nativeColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return column;
                }
            }

            return null;
        }

        /// <summary>Gets column by display name.</summary>
        /// <param name="displayColumnName">The display column name value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public ColumnEntry GetColumnByDisplayName(
            string displayColumnName)
        {
            ColumnEntry result = null;

            foreach (ColumnEntry column
                in columnList)
            {
                if (!string.Equals(
                    column.displayColName,
                    displayColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (result != null)
                {
                    throw new InvalidOperationException(
                        "Multiple columns have the display name: " +
                        displayColumnName);
                }

                result = column;
            }

            return result;
        }

        /// <summary>Evaluates the ContainsColumn predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>GetColumn( nativeColumnName) != null</c>.</returns>
        public bool ContainsColumn(
            string nativeColumnName)
        {
            return GetColumn(
                nativeColumnName) != null;
        }

        /// <summary>Removes column.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public bool RemoveColumn(
            string nativeColumnName)
        {
            ColumnEntry column =
                GetColumn(nativeColumnName);

            if (column == null)
            {
                return false;
            }

            foreach (RowFilterPart part
                in rowFilter.FilterParts)
            {
                if (string.Equals(
                    part.nativeColumnName,
                    nativeColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The column is currently used " +
                        "by a filter condition.");
                }
            }

            return columnList.Remove(column);
        }

        /// <summary>Clears columns.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void ClearColumns()
        {
            if (HasFilters)
            {
                throw new InvalidOperationException(
                    "Remove the existing filters before " +
                    "clearing the column definitions.");
            }

            columnList.Clear();
        }

        /// <summary>Gets native column names.</summary>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
        public string[] GetNativeColumnNames()
        {
            List<string> names =
                new List<string>();

            foreach (ColumnEntry column
                in columnList)
            {
                names.Add(column.nativeColName);
            }

            return names.ToArray();
        }

        /// <summary>Gets display column names.</summary>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
        public string[] GetDisplayColumnNames()
        {
            List<string> names =
                new List<string>();

            foreach (ColumnEntry column
                in columnList)
            {
                names.Add(column.displayColName);
            }

            return names.ToArray();
        }

        /// <summary>Validates column definition.</summary>
        /// <param name="column">The column value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: column.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A native column name is required.; A column data type is required..</exception>
        private static void ValidateColumnDefinition(
            ColumnEntry column)
        {
            if (column == null)
            {
                throw new ArgumentNullException(
                    "column");
            }

            if (string.IsNullOrWhiteSpace(
                column.nativeColName))
            {
                throw new ArgumentException(
                    "A native column name is required.",
                    "column");
            }

            if (column.data_type == null)
            {
                throw new ArgumentException(
                    "A column data type is required.",
                    "column");
            }
        }

        #endregion

        #region Match Operator System

        /// <summary>Gets match operators.</summary>
        /// <param name="dataType">The data type value.</param>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: dataType.</exception>
        public static string[] GetMatchOperators(
            Type dataType)
        {
            if (dataType == null)
            {
                throw new ArgumentNullException(
                    "dataType");
            }

            if (dataType == typeof(string))
            {
                return new string[]
                {
                    "LIKE",
                    "NOT LIKE",
                    "=",
                    "<>",
                    "<",
                    ">",
                    "<=",
                    ">=",
                    "IN",
                    "NOT IN"
                };
            }

            if (dataType == typeof(int) ||
                dataType == typeof(DateTime))
            {
                return new string[]
                {
                    "=",
                    "<>",
                    "<",
                    ">",
                    "<=",
                    ">="
                };
            }

            return new string[0];
        }

        /// <summary>Gets match operators.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>GetMatchOperators( column.data_type)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: nativeColumnName.</exception>
        public string[] GetMatchOperators(
            string nativeColumnName)
        {
            ColumnEntry column =
                GetColumn(nativeColumnName);

            if (column == null)
            {
                throw new ArgumentException(
                    "Unknown column: " +
                    nativeColumnName,
                    "nativeColumnName");
            }

            return GetMatchOperators(
                column.data_type);
        }

        /// <summary>Evaluates the IsMatchOperatorSupported predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="dataType">The data type value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsMatchOperatorSupported(
            Type dataType,
            string matchOperator)
        {
            if (string.IsNullOrWhiteSpace(
                matchOperator))
            {
                return false;
            }

            string normalizedOperator =
                NormalizeOperator(matchOperator);

            foreach (string supportedOperator
                in GetMatchOperators(dataType))
            {
                if (string.Equals(
                    supportedOperator,
                    normalizedOperator,
                    StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Evaluates the IsMatchOperatorSupported predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsMatchOperatorSupported(
            string nativeColumnName,
            string matchOperator)
        {
            ColumnEntry column =
                GetColumn(nativeColumnName);

            if (column == null)
            {
                return false;
            }

            return IsMatchOperatorSupported(
                column.data_type,
                matchOperator);
        }

        /// <summary>Evaluates the IsColumnTypeSupported predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsColumnTypeSupported(
            string nativeColumnName)
        {
            ColumnEntry column =
                GetColumn(nativeColumnName);

            if (column == null)
            {
                return false;
            }

            return GetMatchOperators(
                column.data_type).Length > 0;
        }

        #endregion

        #region Concatenation Operator System

        /// <summary>Gets concat operators.</summary>
        /// <returns>The value of <c>new string[] { string.Empty, &quot;AND&quot;, &quot;OR&quot; }</c>.</returns>
        public static string[] GetConcatOperators()
        {
            return new string[]
            {
                string.Empty,
                "AND",
                "OR"
            };
        }

        /// <summary>Evaluates the IsConcatOperatorSupported predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="concatOperator">The concat operator value.</param>
        /// <returns>The value of <c>normalizedOperator.Length == 0 || normalizedOperator == "AND" || normalizedOperator == "OR"</c>.</returns>
        public static bool IsConcatOperatorSupported(
            string concatOperator)
        {
            string normalizedOperator =
                NormalizeOperator(concatOperator);

            return normalizedOperator.Length == 0 ||
                normalizedOperator == "AND" ||
                normalizedOperator == "OR";
        }

        /// <summary>Normalizes operator.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value == null ? string.Empty : value.Trim().ToUpperInvariant()</c>.</returns>
        private static string NormalizeOperator(
            string value)
        {
            return value == null
                ? string.Empty
                : value.Trim().ToUpperInvariant();
        }

        #endregion

        #region Filter Creation System

        /// <summary>Creates filter part.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <param name="concatOperator">The concat operator value.</param>
        /// <returns>The resulting <c>RowFilterPart</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: nativeColumnName; matchOperator; Invalid concatenation operator..</exception>
        public RowFilterPart CreateFilterPart(
            string nativeColumnName,
            string matchOperator,
            string filterText,
            string concatOperator)
        {
            ColumnEntry column =
                GetColumn(nativeColumnName);

            if (column == null)
            {
                throw new ArgumentException(
                    "Unknown column: " +
                    nativeColumnName,
                    "nativeColumnName");
            }

            if (!IsMatchOperatorSupported(
                column.data_type,
                matchOperator))
            {
                throw new ArgumentException(
                    "The comparison operator is not " +
                    "supported by the column data type.",
                    "matchOperator");
            }

            if (!IsConcatOperatorSupported(
                concatOperator))
            {
                throw new ArgumentException(
                    "Invalid concatenation operator.",
                    "concatOperator");
            }

            if (string.IsNullOrEmpty(filterText))
            {
                throw new ArgumentException(
                    "Filter criteria are required.",
                    "filterText");
            }

            return new RowFilterPart(
                column.nativeColName,
                column.displayColName,
                NormalizeOperator(matchOperator),
                filterText,
                NormalizeOperator(concatOperator),
                column.data_type.Name);
        }

        /// <summary>Adds filter.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <returns>The resulting <c>RowFilterPart</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public RowFilterPart AddFilter(
            string nativeColumnName,
            string matchOperator,
            string filterText)
        {
            return AddFilter(
                nativeColumnName,
                matchOperator,
                filterText,
                string.Empty);
        }

        /// <summary>Adds filter.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <param name="concatOperator">The concat operator value.</param>
        /// <returns>The value of <c>part</c>.</returns>
        public RowFilterPart AddFilter(
            string nativeColumnName,
            string matchOperator,
            string filterText,
            string concatOperator)
        {
            RowFilterPart part =
                CreateFilterPart(
                    nativeColumnName,
                    matchOperator,
                    filterText,
                    concatOperator);

            AddFilter(part);

            return part;
        }

        /// <summary>Adds filter.</summary>
        /// <param name="part">The part value.</param>
        public void AddFilter(
            RowFilterPart part)
        {
            ValidateFilterPart(part);

            rowFilter.FilterParts.Add(part);
        }

        /// <summary>Inserts filter.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <param name="concatOperator">The concat operator value.</param>
        /// <returns>The value of <c>part</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public RowFilterPart InsertFilter(
            int index,
            string nativeColumnName,
            string matchOperator,
            string filterText,
            string concatOperator)
        {
            if (index < 0 ||
                index > FilterCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            RowFilterPart part =
                CreateFilterPart(
                    nativeColumnName,
                    matchOperator,
                    filterText,
                    concatOperator);

            rowFilter.FilterParts.Insert(
                index,
                part);

            return part;
        }

        #endregion

        #region Filter Retrieval System

        /// <summary>Gets filter.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(RowFilterPart) rowFilter.FilterParts[index]</c>.</returns>
        public RowFilterPart GetFilter(
            int index)
        {
            ValidateFilterIndex(index);

            return (RowFilterPart)
                rowFilter.FilterParts[index];
        }

        /// <summary>Gets filters.</summary>
        /// <returns>The value of <c>parts.ToArray()</c>.</returns>
        public RowFilterPart[] GetFilters()
        {
            List<RowFilterPart> parts =
                new List<RowFilterPart>();

            foreach (RowFilterPart part
                in rowFilter.FilterParts)
            {
                parts.Add(part);
            }

            return parts.ToArray();
        }

        /// <summary>Gets filters.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public RowFilterPart[] GetFilters(
            string nativeColumnName)
        {
            List<RowFilterPart> results =
                new List<RowFilterPart>();

            foreach (RowFilterPart part
                in rowFilter.FilterParts)
            {
                if (string.Equals(
                    part.nativeColumnName,
                    nativeColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(part);
                }
            }

            return results.ToArray();
        }

        /// <summary>Evaluates the ContainsFilter predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>GetFilters( nativeColumnName).Length &gt; 0</c>.</returns>
        public bool ContainsFilter(
            string nativeColumnName)
        {
            return GetFilters(
                nativeColumnName).Length > 0;
        }

        #endregion

        #region Filter Modification System

        /// <summary>Replaces filter.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="part">The part value.</param>
        public void ReplaceFilter(
            int index,
            RowFilterPart part)
        {
            ValidateFilterIndex(index);

            ValidateFilterPart(part);

            rowFilter.FilterParts[index] = part;
        }

        /// <summary>Replaces filter.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <param name="concatOperator">The concat operator value.</param>
        /// <returns>The value of <c>part</c>.</returns>
        public RowFilterPart ReplaceFilter(
            int index,
            string nativeColumnName,
            string matchOperator,
            string filterText,
            string concatOperator)
        {
            ValidateFilterIndex(index);

            RowFilterPart part =
                CreateFilterPart(
                    nativeColumnName,
                    matchOperator,
                    filterText,
                    concatOperator);

            ReplaceFilter(index, part);

            return part;
        }

        /// <summary>Sets filter criteria.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="filterText">The filter text value.</param>
        public void SetFilterCriteria(
            int index,
            string filterText)
        {
            RowFilterPart part =
                GetFilter(index);

            ReplaceFilter(
                index,
                part.nativeColumnName,
                part.matchOperator,
                filterText,
                part.concatOperator);
        }

        /// <summary>Sets filter match operator.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="matchOperator">The match operator value.</param>
        public void SetFilterMatchOperator(
            int index,
            string matchOperator)
        {
            RowFilterPart part =
                GetFilter(index);

            ReplaceFilter(
                index,
                part.nativeColumnName,
                matchOperator,
                part.filterText,
                part.concatOperator);
        }

        /// <summary>Sets filter concat operator.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="concatOperator">The concat operator value.</param>
        public void SetFilterConcatOperator(
            int index,
            string concatOperator)
        {
            RowFilterPart part =
                GetFilter(index);

            ReplaceFilter(
                index,
                part.nativeColumnName,
                part.matchOperator,
                part.filterText,
                concatOperator);
        }

        /// <summary>Sets filter column.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="nativeColumnName">The native column name value.</param>
        public void SetFilterColumn(
            int index,
            string nativeColumnName)
        {
            RowFilterPart part =
                GetFilter(index);

            ReplaceFilter(
                index,
                nativeColumnName,
                part.matchOperator,
                part.filterText,
                part.concatOperator);
        }

        #endregion

        #region Filter Removal System

        /// <summary>Removes filter.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveFilter(
            int index)
        {
            ValidateFilterIndex(index);

            rowFilter.FilterParts.RemoveAt(index);

            NormalizeConcatOperators("AND");
        }

        /// <summary>Removes filters.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>removed</c>.</returns>
        public int RemoveFilters(
            string nativeColumnName)
        {
            int removed = 0;

            for (int i = FilterCount - 1;
                i >= 0;
                i--)
            {
                RowFilterPart part =
                    GetFilter(i);

                if (!string.Equals(
                    part.nativeColumnName,
                    nativeColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                rowFilter.FilterParts.RemoveAt(i);

                removed++;
            }

            NormalizeConcatOperators("AND");

            return removed;
        }

        /// <summary>Clears filters.</summary>
        public void ClearFilters()
        {
            rowFilter.FilterParts.Clear();
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            ClearFilters();
        }

        #endregion

        #region Filter Ordering System

        /// <summary>Evaluates the CanMoveFilterUp predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt; 0 &amp;&amp; index &lt; FilterCount</c>.</returns>
        public bool CanMoveFilterUp(
            int index)
        {
            return index > 0 &&
                index < FilterCount;
        }

        /// <summary>Evaluates the CanMoveFilterDown predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; FilterCount - 1</c>.</returns>
        public bool CanMoveFilterDown(
            int index)
        {
            return index >= 0 &&
                index < FilterCount - 1;
        }

        /// <summary>Moves filter up.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool MoveFilterUp(
            int index)
        {
            if (!CanMoveFilterUp(index))
            {
                return false;
            }

            MoveFilter(
                index,
                index - 1);

            return true;
        }

        /// <summary>Moves filter down.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool MoveFilterDown(
            int index)
        {
            if (!CanMoveFilterDown(index))
            {
                return false;
            }

            MoveFilter(
                index,
                index + 1);

            return true;
        }

        /// <summary>Moves filter.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
        public void MoveFilter(
            int sourceIndex,
            int destinationIndex)
        {
            ValidateFilterIndex(sourceIndex);

            ValidateFilterIndex(destinationIndex);

            if (sourceIndex == destinationIndex)
            {
                return;
            }

            string[] operators =
                new string[FilterCount];

            for (int i = 0;
                i < FilterCount;
                i++)
            {
                operators[i] =
                    GetFilter(i).concatOperator;
            }

            RowFilterPart part =
                GetFilter(sourceIndex);

            rowFilter.FilterParts.RemoveAt(
                sourceIndex);

            rowFilter.FilterParts.Insert(
                destinationIndex,
                part);

            // Logical operators remain attached to
            // their positions within the expression.

            for (int i = 0;
                i < FilterCount;
                i++)
            {
                GetFilter(i).concatOperator =
                    operators[i];
            }

            NormalizeConcatOperators("AND");
        }

        /// <summary>Performs the swap filters operation.</summary>
        /// <param name="firstIndex">The first index value.</param>
        /// <param name="secondIndex">The second index value.</param>
        public void SwapFilters(
            int firstIndex,
            int secondIndex)
        {
            ValidateFilterIndex(firstIndex);

            ValidateFilterIndex(secondIndex);

            if (firstIndex == secondIndex)
            {
                return;
            }

            RowFilterPart first =
                GetFilter(firstIndex);

            RowFilterPart second =
                GetFilter(secondIndex);

            string firstOperator =
                first.concatOperator;

            string secondOperator =
                second.concatOperator;

            rowFilter.FilterParts[firstIndex] =
                second;

            rowFilter.FilterParts[secondIndex] =
                first;

            second.concatOperator =
                firstOperator;

            first.concatOperator =
                secondOperator;

            NormalizeConcatOperators("AND");
        }

        #endregion

        #region Filter Concatenation Management

        /// <summary>Normalizes concat operators.</summary>
        public void NormalizeConcatOperators()
        {
            NormalizeConcatOperators("AND");
        }

        /// <summary>Normalizes concat operators.</summary>
        /// <param name="defaultOperator">The default operator value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The default operator must be AND or OR..</exception>
        public void NormalizeConcatOperators(
            string defaultOperator)
        {
            defaultOperator =
                NormalizeOperator(defaultOperator);

            if (defaultOperator != "AND" &&
                defaultOperator != "OR")
            {
                throw new ArgumentException(
                    "The default operator must be AND or OR.",
                    "defaultOperator");
            }

            for (int i = 0;
                i < FilterCount;
                i++)
            {
                RowFilterPart part =
                    GetFilter(i);

                if (i == FilterCount - 1)
                {
                    part.concatOperator =
                        string.Empty;

                    continue;
                }

                string currentOperator =
                    NormalizeOperator(
                        part.concatOperator);

                if (currentOperator != "AND" &&
                    currentOperator != "OR")
                {
                    part.concatOperator =
                        defaultOperator;
                }
                else
                {
                    part.concatOperator =
                        currentOperator;
                }
            }
        }

        #endregion

        #region Filter Loading System

        /// <summary>Loads filter.</summary>
        /// <param name="filter">The filter value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filter.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The filter contains a null condition..</exception>
        public void LoadFilter(
            RowFilter filter)
        {
            if (filter == null)
            {
                throw new ArgumentNullException(
                    "filter");
            }

            RowFilter copy =
                new RowFilter();

            copy.active =
                filter.active;

            copy.GD_type =
                filter.GD_type;

            foreach (RowFilterPart part
                in filter.FilterParts)
            {
                if (part == null)
                {
                    throw new ArgumentException(
                        "The filter contains a null condition.",
                        "filter");
                }

                RowFilterPart newPart =
                    CreateFilterPart(
                        part.nativeColumnName,
                        part.matchOperator,
                        part.filterText,
                        part.concatOperator);

                copy.FilterParts.Add(newPart);
            }

            rowFilter = copy;
        }

        /// <summary>Copies filter.</summary>
        /// <returns>The value of <c>copy</c>.</returns>
        public RowFilter CopyFilter()
        {
            RowFilter copy =
                new RowFilter();

            copy.active =
                rowFilter.active;

            copy.GD_type =
                rowFilter.GD_type;

            foreach (RowFilterPart part
                in rowFilter.FilterParts)
            {
                RowFilterPart newPart =
                    CreateFilterPart(
                        part.nativeColumnName,
                        part.matchOperator,
                        part.filterText,
                        part.concatOperator);

                copy.FilterParts.Add(newPart);
            }

            return copy;
        }

        /// <summary>Builds filter.</summary>
        /// <returns>The value of <c>CopyFilter()</c>.</returns>
        public RowFilter BuildFilter()
        {
            Validate();

            return CopyFilter();
        }

        #endregion

        #region Filter Validation System

        /// <summary>Validates filter index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateFilterIndex(
            int index)
        {
            if (index < 0 ||
                index >= FilterCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates filter part.</summary>
        /// <param name="part">The part value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: part.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: part; Invalid concatenation operator.; Filter criteria cannot be empty..</exception>
        public void ValidateFilterPart(
            RowFilterPart part)
        {
            if (part == null)
            {
                throw new ArgumentNullException(
                    "part");
            }

            ColumnEntry column =
                GetColumn(part.nativeColumnName);

            if (column == null)
            {
                throw new ArgumentException(
                    "Unknown filter column: " +
                    part.nativeColumnName,
                    "part");
            }

            if (!IsMatchOperatorSupported(
                column.data_type,
                part.matchOperator))
            {
                throw new ArgumentException(
                    "Invalid comparison operator for column: " +
                    column.nativeColName,
                    "part");
            }

            if (!IsConcatOperatorSupported(
                part.concatOperator))
            {
                throw new ArgumentException(
                    "Invalid concatenation operator.",
                    "part");
            }

            if (string.IsNullOrEmpty(
                part.filterText))
            {
                throw new ArgumentException(
                    "Filter criteria cannot be empty.",
                    "part");
            }
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            for (int i = 0;
                i < FilterCount;
                i++)
            {
                RowFilterPart part =
                    GetFilter(i);

                try
                {
                    ValidateFilterPart(part);
                }
                catch (ArgumentException exception)
                {
                    errors.Add(
                        "Filter " +
                        (i + 1).ToString() +
                        ": " +
                        exception.Message);

                    continue;
                }

                string concatOperator =
                    NormalizeOperator(
                        part.concatOperator);

                if (i < FilterCount - 1 &&
                    concatOperator.Length == 0)
                {
                    errors.Add(
                        "Filter " +
                        (i + 1).ToString() +
                        " requires an AND or OR operator.");
                }

                if (i == FilterCount - 1 &&
                    concatOperator.Length > 0)
                {
                    errors.Add(
                        "The final filter cannot have " +
                        "a concatenation operator.");
                }
            }

            if (errors.Count == 0)
            {
                try
                {
                    using (DataTable table =
                        CreateValidationTable())
                    {
                        using (DataView view =
                            new DataView(table))
                        {
                            view.RowFilter =
                                rowFilter.FilterString();
                        }
                    }
                }
                catch (DataException exception)
                {
                    errors.Add(
                        "Invalid filter expression: " +
                        exception.Message);
                }
                catch (ArgumentException exception)
                {
                    errors.Add(
                        "Invalid filter expression: " +
                        exception.Message);
                }
                catch (FormatException exception)
                {
                    errors.Add(
                        "Invalid filter value: " +
                        exception.Message);
                }
                catch (OverflowException exception)
                {
                    errors.Add(
                        "Filter value exceeds its supported range: " +
                        exception.Message);
                }
            }

            return errors.ToArray();
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    string.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        /// <summary>Creates validation table.</summary>
        /// <returns>The value of <c>table</c>.</returns>
        private DataTable CreateValidationTable()
        {
            DataTable table =
                new DataTable("FilterValidation");

            try
            {
                foreach (ColumnEntry column
                    in columnList)
                {
                    table.Columns.Add(
                        column.nativeColName,
                        column.data_type);
                }

                return table;
            }
            catch
            {
                table.Dispose();

                throw;
            }
        }

        #endregion

        #region Filter Application System

        /// <summary>Applies filter.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>view</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public DataView ApplyFilter(
            DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(
                    "table");
            }

            Validate();

            DataView view =
                new DataView(table);

            try
            {
                view.RowFilter =
                    ActiveFilterString;

                return view;
            }
            catch
            {
                view.Dispose();

                throw;
            }
        }

        /// <summary>Applies filter.</summary>
        /// <param name="view">The view value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: view.</exception>
        public void ApplyFilter(
            DataView view)
        {
            if (view == null)
            {
                throw new ArgumentNullException(
                    "view");
            }

            Validate();

            view.RowFilter =
                ActiveFilterString;
        }

        /// <summary>Selects rows.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>table.Select( ActiveFilterString)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public DataRow[] SelectRows(
            DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(
                    "table");
            }

            Validate();

            return table.Select(
                ActiveFilterString);
        }

        /// <summary>Gets filtered table.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>view.ToTable()</c>.</returns>
        public DataTable GetFilteredTable(
            DataTable table)
        {
            using (DataView view =
                ApplyFilter(table))
            {
                return view.ToTable();
            }
        }

        /// <summary>Gets filtered row count.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The value of <c>view.Count</c>.</returns>
        public int GetFilteredRowCount(
            DataTable table)
        {
            using (DataView view =
                ApplyFilter(table))
            {
                return view.Count;
            }
        }

        /// <summary>Removes applied filter.</summary>
        /// <param name="view">The view value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: view.</exception>
        public static void RemoveAppliedFilter(
            DataView view)
        {
            if (view == null)
            {
                throw new ArgumentNullException(
                    "view");
            }

            view.RowFilter =
                string.Empty;
        }

        #endregion

        #region Information System

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>FilterString</c>.</returns>
        public override string ToString()
        {
            return FilterString;
        }

        #endregion
    }
}