// Odyssey SDK: SoundPlaybackTimes.cs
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
    /// <summary>Defines the available sound playback times values.</summary>
    public enum SoundPlaybackTimes
    {
        /// <summary>Selects specific hours (0).</summary>
        SpecificHours = 0,
        /// <summary>Selects day (1).</summary>
        Day = 1,
        /// <summary>Selects night (2).</summary>
        Night = 2,
        /// <summary>Selects all times (3).</summary>
        AllTimes = 3
    }
}
