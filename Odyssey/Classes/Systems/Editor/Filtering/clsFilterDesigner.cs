using System;
using System.Data;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.Editor.Filtering
{
    public sealed class clsFilterDesigner
    {
        #region Fields

        private readonly List<ColumnEntry> columnList =
            new List<ColumnEntry>();

        private RowFilter rowFilter;

        #endregion

        #region Constructors

        public clsFilterDesigner()
        {
            rowFilter = new RowFilter();
        }

        public clsFilterDesigner(
            ColumnEntryList columns)
            : this()
        {
            SetColumns(columns);
        }

        public clsFilterDesigner(
            ColumnEntryList columns,
            RowFilter filter)
            : this(columns)
        {
            LoadFilter(filter);
        }

        public clsFilterDesigner(
            DataTable table)
            : this()
        {
            LoadColumns(table);
        }

        public clsFilterDesigner(
            DataTable table,
            RowFilter filter)
            : this(table)
        {
            LoadFilter(filter);
        }

        #endregion

        #region Properties

        public RowFilter RF
        {
            get
            {
                return rowFilter;
            }
        }

        public string FilterString
        {
            get
            {
                return rowFilter.FilterString();
            }
        }

        public string ActiveFilterString
        {
            get
            {
                return rowFilter.GetActiveFilterString();
            }
        }

        public int FilterCount
        {
            get
            {
                return rowFilter.FilterParts.Count;
            }
        }

        public int ColumnCount
        {
            get
            {
                return columnList.Count;
            }
        }

        public bool HasFilters
        {
            get
            {
                return FilterCount > 0;
            }
        }

        public bool HasColumns
        {
            get
            {
                return ColumnCount > 0;
            }
        }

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

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        #endregion

        #region Column Management System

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

        public ColumnEntry[] GetColumns()
        {
            return columnList.ToArray();
        }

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

        public bool ContainsColumn(
            string nativeColumnName)
        {
            return GetColumn(
                nativeColumnName) != null;
        }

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

        public static string[] GetConcatOperators()
        {
            return new string[]
            {
                string.Empty,
                "AND",
                "OR"
            };
        }

        public static bool IsConcatOperatorSupported(
            string concatOperator)
        {
            string normalizedOperator =
                NormalizeOperator(concatOperator);

            return normalizedOperator.Length == 0 ||
                normalizedOperator == "AND" ||
                normalizedOperator == "OR";
        }

        private static string NormalizeOperator(
            string value)
        {
            return value == null
                ? string.Empty
                : value.Trim().ToUpperInvariant();
        }

        #endregion

        #region Filter Creation System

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

        public void AddFilter(
            RowFilterPart part)
        {
            ValidateFilterPart(part);

            rowFilter.FilterParts.Add(part);
        }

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

        public RowFilterPart GetFilter(
            int index)
        {
            ValidateFilterIndex(index);

            return (RowFilterPart)
                rowFilter.FilterParts[index];
        }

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

        public bool ContainsFilter(
            string nativeColumnName)
        {
            return GetFilters(
                nativeColumnName).Length > 0;
        }

        #endregion

        #region Filter Modification System

        public void ReplaceFilter(
            int index,
            RowFilterPart part)
        {
            ValidateFilterIndex(index);

            ValidateFilterPart(part);

            rowFilter.FilterParts[index] = part;
        }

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

        public void RemoveFilter(
            int index)
        {
            ValidateFilterIndex(index);

            rowFilter.FilterParts.RemoveAt(index);

            NormalizeConcatOperators("AND");
        }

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

        public void ClearFilters()
        {
            rowFilter.FilterParts.Clear();
        }

        public void Reset()
        {
            ClearFilters();
        }

        #endregion

        #region Filter Ordering System

        public bool CanMoveFilterUp(
            int index)
        {
            return index > 0 &&
                index < FilterCount;
        }

        public bool CanMoveFilterDown(
            int index)
        {
            return index >= 0 &&
                index < FilterCount - 1;
        }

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

        public void NormalizeConcatOperators()
        {
            NormalizeConcatOperators("AND");
        }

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

        public RowFilter BuildFilter()
        {
            Validate();

            return CopyFilter();
        }

        #endregion

        #region Filter Validation System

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

        public DataTable GetFilteredTable(
            DataTable table)
        {
            using (DataView view =
                ApplyFilter(table))
            {
                return view.ToTable();
            }
        }

        public int GetFilteredRowCount(
            DataTable table)
        {
            using (DataView view =
                ApplyFilter(table))
            {
                return view.Count;
            }
        }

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

        public override string ToString()
        {
            return FilterString;
        }

        #endregion
    }
}