// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Xml;
using Microsoft.Win32;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Installation registration, read-only validation, discovery and output protection for SDK hosts.</summary>
    public static class GameInstallationService
    {
        /// <summary>Creates a profile with conventional paths for the selected game, without accessing or changing files.</summary>
        public static GameInstallationProfile Create(int gameVersion, string directory)
        {
            var game = new OdysseyGameContext(gameVersion, directory);
            var profile = new GameInstallationProfile { GameVersion = gameVersion, DirectoryPath = game.DirectoryPath, DisplayName = game.GameName };
            profile.RestoreResourcePaths();
            profile.ExecutablePath = profile.Resolve(null, gameVersion == 0 ? "swkotor.exe" : "swkotor2.exe");
            profile.WorkingDirectory = profile.Resolve(null, ".");
            profile.ConfigurationFile = profile.Resolve(null, gameVersion == 0 ? "swkotor.ini" : "swkotor2.ini");
            return profile;
        }

        /// <summary>Checks registration syntax; an offline installation may be registered and validated later.</summary>
        public static void CheckConfiguration(GameInstallationProfile profile)
        {
            if (profile == null) throw new ArgumentNullException("profile");
            if (profile.GameVersion < 0 || profile.GameVersion > 1) throw new ArgumentException("Select K1 or K2 for the installation.");
            if (String.IsNullOrWhiteSpace(profile.DisplayName)) throw new ArgumentException("Enter a display name for the installation.");
            if (String.IsNullOrWhiteSpace(profile.DirectoryPath) || !Path.IsPathRooted(profile.DirectoryPath))
                throw new ArgumentException("Enter an absolute installation directory.");
            foreach (var property in typeof(GameInstallationProfile).GetProperties().Where(p => p.PropertyType == typeof(string)))
            {
                if (property.Name == "Id" || property.Name == "DisplayName" || property.Name == "Distribution" || property.Name == "LaunchArguments") continue;
                string path = (string)property.GetValue(profile, null);
                if (!String.IsNullOrEmpty(path)) profile.Resolve(path, ".");
            }
        }

        /// <summary>Checks paths and, optionally, the KEY catalog and referenced BIF files. Never modifies the installation.</summary>
        public static DiagnosticReport Validate(GameInstallationProfile profile, bool inspectCatalog)
        {
            var report = new DiagnosticReport();
            try { CheckConfiguration(profile); }
            catch (ArgumentException error) { report.Errors.Add(error.Message); return report; }
            var game = new OdysseyGameContext(profile.GameVersion, profile.DirectoryPath, profile);
            CheckPath(report, "Installation directory", game.DirectoryPath, false, true);
            CheckPath(report, "Game executable", game.ExecutablePath, true, true);
            CheckPath(report, "KEY file", game.KeyPath, true, true);
            CheckPath(report, "Talk table", game.DialogTlkPath, true, true);
            CheckPath(report, "Working directory", game.WorkingDirectory, false, true);
            var folders = new[] {
                new[] { "BIF / Data", game.DataDirectory }, new[] { "Modules", game.ModulesPath }, new[] { "Override", game.OverridePath },
                new[] { "Texture packs", game.TextureDirectory }, new[] { "Lip sync", game.LipsDirectory }, new[] { "Music", game.MusicDirectory },
                new[] { "Voice", game.VoiceDirectory }, new[] { "Sounds", game.SoundsDirectory }, new[] { "Movies", game.MoviesDirectory }, new[] { "Save games", game.SaveGamesDirectory }
            };
            foreach (string[] folder in folders) CheckPath(report, folder[0], folder[1], false, false);
            if (inspectCatalog && File.Exists(game.KeyPath))
            {
                try
                {
                    var entries = new clsResourceCatalog().ReadKey(game);
                    report.Checks.Add("KEY catalog: " + entries.Length + " resource entries read successfully.");
                    foreach (string path in entries.Select(e => e.ArchivePath).Distinct(StringComparer.OrdinalIgnoreCase))
                        CheckPath(report, "Referenced BIF", path, true, true);
                }
                catch (IOException error) { report.Errors.Add("KEY catalog: " + error.Message); }
                catch (InvalidDataException error) { report.Errors.Add("KEY catalog: " + error.Message); }
                catch (UnauthorizedAccessException error) { report.Errors.Add("KEY catalog: " + error.Message); }
                catch (OverflowException error) { report.Errors.Add("KEY catalog contains an invalid resource count: " + error.Message); }
                catch (ArgumentException error) { report.Errors.Add("KEY catalog contains an invalid resource path: " + error.Message); }
            }
            report.Notes.Add("These checks verify paths and resource indexes, not whether the game or a mod runs without crashing.");
            return report;
        }

        private static void CheckPath(DiagnosticReport report, string label, string path, bool file, bool required)
        {
            if (file ? File.Exists(path) : Directory.Exists(path)) report.Checks.Add(label + ": " + path);
            else (required ? report.Errors : report.Warnings).Add(label + " was not found: " + path + (required ? ". Choose the correct location." : ". This folder may be absent until that content is installed or created."));
        }

        /// <summary>Saves a validation report as TXT, CSV or XML, replacing an existing file only when requested.</summary>
        public static void SaveValidationReport(DiagnosticReport report, string path, bool overwrite)
        {
            if (report == null) throw new ArgumentNullException("report");
            path = Path.GetFullPath(path);
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension != ".txt" && extension != ".csv" && extension != ".xml") throw new ArgumentException("Choose a TXT, CSV or XML report filename.", "path");
            if (!overwrite && File.Exists(path)) throw new IOException("The report destination already exists: " + path);
            string temporary = Path.Combine(Path.GetDirectoryName(path), ".odyssey-report-" + Guid.NewGuid().ToString("N"));
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    if (extension == ".xml")
                    {
                        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
                        {
                            writer.WriteStartElement("OdysseyInstallationValidation"); writer.WriteAttributeString("version", "1");
                            foreach (var row in ReportRows(report))
                            { writer.WriteStartElement("Finding"); writer.WriteAttributeString("severity", row.Key); writer.WriteString(row.Value); writer.WriteEndElement(); }
                            writer.WriteEndElement();
                        }
                    }
                    else
                    {
                        using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                        {
                            writer.WriteLine(extension == ".csv" ? "Severity,Message" : "Odyssey installation validation");
                            foreach (var row in ReportRows(report))
                                writer.WriteLine(extension == ".csv" ? "\"" + row.Key + "\",\"" + (row.Value ?? "").Replace("\"", "\"\"") + "\"" : row.Key + ": " + row.Value);
                        }
                    }
                }
                if (overwrite && File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        private static IEnumerable<KeyValuePair<string, string>> ReportRows(DiagnosticReport report)
        {
            foreach (string message in report.Checks) yield return new KeyValuePair<string, string>("Passed", message);
            foreach (string message in report.Warnings) yield return new KeyValuePair<string, string>("Warning", message);
            foreach (string message in report.Errors) yield return new KeyValuePair<string, string>("Error", message);
            foreach (string message in report.Notes) yield return new KeyValuePair<string, string>("Information", message);
            foreach (string message in report.SkippedChecks) yield return new KeyValuePair<string, string>("Not checked", message);
        }

        /// <summary>Guards host write operations when the profile's protection option is enabled.</summary>
        public static void EnsureWritableOutput(GameInstallationProfile profile, string destination)
        {
            if (profile == null || !profile.ProtectGameResources) return;
            string full = Path.GetFullPath(destination);
            foreach (var property in typeof(GameInstallationProfile).GetProperties().Where(p => p.PropertyType == typeof(string)))
            {
                string name = property.Name;
                if (name == "WorkingDirectory") continue;
                if (name != "DirectoryPath" && name != "KeyFile" && name != "TalkTable" && !name.EndsWith("Directory", StringComparison.Ordinal)) continue;
                string configured = (string)property.GetValue(profile, null);
                if (String.IsNullOrWhiteSpace(configured)) continue;
                string path = profile.Resolve(configured, ".").TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (String.Equals(full, path, StringComparison.OrdinalIgnoreCase) || full.StartsWith(path + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("This destination belongs to a protected game installation. Save SDK-developed assets in the Game workspace or another export directory.");
            }
        }

        /// <summary>Creates a uniquely named backup beside the game's configuration file when enabled; returns its path or null.</summary>
        public static string BackupConfiguration(GameInstallationProfile profile)
        {
            CheckConfiguration(profile);
            string path = profile.Resolve(profile.ConfigurationFile, profile.GameVersion == 0 ? "swkotor.ini" : "swkotor2.ini");
            if (!File.Exists(path)) throw new FileNotFoundException("The game configuration file was not found.", path);
            if (!profile.BackupConfiguration) return null;
            string backup = path + ".odyssey-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".bak";
            File.Copy(path, backup, false);
            return backup;
        }

        /// <summary>Finds installed games in supplied roots, known registry entries and Steam libraries. Does not scan whole drives.</summary>
        public static List<GameInstallationProfile> Discover(IEnumerable<string> additionalDirectories)
        {
            var candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (additionalDirectories != null) foreach (string path in additionalDirectories) if (!String.IsNullOrWhiteSpace(path)) candidates.Add(path);
            var steamRoots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
            if (!String.IsNullOrWhiteSpace(steam)) steamRoots.Add(steam);
            steamRoots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"));
            foreach (string root in steamRoots.ToArray())
            {
                string libraries = Path.Combine(root, "steamapps", "libraryfolders.vdf");
                if (!File.Exists(libraries)) continue;
                foreach (Match match in Regex.Matches(File.ReadAllText(libraries), "\"path\"\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase))
                    steamRoots.Add(match.Groups[1].Value.Replace("\\\\", "\\"));
            }
            foreach (string root in steamRoots)
            {
                string common = Path.Combine(root, "steamapps", "common");
                if (Directory.Exists(common)) foreach (string path in Directory.GetDirectories(common)) candidates.Add(path);
            }
            foreach (RegistryView view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
                using (var registry = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (var uninstall = registry.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall"))
                    if (uninstall != null) foreach (string name in uninstall.GetSubKeyNames())
                        using (var key = uninstall.OpenSubKey(name))
                        {
                            string label = key == null ? null : key.GetValue("DisplayName") as string;
                            if (label == null || label.IndexOf("Knights of the Old Republic", StringComparison.OrdinalIgnoreCase) < 0) continue;
                            string path = key.GetValue("InstallLocation") as string;
                            if (!String.IsNullOrWhiteSpace(path)) candidates.Add(path);
                        }
            var found = new List<GameInstallationProfile>();
            foreach (string path in candidates)
                for (int game = 0; game < 2; game++)
                    if (File.Exists(Path.Combine(path, "chitin.key")) && File.Exists(Path.Combine(path, game == 0 ? "swkotor.exe" : "swkotor2.exe")))
                    {
                        var profile = Create(game, path);
                        if (path.IndexOf("steamapps", StringComparison.OrdinalIgnoreCase) >= 0) profile.Distribution = "Steam";
                        found.Add(profile);
                    }
            return found.GroupBy(p => p.GameVersion + ":" + p.DirectoryPath, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
        }
    }
}
