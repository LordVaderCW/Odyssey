// Odyssey SDK: SoundSetDialogTlkMode.cs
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

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Defines the available sound set dialog tlk mode values.</summary>
    public enum SoundSetDialogTlkMode
    {
        /// <summary>Selects ask (0).</summary>
        Ask = 0,
        /// <summary>Selects kotor1 (1).</summary>
        Kotor1 = 1,
        /// <summary>Selects kotor2 (2).</summary>
        Kotor2 = 2,
        /// <summary>Selects external (3).</summary>
        External = 3
    }
}
