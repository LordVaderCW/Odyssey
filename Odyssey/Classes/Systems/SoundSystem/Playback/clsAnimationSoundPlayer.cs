// Odyssey SDK: clsAnimationSoundPlayer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
        /// <summary>Gets the exception.</summary>
        public Exception Exception
        {
            get;
            private set;
        }

        /// <summary>Initializes a new instance of <c>AudioPlaybackErrorEventArgs</c>.</summary>
        /// <param name="exception">The exception value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: exception.</exception>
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

        /// <summary>Stores the update interval.</summary>
        private const int UpdateInterval = 50;

        #endregion

        #region Private Fields

        /// <summary>Stores the gate.</summary>
        private readonly object gate = new object();

        /// <summary>Stores the backend.</summary>
        private readonly IAudioPlaybackBackend backend;

        /// <summary>Stores the owns backend.</summary>
        private readonly bool ownsBackend;

        /// <summary>Stores the timer.</summary>
        private readonly Timer timer;

        /// <summary>Stores the resolvers.</summary>
        private readonly Dictionary<int, clsSoundResourceResolver>
            resolvers =
                new Dictionary<int, clsSoundResourceResolver>();

        /// <summary>Stores the disposed.</summary>
        private bool disposed;

        /// <summary>Stores the active.</summary>
        private bool active;

        /// <summary>Stores the streaming.</summary>
        private bool streaming;

        /// <summary>Stores the current.</summary>
        private clsSoundResource current;

        /// <summary>Stores the last error.</summary>
        private Exception lastError;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the started playing.</summary>
        public event Action StartedPlaying;

        /// <summary>Notifies subscribers about the stopped playing.</summary>
        public event Action StoppedPlaying;

        /// <summary>Notifies subscribers about the paused playing.</summary>
        public event Action PausedPlaying;

        /// <summary>Notifies subscribers about the resumed playing.</summary>
        public event Action ResumedPlaying;

        /// <summary>Notifies subscribers about the playback error.</summary>
        public event EventHandler<AudioPlaybackErrorEventArgs>
            PlaybackError;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsAnimationSoundPlayer</c>.</summary>
        public clsAnimationSoundPlayer()
            : this(new AudioPlaybackBackend(), true)
        {
        }

        /// <summary>Initializes a new instance of <c>clsAnimationSoundPlayer</c>.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="useOverrideFiles">The use override files value. The default is true.</param>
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

        /// <summary>Initializes a new instance of <c>clsAnimationSoundPlayer</c>.</summary>
        /// <param name="backend">The backend value.</param>
        /// <param name="ownsBackend">The owns backend value. The default is false.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: backend.</exception>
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
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="useOverrideFiles">The use override files value. The default is true.</param>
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

        /// <summary>Sets resolver.</summary>
        /// <param name="resolver">The resolver value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resolver.</exception>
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

        /// <summary>Gets resolver.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>resolver</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Configure the game first..</exception>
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

        /// <summary>Evaluates the IsGameConfigured predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>resolvers.ContainsKey(gameIndex)</c>.</returns>
        public bool IsGameConfigured(int gameIndex)
        {
            lock (gate)
            {
                Guard();

                return resolvers.ContainsKey(gameIndex);
            }
        }

        /// <summary>Removes game configuration.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>resolvers.Remove(gameIndex)</c>.</returns>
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

        /// <summary>Gets whether the initialized condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaying
        {
            get
            {
                return IsSoundPlaying();
            }
        }

        /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets whether this object has audio.</summary>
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

        /// <summary>Gets whether the streaming condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets or sets the is looping.</summary>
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

        /// <summary>Gets the current resource.</summary>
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

        /// <summary>Gets the current sound name.</summary>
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

        /// <summary>Gets the last playback error.</summary>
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

        /// <summary>Gets or sets the volume.</summary>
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

        /// <summary>Gets or sets the volume percentage.</summary>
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

        /// <summary>Gets or sets the position milliseconds.</summary>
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

        /// <summary>Gets the duration milliseconds.</summary>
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

        /// <summary>Gets or sets the position.</summary>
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

        /// <summary>Gets the duration.</summary>
        public TimeSpan Duration
        {
            get
            {
                return TimeSpan.FromMilliseconds(
                    DurationMilliseconds);
            }
        }

        /// <summary>Gets the playback progress.</summary>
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

        /// <summary>Gets the playback percentage.</summary>
        public double PlaybackPercentage
        {
            get
            {
                return PlaybackProgress * 100.0;
            }
        }

        /// <summary>Performs the seek operation.</summary>
        /// <param name="milliseconds">The milliseconds value.</param>
        public void Seek(long milliseconds)
        {
            PositionMilliseconds = milliseconds;
        }

        /// <summary>Performs the seek operation.</summary>
        /// <param name="position">The position value.</param>
        public void Seek(TimeSpan position)
        {
            Position = position;
        }

        /// <summary>Performs the seek percentage operation.</summary>
        /// <param name="percentage">The percentage value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: percentage.</exception>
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
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <returns>The value of <c>PlayResRef( resRef, gameIndex, loopAudio, true)</c>.</returns>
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

        /// <summary>Performs the play res ref operation.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="loopAudio">The loop audio value.</param>
        /// <param name="streamAudio">The stream audio value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <returns>The value of <c>PlayResRef( resRef, gameIndex, loopAudio, true)</c>.</returns>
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
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <returns>The value of <c>PlayResRef( resRef, gameIndex, loopAudio, false)</c>.</returns>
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

        /// <summary>Performs the play file operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <param name="streamAudio">The stream audio value. The default is true.</param>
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

        /// <summary>Performs the stream file operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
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
        /// <param name="resource">The resource value.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <param name="streamAudio">The stream audio value. The default is true.</param>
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

        /// <summary>Performs the pause sound operation.</summary>
        /// <param name="paused">The paused value.</param>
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

        /// <summary>Performs the pause operation.</summary>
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

        /// <summary>Performs the resume operation.</summary>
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

        /// <summary>Performs the toggle pause operation.</summary>
        public void TogglePause()
        {
            PauseSound(!IsPaused);
        }

        /// <summary>Performs the restart sound operation.</summary>
        public void RestartSound()
        {
            Seek(0L);

            Resume();
        }

        /// <summary>Evaluates the IsSoundPlaying predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>active &amp;&amp; backend.IsPlaying</c>.</returns>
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

        /// <summary>Stops core.</summary>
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
        /// <param name="state">The state value.</param>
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

        /// <summary>Performs the notify operation.</summary>
        /// <param name="handler">The handler value.</param>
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

        /// <summary>Performs the report operation.</summary>
        /// <param name="error">The error value.</param>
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
        /// <exception cref="AggregateException">An explicit validation or operation check in this member fails.</exception>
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