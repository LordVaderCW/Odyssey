// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.SoundSystem.Resources
{
    /// <summary>Read-only sound name index using profile paths and optional local mod directories.</summary>
    /// <remarks>Local folders win over Override, voice, sounds, music and KEY archives, in that order.
    /// Presence is not proof of decodable audio. Problems lists directories/archives that could not be indexed.</remarks>
    public sealed class SoundResourceIndex
    {
        private sealed class Location { internal string Path; internal clsResourceCatalog.Entry Entry; internal SoundResourceSource Source; }
        private readonly Dictionary<string, Location> entries = new Dictionary<string, Location>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> problems = new List<string>();
        private readonly clsResourceCatalog catalog = new clsResourceCatalog();
        private int gameIndex = -1;
        /// <summary>Indexing failures; missing-resource conclusions are incomplete when this list is not empty.</summary>
        public ReadOnlyCollection<string> Problems { get { return problems.AsReadOnly(); } }
        /// <summary>Number of distinct audio names.</summary>
        public int Count { get { return entries.Count; } }
        /// <summary>Builds an index without loading audio data. Skips directory links and observes cancellation.</summary>
        public static SoundResourceIndex Load(OdysseyGameContext game, IEnumerable<string> localDirectories, CancellationToken cancel)
        {
            var result = new SoundResourceIndex(); if (game != null) result.gameIndex = game.Version;
            foreach (string path in localDirectories ?? new string[0]) result.AddDirectory(path, SoundResourceSource.ExternalFile, cancel);
            if (game != null && game.IsAvailable)
            {
                result.AddDirectory(game.OverridePath, SoundResourceSource.Override, cancel);
                result.AddDirectory(game.VoiceDirectory, game.Version == 0 ? SoundResourceSource.StreamWaves : SoundResourceSource.StreamVoice, cancel);
                result.AddDirectory(game.SoundsDirectory, SoundResourceSource.StreamSounds, cancel);
                result.AddDirectory(game.MusicDirectory, SoundResourceSource.StreamMusic, cancel);
                result.TryRead(game.KeyPath, () => { foreach (var entry in result.catalog.ReadKey(game)) { cancel.ThrowIfCancellationRequested(); result.Add(entry.FileName, new Location { Path = entry.ArchivePath, Entry = entry, Source = SoundResourceSource.BIFF }); } });
            }
            cancel.ThrowIfCancellationRequested(); return result;
        }
        private void Add(string name, Location location)
        { string extension = Path.GetExtension(name).ToLowerInvariant(); if (extension != ".wav" && extension != ".mp3" && extension != ".ogg") return; string key = Path.GetFileNameWithoutExtension(name); if (!entries.ContainsKey(key)) entries.Add(key, location); }
        private void AddDirectory(string path, SoundResourceSource source, CancellationToken cancel)
        {
            cancel.ThrowIfCancellationRequested(); if (String.IsNullOrWhiteSpace(path) || !Directory.Exists(path)) return;
            TryRead(path, () => {
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) return;
                foreach (string file in Directory.GetFiles(path).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)) { cancel.ThrowIfCancellationRequested(); Add(file, new Location { Path = file, Source = source }); }
                foreach (string child in Directory.GetDirectories(path).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)) AddDirectory(child, source, cancel);
            });
        }
        private void TryRead(string path, Action action)
        { try { action(); } catch (IOException e) { problems.Add(path + ": " + e.Message); } catch (UnauthorizedAccessException e) { problems.Add(path + ": " + e.Message); } catch (ArgumentException e) { problems.Add(path + ": " + e.Message); } }
        /// <summary>Whether a matching name was found, without decoding it.</summary>
        public bool Contains(string resRef) { return !String.IsNullOrWhiteSpace(resRef) && entries.ContainsKey(resRef); }
        /// <summary>Resolves and inspects the selected payload, including sounds stored in BIF archives.</summary>
        public clsSoundResource Resolve(string resRef)
        {
            Location location; if (!entries.TryGetValue(resRef ?? "", out location)) throw new FileNotFoundException("No audio named '" + resRef + "' was found in the indexed locations.");
            if (location.Entry == null) return new clsSoundResource(Path.GetFileName(location.Path), location.Path, location.Source, clsSoundFormatInspector.InspectSoundFile(location.Path), gameIndex);
            var entry = location.Entry.Offset < 0 ? catalog.FindBiff(location.Entry.ArchivePath, location.Entry.ResourceID) : location.Entry;
            using (var stream = File.OpenRead(entry.ArchivePath)) return new clsSoundResource(entry.FileName, entry.ArchivePath, location.Source, clsSoundFormatInspector.InspectSound(stream, entry.Offset, entry.Length), gameIndex);
        }
    }
}
