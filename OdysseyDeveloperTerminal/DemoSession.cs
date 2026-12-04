using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.MapSystem;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.PluginSystem;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.Texture;
using Odyssey.Classes.Systems.Walkmesh;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Shared SDK objects for terminal commands and C# demonstrations.</summary>
    public sealed class DemoSession : IDisposable
    {
        private readonly Options settings = new Options { bUseOverrideFiles = true };
        private readonly object audioGate = new object();
        private AudioPlaybackBackend audio;
        private Timer audioTimer;
        public clsMain App { get; private set; }
        public int GameIndex { get; set; }
        public clsGFF Gff { get; set; }
        public DataTable Table { get; set; }
        public clsDialogTlk TalkTable { get; set; }
        public MapInfo Maps { get; set; }
        public ModelDocument Model { get; set; }
        public clsImageSystem Image { get; set; }
        public clsBWM Walkmesh { get; set; }
        public object Editor { get; set; }
        public clsPluginManager Plugins { get; set; }
        public Dictionary<string, object> Variables { get; private set; }

        public DemoSession()
        {
            App = new clsMain();
            App.Initialize(settings); // Never loads or saves UserSettings.
            Variables = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        }

        public void SetGameDirectory(int index, string path)
        {
            OdysseyGameContext game = new OdysseyGameContext(index, path);
            game.EnsureAvailable();
            if (index == 0) settings.defaultKotORLocation = game.DirectoryPath;
            else settings.defaultKotORLocation2 = game.DirectoryPath;
            clsMain replacement = new clsMain();
            replacement.Initialize(settings);
            App.Dispose();
            App = replacement;
            GameIndex = index;
        }

        /// <summary>Writes a new output file, refusing to overwrite any existing file.</summary>
        public void SaveBytes(string path, byte[] data)
        {
            using (FileStream stream = new FileStream(Path.GetFullPath(path),
                FileMode.CreateNew, FileAccess.Write, FileShare.None))
                stream.Write(data, 0, data.Length);
            TerminalOutput.Success("Saved: " + Path.GetFullPath(path));
        }

        public void SaveText(string path, string text)
        {
            SaveBytes(path, new UTF8Encoding(false).GetBytes(text));
        }

        // Some SDK exporters accept only a path. Generate next to the destination
        // and publish with File.Move, which also refuses an existing destination.
        internal void SaveGenerated(string path, Action<string> generate)
        {
            string destination = Path.GetFullPath(path);
            if (File.Exists(destination)) throw new IOException("Output already exists: " + destination);
            string temporary = Path.Combine(Path.GetDirectoryName(destination),
                ".odyssey-" + Guid.NewGuid().ToString("N") + Path.GetExtension(destination));
            try
            {
                generate(temporary);
                File.Move(temporary, destination);
                TerminalOutput.Success("Saved: " + destination);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        internal void UseAudio(Action<AudioPlaybackBackend> action)
        {
            lock (audioGate)
            {
                if (audio == null)
                {
                    audio = new AudioPlaybackBackend();
                    try { audio.Initialize(); }
                    catch { audio.Dispose(); audio = null; throw; }
                    audioTimer = new Timer(delegate
                    {
                        lock (audioGate)
                        {
                            if (audio == null) return;
                            try { audio.Update(); }
                            catch (Exception error)
                            {
                                TerminalOutput.Error("Audio update failed: " + error.Message);
                                audioTimer.Change(Timeout.Infinite, Timeout.Infinite);
                            }
                        }
                    }, null, 50, 50);
                }
                action(audio);
            }
        }

        public void Dispose()
        {
            lock (audioGate)
            {
                if (audioTimer != null) { audioTimer.Dispose(); audioTimer = null; }
                if (audio != null) { audio.Dispose(); audio = null; }
            }
            if (TalkTable != null) TalkTable.Dispose();
            if (Table != null) Table.Dispose();
            IDisposable editor = Editor as IDisposable;
            if (editor != null) editor.Dispose();
            App.Dispose();
        }
    }
}
