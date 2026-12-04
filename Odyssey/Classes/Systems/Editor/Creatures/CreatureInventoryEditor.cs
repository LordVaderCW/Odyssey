// Odyssey SDK: CreatureInventoryEditor.cs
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
    /// <summary>Provides creature inventory entry functionality in the Odyssey.Classes.Systems.Editor.Creatures namespace.</summary>
    public sealed class CreatureInventoryEntry
    {
        /// <summary>Initializes a new instance of <c>CreatureInventoryEntry</c>.</summary>
        public CreatureInventoryEntry()
        {
            ResRef = String.Empty;
            Dropable = true;
        }

        /// <summary>Initializes a new instance of <c>CreatureInventoryEntry</c>.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="dropable">The dropable value.</param>
        public CreatureInventoryEntry(
            string resRef,
            bool dropable)
            : this()
        {
            ResRef = resRef ?? String.Empty;
            Dropable = dropable;
        }

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef
        {
            get;
            set;
        }

        /// <summary>Gets or sets the dropable.</summary>
        public bool Dropable
        {
            get;
            set;
        }

        /// <summary>Gets or sets the is equipped.</summary>
        public bool IsEquipped
        {
            get;
            set;
        }

        /// <summary>Gets or sets the structure type.</summary>
        public int StructureType
        {
            get;
            set;
        }

        /// <summary>Gets or sets the repository position x.</summary>
        public ushort RepositoryPositionX
        {
            get;
            set;
        }

        /// <summary>Gets or sets the repository position y.</summary>
        public ushort RepositoryPositionY
        {
            get;
            set;
        }

        /// <summary>Gets or sets the equipment slot.</summary>
        public int EquipmentSlot
        {
            get
            {
                return IsEquipped ? StructureType : 0;
            }

            set
            {
                IsEquipped = true;
                StructureType = value;
            }
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>CreatureInventoryEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public CreatureInventoryEntry Clone()
        {
            return new CreatureInventoryEntry
            {
                ResRef = ResRef,
                Dropable = Dropable,
                IsEquipped = IsEquipped,
                StructureType = StructureType,
                RepositoryPositionX = RepositoryPositionX,
                RepositoryPositionY = RepositoryPositionY
            };
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>ResRef</c>.</returns>
        public override string ToString()
        {
            return ResRef;
        }
    }
}
