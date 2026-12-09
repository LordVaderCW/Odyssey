// Odyssey SDK: TerminalShell.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Odyssey.Classes.Systems.ByteSystem.Search;
using Odyssey.Classes.Systems.ByteSystem.Storage;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.MapSystem;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Export;
using Odyssey.Classes.Systems.PluginSystem;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.SoundSystem.Resources;
using Odyssey.Classes.Systems.Texture;
using Odyssey.Classes.Systems.Walkmesh;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Provides terminal shell functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal sealed class TerminalShell : IDisposable
    {
        /// <summary>Stores the session.</summary>
        internal readonly DemoSession Session = new DemoSession();
        /// <summary>Gets the exit requested.</summary>
        internal bool ExitRequested { get; private set; }
        /// <summary>Stores the batch depth.</summary>
        private int batchDepth;
        /// <summary>Stores the interactive controls.</summary>
        private readonly bool interactiveControls;
        // Set only while holding the interactive host's command gate, including nested batches.
        internal bool ConnectionCommand { get; set; }
        /// <summary>Stores the commands.</summary>
        private readonly Dictionary<string, Action<string[]>> commands;

        /// <summary>Stores the help.</summary>
        private static readonly string[][] Help = {
            new[] { "help", "help [topic]", "Command reference. Quote paths with spaces; backslashes stay literal." },
            new[] { "game", "game set <1|2> <directory> | profile <1|2> <settings.xml> | use <1|2> | info", "Configure session-only installations, load explicit SDK profiles and select the active game." },
            new[] { "resource", "resource list [filter] [limit] | extract <resref> <type> <output>", "Browse the active game's KEY or extract a resource (including override priority)." },
            new[] { "archive", "archive list <file> [filter] [limit] | extract <file> <resref> <type> <output>", "Browse/extract RIM, ERF, MOD, SAV and HAK archives." },
            new[] { "types", "types [filter]", "List SDK resource extensions and numeric IDs." },
            new[] { "cache", "cache clear", "Clear session resource indexes." },
            new[] { "gff", "gff open <file> | new <type> | info | fields [structure] | get <path> | set <path> <value> | validate | save <output>", "Inspect/edit scalar GFF fields in memory; save to a new file." },
            new[] { "editor", "editor new <utc|uti|utd|utp|utm|uts|utt|utw> | open <file> | properties [filter] | get <property> | set <property> <value> | validate | save <output>", "Use the SDK's typed editors and validation. Structured APIs are available via session.Editor in C# demos." },
            new[] { "2da", "2da open <file> | show [start] [count] | get <row> <column> | set <row> <column> <value> | save <output> | csv <output>", "Inspect and edit binary 2DA tables. Row numbers are zero-based." },
            new[] { "tlk", "tlk open <file> | get <stringref> | find <text> [limit]", "Read talk-table strings and sound references." },
            new[] { "map", "map load <file> | default | list [filter] | save <output>", "Load XML/trusted legacy BFD, create default maps, or export XML." },
            new[] { "model", "model open <ascii-file> | info | animations | export <output.gltf>", "Load ASCII models, validate geometry and export glTF." },
            new[] { "image", "image open <file> | info | export <output.png|tga|jpg|tpc>", "Decode textures and convert through the SDK." },
            new[] { "walkmesh", "walkmesh open <file> | info | validate | save <output> | ascii <output>", "Inspect/validate BWM geometry and export binary or ASCII." },
            new[] { "bytes", "bytes show <file> [offset] [count] | find <file> <hex-pattern> [offset]", "Hex inspection and pattern search through SDK storage backends." },
            new[] { "audio", "audio info <file> | play <file> | pause | resume | stop", "Inspect audio or use the FMOD playback backend." },
            new[] { "plugin", "plugin load <root> | list | info <id> | exec <id> <action> <input> <output>", "Initialize/load a plugin registry; explicitly execute installed tools." },
            new[] { "unreal", "unreal status | catalog <model|texture> <filter> [offset] | asset <resource> <model|texture> <new-output.gltf|png> | workspace <Odyssey-directory> | plugin [plugin-directory] | project <file.uproject> | install <file.uproject> [built-plugin-directory] | blueprints | workflow | texture <input-texture> <new-output.png> | model <input-ascii-model> <new-output.gltf>", "Browse game assets, export textured static rest-pose models, and inspect/install the UE 5.6 integration. Skeletons, animation and TXI effects are not included in binary game-model exports. Workflow prints instructions without running them." },
            new[] { "sdk", "sdk types [filter] | members <type> [filter] | examples [filter] | eval <C#-statements> | run <file.cs> [args...]", "Browse the full SDK or run C# 4 statements with session and args. Scripts have normal .NET file/process access." },
            new[] { "inspect", "inspect header <file> [--details] | headers <archive> [--details] | walkmesh <file> [layout-room-count] | ncs <file> [disassemble] | mod <archive>", "Check file headers, walkmeshes, scripts and mod dependencies. Header results group skipped formats; --details shows raw headers. Testing in the game is still required." },
            new[] { "demo", "demo [maps|table|gff|creature|model|all]", "Run in-memory examples with no game installation required." },
            new[] { "run", "run <commands.odyssey>", "Execute a command file in this session; stop on the first failure. # starts a comment line." },
            new[] { "selftest", "selftest", "Run regression tests using disposable temporary fixtures." },
            new[] { "version", "version", "Display terminal/SDK versions and process architecture." },
            new[] { "clear", "clear (alias: cls)", "Clear the console." },
            new[] { "exit", "exit (alias: quit)", "Dispose session resources and close the terminal." }
        };

        /// <summary>Initializes a new instance of <c>TerminalShell</c>.</summary>
        /// <param name="interactiveControls">The interactive controls value. The default is true.</param>
        internal TerminalShell(bool interactiveControls = true)
        {
            this.interactiveControls = interactiveControls;
            commands = new Dictionary<string, Action<string[]>>(StringComparer.OrdinalIgnoreCase) {
                { "game", Game }, { "resource", Resource }, { "archive", Archive },
                { "types", Types }, { "cache", Cache }, { "gff", Gff }, { "2da", Table },
                { "tlk", Tlk }, { "map", Maps }, { "model", Model }, { "image", Image },
                { "walkmesh", Walkmesh }, { "bytes", Bytes }, { "audio", Audio },
                { "plugin", Plugin }, { "sdk", Sdk }, { "demo", Demo }, { "run", Batch }
            };
            commands.Add("editor", a => EditorCommands.Execute(Session, a));
            commands.Add("inspect", a => InspectionCommands.Execute(Session, a));
            commands.Add("unreal", new UnrealCommands(Session).Execute);
        }

        /// <summary>Executes line.</summary>
        /// <param name="line">The line value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        internal int ExecuteLine(string line)
        {
            try { return Execute(CommandLine.Parse(line)); }
            catch (ArgumentException error) { TerminalOutput.Error(error.Message); return 2; }
        }

        /// <summary>Executes the current object.</summary>
        /// <param name="args">The args value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Close the MCP connection to end the session, or use terminal_reset to start a new session.; Clearing the screen is only available in the interactive terminal..</exception>
        internal int Execute(string[] args)
        {
            if (args.Length == 0) return 0;
            try
            {
                string command = args[0].ToLowerInvariant();
                switch (command)
                {
                    case "help": case "?": case "--help":
                        Count(args, 1, 2, "help [topic]");
                        PrintHelp(args.Length == 2 ? args[1] : ""); return 0;
                    case "exit": case "quit":
                        if (ConnectionCommand) throw new ArgumentException("Exit the terminal at its local prompt.");
                        if (!interactiveControls) throw new ArgumentException("Close the MCP connection to end the session, or use terminal_reset to start a new session.");
                        Count(args, 1, 1, "exit"); ExitRequested = true; return 0;
                    case "clear": case "cls":
                        if (!interactiveControls || ConnectionCommand) throw new ArgumentException("Clearing the screen is only available in the interactive terminal.");
                        Count(args, 1, 1, "clear"); Console.Clear(); return 0;
                    case "version":
                        Count(args, 1, 1, "version");
                        TerminalOutput.Heading("Version");
                        TerminalOutput.Table(new[] { "Component", "Version" }, new[] {
                            new[] { "Terminal", typeof(TerminalShell).Assembly.GetName().Version.ToString() },
                            new[] { "Odyssey SDK", Session.App.GetType().Assembly.GetName().Version.ToString() },
                            new[] { "Process", (IntPtr.Size * 8) + "-bit" } }); return 0;
                    case "selftest":
                        Count(args, 1, 1, "selftest"); return RegressionTests.Run();
                }
                Action<string[]> handler;
                if (!commands.TryGetValue(command, out handler))
                    throw new ArgumentException("Unknown command: " + args[0] + ". Type 'help'.");
                if (command != "run" && command != "demo" && !(command == "unreal" && args.Length > 1 && (args[1].Equals("catalog-json", StringComparison.OrdinalIgnoreCase) || args[1].Equals("games-json", StringComparison.OrdinalIgnoreCase))))
                    TerminalOutput.Heading(command.ToUpperInvariant() + (args.Length > 1 ? " / " + args[1] : ""));
                handler(args);
                return 0;
            }
            catch (Exception error)
            {
                while (error is TargetInvocationException && error.InnerException != null)
                    error = error.InnerException;
                TerminalOutput.Error("Command failed: " + error.Message);
                return error is ArgumentException || error is FormatException ? 2 : 1;
            }
        }

        /// <summary>Prints help.</summary>
        /// <param name="topic">The topic value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static void PrintHelp(string topic)
        {
            TerminalOutput.Heading(topic.Length == 0 ? "Command reference" : "Help / " + topic);
            bool found = false;
            foreach (string[] item in Help)
                if (topic.Length == 0 || String.Equals(topic, item[0], StringComparison.OrdinalIgnoreCase))
                {
                    TerminalOutput.Help(item[1], item[2]);
                    found = true;
                }
            if (!found) throw new ArgumentException("Unknown help topic: " + topic);
            TerminalOutput.Note("Built-in exports create new files only. Load/edit commands keep changes in memory.");
            TerminalOutput.Note("SDK scripts and external plugins can write files and run programs.");
        }

        /// <summary>Performs the count operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="min">The min value.</param>
        /// <param name="max">The max value.</param>
        /// <param name="usage">The usage value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static void Count(string[] a, int min, int max, string usage)
        {
            if (a.Length < min || a.Length > max) throw new ArgumentException("Usage: " + usage);
        }
        /// <summary>Performs the action operation.</summary>
        /// <param name="a">The a value.</param>
        /// <returns>The value of <c>a[1].ToLowerInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static string Action(string[] a)
        {
            if (a.Length < 2) throw new ArgumentException("Type 'help " + a[0] + "' for usage.");
            return a[1].ToLowerInvariant();
        }
        /// <summary>Performs the unknown operation.</summary>
        /// <param name="group">The group value.</param>
        /// <exception cref="ArgumentException">An explicit validation or operation check in this member fails.</exception>
        private static void Unknown(string group) { throw new ArgumentException("Type 'help " + group + "' for usage."); }
        /// <summary>Performs the loaded operation.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="name">The name value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static T Loaded<T>(T value, string name) where T : class
        {
            if (value == null) throw new InvalidOperationException("Load a " + name + " first.");
            return value;
        }
        /// <summary>Performs the number operation.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>Int32.Parse(text, CultureInfo.InvariantCulture)</c>.</returns>
        private static int Number(string text) { return Int32.Parse(text, CultureInfo.InvariantCulture); }
        /// <summary>Performs the limit operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="position">The position value.</param>
        /// <param name="fallback">The fallback value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Limit must be between 1 and 10000..</exception>
        private static int Limit(string[] a, int position, int fallback)
        {
            int value = a.Length > position ? Number(a[position]) : fallback;
            if (value < 1 || value > 10000) throw new ArgumentException("Limit must be between 1 and 10000.");
            return value;
        }
        /// <summary>Performs the contains operation.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="filter">The filter value.</param>
        /// <returns>The value of <c>(value ?? &quot;&quot;).IndexOf(filter, StringComparison.OrdinalIgnoreCase) &gt;= 0</c>.</returns>
        private static bool Contains(string value, string filter)
        { return (value ?? "").IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0; }
        /// <summary>Performs the game number operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>number - 1</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Game must be 1 or 2..</exception>
        private static int GameNumber(string value)
        {
            int number = Number(value);
            if (number != 1 && number != 2) throw new ArgumentException("Game must be 1 or 2.");
            return number - 1;
        }

        /// <summary>Performs the game operation.</summary>
        /// <param name="a">The a value.</param>
        private void Game(string[] a)
        {
            switch (Action(a))
            {
                case "set": Count(a, 4, 4, "game set <1|2> <directory>"); Session.SetGameDirectory(GameNumber(a[2]), a[3]); break;
                case "profile": Count(a, 4, 4, "game profile <1|2> <settings.xml>"); Session.LoadGameSettings(GameNumber(a[2]), a[3]); break;
                case "use": Count(a, 3, 3, "game use <1|2>"); Session.GameIndex = GameNumber(a[2]); break;
                case "info": Count(a, 2, 2, "game info"); break;
                default: Unknown("game"); break;
            }
            TerminalOutput.Table(new[] { "Game", "Status", "Directory" }, Enumerable.Range(0, 2).Select(i => new[] {
                (i == Session.GameIndex ? "* " : "") + "Game " + (i + 1),
                Session.App.GetGame(i).IsAvailable ? "available" : "unavailable",
                Session.App.GetGame(i).DirectoryPath }));
            TerminalOutput.Note("* Active game for this session");
        }
        /// <summary>Performs the cache operation.</summary>
        /// <param name="a">The a value.</param>
        private void Cache(string[] a)
        {
            Count(a, 2, 2, "cache clear"); if (Action(a) != "clear") { Unknown("cache"); return; }
            Session.App.Resources.ClearCache(); TerminalOutput.Success("Resource caches cleared.");
        }
        /// <summary>Performs the types operation.</summary>
        /// <param name="a">The a value.</param>
        private static void Types(string[] a)
        {
            Count(a, 1, 2, "types [filter]"); string filter = a.Length == 2 ? a[1] : "";
            TerminalOutput.Table(new[] { "ID", "Extension", "Description" },
                clsResourceTypeRegistry.GetTypes().OrderBy(p => p.Key)
                .Where(item => Contains(item.Value, filter) || Contains(clsResourceTypeRegistry.GetDescription(item.Key), filter))
                .Select(item => new[] { item.Key.ToString(), item.Value, clsResourceTypeRegistry.GetDescription(item.Key) }));
        }
        /// <summary>Performs the entries operation.</summary>
        /// <param name="entries">The entries value.</param>
        /// <param name="filter">The filter value.</param>
        /// <param name="limit">The limit value.</param>
        private static void Entries(IEnumerable<clsResourceCatalog.Entry> entries, string filter, int limit)
        {
            var matches = entries.Where(e => Contains(e.FileName, filter)).ToArray();
            TerminalOutput.Table(new[] { "Resource", "Archive" }, matches.Take(limit).Select(entry => new[] { entry.FileName, entry.ArchivePath }));
            TerminalOutput.Line("Showing {0} of {1} matches.", Math.Min(matches.Length, limit), matches.Length);
        }
        /// <summary>Performs the resource operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="FileNotFoundException">An explicit check fails: Resource not found..</exception>
        private void Resource(string[] a)
        {
            if (Action(a) == "list")
            {
                Count(a, 2, 4, "resource list [filter] [limit]");
                Entries(Session.App.Resources.Catalog.ReadKey(Session.App.GetGame(Session.GameIndex)),
                    a.Length > 2 ? a[2] : "", Limit(a, 3, 50));
            }
            else if (Action(a) == "extract")
            {
                Count(a, 5, 5, "resource extract <resref> <type> <output>");
                byte[] data = Session.App.GetGameResource(Session.GameIndex, a[2], a[3]);
                if (data == null) throw new FileNotFoundException("Resource not found.");
                Session.SaveBytes(a[4], data);
            }
            else Unknown("resource");
        }
        /// <summary>Performs the archive operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown resource type..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Resource not found..</exception>
        private void Archive(string[] a)
        {
            if (Action(a) == "list")
            {
                Count(a, 3, 5, "archive list <file> [filter] [limit]");
                Entries(Session.App.Resources.Catalog.ReadArchive(a[2]), a.Length > 3 ? a[3] : "", Limit(a, 4, 50));
            }
            else if (Action(a) == "extract")
            {
                Count(a, 6, 6, "archive extract <file> <resref> <type> <output>");
                int type = clsResourceTypeRegistry.GetIDForRsrcType(a[4]);
                if (type < 0) throw new ArgumentException("Unknown resource type.");
                byte[] data = Session.App.Resources.GetArchiveResource(a[2], a[3], type);
                if (data == null) throw new FileNotFoundException("Resource not found.");
                Session.SaveBytes(a[5], data);
            }
            else Unknown("archive");
        }

        /// <summary>Performs the gff operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: This field is structured. Use sdk eval/run for structured edits..</exception>
        private void Gff(string[] a)
        {
            string action = Action(a);
            if (action == "open")
            {
                Count(a, 3, 3, "gff open <file>");
                Session.Gff = new clsGFF(a[2], Session.GameIndex, false);
                TerminalOutput.Success("Loaded {0} {1}, {2} structures.", Session.Gff.FileType, Session.Gff.FileVersion, Session.Gff.StructureCount);
                return;
            }
            if (action == "new")
            {
                Count(a, 3, 3, "gff new <type>");
                // Serialize and reparse so the session carries the requested file type.
                clsGFF empty = new clsGFF(Session.GameIndex);
                Session.Gff = new clsGFF(empty.ToByteArray(a[2].ToUpperInvariant()), Session.GameIndex, false);
                TerminalOutput.Success("Created in-memory " + Session.Gff.FileType); return;
            }
            clsGFF gff = Loaded(Session.Gff, "GFF");
            switch (action)
            {
                case "info": Count(a, 2, 2, "gff info"); TerminalOutput.Line("{0} {1}; structures={2}; lists={3}", gff.FileType, gff.FileVersion, gff.StructureCount, gff.RegisteredListCount); break;
                case "fields":
                    Count(a, 2, 3, "gff fields [structure]");
                    TerminalOutput.Table(new[] { "Field", "Type", "Value" },
                        gff.GetStructureAt(a.Length == 3 ? Number(a[2]) : 0).fields.Cast<GFF_Field>()
                        .Select(field => new[] { field.label, field.Type.ToString(), Value(field.value) }));
                    break;
                case "get": Count(a, 3, 3, "gff get <path>"); TerminalOutput.Line(Value(gff.GetNodeValue(a[2]))); break;
                case "set":
                    Count(a, 4, 4, "gff set <path> <value>");
                    object current = gff.GetNodeValue(a[2]);
                    if (current == null || !(current is IConvertible))
                        throw new ArgumentException("This field is structured. Use sdk eval/run for structured edits.");
                    gff.SetNodeValue(a[2], Convert.ChangeType(a[3], current.GetType(), CultureInfo.InvariantCulture));
                    TerminalOutput.Success("Updated in memory. Use the save command to write a new file."); break;
                case "validate": Count(a, 2, 2, "gff validate"); gff.ValidateStructures(); TerminalOutput.Success("GFF structures valid."); break;
                case "save": Count(a, 3, 3, "gff save <output>"); Session.SaveBytes(a[2], gff.ToByteArray(gff.FileType)); break;
                default: Unknown("gff"); break;
            }
        }
        /// <summary>Performs the value operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string Value(object value)
        {
            if (value == null) return "<null>";
            Array array = value as Array;
            return array != null ? "[" + array.Length + " elements]" : Convert.ToString(value, CultureInfo.InvariantCulture);
        }
        /// <summary>Performs the table operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: start.</exception>
        private void Table(string[] a)
        {
            string action = Action(a);
            if (action == "open")
            {
                Count(a, 3, 3, "2da open <file>");
                DataTable table = cls2DABinarySerializer.ReadFile(a[2]);
                if (Session.Table != null) Session.Table.Dispose(); Session.Table = table;
                TerminalOutput.Success("Loaded {0} rows, {1} columns (including row label).", table.Rows.Count, table.Columns.Count); return;
            }
            DataTable data = Loaded(Session.Table, "2DA table");
            switch (action)
            {
                case "show":
                    Count(a, 2, 4, "2da show [start] [count]");
                    int start = a.Length > 2 ? Number(a[2]) : 0; int count = Limit(a, 3, 20);
                    if (start < 0 || start > data.Rows.Count) throw new ArgumentOutOfRangeException("start");
                    if (data.Columns.Count == 0) TerminalOutput.Note("(no columns)");
                    else TerminalOutput.Table(data.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                        data.Rows.Cast<DataRow>().Skip(start).Take(count).Select(row => row.ItemArray.Select(Value).ToArray()));
                    TerminalOutput.Line("Total rows: " + data.Rows.Count); break;
                case "get": Count(a, 4, 4, "2da get <row> <column>"); TerminalOutput.Line(Value(data.Rows[Number(a[2])][a[3]])); break;
                case "set": Count(a, 5, 5, "2da set <row> <column> <value>"); data.Rows[Number(a[2])][a[3]] = a[4]; TerminalOutput.Success("Updated in memory. Use the save command to write a new file."); break;
                case "save": Count(a, 3, 3, "2da save <output>"); Session.SaveBytes(a[2], cls2DABinarySerializer.Serialize(data)); break;
                case "csv": Count(a, 3, 3, "2da csv <output>"); Session.SaveText(a[2], cls2DACsvSerializer.SerializeTable(data)); break;
                default: Unknown("2da"); break;
            }
        }
        /// <summary>Performs the tlk operation.</summary>
        /// <param name="a">The a value.</param>
        private void Tlk(string[] a)
        {
            string action = Action(a);
            if (action == "open")
            {
                Count(a, 3, 3, "tlk open <file>");
                clsDialogTlk candidate = new clsDialogTlk(File.ReadAllBytes(a[2]));
                if (Session.TalkTable != null) Session.TalkTable.Dispose(); Session.TalkTable = candidate;
                TerminalOutput.Line("Strings: " + candidate.StringCount); return;
            }
            clsDialogTlk tlk = Loaded(Session.TalkTable, "TLK");
            if (action == "get")
            {
                Count(a, 3, 3, "tlk get <stringref>"); int index = Number(a[2]);
                TerminalOutput.KeyValue("String reference", index);
                TerminalOutput.Line(tlk.GetString(index)); TerminalOutput.Line("Sound: " + tlk.GetSoundResRef(index));
            }
            else if (action == "find")
            {
                Count(a, 3, 4, "tlk find <text> [limit]"); int limit = Limit(a, 3, 25); int shown = 0;
                for (int i = 0; i < tlk.StringCount && shown < limit; i++)
                    if (Contains(tlk.GetString(i), a[2])) { TerminalOutput.Line("{0}: {1}", i, tlk.GetString(i)); shown++; }
                TerminalOutput.Line("Shown: " + shown);
            }
            else Unknown("tlk");
        }
        /// <summary>Performs the maps operation.</summary>
        /// <param name="a">The a value.</param>
        private void Maps(string[] a)
        {
            switch (Action(a))
            {
                case "load": Count(a, 3, 3, "map load <file>"); Session.Maps = clsMapInfoStatus.ReadMapInfoFile(a[2]); TerminalOutput.Line("Maps: " + Session.Maps.Count); break;
                case "default": Count(a, 2, 2, "map default"); Session.Maps = new clsMapInfoCreator().CreateDefaultMapInfo(); TerminalOutput.Line("Maps: " + Session.Maps.Count); break;
                case "list":
                    Count(a, 2, 3, "map list [filter]");
                    TerminalOutput.Table(new[] { "Map", "Module" }, Loaded(Session.Maps, "map database").MapList.Cast<MapInfo.Map>()
                        .Where(map => Contains(map.MapName + " " + map.ModuleName, a.Length == 3 ? a[2] : ""))
                        .Select(map => new[] { map.MapName, map.ModuleName }));
                    break;
                case "save": Count(a, 3, 3, "map save <output>"); Session.SaveBytes(a[2], clsMapInfoSerializer.ToByteArray(Loaded(Session.Maps, "map database"))); break;
                default: Unknown("map"); break;
            }
        }
        /// <summary>Performs the model operation.</summary>
        /// <param name="a">The a value.</param>
        private void Model(string[] a)
        {
            string action = Action(a);
            if (action == "open") { Count(a, 3, 3, "model open <ascii-file>"); Session.Model = AsciiModel.Read(a[2]); TerminalOutput.Line(Session.Model); return; }
            var model = Loaded(Session.Model, "ASCII model");
            switch (action)
            {
                case "info": Count(a, 2, 2, "model info"); model.Validate(); TerminalOutput.Line(model); foreach (string warning in model.Warnings) TerminalOutput.Warning(warning); break;
                case "animations": Count(a, 2, 2, "model animations"); foreach (var animation in model.Animations) TerminalOutput.Line(animation.Name); break;
                case "export": Count(a, 3, 3, "model export <output.gltf>"); Session.SaveText(a[2], new clsGLTFExporter().Export(model)); break;
                default: Unknown("model"); break;
            }
        }
        /// <summary>Performs the image operation.</summary>
        /// <param name="a">The a value.</param>
        private void Image(string[] a)
        {
            string action = Action(a);
            if (action == "open")
            {
                Count(a, 3, 3, "image open <file>"); var image = new clsImageSystem(); image.LoadImageFile(a[2]); Session.Image = image;
                TerminalOutput.Line(image.DetailedImageSummary()); return;
            }
            var loaded = Loaded(Session.Image, "image");
            switch (action)
            {
                case "info": Count(a, 2, 2, "image info"); TerminalOutput.Line(loaded.DetailedImageSummary()); break;
                case "export": Count(a, 3, 3, "image export <output>"); Session.SaveGenerated(a[2], loaded.ExportImage); break;
                default: Unknown("image"); break;
            }
        }
        /// <summary>Performs the walkmesh operation.</summary>
        /// <param name="a">The a value.</param>
        private void Walkmesh(string[] a)
        {
            string action = Action(a);
            if (action == "open") { Count(a, 3, 3, "walkmesh open <file>"); Session.Walkmesh = new clsBWM(a[2]); TerminalOutput.Line(Session.Walkmesh); return; }
            var mesh = Loaded(Session.Walkmesh, "walkmesh");
            switch (action)
            {
                case "info": Count(a, 2, 2, "walkmesh info"); TerminalOutput.Line(mesh); break;
                case "validate": Count(a, 2, 2, "walkmesh validate"); mesh.ValidateGeometry(); TerminalOutput.Success("Walkmesh geometry valid."); break;
                case "save": Count(a, 3, 3, "walkmesh save <output>"); Session.SaveBytes(a[2], mesh.ToByteArray()); break;
                case "ascii": Count(a, 3, 3, "walkmesh ascii <output>"); Session.SaveText(a[2], mesh.ToASCII()); break;
                default: Unknown("walkmesh"); break;
            }
        }

        /// <summary>Performs the bytes operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        private static void Bytes(string[] a)
        {
            string action = Action(a);
            if (action != "show" && action != "find") { Unknown("bytes"); return; }
            Count(a, action == "show" ? 3 : 4, 5, "bytes show <file> [offset] [count] | find <file> <hex> [offset]");
            using (IByteDataSource source = ByteDataSourceFactory.Open(a[2]))
            {
                if (action == "find")
                {
                    long offset = a.Length == 5 ? Int64.Parse(a[4], CultureInfo.InvariantCulture) : 0;
                    TerminalOutput.Line("Offset: " + BytePatternSearch.Find(source, BytePatternSearch.ParseHexPattern(a[3]), offset));
                    return;
                }
                long start = a.Length > 3 ? Int64.Parse(a[3], CultureInfo.InvariantCulture) : 0;
                int count = Limit(a, 4, 128);
                if (start < 0 || start > source.Length) throw new ArgumentOutOfRangeException("offset");
                byte[] buffer = new byte[(int)Math.Min(count, source.Length - start)];
                int read = source.Read(start, buffer, 0, buffer.Length);
                TerminalOutput.Line("Length: {0}; storage: {1}", source.Length, source.StorageMode);
                for (int i = 0; i < read; i += 16)
                    TerminalOutput.Line("{0:X8}: {1}", start + i, BitConverter.ToString(buffer, i, Math.Min(16, read - i)).Replace('-', ' '));
            }
        }
        /// <summary>Performs the audio operation.</summary>
        /// <param name="a">The a value.</param>
        private void Audio(string[] a)
        {
            switch (Action(a))
            {
                case "info": Count(a, 3, 3, "audio info <file>"); TerminalOutput.Line(clsSoundResource.FromFile(a[2])); break;
                case "play":
                    Count(a, 3, 3, "audio play <file>"); var resource = clsSoundResource.FromFile(a[2]);
                    Session.UseAudio(backend => backend.Play(resource)); TerminalOutput.Success("Playing: " + a[2]); break;
                case "pause": Count(a, 2, 2, "audio pause"); Session.UseAudio(backend => backend.Pause()); TerminalOutput.Success("Playback paused."); break;
                case "resume": Count(a, 2, 2, "audio resume"); Session.UseAudio(backend => backend.Resume()); TerminalOutput.Success("Playback resumed."); break;
                case "stop": Count(a, 2, 2, "audio stop"); Session.UseAudio(backend => backend.Stop()); TerminalOutput.Success("Playback stopped."); break;
                default: Unknown("audio"); break;
            }
        }
        /// <summary>Performs the plugin operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Terminal exports require a plugin that waits for completion..</exception>
        private void Plugin(string[] a)
        {
            string action = Action(a);
            if (action == "load")
            {
                Count(a, 3, 3, "plugin load <root>"); var plugins = new clsPluginManager(a[2]); plugins.LoadPlugins(); Session.Plugins = plugins;
                TerminalOutput.Line("Installed plugins: " + plugins.InstalledPluginCount); return;
            }
            var manager = Loaded(Session.Plugins, "plugin registry");
            if (action == "list")
            {
                Count(a, 2, 2, "plugin list");
                TerminalOutput.Table(new[] { "ID", "Plugin", "Version" }, manager.Plugins.Select(plugin => new[] {
                    Convert.ToString(plugin.Id), plugin.Name, Convert.ToString(plugin.Version) }));
            }
            else if (action == "info")
            {
                Count(a, 3, 3, "plugin info <id>"); var plugin = Loaded(manager.FindPluginById(a[2]), "matching plugin");
                TerminalOutput.KeyValue("Name", plugin.Name);
                TerminalOutput.KeyValue("Version", plugin.Version);
                TerminalOutput.KeyValue("Description", plugin.Description);
                TerminalOutput.KeyValue("Directory", plugin.PluginDirectory);
                foreach (string missing in manager.GetMissingRequiredFiles(plugin)) TerminalOutput.Warning("Missing required file: " + missing);
            }
            else if (action == "exec")
            {
                Count(a, 6, 6, "plugin exec <id> <action> <input> <output>");
                var plugin = Loaded(manager.FindPluginById(a[2]), "matching plugin");
                string input = Path.GetFullPath(a[4]);
                Session.SaveGenerated(a[5], delegate(string output)
                {
                    var result = manager.ExecutePlugin(plugin, input, output, Session.GameIndex + 1,
                        Path.GetFileName(input), Path.GetFileNameWithoutExtension(input), Path.GetExtension(input).TrimStart('.'), a[3]);
                    result.EnsureSuccess();
                    if (!result.ProcessCompleted) throw new InvalidOperationException("Terminal exports require a plugin that waits for completion.");
                    TerminalOutput.Line(result.StandardOutput);
                });
            }
            else Unknown("plugin");
        }
        /// <summary>Performs the sdk operation.</summary>
        /// <param name="a">The a value.</param>
        private void Sdk(string[] a)
        {
            switch (Action(a))
            {
                case "types": Count(a, 2, 3, "sdk types [filter]"); SdkWorkbench.Types(a.Length == 3 ? a[2] : ""); break;
                case "members": Count(a, 3, 4, "sdk members <type> [filter]"); SdkWorkbench.Members(a[2], a.Length == 4 ? a[3] : ""); break;
                case "examples": Count(a, 2, 3, "sdk examples [filter]"); SdkWorkbench.Members("Odyssey.Examples.FunctionLibrary", a.Length == 3 ? a[2] : ""); break;
                case "eval": Count(a, 3, 3, "sdk eval <C#-statements>"); SdkWorkbench.Run(Session, a[2], new string[0]); break;
                case "run": Count(a, 3, Int32.MaxValue, "sdk run <file.cs> [args...]"); SdkWorkbench.Run(Session, File.ReadAllText(a[2]), a.Skip(3).ToArray(), a[2]); break;
                default: Unknown("sdk"); break;
            }
        }
        /// <summary>Performs the demo operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown demo. Type &apos;demo&apos; for choices..</exception>
        private void Demo(string[] a)
        {
            Count(a, 1, 2, "demo [maps|table|gff|creature|model|all]");
            if (a.Length == 1) { TerminalOutput.Line("Demos: maps, table, gff, creature, model, all. Results stay in memory."); return; }
            string which = a[1].ToLowerInvariant();
            if (which == "all") { foreach (string name in new[] { "maps", "table", "gff", "creature", "model" }) Demo(new[] { "demo", name }); return; }
            TerminalOutput.Heading("Demo / " + which);
            switch (which)
            {
                case "maps": Maps(new[] { "map", "default" }); break;
                case "table":
                    if (Session.Table != null) Session.Table.Dispose();
                    Session.Table = new DataTable("Demo");
                    Session.Table.Columns.Add(cls2DABinarySerializer.RowLabelColumnName);
                    Session.Table.Columns.Add("label"); Session.Table.Columns.Add("value");
                    Session.Table.Rows.Add("0", "Odyssey", "42"); Session.Table.Rows.Add("1", "Example", "****");
                    Table(new[] { "2da", "show" }); break;
                case "gff":
                    clsGFF gff = new clsGFF(Session.GameIndex);
                    gff.AddSimpleField("Tag", GFFField.GFF_CExoString, "OdysseyDemo");
                    Session.Gff = new clsGFF(gff.ToByteArray("UTI"), Session.GameIndex, false);
                    Gff(new[] { "gff", "fields" }); break;
                case "creature":
                    SdkWorkbench.Run(Session, "var editor = new clsUTCEditor(session.GameIndex); editor.Tag = \"OdysseyDemo\"; editor.FirstName = \"Demo\"; session.Variables[\"creature\"] = editor;", new string[0]); TerminalOutput.Line("Created creature: Demo (tag: OdysseyDemo). Available as session.Variables[\"creature\"]."); break;
                case "model":
                    SdkWorkbench.Run(Session, "var document = new ModelDocument(); document.Name = \"Demo\"; document.Nodes.Add(new ModelNode { Name = \"root\" }); document.Validate(); session.Model = document;", new string[0]); TerminalOutput.Line(Session.Model); break;
                default: throw new ArgumentException("Unknown demo. Type 'demo' for choices.");
            }
        }
        /// <summary>Performs the batch operation.</summary>
        /// <param name="a">The a value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Command file nesting limit reached..</exception>
        private void Batch(string[] a)
        {
            Count(a, 2, 2, "run <commands.odyssey>");
            if (batchDepth >= 8) throw new InvalidOperationException("Command file nesting limit reached.");
            batchDepth++;
            try
            {
                int number = 0;
                foreach (string line in File.ReadLines(a[1]))
                {
                    number++;
                    if (String.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#")) continue;
                    TerminalOutput.Prompt(line);
                    if (ExecuteLine(line) != 0) throw new InvalidOperationException("Command file stopped at line " + number);
                    if (ExitRequested) break;
                }
            }
            finally { batchDepth--; }
        }
        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose() { Session.Dispose(); }
    }
}
