// Odyssey SDK: CreatureTableOption.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    /// <summary>Provides creature table option functionality in the Odyssey.Classes.Systems.Editor.Creatures namespace.</summary>
    public sealed class CreatureTableOption
    {
        /// <summary>Initializes a new instance of <c>CreatureTableOption</c>.</summary>
        /// <param name="id">The id value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="rawValue">The raw value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public CreatureTableOption(
            int id,
            string name,
            string rawValue)
        {
            if (id < 0)
            {
                throw new ArgumentOutOfRangeException("id");
            }

            ID = id;
            Name = name ?? String.Empty;
            RawValue = rawValue ?? String.Empty;
        }

        /// <summary>Gets the id.</summary>
        public int ID
        {
            get;
            private set;
        }

        /// <summary>Gets the name.</summary>
        public string Name
        {
            get;
            private set;
        }

        /// <summary>Gets the raw value.</summary>
        public string RawValue
        {
            get;
            private set;
        }

        /// <summary>Gets whether the undefined condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsUndefined
        {
            get
            {
                return String.IsNullOrWhiteSpace(RawValue) ||
                       RawValue == "****";
            }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Name</c>.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
