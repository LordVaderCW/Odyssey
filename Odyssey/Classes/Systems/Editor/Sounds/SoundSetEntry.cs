// Odyssey SDK: SoundSetEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides sound set entry functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class SoundSetEntry
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>SoundSetEntry</c>.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="stringReference">The string reference value.</param>
        /// <param name="description">The description value.</param>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <param name="soundLength">The sound length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public SoundSetEntry(
            int index,
            int stringReference,
            string description,
            string soundResRef,
            double soundLength)
        {
            if (index < 0 || index >= 40)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            Index = index;
            StringReference = stringReference;
            Description = description ?? String.Empty;
            SoundResRef = soundResRef ?? String.Empty;
            SoundLength = soundLength;
        }

        #endregion

        #region Properties

        /// <summary>Gets the index.</summary>
        public int Index { get; private set; }

        /// <summary>Gets the string reference.</summary>
        public int StringReference { get; private set; }

        /// <summary>Gets the description.</summary>
        public string Description { get; private set; }

        /// <summary>Gets the sound res ref.</summary>
        public string SoundResRef { get; private set; }

        /// <summary>Gets the sound length.</summary>
        public double SoundLength { get; private set; }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get { return StringReference == -1; }
        }

        /// <summary>Gets whether the assigned condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAssigned
        {
            get { return StringReference >= 0; }
        }

        /// <summary>Gets whether this object has description.</summary>
        public bool HasDescription
        {
            get
            {
                return !String.IsNullOrEmpty(Description);
            }
        }

        /// <summary>Gets whether this object has sound.</summary>
        public bool HasSound
        {
            get
            {
                return IsAssigned &&
                    !String.IsNullOrWhiteSpace(SoundResRef);
            }
        }

        /// <summary>Gets whether the legacy editor slot condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLegacyEditorSlot
        {
            get { return Index < 28; }
        }

        /// <summary>Gets the sound filename.</summary>
        public string SoundFilename
        {
            get
            {
                if (!HasSound)
                {
                    return String.Empty;
                }

                return SoundResRef.EndsWith(
                    ".wav",
                    StringComparison.OrdinalIgnoreCase)
                    ? SoundResRef
                    : SoundResRef + ".wav";
            }
        }

        #endregion

        #region Information

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return String.Format(
                "[{0}] StrRef: {1} | Sound: {2} | {3}",
                Index,
                StringReference,
                SoundResRef,
                Description);
        }

        #endregion
    }
}