// Odyssey SDK: DemoSession.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Owns the demonstration terminal's in-memory SDK settings, selected game and loaded resources.</summary>
    /// <remarks>Built-in save helpers refuse existing destinations. Direct SDK scripts and external tools keep their normal filesystem access. Disposing the session releases its loaded objects; it does not persist global UserSettings.</remarks>
    public sealed class DemoSession : IDisposable
    {
        /// <summary>Stores the settings.</summary>
        private Options settings = new Options { bUseOverrideFiles = true };
        /// <summary>Stores the audio gate.</summary>
        private readonly object audioGate = new object();
        /// <summary>Stores the audio.</summary>
        private AudioPlaybackBackend audio;
        /// <summary>Stores the audio timer.</summary>
        private Timer audioTimer;
        /// <summary>Gets the app.</summary>
        public clsMain App { get; private set; }
        /// <summary>Gets or sets the SDK game index used by this session: 0 for KotOR or 1 for KotOR II.</summary>
        public int GameIndex { get; set; }
        /// <summary>Gets or sets the gff.</summary>
        public clsGFF Gff { get; set; }
        /// <summary>Gets or sets the table.</summary>
        public DataTable Table { get; set; }
        /// <summary>Gets or sets the talk table.</summary>
        public clsDialogTlk TalkTable { get; set; }
        /// <summary>Gets or sets the maps.</summary>
        public MapInfo Maps { get; set; }
        /// <summary>Gets or sets the model.</summary>
        public ModelDocument Model { get; set; }
        /// <summary>Gets or sets the image.</summary>
        public clsImageSystem Image { get; set; }
        /// <summary>Gets or sets the walkmesh.</summary>
        public clsBWM Walkmesh { get; set; }
        /// <summary>Gets or sets the editor.</summary>
        public object Editor { get; set; }
        /// <summary>Gets or sets the plugins.</summary>
        public clsPluginManager Plugins { get; set; }
        /// <summary>Gets the variables.</summary>
        public Dictionary<string, object> Variables { get; private set; }

        /// <summary>Initializes a new instance of <c>DemoSession</c>.</summary>
        public DemoSession()
        {
            App = new clsMain();
            App.Initialize(settings); // Never loads or saves UserSettings.
            Variables = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Sets game directory.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Loads explicit SDK settings into this session, including custom installation resource paths.</summary>
        public void LoadGameSettings(int index, string path)
        {
            var options = UserSettings.LoadSettings(path);
            var replacement = new clsMain();
            try { replacement.Initialize(options, App.Context.Mods); replacement.GetGame(index).EnsureAvailable(); }
            catch { replacement.Dispose(); throw; }
            App.Dispose(); App = replacement; settings = options; GameIndex = index;
        }

        private void CheckOutputPath(string path)
        {
            if (settings.GameInstallations == null) return;
            foreach (var profile in settings.GameInstallations) GameInstallationService.EnsureWritableOutput(profile, path);
        }

        /// <summary>Writes a new output file, refusing to overwrite any existing file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="data">The data bytes.</param>
        public void SaveBytes(string path, byte[] data)
        {
            CheckOutputPath(path);
            using (FileStream stream = new FileStream(Path.GetFullPath(path),
                FileMode.CreateNew, FileAccess.Write, FileShare.None))
                stream.Write(data, 0, data.Length);
            TerminalOutput.Success("Saved: " + Path.GetFullPath(path));
        }

        /// <summary>Saves text.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="text">The text value.</param>
        public void SaveText(string path, string text)
        {
            SaveBytes(path, new UTF8Encoding(false).GetBytes(text));
        }

        // Some SDK exporters accept only a path. Generate next to the destination
        // and publish with File.Move, which also refuses an existing destination.
        /// <summary>Saves generated.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="generate">The generate callback.</param>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        internal void SaveGenerated(string path, Action<string> generate)
        {
            CheckOutputPath(path);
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

        /// <summary>Performs the use audio operation.</summary>
        /// <param name="action">The action callback.</param>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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
