// Odyssey SDK: InventoryItem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.ItemSystem.Inventory
{
    /// <summary>
    /// Represents an item or item stack within an inventory.
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        #region Legacy Fields

        /// <summary>Stores the name.</summary>
        public string _Name;
        /// <summary>Stores the res ref.</summary>
        public string _ResRef;
        /// <summary>Stores the equipable slots.</summary>
        public string _EquipableSlots;
        /// <summary>Stores the quantity.</summary>
        public int _Quantity;
        /// <summary>Stores the dropable.</summary>
        public bool _Dropable;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>InventoryItem</c>.</summary>
        public InventoryItem()
            : this(
                string.Empty,
                string.Empty,
                string.Empty,
                1,
                true)
        {
        }

        /// <summary>Initializes a new instance of <c>InventoryItem</c>.</summary>
        /// <param name="Name">The name value.</param>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="EquipableSlots">The equipable slots value. The default is &quot;&quot;.</param>
        /// <param name="Quantity">The quantity value. The default is 1.</param>
        /// <param name="Dropable">The dropable value. The default is true.</param>
        public InventoryItem(
            string Name,
            string ResRef,
            string EquipableSlots = "",
            int Quantity = 1,
            bool Dropable = true)
        {
            this.Name = Name;
            this.ResRef = ResRef;
            this.EquipableSlots = EquipableSlots;
            this.Quantity = Quantity;
            this.Droppable = Dropable;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get { return this._Name; }
            set { this._Name = value ?? string.Empty; }
        }

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef
        {
            get { return this._ResRef; }
            set { this._ResRef = value ?? string.Empty; }
        }

        /// <summary>Gets or sets the equipable slots.</summary>
        public string EquipableSlots
        {
            get { return this._EquipableSlots; }
            set
            {
                this._EquipableSlots =
                    value ?? string.Empty;
            }
        }

        /// <summary>Gets or sets the quantity.</summary>
        public int Quantity
        {
            get { return this._Quantity; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        "Item quantity cannot be negative.");
                }

                this._Quantity = value;
            }
        }

        /// <summary>Gets or sets the droppable.</summary>
        public bool Droppable
        {
            get { return this._Dropable; }
            set { this._Dropable = value; }
        }

        /// <summary>
        /// Compatibility alias for the original spelling.
        /// </summary>
        public bool Dropable
        {
            get { return this.Droppable; }
            set { this.Droppable = value; }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get { return this.Quantity == 0; }
        }

        /// <summary>Gets whether the stack condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsStack
        {
            get { return this.Quantity > 1; }
        }

        /// <summary>Gets whether this object has resource reference.</summary>
        public bool HasResourceReference
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    this.ResRef);
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get { return ".uti"; }
        }

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                return this.ResRef +
                    this.FileExtension;
            }
        }

        /// <summary>
        /// Returns a human-readable inventory description.
        /// </summary>
        public string Text
        {
            get
            {
                string displayText =
                    this.Name + " (" +
                    this.ResRef + ")";

                if (this.Quantity > 1)
                {
                    displayText +=
                        "\tQty: " +
                        this.Quantity.ToString(
                            CultureInfo.InvariantCulture);
                }

                return displayText;
            }
        }

        #endregion

        #region Quantity Management

        /// <summary>
        /// Increases the quantity of this inventory entry.
        /// </summary>
        /// <param name="quantity">The quantity value.</param>
        public void AddQuantity(int quantity)
        {
            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            this.Quantity = checked(
                this.Quantity + quantity);
        }

        /// <summary>
        /// Removes the requested quantity from this entry.
        /// </summary>
        /// <param name="quantity">The quantity value.</param>
        public void RemoveQuantity(int quantity)
        {
            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            if (quantity > this.Quantity)
            {
                throw new InvalidOperationException(
                    "Insufficient item quantity.");
            }

            this.Quantity -= quantity;
        }

        /// <summary>
        /// Attempts to remove a quantity without throwing
        /// when insufficient items are available.
        /// </summary>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryRemoveQuantity(int quantity)
        {
            if (quantity < 0 ||
                quantity > this.Quantity)
            {
                return false;
            }

            this.Quantity -= quantity;

            return true;
        }

        #endregion

        #region Item Comparison

        /// <summary>
        /// Determines whether another entry has matching
        /// resource and inventory metadata.
        ///
        /// This does not determine whether the game engine
        /// permits the underlying item type to be stacked.
        /// </summary>
        /// <param name="item">The item value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool CanStackWith(InventoryItem item)
        {
            if (item == null ||
                !this.HasResourceReference ||
                !item.HasResourceReference)
            {
                return false;
            }

            return
                string.Equals(
                    this.ResRef,
                    item.ResRef,
                    StringComparison.OrdinalIgnoreCase) &&

                string.Equals(
                    this.EquipableSlots,
                    item.EquipableSlots,
                    StringComparison.OrdinalIgnoreCase) &&

                this.Droppable == item.Droppable;
        }

        #endregion

        #region Cloning

        /// <summary>
        /// Creates an independent copy of this inventory entry.
        /// </summary>
        /// <returns>The resulting <c>InventoryItem</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public InventoryItem Clone()
        {
            return new InventoryItem(
                this.Name,
                this.ResRef,
                this.EquipableSlots,
                this.Quantity,
                this.Droppable);
        }

        /// <summary>
        /// Separates a quantity into a new inventory entry.
        /// </summary>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The value of <c>item</c>.</returns>
        public InventoryItem Split(int quantity)
        {
            if (quantity <= 0 ||
                quantity > this.Quantity)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            InventoryItem item = this.Clone();

            item.Quantity = quantity;

            this.RemoveQuantity(quantity);

            return item;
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