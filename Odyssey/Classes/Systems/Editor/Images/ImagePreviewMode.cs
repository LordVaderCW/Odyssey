// Odyssey SDK: ImagePreviewMode.cs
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

namespace Odyssey.Classes.Systems.Editor.Images
{
    /// <summary>Defines the available image preview mode values.</summary>
    public enum ImagePreviewMode
    {
        /// <summary>Selects actual (0).</summary>
        Actual = 0,

        /// <summary>Selects fit (1).</summary>
        Fit = 1,

        /// <summary>Selects fixed size (2).</summary>
        FixedSize = 2,

        /// <summary>Selects custom zoom (3).</summary>
        CustomZoom = 3
    }
}