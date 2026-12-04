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

        bool IsInitialized { get; }

        bool IsPlaying { get; }

        bool IsPaused { get; }

        bool HasAudio { get; }

        bool IsLooping { get; set; }

        float Volume { get; set; }

        long PositionMilliseconds { get; set; }

        long DurationMilliseconds { get; }

        #endregion

        #region Initialization

        void Initialize();

        #endregion

        #region Playback

        void Play(
            clsSoundResource resource,
            bool loopAudio = false,
            bool streamAudio = true);

        void Pause();

        void Resume();

        void Stop();

        void Update();

        #endregion
    }
}