// Odyssey SDK: cls2DAEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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

        /// <summary>Stores the empty value.</summary>
        public const string EmptyValue =
            cls2DABinarySerializer.EmptyValue;

        /// <summary>Stores the row label column name.</summary>
        public const string RowLabelColumnName =
            cls2DABinarySerializer.RowLabelColumnName;

        /// <summary>Stores the unknown game version.</summary>
        public const int UnknownGameVersion = -1;
        /// <summary>Stores the kotor version.</summary>
        public const int KotorVersion = 0;
        /// <summary>Stores the kotor2 version.</summary>
        public const int Kotor2Version = 1;

        #endregion

        #region Private Fields

        /// <summary>Stores the table.</summary>
        private DataTable _table;
        /// <summary>Stores the original table.</summary>
        private DataTable _originalTable;

        /// <summary>Stores the copied row.</summary>
        private string[] _copiedRow;
        /// <summary>Stores the copied columns.</summary>
        private string[] _copiedColumns;

        /// <summary>Stores the file name.</summary>
        private string _fileName;
        /// <summary>Stores the file path.</summary>
        private string _filePath;
        /// <summary>Stores the file type.</summary>
        private string _fileType;

        /// <summary>Stores the kotor version index.</summary>
        private int _kotorVersionIndex = -1;

        /// <summary>Stores the dialog tlk.</summary>
        private clsDialogTlk _dialogTlk;
        /// <summary>Stores the owns dialog tlk.</summary>
        private bool _ownsDialogTlk;

        /// <summary>Stores the disposed.</summary>
        private bool _disposed;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        public cls2DAEditor()
        {
            _fileName = String.Empty;
            _filePath = String.Empty;
            _fileType = String.Empty;
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public cls2DAEditor(int kotorVersionIndex)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public cls2DAEditor(byte[] data)
            : this(data, -1)
        {
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public cls2DAEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(kotorVersionIndex)
        {
            Load(data);
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value. The default is -1.</param>
        public cls2DAEditor(
            string fileName,
            byte[] data,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            Load(data, fileName);
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value. The default is -1.</param>
        public cls2DAEditor(
            string path,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            LoadFile(path);
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value. The default is -1.</param>
        public cls2DAEditor(
            Stream stream,
            int kotorVersionIndex = -1)
            : this(kotorVersionIndex)
        {
            Load(stream);
        }

        /// <summary>Initializes a new instance of <c>cls2DAEditor</c>.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value. The default is -1.</param>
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

        /// <summary>Gets the dt.</summary>
        public DataTable dt
        {
            get { return Table; }
        }

        /// <summary>Gets the view.</summary>
        public DataView View
        {
            get { return Table.DefaultView; }
        }

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                ThrowIfDisposed();
                return _fileName;
            }
        }

        /// <summary>Gets the file path.</summary>
        public string FilePath
        {
            get
            {
                ThrowIfDisposed();
                return _filePath;
            }
        }

        /// <summary>Gets the file type.</summary>
        public string FileType
        {
            get
            {
                ThrowIfDisposed();
                return _fileType;
            }
        }

        /// <summary>Gets whether the loaded condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLoaded
        {
            get
            {
                ThrowIfDisposed();
                return _table != null;
            }
        }

        /// <summary>Gets the row count.</summary>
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

        /// <summary>Gets the total column count.</summary>
        public int TotalColumnCount
        {
            get
            {
                EnsureTable();
                return _table.Columns.Count;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get { return RowCount == 0; }
        }

        /// <summary>Gets whether this object has copied row.</summary>
        public bool HasCopiedRow
        {
            get
            {
                ThrowIfDisposed();
                return _copiedRow != null;
            }
        }

        /// <summary>Gets whether the sorted condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSorted
        {
            get
            {
                return !String.IsNullOrEmpty(View.Sort);
            }
        }

        /// <summary>Gets whether this object has dialog tlk.</summary>
        public bool HasDialogTlk
        {
            get
            {
                ThrowIfDisposed();
                return _dialogTlk != null;
            }
        }

        /// <summary>Gets or sets the dialog tlk.</summary>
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

        /// <summary>Gets or sets the kotor version index.</summary>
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

        /// <summary>Gets whether this object has changes.</summary>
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

        /// <summary>Creates the current object.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="columnNames">The column names value.</param>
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

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        public void Load(byte[] data)
        {
            Load(data, "2DA");
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="fileName">The file-system path used by this operation.</param>
        public void Load(
            byte[] data,
            string fileName)
        {
            ThrowIfDisposed();

            bool text = data != null && data.Length >= 8 && System.Text.Encoding.ASCII.GetString(data, 0, 8) == "2DA V2.0";
            DataTable table = text ? cls2DATextSerializer.Deserialize(data, fileName) : cls2DABinarySerializer.Deserialize(data, fileName);

            ReplaceTable(
                table,
                fileName,
                String.Empty,
                text ? "text" : "binary");
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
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

        /// <summary>Loads file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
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
                    Load(File.ReadAllBytes(path), Path.GetFileName(path));
                    _filePath = Path.GetFullPath(path);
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

        /// <summary>Loads binary file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Loads from xml file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Loads from csv file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Loads xml.</summary>
        /// <param name="xml">The xml value.</param>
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

        /// <summary>Loads csv.</summary>
        /// <param name="csv">The csv value.</param>
        /// <param name="tableName">The table name value.</param>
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

        /// <summary>Loads table.</summary>
        /// <param name="table">The table value.</param>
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

        /// <summary>Gets table copy.</summary>
        /// <returns>The value of <c>Table.Copy()</c>.</returns>
        public DataTable GetTableCopy()
        {
            return Table.Copy();
        }

        /// <summary>Creates data table.</summary>
        /// <returns>The value of <c>GetTableCopy()</c>.</returns>
        public DataTable CreateDataTable()
        {
            return GetTableCopy();
        }

        #endregion

        #region Row Management

        /// <summary>Gets row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>_table.Rows[rowIndex]</c>.</returns>
        public DataRow GetRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            return _table.Rows[rowIndex];
        }

        /// <summary>Gets row values.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>values</c>.</returns>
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

        /// <summary>Adds row.</summary>
        /// <returns>The value of <c>InsertRow(RowCount)</c>.</returns>
        public int AddRow()
        {
            return InsertRow(RowCount);
        }

        /// <summary>Adds row.</summary>
        /// <param name="rowLabel">The row label value.</param>
        /// <param name="values">The values value.</param>
        /// <returns>The value of <c>InsertRow( RowCount, rowLabel, values)</c>.</returns>
        public int AddRow(
            string rowLabel,
            params string[] values)
        {
            return InsertRow(
                RowCount,
                rowLabel,
                values);
        }

        /// <summary>Inserts row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>InsertRow( rowIndex, &quot;new&quot;, new string[0])</c>.</returns>
        public int InsertRow(int rowIndex)
        {
            return InsertRow(
                rowIndex,
                "new",
                new string[0]);
        }

        /// <summary>Inserts row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="rowLabel">The row label value.</param>
        /// <param name="values">The values value.</param>
        /// <returns>The value of <c>rowIndex</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: rowIndex.</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: values.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Too many values were supplied..</exception>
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

        /// <summary>Removes row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        public void RemoveRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            _table.Rows.RemoveAt(rowIndex);
        }

        /// <summary>Clears rows.</summary>
        public void ClearRows()
        {
            EnsureTable();

            _table.Rows.Clear();
        }

        /// <summary>Performs the duplicate row operation.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>InsertRowValues( rowIndex + 1, values)</c>.</returns>
        public int DuplicateRow(int rowIndex)
        {
            ValidateRowIndex(rowIndex);

            string[] values = GetRowValues(rowIndex);

            return InsertRowValues(
                rowIndex + 1,
                values);
        }

        /// <summary>Moves row.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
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

        /// <summary>Finds row by label.</summary>
        /// <param name="rowLabel">The row label value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the ContainsRowLabel predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="rowLabel">The row label value.</param>
        /// <returns>The value of <c>FindRowByLabel(rowLabel) &gt;= 0</c>.</returns>
        public bool ContainsRowLabel(string rowLabel)
        {
            return FindRowByLabel(rowLabel) >= 0;
        }

        /// <summary>Evaluates the IsLastRow predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>RowCount &gt; 0 &amp;&amp; rowIndex == RowCount - 1</c>.</returns>
        public bool IsLastRow(int rowIndex)
        {
            EnsureTable();

            return RowCount > 0 &&
                rowIndex == RowCount - 1;
        }

        #endregion

        #region Row Label Management

        /// <summary>Gets row label.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>Convert.ToString( GetRow(rowIndex)[0])</c>.</returns>
        public string GetRowLabel(int rowIndex)
        {
            return Convert.ToString(
                GetRow(rowIndex)[0]);
        }

        /// <summary>Sets row label.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="rowLabel">The row label value.</param>
        public void SetRowLabel(
            int rowIndex,
            string rowLabel)
        {
            cls2DABinarySerializer.ValidateRowLabel(
                rowLabel);

            GetRow(rowIndex)[0] = rowLabel;
        }

        /// <summary>Gets row labels.</summary>
        /// <returns>The value of <c>labels</c>.</returns>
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

        /// <summary>Evaluates the IsCol0AllNumbers predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the renumber row label column operation.</summary>
        /// <param name="startingValue">The starting value value. The default is 0.</param>
        /// <param name="requireNumericLabels">The require numeric labels value. The default is true.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: One or more row labels are not integers..</exception>
        /// <exception cref="OverflowException">An explicit check fails: The row-label range exceeds Int32..</exception>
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

        /// <summary>Evaluates the HasDuplicateRowLabels predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the index of column name operation.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the ContainsColumn predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>IndexOfColumnName(name) &gt;= 0</c>.</returns>
        public bool ContainsColumn(string name)
        {
            return IndexOfColumnName(name) >= 0;
        }

        /// <summary>Gets column names.</summary>
        /// <param name="includeRowLabel">The include row label value. The default is false.</param>
        /// <returns>The value of <c>names</c>.</returns>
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

        /// <summary>Gets column name.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <returns>The value of <c>_table.Columns[columnIndex].ColumnName</c>.</returns>
        public string GetColumnName(int columnIndex)
        {
            ValidateColumnIndex(columnIndex);

            return _table.Columns[columnIndex].ColumnName;
        }

        /// <summary>Inserts column.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="defaultValue">The default value value. The default is EmptyValue.</param>
        /// <returns>The value of <c>InsertColumn( TotalColumnCount, columnName, defaultValue)</c>.</returns>
        public int InsertColumn(
            string columnName,
            string defaultValue = EmptyValue)
        {
            return InsertColumn(
                TotalColumnCount,
                columnName,
                defaultValue);
        }

        /// <summary>Inserts column.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="defaultValue">The default value value. The default is EmptyValue.</param>
        /// <returns>The value of <c>column.Ordinal</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: columnIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The column already exists..</exception>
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

        /// <summary>Removes column.</summary>
        /// <param name="columnName">The column name value.</param>
        public void RemoveColumn(string columnName)
        {
            RemoveColumn(
                GetRequiredColumnIndex(columnName));
        }

        /// <summary>Removes column.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void RemoveColumn(int columnIndex)
        {
            ValidateDataColumnIndex(columnIndex);

            if (ColumnCount == 1)
                throw new InvalidOperationException(
                    "A 2DA resource requires at least " +
                    "one data column.");

            _table.Columns.RemoveAt(columnIndex);
        }

        /// <summary>Renames column.</summary>
        /// <param name="oldName">The old name value.</param>
        /// <param name="newName">The new name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The column name already exists..</exception>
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

        /// <summary>Moves column.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
        public void MoveColumn(
            int sourceIndex,
            int destinationIndex)
        {
            ValidateDataColumnIndex(sourceIndex);
            ValidateDataColumnIndex(destinationIndex);

            _table.Columns[sourceIndex]
                .SetOrdinal(destinationIndex);
        }

        /// <summary>Gets column values.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>GetColumnValues( GetRequiredColumnIndex(columnName))</c>.</returns>
        public string[] GetColumnValues(
            string columnName)
        {
            return GetColumnValues(
                GetRequiredColumnIndex(columnName));
        }

        /// <summary>Gets column values.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <returns>The value of <c>values</c>.</returns>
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

        /// <summary>Performs the fill column operation.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Gets cell value.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnIndex">The column index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets cell value.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>GetCellValue( rowIndex, GetRequiredColumnIndex(columnName))</c>.</returns>
        public string GetCellValue(
            int rowIndex,
            string columnName)
        {
            return GetCellValue(
                rowIndex,
                GetRequiredColumnIndex(columnName));
        }

        /// <summary>Sets cell value.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnIndex">The column index value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Sets cell value.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Evaluates the IsCellEmpty predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>String.IsNullOrEmpty(value) || value == EmptyValue</c>.</returns>
        public bool IsCellEmpty(
            int rowIndex,
            string columnName)
        {
            string value =
                GetCellValue(rowIndex, columnName);

            return String.IsNullOrEmpty(value) ||
                value == EmptyValue;
        }

        /// <summary>Clears cell.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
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

        /// <summary>Attempts to get integer.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">Receives value when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets integer.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>Int32.Parse( GetCellValue(rowIndex, columnName), CultureInfo.InvariantCulture)</c>.</returns>
        public int GetInteger(
            int rowIndex,
            string columnName)
        {
            return Int32.Parse(
                GetCellValue(rowIndex, columnName),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Sets integer.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Attempts to get single.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">Receives value when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets single.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>Single.Parse( GetCellValue(rowIndex, columnName), CultureInfo.InvariantCulture)</c>.</returns>
        public float GetSingle(
            int rowIndex,
            string columnName)
        {
            return Single.Parse(
                GetCellValue(rowIndex, columnName),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Sets single.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: value.</exception>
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

        /// <summary>Replaces values.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="oldValue">The old value value.</param>
        /// <param name="newValue">The new value value.</param>
        /// <param name="ignoreCase">The ignore case value. The default is false.</param>
        /// <returns>The value of <c>replacements</c>.</returns>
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

        /// <summary>Finds rows.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="ignoreCase">The ignore case value. The default is false.</param>
        /// <returns>The value of <c>matches.ToArray()</c>.</returns>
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

        /// <summary>Copies row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>(string[])_copiedRow.Clone()</c>.</returns>
        public string[] CopyRow(int rowIndex)
        {
            _copiedRow = GetRowValues(rowIndex);

            _copiedColumns = GetColumnNames(true);

            return (string[])_copiedRow.Clone();
        }

        /// <summary>Gets copied row.</summary>
        /// <returns>The value of <c>_copiedRow == null ? null : (string[])_copiedRow.Clone()</c>.</returns>
        public string[] GetCopiedRow()
        {
            ThrowIfDisposed();

            return _copiedRow == null
                ? null
                : (string[])_copiedRow.Clone();
        }

        /// <summary>Clears copied row.</summary>
        public void ClearCopiedRow()
        {
            ThrowIfDisposed();

            _copiedRow = null;
            _copiedColumns = null;
        }

        /// <summary>Performs the paste row operation.</summary>
        /// <param name="rowIndex">The row index value.</param>
        public void PasteRow(int rowIndex)
        {
            EnsureCopiedRow();

            PasteRow(
                rowIndex,
                _copiedRow,
                false);
        }

        /// <summary>Performs the paste row operation.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="values">The values value.</param>
        /// <param name="allowColumnMismatch">The allow column mismatch value. The default is false.</param>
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

        /// <summary>Inserts copied row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>InsertRowValues( rowIndex, _copiedRow)</c>.</returns>
        public int InsertCopiedRow(int rowIndex)
        {
            EnsureCopiedRow();

            return InsertRowValues(
                rowIndex,
                _copiedRow);
        }

        /// <summary>Inserts row values.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="values">The values value.</param>
        /// <param name="allowColumnMismatch">The allow column mismatch value. The default is false.</param>
        /// <returns>The value of <c>InsertRow( rowIndex, values[0], dataValues)</c>.</returns>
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

        /// <summary>Copies row as csv.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <returns>The value of <c>cls2DACsvSerializer.SerializeRow( GetRowValues(rowIndex))</c>.</returns>
        public string CopyRowAsCsv(int rowIndex)
        {
            return cls2DACsvSerializer.SerializeRow(
                GetRowValues(rowIndex));
        }

        /// <summary>Performs the paste csv row operation.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="csv">The csv value.</param>
        /// <param name="allowColumnMismatch">The allow column mismatch value. The default is false.</param>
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

        /// <summary>Inserts csv row.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="csv">The csv value.</param>
        /// <param name="allowColumnMismatch">The allow column mismatch value. The default is false.</param>
        /// <returns>The value of <c>InsertRowValues( rowIndex, values, allowColumnMismatch)</c>.</returns>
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

        /// <summary>Sorts the current object.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="ascending">The ascending value. The default is true.</param>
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

        /// <summary>Resets sort.</summary>
        public void ResetSort()
        {
            View.Sort = String.Empty;
        }

        /// <summary>Sets filter.</summary>
        /// <param name="expression">The expression value.</param>
        public void SetFilter(string expression)
        {
            View.RowFilter =
                expression ?? String.Empty;
        }

        /// <summary>Resets filter.</summary>
        public void ResetFilter()
        {
            View.RowFilter = String.Empty;
        }

        /// <summary>Gets view row index.</summary>
        /// <param name="viewIndex">The view index value.</param>
        /// <returns>The value of <c>_table.Rows.IndexOf( View[viewIndex].Row)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: viewIndex.</exception>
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

        /// <summary>Gets sorted table copy.</summary>
        /// <returns>The value of <c>View.ToTable()</c>.</returns>
        public DataTable GetSortedTableCopy()
        {
            DataTable result = View.ToTable();
            if (Table.ExtendedProperties.ContainsKey(cls2DATextSerializer.DefaultProperty))
                result.ExtendedProperties[cls2DATextSerializer.DefaultProperty] = Table.ExtendedProperties[cls2DATextSerializer.DefaultProperty];
            return result;
        }

        #endregion

        #region TalkTable Management

        /// <summary>
        /// Assigns a caller-owned TalkTable.
        /// </summary>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="memoryResident">The memory resident value. The default is false.</param>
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

        /// <summary>Loads game dialog tlk.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="memoryResident">The memory resident value. The default is false.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A game directory is required..</exception>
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

        /// <summary>Clears dialog tlk.</summary>
        public void ClearDialogTlk()
        {
            ThrowIfDisposed();

            ReleaseDialogTlk();
        }

        /// <summary>Resolves string reference.</summary>
        /// <param name="stringReference">The string reference value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No TalkTable has been assigned..</exception>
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

        /// <summary>Resolves cell string.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Resolves column strings.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>values</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No TalkTable has been assigned..</exception>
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
        /// <param name="referenceColumns">The reference columns value.</param>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Reloads the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The resource has no associated file path..</exception>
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

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>cls2DABinarySerializer.Serialize( _table)</c>.</returns>
        public byte[] ToByteArray()
        {
            EnsureTable();

            return cls2DABinarySerializer.Serialize(
                _table);
        }

        /// <summary>Performs the to xml byte array operation.</summary>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
        /// <returns>The value of <c>cls2DAXMLSerializer.Serialize( _table, includeSchema)</c>.</returns>
        public byte[] ToXmlByteArray(
            bool includeSchema = true)
        {
            EnsureTable();

            return cls2DAXMLSerializer.Serialize(
                _table,
                includeSchema);
        }

        /// <summary>Performs the to xml operation.</summary>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
        /// <returns>The value of <c>cls2DAXMLSerializer.ToXml( _table, includeSchema)</c>.</returns>
        public string ToXml(
            bool includeSchema = true)
        {
            EnsureTable();

            return cls2DAXMLSerializer.ToXml(
                _table,
                includeSchema);
        }

        /// <summary>Performs the to csv operation.</summary>
        /// <param name="includeHeader">The include header value. The default is true.</param>
        /// <returns>The value of <c>cls2DACsvSerializer.SerializeTable( _table, includeHeader)</c>.</returns>
        public string ToCsv(
            bool includeHeader = true)
        {
            EnsureTable();

            return cls2DACsvSerializer.SerializeTable(
                _table,
                includeHeader);
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Write(Stream stream)
        {
            EnsureTable();

            cls2DABinarySerializer.Write(
                stream,
                _table);
        }

        /// <summary>Writes xml.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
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

        /// <summary>Performs the write2da v2b file operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Writes xml file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="includeSchema">The include schema value. The default is true.</param>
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

        /// <summary>Writes csv file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The resource has no associated file path..</exception>
        public void Save()
        {
            EnsureTable();

            if (String.IsNullOrEmpty(_filePath))
                throw new InvalidOperationException(
                    "The resource has no associated file path.");

            SaveAs(_filePath);
        }

        /// <summary>Saves as.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: Unsupported 2DA output format..</exception>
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
                    if (_fileType == "text") WriteTextFile(path); else Write2daV2bFile(path);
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

        /// <summary>Writes a 2DA V2.0 text table atomically, preserving its optional DEFAULT value.</summary>
        public void WriteTextFile(string path)
        {
            EnsureTable(); string full = Path.GetFullPath(path);
            cls2DABinarySerializer.WriteFileAtomic(full, cls2DATextSerializer.Serialize(_table));
            SetSavedResource(full, "text");
        }

        /// <summary>Validates the current object.</summary>
        public void Validate()
        {
            EnsureTable();

            cls2DABinarySerializer.ValidateTable(
                _table);

            // Serialization also validates offsets,
            // encoding and the string-data size limit.
            if (_fileType == "text") cls2DATextSerializer.Serialize(_table); else cls2DABinarySerializer.Serialize(_table);
        }

        /// <summary>Attempts to validate.</summary>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Replaces table.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="fileType">The file type value.</param>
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

        /// <summary>Sets saved resource.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="fileType">The file type value.</param>
        private void SetSavedResource(
            string path,
            string fileType)
        {
            _filePath = path;
            _fileName = Path.GetFileName(path);
            _fileType = fileType;

            CommitChanges();
        }

        /// <summary>Gets required column index.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>index</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: name.</exception>
        private int GetRequiredColumnIndex(string name)
        {
            int index = IndexOfColumnName(name);

            if (index < 0)
                throw new ArgumentException(
                    "The column does not exist: " + name,
                    "name");

            return index;
        }

        /// <summary>Validates row index.</summary>
        /// <param name="rowIndex">The row index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: rowIndex.</exception>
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

        /// <summary>Validates column index.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: columnIndex.</exception>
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

        /// <summary>Validates data column index.</summary>
        /// <param name="columnIndex">The column index value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private void ValidateDataColumnIndex(
            int columnIndex)
        {
            ValidateColumnIndex(columnIndex);

            if (columnIndex == 0)
                throw new InvalidOperationException(
                    "The row-label column cannot be modified " +
                    "as a resource data column.");
        }

        /// <summary>Validates row values.</summary>
        /// <param name="values">The values value.</param>
        /// <param name="allowColumnMismatch">The allow column mismatch value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: values.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A row must contain at least a row label.; values.</exception>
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

        /// <summary>Checks copied row.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No row has been copied.; The resource column structure has changed..</exception>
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

        /// <summary>Performs the tables are equal operation.</summary>
        /// <param name="first">The first value.</param>
        /// <param name="second">The second value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool TablesAreEqual(
            DataTable first,
            DataTable second)
        {
            if (first == null || second == null)
                return first == second;
            if (Convert.ToString(first.ExtendedProperties[cls2DATextSerializer.DefaultProperty]) != Convert.ToString(second.ExtendedProperties[cls2DATextSerializer.DefaultProperty])) return false;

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

        /// <summary>Checks table.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No 2DA resource has been loaded..</exception>
        private void EnsureTable()
        {
            ThrowIfDisposed();

            if (_table == null)
                throw new InvalidOperationException(
                    "No 2DA resource has been loaded.");
        }

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    GetType().FullName);
        }

        /// <summary>Releases dialog tlk.</summary>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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
