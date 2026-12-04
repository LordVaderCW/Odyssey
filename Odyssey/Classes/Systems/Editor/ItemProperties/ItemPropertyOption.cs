// Odyssey SDK: ItemPropertyOption.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    /// <summary>Provides item property option functionality in the Odyssey.Classes.Systems.Editor.ItemProperties namespace.</summary>
    public sealed class ItemPropertyOption
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ItemPropertyOption</c>.</summary>
        /// <param name="id">The id value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="rawValue">The raw value value.</param>
        public ItemPropertyOption(
            int id,
            string name,
            string rawValue)
        {
            ID = id;
            Name = name ?? string.Empty;
            RawValue = rawValue ?? string.Empty;
        }

        #endregion

        #region Public Properties

        /// <summary>Gets the id.</summary>
        public int ID { get; private set; }

        /// <summary>Gets the name.</summary>
        public string Name { get; private set; }

        /// <summary>Gets the raw value.</summary>
        public string RawValue { get; private set; }

        /// <summary>Gets whether the default condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDefault
        {
            get { return ID == -1; }
        }

        /// <summary>Gets whether the undefined condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsUndefined
        {
            get
            {
                return string.IsNullOrWhiteSpace(RawValue) ||
                    RawValue == "****";
            }
        }

        #endregion

        #region Public Methods

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Name</c>.</returns>
        public override string ToString()
        {
            return Name;
        }

        #endregion
    }
}