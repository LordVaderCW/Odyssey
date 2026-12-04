// Odyssey SDK: ModelAudioGroup.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Provides model audio group functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public sealed class ModelAudioGroup
    {
        /// <summary>Stores the sounds.</summary>
        private readonly List<ModelAudioEvent> _sounds;

        /// <summary>Gets the name.</summary>
        public string Name { get; private set; }

        /// <summary>Gets the res ref.</summary>
        public string ResRef { get; private set; }

        /// <summary>Gets the suggested.</summary>
        public bool Suggested { get; private set; }

        /// <summary>Gets whether the soundset condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSoundset { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelAudioGroup</c>.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="suggested">The suggested value.</param>
        /// <param name="isSoundset">The is soundset value.</param>
        /// <param name="sounds">The sounds value.</param>
        public ModelAudioGroup(
            string name,
            string resRef,
            bool suggested,
            bool isSoundset,
            IEnumerable<ModelAudioEvent> sounds)
        {
            Name = name ?? String.Empty;
            ResRef = resRef ?? String.Empty;

            Suggested = suggested;
            IsSoundset = isSoundset;

            _sounds = new List<ModelAudioEvent>();

            if (sounds != null)
            {
                _sounds.AddRange(sounds);
            }
        }

        /// <summary>Gets the sound count.</summary>
        public int SoundCount
        {
            get { return _sounds.Count; }
        }

        /// <summary>Gets whether this object has sounds.</summary>
        public bool HasSounds
        {
            get { return _sounds.Count > 0; }
        }

        /// <summary>Gets the sounds.</summary>
        public IList<ModelAudioEvent> Sounds
        {
            get { return _sounds.AsReadOnly(); }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return Name +
                (String.IsNullOrEmpty(ResRef)
                    ? String.Empty
                    : " [" + ResRef + "]") +
                (Suggested
                    ? " (model match)"
                    : String.Empty);
        }
    }
}