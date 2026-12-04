// Odyssey SDK: ISoundPreviewPlayer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides i sound preview player functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public interface ISoundPreviewPlayer : IDisposable
    {
        #region Events

        /// <summary>Notifies subscribers about the stopped playing.</summary>
        event EventHandler StoppedPlaying;

        #endregion

        #region Playback State

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        bool IsPlaying { get; }

        /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
        bool IsPaused { get; }

        /// <summary>Gets the current sound.</summary>
        string CurrentSound { get; }

        #endregion

        #region Playback Properties

        /// <summary>Gets or sets the volume.</summary>
        float Volume { get; set; }

        /// <summary>Gets the position.</summary>
        TimeSpan Position { get; }

        /// <summary>Gets the duration.</summary>
        TimeSpan Duration { get; }

        #endregion

        #region Resource Playback

        /// <summary>Performs the play operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="looping">The looping value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        bool Play(
            string resourceReference,
            int kotorVersionIndex,
            bool looping);

        #endregion

        #region Playback Controls

        /// <summary>Stops the current object.</summary>
        void Stop();

        /// <summary>Performs the pause operation.</summary>
        void Pause();

        /// <summary>Performs the resume operation.</summary>
        void Resume();

        /// <summary>Performs the seek operation.</summary>
        /// <param name="position">The position value.</param>
        void Seek(TimeSpan position);

        #endregion
    }
}