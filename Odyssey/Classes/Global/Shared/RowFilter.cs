using System;
using System.Collections;
using System.Text;
using System.Xml.Serialization;

namespace Odyssey.Classes.Global.Shared
{
    [Serializable]
    public class RowFilter
    {
        #region Fields

        public string GD_type;

        public bool active;

        private ArrayList m_FilterParts;

        #endregion

        #region Constructors

        public RowFilter()
        {
            this.active = false;
            this.m_FilterParts = new ArrayList();
        }

        #endregion

        #region Properties

        [XmlArray]
        [XmlArrayItem(typeof(RowFilterPart))]
        public ArrayList FilterParts
        {
            get
            {
                return this.m_FilterParts;
            }

            set
            {
                this.m_FilterParts =
                    value ?? new ArrayList();
            }
        }

        [XmlIgnore]
        public int Count
        {
            get
            {
                return this.m_FilterParts.Count;
            }
        }

        [XmlIgnore]
        public bool IsEmpty
        {
            get
            {
                return this.m_FilterParts.Count == 0;
            }
        }

        #endregion

        #region Filter Management

        public void Add(RowFilterPart filterPart)
        {
            if (filterPart == null)
            {
                throw new ArgumentNullException(
                    "filterPart");
            }

            this.m_FilterParts.Add(filterPart);
        }

        public void Remove(RowFilterPart filterPart)
        {
            this.m_FilterParts.Remove(filterPart);
        }

        public void RemoveAt(int index)
        {
            this.m_FilterParts.RemoveAt(index);
        }

        public void Clear()
        {
            this.m_FilterParts.Clear();
        }

        public RowFilterPart GetFilterPart(int index)
        {
            return (RowFilterPart)
                this.m_FilterParts[index];
        }

        #endregion

        #region Filter Generation

        public string FilterString()
        {
            StringBuilder builder =
                new StringBuilder();

            for (int i = 0;
                i < this.m_FilterParts.Count;
                i++)
            {
                RowFilterPart filterPart =
                    this.m_FilterParts[i] as RowFilterPart;

                if (filterPart == null)
                {
                    throw new InvalidOperationException(
                        "The filter contains an invalid filter part.");
                }

                if (i > 0)
                {
                    builder.Append(" ");
                }

                builder.Append(filterPart.filterString);
            }

            return builder.ToString().Trim();
        }

        public string GetActiveFilterString()
        {
            if (!this.active)
            {
                return string.Empty;
            }

            return this.FilterString();
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.FilterString();
        }

        #endregion
    }

    [Serializable]
    public class RowFilterPart
    {
        #region Private Fields

        private string m_nativeColName;

        private string m_displayColName;

        private string m_filterText;

        private string m_matchOper;

        private string m_concatOper;

        private string m_datatype;

        #endregion

        #region Constructors

        public RowFilterPart()
        {
            this.m_nativeColName = string.Empty;
            this.m_displayColName = string.Empty;
            this.m_filterText = string.Empty;
            this.m_matchOper = string.Empty;
            this.m_concatOper = string.Empty;
            this.m_datatype = string.Empty;
        }

        public RowFilterPart(
            string nativeColName,
            string displayColName,
            string matchOper,
            string filterText,
            string concatOper,
            string dataType)
        {
            this.m_nativeColName = nativeColName;
            this.m_displayColName = displayColName;
            this.m_matchOper = matchOper;
            this.m_filterText = filterText;
            this.m_concatOper = concatOper;
            this.m_datatype = dataType;
        }

        #endregion

        #region Properties

        public string nativeColumnName
        {
            get
            {
                return this.m_nativeColName;
            }

            set
            {
                this.m_nativeColName = value;
            }
        }

        public string displayColumnName
        {
            get
            {
                return this.m_displayColName;
            }

            set
            {
                this.m_displayColName = value;
            }
        }

        public string matchOperator
        {
            get
            {
                return this.m_matchOper;
            }

            set
            {
                this.m_matchOper = value;
            }
        }

        public string filterText
        {
            get
            {
                return this.m_filterText;
            }

            set
            {
                this.m_filterText = value;
            }
        }

        public string concatOperator
        {
            get
            {
                return this.m_concatOper;
            }

            set
            {
                this.m_concatOper = value;
            }
        }

        public string datatype
        {
            get
            {
                return this.m_datatype;
            }

            set
            {
                this.m_datatype = value;
            }
        }

        [XmlIgnore]
        public string quotedFilterText
        {
            get
            {
                return this.quoteFilterText();
            }
        }

        [XmlIgnore]
        public string filterString
        {
            get
            {
                return string.Concat(
                    this.m_nativeColName,
                    " ",
                    this.m_matchOper,
                    " ",
                    this.quoteFilterText(),
                    " ",
                    this.m_concatOper).Trim();
            }
        }

        #endregion

        #region Filter Formatting

        private string quoteFilterText()
        {
            string text =
                this.m_filterText ?? string.Empty;

            string matchOperator =
                (this.m_matchOper ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            string dataType =
                (this.m_datatype ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            if (dataType.StartsWith(
                "SYSTEM.",
                StringComparison.Ordinal))
            {
                dataType = dataType.Substring(7);
            }

            switch (matchOperator)
            {
                case "IN":
                case "NOT IN":

                    return text;

                case "IS NULL":
                case "IS NOT NULL":

                    return string.Empty;
            }

            switch (dataType)
            {
                case "BYTE":
                case "SBYTE":
                case "INT16":
                case "UINT16":
                case "INT32":
                case "UINT32":
                case "INT64":
                case "UINT64":
                case "SINGLE":
                case "DOUBLE":
                case "DECIMAL":

                    return text;

                case "BOOLEAN":
                case "BOOL":

                    return this.FormatBoolean(text);

                case "DATE":
                case "DATETIME":

                    return "#" + text + "#";

                case "CHAR":
                case "STRING":

                    return "'" +
                        text.Replace("'", "''") +
                        "'";

                default:

                    throw new NotSupportedException(
                        "Unsupported filter data type: " +
                        this.m_datatype);
            }
        }

        private string FormatBoolean(string value)
        {
            bool result;

            if (Boolean.TryParse(value, out result))
            {
                return result ? "TRUE" : "FALSE";
            }

            if (value == "1")
            {
                return "TRUE";
            }

            if (value == "0")
            {
                return "FALSE";
            }

            throw new FormatException(
                "Invalid Boolean filter value: " +
                value);
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.filterString;
        }

        #endregion
    }

}
