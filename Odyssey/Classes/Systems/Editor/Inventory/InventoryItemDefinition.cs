// Odyssey SDK: InventoryItemDefinition.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    /// <summary>Provides inventory item definition functionality in the Odyssey.Classes.Systems.Editor.Inventory namespace.</summary>
    public sealed class InventoryItemDefinition
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>InventoryItemDefinition</c>.</summary>
        public InventoryItemDefinition()
        {
            this.Name = string.Empty;
            this.ResRef = string.Empty;
            this.BaseItemIndex = -1;
            this.BaseItemName = string.Empty;
            this.CategoryIndex = -1;
            this.CategoryName = string.Empty;
            this.EquipmentSlots = InventorySlot.None;
        }

        /// <summary>Initializes a new instance of <c>InventoryItemDefinition</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="baseItemIndex">The base item index value.</param>
        /// <param name="baseItemName">The base item name value.</param>
        /// <param name="categoryIndex">The category index value.</param>
        /// <param name="categoryName">The category name value.</param>
        /// <param name="equipmentSlots">The equipment slots value.</param>
        public InventoryItemDefinition(
            string name,
            string resRef,
            int baseItemIndex,
            string baseItemName,
            int categoryIndex,
            string categoryName,
            InventorySlot equipmentSlots)
            : this()
        {
            this.Name = name ?? string.Empty;
            this.ResRef = resRef ?? string.Empty;
            this.BaseItemIndex = baseItemIndex;
            this.BaseItemName = baseItemName ?? string.Empty;
            this.CategoryIndex = categoryIndex;
            this.CategoryName = categoryName ?? string.Empty;
            this.EquipmentSlots = equipmentSlots;
        }

        #endregion

        #region Public Properties

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef
        {
            get;
            set;
        }

        /// <summary>Gets or sets the base item index.</summary>
        public int BaseItemIndex
        {
            get;
            set;
        }

        /// <summary>Gets or sets the base item name.</summary>
        public string BaseItemName
        {
            get;
            set;
        }

        /// <summary>Gets or sets the category index.</summary>
        public int CategoryIndex
        {
            get;
            set;
        }

        /// <summary>Gets or sets the category name.</summary>
        public string CategoryName
        {
            get;
            set;
        }

        /// <summary>Gets or sets the equipment slots.</summary>
        public InventorySlot EquipmentSlots
        {
            get;
            set;
        }

        /// <summary>Gets whether the equippable condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEquippable
        {
            get
            {
                return this.EquipmentSlots !=
                    InventorySlot.None;
            }
        }

        #endregion

        #region Equipment Compatibility

        /// <summary>Evaluates the CanEquip predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool CanEquip(InventorySlot slot)
        {
            // Preserve the original editor's exact slot-mask
            // acceptance rules.

            int mask = (int)this.EquipmentSlots;

            switch (slot)
            {
                case InventorySlot.Head:
                    return mask == 0x00001;

                case InventorySlot.Armor:
                    return mask == 0x00002;

                case InventorySlot.Hands:
                    return mask == 0x00008;

                case InventorySlot.RightArm:
                    return mask == 0x00080 ||
                           mask == 0x00180;

                case InventorySlot.LeftArm:
                    return mask == 0x00100 ||
                           mask == 0x00180;

                case InventorySlot.RightWeapon:
                    return mask == 0x00010 ||
                           mask == 0x00030 ||
                           mask == 0x1C030;

                case InventorySlot.LeftWeapon:
                    return mask == 0x00020 ||
                           mask == 0x00030 ||
                           mask == 0x1C030;

                case InventorySlot.Implant:
                    return mask == 0x00200;

                case InventorySlot.Belt:
                    return mask == 0x00400 ||
                           mask == 0x20000;

                case InventorySlot.CreatureItem1:
                case InventorySlot.CreatureItem2:
                case InventorySlot.CreatureItem3:
                    return mask == 0x1C030;

                case InventorySlot.CreatureHide:
                    return mask == 0x20000;

                default:
                    return false;
            }
        }

        #endregion

        #region Copying

        /// <summary>Copies the current object.</summary>
        /// <returns>The resulting <c>InventoryItemDefinition</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public InventoryItemDefinition Copy()
        {
            return new InventoryItemDefinition(
                this.Name,
                this.ResRef,
                this.BaseItemIndex,
                this.BaseItemName,
                this.CategoryIndex,
                this.CategoryName,
                this.EquipmentSlots);
        }

        #endregion

        #region Overrides

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.Name + &quot; (&quot; + this.ResRef + &quot;)&quot;</c>.</returns>
        public override string ToString()
        {
            return this.Name +
                " (" + this.ResRef + ")";
        }

        #endregion
    }
}