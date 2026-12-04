// Odyssey SDK: clsInstanceOrRefPrompt.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Selection
{
    /// <summary>Provides instance or ref prompt functionality in the Odyssey.Classes.Systems.Editor.Selection namespace.</summary>
    public sealed class clsInstanceOrRefPrompt
    {
        #region Constants

        /// <summary>Stores the reference item class.</summary>
        public const string ReferenceItemClass = "reference";

        /// <summary>Stores the instance item class.</summary>
        public const string InstanceItemClass = "instance";

        #endregion

        #region Private Fields

        /// <summary>Stores the item class type.</summary>
        private ItemClassType m_ItemClassType;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsInstanceOrRefPrompt</c>.</summary>
        public clsInstanceOrRefPrompt()
        {
            this.m_ItemClassType = ItemClassType.None;
        }

        /// <summary>Initializes a new instance of <c>clsInstanceOrRefPrompt</c>.</summary>
        /// <param name="itemClass">The item class value.</param>
        public clsInstanceOrRefPrompt(
            ItemClassType itemClass)
            : this()
        {
            this.SelectItemClass(itemClass);
        }

        /// <summary>Initializes a new instance of <c>clsInstanceOrRefPrompt</c>.</summary>
        /// <param name="itemClass">The item class value.</param>
        public clsInstanceOrRefPrompt(
            string itemClass)
            : this()
        {
            this.SelectItemClass(itemClass);
        }

        #endregion

        #region Public Properties

        /// <summary>Gets the item class.</summary>
        public string ItemClass
        {
            get
            {
                return GetItemClassName(
                    this.m_ItemClassType);
            }
        }

        /// <summary>Gets the selected item class.</summary>
        public ItemClassType SelectedItemClass
        {
            get
            {
                return this.m_ItemClassType;
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return this.m_ItemClassType !=
                    ItemClassType.None;
            }
        }

        /// <summary>Gets whether the reference condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsReference
        {
            get
            {
                return this.m_ItemClassType ==
                    ItemClassType.Reference;
            }
        }

        /// <summary>Gets whether the instance condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Selects reference.</summary>
        public void SelectReference()
        {
            this.SelectItemClass(
                ItemClassType.Reference);
        }

        /// <summary>Selects instance.</summary>
        public void SelectInstance()
        {
            this.SelectItemClass(
                ItemClassType.Instance);
        }

        /// <summary>Selects item class.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: itemClass.</exception>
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

        /// <summary>Selects item class.</summary>
        /// <param name="itemClass">The item class value.</param>
        public void SelectItemClass(
            string itemClass)
        {
            this.SelectItemClass(
                ParseItemClass(itemClass));
        }

        /// <summary>Attempts to select item class.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            this.m_ItemClassType =
                ItemClassType.None;
        }

        /// <summary>Cancels the current object.</summary>
        public void Cancel()
        {
            this.Reset();
        }

        #endregion

        #region Selection Validation

        /// <summary>Evaluates the IsValidItemClass predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <returns>The value of <c>itemClass == ItemClassType.Reference || itemClass == ItemClassType.Instance</c>.</returns>
        public static bool IsValidItemClass(
            ItemClassType itemClass)
        {
            return itemClass == ItemClassType.Reference ||
                   itemClass == ItemClassType.Instance;
        }

        /// <summary>Evaluates the IsValidItemClass predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <returns>The value of <c>TryParseItemClass( itemClass, out result)</c>.</returns>
        public static bool IsValidItemClass(
            string itemClass)
        {
            ItemClassType result;

            return TryParseItemClass(
                itemClass,
                out result);
        }

        /// <summary>Validates selection.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: An item classification has not been selected..</exception>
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

        /// <summary>Gets item class name.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: itemClass.</exception>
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

        /// <summary>Parses item class.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: The item classification must be reference or instance..</exception>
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

        /// <summary>Attempts to parse item class.</summary>
        /// <param name="itemClass">The item class value.</param>
        /// <param name="result">Receives result when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets available item classes.</summary>
        /// <returns>The value of <c>new ItemClassType[] { ItemClassType.Reference, ItemClassType.Instance }</c>.</returns>
        public static ItemClassType[] GetAvailableItemClasses()
        {
            return new ItemClassType[]
            {
                ItemClassType.Reference,
                ItemClassType.Instance
            };
        }

        /// <summary>Gets available item class names.</summary>
        /// <returns>The value of <c>new string[] { ReferenceItemClass, InstanceItemClass }</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.ItemClass</c>.</returns>
        public override string ToString()
        {
            return this.ItemClass;
        }

        #endregion
    }
}