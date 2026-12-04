// Odyssey SDK: ModelOutputFormat.cs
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

namespace Odyssey.Classes.Systems.ModelSystem.Extraction
{
    /// <summary>Defines the available model output format values.</summary>
    public enum ModelOutputFormat
    {
        /// <summary>Selects ascii (0).</summary>
        Ascii = 0,
        /// <summary>Selects binary mdl mdx (1).</summary>
        BinaryMdlMdx = 1
    }
}
