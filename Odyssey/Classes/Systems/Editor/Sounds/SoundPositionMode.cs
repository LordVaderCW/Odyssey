// Odyssey SDK: SoundPositionMode.cs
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
    /// <summary>Defines the available sound position mode values.</summary>
    public enum SoundPositionMode
    {
        /// <summary>Selects everywhere (0).</summary>
        Everywhere = 0,
        /// <summary>Selects specific position (1).</summary>
        SpecificPosition = 1,
        /// <summary>Selects random position (2).</summary>
        RandomPosition = 2
    }
}