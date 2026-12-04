// Odyssey SDK: ModuleItemType.cs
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

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Defines the available module item type values.</summary>
    public enum ModuleItemType
    {
        /// <summary>Selects undefined (0).</summary>
        Undefined = 0,

        /// <summary>Selects camera (6).</summary>
        Camera = 6,

        /// <summary>Selects creature (2027).</summary>
        Creature = 2027,

        /// <summary>Selects trigger (2032).</summary>
        Trigger = 2032,

        /// <summary>Selects sound (2035).</summary>
        Sound = 2035,

        /// <summary>Selects encounter (2040).</summary>
        Encounter = 2040,

        /// <summary>Selects door (2042).</summary>
        Door = 2042,

        /// <summary>Selects placeable (2044).</summary>
        Placeable = 2044,

        /// <summary>Selects merchant (2051).</summary>
        Merchant = 2051,

        /// <summary>Selects waypoint (2058).</summary>
        Waypoint = 2058
    }
}
