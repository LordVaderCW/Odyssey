// Odyssey SDK: TextureSaveFormat.cs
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

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Defines the available texture save format values.</summary>
    public enum TextureSaveFormat
    {
        /// <summary>Selects tpc (0).</summary>
        TPC = 0,
        /// <summary>Selects tga (1).</summary>
        TGA = 1,
        /// <summary>Selects png (2).</summary>
        PNG = 2,
        /// <summary>Selects jpg (3).</summary>
        JPG = 3
    }
}
