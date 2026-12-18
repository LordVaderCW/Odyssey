// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace Odyssey.Classes.Systems.SoundSystem.Playback
{
    /// <summary>Windows MCI playback for WAV and MPEG audio, available to both x86 and x64 SDK hosts.</summary>
    /// <remarks>Uses the installed Windows audio codecs. Game wrappers are removed by clsSoundResource.
    /// All playback uses an owned temporary copy; source resources are never changed. Call Update to loop.</remarks>
    public sealed class WindowsAudioPlaybackBackend : IAudioPlaybackBackend
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode, EntryPoint = "mciSendStringW")]
        private static extern uint Send(string command, StringBuilder result, int length, IntPtr callback);
        [DllImport("winmm.dll", CharSet = CharSet.Unicode, EntryPoint = "mciGetErrorStringW")]
        [return: MarshalAs(UnmanagedType.Bool)] private static extern bool ErrorText(uint error, StringBuilder text, int length);
        private readonly object gate = new object();
        private string alias, temporary;
        private bool disposed, initialized, looping, started;
        private float volume = 1;
        /// <summary>Whether Initialize has succeeded.</summary>
        public bool IsInitialized { get { lock (gate) return initialized && !disposed; } }
        /// <summary>Whether audio is currently playing.</summary>
        public bool IsPlaying { get { lock (gate) return alias != null && Command("status " + alias + " mode") == "playing"; } }
        /// <summary>Whether audio is paused.</summary>
        public bool IsPaused { get { lock (gate) return alias != null && Command("status " + alias + " mode") == "paused"; } }
        /// <summary>Whether a resource is loaded.</summary>
        public bool HasAudio { get { lock (gate) return alias != null; } }
        /// <summary>Whether Update restarts playback when it finishes.</summary>
        public bool IsLooping { get { lock (gate) return looping; } set { lock (gate) { Guard(); looping = value; } } }
        /// <summary>Output volume from zero to one.</summary>
        public float Volume { get { lock (gate) return volume; } set { lock (gate) { Guard(); if (Single.IsNaN(value) || value < 0 || value > 1) throw new ArgumentOutOfRangeException("value"); if (alias != null) SetVolume(alias, value); volume = value; } } }
        /// <summary>Playback position; seeking retains playing/paused state.</summary>
        public long PositionMilliseconds
        {
            get { lock (gate) return alias == null ? 0 : Number("position"); }
            set { lock (gate) { Guard(); if (alias == null) return; bool playing = IsPlaying, paused = IsPaused; long position = Math.Max(0, Math.Min(value, DurationMilliseconds)); Command("seek " + alias + " to " + position.ToString(CultureInfo.InvariantCulture)); if (playing || paused) { Command("play " + alias); if (paused) Command("pause " + alias); } } }
        }
        /// <summary>Changes the device rate without introducing a second playback clock.</summary>
        public void SetRate(double rate) { if(double.IsNaN(rate)||rate<.25||rate>2)throw new ArgumentOutOfRangeException("rate");lock(gate){Guard();if(alias!=null)Command("set "+alias+" speed "+Math.Round(rate*1000).ToString(CultureInfo.InvariantCulture));} }
        /// <summary>Duration reported by the Windows audio decoder, in milliseconds.</summary>
        public long DurationMilliseconds { get { lock (gate) return alias == null ? 0 : Number("length"); } }
        /// <summary>Initializes this Windows-only backend without opening an audio device.</summary>
        public void Initialize() { lock (gate) { Guard(); if (Environment.OSVersion.Platform != PlatformID.Win32NT) throw new PlatformNotSupportedException("Windows audio playback requires Windows."); initialized = true; } }
        /// <summary>Loads audio without playing, allowing a duration query. Failure retains the previously loaded resource.</summary>
        public void Load(clsSoundResource resource)
        {
            if (resource == null) throw new ArgumentNullException("resource");
            LoadPayload(resource.ReadData(), resource.AudioExtension);
        }
        /// <summary>Loads a memory resource, detecting and unwrapping KOTOR WAV/MP3 containers without creating a source file.</summary>
        public void LoadBytes(byte[] resourceBytes)
        {
            var info = clsSoundFormatInspector.InspectSound(resourceBytes); info.Validate(); var payload = new byte[info.DataSize]; Buffer.BlockCopy(resourceBytes, info.DataOffset, payload, 0, payload.Length); LoadPayload(payload, info.FileExtension);
        }
        private void LoadPayload(byte[] payload, string extension)
        {
            lock (gate)
            {
                Initialize(); extension = extension.ToLowerInvariant();
                if (extension != ".wav" && extension != ".mp3") throw new NotSupportedException("Windows preview supports WAV and MP3 audio; this resource is " + extension + ".");
                string path = Path.Combine(Path.GetTempPath(), "odyssey-audio-" + Guid.NewGuid().ToString("N") + extension), next = "odyssey" + Guid.NewGuid().ToString("N"); bool opened = false;
                try
                {
                    File.WriteAllBytes(path, payload); Command("open \"" + path + "\" type mpegvideo alias " + next); opened = true;
                    Command("set " + next + " time format milliseconds"); SetVolume(next, volume); Stop(); alias = next; temporary = path;
                }
                catch { if (opened) Send("close " + next, null, 0, IntPtr.Zero); if (File.Exists(path)) File.Delete(path); throw; }
            }
        }
        /// <summary>Plays an independent audio copy. MCI manages streaming; streamAudio is retained for interface compatibility.</summary>
        public void Play(clsSoundResource resource, bool loopAudio = false, bool streamAudio = true)
        { lock (gate) { Load(resource); looping = loopAudio; Command("play " + alias + " from 0"); started = true; } }
        /// <summary>Pauses active playback.</summary>
        public void Pause() { lock (gate) { Guard(); if (IsPlaying) Command("pause " + alias); } }
        /// <summary>Resumes paused or loaded playback.</summary>
        public void Resume() { lock (gate) { Guard(); if (alias != null) { Command("play " + alias); started = true; } } }
        /// <summary>Releases the playback device and its owned temporary audio file.</summary>
        public void Stop()
        {
            lock (gate)
            {
                Guard(); if (alias != null) Command("close " + alias); alias = null; looping = started = false;
                if (temporary != null) { File.Delete(temporary); temporary = null; }
            }
        }
        /// <summary>Restarts completed playback when looping is requested.</summary>
        public void Update() { lock (gate) { Guard(); if (started && looping && alias != null && !IsPlaying && !IsPaused) Command("play " + alias + " from 0"); } }
        private long Number(string property) { return Int64.Parse(Command("status " + alias + " " + property), CultureInfo.InvariantCulture); }
        private static void SetVolume(string name, float value) { Command("setaudio " + name + " volume to " + ((int)Math.Round(value * 1000)).ToString(CultureInfo.InvariantCulture)); }
        private static string Command(string text)
        { var result = new StringBuilder(512); uint error = Send(text, result, result.Capacity, IntPtr.Zero); if (error != 0) { var message = new StringBuilder(512); ErrorText(error, message, message.Capacity); throw new InvalidOperationException("Windows audio: " + message + " (" + error + ")."); } return result.ToString(); }
        private void Guard() { if (disposed) throw new ObjectDisposedException(GetType().Name); }
        /// <summary>Closes playback and deletes the owned copy.</summary>
        public void Dispose() { lock (gate) { if (disposed) return; Stop(); disposed = true; initialized = false; } }
    }
    /// <summary>Single audio-device worker with latest-position-wins seeking. UI access never waits on MCI.</summary>
    public sealed class ResponsiveAudioTransport : IDisposable
    {
        private readonly object gate=new object();
        private readonly System.Threading.AutoResetEvent wake=new System.Threading.AutoResetEvent(false);
        private readonly System.Threading.Thread thread;
        private Func<byte[]> audio;
        private long revision,sourceRevision,seekRevision;
        private bool disposed,wantPlay,ended;
        private double requested,observed,rate=1;
        private string error;
        /// <summary>Starts one background owner of the playback device.</summary>
        public ResponsiveAudioTransport() { thread=new System.Threading.Thread(Run);thread.IsBackground=true;thread.Name="Odyssey audio transport";thread.SetApartmentState(System.Threading.ApartmentState.STA);thread.Start(); }
        /// <summary>Replaces the recording without encoding or opening it on the caller thread.</summary>
        public void SetAudio(Func<byte[]> source) { lock(gate){audio=source;++sourceRevision;++seekRevision;++revision;requested=observed=0;wantPlay=ended=false;error=null;}wake.Set(); }
        /// <summary>Immediate requested position until the worker catches up.</summary>
        public double Position { get { lock(gate)return observed; } }
        /// <summary>Whether the latest playback reached its natural end.</summary>
        public bool Ended { get { lock(gate)return ended; } }
        /// <summary>Latest device failure, consumed once by the UI.</summary>
        public string TakeError() { lock(gate){string result=error;error=null;return result;} }
        /// <summary>Queues a seek, replacing any unprocessed seek.</summary>
        public void Seek(double seconds) { if(Double.IsNaN(seconds)||Double.IsInfinity(seconds)||seconds<0)throw new ArgumentOutOfRangeException("seconds");lock(gate){requested=observed=seconds;++seekRevision;++revision;ended=false;}wake.Set(); }
        /// <summary>Queues playing or paused state.</summary>
        public void SetPlaying(bool value) { lock(gate){wantPlay=value;++revision;ended=false;}wake.Set(); }
        /// <summary>Stops at zero while retaining the decoded recording for replay.</summary>
        public void Stop() { lock(gate){wantPlay=ended=false;requested=observed=0;++seekRevision;++revision;}wake.Set(); }
        /// <summary>Queues a playback rate, applied only by the audio worker.</summary>
        public void SetRate(double value){if(double.IsNaN(value)||value<.25||value>2)throw new ArgumentOutOfRangeException("value");lock(gate){rate=value;++revision;}wake.Set();}
        private void Run()
        {
            using(var player=new WindowsAudioPlaybackBackend())
            {
                long source=-1,seek=-1,applied=-1;double appliedRate=1;
                while(true)
                {
                    Func<byte[]> factory;long version,nextSource,nextSeek;bool play;double position,speed;
                    lock(gate){if(disposed)return;factory=audio;version=revision;nextSource=sourceRevision;nextSeek=seekRevision;play=wantPlay;position=requested;speed=rate;}
                    try
                    {
                        if(source!=nextSource){player.Stop();source=nextSource;seek=-1;applied=-1;appliedRate=1;}
                        if(play&&factory!=null&&!player.HasAudio)
                        { player.LoadBytes(factory());lock(gate){if(revision!=version)continue;} }
                        if(player.HasAudio && applied!=version)
                        {
                            if(speed!=appliedRate){player.SetRate(speed);appliedRate=speed;}if(!play)player.Pause();
                            if(seek!=nextSeek){player.PositionMilliseconds=(long)Math.Round(position*1000);seek=nextSeek;}
                            if(play)player.Resume();applied=version;
                        }
                        if(player.HasAudio && play)
                        {
                            double at=player.PositionMilliseconds/1000.0;bool finished=!player.IsPlaying;
                            lock(gate)if(version==revision){observed=finished?0:at;ended=finished;if(finished)wantPlay=false;}
                        }
                    }
                    catch(Exception ex){lock(gate)if(version==revision){error=ex.Message;wantPlay=false;}try{player.Stop();}catch{} }
                    wake.WaitOne(16);
                }
            }
        }
        /// <summary>Shuts down the worker and closes only its owned recording.</summary>
        public void Dispose() { lock(gate){if(disposed)return;disposed=true;}wake.Set();thread.Join();wake.Close(); }
    }

}
