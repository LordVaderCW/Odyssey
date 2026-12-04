using System;

namespace Odyssey.Classes.Global.Shared
{
    [Serializable]
    public class ColumnEntry
    {
        #region Constructors

        public ColumnEntry()
        {
            this.nativeColName = string.Empty;
            this.displayColName = string.Empty;
            this.data_type = typeof(string);
        }

        public ColumnEntry(
            string nativeColName,
            string displayColName,
            Type dataType)
        {
            if (string.IsNullOrWhiteSpace(nativeColName))
            {
                throw new ArgumentException(
                    "A native column name is required.",
                    "nativeColName");
            }

            if (dataType == null)
            {
                throw new ArgumentNullException("dataType");
            }

            this.nativeColName = nativeColName;

            this.displayColName =
                string.IsNullOrWhiteSpace(displayColName)
                ? nativeColName
                : displayColName;

            this.data_type = dataType;
        }

        public ColumnEntry(
            string columnName,
            Type dataType)
            : this(columnName, columnName, dataType)
        {
        }

        #endregion

        #region Properties

        public string nativeColName
        {
            get;
            set;
        }

        public string displayColName
        {
            get;
            set;
        }

        public Type data_type
        {
            get;
            set;
        }

        public string DataTypeName
        {
            get
            {
                return this.data_type == null
                    ? string.Empty
                    : this.data_type.Name;
            }
        }

        public bool IsValid
        {
            get
            {
                return
                    !string.IsNullOrWhiteSpace(
                        this.nativeColName) &&
                    this.data_type != null;
            }
        }

        #endregion

        #region Methods

        public ColumnEntry Copy()
        {
            return new ColumnEntry
            {
                nativeColName = this.nativeColName,
                displayColName = this.displayColName,
                data_type = this.data_type
            };
        }

        public void Validate()
        {
            if (!this.IsValid)
            {
                throw new InvalidOperationException(
                    "The column definition is invalid.");
            }
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return string.IsNullOrEmpty(
                this.displayColName)
                ? this.nativeColName
                : this.displayColName;
        }

        #endregion
    }
}