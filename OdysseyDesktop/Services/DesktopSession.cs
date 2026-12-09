// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Linq;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModuleSystem;

namespace OdysseyDesktop.Services
{
    /// <summary>The main window owns this session; child forms borrow it and must not dispose it.</summary>
    public sealed partial class DesktopSession : IDisposable
    {
        public clsMain App { get; private set; }
        public int GameIndex { get; private set; }
        public clsProjectManager Project { get; private set; }
        public string SettingsPath { get; private set; }
        public RecentProjectHistory RecentProjects { get; private set; }
        public bool RememberCurrentProject { get; private set; }
        public event EventHandler Changed;
        public Func<bool> BeforeProjectChange { get; set; }
        public bool PrepareProjectChange() { return BeforeProjectChange == null || BeforeProjectChange(); }
        public DesktopSession(Options settings, string settingsPath, ModWorkspace workspace = null)
        {
            if (String.IsNullOrWhiteSpace(settingsPath)) throw new ArgumentException("Specify the desktop settings file path.", "settingsPath");
            SettingsPath = Path.GetFullPath(settingsPath);
            RecentProjects = new RecentProjectHistory(SettingsPath); RememberCurrentProject = true;
            App = new clsMain(); App.Initialize(settings, workspace ?? new ModWorkspace());
            GameIndex = -1; InitializePreferences();
        }
        public static DesktopSession LoadDefault()
        {
            string path = DefaultSettingsPath;
            return new DesktopSession(File.Exists(path) ? UserSettings.LoadSettings(path) : UserSettings.CreateDefaultSettings(), path);
        }
        public static string DefaultSettingsPath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OdysseyDesktop", "settings.xml"); } }
        public void SelectGame(int index)
        {
            if (index < -1 || index > 1) throw new ArgumentOutOfRangeException("index");
            GameIndex = index; Notify();
        }
        public void ConfigureGame(int index, string directory, bool persist)
        {
            var game = new OdysseyGameContext(index, directory); game.EnsureAvailable();
            Options settings;
            var serializer = new XmlSerializer(typeof(Options));
            using (var stream = new MemoryStream())
            { serializer.Serialize(stream, App.CurrentSettings); stream.Position = 0; settings = (Options)serializer.Deserialize(stream); }
            if (index == 0) settings.defaultKotORLocation = game.DirectoryPath; else settings.defaultKotORLocation2 = game.DirectoryPath;
            if (persist) UserSettings.SaveSettings(settings, SettingsPath);
            App.Initialize(settings, App.Context.Mods); GameIndex = index; Notify();
        }
        public Options CaptureSettings()
        {
            var serializer = new XmlSerializer(typeof(Options));
            using (var stream = new MemoryStream())
            { serializer.Serialize(stream, App.CurrentSettings); stream.Position = 0; return (Options)serializer.Deserialize(stream); }
        }
        public void SetProject(clsProjectManager project, bool remember = true)
        {
            var workspace = project == null ? null : project.ResolveModWorkspace();
            if (workspace != null) App.Initialize(CaptureSettings(), workspace);
            Project = project;
            RememberCurrentProject = remember;
            if (project != null && project.ProjectKotorVersionIndex >= 0) GameIndex = project.ProjectKotorVersionIndex;
            Notify();
        }
        public List<GameInstallationProfile> GetInstallations()
        {
            var profiles = (App.CurrentSettings.GameInstallations ?? new List<GameInstallationProfile>()).Where(p => p != null).Select(p => p.Clone()).ToList();
            for (int game = 0; game < 2; game++)
            {
                string root = App.GetGame(game).DirectoryPath;
                if (root.Length == 0 || profiles.Any(p => p.GameVersion == game && String.Equals(p.DirectoryPath, root, StringComparison.OrdinalIgnoreCase))) continue;
                var profile = GameInstallationService.Create(game, root);
                profile.IsDefault = true; profiles.Add(profile);
            }
            return profiles;
        }

        public void ApplyInstallations(IEnumerable<GameInstallationProfile> installations, int selectedGame)
        {
            var profiles = installations.Select(p => p.Clone()).ToList();
            foreach (var profile in profiles) GameInstallationService.CheckConfiguration(profile);
            if (profiles.Select(p => p.Id).Distinct().Count() != profiles.Count) throw new ArgumentException("Each installation must have a distinct ID.");
            Options settings;
            var serializer = new XmlSerializer(typeof(Options));
            using (var stream = new MemoryStream())
            { serializer.Serialize(stream, App.CurrentSettings); stream.Position = 0; settings = (Options)serializer.Deserialize(stream); }
            settings.GameInstallations = profiles;
            for (int game = 0; game < 2; game++)
            {
                var selected = profiles.FirstOrDefault(p => p.GameVersion == game && p.IsDefault) ?? profiles.FirstOrDefault(p => p.GameVersion == game);
                foreach (var profile in profiles.Where(p => p.GameVersion == game)) profile.IsDefault = ReferenceEquals(selected, profile);
                string path = selected == null ? "" : Path.GetFullPath(selected.DirectoryPath);
                if (game == 0) settings.defaultKotORLocation = path; else settings.defaultKotORLocation2 = path;
            }
            var context = new OdysseyContext(settings, App.Context.Mods); // Validate context construction before persisting anything.
            UserSettings.SaveSettings(settings, SettingsPath);
            App.Initialize(settings, context.Mods);
            GameIndex = selectedGame >= 0 && selectedGame <= 1 ? selectedGame : -1;
            Notify();
        }

        public void EnsureWritableOutput(string path)
        {
            foreach (var profile in GetInstallations()) GameInstallationService.EnsureWritableOutput(profile, path);
            if (Project != null && Project.IsReadOnly)
            {
                string output = Path.GetFullPath(path);
                string linked = String.IsNullOrWhiteSpace(Project.Project.ModManifestPath) ? null : Path.GetDirectoryName(Path.GetFullPath(Path.Combine(Project.ProjectDirectory, Project.Project.ModManifestPath)));
                if (String.Equals(output, Project.ProjectFilePath, StringComparison.OrdinalIgnoreCase) ||
                    (linked != null && (String.Equals(output, linked, StringComparison.OrdinalIgnoreCase) || output.StartsWith(linked.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))))
                    throw new InvalidOperationException("This project is open read-only. Choose an output outside its mod directory.");
            }
        }
        public void Notify() { ConfigureResourceCache(); var handler = Changed; if (handler != null) handler(this, EventArgs.Empty); }
        public void Dispose() { App.Dispose(); Changed = null; PreferencesChanged = null; BeforeProjectChange = null; }
    }

    public interface IDesktopSessionForm { void BindSession(DesktopSession session); }
    public enum DocumentCommand { Save, SaveAs, Undo, Redo, Cut, Copy, Paste, Delete }
    public interface IDesktopDocument : IDesktopSessionForm
    {
        bool CanExecute(DocumentCommand command);
        /// <summary>Returns false when the user cancels the operation; failures should throw.</summary>
        bool Execute(DocumentCommand command);
        event EventHandler CommandsChanged;
    }
    /// <summary>A resource editor whose Save command can commit to an owning module. Save As remains an external export.</summary>
    public interface IContainerDocument : IDesktopDocument
    {
        Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
    }
}
