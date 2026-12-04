// Odyssey SDK: DialogTlkEditorProgressEventArgs.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialog tlk editor progress event args functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class DialogTlkEditorProgressEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>DialogTlkEditorProgressEventArgs</c>.</summary>
        /// <param name="operation">The operation value.</param>
        /// <param name="processedEntries">The processed entries value.</param>
        /// <param name="totalEntries">The total entries value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: totalEntries; processedEntries.</exception>
        public DialogTlkEditorProgressEventArgs(
            string operation,
            int processedEntries,
            int totalEntries)
        {
            if (totalEntries < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "totalEntries");
            }

            if (processedEntries < 0 ||
                processedEntries > totalEntries)
            {
                throw new ArgumentOutOfRangeException(
                    "processedEntries");
            }

            Operation = operation ?? String.Empty;
            ProcessedEntries = processedEntries;
            TotalEntries = totalEntries;
        }

        /// <summary>Gets the operation.</summary>
        public string Operation
        {
            get;
            private set;
        }

        /// <summary>Gets the processed entries.</summary>
        public int ProcessedEntries
        {
            get;
            private set;
        }

        /// <summary>Gets the total entries.</summary>
        public int TotalEntries
        {
            get;
            private set;
        }

        /// <summary>Gets the percentage.</summary>
        public double Percentage
        {
            get
            {
                if (TotalEntries == 0)
                {
                    return 100.0;
                }

                return
                    (double)ProcessedEntries /
                    TotalEntries * 100.0;
            }
        }

        /// <summary>Gets whether the completed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCompleted
        {
            get
            {
                return ProcessedEntries == TotalEntries;
            }
        }
    }
}