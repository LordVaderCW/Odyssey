// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.ComponentModel;
using Odyssey.Classes.Systems.ScriptSystem;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>Serializable host preferences with concrete consumers; no forms or operating-system actions are created by this model.</summary>
    public sealed class SdkHostPreferences
    {
        /// <summary>Preference schema version.</summary>
        [Browsable(false)]
        public int SchemaVersion { get; set; }
        /// <summary>Optional shared external compiler profile; null leaves a separately configured profile unchanged.</summary>
        [Browsable(false)]
        public ScriptCompilerProfile Compiler { get; set; }
        // General
        /// <summary>Ask before closing the main desktop window.</summary>
        [Category("General"), DisplayName("Confirm Exit"), Description("Ask before closing the main desktop window.")]
        public bool ConfirmExit { get; set; }
        /// <summary>Show resource browser tooltips.</summary>
        [Category("General"), DisplayName("Show Resource Tool Tips"), Description("Show resource browser tooltips.")]
        public bool ShowResourceToolTips { get; set; }
        /// <summary>Restore saved form bounds on the next launch.</summary>
        [Category("General"), DisplayName("Remember Window Positions"), Description("Restore saved form bounds on the next launch.")]
        public bool RememberWindowPositions { get; set; }
        /// <summary>Default SDK game index, or -1 for no selection.</summary>
        [Category("General"), DisplayName("Default Game"), Description("Default SDK game index, or -1 for no selection.")]
        public int DefaultGame { get; set; }
        /// <summary>Maximum recent project entries, from 0 to 100.</summary>
        [Category("General"), DisplayName("Recent Items Limit"), Description("Maximum recent project entries, from 0 to 100.")]
        public int RecentItemsLimit { get; set; }
        // Appearance
        /// <summary>System, Light or Dark desktop background appearance; text editors retain their own palettes.</summary>
        [Category("Appearance"), DisplayName("Application Theme"), Description("System, Light or Dark desktop background appearance; text editors retain their own palettes.")]
        public string ApplicationTheme { get; set; }
        /// <summary>Host font descriptor; empty uses the designer default.</summary>
        [Category("Appearance"), DisplayName("Application Font"), Description("Host font descriptor; empty uses the designer default.")]
        public string ApplicationFont { get; set; }
        /// <summary>Show the main desktop toolbar.</summary>
        [Category("Appearance"), DisplayName("Show Main Toolbar"), Description("Show the main desktop toolbar.")]
        public bool ShowMainToolbar { get; set; }
        /// <summary>Show desktop status bars.</summary>
        [Category("Appearance"), DisplayName("Show Status Bar"), Description("Show desktop status bars.")]
        public bool ShowStatusBar { get; set; }
        // Startup
        /// <summary>Startup action: 0 start page, 1 last project, 2 open project dialog, 3 empty workspace.</summary>
        [Category("Startup"), DisplayName("Startup Action"), Description("Startup action: 0 start page, 1 last project, 2 open project dialog, 3 empty workspace.")]
        public int StartupAction { get; set; }
        /// <summary>Inspect configured game paths at desktop startup.</summary>
        [Category("Startup"), DisplayName("Validate Installations"), Description("Inspect configured game paths at desktop startup.")]
        public bool ValidateInstallations { get; set; }
        /// <summary>Populate the desktop resource browser on startup.</summary>
        [Category("Startup"), DisplayName("Index Resources On Startup"), Description("Populate the desktop resource browser on startup.")]
        public bool IndexResourcesOnStartup { get; set; }
        // Projects
        /// <summary>Default Game workspace for new projects; empty uses the current SDK workspace.</summary>
        [Category("Projects"), DisplayName("Project Directory"), Description("Default Game workspace for new projects; empty uses the current SDK workspace.")]
        public string ProjectDirectory { get; set; }
        /// <summary>Create a new project directory when creating a project.</summary>
        [Category("Projects"), DisplayName("Create Project Directories"), Description("Create a new project directory when creating a project.")]
        public bool CreateProjectDirectories { get; set; }
        /// <summary>Create standard resource folders for new projects.</summary>
        [Category("Projects"), DisplayName("Create Standard Folders"), Description("Create standard resource folders for new projects.")]
        public bool CreateStandardFolders { get; set; }
        // Resources
        /// <summary>Include Override resources in the desktop browser.</summary>
        [Category("Resources"), DisplayName("Index Override Resources"), Description("Include Override resources in the desktop browser.")]
        public bool IndexOverrideResources { get; set; }
        /// <summary>Include module resources in the desktop browser.</summary>
        [Category("Resources"), DisplayName("Index Module Resources"), Description("Include module resources in the desktop browser.")]
        public bool IndexModuleResources { get; set; }
        /// <summary>Show same-name resources from distinct browser sources. When false, first browser entry wins; this is not game load precedence.</summary>
        [Category("Resources"), DisplayName("Include Duplicate Resources"), Description("Show same-name resources from distinct browser sources. When false, first browser entry wins; this is not game load precedence.")]
        public bool IncludeDuplicateResources { get; set; }
        /// <summary>Cache parsed catalogues; payload bytes are not retained.</summary>
        [Category("Resources"), DisplayName("Enable Resource Cache"), Description("Cache parsed catalogues; payload bytes are not retained.")]
        public bool EnableResourceCache { get; set; }
        /// <summary>Maximum retained parsed catalogues, from 1 to 1024.</summary>
        [Category("Resources"), DisplayName("Resource Cache Catalogs"), Description("Maximum retained parsed catalogues, from 1 to 1024.")]
        public int ResourceCacheCatalogs { get; set; }
        /// <summary>Default optional import validation.</summary>
        [Category("Resources"), DisplayName("Validate Imported Resources"), Description("Default optional import validation.")]
        public bool ValidateImportedResources { get; set; }
        /// <summary>Import conflict policy: 0 ask, 1 skip, 2 replace, 3 rename, 4 abort.</summary>
        [Category("Resources"), DisplayName("Resource Conflict Action"), Description("Import conflict policy: 0 ask, 1 skip, 2 replace, 3 rename, 4 abort.")]
        public int ResourceConflictAction { get; set; }
        // Editors
        /// <summary>Open installed-game resources read-only by default.</summary>
        [Category("Editors"), DisplayName("Open Game Resources Read Only"), Description("Open installed-game resources read-only by default.")]
        public bool OpenGameResourcesReadOnly { get; set; }
        /// <summary>Source editor font descriptor; empty uses its designer default.</summary>
        [Category("Editors"), DisplayName("Editor Font"), Description("Source editor font descriptor; empty uses its designer default.")]
        public string EditorFont { get; set; }
        /// <summary>Default script editor line-number visibility.</summary>
        [Category("Editors"), DisplayName("Show Line Numbers"), Description("Default script editor line-number visibility.")]
        public bool ShowLineNumbers { get; set; }
        /// <summary>Colour keywords, strings and comments in script source up to 256 KiB.</summary>
        [Category("Editors"), DisplayName("Enable Syntax Highlighting"), Description("Colour keywords, strings and comments in script source up to 256 KiB.")]
        public bool EnableSyntaxHighlighting { get; set; }
        /// <summary>Default script source wrapping.</summary>
        [Category("Editors"), DisplayName("Enable Word Wrap"), Description("Default script source wrapping.")]
        public bool EnableWordWrap { get; set; }
        /// <summary>Insert spaces instead of a tab when editing script source.</summary>
        [Category("Editors"), DisplayName("Convert Tabs To Spaces"), Description("Insert spaces instead of a tab when editing script source.")]
        public bool ConvertTabsToSpaces { get; set; }
        /// <summary>Source editor tab width from 1 to 16.</summary>
        [Category("Editors"), DisplayName("Editor Tab Size"), Description("Source editor tab width from 1 to 16.")]
        public int EditorTabSize { get; set; }
        // Compiler
        /// <summary>Default compiler target game, or -1 to follow the desktop.</summary>
        [Category("Compiler"), DisplayName("Compiler Target"), Description("Default compiler target game, or -1 to follow the desktop.")]
        public int CompilerTarget { get; set; }
        /// <summary>Default external compiler debug-output option.</summary>
        [Category("Compiler"), DisplayName("Generate Debug Information"), Description("Default external compiler debug-output option.")]
        public bool GenerateDebugInformation { get; set; }
        /// <summary>Default external compiler optimisation option.</summary>
        [Category("Compiler"), DisplayName("Enable Compiler Optimisation"), Description("Default external compiler optimisation option.")]
        public bool EnableCompilerOptimisation { get; set; }
        /// <summary>Default compiler warning policy.</summary>
        [Category("Compiler"), DisplayName("Treat Warnings As Errors"), Description("Default compiler warning policy.")]
        public bool TreatWarningsAsErrors { get; set; }
        // Terminal
        /// <summary>Enable desktop terminal input.</summary>
        [Category("Terminal"), DisplayName("Enable Developer Terminal"), Description("Enable desktop terminal input.")]
        public bool EnableDeveloperTerminal { get; set; }
        /// <summary>Enable desktop terminal command recall.</summary>
        [Category("Terminal"), DisplayName("Enable Command History"), Description("Enable desktop terminal command recall.")]
        public bool EnableCommandHistory { get; set; }
        /// <summary>Retain command history in a local XML file between sessions.</summary>
        [Category("Terminal"), DisplayName("Persist Command History"), Description("Retain command history in a local XML file between sessions.")]
        public bool PersistCommandHistory { get; set; }
        /// <summary>Suggest known terminal commands while typing.</summary>
        [Category("Terminal"), DisplayName("Enable Command Auto Complete"), Description("Suggest known terminal commands while typing.")]
        public bool EnableCommandAutoComplete { get; set; }
        /// <summary>Prefix displayed terminal output lines with local time.</summary>
        [Category("Terminal"), DisplayName("Show Terminal Time Stamps"), Description("Prefix displayed terminal output lines with local time.")]
        public bool ShowTerminalTimeStamps { get; set; }
        /// <summary>Review every command before desktop submission; scripts can perform arbitrary file and process operations.</summary>
        [Category("Terminal"), DisplayName("Confirm all terminal commands"), Description("Review every command before desktop submission; scripts can perform arbitrary file and process operations.")]
        public bool ConfirmDestructiveCommands { get; set; }
        /// <summary>Maximum retained terminal commands from 1 to 1000.</summary>
        [Category("Terminal"), DisplayName("Terminal History Limit"), Description("Maximum retained terminal commands from 1 to 1000.")]
        public int TerminalHistoryLimit { get; set; }
        /// <summary>Maximum displayed terminal characters from 10000 to 2000000.</summary>
        [Category("Terminal"), DisplayName("Terminal Output Limit"), Description("Maximum displayed terminal characters from 10000 to 2000000.")]
        public int TerminalOutputLimit { get; set; }
        /// <summary>Terminal font descriptor; empty uses its designer default.</summary>
        [Category("Terminal"), DisplayName("Terminal Font"), Description("Terminal font descriptor; empty uses its designer default.")]
        public string TerminalFont { get; set; }
        // Diagnostics
        /// <summary>Write host diagnostics to local bounded log files.</summary>
        [Category("Diagnostics"), DisplayName("Enable Logging"), Description("Write host diagnostics to local bounded log files.")]
        public bool EnableLogging { get; set; }
        /// <summary>Minimum local log severity: Debug, Information, Warning or Error.</summary>
        [Category("Diagnostics"), DisplayName("Log Level"), Description("Minimum local log severity: Debug, Information, Warning or Error.")]
        public string LogLevel { get; set; }
        /// <summary>Local log root; empty uses the host settings directory.</summary>
        [Category("Diagnostics"), DisplayName("Log Directory"), Description("Local log root; empty uses the host settings directory.")]
        public string LogDirectory { get; set; }
        /// <summary>Retention of application-owned logs, from 1 to 365 days.</summary>
        [Category("Diagnostics"), DisplayName("Log Retention Days"), Description("Retention of application-owned logs, from 1 to 365 days.")]
        public int LogRetentionDays { get; set; }
        /// <summary>Include exception stacks in local desktop log files.</summary>
        [Category("Diagnostics"), DisplayName("Include Stack Traces"), Description("Include exception stacks in local desktop log files.")]
        public bool IncludeStackTraces { get; set; }
        /// <summary>Default automatic sampling in the SDK Diagnostics window.</summary>
        [Category("Diagnostics"), DisplayName("Enable Performance Monitoring"), Description("Default automatic sampling in the SDK Diagnostics window.")]
        public bool EnablePerformanceMonitoring { get; set; }
        /// <summary>Run bounded SDK smoke checks at desktop startup.</summary>
        [Category("Diagnostics"), DisplayName("Run Startup Diagnostics"), Description("Run bounded SDK smoke checks at desktop startup.")]
        public bool RunStartupDiagnostics { get; set; }
        // Advanced
        /// <summary>Creates defaults without reading or writing any file.</summary>
        public SdkHostPreferences()
        {
            SchemaVersion = 1;
            ConfirmExit = false;
            ShowResourceToolTips = true;
            RememberWindowPositions = false;
            DefaultGame = -1;
            RecentItemsLimit = 10;
            ApplicationTheme = "System";
            ApplicationFont = "";
            ShowMainToolbar = true;
            ShowStatusBar = true;
            StartupAction = 0;
            ValidateInstallations = true;
            IndexResourcesOnStartup = true;
            ProjectDirectory = "";
            CreateProjectDirectories = true;
            CreateStandardFolders = true;
            IndexOverrideResources = true;
            IndexModuleResources = true;
            IncludeDuplicateResources = true;
            EnableResourceCache = true;
            ResourceCacheCatalogs = 64;
            ValidateImportedResources = true;
            ResourceConflictAction = 0;
            OpenGameResourcesReadOnly = true;
            EditorFont = "";
            ShowLineNumbers = true;
            EnableSyntaxHighlighting = true;
            EnableWordWrap = false;
            ConvertTabsToSpaces = false;
            EditorTabSize = 4;
            CompilerTarget = -1;
            GenerateDebugInformation = false;
            EnableCompilerOptimisation = false;
            TreatWarningsAsErrors = false;
            EnableDeveloperTerminal = true;
            EnableCommandHistory = true;
            PersistCommandHistory = false;
            EnableCommandAutoComplete = true;
            ShowTerminalTimeStamps = false;
            ConfirmDestructiveCommands = false;
            TerminalHistoryLimit = 200;
            TerminalOutputLimit = 500000;
            TerminalFont = "";
            EnableLogging = false;
            LogLevel = "Information";
            LogDirectory = "";
            LogRetentionDays = 14;
            IncludeStackTraces = true;
            EnablePerformanceMonitoring = false;
            RunStartupDiagnostics = false;
        }
        /// <summary>Checks bounded values and absolute optional paths. Host font availability is checked by the host.</summary>
        public void Validate()
        {
            if (SchemaVersion != 1) throw new InvalidDataException("Unsupported host preference schema version.");
            Range(DefaultGame,-1,1,"DefaultGame"); Range(CompilerTarget,-1,1,"CompilerTarget"); Range(StartupAction,0,3,"StartupAction"); Range(RecentItemsLimit,0,100,"RecentItemsLimit"); Range(ResourceCacheCatalogs,1,1024,"ResourceCacheCatalogs"); Range(ResourceConflictAction,0,4,"ResourceConflictAction"); Range(EditorTabSize,1,16,"EditorTabSize"); Range(TerminalHistoryLimit,1,1000,"TerminalHistoryLimit"); Range(TerminalOutputLimit,10000,2000000,"TerminalOutputLimit"); Range(LogRetentionDays,1,365,"LogRetentionDays");
            if (ApplicationTheme != "System" && ApplicationTheme != "Light" && ApplicationTheme != "Dark") throw new ArgumentException("Choose System, Light or Dark appearance.");
            if (LogLevel != "Debug" && LogLevel != "Information" && LogLevel != "Warning" && LogLevel != "Error") throw new ArgumentException("Choose a supported logging level.");
            foreach (string path in new[] { ProjectDirectory,LogDirectory }) if (!String.IsNullOrWhiteSpace(path)) { if (!Path.IsPathRooted(path)) throw new ArgumentException("Preference directories must be absolute paths."); Path.GetFullPath(path); }
            foreach (string font in new[] { ApplicationFont,EditorFont,TerminalFont }) if (font != null && font.Length > 256) throw new ArgumentException("Font descriptor exceeds 256 characters.");
        }
        private static void Range(int value,int minimum,int maximum,string name) { if (value < minimum || value > maximum) throw new ArgumentOutOfRangeException(name,"Choose a value from "+minimum+" to "+maximum+"."); }
    }
}
