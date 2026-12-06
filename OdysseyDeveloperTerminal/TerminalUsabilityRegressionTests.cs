// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDeveloperTerminal
{
    internal static class TerminalUsabilityRegressionTests
    {
        private static int checks;
        private static void Check(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); checks++; }
        private static void Key(InteractivePrompt prompt, ConsoleKey key)
        { prompt.ApplyKey(new ConsoleKeyInfo('\0', key, false, false, false)); }
        private static void Type(InteractivePrompt prompt, string text)
        { foreach (char c in text) prompt.ApplyKey(new ConsoleKeyInfo(c, ConsoleKey.A, false, false, false)); }
        private static string RunCommand(TerminalShell shell, string command, bool success)
        {
            var previousOut = Console.Out; var previousError = Console.Error;
            using (var capture = new StringWriter())
            {
                int code;
                try { Console.SetOut(capture); Console.SetError(capture); code = shell.ExecuteLine(command); }
                finally { Console.SetOut(previousOut); Console.SetError(previousError); }
                Check((code == 0) == success, command + ": " + capture);
                return capture.ToString();
            }
        }
        internal static int Run(string root)
        {
            checks = 0;
            var prompt = new InteractivePrompt(new object(), new StringReader(""));
            Type(prompt, "draft"); Key(prompt, ConsoleKey.UpArrow); Key(prompt, ConsoleKey.DownArrow);
            Check(prompt.PendingText == "draft", "Empty history must preserve input.");
            Check(prompt.AcceptLine() == "draft", "AcceptLine must return the entered command.");
            Type(prompt, "version"); prompt.AcceptLine();
            Type(prompt, "version"); prompt.AcceptLine();
            Type(prompt, "  "); prompt.AcceptLine();
            Type(prompt, "help inspect"); prompt.AcceptLine();
            Type(prompt, "unfinished"); Key(prompt, ConsoleKey.LeftArrow);
            Key(prompt, ConsoleKey.DownArrow);
            Check(prompt.PendingText == "unfinished", "Down outside history must not erase a draft.");
            Key(prompt, ConsoleKey.UpArrow); Check(prompt.PendingText == "help inspect", "Up must recall newest command.");
            Key(prompt, ConsoleKey.UpArrow); Check(prompt.PendingText == "version", "Up must recall older command.");
            Key(prompt, ConsoleKey.UpArrow); Check(prompt.PendingText == "draft", "Blank and consecutive duplicate commands must be skipped.");
            Key(prompt, ConsoleKey.UpArrow); Check(prompt.PendingText == "draft", "Up at oldest entry must clamp.");
            Key(prompt, ConsoleKey.DownArrow); Key(prompt, ConsoleKey.DownArrow); Key(prompt, ConsoleKey.DownArrow);
            Type(prompt, "!"); Check(prompt.PendingText == "unfinishe!d", "Down must restore the unfinished draft and caret.");
            Key(prompt, ConsoleKey.UpArrow); Type(prompt, " --details");
            Check(prompt.AcceptLine() == "help inspect --details", "Recalled commands must be editable and submittable.");
            Key(prompt, ConsoleKey.UpArrow); Key(prompt, ConsoleKey.UpArrow);
            Check(prompt.PendingText == "help inspect", "Editing a recalled command must not modify the original history entry.");
            var previous = Console.Out;
            using (var capture = new StringWriter())
            {
                try { Console.SetOut(capture); prompt.BeginConnection("version"); prompt.EndConnection(); }
                finally { Console.SetOut(previous); }
            }
            Check(prompt.PendingText == "help inspect", "Connection output must preserve history selection.");
            Key(prompt, ConsoleKey.DownArrow); Key(prompt, ConsoleKey.DownArrow);
            Check(prompt.PendingText == "", "After submission the draft must be empty.");
            for (int i = 0; i <= InteractivePrompt.HistoryLimit; i++) { Type(prompt, "command " + i); prompt.AcceptLine(); }
            for (int i = 0; i <= InteractivePrompt.HistoryLimit; i++) Key(prompt, ConsoleKey.UpArrow);
            Check(prompt.PendingText == "command 1", "History must keep only the newest 200 commands.");

            root = Directory.CreateDirectory(Path.Combine(root, "readable inspections")).FullName;
            string image1 = Path.Combine(root, "one.tga"), image2 = Path.Combine(root, "two.tga"), mesh = Path.Combine(root, "room.mdx");
            File.WriteAllBytes(image1, new byte[8]); File.WriteAllBytes(image2, new byte[8]); File.WriteAllBytes(mesh, new byte[8]);
            var gff = new clsGFF(1); gff.AddFieldToStructure(gff.RootStructure, "TemplateResRef", GFFField.GFF_CResRef, "original");
            string creature = Path.Combine(root, "renamed.utc"); File.WriteAllBytes(creature, gff.ToByteArray("UTC "));
            string archive = Path.Combine(root, "review.mod");
            clsERF.CreateArchive(archive, "MOD", UInt32.MaxValue, new ERFLocalizedString[0], new[] { image1, image2, mesh, creature });
            using (var shell = new TerminalShell())
            {
                string command = "inspect headers \"" + archive + "\"";
                string output = RunCommand(shell, command, true);
                Check(output.Contains("4 resources read: 1 had header checks; 3 were not checked"), "Header coverage must distinguish checked and skipped resources.");
                Check(output.Contains(".tga (2 files)") && output.Contains(".mdx (1 file)"), "Skipped formats must be grouped.");
                Check(output.Split(new[] { "[WARN]" }, StringSplitOptions.None).Length == 2 && output.Contains("renamed.utc") && output.Contains("\"original\""), "Only the real name difference should generate a warning, with its filename and internal name.");
                Check(!output.Contains("header ASCII") && !output.Contains("runtime safety not established"), "Default output must omit repeated raw headers and boilerplate.");
                Check(RunCommand(shell, command + " --details", true).Contains("header ASCII"), "Details must retain raw header evidence.");
                string skippedOutput = RunCommand(shell, "inspect header \"" + image1 + "\"", true);
                Check(!skippedOutput.Contains("[OK]") && !skippedOutput.Contains("[WARN]") && skippedOutput.Contains("not checked"), "Unsupported-only input must not be reported as validated or faulty.");
                RunCommand(shell, command + " typo", false);
                File.WriteAllBytes(creature, new byte[8]);
                string badOutput = RunCommand(shell, "inspect header \"" + creature + "\"", false);
                Check(badOutput.Contains("renamed.utc") && badOutput.Contains("UTC V3.2") && badOutput.Contains("file starts with"), "Errors must show the file, expected header and actual header.");
            }
            return checks;
        }
    }
}
