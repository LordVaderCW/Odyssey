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

        public string _Name;
        public string _ResRef;
        public string _EquipableSlots;
        public int _Quantity;
        public bool _Dropable;

        #endregion

        #region Constructors

        public InventoryItem()
            : this(
                string.Empty,
                string.Empty,
                string.Empty,
                1,
                true)
        {
        }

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

        public string Name
        {
            get { return this._Name; }
            set { this._Name = value ?? string.Empty; }
        }

        public string ResRef
        {
            get { return this._ResRef; }
            set { this._ResRef = value ?? string.Empty; }
        }

        public string EquipableSlots
        {
            get { return this._EquipableSlots; }
            set
            {
                this._EquipableSlots =
                    value ?? string.Empty;
            }
        }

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

        public bool IsEmpty
        {
            get { return this.Quantity == 0; }
        }

        public bool IsStack
        {
            get { return this.Quantity > 1; }
        }

        public bool HasResourceReference
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    this.ResRef);
            }
        }

        public string FileExtension
        {
            get { return ".uti"; }
        }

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

        public override string ToString()
        {
            return this.Text;
        }

        #endregion
    }
}