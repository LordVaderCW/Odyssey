// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ScriptSystem;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyToolsOptionsForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private byte[] original,originalCompiler,originalPalette;
        private TerminalPalette palette;
        private bool rendering,paletteChanged,dirty;
        public SdkHostPreferences Draft { get; private set; }
        public Action OpenDiagnostics { get; set; }
        public string ThemePath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TerminalTheme.xml");
        private string CompilerPath => Path.Combine(Path.GetDirectoryName(session.SettingsPath),"script-compiler.xml");
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            categories.Items.AddRange(new object[] { "General","Appearance","Startup","Projects","Resources","Editors","Compiler","Compiler command","Terminal","Diagnostics","SDK / MCP status" }); categories.SelectedIndexChanged += delegate { ShowCategory(); };
            foreach (var role in Enum.GetValues(typeof(TerminalColorRole))) cboRole.Items.Add(role); foreach (var color in Enum.GetValues(typeof(ConsoleColor))) cboColor.Items.Add(color);
            cboRole.SelectedIndexChanged += delegate { if (palette == null) return; rendering = true; cboColor.SelectedItem = palette[(TerminalColorRole)cboRole.SelectedItem]; rendering = false; };
            cboColor.SelectedIndexChanged += delegate { if (rendering || palette == null || cboRole.SelectedItem == null) return; palette = palette.WithColor((TerminalColorRole)cboRole.SelectedItem,(ConsoleColor)cboColor.SelectedItem); paletteChanged = dirty = true; };
            properties.PropertyValueChanged += delegate { dirty = true; };
            btnApply.Click += delegate { Run(ApplyPreferences); }; btnOK.Click += delegate { Run(() => { ApplyPreferences(); DialogResult = DialogResult.OK; Close(); }); }; btnCancel.Click += delegate { dirty = false; DialogResult = DialogResult.Cancel; Close(); };
            btnReload.Click += delegate { Run(Reload); }; btnDefaults.Click += delegate { Draft = new SdkHostPreferences(); dirty = true; ShowCategory(); Status("Default preferences prepared. Apply saves them; the separately configured compiler and terminal colours are retained."); };
            btnImport.Click += delegate { using (var dialog = new OpenFileDialog { Filter = "Host preferences (*.xml)|*.xml" }) if (dialog.ShowDialog(this) == DialogResult.OK) Run(() => Import(dialog.FileName)); };
            btnExport.Click += delegate { using (var dialog = new SaveFileDialog { Filter = "Host preferences (*.xml)|*.xml",FileName = "odyssey-preferences.xml" }) if (dialog.ShowDialog(this) == DialogResult.OK) Run(() => Export(dialog.FileName)); };
            btnCache.Click += delegate { session?.App.Resources.ClearCache(); Status("Cleared the shared SDK catalogue cache. Already displayed resource lists remain available; Refresh rebuilds those lists."); };
            btnInspect.Click += delegate { if (OpenDiagnostics != null) OpenDiagnostics(); else if (session != null) { var form = new OdysseySDKDiagnosticsForm(); form.BindSession(session); form.Show(this); } };
            btnBrowse.Click += delegate { Run(BrowseSelected); }; btnFont.Click += delegate { Run(ChooseFont); };
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (dirty && DialogResult != DialogResult.OK && DialogResult != DialogResult.Cancel && MessageBox.Show(this,"Discard unapplied preferences?","Options",MessageBoxButtons.YesNo,MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true; };
            categories.SelectedIndex = 0;
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException(nameof(value)); Reload(); }
        private static byte[] CaptureFile(string path) { if (!File.Exists(path)) return null; if (new FileInfo(path).Length > 1048576) throw new InvalidDataException("Configuration exceeds 1 MiB: "+path); return File.ReadAllBytes(path); }
        public void Reload()
        {
            original = CaptureFile(session.PreferencesPath); originalCompiler = CaptureFile(CompilerPath); originalPalette = CaptureFile(ThemePath);
            string issue = null;
            try { Draft = original == null ? new SdkHostPreferences() : HostPreferenceService.Parse(original); } catch (Exception e) { Draft = new SdkHostPreferences(); issue = "Preference XML is invalid and preserved; defaults are shown. "+e.Message; }
            try { if (originalCompiler != null) using (var stream = new MemoryStream(originalCompiler,false)) using (var reader = System.Xml.XmlReader.Create(stream,new System.Xml.XmlReaderSettings { DtdProcessing = System.Xml.DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 1048576 })) Draft.Compiler = (ScriptCompilerProfile)new XmlSerializer(typeof(ScriptCompilerProfile)).Deserialize(reader); } catch (Exception e) { Draft.Compiler = null; issue = "Compiler XML is invalid and preserved. Configure a compiler draft to replace it. "+e.Message; }
            try { palette = TerminalPalette.Load(ThemePath); } catch (Exception e) { palette = new TerminalPalette(); issue = "Terminal colour XML is invalid and preserved; change a colour to replace it with a valid palette. "+e.Message; } dirty = paletteChanged = false; cboRole.SelectedIndex = 0; ShowCategory();
            Status(issue ?? "Loaded preferences. Apply affects appearance and terminal limits now; document defaults take effect in newly opened windows.");
        }
        public void ApplyPreferences()
        {
            if (session == null) throw new InvalidOperationException("Bind an SDK session first."); properties.Refresh(); DesktopPreferences.ValidateFonts(Draft);
            if (Draft.Compiler != null && !String.IsNullOrWhiteSpace(Draft.Compiler.Executable)) Draft.Compiler.Validate(Draft.EnableCompilerOptimisation,Draft.GenerateDebugInformation);
            var plan = HostPreferenceService.PrepareSave(Draft,session.PreferencesPath,original,session.EnsureWritableOutput);
            if (Draft.Compiler != null) using (var bytes = new MemoryStream()) { new XmlSerializer(typeof(ScriptCompilerProfile)).Serialize(bytes,Draft.Compiler); plan.AddConfiguration(CompilerPath,bytes.ToArray(),originalCompiler); }
            if (paletteChanged) plan.AddConfiguration(ThemePath,palette.Serialize(),originalPalette);
            plan.Apply(CancellationToken.None); session.AcceptPreferences(Draft); Reload(); Status("Preferences saved and applied. Replacements have backups. Resource browser inclusion changes take effect on Refresh.");
        }
        public void Import(string path) { if (!File.Exists(path)) throw new FileNotFoundException("Preference XML not found.",path); var imported = HostPreferenceService.Load(path); DesktopPreferences.ValidateFonts(imported); Draft = imported; dirty = true; ShowCategory(); Status("Imported a draft. No setting or compiler command has been applied or executed."); }
        public void Export(string path)
        {
            string full = Path.GetFullPath(path); if (new[] { session.PreferencesPath,session.SettingsPath,CompilerPath,ThemePath }.Any(p => full.Equals(Path.GetFullPath(p),StringComparison.OrdinalIgnoreCase))) throw new IOException("Choose a separate export file. Use Apply to change live configuration.");
            DesktopPreferences.ValidateFonts(Draft); session.EnsureWritableOutput(full); ResourceFileWriter.Write(full,HostPreferenceService.Serialize(Draft),true,true); Status("Exported the current draft without applying it.");
        }
        private void ShowCategory()
        {
            if (Draft == null) { properties.SelectedObject = null; return; }
            string selected = Convert.ToString(categories.SelectedItem);
            if (selected == "Compiler command") { if (Draft.Compiler == null) Draft.Compiler = new ScriptCompilerProfile(); properties.SelectedObject = Draft.Compiler; }
            else if (selected == "SDK / MCP status") properties.SelectedObject = new HostServices();
            else properties.SelectedObject = new CategoryView(Draft,selected);
        }
        private void BrowseSelected()
        {
            var property = properties.SelectedGridItem?.PropertyDescriptor; if (property == null || property.PropertyType != typeof(string) || !(property.Name.EndsWith("Directory",StringComparison.Ordinal) || property.Name == "Executable")) throw new InvalidOperationException("Select a directory or compiler Executable property first.");
            object owner = properties.SelectedObject is CategoryView ? (object)Draft : Draft.Compiler;
            if (property.Name == "Executable") { using (var dialog = new OpenFileDialog { Filter = "Executable (*.exe)|*.exe" }) if (dialog.ShowDialog(this) == DialogResult.OK) property.SetValue(owner,dialog.FileName); }
            else using (var dialog = new FolderBrowserDialog()) if (dialog.ShowDialog(this) == DialogResult.OK) property.SetValue(owner,dialog.SelectedPath);
            dirty = true; properties.Refresh();
        }
        private void ChooseFont()
        {
            var property = properties.SelectedGridItem?.PropertyDescriptor; if (property == null || !property.Name.EndsWith("Font",StringComparison.Ordinal)) throw new InvalidOperationException("Select Application Font, Editor Font or Terminal Font first.");
            using (var font = DesktopPreferences.ReadFont((string)property.GetValue(Draft),Font)) using (var dialog = new FontDialog { Font = font,MinSize = 5,MaxSize = 72 }) if (dialog.ShowDialog(this) == DialogResult.OK) { property.SetValue(Draft,new FontConverter().ConvertToInvariantString(dialog.Font)); dirty = true; properties.Refresh(); }
        }
        private void Run(Action action) { try { action(); } catch (Exception e) { Status(e.Message); } }
        private void Status(string text) { status.Text = text; }
        private sealed class CategoryView : CustomTypeDescriptor
        {
            private readonly object value; private readonly string category;
            public CategoryView(object value,string category) { this.value = value; this.category = category; }
            public override PropertyDescriptorCollection GetProperties() => GetProperties(new Attribute[0]);
            public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) => new PropertyDescriptorCollection(TypeDescriptor.GetProperties(value).Cast<PropertyDescriptor>().Where(p => p.IsBrowsable && p.Category == category).ToArray());
            public override object GetPropertyOwner(PropertyDescriptor descriptor) => value;
        }
        private sealed class HostServices
        {
            public string SDK => "Always enabled; required by every editor. SDK Diagnostics inspects APIs and dependencies.";
            public string MCP => "The terminal provides STDIO JSON-RPC. HTTP/SSE, network authentication and automatic server startup are not implemented.";
            public string Protection => "Game Configuration owns installation write protection. Structural validation, dirty-document prompts and transactional backups remain operation-specific.";
            public string Recovery => "Automatic document recovery and workspace restoration are not implemented. Save edited documents explicitly.";
            public string Updates => "No automatic updater or experimental compatibility switch is implemented.";
        }
    }
}
