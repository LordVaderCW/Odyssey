// Odyssey SDK: CreatureSpellEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    /// <summary>Provides creature spell entry functionality in the Odyssey.Classes.Systems.Editor.Creatures namespace.</summary>
    public sealed class CreatureSpellEntry
    {
        /// <summary>Initializes a new instance of <c>CreatureSpellEntry</c>.</summary>
        /// <param name="spellID">The spell id value.</param>
        public CreatureSpellEntry(ushort spellID)
            : this(spellID, 0, 1)
        {
        }

        /// <summary>Initializes a new instance of <c>CreatureSpellEntry</c>.</summary>
        /// <param name="spellID">The spell id value.</param>
        /// <param name="spellMetaMagic">The spell meta magic value.</param>
        /// <param name="spellFlags">The spell flags value.</param>
        public CreatureSpellEntry(
            ushort spellID,
            byte spellMetaMagic,
            byte spellFlags)
        {
            SpellID = spellID;
            SpellMetaMagic = spellMetaMagic;
            SpellFlags = spellFlags;
        }

        /// <summary>Gets or sets the spell id.</summary>
        public ushort SpellID
        {
            get;
            set;
        }

        /// <summary>Gets or sets the spell meta magic.</summary>
        public byte SpellMetaMagic
        {
            get;
            set;
        }

        /// <summary>Gets or sets the spell flags.</summary>
        public byte SpellFlags
        {
            get;
            set;
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>CreatureSpellEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public CreatureSpellEntry Clone()
        {
            return new CreatureSpellEntry(
                SpellID,
                SpellMetaMagic,
                SpellFlags);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return String.Format(
                "Spell: {0}, MetaMagic: {1}, Flags: {2}",
                SpellID,
                SpellMetaMagic,
                SpellFlags);
        }
    }
}