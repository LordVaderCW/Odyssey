using System;

namespace Odyssey.Classes.Systems.Editor.Selection
{
    public sealed class clsInstanceOrRefPrompt
    {
        #region Constants

        public const string ReferenceItemClass = "reference";

        public const string InstanceItemClass = "instance";

        #endregion

        #region Private Fields

        private ItemClassType m_ItemClassType;

        #endregion

        #region Constructors

        public clsInstanceOrRefPrompt()
        {
            this.m_ItemClassType = ItemClassType.None;
        }

        public clsInstanceOrRefPrompt(
            ItemClassType itemClass)
            : this()
        {
            this.SelectItemClass(itemClass);
        }

        public clsInstanceOrRefPrompt(
            string itemClass)
            : this()
        {
            this.SelectItemClass(itemClass);
        }

        #endregion

        #region Public Properties

        public string ItemClass
        {
            get
            {
                return GetItemClassName(
                    this.m_ItemClassType);
            }
        }

        public ItemClassType SelectedItemClass
        {
            get
            {
                return this.m_ItemClassType;
            }
        }

        public bool HasSelection
        {
            get
            {
                return this.m_ItemClassType !=
                    ItemClassType.None;
            }
        }

        public bool IsReference
        {
            get
            {
                return this.m_ItemClassType ==
                    ItemClassType.Reference;
            }
        }

        public bool IsInstance
        {
            get
            {
                return this.m_ItemClassType ==
                    ItemClassType.Instance;
            }
        }

        #endregion

        #region Selection Management

        public void SelectReference()
        {
            this.SelectItemClass(
                ItemClassType.Reference);
        }

        public void SelectInstance()
        {
            this.SelectItemClass(
                ItemClassType.Instance);
        }

        public void SelectItemClass(
            ItemClassType itemClass)
        {
            if (!IsValidItemClass(itemClass))
            {
                throw new ArgumentOutOfRangeException(
                    "itemClass",
                    "The item classification is invalid.");
            }

            this.m_ItemClassType = itemClass;
        }

        public void SelectItemClass(
            string itemClass)
        {
            this.SelectItemClass(
                ParseItemClass(itemClass));
        }

        public bool TrySelectItemClass(
            string itemClass)
        {
            ItemClassType result;

            if (!TryParseItemClass(
                itemClass,
                out result))
            {
                return false;
            }

            this.m_ItemClassType = result;

            return true;
        }

        public void Reset()
        {
            this.m_ItemClassType =
                ItemClassType.None;
        }

        public void Cancel()
        {
            this.Reset();
        }

        #endregion

        #region Selection Validation

        public static bool IsValidItemClass(
            ItemClassType itemClass)
        {
            return itemClass == ItemClassType.Reference ||
                   itemClass == ItemClassType.Instance;
        }

        public static bool IsValidItemClass(
            string itemClass)
        {
            ItemClassType result;

            return TryParseItemClass(
                itemClass,
                out result);
        }

        public void ValidateSelection()
        {
            if (!this.HasSelection)
            {
                throw new InvalidOperationException(
                    "An item classification has not been selected.");
            }
        }

        #endregion

        #region Item Class Conversion

        public static string GetItemClassName(
            ItemClassType itemClass)
        {
            switch (itemClass)
            {
                case ItemClassType.None:

                    return string.Empty;

                case ItemClassType.Reference:

                    return ReferenceItemClass;

                case ItemClassType.Instance:

                    return InstanceItemClass;

                default:

                    throw new ArgumentOutOfRangeException(
                        "itemClass");
            }
        }

        public static ItemClassType ParseItemClass(
            string itemClass)
        {
            ItemClassType result;

            if (!TryParseItemClass(
                itemClass,
                out result))
            {
                throw new ArgumentException(
                    "The item classification must be reference or instance.",
                    "itemClass");
            }

            return result;
        }

        public static bool TryParseItemClass(
            string itemClass,
            out ItemClassType result)
        {
            result = ItemClassType.None;

            if (String.IsNullOrWhiteSpace(itemClass))
            {
                return false;
            }

            string value = itemClass.Trim();

            if (String.Equals(
                value,
                ReferenceItemClass,
                StringComparison.OrdinalIgnoreCase))
            {
                result = ItemClassType.Reference;

                return true;
            }

            if (String.Equals(
                value,
                InstanceItemClass,
                StringComparison.OrdinalIgnoreCase))
            {
                result = ItemClassType.Instance;

                return true;
            }

            return false;
        }

        #endregion

        #region Available Item Classes

        public static ItemClassType[] GetAvailableItemClasses()
        {
            return new ItemClassType[]
            {
                ItemClassType.Reference,
                ItemClassType.Instance
            };
        }

        public static string[] GetAvailableItemClassNames()
        {
            return new string[]
            {
                ReferenceItemClass,
                InstanceItemClass
            };
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return this.ItemClass;
        }

        #endregion
    }
}