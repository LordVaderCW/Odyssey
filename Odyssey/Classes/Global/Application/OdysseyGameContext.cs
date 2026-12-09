// Odyssey SDK: OdysseyGameContext.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using Odyssey.Classes.Global.Settings;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Describes a configured game installation and its standard resource locations.</summary>
    public sealed class OdysseyGameContext
    {
        private readonly GameInstallationProfile profile;
        /// <summary>Initializes a new instance of <c>OdysseyGameContext</c>.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="directory">The directory value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: version.</exception>
        public OdysseyGameContext(
            int version,
            string directory)
            : this(version, directory, null)
        {
        }

        /// <summary>Captures a profile snapshot, including custom resource and launch paths.</summary>
        public OdysseyGameContext(int version, string directory, GameInstallationProfile installation)
        {
            if (version != 0 && version != 1)
            {
                throw new ArgumentOutOfRangeException("version");
            }

            Version = version;

            DirectoryPath = String.IsNullOrWhiteSpace(directory)
                ? String.Empty
                : Path.GetFullPath(directory);
            if (installation != null)
            {
                if (installation.GameVersion != version) throw new ArgumentException("The installation profile targets a different game.", "installation");
                profile = installation.Clone(); profile.DirectoryPath = DirectoryPath;
            }
        }

        /// <summary>Returns a copy of the captured profile, or null for legacy root-only configuration.</summary>
        public GameInstallationProfile Configuration { get { return profile == null ? null : profile.Clone(); } }
        /// <summary>Gets the resolved DataDirectory from the captured profile or conventional installation layout.</summary>
        public string DataDirectory { get { return Resolve(profile == null ? null : profile.DataDirectory, "data"); } }
        /// <summary>Gets the resolved TextureDirectory from the captured profile or conventional installation layout.</summary>
        public string TextureDirectory { get { return Resolve(profile == null ? null : profile.TextureDirectory, "TexturePacks"); } }
        /// <summary>Gets the resolved LipsDirectory from the captured profile or conventional installation layout.</summary>
        public string LipsDirectory { get { return Resolve(profile == null ? null : profile.LipsDirectory, "lips"); } }
        /// <summary>Gets the resolved MusicDirectory from the captured profile or conventional installation layout.</summary>
        public string MusicDirectory { get { return Resolve(profile == null ? null : profile.MusicDirectory, "StreamMusic"); } }
        /// <summary>Gets the resolved VoiceDirectory from the captured profile or conventional installation layout.</summary>
        public string VoiceDirectory { get { return Resolve(profile == null ? null : profile.VoiceDirectory, Version == 0 ? "StreamWaves" : "StreamVoice"); } }
        /// <summary>Gets the resolved SoundsDirectory from the captured profile or conventional installation layout.</summary>
        public string SoundsDirectory { get { return Resolve(profile == null ? null : profile.SoundsDirectory, "StreamSounds"); } }
        /// <summary>Gets the resolved MoviesDirectory from the captured profile or conventional installation layout.</summary>
        public string MoviesDirectory { get { return Resolve(profile == null ? null : profile.MoviesDirectory, "Movies"); } }
        /// <summary>Gets the resolved SaveGamesDirectory from the captured profile or conventional installation layout.</summary>
        public string SaveGamesDirectory { get { return Resolve(profile == null ? null : profile.SaveGamesDirectory, "saves"); } }
        /// <summary>Gets the resolved ExecutablePath from the captured profile or conventional installation layout.</summary>
        public string ExecutablePath { get { return Resolve(profile == null ? null : profile.ExecutablePath, Version == 0 ? "swkotor.exe" : "swkotor2.exe"); } }
        /// <summary>Gets the resolved WorkingDirectory from the captured profile or conventional installation layout.</summary>
        public string WorkingDirectory { get { return Resolve(profile == null ? null : profile.WorkingDirectory, "."); } }
        /// <summary>Gets the captured launch arguments, or an empty string.</summary>
        public string LaunchArguments { get { return profile == null ? String.Empty : profile.LaunchArguments ?? String.Empty; } }
        private string Resolve(string path, string fallback)
        {
            if (DirectoryPath.Length == 0) return String.Empty;
            string value = String.IsNullOrWhiteSpace(path) ? fallback : path;
            return Path.GetFullPath(Path.IsPathRooted(value) ? value : Path.Combine(DirectoryPath, value));
        }

        /// <summary>Resolves KEY BIF references, mapping the conventional data prefix to a configured data directory.</summary>
        public string ResolveBifPath(string relativePath)
        {
            string name = relativePath.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
            string root = DirectoryPath;
            if (profile != null && !String.Equals(DataDirectory, Resolve(null, "data"), StringComparison.OrdinalIgnoreCase) &&
                name.StartsWith("data" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            { root = DataDirectory; name = name.Substring(5); }
            root = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(Path.Combine(root, name));
            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("BIF path escapes its configured resource directory.");
            return full;
        }

        /// <summary>Gets the SDK game index: 0 for KotOR or 1 for KotOR II.</summary>
        public int Version
        {
            get;
            private set;
        }

        /// <summary>Gets the full configured game directory, or an empty string when no directory was supplied.</summary>
        public string DirectoryPath
        {
            get;
            private set;
        }

        /// <summary>Gets the game name.</summary>
        public string GameName
        {
            get
            {
                return Version == 0
                    ? "KotOR I"
                    : "KotOR II: TSL";
            }
        }

        /// <summary>Gets the key path.</summary>
        public string KeyPath
        {
            get
            {
                return Resolve(profile == null ? null : profile.KeyFile, "chitin.key");
            }
        }

        /// <summary>Gets the dialog tlk path.</summary>
        public string DialogTlkPath
        {
            get
            {
                return Resolve(profile == null ? null : profile.TalkTable, "dialog.tlk");
            }
        }

        /// <summary>Gets the override path.</summary>
        public string OverridePath
        {
            get
            {
                return Resolve(profile == null ? null : profile.OverrideDirectory, "override");
            }
        }

        /// <summary>Gets the modules path.</summary>
        public string ModulesPath
        {
            get
            {
                return Resolve(profile == null ? null : profile.ModulesDirectory, "modules");
            }
        }

        /// <summary>Gets whether the configured installation has a chitin.key file.</summary>
        /// <remarks>This is an availability check, not validation of every archive or game file.</remarks>
        public bool IsAvailable
        {
            get
            {
                return DirectoryPath.Length != 0 &&
                       File.Exists(KeyPath);
            }
        }

        /// <summary>Combines the current object.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>DirectoryPath.Length == 0 ? String.Empty : Path.Combine(DirectoryPath, name)</c>.</returns>
        private string Combine(string name)
        {
            return DirectoryPath.Length == 0
                ? String.Empty
                : Path.Combine(DirectoryPath, name);
        }

        /// <summary>Throws DirectoryNotFoundException when the configured game is unavailable.</summary>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void EnsureAvailable()
        {
            if (!IsAvailable)
            {
                throw new DirectoryNotFoundException(
                    "Game installation unavailable: " + GameName);
            }
        }
    }
}
