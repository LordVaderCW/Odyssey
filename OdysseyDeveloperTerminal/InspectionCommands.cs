// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Diagnostics;

namespace OdysseyDeveloperTerminal
{
    internal static class InspectionCommands
    {
        internal static void Execute(DemoSession session, string[] args)
        {
            if (args.Length < 3 || args.Length > 4)
                throw new ArgumentException("Usage: inspect header|headers <file> [--details], walkmesh <file> [room-count], ncs <file> [disassemble], or mod <archive>.");
            string kind = args[1].ToLowerInvariant(), path = args[2];
            bool header = kind == "header" || kind == "headers";
            bool details = header && args.Length == 4 && args[3] == "--details";
            if (header && args.Length == 4 && !details) throw new ArgumentException("Use --details to show individual file headers and raw bytes.");
            if (!header && kind != "walkmesh" && kind != "ncs" && args.Length != 3) throw new ArgumentException("Unexpected inspection argument.");
            if (header)
            {
                var results = new List<KeyValuePair<string, DiagnosticReport>>();
                if (kind == "headers")
                {
                    foreach (var entry in session.App.Resources.Catalog.ReadArchive(path))
                    {
                        if (entry.Length > 64 * 1024 * 1024) throw new InvalidDataException("Resource exceeds 64 MiB: " + entry.FileName);
                        results.Add(new KeyValuePair<string, DiagnosticReport>(entry.FileName,
                            ResourceHeaderInspector.Inspect(entry.FileName, session.App.Resources.Read(entry))));
                    }
                }
                else results.Add(new KeyValuePair<string, DiagnosticReport>(Path.GetFileName(path), ResourceHeaderInspector.Inspect(Path.GetFileName(path), Read(path))));
                PrintHeaders(results, details);
                if (results.Any(item => !item.Value.Passed)) throw new InvalidDataException("Header errors found. See the affected filenames above.");
                return;
            }

            DiagnosticReport report;
            if (kind == "mod") report = ModDependencyInspector.Inspect(session.App.Context, session.GameIndex, path);
            else if (kind == "walkmesh") report = WalkmeshDiagnostics.Inspect(Read(path), args.Length == 4 ? (int?)Int32.Parse(args[3]) : null);
            else if (kind == "ncs")
            {
                if (args.Length == 4 && args[3] != "disassemble") throw new ArgumentException("Expected 'disassemble'.");
                string definitions = null;
                if (session.App.Context.GetGame(session.GameIndex).IsAvailable)
                {
                    byte[] source = session.App.GetGameResource(session.GameIndex, "nwscript", "nss");
                    if (source != null) definitions = Encoding.ASCII.GetString(source);
                }
                var result = CompiledScriptInspector.Inspect(Read(path), definitions);
                report = result.Report;
                if (args.Length == 4) foreach (string line in result.Instructions) TerminalOutput.Line(line);
            }
            else throw new ArgumentException("Unknown inspection: " + kind);
            Print(report);
            if (!report.Passed) throw new InvalidDataException("Inspection found errors. See the findings above.");
        }

        private static byte[] Read(string path)
        {
            if (new FileInfo(path).Length > 64 * 1024 * 1024) throw new InvalidDataException("Inspection input exceeds 64 MiB.");
            return File.ReadAllBytes(path);
        }

        private static void PrintHeaders(List<KeyValuePair<string, DiagnosticReport>> results, bool details)
        {
            int skipped = results.Count(item => item.Value.SkippedChecks.Count > 0);
            int errors = results.Sum(item => item.Value.Errors.Count);
            int warnings = results.Sum(item => item.Value.Warnings.Count);
            TerminalOutput.Line("{0} resources read: {1} had header checks; {2} were not checked by this header inspector.", results.Count, results.Count - skipped, skipped);
            foreach (var item in results)
            {
                if (details)
                {
                    TerminalOutput.Line("");
                    TerminalOutput.Line(item.Key);
                    foreach (string check in item.Value.Checks) TerminalOutput.Line(check);
                    foreach (string skip in item.Value.SkippedChecks) TerminalOutput.Note("Not checked: " + skip);
                }
                foreach (string warning in item.Value.Warnings) TerminalOutput.Warning(item.Key + ": " + warning);
                foreach (string error in item.Value.Errors) TerminalOutput.Error(item.Key + ": " + error);
            }
            if (skipped > 0)
            {
                TerminalOutput.Line("");
                TerminalOutput.Line("Not checked by this header inspector (these are not file errors):");
                foreach (var group in results.Where(item => item.Value.SkippedChecks.Count > 0)
                    .GroupBy(item => Path.GetExtension(item.Key).ToLowerInvariant()).OrderBy(group => group.Key))
                {
                    TerminalOutput.Line("{0} ({1} {2}): {3}", group.Key.Length == 0 ? "No extension" : group.Key,
                        group.Count(), group.Count() == 1 ? "file" : "files", String.Join(" ", group.SelectMany(item => item.Value.SkippedChecks).Distinct().ToArray()));
                }
            }
            TerminalOutput.Line("");
            TerminalOutput.Line("Header errors: {0}. Name differences to review: {1}. Files not checked: {2}.", errors, warnings, skipped);
            if (results.Count == 0) TerminalOutput.Note("The archive contains no resources; no checks were performed.");
            else if (results.Count > skipped && errors == 0) TerminalOutput.Success("No header errors found in the checked resources.");
            TerminalOutput.Note("Header checks do not test gameplay. A name difference alone does not explain a crash.");
            if (!details) TerminalOutput.Note("Add --details to show each file's header text and bytes.");
        }

        private static void Print(DiagnosticReport report)
        {
            foreach (string check in report.Checks) TerminalOutput.Line(check);
            foreach (string warning in report.Warnings) TerminalOutput.Warning(warning);
            foreach (string error in report.Errors) TerminalOutput.Error(error);
            foreach (string skip in report.SkippedChecks) TerminalOutput.Line("Not checked: " + skip);
            foreach (string note in report.Notes) TerminalOutput.Note(note);
            TerminalOutput.Line("Result: {0} errors; {1} warnings to review; {2} skipped checks.", report.Errors.Count, report.Warnings.Count, report.SkippedChecks.Count);
            TerminalOutput.Note("These are file checks. Testing in the game is still required.");
        }
    }
}
