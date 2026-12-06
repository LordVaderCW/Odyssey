// Odyssey SDK: DialogueEditorEventArgs.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Defines the available dialogue editor change type values.</summary>
    public enum DialogueEditorChangeType
    {
        /// <summary>Selects none (0).</summary>
        None = 0,
        /// <summary>Selects dialogue created (1).</summary>
        DialogueCreated = 1,
        /// <summary>Selects dialogue loaded (2).</summary>
        DialogueLoaded = 2,
        /// <summary>Selects dialogue saved (3).</summary>
        DialogueSaved = 3,
        /// <summary>Selects node added (4).</summary>
        NodeAdded = 4,
        /// <summary>Selects node removed (5).</summary>
        NodeRemoved = 5,
        /// <summary>Selects node modified (6).</summary>
        NodeModified = 6,
        /// <summary>Selects node moved (7).</summary>
        NodeMoved = 7,
        /// <summary>Selects node copied (8).</summary>
        NodeCopied = 8,
        /// <summary>Selects node pasted (9).</summary>
        NodePasted = 9,
        /// <summary>Selects link created (10).</summary>
        LinkCreated = 10,
        /// <summary>Selects animation added (11).</summary>
        AnimationAdded = 11,
        /// <summary>Selects animation removed (12).</summary>
        AnimationRemoved = 12,
        /// <summary>Selects stunt added (13).</summary>
        StuntAdded = 13,
        /// <summary>Selects stunt removed (14).</summary>
        StuntRemoved = 14,
        /// <summary>Selects root settings modified (15).</summary>
        RootSettingsModified = 15,
        /// <summary>Selects selection changed (16).</summary>
        SelectionChanged = 16,
        /// <summary>Selects clipboard cleared (17).</summary>
        ClipboardCleared = 17
    }

    /// <summary>Provides dialogue editor event args functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class DialogueEditorEventArgs : EventArgs
    {
        /// <summary>Gets the change type.</summary>
        public DialogueEditorChangeType ChangeType
        {
            get;
            private set;
        }

        /// <summary>Gets the node.</summary>
        public DLGConvListNode Node
        {
            get;
            private set;
        }

        /// <summary>Gets the message.</summary>
        public string Message
        {
            get;
            private set;
        }

        /// <summary>Initializes a new instance of <c>DialogueEditorEventArgs</c>.</summary>
        /// <param name="changeType">The change type value.</param>
        /// <param name="node">The node value.</param>
        /// <param name="message">The message value.</param>
        public DialogueEditorEventArgs(
            DialogueEditorChangeType changeType,
            DLGConvListNode node,
            string message)
        {
            ChangeType = changeType;
            Node = node;
            Message = message ?? string.Empty;
        }
    }
}