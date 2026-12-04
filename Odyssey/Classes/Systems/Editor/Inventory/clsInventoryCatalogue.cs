// Odyssey SDK: clsInventoryCatalogue.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    /// <summary>Provides inventory catalogue functionality in the Odyssey.Classes.Systems.Editor.Inventory namespace.</summary>
    public sealed class clsInventoryCatalogue
    {
        #region Private Fields

        /// <summary>Stores the items.</summary>
        private readonly Dictionary<string, InventoryItemDefinition>
            m_Items;

        /// <summary>Stores the kotor version index.</summary>
        private readonly int m_KotorVersionIndex;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsInventoryCatalogue</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        public clsInventoryCatalogue(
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

            this.m_Items =
                new Dictionary<string, InventoryItemDefinition>(
                    StringComparer.OrdinalIgnoreCase);
        }

        #endregion

        #region Properties

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get
            {
                return this.m_KotorVersionIndex;
            }
        }

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get
            {
                return this.m_Items.Count;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return this.m_Items.Count == 0;
            }
        }

        #endregion

        #region Resource Reference Validation

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(
            string resRef)
        {
            if (String.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            if (resRef.Length > 16)
            {
                return false;
            }

            foreach (char character in resRef)
            {
                bool valid =
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_' ||
                    character == '-';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Normalizes res ref.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: resRef.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The resource reference is invalid..</exception>
        public static string NormalizeResRef(
            string resRef)
        {
            if (resRef == null)
            {
                throw new ArgumentNullException(
                    "resRef");
            }

            string value =
                resRef.Trim().ToLowerInvariant();

            if (!IsValidResRef(value))
            {
                throw new ArgumentException(
                    "The resource reference is invalid.",
                    "resRef");
            }

            return value;
        }

        #endregion

        #region Catalogue Management

        /// <summary>Adds item.</summary>
        /// <param name="item">The item value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
        public void AddItem(
            InventoryItemDefinition item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(
                    "item");
            }

            InventoryItemDefinition copy =
                item.Copy();

            copy.ResRef =
                NormalizeResRef(copy.ResRef);

            this.m_Items.Add(
                copy.ResRef,
                copy);
        }

        /// <summary>Adds or replace item.</summary>
        /// <param name="item">The item value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
        public void AddOrReplaceItem(
            InventoryItemDefinition item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(
                    "item");
            }

            InventoryItemDefinition copy =
                item.Copy();

            copy.ResRef =
                NormalizeResRef(copy.ResRef);

            this.m_Items[copy.ResRef] = copy;
        }

        /// <summary>Adds items.</summary>
        /// <param name="items">The items value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: items.</exception>
        public void AddItems(
            IEnumerable<InventoryItemDefinition> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(
                    "items");
            }

            foreach (InventoryItemDefinition item in items)
            {
                this.AddItem(item);
            }
        }

        /// <summary>Removes item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>this.m_Items.Remove( NormalizeResRef(resRef))</c>.</returns>
        public bool RemoveItem(
            string resRef)
        {
            return this.m_Items.Remove(
                NormalizeResRef(resRef));
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            this.m_Items.Clear();
        }

        #endregion

        #region Item Lookup

        /// <summary>Evaluates the ContainsItem predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ContainsItem(
            string resRef)
        {
            if (String.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            return this.m_Items.ContainsKey(
                resRef.Trim());
        }

        /// <summary>Finds item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>InventoryItemDefinition</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public InventoryItemDefinition FindItem(
            string resRef)
        {
            if (String.IsNullOrWhiteSpace(resRef))
            {
                return null;
            }

            InventoryItemDefinition item;

            if (this.m_Items.TryGetValue(
                resRef.Trim(),
                out item))
            {
                return item.Copy();
            }

            return null;
        }

        /// <summary>Gets item.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>item</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public InventoryItemDefinition GetItem(
            string resRef)
        {
            InventoryItemDefinition item =
                this.FindItem(resRef);

            if (item == null)
            {
                throw new KeyNotFoundException(
                    "Inventory resource not found: " +
                    resRef);
            }

            return item;
        }

        /// <summary>Finds name for res ref.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>item == null ? string.Empty : item.Name</c>.</returns>
        public string FindNameForResRef(
            string resRef)
        {
            InventoryItemDefinition item =
                this.FindItem(resRef);

            return item == null
                ? string.Empty
                : item.Name;
        }

        #endregion

        #region Catalogue Retrieval

        /// <summary>Gets items.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItemDefinition> GetItems()
        {
            List<InventoryItemDefinition> result =
                new List<InventoryItemDefinition>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                result.Add(item.Copy());
            }

            result.Sort(CompareItems);

            return result;
        }

        /// <summary>Gets items by base item.</summary>
        /// <param name="baseItemIndex">The base item index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItemDefinition>
            GetItemsByBaseItem(int baseItemIndex)
        {
            List<InventoryItemDefinition> result =
                new List<InventoryItemDefinition>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if (item.BaseItemIndex == baseItemIndex)
                {
                    result.Add(item.Copy());
                }
            }

            result.Sort(CompareItems);

            return result;
        }

        /// <summary>Gets items by category.</summary>
        /// <param name="categoryIndex">The category index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItemDefinition>
            GetItemsByCategory(int categoryIndex)
        {
            List<InventoryItemDefinition> result =
                new List<InventoryItemDefinition>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if (item.CategoryIndex == categoryIndex)
                {
                    result.Add(item.Copy());
                }
            }

            result.Sort(CompareItems);

            return result;
        }

        /// <summary>Gets items for slot.</summary>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItemDefinition>
            GetItemsForSlot(InventorySlot slot)
        {
            List<InventoryItemDefinition> result =
                new List<InventoryItemDefinition>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if (item.CanEquip(slot))
                {
                    result.Add(item.Copy());
                }
            }

            result.Sort(CompareItems);

            return result;
        }

        /// <summary>Performs the search items operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItemDefinition>
            SearchItems(string searchText)
        {
            List<InventoryItemDefinition> result =
                new List<InventoryItemDefinition>();

            string search =
                searchText ?? string.Empty;

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if ((item.Name ?? string.Empty).IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    item.ResRef.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(item.Copy());
                }
            }

            result.Sort(CompareItems);

            return result;
        }

        /// <summary>Compares items.</summary>
        /// <param name="first">The first value.</param>
        /// <param name="second">The second value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static int CompareItems(
            InventoryItemDefinition first,
            InventoryItemDefinition second)
        {
            int result = String.Compare(
                first.Name,
                second.Name,
                StringComparison.OrdinalIgnoreCase);

            if (result == 0)
            {
                result = String.Compare(
                    first.ResRef,
                    second.ResRef,
                    StringComparison.OrdinalIgnoreCase);
            }

            return result;
        }

        #endregion

        #region Equipment Compatibility

        /// <summary>Evaluates the CanEquip predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="slot">The slot value.</param>
        /// <returns>The value of <c>item != null &amp;&amp; item.CanEquip(slot)</c>.</returns>
        public bool CanEquip(
            string resRef,
            InventorySlot slot)
        {
            InventoryItemDefinition item =
                this.FindItem(resRef);

            return item != null &&
                item.CanEquip(slot);
        }

        #endregion

        #region Category Names

        /// <summary>Gets category name.</summary>
        /// <param name="categoryIndex">The category index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetCategoryName(
            int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 0: return "Handheld Weapons 1";
                case 1: return "Handheld Weapons 2";
                case 2: return "Handheld Weapons 3";
                case 3: return "Blasters";
                case 4: return "Rifles";
                case 5: return "Rep. Blasters";
                case 6: return "Grenades";
                case 12: return "Droid Utility";
                case 13: return "Droid Shields";
                case 14: return "Droid Spike";
                case 15: return "Droid Plating";
                case 16: return "Droid Sensors";
                case 18: return "Masks";
                case 19: return "Gauntlets";
                case 20: return "Forearm Bands";
                case 21: return "Belts";
                case 22: return "Implants";
                case 23: return "Credits";
                case 24: return "Datapads";
                case 25: return "Stims";
                case 26: return "Droid Repair";
                case 27: return "Spikes";
                case 28: return "Mines";
                case 29: return "Lighting Devices";
                case 30: return "Plot Items";
                case 31: return "Armor Type 1";
                case 32: return "Armor Type 2";
                case 33: return "Armor Type 3";
                case 34: return "Armor Type 4";
                case 35: return "Armor Type 5";
                case 36: return "Armor Type 6";
                case 37: return "Clothing/Disguises";
                case 38: return "Robes";
                case 39: return "Double-Bladed Light Sabers";
                case 40: return "Short Light Sabers";
                case 41: return "Light Sabers";
                case 42: return "Pazaak Decks";
                case 43: return "Pazaak Side Decks";
                case 44: return "Stealth Items";
                case 45: return "Medical";
                case 46: return "Light Saber Crystals";
                case 47: return "Super Stim Item";

                case 48:

                    return this.m_KotorVersionIndex == 0
                        ? "Creature Item"
                        : "Wrist Items";

                case 49:

                    if (this.m_KotorVersionIndex == 1)
                    {
                        return "Rockets";
                    }

                    break;

                case 50:

                    if (this.m_KotorVersionIndex == 1)
                    {
                        return "Chemicals";
                    }

                    break;

                case 51:

                    if (this.m_KotorVersionIndex == 1)
                    {
                        return "Components";
                    }

                    break;

                case 52:

                    if (this.m_KotorVersionIndex == 1)
                    {
                        return "Creature Item";
                    }

                    break;
            }

            return categoryIndex.ToString(
                System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Gets available categories.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public SortedDictionary<int, string>
            GetAvailableCategories()
        {
            SortedDictionary<int, string> result =
                new SortedDictionary<int, string>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if (!result.ContainsKey(
                    item.CategoryIndex))
                {
                    result.Add(
                        item.CategoryIndex,
                        this.GetCategoryName(
                            item.CategoryIndex));
                }
            }

            return result;
        }

        #endregion

        #region Legacy Catalogue Filtering

        /// <summary>Removes goofy creature items.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int RemoveGoofyCreatureItems()
        {
            if (this.m_KotorVersionIndex != 0)
            {
                return 0;
            }

            List<string> removeList =
                new List<string>();

            foreach (InventoryItemDefinition item
                in this.m_Items.Values)
            {
                if (item.CategoryIndex != 48)
                {
                    continue;
                }

                if (item.ResRef.StartsWith(
                        "w_null",
                        StringComparison.OrdinalIgnoreCase) ||
                    item.ResRef.StartsWith(
                        "w_lghtsbr001",
                        StringComparison.OrdinalIgnoreCase) ||
                    item.ResRef.StartsWith(
                        "w_blhvy001",
                        StringComparison.OrdinalIgnoreCase))
                {
                    removeList.Add(item.ResRef);
                }
            }

            foreach (string resRef in removeList)
            {
                this.m_Items.Remove(resRef);
            }

            return removeList.Count;
        }

        #endregion
    }
}