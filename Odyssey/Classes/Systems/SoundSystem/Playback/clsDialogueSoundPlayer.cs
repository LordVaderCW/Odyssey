// Odyssey SDK: clsDialogueSoundPlayer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.SoundSystem.Playback
{
    #region Dialogue Sound Enumeration

    /// <summary>
    /// Identifies the type of dialogue audio
    /// currently being played.
    /// </summary>
    public enum DialogueSoundKind
    {
        /// <summary>Selects none (0).</summary>
        None = 0,

        /// <summary>Selects voice over (1).</summary>
        VoiceOver = 1,

        /// <summary>Selects node sound (2).</summary>
        NodeSound = 2
    }

    #endregion

    /// <summary>
    /// Provides dialogue voice-over and conversation
    /// node sound playback independently of any UI.
    /// </summary>
    public sealed class clsDialogueSoundPlayer : IDisposable
    {
        #region Private Fields

        /// <summary>Stores the player.</summary>
        private readonly clsAnimationSoundPlayer player;

        /// <summary>Stores the gate.</summary>
        private readonly object gate = new object();

        /// <summary>Stores the kind.</summary>
        private DialogueSoundKind kind;

        /// <summary>Stores the disposed.</summary>
        private bool disposed;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the stopped playing.</summary>
        public event Action StoppedPlaying;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogueSoundPlayer</c>.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="useOverrideFiles">The use override files value. The default is true.</param>
        public clsDialogueSoundPlayer(
            string gameDirectory,
            int gameIndex,
            bool useOverrideFiles = true)
        {
            player = new clsAnimationSoundPlayer(
                gameDirectory,
                gameIndex,
                useOverrideFiles);

            KotorVersionIndex = gameIndex;

            kind = DialogueSoundKind.None;

            player.StoppedPlaying += OnStopped;
        }

        #endregion

        #region Properties

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the current dialogue audio type.
        /// </summary>
        public DialogueSoundKind CurrentKind
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return player.HasAudio
                        ? kind
                        : DialogueSoundKind.None;
                }
            }
        }

        /// <summary>
        /// Provides access to the underlying playback
        /// controller for advanced playback operations.
        /// </summary>
        public clsAnimationSoundPlayer Player
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return player;
                }
            }
        }

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaying
        {
            get
            {
                return Player.IsSoundPlaying();
            }
        }

        /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPaused
        {
            get
            {
                return Player.IsPaused;
            }
        }

        /// <summary>Gets whether the voice over playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsVoiceOverPlaying
        {
            get
            {
                return CurrentKind ==
                    DialogueSoundKind.VoiceOver;
            }
        }

        /// <summary>Gets whether the node sound playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsNodeSoundPlaying
        {
            get
            {
                return CurrentKind ==
                    DialogueSoundKind.NodeSound;
            }
        }

        /// <summary>Gets whether this object has active dialogue sound.</summary>
        public bool HasActiveDialogueSound
        {
            get
            {
                return CurrentKind !=
                    DialogueSoundKind.None;
            }
        }

        /// <summary>Gets or sets the volume.</summary>
        public float Volume
        {
            get
            {
                return Player.Volume;
            }
            set
            {
                Player.Volume = value;
            }
        }

        /// <summary>Gets the current sound name.</summary>
        public string CurrentSoundName
        {
            get
            {
                return Player.CurrentSoundName;
            }
        }

        /// <summary>Gets the duration.</summary>
        public TimeSpan Duration
        {
            get
            {
                return Player.Duration;
            }
        }

        /// <summary>Gets or sets the position.</summary>
        public TimeSpan Position
        {
            get
            {
                return Player.Position;
            }
            set
            {
                Player.Position = value;
            }
        }

        #endregion

        #region Dialogue Playback

        /// <summary>
        /// Plays a dialogue voice-over or node sound.
        /// Returns false when the resource cannot be found.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="isVoiceOver">The is voice over value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool PlayDialogueSound(
            string resRef,
            bool isVoiceOver)
        {
            if (string.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            lock (gate)
            {
                Guard();

                if (!player.PlayResRef(
                    resRef,
                    KotorVersionIndex))
                {
                    return false;
                }

                kind = isVoiceOver
                    ? DialogueSoundKind.VoiceOver
                    : DialogueSoundKind.NodeSound;

                return true;
            }
        }

        /// <summary>
        /// Plays a dialogue voice-over resource.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>PlayDialogueSound( resRef, true)</c>.</returns>
        public bool PlayVoiceOver(string resRef)
        {
            return PlayDialogueSound(
                resRef,
                true);
        }

        /// <summary>
        /// Plays a conversation-node sound resource.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The value of <c>PlayDialogueSound( resRef, false)</c>.</returns>
        public bool PlayNodeSound(string resRef)
        {
            return PlayDialogueSound(
                resRef,
                false);
        }

        #endregion

        #region Playback Controls

        /// <summary>Performs the pause dialogue sound operation.</summary>
        public void PauseDialogueSound()
        {
            Player.Pause();
        }

        /// <summary>Performs the resume dialogue sound operation.</summary>
        public void ResumeDialogueSound()
        {
            Player.Resume();
        }

        /// <summary>Stops dialogue sound.</summary>
        public void StopDialogueSound()
        {
            Player.StopSound();
        }

        /// <summary>Performs the restart dialogue sound operation.</summary>
        public void RestartDialogueSound()
        {
            Player.RestartSound();
        }

        /// <summary>Performs the seek dialogue sound operation.</summary>
        /// <param name="milliseconds">The milliseconds value.</param>
        public void SeekDialogueSound(
            long milliseconds)
        {
            Player.Seek(milliseconds);
        }

        #endregion

        #region Playback Events

        /// <summary>Performs the on stopped operation.</summary>
        private void OnStopped()
        {
            Action handler;

            lock (gate)
            {
                if (disposed || player.HasAudio)
                {
                    return;
                }

                kind = DialogueSoundKind.None;

                handler = StoppedPlaying;
            }

            if (handler != null)
            {
                handler();
            }
        }

        #endregion

        #region Object Validation

        /// <summary>Performs the guard operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        private void Guard()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(
                    GetType().Name);
            }
        }

        #endregion

        #region IDisposable Implementation

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose()
        {
            lock (gate)
            {
                if (disposed)
                {
                    return;
                }

                disposed = true;

                kind = DialogueSoundKind.None;

                player.StoppedPlaying -= OnStopped;

                player.Dispose();
            }
        }

        #endregion
    }
}