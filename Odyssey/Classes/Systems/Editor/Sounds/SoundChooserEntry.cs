// Odyssey SDK: SoundChooserEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides sound chooser entry functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class SoundChooserEntry
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>SoundChooserEntry</c>.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="source">The source value.</param>
        /// <param name="resourceData">The resource data value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A sound filename is required..</exception>
        public SoundChooserEntry(
            string filename,
            SoundResourceSource source,
            object resourceData)
        {
            if (String.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A sound filename is required.",
                    "filename");
            }

            Filename = Path.GetFileName(filename);

            if (!Filename.EndsWith(
                ".wav",
                StringComparison.OrdinalIgnoreCase))
            {
                Filename += ".wav";
            }

            ResRef =
                Path.GetFileNameWithoutExtension(Filename);

            Source = source;

            ResourceData = resourceData;
        }

        #endregion

        #region Properties

        /// <summary>Gets the filename.</summary>
        public string Filename { get; private set; }

        /// <summary>Gets the res ref.</summary>
        public string ResRef { get; private set; }

        /// <summary>Gets the source.</summary>
        public SoundResourceSource Source
        {
            get;
            private set;
        }

        /// <summary>Gets the resource data.</summary>
        public object ResourceData
        {
            get;
            private set;
        }

        /// <summary>Gets whether the archived condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsArchived
        {
            get
            {
                return Source ==
                    SoundResourceSource.BIFF;
            }
        }

        /// <summary>Gets whether the streamed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsStreamed
        {
            get
            {
                return Source ==
                    SoundResourceSource.StreamSounds ||
                    Source ==
                    SoundResourceSource.StreamVoice ||
                    Source ==
                    SoundResourceSource.StreamWaves ||
                    Source ==
                    SoundResourceSource.StreamMusic;
            }
        }

        /// <summary>Gets whether the valid res ref condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValidResRef
        {
            get
            {
                return ResRef.Length > 0 &&
                    ResRef.Length <= 16;
            }
        }

        /// <summary>Gets the source name.</summary>
        public string SourceName
        {
            get { return Source.ToString(); }
        }

        #endregion

        #region Information

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>String.Format( &quot;{0} | Source: {1}&quot;, Filename, SourceName)</c>.</returns>
        public string GetInformation()
        {
            return String.Format(
                "{0} | Source: {1}",
                Filename,
                SourceName);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>ResRef</c>.</returns>
        public override string ToString()
        {
            return ResRef;
        }

        #endregion
    }
}