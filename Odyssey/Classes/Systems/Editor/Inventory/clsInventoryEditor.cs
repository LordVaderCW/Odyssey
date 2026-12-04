using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.ItemSystem.Inventory;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    public sealed class clsInventoryEditor : IDisposable
    {
        #region Private Fields

        private readonly DataTable m_PackItems;

        private readonly Dictionary<InventorySlot, InventoryItem>
            m_EquippedItems;

        private readonly int m_KotorVersionIndex;

        private clsInventoryCatalogue m_Catalogue;

        private bool m_PlaceableMode;

        private bool m_Disposed;

        private string m_EditorName;

        private static readonly InventorySlot[] m_EquipmentSlots =
            new InventorySlot[]
            {
                InventorySlot.Head,
                InventorySlot.Armor,
                InventorySlot.Hands,
                InventorySlot.RightWeapon,
                InventorySlot.LeftWeapon,
                InventorySlot.RightArm,
                InventorySlot.LeftArm,
                InventorySlot.Implant,
                InventorySlot.Belt,
                InventorySlot.CreatureItem1,
                InventorySlot.CreatureItem2,
                InventorySlot.CreatureItem3,
                InventorySlot.CreatureHide
            };

        #endregion

        #region Events

        public event EventHandler InventoryChanged;

        public event EventHandler EquipmentChanged;

        public event EventHandler CatalogueChanged;

        #endregion

        #region Constructors

        public clsInventoryEditor()
            : this(0)
        {
        }

        public clsInventoryEditor(
            int kotorVersionIndex)
        {
            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            this.m_KotorVersionIndex =
                kotorVersionIndex;

            this.m_Catalogue =
                new clsInventoryCatalogue(
                    kotorVersionIndex);

            this.m_PackItems =
                new DataTable("PackInventory");

            this.m_EquippedItems =
                new Dictionary<InventorySlot, InventoryItem>();

            this.m_EditorName = string.Empty;

            this.BuildDataTable();
        }

        public clsInventoryEditor(
            int kotorVersionIndex,
            clsInventoryCatalogue catalogue)
            : this(kotorVersionIndex)
        {
            this.SetCatalogue(catalogue);
        }

        #endregion

        #region Public Properties

        public int KotorVersionIndex
        {
            get
            {
                return this.m_KotorVersionIndex;
            }
        }

        public clsInventoryCatalogue Catalogue
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_Catalogue;
            }
        }

        public DataTable PackInventory
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_PackItems;
            }
        }

        public DataView PackInventoryView
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_PackItems.DefaultView;
            }
        }

        public int PackItemCount
        {
            get
            {
                this.ThrowIfDisposed();

                int count = 0;

                foreach (DataRow row in this.m_PackItems.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int EquippedItemCount
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_EquippedItems.Count;
            }
        }

        public long TotalPackQuantity
        {
            get
            {
                this.ThrowIfDisposed();

                long total = 0;

                foreach (DataRow row in this.m_PackItems.Rows)
                {
                    if (row.RowState == DataRowState.Deleted)
                    {
                        continue;
                    }

                    total = checked(
                        total + Convert.ToInt32(row["Qty"]));
                }

                return total;
            }
        }

        public bool HasPackItems
        {
            get
            {
                return this.PackItemCount > 0;
            }
        }

        public bool HasEquippedItems
        {
            get
            {
                return this.EquippedItemCount > 0;
            }
        }

        public bool IsPlaceableMode
        {
            get
            {
                return this.m_PlaceableMode;
            }
        }

        public bool IsDisposed
        {
            get
            {
                return this.m_Disposed;
            }
        }

        public string EditorName
        {
            get
            {
                return this.m_EditorName;
            }
        }

        public string EditorTitle
        {
            get
            {
                string title =
                    this.m_PlaceableMode
                    ? "Object Inventory"
                    : "Inventory Editor";

                title += this.m_KotorVersionIndex == 0
                    ? " - Kotor I"
                    : " - Kotor II";

                if (!String.IsNullOrEmpty(
                    this.m_EditorName))
                {
                    title += " - " +
                        this.m_EditorName;
                }

                return title;
            }
        }

        #endregion

        #region Data Table Construction

        public void BuildDataTable()
        {
            this.ThrowIfDisposed();

            if (this.m_PackItems.Columns.Count > 0)
            {
                return;
            }

            DataColumn column =
                new DataColumn(
                    "Name",
                    typeof(string));

            column.DefaultValue = string.Empty;
            column.AllowDBNull = false;

            this.m_PackItems.Columns.Add(column);

            column =
                new DataColumn(
                    "ResRef",
                    typeof(string));

            column.DefaultValue = string.Empty;
            column.AllowDBNull = false;
            column.MaxLength = 16;

            this.m_PackItems.Columns.Add(column);

            column =
                new DataColumn(
                    "Qty",
                    typeof(int));

            column.DefaultValue = 1;
            column.AllowDBNull = false;

            this.m_PackItems.Columns.Add(column);

            column =
                new DataColumn(
                    "Dropable",
                    typeof(bool));

            column.DefaultValue = true;
            column.AllowDBNull = false;

            this.m_PackItems.Columns.Add(column);

            this.m_PackItems.DefaultView.AllowDelete = true;
            this.m_PackItems.DefaultView.AllowNew = false;
            this.m_PackItems.DefaultView.AllowEdit = true;
        }

        public DataTable CopyPackInventory()
        {
            this.ThrowIfDisposed();

            return this.m_PackItems.Copy();
        }

        #endregion

        #region Editor Configuration

        public void SetCatalogue(
            clsInventoryCatalogue catalogue)
        {
            this.ThrowIfDisposed();

            if (catalogue == null)
            {
                throw new ArgumentNullException(
                    "catalogue");
            }

            if (catalogue.KotorVersionIndex !=
                this.m_KotorVersionIndex)
            {
                throw new ArgumentException(
                    "The catalogue belongs to a different game.",
                    "catalogue");
            }

            this.m_Catalogue = catalogue;

            this.RefreshPackItemNames();

            this.OnCatalogueChanged();
        }

        public void SetFormName(
            string name)
        {
            this.ThrowIfDisposed();

            this.m_EditorName =
                name ?? string.Empty;
        }

        public void ConfigureForPlaceableEditorUse()
        {
            this.ThrowIfDisposed();

            if (this.m_EquippedItems.Count > 0)
            {
                throw new InvalidOperationException(
                    "Remove equipped items before enabling placeable mode.");
            }

            this.m_PlaceableMode = true;
        }

        public void ConfigureForCreatureEditorUse()
        {
            this.ThrowIfDisposed();

            this.m_PlaceableMode = false;
        }

        #endregion

        #region Pack Item Lookup

        public string FindNameForResRef(
            string resRef)
        {
            this.ThrowIfDisposed();

            return this.m_Catalogue.FindNameForResRef(
                resRef);
        }

        public DataRow FindPackItem(
            string resRef)
        {
            this.ThrowIfDisposed();

            string normalized =
                clsInventoryCatalogue.NormalizeResRef(
                    resRef);

            foreach (DataRow row in this.m_PackItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (String.Equals(
                    Convert.ToString(row["ResRef"]),
                    normalized,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }

            return null;
        }

        public bool ContainsPackItem(
            string resRef)
        {
            return this.FindPackItem(resRef) != null;
        }

        public int GetPackItemQuantity(
            string resRef)
        {
            DataRow row =
                this.FindPackItem(resRef);

            return row == null
                ? 0
                : Convert.ToInt32(row["Qty"]);
        }

        private DataRow GetRequiredPackItem(
            string resRef)
        {
            DataRow row =
                this.FindPackItem(resRef);

            if (row == null)
            {
                throw new KeyNotFoundException(
                    "Pack item not found: " + resRef);
            }

            return row;
        }

        #endregion

        #region Pack Item Addition

        public void AddPackItem(
            string resRef,
            bool dropable)
        {
            this.AddPackItem(
                resRef,
                1,
                dropable);
        }

        public void AddPackItem(
            string resRef,
            int quantity,
            bool dropable)
        {
            this.InsertToGridOrIncrement(
                this.FindNameForResRef(resRef),
                resRef,
                quantity,
                dropable);
        }

        public void AddPackItem(
            string name,
            string resRef,
            int quantity,
            bool dropable)
        {
            this.InsertToGridOrIncrement(
                name,
                resRef,
                quantity,
                dropable);
        }

        public void InsertToGridOrIncrement(
            string name,
            string resRef,
            int quantity = 1,
            bool dropable = true)
        {
            this.ThrowIfDisposed();

            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            string normalized =
                clsInventoryCatalogue.NormalizeResRef(
                    resRef);

            DataRow existing =
                this.FindPackItem(normalized);

            if (existing != null)
            {
                existing["Qty"] = checked(
                    Convert.ToInt32(existing["Qty"]) +
                    quantity);

                // Preserve the original behaviour:
                // a droppable addition makes the stack droppable.

                if (dropable)
                {
                    existing["Dropable"] = true;
                }

                this.OnInventoryChanged();

                return;
            }

            DataRow row =
                this.m_PackItems.NewRow();

            row["Name"] = name ?? string.Empty;
            row["ResRef"] = normalized;
            row["Qty"] = quantity;
            row["Dropable"] = dropable;

            this.m_PackItems.Rows.Add(row);

            this.OnInventoryChanged();
        }

        #endregion

        #region Pack Item Modification

        public void SetPackItemQuantity(
            string resRef,
            int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            DataRow row =
                this.GetRequiredPackItem(resRef);

            row["Qty"] = quantity;

            this.OnInventoryChanged();
        }

        public void SetPackItemDropable(
            string resRef,
            bool dropable)
        {
            DataRow row =
                this.GetRequiredPackItem(resRef);

            row["Dropable"] = dropable;

            this.OnInventoryChanged();
        }

        public bool GetPackItemDropable(
            string resRef)
        {
            return Convert.ToBoolean(
                this.GetRequiredPackItem(
                    resRef)["Dropable"]);
        }

        public void SetPackItemResRef(
            string oldResRef,
            string newResRef)
        {
            DataRow row =
                this.GetRequiredPackItem(oldResRef);

            string normalized =
                clsInventoryCatalogue.NormalizeResRef(
                    newResRef);

            DataRow existing =
                this.FindPackItem(normalized);

            if (existing != null &&
                !Object.ReferenceEquals(existing, row))
            {
                throw new InvalidOperationException(
                    "The replacement ResRef already exists.");
            }

            row["ResRef"] = normalized;

            row["Name"] =
                this.FindNameForResRef(normalized);

            this.OnInventoryChanged();
        }

        public void RefreshPackItemNames()
        {
            this.ThrowIfDisposed();

            foreach (DataRow row in this.m_PackItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                string name =
                    this.FindNameForResRef(
                        Convert.ToString(row["ResRef"]));

                if (!String.IsNullOrEmpty(name))
                {
                    row["Name"] = name;
                }
            }

            this.OnInventoryChanged();
        }

        #endregion

        #region Pack Item Removal

        public bool RemovePackItem(
            string resRef)
        {
            DataRow row =
                this.FindPackItem(resRef);

            if (row == null)
            {
                return false;
            }

            this.m_PackItems.Rows.Remove(row);

            this.OnInventoryChanged();

            return true;
        }

        public bool RemovePackItem(
            string resRef,
            int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            DataRow row =
                this.FindPackItem(resRef);

            if (row == null)
            {
                return false;
            }

            int currentQuantity =
                Convert.ToInt32(row["Qty"]);

            if (quantity > currentQuantity)
            {
                return false;
            }

            if (quantity == currentQuantity)
            {
                this.m_PackItems.Rows.Remove(row);
            }
            else
            {
                row["Qty"] =
                    currentQuantity - quantity;
            }

            this.OnInventoryChanged();

            return true;
        }

        public void ClearPackItems()
        {
            this.ThrowIfDisposed();

            this.m_PackItems.Rows.Clear();

            this.OnInventoryChanged();
        }

        #endregion

        #region Equipment Slot Management

        public static InventorySlot[] GetEquipmentSlots()
        {
            return (InventorySlot[])
                m_EquipmentSlots.Clone();
        }

        public static bool IsValidEquipmentSlot(
            InventorySlot slot)
        {
            foreach (InventorySlot validSlot
                in m_EquipmentSlots)
            {
                if (validSlot == slot)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ValidateEquipmentSlot(
            InventorySlot slot)
        {
            if (!IsValidEquipmentSlot(slot))
            {
                throw new ArgumentOutOfRangeException(
                    "slot");
            }
        }

        private void ValidateEquipmentMode()
        {
            this.ThrowIfDisposed();

            if (this.m_PlaceableMode)
            {
                throw new InvalidOperationException(
                    "Placeable inventories do not support equipped items.");
            }
        }

        public bool CanEquipItem(
            string resRef,
            InventorySlot slot)
        {
            this.ThrowIfDisposed();

            if (this.m_PlaceableMode ||
                !IsValidEquipmentSlot(slot))
            {
                return false;
            }

            return this.m_Catalogue.CanEquip(
                resRef,
                slot);
        }

        public bool IsEquipmentSlotEmpty(
            InventorySlot slot)
        {
            this.ThrowIfDisposed();

            ValidateEquipmentSlot(slot);

            return !this.m_EquippedItems.ContainsKey(
                slot);
        }

        #endregion

        #region Equipment Addition

        public void AddEquippedItem(
            string resRef,
            int slot,
            bool dropable)
        {
            this.AddEquippedItem(
                resRef,
                (InventorySlot)slot,
                dropable);
        }

        public void AddEquippedItem(
            string resRef,
            InventorySlot slot,
            bool dropable)
        {
            // Preserve the original resource-loading behaviour.
            // Existing equipment can be loaded without checking
            // the current catalogue.

            this.SetEquippedItem(
                resRef,
                slot,
                dropable,
                false);
        }

        public void EquipItem(
            string resRef,
            InventorySlot slot,
            bool dropable)
        {
            // Interactive equipment assignment validates the
            // item's equipment compatibility.

            this.SetEquippedItem(
                resRef,
                slot,
                dropable,
                true);
        }

        public void SetEquippedItem(
            string resRef,
            InventorySlot slot,
            bool dropable,
            bool validateCompatibility)
        {
            this.ValidateEquipmentMode();

            ValidateEquipmentSlot(slot);

            string normalized =
                clsInventoryCatalogue.NormalizeResRef(
                    resRef);

            if (validateCompatibility &&
                !this.CanEquipItem(normalized, slot))
            {
                throw new InvalidOperationException(
                    "The item cannot be equipped in slot " +
                    slot.ToString() + ".");
            }

            InventoryItem item =
                new InventoryItem(
                    this.FindNameForResRef(normalized),
                    normalized,
                    ((int)slot).ToString(
                        CultureInfo.InvariantCulture),
                    1,
                    dropable);

            this.m_EquippedItems[slot] = item;

            this.OnEquipmentChanged();
        }

        public void SetCustomEquippedItem(
            string resRef,
            InventorySlot slot,
            bool dropable)
        {
            this.SetEquippedItem(
                resRef,
                slot,
                dropable,
                false);
        }

        #endregion

        #region Equipment Retrieval

        public InventoryItem GetEquippedItem(
            InventorySlot slot)
        {
            this.ThrowIfDisposed();

            ValidateEquipmentSlot(slot);

            InventoryItem item;

            if (this.m_EquippedItems.TryGetValue(
                slot,
                out item))
            {
                return CopyInventoryItem(item);
            }

            return null;
        }

        public string GetEquippedItemResRef(
            InventorySlot slot)
        {
            InventoryItem item =
                this.GetEquippedItem(slot);

            return item == null
                ? string.Empty
                : item._ResRef;
        }

        private InventoryItem GetRequiredEquippedItem(
            InventorySlot slot)
        {
            this.ThrowIfDisposed();

            ValidateEquipmentSlot(slot);

            InventoryItem item;

            if (!this.m_EquippedItems.TryGetValue(
                slot,
                out item))
            {
                throw new InvalidOperationException(
                    "The equipment slot is empty.");
            }

            return item;
        }

        #endregion

        #region Equipment Modification

        public void SetEquippedItemDropable(
            InventorySlot slot,
            bool dropable)
        {
            InventoryItem item =
                this.GetRequiredEquippedItem(slot);

            this.m_EquippedItems[slot] =
                new InventoryItem(
                    item._Name,
                    item._ResRef,
                    ((int)slot).ToString(
                        CultureInfo.InvariantCulture),
                    1,
                    dropable);

            this.OnEquipmentChanged();
        }

        public bool GetEquippedItemDropable(
            InventorySlot slot)
        {
            return this.GetRequiredEquippedItem(
                slot)._Dropable;
        }

        public void ToggleEquippedItemDropable(
            InventorySlot slot)
        {
            this.SetEquippedItemDropable(
                slot,
                !this.GetEquippedItemDropable(slot));
        }

        #endregion

        #region Equipment Removal

        public bool RemoveEquippedItem(
            InventorySlot slot)
        {
            this.ThrowIfDisposed();

            ValidateEquipmentSlot(slot);

            bool removed =
                this.m_EquippedItems.Remove(slot);

            if (removed)
            {
                this.OnEquipmentChanged();
            }

            return removed;
        }

        public void ClearEquippedItems()
        {
            this.ThrowIfDisposed();

            this.m_EquippedItems.Clear();

            this.OnEquipmentChanged();
        }

        #endregion

        #region Inventory Transfers

        public void EquipFromPack(
            string resRef,
            InventorySlot slot)
        {
            this.ValidateEquipmentMode();

            ValidateEquipmentSlot(slot);

            DataRow row =
                this.GetRequiredPackItem(resRef);

            if (!this.IsEquipmentSlotEmpty(slot))
            {
                throw new InvalidOperationException(
                    "The destination equipment slot is occupied.");
            }

            if (!this.CanEquipItem(resRef, slot))
            {
                throw new InvalidOperationException(
                    "The item is incompatible with the equipment slot.");
            }

            int quantity =
                Convert.ToInt32(row["Qty"]);

            if (quantity < 1)
            {
                throw new InvalidOperationException(
                    "The pack item quantity is invalid.");
            }

            bool dropable =
                Convert.ToBoolean(row["Dropable"]);

            InventoryItem item =
                new InventoryItem(
                    Convert.ToString(row["Name"]),
                    clsInventoryCatalogue.NormalizeResRef(resRef),
                    ((int)slot).ToString(
                        CultureInfo.InvariantCulture),
                    1,
                    dropable);

            if (quantity == 1)
            {
                this.m_PackItems.Rows.Remove(row);
            }
            else
            {
                row["Qty"] = quantity - 1;
            }

            this.m_EquippedItems.Add(
                slot,
                item);

            this.OnInventoryChanged();
            this.OnEquipmentChanged();
        }

        public void UnequipToPack(
            InventorySlot slot)
        {
            this.ValidateEquipmentMode();

            InventoryItem item =
                this.GetRequiredEquippedItem(slot);

            DataRow row =
                this.FindPackItem(item._ResRef);

            if (row == null)
            {
                row = this.m_PackItems.NewRow();

                row["Name"] = item._Name;
                row["ResRef"] = item._ResRef;
                row["Qty"] = 1;
                row["Dropable"] = item._Dropable;

                this.m_PackItems.Rows.Add(row);
            }
            else
            {
                row["Qty"] = checked(
                    Convert.ToInt32(row["Qty"]) + 1);

                if (item._Dropable)
                {
                    row["Dropable"] = true;
                }
            }

            this.m_EquippedItems.Remove(slot);

            this.OnInventoryChanged();
            this.OnEquipmentChanged();
        }

        public void MoveEquippedItem(
            InventorySlot source,
            InventorySlot destination)
        {
            this.ValidateEquipmentMode();

            ValidateEquipmentSlot(source);
            ValidateEquipmentSlot(destination);

            if (source == destination)
            {
                return;
            }

            InventoryItem item =
                this.GetRequiredEquippedItem(source);

            if (!this.IsEquipmentSlotEmpty(destination))
            {
                throw new InvalidOperationException(
                    "The destination equipment slot is occupied.");
            }

            if (!this.CanEquipItem(
                item._ResRef,
                destination))
            {
                throw new InvalidOperationException(
                    "The item cannot be equipped in the destination slot.");
            }

            InventoryItem replacement =
                new InventoryItem(
                    item._Name,
                    item._ResRef,
                    ((int)destination).ToString(
                        CultureInfo.InvariantCulture),
                    1,
                    item._Dropable);

            this.m_EquippedItems.Add(
                destination,
                replacement);

            this.m_EquippedItems.Remove(source);

            this.OnEquipmentChanged();
        }

        #endregion

        #region Inventory Export

        public ArrayList GetPackItemsList()
        {
            this.ThrowIfDisposed();

            this.ValidatePackInventory();

            ArrayList result =
                new ArrayList();

            foreach (DataRow row in this.m_PackItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                result.Add(
                    new InventoryItem(
                        string.Empty,
                        Convert.ToString(row["ResRef"]),
                        string.Empty,
                        Convert.ToInt32(row["Qty"]),
                        Convert.ToBoolean(row["Dropable"])));
            }

            return result;
        }

        public ArrayList GetEquippedItemsList()
        {
            return this.GetEquippedItemsList(true);
        }

        public ArrayList GetEquippedItemsList(
            bool includeEmptySlots)
        {
            this.ThrowIfDisposed();

            ArrayList result =
                new ArrayList();

            foreach (InventorySlot slot
                in m_EquipmentSlots)
            {
                InventoryItem item;

                string slotValue =
                    ((int)slot).ToString(
                        CultureInfo.InvariantCulture);

                if (this.m_EquippedItems.TryGetValue(
                    slot,
                    out item))
                {
                    result.Add(
                        new InventoryItem(
                            string.Empty,
                            item._ResRef,
                            slotValue,
                            1,
                            item._Dropable));
                }
                else if (includeEmptySlots)
                {
                    result.Add(
                        new InventoryItem(
                            string.Empty,
                            string.Empty,
                            slotValue,
                            1,
                            false));
                }
            }

            return result;
        }

        private static InventoryItem CopyInventoryItem(
            InventoryItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            return item.Clone();
        }

        #endregion

        #region Inventory Validation

        public string[] GetPackInventoryValidationErrors()
        {
            this.ThrowIfDisposed();

            List<string> errors =
                new List<string>();

            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            int index = 0;

            foreach (DataRow row in this.m_PackItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                string resRef =
                    Convert.ToString(row["ResRef"]);

                int quantity =
                    Convert.ToInt32(row["Qty"]);

                if (!clsInventoryCatalogue.IsValidResRef(
                    resRef))
                {
                    errors.Add(
                        "Row " + index +
                        ": Invalid resource reference.");
                }
                else if (!references.Add(resRef))
                {
                    errors.Add(
                        "Row " + index +
                        ": Duplicate resource reference.");
                }

                if (quantity < 1)
                {
                    errors.Add(
                        "Row " + index +
                        ": Quantity must be at least one.");
                }

                index++;
            }

            return errors.ToArray();
        }

        public bool IsPackInventoryValid()
        {
            return this.GetPackInventoryValidationErrors()
                .Length == 0;
        }

        public void ValidatePackInventory()
        {
            string[] errors =
                this.GetPackInventoryValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        #endregion

        #region Inventory Filtering

        public void SetPackInventoryFilter(
            string filter)
        {
            this.ThrowIfDisposed();

            this.m_PackItems.DefaultView.RowFilter =
                filter ?? string.Empty;
        }

        public void ClearPackInventoryFilter()
        {
            this.SetPackInventoryFilter(
                string.Empty);
        }

        public void SortPackInventory(
            string sortExpression)
        {
            this.ThrowIfDisposed();

            this.m_PackItems.DefaultView.Sort =
                sortExpression ?? string.Empty;
        }

        #endregion

        #region Reset

        public void ClearInventory()
        {
            this.ThrowIfDisposed();

            this.m_PackItems.Rows.Clear();
            this.m_EquippedItems.Clear();

            this.OnInventoryChanged();
            this.OnEquipmentChanged();
        }

        #endregion

        #region Information

        public string GetInformation()
        {
            this.ThrowIfDisposed();

            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                this.EditorTitle);

            builder.AppendLine(
                "Game Version: " +
                this.m_KotorVersionIndex);

            builder.AppendLine(
                "Catalogue Items: " +
                this.m_Catalogue.Count);

            builder.AppendLine(
                "Pack Entries: " +
                this.PackItemCount);

            builder.AppendLine(
                "Total Pack Quantity: " +
                this.TotalPackQuantity);

            builder.AppendLine(
                "Equipped Items: " +
                this.EquippedItemCount);

            builder.AppendLine(
                "Placeable Mode: " +
                this.m_PlaceableMode);

            builder.AppendLine(
                "Valid Inventory: " +
                this.IsPackInventoryValid());

            return builder.ToString();
        }

        public override string ToString()
        {
            return this.EditorTitle;
        }

        #endregion

        #region Event Management

        private void OnInventoryChanged()
        {
            EventHandler handler =
                this.InventoryChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnEquipmentChanged()
        {
            EventHandler handler =
                this.EquipmentChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnCatalogueChanged()
        {
            EventHandler handler =
                this.CatalogueChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Disposal

        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "clsInventoryEditor");
            }
        }

        public void Dispose()
        {
            if (this.m_Disposed)
            {
                return;
            }

            this.m_Disposed = true;

            this.InventoryChanged = null;
            this.EquipmentChanged = null;
            this.CatalogueChanged = null;

            this.m_EquippedItems.Clear();

            this.m_PackItems.Dispose();
        }

        #endregion
    }
}