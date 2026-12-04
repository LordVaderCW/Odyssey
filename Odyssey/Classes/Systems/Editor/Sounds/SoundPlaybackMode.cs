// Odyssey SDK: SoundPlaybackMode.cs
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
    /// <summary>Defines the available sound playback mode values.</summary>
    public enum SoundPlaybackMode
    {
        /// <summary>Selects once (0).</summary>
        Once = 0,
        /// <summary>Selects repeating (1).</summary>
        Repeating = 1,
        /// <summary>Selects looping (2).</summary>
        Looping = 2
    }
}
