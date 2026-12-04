// Odyssey SDK: TextEditorFindAction.cs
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

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>Defines the available text editor find action values.</summary>
    public enum TextEditorFindAction
    {
        /// <summary>Selects find next (0).</summary>
        FindNext = 0,
        /// <summary>Selects replace next (1).</summary>
        ReplaceNext = 1,
        /// <summary>Selects replace all (2).</summary>
        ReplaceAll = 2,
        /// <summary>Selects cancel (3).</summary>
        Cancel = 3
    }
}
