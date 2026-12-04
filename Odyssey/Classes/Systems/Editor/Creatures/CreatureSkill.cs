// Odyssey SDK: CreatureSkill.cs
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
    /// <summary>Defines the available creature skill values.</summary>
    public enum CreatureSkill
    {
        /// <summary>Selects computer use (0).</summary>
        ComputerUse = 0,
        /// <summary>Selects demolitions (1).</summary>
        Demolitions = 1,
        /// <summary>Selects stealth (2).</summary>
        Stealth = 2,
        /// <summary>Selects awareness (3).</summary>
        Awareness = 3,
        /// <summary>Selects persuade (4).</summary>
        Persuade = 4,
        /// <summary>Selects repair (5).</summary>
        Repair = 5,
        /// <summary>Selects security (6).</summary>
        Security = 6,
        /// <summary>Selects treat injury (7).</summary>
        TreatInjury = 7
    }
}
