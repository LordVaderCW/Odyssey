// Odyssey SDK: ColumnEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides column entry functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    [Serializable]
    public class ColumnEntry
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ColumnEntry</c>.</summary>
        public ColumnEntry()
        {
            this.nativeColName = string.Empty;
            this.displayColName = string.Empty;
            this.data_type = typeof(string);
        }

        /// <summary>Initializes a new instance of <c>ColumnEntry</c>.</summary>
        /// <param name="nativeColName">The native col name value.</param>
        /// <param name="displayColName">The display col name value.</param>
        /// <param name="dataType">The data type value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A native column name is required..</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: dataType.</exception>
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

        /// <summary>Initializes a new instance of <c>ColumnEntry</c>.</summary>
        /// <param name="columnName">The column name value.</param>
        /// <param name="dataType">The data type value.</param>
        public ColumnEntry(
            string columnName,
            Type dataType)
            : this(columnName, columnName, dataType)
        {
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the native col name.</summary>
        public string nativeColName
        {
            get;
            set;
        }

        /// <summary>Gets or sets the display col name.</summary>
        public string displayColName
        {
            get;
            set;
        }

        /// <summary>Gets or sets the data type.</summary>
        public Type data_type
        {
            get;
            set;
        }

        /// <summary>Gets the data type name.</summary>
        public string DataTypeName
        {
            get
            {
                return this.data_type == null
                    ? string.Empty
                    : this.data_type.Name;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Copies the current object.</summary>
        /// <returns>The resulting <c>ColumnEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ColumnEntry Copy()
        {
            return new ColumnEntry
            {
                nativeColName = this.nativeColName,
                displayColName = this.displayColName,
                data_type = this.data_type
            };
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The column definition is invalid..</exception>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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