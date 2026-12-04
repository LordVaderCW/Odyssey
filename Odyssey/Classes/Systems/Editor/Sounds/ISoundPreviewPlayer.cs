using System;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    public interface ISoundPreviewPlayer : IDisposable
    {
        #region Events

        event EventHandler StoppedPlaying;

        #endregion

        #region Playback State

        bool IsPlaying { get; }

        bool IsPaused { get; }

        string CurrentSound { get; }

        #endregion

        #region Playback Properties

        float Volume { get; set; }

        TimeSpan Position { get; }

        TimeSpan Duration { get; }

        #endregion

        #region Resource Playback

        bool Play(
            string resourceReference,
            int kotorVersionIndex,
            bool looping);

        #endregion

        #region Playback Controls

        void Stop();

        void Pause();

        void Resume();

        void Seek(TimeSpan position);

        #endregion
    }
}