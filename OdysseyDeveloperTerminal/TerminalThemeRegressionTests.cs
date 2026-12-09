// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Xml;

namespace OdysseyDeveloperTerminal
{
    internal static class TerminalThemeRegressionTests
    {
        private static int checks;
        private static void Check(bool condition, string message)
        { if (!condition) throw new InvalidOperationException(message); checks++; }

        internal static int Run(string root)
        {
            checks = 0;
            Check(new TerminalTheme()[ThemeColor.Prompt] == ConsoleColor.Cyan, "Default theme adapter must remain usable when startup XML is rejected.");
            string path = Path.Combine(root, "theme.xml");
            Check(TerminalTheme.Load(path)[ThemeColor.Prompt] == ConsoleColor.Cyan, "Missing theme must use defaults.");
            File.WriteAllText(path, "<OdysseyTerminalTheme version=\"1\"><Prompt>magenta</Prompt><Text>White</Text><Background>DarkBlue</Background></OdysseyTerminalTheme>");
            var theme = TerminalTheme.Load(path);
            Check(theme[ThemeColor.Prompt] == ConsoleColor.Magenta && theme[ThemeColor.Text] == ConsoleColor.White &&
                theme[ThemeColor.Background] == ConsoleColor.DarkBlue && theme[ThemeColor.Error] == ConsoleColor.Red,
                "Custom palette and omitted-role defaults must load together.");
            foreach (string xml in new[] {
                "<bad/>", "<OdysseyTerminalTheme version=\"2\"/>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt>16</Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt>1</Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt>Orange</Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt>Cyan</Prompt><Prompt>Red</Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Unknown>Red</Unknown></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt><Nested>Cyan</Nested></Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\"><Prompt>Cyan",
                "<!DOCTYPE OdysseyTerminalTheme [<!ENTITY color 'Cyan'>]><OdysseyTerminalTheme version=\"1\"><Prompt>&color;</Prompt></OdysseyTerminalTheme>",
                "<OdysseyTerminalTheme version=\"1\">" + new string(' ', 65537) + "</OdysseyTerminalTheme>"
            })
            {
                File.WriteAllText(path, xml);
                bool rejected = false;
                try { TerminalTheme.Load(path); } catch (InvalidDataException) { rejected = true; } catch (XmlException) { rejected = true; }
                Check(rejected, "Invalid theme should be rejected, not partially applied.");
            }

            TextWriter originalOut = Console.Out, originalError = Console.Error;
            try
            {
                using (var output = new StringWriter())
                using (var error = new StringWriter())
                using (var scriptOutput = new StringWriter())
                {
                    Console.SetOut(output); Console.SetError(error);
                    Check(!TerminalOutput.HasStandardDestination(false) && !TerminalOutput.HasStandardDestination(true), "Capture writers must not enable colors.");
                    using (new TerminalOutput.ConnectionOutputScope(originalOut, originalError))
                    {
                        Check(TerminalOutput.HasStandardDestination(false) && TerminalOutput.HasStandardDestination(true), "Known connection tee must retain both destinations.");
                        TextWriter teeOut = Console.Out;
                        Console.SetOut(scriptOutput);
                        Check(!TerminalOutput.HasStandardDestination(false) && TerminalOutput.HasStandardDestination(true), "Script redirection must override only its own stream.");
                        Console.SetOut(teeOut);
                        TerminalOutput.InputPrompt(); TerminalOutput.Success("test"); TerminalOutput.Warning("warning"); TerminalOutput.Error("error");
                        Check(output.ToString().Contains("odyssey> ") && output.ToString().Contains("[OK] test") &&
                            error.ToString().Contains("[ERROR] error") && !output.ToString().Contains("\x1b"), "Captured output must remain plain text with intact status labels.");
                    }
                    Check(!TerminalOutput.HasStandardDestination(false), "Connection routing must end with its scope.");
                    using (new TerminalOutput.ConnectionOutputScope(scriptOutput, scriptOutput))
                        Check(!TerminalOutput.HasStandardDestination(false), "A tee targeting a capture must not claim a console destination.");
                }
            }
            finally { Console.SetOut(originalOut); Console.SetError(originalError); }
            return checks;
        }
    }
}
