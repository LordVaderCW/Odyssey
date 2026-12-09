// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Serializable installation settings. GameVersion uses SDK indices 0 (K1) and 1 (K2).</summary>
    [Serializable]
    public sealed class GameInstallationProfile
    {
        /// <summary>Stable identity used by hosts when selecting and saving this registration.</summary>
        public string Id { get; set; }
        /// <summary>User-visible name of this installation.</summary>
        public string DisplayName { get; set; }
        /// <summary>Target game index: 0 for K1, 1 for K2.</summary>
        public int GameVersion { get; set; }
        /// <summary>Descriptive distribution label; does not change resource decoding.</summary>
        public string Distribution { get; set; }
        /// <summary>Whether this registration supplies the default root for its target game.</summary>
        public bool IsDefault { get; set; }
        /// <summary>Absolute installation root. Resource paths may be absolute or relative to this root.</summary>
        public string DirectoryPath { get; set; }
        /// <summary>Game executable path; empty uses the conventional executable for the target game.</summary>
        public string ExecutablePath { get; set; }
        /// <summary>KEY file path; empty uses chitin.key.</summary>
        public string KeyFile { get; set; }
        /// <summary>BIF directory; KEY references starting with data are resolved against this directory.</summary>
        public string DataDirectory { get; set; }
        /// <summary>Dialog talk-table path; empty uses dialog.tlk.</summary>
        public string TalkTable { get; set; }
        /// <summary>Module archive directory; empty uses Modules.</summary>
        public string ModulesDirectory { get; set; }
        /// <summary>Loose override resource directory; empty uses Override.</summary>
        public string OverrideDirectory { get; set; }
        /// <summary>Texture archive directory; empty uses TexturePacks.</summary>
        public string TextureDirectory { get; set; }
        /// <summary>Lip-sync archive directory; empty uses lips.</summary>
        public string LipsDirectory { get; set; }
        /// <summary>Music directory; empty uses StreamMusic.</summary>
        public string MusicDirectory { get; set; }
        /// <summary>Voice directory; empty uses StreamWaves for K1 or StreamVoice for K2.</summary>
        public string VoiceDirectory { get; set; }
        /// <summary>Sound directory; empty uses StreamSounds.</summary>
        public string SoundsDirectory { get; set; }
        /// <summary>Movie directory; empty uses Movies.</summary>
        public string MoviesDirectory { get; set; }
        /// <summary>Save-game directory; empty uses saves.</summary>
        public string SaveGamesDirectory { get; set; }
        /// <summary>Launch working directory; empty uses the installation root.</summary>
        public string WorkingDirectory { get; set; }
        /// <summary>Arguments supplied to the configured executable by the host.</summary>
        public string LaunchArguments { get; set; }
        /// <summary>INI file to open or back up; empty uses the conventional game INI name.</summary>
        public string ConfigurationFile { get; set; }
        /// <summary>When enabled, hosts should guard writes with GameInstallationService.EnsureWritableOutput.</summary>
        public bool ProtectGameResources { get; set; }
        /// <summary>Requests installation validation when a host starts.</summary>
        public bool ValidateOnStartup { get; set; }
        /// <summary>Requests full installation validation before preparing a game launch.</summary>
        public bool ValidateBeforeLaunch { get; set; }
        /// <summary>Requests that a desktop host minimise its window after launch.</summary>
        public bool MinimiseOnLaunch { get; set; }
        /// <summary>Requests that a monitoring desktop host restore its window after game exit.</summary>
        public bool RestoreOnExit { get; set; }
        /// <summary>Requests process monitoring by a desktop host; the SDK does not own host windows.</summary>
        public bool MonitorGameProcess { get; set; }
        /// <summary>Creates a unique backup when the host opens the game configuration for editing.</summary>
        public bool BackupConfiguration { get; set; }

        /// <summary>Creates a registration with resource protection, validation, monitoring and backup enabled.</summary>
        public GameInstallationProfile()
        {
            Id = Guid.NewGuid().ToString("N"); Distribution = "Unknown";
            ProtectGameResources = ValidateOnStartup = ValidateBeforeLaunch = RestoreOnExit = MonitorGameProcess = BackupConfiguration = true;
        }

        /// <summary>Returns an independent copy of the scalar profile settings.</summary>
        public GameInstallationProfile Clone() { return (GameInstallationProfile)MemberwiseClone(); }

        /// <summary>Resolves a configured path, or its conventional relative default, against the installation root.</summary>
        public string Resolve(string path, string relativeDefault)
        {
            if (String.IsNullOrWhiteSpace(DirectoryPath)) return String.Empty;
            string value = String.IsNullOrWhiteSpace(path) ? relativeDefault : path;
            return Path.GetFullPath(Path.IsPathRooted(value) ? value : Path.Combine(DirectoryPath, value));
        }

        /// <summary>Restores conventional resource locations without changing launch or protection preferences.</summary>
        public void RestoreResourcePaths()
        {
            KeyFile = Resolve(null, "chitin.key"); DataDirectory = Resolve(null, "data");
            TalkTable = Resolve(null, "dialog.tlk"); ModulesDirectory = Resolve(null, "Modules");
            OverrideDirectory = Resolve(null, "Override"); TextureDirectory = Resolve(null, "TexturePacks");
            LipsDirectory = Resolve(null, "lips"); MusicDirectory = Resolve(null, "StreamMusic");
            VoiceDirectory = Resolve(null, GameVersion == 0 ? "StreamWaves" : "StreamVoice");
            SoundsDirectory = Resolve(null, "StreamSounds"); MoviesDirectory = Resolve(null, "Movies");
            SaveGamesDirectory = Resolve(null, "saves");
        }
    }
}
