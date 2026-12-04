// Odyssey SDK: IAudioPlaybackBackend.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.SoundSystem.Playback
{
    /// <summary>
    /// Defines the standard audio playback interface
    /// for the Odyssey SoundSystem.
    /// </summary>
    public interface IAudioPlaybackBackend : IDisposable
    {
        #region Properties

        /// <summary>Gets whether the initialized condition holds. Detailed conditions are not yet documented.</summary>
        bool IsInitialized { get; }

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        bool IsPlaying { get; }

        /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
        bool IsPaused { get; }

        /// <summary>Gets whether this object has audio.</summary>
        bool HasAudio { get; }

        /// <summary>Gets or sets the is looping.</summary>
        bool IsLooping { get; set; }

        /// <summary>Gets or sets the volume.</summary>
        float Volume { get; set; }

        /// <summary>Gets or sets the position milliseconds.</summary>
        long PositionMilliseconds { get; set; }

        /// <summary>Gets the duration milliseconds.</summary>
        long DurationMilliseconds { get; }

        #endregion

        #region Initialization

        /// <summary>Initializes the current object.</summary>
        void Initialize();

        #endregion

        #region Playback

        /// <summary>Performs the play operation.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <param name="streamAudio">The stream audio value. The default is true.</param>
        void Play(
            clsSoundResource resource,
            bool loopAudio = false,
            bool streamAudio = true);

        /// <summary>Performs the pause operation.</summary>
        void Pause();

        /// <summary>Performs the resume operation.</summary>
        void Resume();

        /// <summary>Stops the current object.</summary>
        void Stop();

        /// <summary>Updates the current object.</summary>
        void Update();

        #endregion
    }
}