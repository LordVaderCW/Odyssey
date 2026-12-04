using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;

using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>
    /// Provides a managed, interface-independent
    /// editing system for Odyssey 2DA resources.
    /// </summary>
    public sealed class cls2DAEditor : IDisposable
    {
        #region Constants

        public const string EmptyValue =
            cls2DABinarySerializer.EmptyValue;

        public const string RowLabelColumnName =
            cls2DABinarySerializer.RowLabelColumnName;

        public const int UnknownGameVersion = -1;
        public const int KotorVersion = 0;
        public const int Kotor2Version = 1;

        #endregion

        #region Private Fields

        private DataTable _table;
        private DataTable _originalTable;

        private string[] _copiedRow;
        private string[] _copiedColumns;

        private string _fileName;
        private string _filePath;
        private string _fileType;

        private int _kotorVersionIndex = -1;

        private clsDialogTlk _dialogTlk;
        private bool _ownsDialogTlk;

        private bool _disposed;

        #endregion

        #region Constructors

        public cls2DAEditor()
        {
            _fileName = String.Empty;
            _filePath = String.Empty;
            _fileType = String.Empty;
        }

        public cls2DAEditor(int kotorVersionIndex)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;
        }

        public cls2DAEditor(byte[] data)
            : this(data, -1)
        {
        }

        public cls2DAEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            Load(data);
        }

        public cls2DAEditor(
            string fileName,
            byte[] data,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            Load(data, fileName);
        }

        public cls2DAEditor(
            string path,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            LoadFile(path);
        }

        public cls2DAEditor(
            Stream stream,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            Load(stream);
        }

        public cls2DAEditor(
            DataTable table,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            LoadTable(table);
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the active editable DataTable.
        /// The editor retains ownership of this table.
        /// </summary>
        public DataTable Table
        {
            get
            {
                EnsureTable();
                return _table;
            }
        }

        public DataTable dt
        {
            get { return Table; }
        }

        public DataView View
        {
            get { return Table.DefaultView; }
        }

        public string FileName
        {
            get
            {
                ThrowIfDisposed();
                return _fileName;
            }
        }

        public string FilePath
        {
            get
            {
                ThrowIfDisposed();
                return _filePath;
            }
        }

        public string FileType
        {
            get
            {
                ThrowIfDisposed();
                return _fileType;
            }
        }

        public bool IsLoaded
        {
            get
            {
                ThrowIfDisposed();
                return _table != null;
            }
        }

        public int RowCount
        {
            get
            {
                EnsureTable();
                return _table.Rows.Count;
            }
        }

        /// <summary>
        /// Gets the number of resource data columns,
        /// excluding the row-label column.
        /// </summary>
        public int ColumnCount
        {
            get
            {
                EnsureTable();
                return _table.Columns.Count - 1;
            }
        }

        public int TotalColumnCount
        {
            get
            {
                EnsureTable();
                return _table.Columns.Count;
            }
        }

        public bool IsEmpty
        {
            get { return RowCount == 0; }
        }

        public bool HasCopiedRow
        {
            get
            {
                ThrowIfDisposed();
                return _copiedRow != null;
            }
        }

        public bool IsSorted
        {
            get
            {
                return !String.IsNullOrEmpty(View.Sort);
            }
        }

        public bool HasDialogTlk
        {
            get
            {
                ThrowIfDisposed();
                return _dialogTlk != null;
            }
        }

        public clsDialogTlk DialogTlk
        {
            get
            {
                ThrowIfDisposed();
                return _dialogTlk;
            }

            set
            {
                AssignDialogTlk(value);
            }
        }

        public int KotorVersionIndex
        {
            get
            {
                ThrowIfDisposed();
                return _kotorVersionIndex;
            }

            set
            {
                ThrowIfDisposed();

                if (value < -1 || value > 1)
                    throw new ArgumentOutOfRangeException(
                        "value");

                if (_kotorVersionIndex != value)
                {
                    ReleaseDialogTlk();

                    _kotorVersionIndex = value;
                }
            }
        }

        public bool HasChanges
        {
            get
            {
                EnsureTable();

                return !TablesAreEqual(
                    _table,
                    _originalTable);
            }
        }

        #endregion

        #region Resource Creation and Loading

        public void Create(
            string tableName,
            params string[] columnNames)
        {
            ThrowIfDisposed();

            DataTable table =
                cls2DABinarySerializer.CreateTable(
                    tableName,
                    columnNames);

            ReplaceTable(
                table,
                tableName,
                String.Empty,
                "binary");
        }

        public void Load(byte[] data)
        {
            Load(data, "2DA");
        }

        public void Load(
            byte[] data,
            string fileName)
        {
            ThrowIfDisposed();

            DataTable table =
                cls2DABinarySerializer.Deserialize(
                    data,
                    fileName);

            ReplaceTable(
                table,
                fileName,
                String.Empty,
                "binary");
        }

        public void Load(Stream stream)
        {
            ThrowIfDisposed();

            DataTable table =
                cls2DABinarySerializer.Read(stream);

            ReplaceTable(
                table,
                table.TableName,
                String.Empty,
                "binary");
        }

        public void LoadFile(string path)
        {
            ThrowIfDisposed();

            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            string extension =
                Path.GetExtension(path)
                    .ToLowerInvariant();

            switch (extension)
            {
                case ".2da":
                    LoadBinaryFile(path);
                    break;

                case ".xml":
                    LoadFromXMLFile(path);
                    break;

                case ".csv":
                    LoadFromCSVFile(path);
                    break;

                default:
                    throw new NotSupportedException(
                        "Unsupported 2DA resource format: " +
                        extension);
            }
        }

        public void LoadBinaryFile(string path)
        {
            ThrowIfDisposed();

            string fullPath = Path.GetFullPath(path);

            DataTable table =
                cls2DABinarySerializer.ReadFile(fullPath);

            ReplaceTable(
                table,
                Path.GetFileName(fullPath),
                fullPath,
                "binary");
        }

        public void LoadFromXMLFile(string path)
        {
            ThrowIfDisposed();

            string fullPath = Path.GetFullPath(path);

            DataTable table =
                cls2DAXMLSerializer.ReadFile(fullPath);

            ReplaceTable(
                table,
                Path.GetFileName(fullPath),
                fullPath,
                "xml");
        }

        public void LoadFromCSVFile(string path)
        {
            ThrowIfDisposed();

            string fullPath = Path.GetFullPath(path);

            DataTable table =
                cls2DACsvSerializer.ReadFile(fullPath);

            ReplaceTable(
                table,
                Path.GetFileName(fullPath),
                fullPath,
                "csv");
        }

        public void LoadXml(string xml)
        {
            ThrowIfDisposed();

            DataTable table =
                cls2DAXMLSerializer.FromXml(xml);

            ReplaceTable(
                table,
                table.TableName,
                String.Empty,
                "xml");
        }

        public void LoadCsv(
            string csv,
            string tableName)
        {
            ThrowIfDisposed();

            DataTable table =
                cls2DACsvSerializer.DeserializeTable(
                    csv,
                    tableName);

            ReplaceTable(
                table,
                tableName,
                String.Empty,
                "csv");
        }

        public void LoadTable(DataTable table)
        {
            ThrowIfDisposed();

            cls2DABinarySerializer.ValidateTable(table);

            ReplaceTable(
                table.Copy(),
                table.TableName,
                String.Empty,
                "binary");
        }

        public DataTable GetTableCopy()
        {
            return Table.Copy();
        }

        public DataTable CreateDataTable()
        {
            return GetTableCopy();
        }

        #endregion

        #region Row Management

        public DataRow GetRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            return _table.Rows[rowIndex];
        }

        public string[] GetRowValues(int rowIndex)
        {
            DataRow row = GetRow(rowIndex);

            string[] values =
                new string[TotalColumnCount];

            for (int column = 0;
                column < values.Length;
                column++)
            {
                values[column] =
                    Convert.ToString(row[column]);
            }

            return values;
        }

        public int AddRow()
        {
            return InsertRow(RowCount);
        }

        public int AddRow(
            string rowLabel,
            params string[] values)
        {
            return InsertRow(
                RowCount,
                rowLabel,
                values);
        }

        public int InsertRow(int rowIndex)
        {
            return InsertRow(
                rowIndex,
                "new",
                new string[0]);
        }

        public int InsertRow(
            int rowIndex,
            string rowLabel,
            params string[] values)
        {
            EnsureTable();

            if (rowIndex < 0 ||
                rowIndex > RowCount)
            {
                throw new ArgumentOutOfRangeException(
                    "rowIndex");
            }

            if (values == null)
                throw new ArgumentNullException("values");

            if (values.Length > ColumnCount)
                throw new ArgumentException(
                    "Too many values were supplied.",
                    "values");

            cls2DABinarySerializer.ValidateRowLabel(
                rowLabel);

            DataRow row = _table.NewRow();

            row[0] = rowLabel;

            for (int index = 0;
                index < values.Length;
                index++)
            {
                row[index + 1] =
                    cls2DABinarySerializer
                        .NormalizeCellValue(values[index]);
            }

            _table.Rows.InsertAt(row, rowIndex);

            return rowIndex;
        }

        public void RemoveRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            _table.Rows.RemoveAt(rowIndex);
        }

        public void ClearRows()
        {
            EnsureTable();

            _table.Rows.Clear();
        }

        public int DuplicateRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            string[] values = GetRowValues(rowIndex);

            return InsertRowValues(
                rowIndex + 1,
                values);
        }

        public void MoveRow(
            int sourceIndex,
            int destinationIndex)
        {
            ValidateRowIndex(sourceIndex);
            ValidateRowIndex(destinationIndex);

            if (sourceIndex == destinationIndex)
                return;

            string[] values =
                GetRowValues(sourceIndex);

            _table.Rows.RemoveAt(sourceIndex);

            InsertRowValues(
                destinationIndex,
                values);
        }

        public int FindRowByLabel(string rowLabel)
        {
            EnsureTable();

            for (int index = 0;
                index < RowCount;
                index++)
            {
                if (String.Equals(
                    GetRowLabel(index),
                    rowLabel,
                    StringComparison.Ordinal))
                {
                    return index;
                }
            }

            return -1;
        }

        public bool ContainsRowLabel(string rowLabel)
        {
            return FindRowByLabel(rowLabel) >= 0;
        }

        public bool IsLastRow(int rowIndex)
        {
            EnsureTable();

            return RowCount > 0 &&
                rowIndex == RowCount - 1;
        }

        #endregion

        #region Row Label Management

        public string GetRowLabel(int rowIndex)
        {
            return Convert.ToString(
                GetRow(rowIndex)[0]);
        }

        public void SetRowLabel(
            int rowIndex,
            string rowLabel)
        {
            cls2DABinarySerializer.ValidateRowLabel(
                rowLabel);

            GetRow(rowIndex)[0] = rowLabel;
        }

        public string[] GetRowLabels()
        {
            EnsureTable();

            string[] labels =
                new string[RowCount];

            for (int index = 0;
                index < labels.Length;
                index++)
            {
                labels[index] =
                    GetRowLabel(index);
            }

            return labels;
        }

        public bool IsCol0AllNumbers()
        {
            EnsureTable();

            foreach (DataRow row in _table.Rows)
            {
                string label =
                    Convert.ToString(row[0]);

                if (String.IsNullOrWhiteSpace(label))
                    continue;

                int number;

                if (!Int32.TryParse(
                    label,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out number))
                {
                    return false;
                }
            }

            return true;
        }

        public void RenumberRowLabelColumn(
            int startingValue = 0,
            bool requireNumericLabels = true)
        {
            EnsureTable();

            if (requireNumericLabels &&
                !IsCol0AllNumbers())
            {
                throw new InvalidOperationException(
                    "One or more row labels are not integers.");
            }

            if (RowCount > 0)
            {
                long finalValue =
                    (long)startingValue + RowCount - 1L;

                if (finalValue > Int32.MaxValue)
                    throw new OverflowException(
                        "The row-label range exceeds Int32.");
            }

            for (int index = 0;
                index < RowCount;
                index++)
            {
                SetRowLabel(
                    index,
                    (startingValue + index).ToString(
                        CultureInfo.InvariantCulture));
            }
        }

        public bool HasDuplicateRowLabels()
        {
            EnsureTable();

            HashSet<string> labels =
                new HashSet<string>(
                    StringComparer.Ordinal);

            foreach (DataRow row in _table.Rows)
            {
                if (!labels.Add(
                    Convert.ToString(row[0])))
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Column Management

        public int IndexOfColumnName(string name)
        {
            EnsureTable();

            if (String.IsNullOrWhiteSpace(name))
                return -1;

            for (int index = 0;
                index < TotalColumnCount;
                index++)
            {
                if (String.Equals(
                    _table.Columns[index].ColumnName,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        public bool ContainsColumn(string name)
        {
            return IndexOfColumnName(name) >= 0;
        }

        public string[] GetColumnNames(
            bool includeRowLabel = false)
        {
            EnsureTable();

            int start = includeRowLabel ? 0 : 1;

            string[] names =
                new string[TotalColumnCount - start];

            for (int index = start;
                index < TotalColumnCount;
                index++)
            {
                names[index - start] =
                    _table.Columns[index].ColumnName;
            }

            return names;
        }

        public string GetColumnName(int columnIndex)
        {
            ValidateColumnIndex(columnIndex);

            return _table.Columns[columnIndex].ColumnName;
        }

        public int InsertColumn(
            string columnName,
            string defaultValue = EmptyValue)
        {
            return InsertColumn(
                TotalColumnCount,
                columnName,
                defaultValue);
        }

        public int InsertColumn(
            int columnIndex,
            string columnName,
            string defaultValue = EmptyValue)
        {
            EnsureTable();

            if (columnIndex < 1 ||
                columnIndex > TotalColumnCount)
            {
                throw new ArgumentOutOfRangeException(
                    "columnIndex");
            }

            cls2DABinarySerializer.ValidateColumnName(
                columnName);

            if (ContainsColumn(columnName))
                throw new ArgumentException(
                    "The column already exists.",
                    "columnName");

            DataColumn column =
                new DataColumn(
                    columnName,
                    typeof(string));

            column.DefaultValue =
                cls2DABinarySerializer
                    .NormalizeCellValue(defaultValue);

            _table.Columns.Add(column);

            column.SetOrdinal(columnIndex);

            return column.Ordinal;
        }

        public void RemoveColumn(string columnName)
        {
            RemoveColumn(
                GetRequiredColumnIndex(columnName));
        }

        public void RemoveColumn(int columnIndex)
        {
            ValidateDataColumnIndex(columnIndex);

            if (ColumnCount == 1)
                throw new InvalidOperationException(
                    "A 2DA resource requires at least " +
                    "one data column.");

            _table.Columns.RemoveAt(columnIndex);
        }

        public void RenameColumn(
            string oldName,
            string newName)
        {
            int index =
                GetRequiredColumnIndex(oldName);

            ValidateDataColumnIndex(index);

            cls2DABinarySerializer.ValidateColumnName(
                newName);

            int existingIndex =
                IndexOfColumnName(newName);

            if (existingIndex >= 0 &&
                existingIndex != index)
            {
                throw new ArgumentException(
                    "The column name already exists.",
                    "newName");
            }

            _table.Columns[index].ColumnName =
                newName;
        }

        public void MoveColumn(
            int sourceIndex,
            int destinationIndex)
        {
            ValidateDataColumnIndex(sourceIndex);
            ValidateDataColumnIndex(destinationIndex);

            _table.Columns[sourceIndex]
                .SetOrdinal(destinationIndex);
        }

        public string[] GetColumnValues(
            string columnName)
        {
            return GetColumnValues(
                GetRequiredColumnIndex(columnName));
        }

        public string[] GetColumnValues(int columnIndex)
        {
            ValidateColumnIndex(columnIndex);

            string[] values =
                new string[RowCount];

            for (int index = 0;
                index < RowCount;
                index++)
            {
                values[index] =
                    GetCellValue(index, columnIndex);
            }

            return values;
        }

        public void FillColumn(
            string columnName,
            string value)
        {
            int columnIndex =
                GetRequiredColumnIndex(columnName);

            for (int index = 0;
                index < RowCount;
                index++)
            {
                SetCellValue(
                    index,
                    columnIndex,
                    value);
            }
        }

        #endregion

        #region Cell Management

        public string GetCellValue(
            int rowIndex,
            int columnIndex)
        {
            ValidateRowIndex(rowIndex);
            ValidateColumnIndex(columnIndex);

            object value =
                _table.Rows[rowIndex][columnIndex];

            if (columnIndex == 0)
                return Convert.ToString(value);

            return cls2DABinarySerializer
                .NormalizeCellValue(value);
        }

        public string GetCellValue(
            int rowIndex,
            string columnName)
        {
            return GetCellValue(
                rowIndex,
                GetRequiredColumnIndex(columnName));
        }

        public void SetCellValue(
            int rowIndex,
            int columnIndex,
            string value)
        {
            ValidateRowIndex(rowIndex);
            ValidateColumnIndex(columnIndex);

            if (columnIndex == 0)
            {
                SetRowLabel(rowIndex, value);
                return;
            }

            _table.Rows[rowIndex][columnIndex] =
                cls2DABinarySerializer
                    .NormalizeCellValue(value);
        }

        public void SetCellValue(
            int rowIndex,
            string columnName,
            string value)
        {
            SetCellValue(
                rowIndex,
                GetRequiredColumnIndex(columnName),
                value);
        }

        public bool IsCellEmpty(
            int rowIndex,
            string columnName)
        {
            string value =
                GetCellValue(rowIndex, columnName);

            return String.IsNullOrEmpty(value) ||
                value == EmptyValue;
        }

        public void ClearCell(
            int rowIndex,
            string columnName)
        {
            int columnIndex =
                GetRequiredColumnIndex(columnName);

            SetCellValue(
                rowIndex,
                columnIndex,
                columnIndex == 0
                    ? String.Empty
                    : EmptyValue);
        }

        public bool TryGetInteger(
            int rowIndex,
            string columnName,
            out int value)
        {
            return Int32.TryParse(
                GetCellValue(rowIndex, columnName),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out value);
        }

        public int GetInteger(
            int rowIndex,
            string columnName)
        {
            return Int32.Parse(
                GetCellValue(rowIndex, columnName),
                CultureInfo.InvariantCulture);
        }

        public void SetInteger(
            int rowIndex,
            string columnName,
            int value)
        {
            SetCellValue(
                rowIndex,
                columnName,
                value.ToString(
                    CultureInfo.InvariantCulture));
        }

        public bool TryGetSingle(
            int rowIndex,
            string columnName,
            out float value)
        {
            return Single.TryParse(
                GetCellValue(rowIndex, columnName),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        public float GetSingle(
            int rowIndex,
            string columnName)
        {
            return Single.Parse(
                GetCellValue(rowIndex, columnName),
                CultureInfo.InvariantCulture);
        }

        public void SetSingle(
            int rowIndex,
            string columnName,
            float value)
        {
            if (Single.IsNaN(value) ||
                Single.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(
                    "value");
            }

            SetCellValue(
                rowIndex,
                columnName,
                value.ToString(
                    "R",
                    CultureInfo.InvariantCulture));
        }

        public int ReplaceValues(
            string columnName,
            string oldValue,
            string newValue,
            bool ignoreCase = false)
        {
            int columnIndex =
                GetRequiredColumnIndex(columnName);

            StringComparison comparison =
                ignoreCase
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;

            int replacements = 0;

            for (int index = 0;
                index < RowCount;
                index++)
            {
                if (String.Equals(
                    GetCellValue(index, columnIndex),
                    oldValue,
                    comparison))
                {
                    SetCellValue(
                        index,
                        columnIndex,
                        newValue);

                    replacements++;
                }
            }

            return replacements;
        }

        public int[] FindRows(
            string columnName,
            string value,
            bool ignoreCase = false)
        {
            int columnIndex =
                GetRequiredColumnIndex(columnName);

            List<int> matches =
                new List<int>();

            StringComparison comparison =
                ignoreCase
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;

            for (int index = 0;
                index < RowCount;
                index++)
            {
                if (String.Equals(
                    GetCellValue(index, columnIndex),
                    value,
                    comparison))
                {
                    matches.Add(index);
                }
            }

            return matches.ToArray();
        }

        #endregion

        #region Copy and Paste Management

        public string[] CopyRow(int rowIndex)
        {
            _copiedRow = GetRowValues(rowIndex);

            _copiedColumns = GetColumnNames(true);

            return (string[])_copiedRow.Clone();
        }

        public string[] GetCopiedRow()
        {
            ThrowIfDisposed();

            return _copiedRow == null
                ? null
                : (string[])_copiedRow.Clone();
        }

        public void ClearCopiedRow()
        {
            ThrowIfDisposed();

            _copiedRow = null;
            _copiedColumns = null;
        }

        public void PasteRow(int rowIndex)
        {
            EnsureCopiedRow();

            PasteRow(
                rowIndex,
                _copiedRow,
                false);
        }

        public void PasteRow(
            int rowIndex,
            string[] values,
            bool allowColumnMismatch = false)
        {
            ValidateRowIndex(rowIndex);

            ValidateRowValues(
                values,
                allowColumnMismatch);

            DataRow row = GetRow(rowIndex);

            int count = Math.Min(
                values.Length,
                TotalColumnCount);

            row.BeginEdit();

            try
            {
                for (int column = 0;
                    column < count;
                    column++)
                {
                    SetCellValue(
                        rowIndex,
                        column,
                        values[column]);
                }

                row.EndEdit();
            }
            catch
            {
                row.CancelEdit();
                throw;
            }
        }

        public int InsertCopiedRow(int rowIndex)
        {
            EnsureCopiedRow();

            return InsertRowValues(
                rowIndex,
                _copiedRow);
        }

        public int InsertRowValues(
            int rowIndex,
            string[] values,
            bool allowColumnMismatch = false)
        {
            ValidateRowValues(
                values,
                allowColumnMismatch);

            string[] dataValues =
                new string[
                    Math.Min(
                        values.Length - 1,
                        ColumnCount)];

            Array.Copy(
                values,
                1,
                dataValues,
                0,
                dataValues.Length);

            return InsertRow(
                rowIndex,
                values[0],
                dataValues);
        }

        public string CopyRowAsCsv(int rowIndex)
        {
            return cls2DACsvSerializer.SerializeRow(
                GetRowValues(rowIndex));
        }

        public void PasteCsvRow(
            int rowIndex,
            string csv,
            bool allowColumnMismatch = false)
        {
            string[] values =
                cls2DACsvSerializer.DeserializeRow(csv);

            PasteRow(
                rowIndex,
                values,
                allowColumnMismatch);
        }

        public int InsertCsvRow(
            int rowIndex,
            string csv,
            bool allowColumnMismatch = false)
        {
            string[] values =
                cls2DACsvSerializer.DeserializeRow(csv);

            return InsertRowValues(
                rowIndex,
                values,
                allowColumnMismatch);
        }

        #endregion

        #region Sorting and Filtering

        public void Sort(
            string columnName,
            bool ascending = true)
        {
            int index =
                GetRequiredColumnIndex(columnName);

            string name =
                _table.Columns[index].ColumnName;

            name = name.Replace("\\", "\\\\")
                .Replace("]", "\\]");

            View.Sort =
                "[" + name + "]" +
                (ascending ? " ASC" : " DESC");
        }

        public void ResetSort()
        {
            View.Sort = String.Empty;
        }

        public void SetFilter(string expression)
        {
            View.RowFilter =
                expression ?? String.Empty;
        }

        public void ResetFilter()
        {
            View.RowFilter = String.Empty;
        }

        public int GetViewRowIndex(int viewIndex)
        {
            if (viewIndex < 0 ||
                viewIndex >= View.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "viewIndex");
            }

            return _table.Rows.IndexOf(
                View[viewIndex].Row);
        }

        public DataTable GetSortedTableCopy()
        {
            return View.ToTable();
        }

        #endregion

        #region TalkTable Management

        /// <summary>
        /// Assigns a caller-owned TalkTable.
        /// </summary>
        public void AssignDialogTlk(clsDialogTlk dialogTlk)
        {
            ThrowIfDisposed();

            if (Object.ReferenceEquals(
                _dialogTlk, dialogTlk))
            {
                return;
            }

            ReleaseDialogTlk();

            _dialogTlk = dialogTlk;
            _ownsDialogTlk = false;
        }

        /// <summary>
        /// Opens an editor-owned TalkTable.
        /// </summary>
        public void LoadDialogTlk(
            string path,
            bool memoryResident = false)
        {
            ThrowIfDisposed();

            clsDialogTlk dialogTlk =
                new clsDialogTlk(
                    path,
                    memoryResident);

            try
            {
                ReleaseDialogTlk();

                _dialogTlk = dialogTlk;
                _ownsDialogTlk = true;
            }
            catch
            {
                dialogTlk.Dispose();
                throw;
            }
        }

        public void LoadGameDialogTlk(
            string gameDirectory,
            bool memoryResident = false)
        {
            if (String.IsNullOrWhiteSpace(gameDirectory))
                throw new ArgumentException(
                    "A game directory is required.",
                    "gameDirectory");

            LoadDialogTlk(
                Path.Combine(
                    gameDirectory,
                    "dialog.tlk"),
                memoryResident);
        }

        public void ClearDialogTlk()
        {
            ThrowIfDisposed();

            ReleaseDialogTlk();
        }

        public string ResolveStringReference(
            int stringReference)
        {
            ThrowIfDisposed();

            if (stringReference < 0)
                return String.Empty;

            if (_dialogTlk == null)
                throw new InvalidOperationException(
                    "No TalkTable has been assigned.");

            return _dialogTlk.GetString(
                stringReference) ?? String.Empty;
        }

        public string ResolveCellString(
            int rowIndex,
            string columnName)
        {
            int stringReference;

            if (!TryGetInteger(
                rowIndex,
                columnName,
                out stringReference))
            {
                return String.Empty;
            }

            return ResolveStringReference(
                stringReference);
        }

        public string[] ResolveColumnStrings(
            string columnName)
        {
            GetRequiredColumnIndex(columnName);

            if (!HasDialogTlk)
                throw new InvalidOperationException(
                    "No TalkTable has been assigned.");

            string[] values =
                new string[RowCount];

            for (int index = 0;
                index < RowCount;
                index++)
            {
                values[index] =
                    ResolveCellString(
                        index,
                        columnName);
            }

            return values;
        }

        /// <summary>
        /// Creates a separate presentation table
        /// containing resolved TalkTable strings.
        /// The original resource remains unchanged.
        /// </summary>
        public DataTable CreateResolvedStringTable(
            params string[] referenceColumns)
        {
            EnsureTable();

            if (referenceColumns == null)
                throw new ArgumentNullException(
                    "referenceColumns");

            if (!HasDialogTlk)
                throw new InvalidOperationException(
                    "No TalkTable has been assigned.");

            DataTable result = _table.Copy();

            try
            {
                foreach (string referenceColumn
                    in referenceColumns)
                {
                    int index =
                        GetRequiredColumnIndex(
                            referenceColumn);

                    string sourceName =
                        GetColumnName(index);

                    string targetName =
                        sourceName + " (Strs)";

                    if (result.Columns.Contains(targetName))
                        throw new InvalidOperationException(
                            "The resolved column already exists: " +
                            targetName);

                    result.Columns.Add(
                        targetName,
                        typeof(string));

                    for (int row = 0;
                        row < RowCount;
                        row++)
                    {
                        result.Rows[row][targetName] =
                            ResolveCellString(
                                row,
                                sourceName);
                    }

                    result.Columns[targetName]
                        .ReadOnly = true;
                }

                return result;
            }
            catch
            {
                result.Dispose();
                throw;
            }
        }

        #endregion

        #region Undo and Change Management

        /// <summary>
        /// Restores the last loaded or committed resource.
        /// </summary>
        public void UndoAll()
        {
            EnsureTable();

            DataTable restored =
                _originalTable.Copy();

            _table.Dispose();

            _table = restored;

            ClearCopiedRow();
        }

        /// <summary>
        /// Establishes the current resource as
        /// the new undo baseline.
        /// </summary>
        public void CommitChanges()
        {
            EnsureTable();

            DataTable snapshot =
                _table.Copy();

            if (_originalTable != null)
                _originalTable.Dispose();

            _originalTable = snapshot;

            _table.AcceptChanges();
            _originalTable.AcceptChanges();
        }

        public void Reload()
        {
            EnsureTable();

            if (String.IsNullOrEmpty(_filePath))
                throw new InvalidOperationException(
                    "The resource has no associated file path.");

            LoadFile(_filePath);
        }

        #endregion

        #region Resource Serialization

        public byte[] ToByteArray()
        {
            EnsureTable();

            return cls2DABinarySerializer.Serialize(
                _table);
        }

        public byte[] ToXmlByteArray(
            bool includeSchema = true)
        {
            EnsureTable();

            return cls2DAXMLSerializer.Serialize(
                _table,
                includeSchema);
        }

        public string ToXml(
            bool includeSchema = true)
        {
            EnsureTable();

            return cls2DAXMLSerializer.ToXml(
                _table,
                includeSchema);
        }

        public string ToCsv(
            bool includeHeader = true)
        {
            EnsureTable();

            return cls2DACsvSerializer.SerializeTable(
                _table,
                includeHeader);
        }

        public void Write(Stream stream)
        {
            EnsureTable();

            cls2DABinarySerializer.Write(
                stream,
                _table);
        }

        public void WriteXml(
            Stream stream,
            bool includeSchema = true)
        {
            EnsureTable();

            cls2DAXMLSerializer.Write(
                stream,
                _table,
                includeSchema);
        }

        public void Write2daV2bFile(string path)
        {
            EnsureTable();

            string fullPath = Path.GetFullPath(path);

            cls2DABinarySerializer.WriteFile(
                fullPath,
                _table);

            SetSavedResource(
                fullPath,
                "binary");
        }

        public void WriteXMLFile(
            string path,
            bool includeSchema = true)
        {
            EnsureTable();

            string fullPath = Path.GetFullPath(path);

            cls2DAXMLSerializer.WriteFile(
                fullPath,
                _table,
                includeSchema);

            SetSavedResource(
                fullPath,
                "xml");
        }

        public void WriteCSVFile(string path)
        {
            EnsureTable();

            string fullPath = Path.GetFullPath(path);

            cls2DACsvSerializer.WriteFile(
                fullPath,
                _table);

            SetSavedResource(
                fullPath,
                "csv");
        }

        public void Save()
        {
            EnsureTable();

            if (String.IsNullOrEmpty(_filePath))
                throw new InvalidOperationException(
                    "The resource has no associated file path.");

            SaveAs(_filePath);
        }

        public void SaveAs(string path)
        {
            EnsureTable();

            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException(
                    "A file path is required.", "path");

            switch (Path.GetExtension(path)
                .ToLowerInvariant())
            {
                case ".2da":
                    Write2daV2bFile(path);
                    break;

                case ".xml":
                    WriteXMLFile(path);
                    break;

                case ".csv":
                    WriteCSVFile(path);
                    break;

                default:
                    throw new NotSupportedException(
                        "Unsupported 2DA output format.");
            }
        }

        #endregion

        #region Resource Validation

        public void Validate()
        {
            EnsureTable();

            cls2DABinarySerializer.ValidateTable(
                _table);

            // Serialization also validates offsets,
            // encoding and the string-data size limit.
            cls2DABinarySerializer.Serialize(_table);
        }

        public bool TryValidate(out string error)
        {
            try
            {
                Validate();

                error = String.Empty;

                return true;
            }
            catch (InvalidDataException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (ArgumentException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (InvalidOperationException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (OverflowException ex)
            {
                error = ex.Message;
                return false;
            }
        }

        #endregion

        #region Internal Management

        private void ReplaceTable(
            DataTable table,
            string fileName,
            string filePath,
            string fileType)
        {
            DataTable snapshot;

            try
            {
                cls2DABinarySerializer.ValidateTable(table);

                table.AcceptChanges();

                snapshot = table.Copy();
            }
            catch
            {
                table.Dispose();
                throw;
            }

            if (_table != null)
                _table.Dispose();

            if (_originalTable != null)
                _originalTable.Dispose();

            _table = table;
            _originalTable = snapshot;

            _fileName = fileName ?? String.Empty;
            _filePath = filePath ?? String.Empty;
            _fileType = fileType ?? String.Empty;

            ClearCopiedRow();
        }

        private void SetSavedResource(
            string path,
            string fileType)
        {
            _filePath = path;
            _fileName = Path.GetFileName(path);
            _fileType = fileType;

            CommitChanges();
        }

        private int GetRequiredColumnIndex(string name)
        {
            int index = IndexOfColumnName(name);

            if (index < 0)
                throw new ArgumentException(
                    "The column does not exist: " + name,
                    "name");

            return index;
        }

        private void ValidateRowIndex(int rowIndex)
        {
            EnsureTable();

            if (rowIndex < 0 ||
                rowIndex >= RowCount)
            {
                throw new ArgumentOutOfRangeException(
                    "rowIndex");
            }
        }

        private void ValidateColumnIndex(int columnIndex)
        {
            EnsureTable();

            if (columnIndex < 0 ||
                columnIndex >= TotalColumnCount)
            {
                throw new ArgumentOutOfRangeException(
                    "columnIndex");
            }
        }

        private void ValidateDataColumnIndex(
            int columnIndex)
        {
            ValidateColumnIndex(columnIndex);

            if (columnIndex == 0)
                throw new InvalidOperationException(
                    "The row-label column cannot be modified " +
                    "as a resource data column.");
        }

        private void ValidateRowValues(
            string[] values,
            bool allowColumnMismatch)
        {
            EnsureTable();

            if (values == null)
                throw new ArgumentNullException("values");

            if (values.Length == 0)
                throw new ArgumentException(
                    "A row must contain at least a row label.",
                    "values");

            if (!allowColumnMismatch &&
                values.Length != TotalColumnCount)
            {
                throw new ArgumentException(
                    "The supplied row does not match " +
                    "the resource column count.",
                    "values");
            }

            cls2DABinarySerializer.ValidateRowLabel(
                values[0]);
        }

        private void EnsureCopiedRow()
        {
            EnsureTable();

            if (_copiedRow == null ||
                _copiedColumns == null)
            {
                throw new InvalidOperationException(
                    "No row has been copied.");
            }

            string[] currentColumns =
                GetColumnNames(true);

            if (currentColumns.Length !=
                _copiedColumns.Length)
            {
                throw new InvalidOperationException(
                    "The resource column structure has changed.");
            }

            for (int index = 0;
                index < currentColumns.Length;
                index++)
            {
                if (!String.Equals(
                    currentColumns[index],
                    _copiedColumns[index],
                    StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "The resource column structure has changed.");
                }
            }
        }

        private static bool TablesAreEqual(
            DataTable first,
            DataTable second)
        {
            if (first == null || second == null)
                return first == second;

            if (first.Columns.Count !=
                second.Columns.Count)
            {
                return false;
            }

            if (first.Rows.Count != second.Rows.Count)
                return false;

            for (int column = 0;
                column < first.Columns.Count;
                column++)
            {
                if (first.Columns[column].ColumnName !=
                    second.Columns[column].ColumnName)
                {
                    return false;
                }

                if (first.Columns[column].DataType !=
                    second.Columns[column].DataType)
                {
                    return false;
                }
            }

            for (int row = 0;
                row < first.Rows.Count;
                row++)
            {
                if (first.Rows[row].RowState ==
                    DataRowState.Deleted ||
                    second.Rows[row].RowState ==
                    DataRowState.Deleted)
                {
                    return false;
                }

                for (int column = 0;
                    column < first.Columns.Count;
                    column++)
                {
                    if (!Object.Equals(
                        first.Rows[row][column],
                        second.Rows[row][column]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void EnsureTable()
        {
            ThrowIfDisposed();

            if (_table == null)
                throw new InvalidOperationException(
                    "No 2DA resource has been loaded.");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    GetType().FullName);
        }

        private void ReleaseDialogTlk()
        {
            clsDialogTlk dialogTlk = _dialogTlk;

            bool ownsDialogTlk = _ownsDialogTlk;

            _dialogTlk = null;
            _ownsDialogTlk = false;

            if (ownsDialogTlk && dialogTlk != null)
                dialogTlk.Dispose();
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            try
            {
                ReleaseDialogTlk();
            }
            finally
            {
                if (_table != null)
                {
                    _table.Dispose();
                    _table = null;
                }

                if (_originalTable != null)
                {
                    _originalTable.Dispose();
                    _originalTable = null;
                }

                _copiedRow = null;
                _copiedColumns = null;
            }
        }

        #endregion
    }
}