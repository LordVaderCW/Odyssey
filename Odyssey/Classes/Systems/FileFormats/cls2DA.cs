// Odyssey SDK: cls2DA.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.FileFormats
{
    // 2DA SYSTEM.

    /// <summary>Provides cls2 da functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class cls2DA
    {
        #region Fields

        /// <summary>Stores the ary2da.</summary>
        protected byte[] ary2da;
        /// <summary>Stores the ary2da strings.</summary>
        protected string[,] ary2daStrings;

        /// <summary>Stores the row labels.</summary>
        public string[] RowLabels;
        /// <summary>Stores the col names.</summary>
        public string[] ColNames;

        /// <summary>Stores the num rows.</summary>
        protected int numRows;
        /// <summary>Stores the num columns.</summary>
        protected int numColumns;

        #endregion

        #region Properties

        /// <summary>Gets the row count.</summary>
        public int RowCount
        {
            get
            {
                return numRows;
            }
        }

        /// <summary>Gets the rows upper bound.</summary>
        public int RowsUpperBound
        {
            get
            {
                return checked(numRows - 1);
            }
        }

        /// <summary>Gets the column count.</summary>
        public int ColumnCount
        {
            get
            {
                return numColumns;
            }
        }

        /// <summary>Gets the column upper bound.</summary>
        public int ColumnUpperBound
        {
            get
            {
                return checked(numColumns - 1);
            }
        }

        #endregion

        #region Constructor

        /// <summary>Initializes a new instance of <c>cls2DA</c>.</summary>
        /// <param name="raw2daData">The raw2da data bytes.</param>
        public cls2DA(byte[] raw2daData)
        {
            ary2da = raw2daData;
            CreateDataTable();
        }

        #endregion

        #region Data Table

        /// <summary>Creates data table.</summary>
        public void CreateDataTable()
        {
            checked
            {
                ASCIIEncoding asciiEncoding = new ASCIIEncoding();

                int i = 9;

                // Locate the end of the column header.
                while (i < ary2da.Length &&
                       ary2da[i] != 0)
                {
                    i++;
                }

                int rowCountOffset = i + 1;

                // Read the 32-bit little-endian row count.
                numRows = (int)(
                    ary2da[rowCountOffset] |
                    (uint)ary2da[rowCountOffset + 1] << 8 |
                    (uint)ary2da[rowCountOffset + 2] << 16 |
                    (uint)ary2da[rowCountOffset + 3] << 24);

                // Extract the column names.
                ColNames = asciiEncoding.GetString(
                    ary2da,
                    9,
                    i - 10
                ).Split(
                    new char[] { '\t' },
                    StringSplitOptions.None
                );

                numColumns = ColNames.Length;

                // Allocate the table, including the row label column.
                ary2daStrings = new string[
                    numRows,
                    numColumns + 1
                ];

                int rowLabelCount = 0;
                int rowLabelOffset = rowCountOffset + 4;

                i = rowLabelOffset;

                // Locate the end of the row labels.
                while (i < ary2da.Length)
                {
                    if (ary2da[i] == 9)
                    {
                        rowLabelCount++;

                        if (rowLabelCount == numRows)
                        {
                            break;
                        }
                    }

                    i++;
                }

                i++;

                int cellOffsetTable = i;

                // Extract the row labels.
                RowLabels = asciiEncoding.GetString(
                    ary2da,
                    rowLabelOffset,
                    i - rowCountOffset - 5
                ).Split(
                    new char[] { '\t' },
                    StringSplitOptions.None
                );

                // Locate the beginning of the string data block.
                int stringDataOffset = i +
                    (numRows * numColumns + 1) * 2;

                // Populate the data table.
                for (int row = 0; row < numRows; row++)
                {
                    // Column zero contains the row label.
                    ary2daStrings[row, 0] = RowLabels[row];

                    for (int column = 0;
                         column < numColumns;
                         column++)
                    {
                        // Locate the cell's 16-bit string offset.
                        int cellOffset =
                            (column + row * numColumns) * 2 +
                            cellOffsetTable;

                        // Resolve the absolute string position.
                        int stringOffset =
                            stringDataOffset +
                            ary2da[cellOffset] +
                            256 * ary2da[cellOffset + 1];

                        int stringEnd = stringOffset;

                        // Locate the null terminator.
                        while (stringEnd < ary2da.Length &&
                               ary2da[stringEnd] != 0)
                        {
                            stringEnd++;
                        }

                        string text;

                        if (stringEnd > stringOffset)
                        {
                            text = asciiEncoding.GetString(
                                ary2da,
                                stringOffset,
                                stringEnd - stringOffset
                            );
                        }
                        else
                        {
                            text = "****";
                        }

                        ary2daStrings[row, column + 1] = text;
                    }
                }
            }
        }

        #endregion

        #region Row Access

        /// <summary>Gets row.</summary>
        /// <param name="rowNumber">The row number value.</param>
        /// <returns>The resulting <c>Array</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Array GetRow(object rowNumber)
        {
            if (ary2daStrings == null)
            {
                return null;
            }

            checked
            {
                int rowIndex = Convert.ToInt32(rowNumber);

                string[] array = new string[numColumns];

                for (int i = 0; i < numColumns; i++)
                {
                    array[i] = ary2daStrings[rowIndex, i];
                }

                return array;
            }
        }

        #endregion

        #region Indexed Data Access

        /// <summary>Gets indice data.</summary>
        /// <param name="rowNumber">The row number value.</param>
        /// <param name="colNumber">The col number value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetIndiceData(int rowNumber, int colNumber)
        {
            if (ary2daStrings != null)
            {
                return ary2daStrings[rowNumber, colNumber];
            }

            return null;
        }

        /// <summary>Gets indice data.</summary>
        /// <param name="rowNumber">The row number value.</param>
        /// <param name="colName">The col name value.</param>
        /// <returns>The value of <c>text</c>.</returns>
        public string GetIndiceData(int rowNumber, string colName)
        {
            int columnIndex = Array.IndexOf(ColNames, colName);

            string text = null;

            try
            {
                if (ary2daStrings != null && columnIndex != -1)
                {
                    text = ary2daStrings[
                        rowNumber,
                        checked(columnIndex + 1)
                    ];
                }
            }
            catch (Exception)
            {
                text = "ERROR";
            }

            return text;
        }

        /// <summary>Gets indice data.</summary>
        /// <param name="rowName">The row name value.</param>
        /// <param name="colNumber">The col number value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetIndiceData(string rowName, int colNumber)
        {
            int rowIndex = Array.IndexOf(RowLabels, rowName);

            if (ary2daStrings != null && rowIndex != -1)
            {
                return ary2daStrings[
                    checked(rowIndex + 1),
                    colNumber
                ];
            }

            return null;
        }

        /// <summary>Gets indice data.</summary>
        /// <param name="rowName">The row name value.</param>
        /// <param name="colName">The col name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetIndiceData(string rowName, string colName)
        {
            int columnIndex = Array.IndexOf(ColNames, colName);
            int rowIndex = Array.IndexOf(RowLabels, rowName);

            if (ary2daStrings != null &&
                columnIndex != -1 &&
                rowIndex != -1)
            {
                return ary2daStrings[
                    checked(rowIndex + 1),
                    checked(columnIndex + 1)
                ];
            }

            return null;
        }

        #endregion

    }


    /// <summary>Provides base items2 da functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    public class clsBaseItems2DA : cls2DA
    {
        #region Constructor

        /// <summary>Initializes a new instance of <c>clsBaseItems2DA</c>.</summary>
        /// <param name="raw2daData">The raw2da data bytes.</param>
        public clsBaseItems2DA(byte[] raw2daData)
            : base(raw2daData)
        {
        }

        #endregion

        #region Public Methods

        /// <summary>Gets item names and types.</summary>
        /// <param name="dialogtlk">The dialogtlk value.</param>
        /// <returns>The value of <c>result.ToString()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: dialogtlk.</exception>
        public string GetItemNamesAndTypes(clsDialogTlk dialogtlk)
        {
            if (dialogtlk == null)
            {
                throw new ArgumentNullException("dialogtlk");
            }

            StringBuilder result = new StringBuilder();

            int rowsUpperBound = this.RowsUpperBound;

            for (int i = 0; i <= rowsUpperBound; i++)
            {
                string itemName = this.GetIndiceData(i, "name");

                int stringReference;

                if (int.TryParse(itemName, out stringReference))
                {
                    itemName = dialogtlk.GetString(stringReference);
                }
                else
                {
                    itemName = "****";
                }

                result.AppendFormat(
                    "{0},{1},{2},{3}",
                    this.GetIndiceData(i, "itemtype"),
                    this.GetIndiceData(i, "label"),
                    itemName,
                    this.GetIndiceData(i, "equipableslots"));

                result.AppendLine();
            }

            return result.ToString();
        }

        /// <summary>Gets item names and types list.</summary>
        /// <param name="dialogtlk">The dialogtlk value.</param>
        /// <returns>The value of <c>items</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: dialogtlk.</exception>
        public List<BaseItemEntry> GetItemNamesAndTypesList(
            clsDialogTlk dialogtlk)
        {
            if (dialogtlk == null)
            {
                throw new ArgumentNullException("dialogtlk");
            }

            List<BaseItemEntry> items =
                new List<BaseItemEntry>();

            int rowsUpperBound = this.RowsUpperBound;

            for (int i = 0; i <= rowsUpperBound; i++)
            {
                string itemName = this.GetIndiceData(i, "name");

                int stringReference;

                if (int.TryParse(itemName, out stringReference))
                {
                    itemName = dialogtlk.GetString(stringReference);
                }
                else
                {
                    itemName = "(" +
                        this.GetIndiceData(i, "label") + ")";
                }

                BaseItemEntry item = new BaseItemEntry(
                    i,
                    this.GetIndiceData(i, "itemtype"),
                    this.GetIndiceData(i, "label"),
                    itemName,
                    this.GetIndiceData(i, "equipableslots"));

                items.Add(item);
            }

            return items;
        }

        #endregion
    }

    /// <summary>Provides base item entry functionality in the Odyssey.Classes.Systems.FileFormats namespace.</summary>
    [Serializable]
    public class BaseItemEntry
    {
        #region Properties

        /// <summary>Gets or sets the index.</summary>
        public int Index { get; set; }

        /// <summary>Gets or sets the item type.</summary>
        public string ItemType { get; set; }

        /// <summary>Gets or sets the label.</summary>
        public string Label { get; set; }

        /// <summary>Gets or sets the item name.</summary>
        public string ItemName { get; set; }

        /// <summary>Gets or sets the equipable slots.</summary>
        public string EquipableSlots { get; set; }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>BaseItemEntry</c>.</summary>
        public BaseItemEntry()
        {
            this.Index = -1;
            this.ItemType = string.Empty;
            this.Label = string.Empty;
            this.ItemName = string.Empty;
            this.EquipableSlots = string.Empty;
        }

        /// <summary>Initializes a new instance of <c>BaseItemEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="itemType">The item type value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="itemName">The item name value.</param>
        /// <param name="equipableSlots">The equipable slots value.</param>
        public BaseItemEntry(
            int index,
            string itemType,
            string label,
            string itemName,
            string equipableSlots)
        {
            this.Index = index;
            this.ItemType = itemType;
            this.Label = label;
            this.ItemName = itemName;
            this.EquipableSlots = equipableSlots;
        }

        #endregion
    }
}
