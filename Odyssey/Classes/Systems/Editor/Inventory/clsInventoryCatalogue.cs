using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Inventory
{
    public sealed class clsInventoryCatalogue
    {
        #region Private Fields

        private readonly Dictionary<string, InventoryItemDefinition>
            m_Items;

        private readonly int m_KotorVersionIndex;

        #endregion

        #region Constructors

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

        public int KotorVersionIndex
        {
            get
            {
                return this.m_KotorVersionIndex;
            }
        }

        public int Count
        {
            get
            {
                return this.m_Items.Count;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return this.m_Items.Count == 0;
            }
        }

        #endregion

        #region Resource Reference Validation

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

        public bool RemoveItem(
            string resRef)
        {
            return this.m_Items.Remove(
                NormalizeResRef(resRef));
        }

        public void Clear()
        {
            this.m_Items.Clear();
        }

        #endregion

        #region Item Lookup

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