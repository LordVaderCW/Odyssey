using System;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.MapSystem;
using Odyssey.Classes.Systems.Texture;
using Odyssey.Classes.Systems.Walkmesh;

namespace OdysseyDeveloperTerminal
{
    internal static class TerminalRegressionTests
    {
        private static int checks;
        private static void Check(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); checks++; }
        private static string Quote(string path) { return "\"" + path.Replace("\"", "\"\"") + "\""; }

        private static string Command(TerminalShell shell, string command, bool succeeds)
        {
            TextWriter previousOutput = Console.Out, previousError = Console.Error;
            using (StringWriter output = new StringWriter())
            {
                int result;
                try { Console.SetOut(output); Console.SetError(output); result = shell.ExecuteLine(command); }
                finally { Console.SetOut(previousOutput); Console.SetError(previousError); }
                Check((result == 0) == succeeds, "Unexpected result for " + command + ": " + output);
                return output.ToString();
            }
        }

        internal static int Run(string root)
        {
            checks = 0;
            root = Directory.CreateDirectory(Path.Combine(root, "terminal fixtures with spaces")).FullName;
            string[] tokens = CommandLine.Parse("sdk eval 'Console.WriteLine(\"hello\");' \"C:\\a b\\\" \"\"");
            Check(tokens.Length == 5 && tokens[2] == "Console.WriteLine(\"hello\");" &&
                tokens[3] == "C:\\a b\\" && tokens[4] == "", "Quoted Windows paths and empty arguments must survive parsing.");
            Check(CommandLine.Parse("x \"a\"\"b\"")[1] == "a\"b", "Doubled quote escaping failed.");
            bool rejected = false;
            try { CommandLine.Parse("x 'unclosed"); } catch (ArgumentException) { rejected = true; }
            Check(rejected, "Unclosed quotes must be rejected.");

            using (TerminalShell shell = new TerminalShell())
            {
                Command(shell, "help", true);
                Command(shell, "help editor", true);
                Command(shell, "unknown", false);
                Command(shell, "version extra", false);
                Command(shell, "sdk eval 'unterminated", false);
                Check(Command(shell, "version", true).Contains("32-bit"), "Error recovery must leave the terminal usable.");
                Command(shell, "game use 3", false);
                Command(shell, "game info", true);
                Command(shell, "resource list", false);
                Command(shell, "demo all", true);
                Check(shell.Session.Gff != null && shell.Session.Table.Rows.Count == 2 &&
                    shell.Session.Maps.Count == 42 && shell.Session.Model.NodeCount == 1,
                    "Demonstrations must populate actual session SDK objects.");

                string map = Path.Combine(root, "maps.xml");
                Command(shell, "map save " + Quote(map), true);
                byte[] original = File.ReadAllBytes(map);
                Command(shell, "map save " + Quote(map), false);
                Check(original.SequenceEqual(File.ReadAllBytes(map)), "Existing exports must remain byte-for-byte unchanged.");
                Command(shell, "map load " + Quote(map), true);
                Command(shell, "map list", true);

                string table = Path.Combine(root, "table.2da");
                Command(shell, "2da set 0 label \"Edited Label\"", true);
                Command(shell, "2da save " + Quote(table), true);
                Command(shell, "2da open " + Quote(table), true);
                Check(Command(shell, "2da get 0 label", true).Contains("Edited Label"), "2DA edits must round-trip.");
                Command(shell, "2da csv " + Quote(Path.Combine(root, "table.csv")), true);
                Command(shell, "2da show -1", false);
                Command(shell, "2da show 0 1", true);

                string gff = Path.Combine(root, "item.uti");
                Command(shell, "gff set Tag \"Changed Tag\"", true);
                Command(shell, "gff validate", true);
                Command(shell, "gff save " + Quote(gff), true);
                Command(shell, "gff open " + Quote(gff), true);
                Check(Command(shell, "gff get Tag", true).Contains("Changed Tag"), "GFF edits must round-trip.");
                Command(shell, "gff save " + Quote(gff), false);
                Command(shell, "gff new UTI", true);
                Command(shell, "gff fields", true);

                foreach (string editor in new[] { "utc", "uti", "utd", "utp", "utm", "uts", "utt", "utw" })
                {
                    Command(shell, "editor new " + editor, true);
                    Command(shell, "editor set Tag demo", true);
                    Check(Command(shell, "editor get Tag", true).Contains("demo"), "Typed editor setter failed: " + editor);
                }
                Command(shell, "editor set TemplateResRef demo_waypoint", true);
                Command(shell, "editor properties Tag", true);
                Command(shell, "editor validate", true);
                string waypoint = Path.Combine(root, "waypoint.utw");
                Command(shell, "editor save " + Quote(waypoint), true);
                Command(shell, "editor open " + Quote(waypoint), true);
                Check(Command(shell, "editor get Tag", true).Contains("demo"), "Typed editor save/reload failed.");
                Command(shell, "editor set NoSuchProperty 1", false);

                string tlk = Path.Combine(root, "dialog.tlk");
                using (clsDialogTlk talk = new clsDialogTlk())
                {
                    talk.AddTalkEntry(1, "Odyssey terminal fixture", "");
                    File.WriteAllBytes(tlk, talk.BuildTalkTable());
                }
                Command(shell, "tlk open " + Quote(tlk), true);
                Check(Command(shell, "tlk get 0", true).Contains("Odyssey terminal fixture"), "TLK lookup failed.");
                Command(shell, "tlk find Odyssey", true);
                string localizedCreature = Path.Combine(root, "localized.utc");
                var creature = new clsUTC(0);
                creature.AddSimpleField("FirstName", GFFField.GFF_CExoLocString,
                    new GFFExoLocString("") { StringRef = 0 });
                File.WriteAllBytes(localizedCreature, creature.ToByteArray("UTC"));
                Command(shell, "editor open " + Quote(localizedCreature), true);
                Check(Command(shell, "editor get FirstName", true).Contains("Odyssey terminal fixture"),
                    "Typed editors must resolve localized names through the loaded dialogue table.");
                Check(Command(shell, "editor get IsDirectEdit", true).Contains("False"),
                    "Reading localized game data must not enable direct file editing.");

                string model = Path.Combine(root, "model.gltf");
                Command(shell, "model export " + Quote(model), true);
                Check(File.ReadAllText(model).Contains("asset"), "glTF export must contain an asset.");
                string ascii = Path.Combine(root, "model.mdl");
                File.WriteAllText(ascii, "newmodel fixture\nsetsupermodel fixture NULL\nclassification character\nsetanimationscale 1\nbeginmodelgeom fixture\nnode dummy fixture\nparent NULL\nposition 0 0 0\norientation 0 0 1 0\nendnode\nendmodelgeom fixture\ndonemodel fixture\n");
                Command(shell, "model open " + Quote(ascii), true);
                Command(shell, "model info", true);
                Command(shell, "model animations", true);

                clsImageSystem image = new clsImageSystem();
                image.SetupPixelData(new byte[] { 0, 0, 255 }, 1, 1, 24, "fixture");
                shell.Session.Image = image;
                string png = Path.Combine(root, "texture.png");
                Command(shell, "image export " + Quote(png), true);
                Command(shell, "image open " + Quote(png), true);
                Check(shell.Session.Image.XSize == 1 && shell.Session.Image.YSize == 1, "Image conversion must preserve dimensions.");
                Command(shell, "image export " + Quote(png), false);

                shell.Session.Walkmesh = new clsBWM(new[] { new clsBWM.vert(0, 0, 0),
                    new clsBWM.vert(1, 0, 0), new clsBWM.vert(0, 1, 0) }, new[] { new clsBWM.face(0, 1, 2) });
                string bwm = Path.Combine(root, "mesh.wok");
                Command(shell, "walkmesh validate", true);
                Command(shell, "walkmesh save " + Quote(bwm), true);
                Command(shell, "walkmesh open " + Quote(bwm), true);
                Command(shell, "walkmesh ascii " + Quote(Path.Combine(root, "mesh.ascii")), true);
                Check(Command(shell, "bytes find " + Quote(bwm) + " '42 57 4D'", true).Contains("Offset: 0"), "SDK byte search failed.");
                Command(shell, "bytes show " + Quote(bwm) + " 0 16", true);

                string game = Directory.CreateDirectory(Path.Combine(root, "game")).FullName;
                RegressionTests.WriteGame(game, "sample", 10);
                Command(shell, "game set 1 " + Quote(game), true);
                Command(shell, "resource list sample", true);
                string resource = Path.Combine(root, "resource.bin");
                Command(shell, "resource extract sample 2da " + Quote(resource), true);
                Check(File.ReadAllBytes(resource)[0] == 10, "Game resource extraction failed.");
                Command(shell, "cache clear", true);
                string resourceDemo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Demos", "InspectResource.cs");
                Command(shell, "sdk run " + Quote(resourceDemo) + " sample 2da", true);
                Check(((byte[])shell.Session.Variables["lastResource"])[0] == 10, "Resource demo must use the configured session.");
                string rim = Path.Combine(root, "archive.rim");
                RegressionTests.WriteRim(rim, "fixture", 80, 0);
                Command(shell, "archive list " + Quote(rim), true);
                string extracted = Path.Combine(root, "extracted.bin");
                Command(shell, "archive extract " + Quote(rim) + " fixture 2da " + Quote(extracted), true);
                Check(File.ReadAllBytes(extracted)[0] == 80, "Archive extraction failed.");

                Command(shell, "sdk types ModelDocument", true);
                Command(shell, "sdk members clsUTCEditor Tag", true);
                Command(shell, "sdk examples Map", true);
                Command(shell, "sdk eval 'session.Variables[\"answer\"] = 42;'", true);
                Check((int)shell.Session.Variables["answer"] == 42, "SDK scripts must share session objects.");
                Command(shell, "sdk eval 'this is invalid code;'", false);
                Command(shell, "sdk eval 'throw new InvalidOperationException(\"fixture failure\");'", false);
                Command(shell, "version", true);
                string script = Path.Combine(root, "example.cs");
                File.WriteAllText(script, "Console.WriteLine(args[0]); session.Variables[\"argument\"] = args[0];");
                Command(shell, "sdk run " + Quote(script) + " 'argument with spaces'", true);
                Check((string)shell.Session.Variables["argument"] == "argument with spaces", "SDK script arguments must survive tokenization.");

                string batch = Path.Combine(root, "commands.odyssey");
                File.WriteAllText(batch, "# fixture\nversion\nunknown\nsdk eval 'session.Variables[\"shouldNotRun\"] = true;'\n");
                Command(shell, "run " + Quote(batch), false);
                Check(!shell.Session.Variables.ContainsKey("shouldNotRun"), "Batch must stop at the first failure.");
                Command(shell, "plugin load " + Quote(Path.Combine(root, "plugins")), true);
                Command(shell, "plugin list", true);
                string demos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Demos");
                Command(shell, "sdk run " + Quote(Path.Combine(demos, "Creature.cs")) + " 'Sample Creature'", true);
                Command(shell, "sdk run " + Quote(Path.Combine(demos, "LivingSdkExamples.cs")), true);
                Command(shell, "run " + Quote(Path.Combine(demos, "QuickStart.odyssey")), true);
                Command(shell, "quit", true);
                Check(shell.ExitRequested, "Quit must close the session.");
            }
            return checks;
        }
    }
}
