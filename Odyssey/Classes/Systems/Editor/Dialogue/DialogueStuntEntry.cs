// Odyssey SDK: DialogueStuntEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue stunt entry functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    [Serializable]
    public sealed class DialogueStuntEntry
    {
        /// <summary>Stores the participant.</summary>
        private string _participant;
        /// <summary>Stores the stunt model.</summary>
        private string _stuntModel;

        /// <summary>Gets or sets the participant.</summary>
        public string Participant
        {
            get { return _participant; }
            set { _participant = value ?? string.Empty; }
        }

        /// <summary>Gets or sets the stunt model.</summary>
        public string StuntModel
        {
            get { return _stuntModel; }

            set
            {
                string model = value == null
                    ? string.Empty
                    : value.Trim();

                if (model.Length > 16)
                {
                    throw new ArgumentException(
                        "Stunt model ResRef cannot exceed 16 characters.",
                        "value");
                }

                _stuntModel = model;
            }
        }

        /// <summary>Gets whether this object has participant.</summary>
        public bool HasParticipant
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Participant);
            }
        }

        /// <summary>Gets whether this object has stunt model.</summary>
        public bool HasStuntModel
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    StuntModel);
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return HasParticipant &&
                       HasStuntModel;
            }
        }

        /// <summary>Initializes a new instance of <c>DialogueStuntEntry</c>.</summary>
        public DialogueStuntEntry()
            : this(string.Empty, string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>DialogueStuntEntry</c>.</summary>
        /// <param name="participant">The participant value.</param>
        /// <param name="stuntModel">The stunt model value.</param>
        public DialogueStuntEntry(
            string participant,
            string stuntModel)
        {
            Participant = participant;
            StuntModel = stuntModel;
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>DialogueStuntEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public DialogueStuntEntry Clone()
        {
            return new DialogueStuntEntry(
                Participant,
                StuntModel);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Participant + &quot; - &quot; + StuntModel</c>.</returns>
        public override string ToString()
        {
            return Participant + " - " + StuntModel;
        }
    }
}