// Odyssey SDK: ModelAudioCategory.cs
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

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Defines the available model audio category values.</summary>
    public enum ModelAudioCategory
    {
        /// <summary>Selects creature soundsets (0).</summary>
        CreatureSoundsets = 0,
        /// <summary>Selects doors (1).</summary>
        Doors = 1,
        /// <summary>Selects placeables (2).</summary>
        Placeables = 2,
        /// <summary>Selects items and weapons (3).</summary>
        ItemsAndWeapons = 3,
        /// <summary>Selects ambient audio (4).</summary>
        AmbientAudio = 4,
        /// <summary>Selects gui sounds (5).</summary>
        GuiSounds = 5
    }
}
