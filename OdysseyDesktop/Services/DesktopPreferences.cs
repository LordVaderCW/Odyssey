// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Resources;

namespace OdysseyDesktop.Services
{
    public sealed partial class DesktopSession
    {
        private SdkHostPreferences preferences;
        public event EventHandler PreferencesChanged;
        internal SdkHostPreferences CurrentPreferences => preferences;
        public SdkHostPreferences Preferences => HostPreferenceService.Clone(preferences);
        public string PreferencesPath => Path.Combine(Path.GetDirectoryName(SettingsPath),"host-preferences.xml");
        public string PreferencesLoadError { get; private set; }
        private void InitializePreferences()
        {
            try { preferences = HostPreferenceService.Load(PreferencesPath); DesktopPreferences.ValidateFonts(preferences); }
            catch (Exception error) { preferences = new SdkHostPreferences(); PreferencesLoadError = error.Message; }
            RecentProjects.MaximumEntries = preferences.RecentItemsLimit; GameIndex = preferences.DefaultGame; ConfigureResourceCache();
        }
        public void AcceptPreferences(SdkHostPreferences value)
        {
            DesktopPreferences.ValidateFonts(value); preferences = HostPreferenceService.Clone(value);
            RecentProjects.MaximumEntries = value.RecentItemsLimit; PreferencesLoadError = null; ConfigureResourceCache();
            PreferencesChanged?.Invoke(this,EventArgs.Empty);
        }
        private void ConfigureResourceCache() { if (preferences == null || App == null) return; App.Resources.Catalog.CachingEnabled = preferences.EnableResourceCache; App.Resources.Catalog.MaximumCachedCatalogs = preferences.ResourceCacheCatalogs; }
        public bool IsGamePath(string path) { string full = Path.GetFullPath(path); return GetInstallations().Any(p => full.StartsWith(Path.GetFullPath(p.DirectoryPath).TrimEnd('\\','/')+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)); }
        public void Log(string severity,string source,Exception exception,string message = null)
        {
            if (!preferences.EnableLogging) return;
            string[] levels = { "Debug","Information","Warning","Error" };
            if (Array.IndexOf(levels,severity) < Array.IndexOf(levels,preferences.LogLevel)) return;
            string directory = String.IsNullOrWhiteSpace(preferences.LogDirectory) ? Path.Combine(Path.GetDirectoryName(SettingsPath),"Logs") : preferences.LogDirectory;
            string path = Path.Combine(directory,"odyssey-desktop-"+DateTime.UtcNow.ToString("yyyyMMdd")+".log"); EnsureWritableOutput(path);
            for (string ancestor = Path.GetFullPath(path); !String.IsNullOrEmpty(ancestor); ancestor = Path.GetDirectoryName(ancestor)) if ((Directory.Exists(ancestor) || File.Exists(ancestor)) && (File.GetAttributes(ancestor)&FileAttributes.ReparsePoint) != 0) throw new IOException("Log paths must not traverse links.");
            Directory.CreateDirectory(directory);
            // Only this host's named log files are eligible for retention. Never follow junctions or clean other files.
            if ((File.GetAttributes(directory)&FileAttributes.ReparsePoint) != 0) throw new IOException("Log directory must not be a link.");
            foreach (string old in Directory.GetFiles(directory,"odyssey-desktop-????????.log").Take(366)) if ((File.GetAttributes(old)&FileAttributes.ReparsePoint) == 0 && File.GetLastWriteTimeUtc(old) < DateTime.UtcNow.AddDays(-preferences.LogRetentionDays)) File.Delete(old);
            string text = DateTime.UtcNow.ToString("o")+" ["+severity+"] "+source+": "+(message ?? "")+(exception == null ? "" : preferences.IncludeStackTraces ? exception.ToString() : exception.Message)+Environment.NewLine;
            if (text.Length > 16384) text = text.Substring(0,16384)+" [truncated]\r\n";
            if (!File.Exists(path) || new FileInfo(path).Length < 4*1024*1024) File.AppendAllText(path,text,new UTF8Encoding(false));
        }
    }
    public sealed class DesktopWindowBounds { public int X; public int Y; public int Width; public int Height; public bool Maximized; }
    public static class DesktopPreferences
    {
        public static Font ReadFont(string descriptor,Font fallback) => String.IsNullOrWhiteSpace(descriptor) ? (Font)fallback.Clone() : (Font)new FontConverter().ConvertFromInvariantString(descriptor);
        public static void ValidateFonts(SdkHostPreferences value) { value.Validate(); foreach (string descriptor in new[] { value.ApplicationFont,value.EditorFont,value.TerminalFont }) using (Font font = ReadFont(descriptor,SystemFonts.MessageBoxFont)) if (font.Size < 5 || font.Size > 72) throw new ArgumentException("Choose font sizes between 5 and 72 points."); }
        public static void Attach(Form form,DesktopSession session)
        {
            ResizeCoordinator.Attach(form);
            Font original = (Font)form.Font.Clone(), applied = null;
            Action apply = () => { var p = session.CurrentPreferences; var next = ReadFont(p.ApplicationFont,original); form.Font = next; applied?.Dispose(); applied = next; ApplyBackground(form,p.ApplicationTheme); };
            EventHandler changed = (sender,args) => apply(); session.PreferencesChanged += changed; apply();
            string path = Path.Combine(Path.GetDirectoryName(session.SettingsPath),"Windows",form.GetType().Name+".xml");
            form.Load += delegate { if (!session.CurrentPreferences.RememberWindowPositions || !File.Exists(path)) return; try { using (var reader = XmlReader.Create(path,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 4096 })) { var b = (DesktopWindowBounds)new XmlSerializer(typeof(DesktopWindowBounds)).Deserialize(reader); var area = Screen.FromRectangle(new Rectangle(b.X,b.Y,b.Width,b.Height)).WorkingArea; form.StartPosition = FormStartPosition.Manual; form.Bounds = new Rectangle(Math.Max(area.Left,Math.Min(b.X,area.Right-100)),Math.Max(area.Top,Math.Min(b.Y,area.Bottom-100)),Math.Max(form.MinimumSize.Width,Math.Min(Math.Max(100,b.Width),area.Width)),Math.Max(form.MinimumSize.Height,Math.Min(Math.Max(100,b.Height),area.Height))); if (b.Maximized) form.WindowState = FormWindowState.Maximized; } } catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.Message); } };
            form.FormClosed += delegate { if (!session.CurrentPreferences.RememberWindowPositions) return; try { var b = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds; using (var bytes = new MemoryStream()) { new XmlSerializer(typeof(DesktopWindowBounds)).Serialize(bytes,new DesktopWindowBounds { X = b.X,Y = b.Y,Width = b.Width,Height = b.Height,Maximized = form.WindowState == FormWindowState.Maximized }); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,bytes.ToArray(),true,false); } } catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.Message); } };
            form.Disposed += delegate { session.PreferencesChanged -= changed; applied?.Dispose(); original.Dispose(); };
        }
        private static void ApplyBackground(Control root,string theme)
        {
            // Editors and terminal text retain their semantic palettes.
            if (root is Form || root is Panel || root is GroupBox || root is TabPage || root is Label) { root.BackColor = theme == "Dark" ? Color.FromArgb(38,38,38) : theme == "Light" ? Color.WhiteSmoke : SystemColors.Control; root.ForeColor = theme == "Dark" ? Color.Gainsboro : SystemColors.ControlText; }
            foreach (Control child in root.Controls) ApplyBackground(child,theme);
        }
        public static void ConfigureTerminalInput(TextBox input,SdkHostPreferences preferences)
        { input.AutoCompleteMode = preferences.EnableCommandAutoComplete ? AutoCompleteMode.SuggestAppend : AutoCompleteMode.None; input.AutoCompleteSource = AutoCompleteSource.CustomSource; input.AutoCompleteCustomSource.Clear(); input.AutoCompleteCustomSource.AddRange(Odyssey.Classes.Global.Application.TerminalCommandCatalog.Names); }
    }
}
