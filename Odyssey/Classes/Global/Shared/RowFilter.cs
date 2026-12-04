// Odyssey SDK: RowFilter.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Text;
using System.Xml.Serialization;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides row filter functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    [Serializable]
    public class RowFilter
    {
        #region Fields

        /// <summary>Stores the gd type.</summary>
        public string GD_type;

        /// <summary>Stores the active.</summary>
        public bool active;

        /// <summary>Stores the filter parts.</summary>
        private ArrayList m_FilterParts;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>RowFilter</c>.</summary>
        public RowFilter()
        {
            this.active = false;
            this.m_FilterParts = new ArrayList();
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the filter parts.</summary>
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

        /// <summary>Gets the count.</summary>
        [XmlIgnore]
        public int Count
        {
            get
            {
                return this.m_FilterParts.Count;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Adds the current object.</summary>
        /// <param name="filterPart">The filter part value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filterPart.</exception>
        public void Add(RowFilterPart filterPart)
        {
            if (filterPart == null)
            {
                throw new ArgumentNullException(
                    "filterPart");
            }

            this.m_FilterParts.Add(filterPart);
        }

        /// <summary>Removes the current object.</summary>
        /// <param name="filterPart">The filter part value.</param>
        public void Remove(RowFilterPart filterPart)
        {
            this.m_FilterParts.Remove(filterPart);
        }

        /// <summary>Removes at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveAt(int index)
        {
            this.m_FilterParts.RemoveAt(index);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            this.m_FilterParts.Clear();
        }

        /// <summary>Gets filter part.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>(RowFilterPart) this.m_FilterParts[index]</c>.</returns>
        public RowFilterPart GetFilterPart(int index)
        {
            return (RowFilterPart)
                this.m_FilterParts[index];
        }

        #endregion

        #region Filter Generation

        /// <summary>Performs the filter string operation.</summary>
        /// <returns>The value of <c>builder.ToString().Trim()</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The filter contains an invalid filter part..</exception>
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

        /// <summary>Gets active filter string.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.FilterString()</c>.</returns>
        public override string ToString()
        {
            return this.FilterString();
        }

        #endregion
    }

    /// <summary>Provides row filter part functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    [Serializable]
    public class RowFilterPart
    {
        #region Private Fields

        /// <summary>Stores the m native col name.</summary>
        private string m_nativeColName;

        /// <summary>Stores the m display col name.</summary>
        private string m_displayColName;

        /// <summary>Stores the m filter text.</summary>
        private string m_filterText;

        /// <summary>Stores the m match oper.</summary>
        private string m_matchOper;

        /// <summary>Stores the m concat oper.</summary>
        private string m_concatOper;

        /// <summary>Stores the m datatype.</summary>
        private string m_datatype;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>RowFilterPart</c>.</summary>
        public RowFilterPart()
        {
            this.m_nativeColName = string.Empty;
            this.m_displayColName = string.Empty;
            this.m_filterText = string.Empty;
            this.m_matchOper = string.Empty;
            this.m_concatOper = string.Empty;
            this.m_datatype = string.Empty;
        }

        /// <summary>Initializes a new instance of <c>RowFilterPart</c>.</summary>
        /// <param name="nativeColName">The native col name value.</param>
        /// <param name="displayColName">The display col name value.</param>
        /// <param name="matchOper">The match oper value.</param>
        /// <param name="filterText">The filter text value.</param>
        /// <param name="concatOper">The concat oper value.</param>
        /// <param name="dataType">The data type value.</param>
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

        /// <summary>Gets or sets the native column name.</summary>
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

        /// <summary>Gets or sets the display column name.</summary>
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

        /// <summary>Gets or sets the match operator.</summary>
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

        /// <summary>Gets or sets the filter text.</summary>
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

        /// <summary>Gets or sets the concat operator.</summary>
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

        /// <summary>Gets or sets the datatype.</summary>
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

        /// <summary>Gets the quoted filter text.</summary>
        [XmlIgnore]
        public string quotedFilterText
        {
            get
            {
                return this.quoteFilterText();
            }
        }

        /// <summary>Gets the filter string.</summary>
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

        /// <summary>Performs the quote filter text operation.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Formats boolean.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="FormatException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.filterString</c>.</returns>
        public override string ToString()
        {
            return this.filterString;
        }

        #endregion
    }

}
