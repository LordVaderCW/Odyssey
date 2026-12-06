// Odyssey SDK: DialogueRootSettings.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue root settings functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    [Serializable]
    public sealed class DialogueRootSettings
    {
        /// <summary>Gets or sets the delay entry.</summary>
        public uint DelayEntry { get; set; }
        /// <summary>Gets or sets the delay reply.</summary>
        public uint DelayReply { get; set; }

        /// <summary>Gets or sets the end conversation.</summary>
        public string EndConversation { get; set; }
        /// <summary>Gets or sets the end conver abort.</summary>
        public string EndConverAbort { get; set; }

        /// <summary>Gets or sets the skippable.</summary>
        public bool Skippable { get; set; }

        /// <summary>Gets or sets the camera model.</summary>
        public string CameraModel { get; set; }
        /// <summary>Gets or sets the vo id.</summary>
        public string VO_ID { get; set; }

        /// <summary>Gets or sets the conversation type.</summary>
        public int ConversationType { get; set; }
        /// <summary>Gets or sets the computer type.</summary>
        public byte ComputerType { get; set; }

        /// <summary>Gets or sets the old hit check.</summary>
        public bool OldHitCheck { get; set; }

        /// <summary>Gets or sets the ambient track.</summary>
        public string AmbientTrack { get; set; }

        /// <summary>Gets or sets the unequip items.</summary>
        public bool UnequipItems { get; set; }
        /// <summary>Gets or sets the unequip h item.</summary>
        public bool UnequipHItem { get; set; }
        /// <summary>Gets or sets the animated cut.</summary>
        public bool AnimatedCut { get; set; }

        /// <summary>Gets whether the computer conversation condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsComputerConversation
        {
            get { return ConversationType == 1; }
        }

        /// <summary>Gets whether the animated conversation condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAnimatedConversation
        {
            get { return AnimatedCut; }
        }

        /// <summary>Initializes a new instance of <c>DialogueRootSettings</c>.</summary>
        public DialogueRootSettings()
        {
            Reset();
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            DelayEntry = 0;
            DelayReply = 0;

            EndConversation = string.Empty;
            EndConverAbort = string.Empty;

            Skippable = false;

            CameraModel = string.Empty;
            VO_ID = string.Empty;

            ConversationType = 0;
            ComputerType = 0;

            OldHitCheck = false;

            AmbientTrack = string.Empty;

            UnequipItems = false;
            UnequipHItem = false;
            AnimatedCut = false;
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(DialogueRootSettings)MemberwiseClone()</c>.</returns>
        public DialogueRootSettings Clone()
        {
            return (DialogueRootSettings)MemberwiseClone();
        }
    }
}