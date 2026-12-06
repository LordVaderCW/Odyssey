// Odyssey SDK: TerminalOutput.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Provides terminal output functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal static class TerminalOutput
    {
        /// <summary>Stores the sync.</summary>
        private static readonly object Sync = new object();
        /// <summary>Stores the standard output.</summary>
        private static readonly TextWriter StandardOutput = Console.Out;
        /// <summary>Stores the standard error.</summary>
        private static readonly TextWriter StandardError = Console.Error;

        private static ConnectionOutputScope connectionOutput;
        private static TerminalTheme theme = new TerminalTheme();

        // Only the connection's known tee writers retain the local console destination.
        // Arbitrary script/test redirection must still disable console formatting.
        internal sealed class ConnectionOutputScope : IDisposable
        {
            internal readonly TextWriter Output = Console.Out, Error = Console.Error;
            internal readonly TextWriter LocalOutput, LocalError;
            private readonly ConnectionOutputScope previous;
            internal ConnectionOutputScope(TextWriter localOutput, TextWriter localError)
            {
                LocalOutput = localOutput; LocalError = localError;
                previous = connectionOutput; connectionOutput = this;
            }
            public void Dispose() { connectionOutput = previous; }
        }

        internal static bool HasStandardDestination(bool error)
        {
            TextWriter writer = error ? Console.Error : Console.Out;
            TextWriter standard = error ? StandardError : StandardOutput;
            if (Object.ReferenceEquals(writer, standard)) return true;
            ConnectionOutputScope route = connectionOutput;
            return route != null &&
                Object.ReferenceEquals(writer, error ? route.Error : route.Output) &&
                Object.ReferenceEquals(standard, error ? route.LocalError : route.LocalOutput);
        }

        /// <summary>Gets std handle.</summary>
        /// <param name="handle">The handle value.</param>
        /// <returns>The resulting <c>IntPtr</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetStdHandle(int handle);
        /// <summary>Gets console mode.</summary>
        /// <param name="handle">The handle value.</param>
        /// <param name="mode">Receives mode when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetConsoleMode(IntPtr handle, out uint mode);

        // Capture the original writers before regression tests or scripts redirect them.
        /// <summary>Initializes the current object.</summary>
        internal static void Initialize()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TerminalTheme.xml");
            string problem = null;
            try { theme = TerminalTheme.Load(path); }
            catch (Exception error)
            {
                if (!(error is IOException) && !(error is InvalidDataException) && !(error is UnauthorizedAccessException) && !(error is System.Xml.XmlException)) throw;
                theme = new TerminalTheme();
                problem = "Cannot load " + path + ": " + error.Message + " Using default colors.";
            }
            if (IsConsole(false))
                try
                {
                    Console.ForegroundColor = theme[ThemeColor.Text];
                    Console.BackgroundColor = theme[ThemeColor.Background];
                }
                catch (IOException) { }
            // Keep startup diagnostics off stdout, including MCP's protocol stream.
            if (problem != null) Diagnostic(problem, true);
        }

        /// <summary>Evaluates the IsConsole predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="error">The error value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool IsConsole(bool error)
        {
            if (!HasStandardDestination(error)) return false;
            uint mode;
            try { return GetConsoleMode(GetStdHandle(error ? -12 : -11), out mode); }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }

        /// <summary>Gets the width.</summary>
        private static int Width
        {
            get
            {
                if (IsConsole(false))
                    try { return Math.Max(40, Math.Min(110, Console.WindowWidth - 1)); }
                    catch (IOException) { }
                return 100;
            }
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="color">The color value.</param>
        /// <param name="error">The error value.</param>
        /// <param name="newline">The newline value.</param>
        private static void Write(string text, ConsoleColor? color, bool error, bool newline)
        {
            lock (Sync)
            {
                TextWriter writer = error ? Console.Error : Console.Out;
                color = color ?? theme[ThemeColor.Text];
                bool useColor = IsConsole(error);
                ConsoleColor previous = ConsoleColor.Gray;
                if (useColor)
                {
                    try { previous = Console.ForegroundColor; Console.ForegroundColor = color.Value; }
                    catch (IOException) { useColor = false; }
                }
                try { if (newline) writer.WriteLine(text); else writer.Write(text); }
                finally
                {
                    if (useColor)
                        try { Console.ForegroundColor = previous; }
                        catch (IOException) { }
                }
            }
        }

        /// <summary>Performs the banner operation.</summary>
        internal static void Banner()
        {
            Heading("ODYSSEY / SDK Demonstration Terminal");
            Line("C# / .NET Framework 4.8 / " + (IntPtr.Size * 8) + "-bit");
            Note("help       Browse commands     demo all   Explore the SDK");
            Note("help sdk   Scripting reference  exit       Close the terminal");
            Note("help unreal  Unreal plugin, Blueprints and asset export");
        }

        /// <summary>Performs the prompt operation.</summary>
        /// <param name="command">The command value.</param>
        internal static void Prompt(string command)
        {
            Write("\nodyssey> ", theme[ThemeColor.Prompt], false, false);
            if (command != null) Write(command, null, false, true);
        }

        internal static void InputPrompt() { Write("odyssey> ", theme[ThemeColor.Prompt], false, false); }

        /// <summary>Performs the heading operation.</summary>
        /// <param name="title">The title value.</param>
        internal static void Heading(string title)
        {
            Write("", null, false, true);
            Block(title, "  ", theme[ThemeColor.Heading], false);
            Write("  " + new string('-', Math.Min(Width - 4, 64)), theme[ThemeColor.Muted], false, true);
        }

        /// <summary>Performs the line operation.</summary>
        /// <param name="value">The value value.</param>
        internal static void Line(object value) { Block(Convert.ToString(value, CultureInfo.InvariantCulture), "  ", null, false); }
        /// <summary>Performs the line operation.</summary>
        /// <param name="format">The format value.</param>
        /// <param name="args">The args value.</param>
        internal static void Line(string format, params object[] args) { Line((object)(args.Length == 0 ? format : String.Format(CultureInfo.InvariantCulture, format, args))); }
        /// <summary>Performs the note operation.</summary>
        /// <param name="text">The text value.</param>
        internal static void Note(string text) { Block(text, "  ", theme[ThemeColor.Muted], false); }
        /// <summary>Performs the success operation.</summary>
        /// <param name="text">The text value.</param>
        internal static void Success(string text) { Block("[OK] " + text, "  ", theme[ThemeColor.Success], false); }
        /// <summary>Performs the success operation.</summary>
        /// <param name="format">The format value.</param>
        /// <param name="args">The args value.</param>
        internal static void Success(string format, params object[] args) { Success(String.Format(CultureInfo.InvariantCulture, format, args)); }
        /// <summary>Performs the warning operation.</summary>
        /// <param name="text">The text value.</param>
        internal static void Warning(string text) { Block("[WARN] " + text, "  ", theme[ThemeColor.Warning], false); }
        /// <summary>Performs the error operation.</summary>
        /// <param name="text">The text value.</param>
        internal static void Error(string text) { Block("[ERROR] " + text, "  ", theme[ThemeColor.Error], true); }
        /// <summary>Performs the diagnostic operation.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="warning">The warning value.</param>
        internal static void Diagnostic(string text, bool warning)
        { Block((warning ? "[WARN] " : "[ERROR] ") + text, "  ", theme[warning ? ThemeColor.Warning : ThemeColor.Error], true); }
        /// <summary>Performs the key value operation.</summary>
        /// <param name="label">The label value.</param>
        /// <param name="value">The value value.</param>
        internal static void KeyValue(string label, object value) { Line(label + ": " + Convert.ToString(value, CultureInfo.InvariantCulture)); }
        /// <summary>Performs the help operation.</summary>
        /// <param name="syntax">The syntax value.</param>
        /// <param name="description">The description value.</param>
        internal static void Help(string syntax, string description)
        {
            string group = syntax.Split(' ')[0];
            string[] forms = syntax.Split(new[] { " | " }, StringSplitOptions.None);
            for (int i = 0; i < forms.Length; i++)
                Block((i == 0 ? "" : group + " ") + forms[i], "  ", theme[ThemeColor.Heading], false);
            Block(description, "      ", null, false);
            Write("", null, false, true);
        }

        /// <summary>Performs the block operation.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="indent">The indent value.</param>
        /// <param name="color">The color value.</param>
        /// <param name="error">The error value.</param>
        private static void Block(string text, string indent, ConsoleColor? color, bool error)
        {
            foreach (string line in (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string remaining = line.Replace("\t", "    ");
                int width = Math.Max(20, Width - indent.Length);
                while (remaining.Length > width)
                {
                    int split = remaining.LastIndexOf(' ', width, width);
                    // Keep paths, identifiers and scalar values intact even if wider than the window.
                    if (split <= 0) break;
                    Write(indent + remaining.Substring(0, split), color, error, true);
                    remaining = remaining.Substring(split + 1);
                }
                Write(indent + remaining, color, error, true);
            }
        }

        /// <summary>Performs the table operation.</summary>
        /// <param name="headers">The headers value.</param>
        /// <param name="values">The values value.</param>
        internal static void Table(string[] headers, IEnumerable<string[]> values)
        {
            var rows = values.Select(row => row.Select(Cell).ToArray()).ToList();
            int[] widths = headers.Select((header, column) => Math.Max(Math.Max(1, header.Length),
                rows.Count == 0 ? 0 : rows.Max(row => row[column].Length))).ToArray();
            int available = Width - 4 - (headers.Length - 1) * 3;
            while (widths.Sum() > available && widths.Max() > 12)
                widths[Array.IndexOf(widths, widths.Max())]--;
            // Wide 2DA tables remain readable in a narrow console as labelled records.
            if (widths.Sum() > available)
            {
                for (int row = 0; row < rows.Count; row++)
                {
                    Write("  Record " + (row + 1), theme[ThemeColor.Heading], false, true);
                    for (int column = 0; column < headers.Length; column++)
                        Block(headers[column] + ": " + rows[row][column], "    ", null, false);
                    Write("", null, false, true);
                }
                if (rows.Count == 0) Note("(no entries)");
                return;
            }
            TableRow(headers, widths, theme[ThemeColor.Heading]);
            TableRow(widths.Select(width => new string('-', width)).ToArray(), widths, theme[ThemeColor.Muted]);
            foreach (string[] row in rows) TableRow(row, widths, null);
            if (rows.Count == 0) Note("(no entries)");
        }

        // Escape control characters in tabular cells without discarding their contents.
        /// <summary>Performs the cell operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>(value ?? &quot;&quot;).Replace(&quot;&#92;r&quot;, &quot;&#92;&#92;r&quot;).Replace(&quot;&#92;n&quot;, &quot;&#92;&#92;n&quot;).Replace(&quot;&#92;t&quot;, &quot;&#92;&#92;t&quot;)</c>.</returns>
        private static string Cell(string value)
        { return (value ?? "").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t"); }

        /// <summary>Performs the table row operation.</summary>
        /// <param name="cells">The cells value.</param>
        /// <param name="widths">The widths value.</param>
        /// <param name="color">The color value.</param>
        private static void TableRow(string[] cells, int[] widths, ConsoleColor? color)
        {
            int lines = Math.Max(1, cells.Select((cell, i) => (cell.Length + widths[i] - 1) / widths[i]).Max());
            for (int line = 0; line < lines; line++)
            {
                string[] parts = cells.Select((cell, i) => {
                    int start = line * widths[i];
                    string part = start < cell.Length ? cell.Substring(start, Math.Min(widths[i], cell.Length - start)) : "";
                    return part.PadRight(widths[i]);
                }).ToArray();
                Write("  " + String.Join(" | ", parts).TrimEnd(), color, false, true);
            }
        }
    }
}
