// Odyssey SDK: OdysseyResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

namespace Odyssey.ManagedClient;

/// <summary>Provides odyssey result functionality in the Odyssey.ManagedClient namespace.</summary>
/// <param name="ExitCode">The exit code value.</param>
/// <param name="Output">The output value.</param>
/// <param name="Error">The error value.</param>
/// <param name="Truncated">The truncated value.</param>
public sealed record OdysseyResult(int ExitCode, string Output, string Error, bool Truncated)
{
    /// <summary>Gets the success.</summary>
    public bool Success => ExitCode == 0;
    /// <summary>Gets the display text.</summary>
    public string DisplayText => Output + (string.IsNullOrEmpty(Error) ? "" : "\n" + Error)
        + (Truncated ? "\nOutput was truncated. Use a filter or a smaller result limit." : "");
}
