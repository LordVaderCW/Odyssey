// Odyssey SDK: TreeBaseItem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.ItemSystem.Definitions
{
    /// <summary>
    /// Represents a base item definition, normally
    /// originating from baseitems.2da.
    /// </summary>
    [Serializable]
    public class TreeBaseItem
    {
        #region Legacy Fields

        /// <summary>Stores the itemtype.</summary>
        public string _itemtype;

        /// <summary>Stores the label.</summary>
        public string _label;

        /// <summary>Stores the name.</summary>
        public string _name;

        /// <summary>Stores the slots.</summary>
        public string _slots;

        /// <summary>Stores the index.</summary>
        public int _index;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>TreeBaseItem</c>.</summary>
        public TreeBaseItem()
            : this(
                -1,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>TreeBaseItem</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="itemtype">The itemtype value.</param>
        /// <param name="label">The label value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="slots">The slots value.</param>
        public TreeBaseItem(
            int index,
            string itemtype,
            string label,
            string name,
            string slots)
        {
            this.Index = index;

            this.ItemType = itemtype;

            this.Label = label;

            this.Name = name;

            this.EquipableSlots = slots;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the index.</summary>
        public int Index
        {
            get { return this._index; }
            set { this._index = value; }
        }

        /// <summary>Gets or sets the item type.</summary>
        public string ItemType
        {
            get { return this._itemtype; }

            set
            {
                this._itemtype =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets or sets the label.</summary>
        public string Label
        {
            get { return this._label; }

            set
            {
                this._label =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get { return this._name; }

            set
            {
                this._name =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets or sets the equipable slots.</summary>
        public string EquipableSlots
        {
            get { return this._slots; }

            set
            {
                this._slots =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets the text.</summary>
        public string Text
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.Name))
                {
                    return this.Name;
                }

                return this.Label ?? string.Empty;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return this.Index >= 0; }
        }

        #endregion

        #region Equipment Slot Interpretation

        /// <summary>
        /// Attempts to interpret the equipment-slot
        /// definition as a 32-bit bitmask.
        ///
        /// Supports decimal and hexadecimal notation.
        /// </summary>
        /// <param name="mask">Receives mask when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetEquipableSlotMask(
            out uint mask)
        {
            mask = 0;

            if (string.IsNullOrWhiteSpace(
                this.EquipableSlots))
            {
                return false;
            }

            string value =
                this.EquipableSlots.Trim();

            if (value == "****")
            {
                return false;
            }

            if (value.StartsWith(
                "0x",
                StringComparison.OrdinalIgnoreCase))
            {
                return uint.TryParse(
                    value.Substring(2),
                    NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture,
                    out mask);
            }

            return uint.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out mask);
        }

        /// <summary>Gets the equipable slot mask.</summary>
        public uint EquipableSlotMask
        {
            get
            {
                uint mask;

                if (this.TryGetEquipableSlotMask(
                    out mask))
                {
                    return mask;
                }

                return 0U;
            }
        }

        /// <summary>Gets whether the equipable condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEquipable
        {
            get
            {
                return this.EquipableSlotMask != 0U;
            }
        }

        /// <summary>
        /// Determines whether all requested equipment
        /// slot bits are present in the item definition.
        /// </summary>
        /// <param name="slotMask">The slot mask value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool SupportsEquipmentSlot(uint slotMask)
        {
            if (slotMask == 0U)
            {
                return false;
            }

            uint availableSlots;

            if (!this.TryGetEquipableSlotMask(
                out availableSlots))
            {
                return false;
            }

            return
                (availableSlots & slotMask) ==
                slotMask;
        }

        #endregion

        #region Cloning

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>TreeBaseItem</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public TreeBaseItem Clone()
        {
            return new TreeBaseItem(
                this.Index,
                this.ItemType,
                this.Label,
                this.Name,
                this.EquipableSlots);
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Text</c>.</returns>
        public override string ToString()
        {
            return this.Text;
        }

        #endregion
    }
}