// Odyssey SDK: DialogueNodeCapabilities.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue node capabilities functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class DialogueNodeCapabilities
    {
        /// <summary>Gets or sets the can add child.</summary>
        public bool CanAddChild { get; internal set; }
        /// <summary>Gets or sets the can copy.</summary>
        public bool CanCopy { get; internal set; }
        /// <summary>Gets or sets the can cut.</summary>
        public bool CanCut { get; internal set; }
        /// <summary>Gets or sets the can delete.</summary>
        public bool CanDelete { get; internal set; }

        /// <summary>Gets or sets the can paste.</summary>
        public bool CanPaste { get; internal set; }
        /// <summary>Gets or sets the can paste tree.</summary>
        public bool CanPasteTree { get; internal set; }
        /// <summary>Gets or sets the can paste as link.</summary>
        public bool CanPasteAsLink { get; internal set; }

        /// <summary>Gets or sets the can move up.</summary>
        public bool CanMoveUp { get; internal set; }
        /// <summary>Gets or sets the can move down.</summary>
        public bool CanMoveDown { get; internal set; }

        /// <summary>Gets or sets the can edit text.</summary>
        public bool CanEditText { get; internal set; }
        /// <summary>Gets or sets the can edit condition.</summary>
        public bool CanEditCondition { get; internal set; }
        /// <summary>Gets or sets the can edit actions.</summary>
        public bool CanEditActions { get; internal set; }
        /// <summary>Gets or sets the can edit animation.</summary>
        public bool CanEditAnimation { get; internal set; }
        /// <summary>Gets or sets the can edit sound.</summary>
        public bool CanEditSound { get; internal set; }
        /// <summary>Gets or sets the can edit camera.</summary>
        public bool CanEditCamera { get; internal set; }
        /// <summary>Gets or sets the can edit comment.</summary>
        public bool CanEditComment { get; internal set; }
        /// <summary>Gets or sets the can edit plot.</summary>
        public bool CanEditPlot { get; internal set; }
        /// <summary>Gets or sets the can edit quest.</summary>
        public bool CanEditQuest { get; internal set; }
        /// <summary>Gets or sets the can edit fade.</summary>
        public bool CanEditFade { get; internal set; }

        /// <summary>Gets or sets the can play voice over.</summary>
        public bool CanPlayVoiceOver { get; internal set; }
        /// <summary>Gets or sets the can play node sound.</summary>
        public bool CanPlayNodeSound { get; internal set; }

        /// <summary>Gets or sets the is root.</summary>
        public bool IsRoot { get; internal set; }
        /// <summary>Gets or sets the is entry.</summary>
        public bool IsEntry { get; internal set; }
        /// <summary>Gets or sets the is reply.</summary>
        public bool IsReply { get; internal set; }
        /// <summary>Gets or sets the is link.</summary>
        public bool IsLink { get; internal set; }

        /// <summary>Gets whether the editable condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEditable
        {
            get
            {
                return !IsRoot &&
                       !IsLink &&
                       (IsEntry || IsReply);
            }
        }
    }
}