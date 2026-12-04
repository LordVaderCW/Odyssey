using System;
using System.Collections.Generic;
using System.Threading;

using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.SoundSystem.Playback
{
    #region Audio Playback Event Arguments

    /// <summary>
    /// Contains information about an audio playback error.
    /// </summary>
    public sealed class AudioPlaybackErrorEventArgs : EventArgs
    {
        public Exception Exception
        {
            get;
            private set;
        }

        public AudioPlaybackErrorEventArgs(Exception exception)
        {
            if (exception == null)
            {
                throw new ArgumentNullException("exception");
            }

            Exception = exception;
        }
    }

    #endregion

    /// <summary>
    /// Provides UI-independent audio playback and streaming
    /// for animation, dialogue and external audio resources.
    /// </summary>
    public sealed class clsAnimationSoundPlayer : IDisposable
    {
        #region Constants

        private const int UpdateInterval = 50;

        #endregion

        #region Private Fields

        private readonly object gate = new object();

        private readonly IAudioPlaybackBackend backend;

        private readonly bool ownsBackend;

        private readonly Timer timer;

        private readonly Dictionary<int, clsSoundResourceResolver>
            resolvers =
                new Dictionary<int, clsSoundResourceResolver>();

        private bool disposed;

        private bool active;

        private bool streaming;

        private clsSoundResource current;

        private Exception lastError;

        #endregion

        #region Events

        public event Action StartedPlaying;

        public event Action StoppedPlaying;

        public event Action PausedPlaying;

        public event Action ResumedPlaying;

        public event EventHandler<AudioPlaybackErrorEventArgs>
            PlaybackError;

        #endregion

        #region Constructors

        public clsAnimationSoundPlayer()
            : this(new AudioPlaybackBackend(), true)
        {
        }

        public clsAnimationSoundPlayer(
            string gameDirectory,
            int gameIndex,
            bool useOverrideFiles = true)
            : this()
        {
            try
            {
                ConfigureGame(
                    gameDirectory,
                    gameIndex,
                    useOverrideFiles);
            }
            catch
            {
                Dispose();

                throw;
            }
        }

        public clsAnimationSoundPlayer(
            IAudioPlaybackBackend backend,
            bool ownsBackend = false)
        {
            if (backend == null)
            {
                throw new ArgumentNullException("backend");
            }

            this.backend = backend;

            this.ownsBackend = ownsBackend;

            timer = new Timer(
                Tick,
                null,
                Timeout.Infinite,
                Timeout.Infinite);
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the underlying audio playback engine.
        /// </summary>
        public void Initialize()
        {
            lock (gate)
            {
                Guard();

                backend.Initialize();
            }
        }

        #endregion

        #region Game Configuration

        /// <summary>
        /// Configures a KOTOR game installation.
        ///
        /// Game index 0 represents KOTOR I.
        /// Game index 1 represents KOTOR II.
        /// </summary>
        public void ConfigureGame(
            string gameDirectory,
            int gameIndex,
            bool useOverrideFiles = true)
        {
            SetResolver(
                new clsSoundResourceResolver(
                    gameDirectory,
                    gameIndex,
                    useOverrideFiles));
        }

        public void SetResolver(
            clsSoundResourceResolver resolver)
        {
            if (resolver == null)
            {
                throw new ArgumentNullException("resolver");
            }

            lock (gate)
            {
                Guard();

                resolvers[resolver.KotorVersionIndex] =
                    resolver;
            }
        }

        public clsSoundResourceResolver GetResolver(
            int gameIndex)
        {
            lock (gate)
            {
                Guard();

                clsSoundResourceResolver resolver;

                if (!resolvers.TryGetValue(
                    gameIndex,
                    out resolver))
                {
                    throw new InvalidOperationException(
                        "Configure the game first.");
                }

                return resolver;
            }
        }

        public bool IsGameConfigured(int gameIndex)
        {
            lock (gate)
            {
                Guard();

                return resolvers.ContainsKey(gameIndex);
            }
        }

        public bool RemoveGameConfiguration(int gameIndex)
        {
            lock (gate)
            {
                Guard();

                return resolvers.Remove(gameIndex);
            }
        }

        #endregion

        #region Playback State

        public bool IsInitialized
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.IsInitialized;
                }
            }
        }

        public bool IsPlaying
        {
            get
            {
                return IsSoundPlaying();
            }
        }

        public bool IsPaused
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.IsPaused;
                }
            }
        }

        public bool HasAudio
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.HasAudio;
                }
            }
        }

        public bool IsStreaming
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return streaming;
                }
            }
        }

        public bool IsLooping
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.IsLooping;
                }
            }
            set
            {
                lock (gate)
                {
                    Guard();

                    backend.IsLooping = value;
                }
            }
        }

        #endregion

        #region Current Audio Resource

        public clsSoundResource CurrentResource
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return current;
                }
            }
        }

        public string CurrentSoundName
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return current == null
                        ? string.Empty
                        : current.Filename;
                }
            }
        }

        public Exception LastPlaybackError
        {
            get
            {
                lock (gate)
                {
                    return lastError;
                }
            }
        }

        #endregion

        #region Volume Management

        public float Volume
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.Volume;
                }
            }
            set
            {
                lock (gate)
                {
                    Guard();

                    backend.Volume = value;
                }
            }
        }

        public int VolumePercentage
        {
            get
            {
                return (int)Math.Round(Volume * 100.0F);
            }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                Volume = value / 100.0F;
            }
        }

        #endregion

        #region Playback Position and Duration

        public long PositionMilliseconds
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.PositionMilliseconds;
                }
            }
            set
            {
                lock (gate)
                {
                    Guard();

                    backend.PositionMilliseconds = value;
                }
            }
        }

        public long DurationMilliseconds
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return backend.DurationMilliseconds;
                }
            }
        }

        public TimeSpan Position
        {
            get
            {
                return TimeSpan.FromMilliseconds(
                    PositionMilliseconds);
            }
            set
            {
                if (value < TimeSpan.Zero)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                PositionMilliseconds =
                    checked((long)value.TotalMilliseconds);
            }
        }

        public TimeSpan Duration
        {
            get
            {
                return TimeSpan.FromMilliseconds(
                    DurationMilliseconds);
            }
        }

        public double PlaybackProgress
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    long duration = DurationMilliseconds;

                    if (duration <= 0)
                    {
                        return 0.0;
                    }

                    return Math.Max(
                        0.0,
                        Math.Min(
                            1.0,
                            (double)PositionMilliseconds /
                            duration));
                }
            }
        }

        public double PlaybackPercentage
        {
            get
            {
                return PlaybackProgress * 100.0;
            }
        }

        public void Seek(long milliseconds)
        {
            PositionMilliseconds = milliseconds;
        }

        public void Seek(TimeSpan position)
        {
            Position = position;
        }

        public void SeekPercentage(double percentage)
        {
            if (double.IsNaN(percentage) ||
                percentage < 0.0 ||
                percentage > 100.0)
            {
                throw new ArgumentOutOfRangeException(
                    "percentage");
            }

            lock (gate)
            {
                Guard();

                Seek((long)(
                    DurationMilliseconds *
                    percentage / 100.0));
            }
        }

        #endregion

        #region Game Resource Playback

        /// <summary>
        /// Resolves and plays a game audio resource.
        /// Returns false if the resource cannot be found.
        /// </summary>
        public bool PlayResRef(
            string resRef,
            int gameIndex,
            bool loopAudio = false)
        {
            return PlayResRef(
                resRef,
                gameIndex,
                loopAudio,
                true);
        }

        public bool PlayResRef(
            string resRef,
            int gameIndex,
            bool loopAudio,
            bool streamAudio)
        {
            if (string.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            clsSoundResource resource =
                GetResolver(gameIndex).Resolve(resRef);

            if (resource == null)
            {
                return false;
            }

            PlayResource(
                resource,
                loopAudio,
                streamAudio);

            return true;
        }

        /// <summary>
        /// Streams audio directly from a game resource.
        /// </summary>
        public bool StreamResRef(
            string resRef,
            int gameIndex,
            bool loopAudio = false)
        {
            return PlayResRef(
                resRef,
                gameIndex,
                loopAudio,
                true);
        }

        /// <summary>
        /// Loads and plays an audio sample in memory.
        /// </summary>
        public bool PlaySample(
            string resRef,
            int gameIndex,
            bool loopAudio = false)
        {
            return PlayResRef(
                resRef,
                gameIndex,
                loopAudio,
                false);
        }

        #endregion

        #region External Audio Playback

        public void PlayFile(
            string filePath,
            bool loopAudio = false,
            bool streamAudio = true)
        {
            clsSoundResource resource =
                clsSoundResource.FromFile(filePath);

            PlayResource(
                resource,
                loopAudio,
                streamAudio);
        }

        public void StreamFile(
            string filePath,
            bool loopAudio = false)
        {
            PlayFile(
                filePath,
                loopAudio,
                true);
        }

        #endregion

        #region Resolved Resource Playback

        /// <summary>
        /// Plays an already resolved audio resource.
        /// </summary>
        public void PlayResource(
            clsSoundResource resource,
            bool loopAudio = false,
            bool streamAudio = true)
        {
            if (resource == null)
            {
                throw new ArgumentNullException("resource");
            }

            resource.Validate();

            lock (gate)
            {
                Guard();

                lastError = null;

                try
                {
                    StopCore();

                    backend.Play(
                        resource,
                        loopAudio,
                        streamAudio);

                    current = resource;

                    active = true;

                    streaming = streamAudio;

                    timer.Change(
                        UpdateInterval,
                        Timeout.Infinite);
                }
                catch (Exception error)
                {
                    lastError = error;

                    throw;
                }
            }

            Notify(StartedPlaying);
        }

        #endregion

        #region Playback Controls

        public void PauseSound(bool paused)
        {
            if (paused)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }

        public void Pause()
        {
            lock (gate)
            {
                Guard();

                if (!active || backend.IsPaused)
                {
                    return;
                }

                backend.Pause();
            }

            Notify(PausedPlaying);
        }

        public void Resume()
        {
            lock (gate)
            {
                Guard();

                if (!active || !backend.IsPaused)
                {
                    return;
                }

                backend.Resume();
            }

            Notify(ResumedPlaying);
        }

        public void TogglePause()
        {
            PauseSound(!IsPaused);
        }

        public void RestartSound()
        {
            Seek(0L);

            Resume();
        }

        public bool IsSoundPlaying()
        {
            lock (gate)
            {
                Guard();

                return active && backend.IsPlaying;
            }
        }

        /// <summary>
        /// Stops playback and releases the current audio.
        /// </summary>
        public void StopSound()
        {
            bool notify;

            lock (gate)
            {
                Guard();

                notify = active;

                StopCore();
            }

            if (notify)
            {
                Notify(StoppedPlaying);
            }
        }

        private void StopCore()
        {
            timer.Change(
                Timeout.Infinite,
                Timeout.Infinite);

            active = false;

            current = null;

            streaming = false;

            backend.Stop();
        }

        #endregion

        #region Background Playback Monitoring

        /// <summary>
        /// Updates the audio engine and detects playback
        /// completion without requiring a UI message loop.
        /// </summary>
        private void Tick(object state)
        {
            Exception error = null;

            lock (gate)
            {
                if (disposed || !active)
                {
                    return;
                }

                try
                {
                    backend.Update();

                    if (backend.IsPlaying ||
                        backend.IsPaused)
                    {
                        timer.Change(
                            UpdateInterval,
                            Timeout.Infinite);

                        return;
                    }

                    StopCore();
                }
                catch (Exception ex)
                {
                    error = ex;

                    try
                    {
                        StopCore();
                    }
                    catch (Exception cleanup)
                    {
                        error = new AggregateException(
                            ex,
                            cleanup);
                    }

                    lastError = error;
                }
            }

            if (error != null)
            {
                Report(error);
            }

            Notify(StoppedPlaying);
        }

        #endregion

        #region Event Management

        private void Notify(Action handler)
        {
            if (handler == null)
            {
                return;
            }

            foreach (Action callback in
                handler.GetInvocationList())
            {
                try
                {
                    callback();
                }
                catch (Exception error)
                {
                    Report(error);
                }
            }
        }

        private void Report(Exception error)
        {
            lock (gate)
            {
                lastError = error;
            }

            EventHandler<AudioPlaybackErrorEventArgs>
                handler = PlaybackError;

            if (handler == null)
            {
                return;
            }

            foreach (
                EventHandler<AudioPlaybackErrorEventArgs>
                    callback in handler.GetInvocationList())
            {
                try
                {
                    callback(
                        this,
                        new AudioPlaybackErrorEventArgs(
                            error));
                }
                catch (Exception ex)
                {
                    lock (gate)
                    {
                        lastError = new AggregateException(
                            lastError,
                            ex);
                    }
                }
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

                List<Exception> errors =
                    new List<Exception>();

                try
                {
                    StopCore();
                }
                catch (Exception ex)
                {
                    errors.Add(ex);
                }

                disposed = true;

                timer.Dispose();

                resolvers.Clear();

                if (ownsBackend)
                {
                    try
                    {
                        backend.Dispose();
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex);
                    }
                }

                if (errors.Count != 0)
                {
                    throw new AggregateException(errors);
                }
            }
        }

        #endregion
    }
}