using System;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    public sealed class InventoryItemDefinition
    {
        #region Constructors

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

        public string Name
        {
            get;
            set;
        }

        public string ResRef
        {
            get;
            set;
        }

        public int BaseItemIndex
        {
            get;
            set;
        }

        public string BaseItemName
        {
            get;
            set;
        }

        public int CategoryIndex
        {
            get;
            set;
        }

        public string CategoryName
        {
            get;
            set;
        }

        public InventorySlot EquipmentSlots
        {
            get;
            set;
        }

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

        public override string ToString()
        {
            return this.Name +
                " (" + this.ResRef + ")";
        }

        #endregion
    }
}