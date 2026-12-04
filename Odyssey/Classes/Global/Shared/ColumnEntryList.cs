using System;
using System.Data;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Global.Shared
{
    [Serializable]
    public class ColumnEntryList : Collection<ColumnEntry>
    {
        #region Constructors

        public ColumnEntryList()
        {
        }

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

        public ColumnEntryList(DataTable table)
        {
            this.LoadColumns(table);
        }

        #endregion

        #region Properties

        public bool IsEmpty
        {
            get
            {
                return this.Count == 0;
            }
        }

        public ColumnEntry this[string nativeColumnName]
        {
            get
            {
                return this.GetColumn(nativeColumnName);
            }
        }

        #endregion

        #region Column Creation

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

        public bool Contains(string nativeColumnName)
        {
            return this.IndexOf(nativeColumnName) >= 0;
        }

        public string[] GetNativeColumnNames()
        {
            string[] names = new string[this.Count];

            for (int i = 0; i < this.Count; i++)
            {
                names[i] = this[i].nativeColName;
            }

            return names;
        }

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

        public static ColumnEntryList FromDataTable(
            DataTable table)
        {
            return new ColumnEntryList(table);
        }

        public DataTable CreateDataTable()
        {
            return this.CreateDataTable("Columns");
        }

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

        public ColumnEntry[] ToArray()
        {
            ColumnEntry[] columns =
                new ColumnEntry[this.Count];

            this.CopyTo(columns, 0);

            return columns;
        }

        #endregion

        #region Validation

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

        public void Validate()
        {
            for (int i = 0; i < this.Count; i++)
            {
                this.ValidateColumn(this[i], i);
            }
        }

        #endregion

        #region Collection Overrides

        protected override void InsertItem(
            int index,
            ColumnEntry item)
        {
            this.ValidateColumn(item, -1);

            base.InsertItem(index, item);
        }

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