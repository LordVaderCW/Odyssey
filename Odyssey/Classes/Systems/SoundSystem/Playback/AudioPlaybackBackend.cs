// Odyssey SDK: AudioPlaybackBackend.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Backend dependency: FMOD Ex by Firelight Technologies, through the legacy
// FMODCL.dll wrapper credited to Fred Tetra by the Odyssey maintainer.
// The wrapper retains its (C) 2003-2005 TALII notice. See THIRD-PARTY-NOTICES.md
// for binary identities and the distinction between these dependencies and this C# code.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using FMOD;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.SoundSystem.Playback
{
    /// <summary>
    /// Provides single-channel native audio playback
    /// and streaming using FMOD Ex.
    /// </summary>
    public sealed class AudioPlaybackBackend :
        IAudioPlaybackBackend
    {
        #region Constants

        /// <summary>Stores the maximum channels.</summary>
        private const int MaximumChannels = 32;

        #endregion

        #region Private Fields

        /// <summary>Stores the engine.</summary>
        private FMOD.System engine;
        /// <summary>Stores the sound.</summary>
        private Sound sound;
        /// <summary>Stores the channel.</summary>
        private Channel channel;

        /// <summary>Stores the disposed.</summary>
        private bool disposed;
        /// <summary>Stores the looping.</summary>
        private bool looping;

        /// <summary>Stores the volume.</summary>
        private float volume = 1.0F;

        /// <summary>Stores the gate.</summary>
        private readonly object gate = new object();

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the native FMOD audio engine.
        /// </summary>
        public void Initialize()
        {
            if (IntPtr.Size != 4)
                throw new PlatformNotSupportedException(
                    "FMOD audio playback requires the x86 build of Odyssey. " +
                    "The supplied native FMOD library is 32-bit; audio inspection is available in x64.");

            lock (gate)
            {
                Guard();

                if (engine != null)
                {
                    return;
                }

                FMOD.System candidate = null;

                Check(Factory.System_Create(ref candidate));

                try
                {
                    Check(candidate.init(
                        MaximumChannels,
                        INITFLAG.NORMAL,
                        IntPtr.Zero));

                    engine = candidate;
                }
                catch (Exception error)
                {
                    try
                    {
                        Check(candidate.release());
                    }
                    catch (Exception cleanup)
                    {
                        throw new AggregateException(
                            error,
                            cleanup);
                    }

                    throw;
                }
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
                    return engine != null;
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
                    return sound != null;
                }
            }
        }

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaying
        {
            get
            {
                return State(false);
            }
        }

        /// <summary>Gets whether the paused condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPaused
        {
            get
            {
                return State(true);
            }
        }

        /// <summary>Performs the state operation.</summary>
        /// <param name="paused">The paused value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool State(bool paused)
        {
            lock (gate)
            {
                Guard();

                if (channel == null)
                {
                    return false;
                }

                bool value = false;

                RESULT result = paused
                    ? channel.getPaused(ref value)
                    : channel.isPlaying(ref value);

                if (Ended(result))
                {
                    channel = null;

                    return false;
                }

                Check(result);

                return value;
            }
        }

        #endregion

        #region Playback Configuration

        /// <summary>
        /// Gets or sets whether audio playback loops.
        /// </summary>
        public bool IsLooping
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return looping;
                }
            }
            set
            {
                lock (gate)
                {
                    Guard();

                    if (channel != null)
                    {
                        Check(channel.setMode(
                            value
                                ? MODE.LOOP_NORMAL
                                : MODE.LOOP_OFF));

                        Check(channel.setLoopCount(
                            value ? -1 : 0));
                    }

                    looping = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the playback volume.
        /// Valid range is 0.0 to 1.0.
        /// </summary>
        public float Volume
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    return volume;
                }
            }
            set
            {
                if (float.IsNaN(value) ||
                    value < 0.0F ||
                    value > 1.0F)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                lock (gate)
                {
                    Guard();

                    if (channel != null)
                    {
                        Check(channel.setVolume(value));
                    }

                    volume = value;
                }
            }
        }

        #endregion

        #region Playback Position

        /// <summary>
        /// Gets or sets the current playback position
        /// in milliseconds.
        /// </summary>
        public long PositionMilliseconds
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    uint value = 0;

                    if (channel != null)
                    {
                        RESULT result = channel.getPosition(
                            ref value,
                            TIMEUNIT.MS);

                        if (Ended(result))
                        {
                            channel = null;

                            return 0;
                        }

                        Check(result);
                    }

                    return value;
                }
            }
            set
            {
                lock (gate)
                {
                    Guard();

                    if (channel == null)
                    {
                        throw new InvalidOperationException(
                            "No active channel.");
                    }

                    if (value < 0 ||
                        value > uint.MaxValue ||
                        value > DurationMilliseconds)
                    {
                        throw new ArgumentOutOfRangeException(
                            "value");
                    }

                    Check(channel.setPosition(
                        (uint)value,
                        TIMEUNIT.MS));
                }
            }
        }

        /// <summary>
        /// Gets the duration of the current audio
        /// resource in milliseconds.
        /// </summary>
        public long DurationMilliseconds
        {
            get
            {
                lock (gate)
                {
                    Guard();

                    uint value = 0;

                    if (sound != null)
                    {
                        Check(sound.getLength(
                            ref value,
                            TIMEUNIT.MS));
                    }

                    return value;
                }
            }
        }

        #endregion

        #region Audio Playback

        /// <summary>
        /// Opens and plays a resolved audio resource.
        ///
        /// Streaming reads progressively from the source.
        /// Sample playback loads audio into memory.
        /// </summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="loopAudio">The loop audio value. The default is false.</param>
        /// <param name="streamAudio">The stream audio value. The default is true.</param>
        public void Play(
            clsSoundResource resource,
            bool loopAudio = false,
            bool streamAudio = true)
        {
            if (resource == null)
            {
                throw new ArgumentNullException(
                    "resource");
            }

            resource.Validate();

            KTSoundInfo info = resource.SoundInfo;

            if (info.DataSize <= 0 ||
                info.DataOffset < 0)
            {
                throw new ArgumentException(
                    "Invalid audio payload.");
            }

            lock (gate)
            {
                Guard();

                Initialize();

                Stop();

                CREATESOUNDEXINFO ex =
                    new CREATESOUNDEXINFO();

                ex.cbsize = Marshal.SizeOf(
                    typeof(CREATESOUNDEXINFO));

                ex.fileoffset =
                    checked((uint)info.DataOffset);

                ex.length =
                    checked((uint)info.DataSize);

                MODE mode =
                    MODE._2D |
                    MODE.ACCURATETIME |
                    (loopAudio
                        ? MODE.LOOP_NORMAL
                        : MODE.LOOP_OFF);

                try
                {
                    RESULT result;

                    if (streamAudio)
                    {
                        result = engine.createStream(
                            resource.SourcePath,
                            mode,
                            ref ex,
                            ref sound);
                    }
                    else
                    {
                        result = engine.createSound(
                            resource.SourcePath,
                            mode | MODE.CREATESAMPLE,
                            ref ex,
                            ref sound);
                    }

                    Check(result);

                    // Create the channel in a paused state
                    // before applying playback configuration.

                    Check(engine.playSound(
                        CHANNELINDEX.FREE,
                        sound,
                        true,
                        ref channel));

                    Check(channel.setVolume(volume));

                    Check(channel.setLoopCount(
                        loopAudio ? -1 : 0));

                    Check(channel.setPaused(false));

                    looping = loopAudio;

                    Check(engine.update());
                }
                catch (Exception error)
                {
                    try
                    {
                        Stop();
                    }
                    catch (Exception cleanup)
                    {
                        throw new AggregateException(
                            error,
                            cleanup);
                    }

                    throw;
                }
            }
        }

        #endregion

        #region Playback Controls

        /// <summary>Performs the pause operation.</summary>
        public void Pause()
        {
            lock (gate)
            {
                Guard();

                if (channel != null)
                {
                    Check(channel.setPaused(true));
                }
            }
        }

        /// <summary>Performs the resume operation.</summary>
        public void Resume()
        {
            lock (gate)
            {
                Guard();

                if (channel != null)
                {
                    Check(channel.setPaused(false));
                }
            }
        }

        /// <summary>
        /// Updates the native FMOD audio engine.
        /// </summary>
        public void Update()
        {
            lock (gate)
            {
                Guard();

                if (engine != null)
                {
                    Check(engine.update());
                }
            }
        }

        /// <summary>
        /// Stops playback and releases the current
        /// channel and audio resource.
        /// </summary>
        public void Stop()
        {
            lock (gate)
            {
                Guard();

                List<Exception> errors =
                    new List<Exception>();

                Channel c = channel;
                Sound s = sound;

                channel = null;
                sound = null;
                looping = false;

                if (c != null)
                {
                    Attempt(errors, delegate
                    {
                        RESULT result = c.stop();

                        if (!Ended(result))
                        {
                            Check(result);
                        }
                    });
                }

                if (s != null)
                {
                    Attempt(errors, delegate
                    {
                        Check(s.release());
                    });
                }

                if (errors.Count != 0)
                {
                    throw new AggregateException(errors);
                }
            }
        }

        #endregion

        #region Error Management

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

        /// <summary>Checks the current object.</summary>
        /// <param name="result">The result value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static void Check(RESULT result)
        {
            if (result != RESULT.OK)
            {
                throw new InvalidOperationException(
                    "FMOD: " + result);
            }
        }

        /// <summary>Performs the ended operation.</summary>
        /// <param name="result">The result value.</param>
        /// <returns>The value of <c>result == RESULT.ERR_INVALID_HANDLE || result == RESULT.ERR_CHANNEL_STOLEN</c>.</returns>
        private static bool Ended(RESULT result)
        {
            return result == RESULT.ERR_INVALID_HANDLE ||
                   result == RESULT.ERR_CHANNEL_STOLEN;
        }

        /// <summary>Performs the attempt operation.</summary>
        /// <param name="errors">The errors value.</param>
        /// <param name="action">The action value.</param>
        private static void Attempt(
            List<Exception> errors,
            Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                errors.Add(error);
            }
        }

        #endregion

        #region IDisposable Implementation

        /// <summary>
        /// Releases all native audio resources.
        /// </summary>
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

                Attempt(errors, Stop);

                if (engine != null)
                {
                    Attempt(errors, delegate
                    {
                        Check(engine.close());
                    });

                    Attempt(errors, delegate
                    {
                        Check(engine.release());
                    });
                }

                engine = null;

                disposed = true;

                if (errors.Count != 0)
                {
                    throw new AggregateException(errors);
                }
            }
        }

        #endregion
    }
}
