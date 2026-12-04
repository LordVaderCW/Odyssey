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
        None = 0,

        VoiceOver = 1,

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

        private readonly clsAnimationSoundPlayer player;

        private readonly object gate = new object();

        private DialogueSoundKind kind;

        private bool disposed;

        #endregion

        #region Events

        public event Action StoppedPlaying;

        #endregion

        #region Constructors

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

        public bool IsPlaying
        {
            get
            {
                return Player.IsSoundPlaying();
            }
        }

        public bool IsPaused
        {
            get
            {
                return Player.IsPaused;
            }
        }

        public bool IsVoiceOverPlaying
        {
            get
            {
                return CurrentKind ==
                    DialogueSoundKind.VoiceOver;
            }
        }

        public bool IsNodeSoundPlaying
        {
            get
            {
                return CurrentKind ==
                    DialogueSoundKind.NodeSound;
            }
        }

        public bool HasActiveDialogueSound
        {
            get
            {
                return CurrentKind !=
                    DialogueSoundKind.None;
            }
        }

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

        public string CurrentSoundName
        {
            get
            {
                return Player.CurrentSoundName;
            }
        }

        public TimeSpan Duration
        {
            get
            {
                return Player.Duration;
            }
        }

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
        public bool PlayVoiceOver(string resRef)
        {
            return PlayDialogueSound(
                resRef,
                true);
        }

        /// <summary>
        /// Plays a conversation-node sound resource.
        /// </summary>
        public bool PlayNodeSound(string resRef)
        {
            return PlayDialogueSound(
                resRef,
                false);
        }

        #endregion

        #region Playback Controls

        public void PauseDialogueSound()
        {
            Player.Pause();
        }

        public void ResumeDialogueSound()
        {
            Player.Resume();
        }

        public void StopDialogueSound()
        {
            Player.StopSound();
        }

        public void RestartDialogueSound()
        {
            Player.RestartSound();
        }

        public void SeekDialogueSound(
            long milliseconds)
        {
            Player.Seek(milliseconds);
        }

        #endregion

        #region Playback Events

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