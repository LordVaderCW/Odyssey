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

        public string _itemtype;

        public string _label;

        public string _name;

        public string _slots;

        public int _index;

        #endregion

        #region Constructors

        public TreeBaseItem()
            : this(
                -1,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty)
        {
        }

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

        public int Index
        {
            get { return this._index; }
            set { this._index = value; }
        }

        public string ItemType
        {
            get { return this._itemtype; }

            set
            {
                this._itemtype =
                    value ?? string.Empty;
            }
        }

        public string Label
        {
            get { return this._label; }

            set
            {
                this._label =
                    value ?? string.Empty;
            }
        }

        public string Name
        {
            get { return this._name; }

            set
            {
                this._name =
                    value ?? string.Empty;
            }
        }

        public string EquipableSlots
        {
            get { return this._slots; }

            set
            {
                this._slots =
                    value ?? string.Empty;
            }
        }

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

        public override string ToString()
        {
            return this.Text;
        }

        #endregion
    }
}