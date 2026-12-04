// Odyssey SDK: CreatureAbility.cs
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
    /// <summary>Defines the available creature ability values.</summary>
    public enum CreatureAbility
    {
        /// <summary>Selects strength (0).</summary>
        Strength = 0,
        /// <summary>Selects dexterity (1).</summary>
        Dexterity = 1,
        /// <summary>Selects constitution (2).</summary>
        Constitution = 2,
        /// <summary>Selects intelligence (3).</summary>
        Intelligence = 3,
        /// <summary>Selects wisdom (4).</summary>
        Wisdom = 4,
        /// <summary>Selects charisma (5).</summary>
        Charisma = 5
    }
}