// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModuleSystem;
using OdysseyDesktop;
using OdysseyDesktop.Services;

internal static class FileAssociationOpen
{
    private static int checks;
    private static void Check(bool condition, string message)
    { if (!condition) throw new Exception(message); checks++; Console.WriteLine("PASS " + message); }

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Application.EnableVisualStyles();
            string root = Path.Combine(Path.GetFullPath(args[0]), Guid.NewGuid().ToString("N"));
            var workspace = new ModWorkspace(Path.Combine(root, "Game"));
            var project = ProjectTemplateService.Create(ProjectTemplateService.Plan(workspace, "empty", 0, "Test Author", "Project With Spaces", true, true));
            Check(Path.GetExtension(project.ProjectFilePath) == ".odsk", "New Desktop project uses .odsk");
            byte[] original = File.ReadAllBytes(project.ProjectFilePath);
            using (var session = new DesktopSession(new Options(), Path.Combine(root, "settings.xml"), workspace))
            using (var form = new OdysseyMainForm(session))
            {
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var prefs = (SdkHostPreferences)typeof(DesktopSession).GetProperty("CurrentPreferences", flags).GetValue(session, null);
                prefs.StartupAction = 2;
                prefs.IndexResourcesOnStartup = false;
                prefs.ValidateInstallations = false;
                prefs.RunStartupDiagnostics = false;
                typeof(OdysseyMainForm).GetProperty("StartupProjectPath", flags).SetValue(form, project.ProjectFilePath, null);
                ((Task)typeof(OdysseyMainForm).GetMethod("StartupAsync", flags).Invoke(form, null)).GetAwaiter().GetResult();
                Check(session.Project.ProjectFilePath == project.ProjectFilePath, "Associated project opens instead of startup dialog");
                Check(session.App.Context.Mods.RootDirectory == workspace.RootDirectory, "Associated project restores workspace");
                Check(session.RecentProjects.Read().Count == 1, "Associated project recorded in history");
                var loaded = session.Project;
                bool rejected = false;
                try { form.OpenProjectFile(Path.Combine(root, "missing.odsk")); } catch (FileNotFoundException) { rejected = true; }
                Check(rejected && Object.ReferenceEquals(loaded, session.Project), "Missing file preserves active project");
                string legacy = Path.Combine(project.ProjectDirectory, "legacy.odproj");
                File.WriteAllBytes(legacy, original);
                session.BeforeProjectChange = () => false;
                form.OpenProjectFile(legacy);
                Check(Object.ReferenceEquals(loaded, session.Project), "Cancelled project switch preserves active project");
                session.BeforeProjectChange = () => true;
                form.OpenProjectFile(legacy);
                Check(session.Project.ProjectFilePath == legacy, "Legacy Desktop projects still open");
                Check(Convert.ToBase64String(original) == Convert.ToBase64String(File.ReadAllBytes(project.ProjectFilePath)), "Opening preserves project contents");
            }
            Console.WriteLine("PASS " + checks + " Desktop file association checks");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
