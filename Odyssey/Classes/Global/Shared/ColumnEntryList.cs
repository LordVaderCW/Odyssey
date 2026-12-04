// Odyssey SDK: ColumnEntryList.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Data;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides column entry list functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    [Serializable]
    public class ColumnEntryList : Collection<ColumnEntry>
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ColumnEntryList</c>.</summary>
        public ColumnEntryList()
        {
        }

        /// <summary>Initializes a new instance of <c>ColumnEntryList</c>.</summary>
        /// <param name="columns">The columns value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: columns.</exception>
        public ColumnEntryList(
            IEnumerable<ColumnEntry> columns)
        {
            if (columns == null)
            {
                throw new ArgumentNullException("columns");
            }

            foreach (ColumnEntry column in columns)
            {
                this.Add(column);
            }
        }

        /// <summary>Initializes a new instance of <c>ColumnEntryList</c>.</summary>
        /// <param name="table">The table value.</param>
        public ColumnEntryList(DataTable table)
        {
            this.LoadColumns(table);
        }

        #endregion

        #region Properties

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return this.Count == 0;
            }
        }

        /// <summary>Accesses the item at the supplied index.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        public ColumnEntry this[string nativeColumnName]
        {
            get
            {
                return this.GetColumn(nativeColumnName);
            }
        }

        #endregion

        #region Column Creation

        /// <summary>Adds the current object.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <param name="displayColumnName">The display column name value.</param>
        /// <param name="dataType">The data type value.</param>
        /// <returns>The value of <c>column</c>.</returns>
        public ColumnEntry Add(
            string nativeColumnName,
            string displayColumnName,
            Type dataType)
        {
            ColumnEntry column = new ColumnEntry(
                nativeColumnName,
                displayColumnName,
                dataType);

            this.Add(column);

            return column;
        }

        /// <summary>Adds the current object.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="dataType">The data type value.</param>
        /// <returns>The value of <c>this.Add( columnName, columnName, dataType)</c>.</returns>
        public ColumnEntry Add(
            string columnName,
            Type dataType)
        {
            return this.Add(
                columnName,
                columnName,
                dataType);
        }

        #endregion

        #region Column Retrieval

        /// <summary>Gets column.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>ColumnEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ColumnEntry GetColumn(
            string nativeColumnName)
        {
            int index = this.IndexOf(nativeColumnName);

            if (index < 0)
            {
                return null;
            }

            return this[index];
        }

        /// <summary>Gets column by display name.</summary>
        /// <param name="displayColumnName">The display column name value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public ColumnEntry GetColumnByDisplayName(
            string displayColumnName)
        {
            ColumnEntry result = null;

            foreach (ColumnEntry column in this)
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

        /// <summary>Performs the index of operation.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int IndexOf(string nativeColumnName)
        {
            if (string.IsNullOrWhiteSpace(nativeColumnName))
            {
                return -1;
            }

            for (int i = 0; i < this.Count; i++)
            {
                if (string.Equals(
                    this[i].nativeColName,
                    nativeColumnName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Performs the contains operation.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The value of <c>this.IndexOf(nativeColumnName) &gt;= 0</c>.</returns>
        public bool Contains(string nativeColumnName)
        {
            return this.IndexOf(nativeColumnName) >= 0;
        }

        /// <summary>Gets native column names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetNativeColumnNames()
        {
            string[] names = new string[this.Count];

            for (int i = 0; i < this.Count; i++)
            {
                names[i] = this[i].nativeColName;
            }

            return names;
        }

        /// <summary>Gets display column names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetDisplayColumnNames()
        {
            string[] names = new string[this.Count];

            for (int i = 0; i < this.Count; i++)
            {
                names[i] = this[i].displayColName;
            }

            return names;
        }

        #endregion

        #region Column Removal

        /// <summary>Removes the current object.</summary>
        /// <param name="nativeColumnName">The native column name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool Remove(string nativeColumnName)
        {
            int index = this.IndexOf(nativeColumnName);

            if (index < 0)
            {
                return false;
            }

            this.RemoveAt(index);

            return true;
        }

        #endregion

        #region DataTable Integration

        /// <summary>Loads columns.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public void LoadColumns(DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException("table");
            }

            ColumnEntryList columns =
                new ColumnEntryList();

            foreach (DataColumn dataColumn in table.Columns)
            {
                columns.Add(
                    dataColumn.ColumnName,
                    dataColumn.Caption,
                    dataColumn.DataType);
            }

            this.Clear();

            foreach (ColumnEntry column in columns)
            {
                this.Add(column);
            }
        }

        /// <summary>Performs the from data table operation.</summary>
        /// <param name="table">The table value.</param>
        /// <returns>The resulting <c>ColumnEntryList</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ColumnEntryList FromDataTable(
            DataTable table)
        {
            return new ColumnEntryList(table);
        }

        /// <summary>Creates data table.</summary>
        /// <returns>The value of <c>this.CreateDataTable(&quot;Columns&quot;)</c>.</returns>
        public DataTable CreateDataTable()
        {
            return this.CreateDataTable("Columns");
        }

        /// <summary>Creates data table.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>table</c>.</returns>
        public DataTable CreateDataTable(string tableName)
        {
            DataTable table = new DataTable(
                tableName ?? string.Empty);

            try
            {
                foreach (ColumnEntry column in this)
                {
                    column.Validate();

                    DataColumn dataColumn = new DataColumn(
                        column.nativeColName,
                        column.data_type);

                    dataColumn.Caption =
                        column.displayColName;

                    table.Columns.Add(dataColumn);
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

        #region Copy System

        /// <summary>Copies the current object.</summary>
        /// <returns>The value of <c>copy</c>.</returns>
        public ColumnEntryList Copy()
        {
            ColumnEntryList copy =
                new ColumnEntryList();

            foreach (ColumnEntry column in this)
            {
                copy.Add(column.Copy());
            }

            return copy;
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>columns</c>.</returns>
        public ColumnEntry[] ToArray()
        {
            ColumnEntry[] columns =
                new ColumnEntry[this.Count];

            this.CopyTo(columns, 0);

            return columns;
        }

        #endregion

        #region Validation

        /// <summary>Validates column.</summary>
        /// <param name="column">The column value.</param>
        /// <param name="excludedIndex">The excluded index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: column.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: column.</exception>
        private void ValidateColumn(
            ColumnEntry column,
            int excludedIndex)
        {
            if (column == null)
            {
                throw new ArgumentNullException("column");
            }

            column.Validate();

            for (int i = 0; i < this.Count; i++)
            {
                if (i == excludedIndex)
                {
                    continue;
                }

                if (string.Equals(
                    this[i].nativeColName,
                    column.nativeColName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Duplicate column name: " +
                        column.nativeColName,
                        "column");
                }
            }
        }

        /// <summary>Validates the current object.</summary>
        public void Validate()
        {
            for (int i = 0; i < this.Count; i++)
            {
                this.ValidateColumn(this[i], i);
            }
        }

        #endregion

        #region Collection Overrides

        /// <summary>Inserts item.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="item">The item value.</param>
        protected override void InsertItem(
            int index,
            ColumnEntry item)
        {
            this.ValidateColumn(item, -1);

            base.InsertItem(index, item);
        }

        /// <summary>Sets item.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="item">The item value.</param>
        protected override void SetItem(
            int index,
            ColumnEntry item)
        {
            this.ValidateColumn(item, index);

            base.SetItem(index, item);
        }

        #endregion
    }
}