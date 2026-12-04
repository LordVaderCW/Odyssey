using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace OdysseyDeveloperTerminal
{
    internal static class TerminalOutput
    {
        private static readonly object Sync = new object();
        private static readonly TextWriter StandardOutput = Console.Out;
        private static readonly TextWriter StandardError = Console.Error;

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetStdHandle(int handle);
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetConsoleMode(IntPtr handle, out uint mode);

        // Capture the original writers before regression tests or scripts redirect them.
        internal static void Initialize() { }

        private static bool IsConsole(bool error)
        {
            if (!Object.ReferenceEquals(error ? Console.Error : Console.Out,
                error ? StandardError : StandardOutput)) return false;
            uint mode;
            try { return GetConsoleMode(GetStdHandle(error ? -12 : -11), out mode); }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }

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

        private static void Write(string text, ConsoleColor? color, bool error, bool newline)
        {
            lock (Sync)
            {
                TextWriter writer = error ? Console.Error : Console.Out;
                bool useColor = color.HasValue && IsConsole(error);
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

        internal static void Banner()
        {
            Heading("ODYSSEY / SDK Demonstration Terminal");
            Line("C# / .NET Framework 4.0 / " + (IntPtr.Size * 8) + "-bit");
            Note("help       Browse commands     demo all   Explore the SDK");
            Note("help sdk   Scripting reference  exit       Close the terminal");
        }

        internal static void Prompt(string command)
        {
            Write("\nodyssey> ", ConsoleColor.Cyan, false, false);
            if (command != null) Write(command, null, false, true);
        }

        internal static void Heading(string title)
        {
            Write("", null, false, true);
            Block(title, "  ", ConsoleColor.Cyan, false);
            Write("  " + new string('-', Math.Min(Width - 4, 64)), ConsoleColor.DarkGray, false, true);
        }

        internal static void Line(object value) { Block(Convert.ToString(value, CultureInfo.InvariantCulture), "  ", null, false); }
        internal static void Line(string format, params object[] args) { Line((object)(args.Length == 0 ? format : String.Format(CultureInfo.InvariantCulture, format, args))); }
        internal static void Note(string text) { Block(text, "  ", ConsoleColor.DarkGray, false); }
        internal static void Success(string text) { Block("[OK] " + text, "  ", ConsoleColor.Green, false); }
        internal static void Success(string format, params object[] args) { Success(String.Format(CultureInfo.InvariantCulture, format, args)); }
        internal static void Warning(string text) { Block("[WARN] " + text, "  ", ConsoleColor.Yellow, false); }
        internal static void Error(string text) { Block("[ERROR] " + text, "  ", ConsoleColor.Red, true); }
        internal static void Diagnostic(string text, bool warning)
        { Block((warning ? "[WARN] " : "[ERROR] ") + text, "  ", warning ? ConsoleColor.Yellow : ConsoleColor.Red, true); }
        internal static void KeyValue(string label, object value) { Line(label + ": " + Convert.ToString(value, CultureInfo.InvariantCulture)); }
        internal static void Help(string syntax, string description)
        {
            string group = syntax.Split(' ')[0];
            string[] forms = syntax.Split(new[] { " | " }, StringSplitOptions.None);
            for (int i = 0; i < forms.Length; i++)
                Block((i == 0 ? "" : group + " ") + forms[i], "  ", ConsoleColor.Cyan, false);
            Block(description, "      ", null, false);
            Write("", null, false, true);
        }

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
                    Write("  Record " + (row + 1), ConsoleColor.Cyan, false, true);
                    for (int column = 0; column < headers.Length; column++)
                        Block(headers[column] + ": " + rows[row][column], "    ", null, false);
                    Write("", null, false, true);
                }
                if (rows.Count == 0) Note("(no entries)");
                return;
            }
            TableRow(headers, widths, ConsoleColor.Cyan);
            TableRow(widths.Select(width => new string('-', width)).ToArray(), widths, ConsoleColor.DarkGray);
            foreach (string[] row in rows) TableRow(row, widths, null);
            if (rows.Count == 0) Note("(no entries)");
        }

        // Escape control characters in tabular cells without discarding their contents.
        private static string Cell(string value)
        { return (value ?? "").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t"); }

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
