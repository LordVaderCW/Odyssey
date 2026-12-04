// Odyssey SDK: clsInventoryEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides inventory editor functionality in the Odyssey.Classes.Systems.Editor.Inventory namespace.</summary>
    public sealed class clsInventoryEditor : IDisposable
    {
        #region Private Fields

        /// <summary>Stores the pack items.</summary>
        private readonly DataTable m_PackItems;

        /// <summary>Stores the equipped items.</summary>
        private readonly Dictionary<InventorySlot, InventoryItem>
            m_EquippedItems;

        /// <summary>Stores the kotor version index.</summary>
        private readonly int m_KotorVersionIndex;

        /// <summary>Stores the catalogue.</summary>
        private clsInventoryCatalogue m_Catalogue;

        /// <summary>Stores the placeable mode.</summary>
        private bool m_PlaceableMode;

        /// <summary>Stores the disposed.</summary>
        private bool m_Disposed;

        /// <summary>Stores the editor name.</summary>
        private string m_EditorName;

        /// <summary>Stores the equipment slots.</summary>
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

        /// <summary>Notifies subscribers about the inventory changed.</summary>
        public event EventHandler InventoryChanged;

        /// <summary>Notifies subscribers about the equipment changed.</summary>
        public event EventHandler EquipmentChanged;

        /// <summary>Notifies subscribers about the catalogue changed.</summary>
        public event EventHandler CatalogueChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsInventoryEditor</c>.</summary>
        public clsInventoryEditor()
            : this(0)
        {
        }

        /// <summary>Initializes a new instance of <c>clsInventoryEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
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

        /// <summary>Initializes a new instance of <c>clsInventoryEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="catalogue">The catalogue value.</param>
        public clsInventoryEditor(
            int kotorVersionIndex,
            clsInventoryCatalogue catalogue)
            : this(kotorVersionIndex)
        {
            this.SetCatalogue(catalogue);
        }

        #endregion

        #region Public Properties

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get
            {
                return this.m_KotorVersionIndex;
            }
        }

        /// <summary>Gets the catalogue.</summary>
        public clsInventoryCatalogue Catalogue
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_Catalogue;
            }
        }

        /// <summary>Gets the pack inventory.</summary>
        public DataTable PackInventory
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_PackItems;
            }
        }

        /// <summary>Gets the pack inventory view.</summary>
        public DataView PackInventoryView
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_PackItems.DefaultView;
            }
        }

        /// <summary>Gets the pack item count.</summary>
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

        /// <summary>Gets the equipped item count.</summary>
        public int EquippedItemCount
        {
            get
            {
                this.ThrowIfDisposed();

                return this.m_EquippedItems.Count;
            }
        }

        /// <summary>Gets the total pack quantity.</summary>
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

        /// <summary>Gets whether this object has pack items.</summary>
        public bool HasPackItems
        {
            get
            {
                return this.PackItemCount > 0;
            }
        }

        /// <summary>Gets whether this object has equipped items.</summary>
        public bool HasEquippedItems
        {
            get
            {
                return this.EquippedItemCount > 0;
            }
        }

        /// <summary>Gets whether the placeable mode condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaceableMode
        {
            get
            {
                return this.m_PlaceableMode;
            }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get
            {
                return this.m_Disposed;
            }
        }

        /// <summary>Gets the editor name.</summary>
        public string EditorName
        {
            get
            {
                return this.m_EditorName;
            }
        }

        /// <summary>Gets the editor title.</summary>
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

        /// <summary>Builds data table.</summary>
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

        /// <summary>Copies pack inventory.</summary>
        /// <returns>The value of <c>this.m_PackItems.Copy()</c>.</returns>
        public DataTable CopyPackInventory()
        {
            this.ThrowIfDisposed();

            return this.m_PackItems.Copy();
        }

        #endregion

        #region Editor Configuration

        /// <summary>Sets catalogue.</summary>
        /// <param name="catalogue">The catalogue value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: catalogue.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The catalogue belongs to a different game..</exception>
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

        /// <summary>Sets form name.</summary>
        /// <param name="name">The name value.</param>
        public void SetFormName(
            string name)
        {
            this.ThrowIfDisposed();

            this.m_EditorName =
                name ?? string.Empty;
        }

        /// <summary>Configures for placeable editor use.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: Remove equipped items before enabling placeable mode..</exception>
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

        /// <summary>Configures for creature editor use.</summary>
        public void ConfigureForCreatureEditorUse()
        {
            this.ThrowIfDisposed();

            this.m_PlaceableMode = false;
        }

        #endregion

        #region Pack Item Lookup

        /// <summary>Finds name for res ref.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>this.m_Catalogue.FindNameForResRef( resRef)</c>.</returns>
        public string FindNameForResRef(
            string resRef)
        {
            this.ThrowIfDisposed();

            return this.m_Catalogue.FindNameForResRef(
                resRef);
        }

        /// <summary>Finds pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>DataRow</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the ContainsPackItem predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>this.FindPackItem(resRef) != null</c>.</returns>
        public bool ContainsPackItem(
            string resRef)
        {
            return this.FindPackItem(resRef) != null;
        }

        /// <summary>Gets pack item quantity.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>row == null ? 0 : Convert.ToInt32(row[&quot;Qty&quot;])</c>.</returns>
        public int GetPackItemQuantity(
            string resRef)
        {
            DataRow row =
                this.FindPackItem(resRef);

            return row == null
                ? 0
                : Convert.ToInt32(row["Qty"]);
        }

        /// <summary>Gets required pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>row</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Adds pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="dropable">The dropable value.</param>
        public void AddPackItem(
            string resRef,
            bool dropable)
        {
            this.AddPackItem(
                resRef,
                1,
                dropable);
        }

        /// <summary>Adds pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Adds pack item.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Inserts to grid or increment.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="quantity">The quantity value. The default is 1.</param>
        /// <param name="dropable">The dropable value. The default is true.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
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

        /// <summary>Sets pack item quantity.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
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

        /// <summary>Sets pack item dropable.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="dropable">The dropable value.</param>
        public void SetPackItemDropable(
            string resRef,
            bool dropable)
        {
            DataRow row =
                this.GetRequiredPackItem(resRef);

            row["Dropable"] = dropable;

            this.OnInventoryChanged();
        }

        /// <summary>Gets pack item dropable.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>Convert.ToBoolean( this.GetRequiredPackItem( resRef)[&quot;Dropable&quot;])</c>.</returns>
        public bool GetPackItemDropable(
            string resRef)
        {
            return Convert.ToBoolean(
                this.GetRequiredPackItem(
                    resRef)["Dropable"]);
        }

        /// <summary>Sets pack item res ref.</summary>
        /// <param name="oldResRef">The old res ref value.</param>
        /// <param name="newResRef">The new res ref value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The replacement ResRef already exists..</exception>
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

        /// <summary>Refreshes pack item names.</summary>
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

        /// <summary>Removes pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Removes pack item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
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

        /// <summary>Clears pack items.</summary>
        public void ClearPackItems()
        {
            this.ThrowIfDisposed();

            this.m_PackItems.Rows.Clear();

            this.OnInventoryChanged();
        }

        #endregion

        #region Equipment Slot Management

        /// <summary>Gets equipment slots.</summary>
        /// <returns>The value of <c>(InventorySlot[]) m_EquipmentSlots.Clone()</c>.</returns>
        public static InventorySlot[] GetEquipmentSlots()
        {
            return (InventorySlot[])
                m_EquipmentSlots.Clone();
        }

        /// <summary>Evaluates the IsValidEquipmentSlot predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates equipment slot.</summary>
        /// <param name="slot">The slot value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: slot.</exception>
        private static void ValidateEquipmentSlot(
            InventorySlot slot)
        {
            if (!IsValidEquipmentSlot(slot))
            {
                throw new ArgumentOutOfRangeException(
                    "slot");
            }
        }

        /// <summary>Validates equipment mode.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: Placeable inventories do not support equipped items..</exception>
        private void ValidateEquipmentMode()
        {
            this.ThrowIfDisposed();

            if (this.m_PlaceableMode)
            {
                throw new InvalidOperationException(
                    "Placeable inventories do not support equipped items.");
            }
        }

        /// <summary>Evaluates the CanEquipItem predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the IsEquipmentSlotEmpty predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>!this.m_EquippedItems.ContainsKey( slot)</c>.</returns>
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

        /// <summary>Adds equipped item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Adds equipped item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Performs the equip item operation.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Sets equipped item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
        /// <param name="validateCompatibility">The validate compatibility value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets custom equipped item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Gets equipped item.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The resulting <c>InventoryItem</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets equipped item res ref.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>item == null ? string.Empty : item._ResRef</c>.</returns>
        public string GetEquippedItemResRef(
            InventorySlot slot)
        {
            InventoryItem item =
                this.GetEquippedItem(slot);

            return item == null
                ? string.Empty
                : item._ResRef;
        }

        /// <summary>Gets required equipped item.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>item</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The equipment slot is empty..</exception>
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

        /// <summary>Sets equipped item dropable.</summary>
        /// <param name="slot">The slot value.</param>
        /// <param name="dropable">The dropable value.</param>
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

        /// <summary>Gets equipped item dropable.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>this.GetRequiredEquippedItem( slot)._Dropable</c>.</returns>
        public bool GetEquippedItemDropable(
            InventorySlot slot)
        {
            return this.GetRequiredEquippedItem(
                slot)._Dropable;
        }

        /// <summary>Performs the toggle equipped item dropable operation.</summary>
        /// <param name="slot">The slot value.</param>
        public void ToggleEquippedItemDropable(
            InventorySlot slot)
        {
            this.SetEquippedItemDropable(
                slot,
                !this.GetEquippedItemDropable(slot));
        }

        #endregion

        #region Equipment Removal

        /// <summary>Removes equipped item.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>removed</c>.</returns>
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

        /// <summary>Clears equipped items.</summary>
        public void ClearEquippedItems()
        {
            this.ThrowIfDisposed();

            this.m_EquippedItems.Clear();

            this.OnEquipmentChanged();
        }

        #endregion

        #region Inventory Transfers

        /// <summary>Performs the equip from pack operation.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The destination equipment slot is occupied.; The item is incompatible with the equipment slot.; The pack item quantity is invalid..</exception>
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

        /// <summary>Performs the unequip to pack operation.</summary>
        /// <param name="slot">The slot value.</param>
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

        /// <summary>Moves equipped item.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="destination">The destination value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: The destination equipment slot is occupied.; The item cannot be equipped in the destination slot..</exception>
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

        /// <summary>Gets pack items list.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets equipped items list.</summary>
        /// <returns>The value of <c>this.GetEquippedItemsList(true)</c>.</returns>
        public ArrayList GetEquippedItemsList()
        {
            return this.GetEquippedItemsList(true);
        }

        /// <summary>Gets equipped items list.</summary>
        /// <param name="includeEmptySlots">The include empty slots value.</param>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Copies inventory item.</summary>
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>item.Clone()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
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

        /// <summary>Gets pack inventory validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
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

        /// <summary>Evaluates the IsPackInventoryValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>this.GetPackInventoryValidationErrors() .Length == 0</c>.</returns>
        public bool IsPackInventoryValid()
        {
            return this.GetPackInventoryValidationErrors()
                .Length == 0;
        }

        /// <summary>Validates pack inventory.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets pack inventory filter.</summary>
        /// <param name="filter">The filter value.</param>
        public void SetPackInventoryFilter(
            string filter)
        {
            this.ThrowIfDisposed();

            this.m_PackItems.DefaultView.RowFilter =
                filter ?? string.Empty;
        }

        /// <summary>Clears pack inventory filter.</summary>
        public void ClearPackInventoryFilter()
        {
            this.SetPackInventoryFilter(
                string.Empty);
        }

        /// <summary>Sorts pack inventory.</summary>
        /// <param name="sortExpression">The sort expression value.</param>
        public void SortPackInventory(
            string sortExpression)
        {
            this.ThrowIfDisposed();

            this.m_PackItems.DefaultView.Sort =
                sortExpression ?? string.Empty;
        }

        #endregion

        #region Reset

        /// <summary>Clears inventory.</summary>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.EditorTitle</c>.</returns>
        public override string ToString()
        {
            return this.EditorTitle;
        }

        #endregion

        #region Event Management

        /// <summary>Performs the on inventory changed operation.</summary>
        private void OnInventoryChanged()
        {
            EventHandler handler =
                this.InventoryChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on equipment changed operation.</summary>
        private void OnEquipmentChanged()
        {
            EventHandler handler =
                this.EquipmentChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on catalogue changed operation.</summary>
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

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsInventoryEditor.</exception>
        private void ThrowIfDisposed()
        {
            if (this.m_Disposed)
            {
                throw new ObjectDisposedException(
                    "clsInventoryEditor");
            }
        }

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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