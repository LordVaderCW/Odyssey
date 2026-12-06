// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Owns the editable local line while connection commands temporarily use the console.</summary>
    internal sealed class InteractivePrompt
    {
        private readonly object gate;
        private readonly TextReader input;
        private readonly bool console;
        private readonly StringBuilder buffer = new StringBuilder();
        private int cursor, startRow, painted;
        private bool visible, reading;
        private readonly List<string> history = new List<string>();
        private int historyIndex, draftCursor;
        private string draft = "";
        internal const int HistoryLimit = 200;

        internal InteractivePrompt(object gate, TextReader input)
        {
            this.gate = gate; this.input = input;
            console = !Console.IsInputRedirected && !Console.IsOutputRedirected;
        }

        internal string PendingText { get { return buffer.ToString(); } }

        // Key handling is separate from painting so preservation and editing can be tested without a console.
        internal bool ApplyKey(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.Enter: return true;
                case ConsoleKey.UpArrow: MoveHistory(-1); break;
                case ConsoleKey.DownArrow: MoveHistory(1); break;
                case ConsoleKey.LeftArrow: cursor = Math.Max(0, cursor - 1); break;
                case ConsoleKey.RightArrow: cursor = Math.Min(buffer.Length, cursor + 1); break;
                case ConsoleKey.Home: cursor = 0; break;
                case ConsoleKey.End: cursor = buffer.Length; break;
                case ConsoleKey.Backspace: if (cursor > 0) buffer.Remove(--cursor, 1); break;
                case ConsoleKey.Delete: if (cursor < buffer.Length) buffer.Remove(cursor, 1); break;
                default:
                    if (!Char.IsControl(key.KeyChar) && buffer.Length < 32768) buffer.Insert(cursor++, key.KeyChar);
                    break;
            }
            return false;
        }

        private void MoveHistory(int direction)
        {
            if (history.Count == 0) return;
            if (historyIndex == history.Count && direction > 0) return;
            if (historyIndex == history.Count && direction < 0)
            { draft = buffer.ToString(); draftCursor = cursor; }
            historyIndex = Math.Max(0, Math.Min(history.Count, historyIndex + direction));
            buffer.Clear();
            buffer.Append(historyIndex == history.Count ? draft : history[historyIndex]);
            cursor = historyIndex == history.Count ? draftCursor : buffer.Length;
        }

        internal string AcceptLine()
        {
            string line = buffer.ToString();
            if (!String.IsNullOrWhiteSpace(line) && (history.Count == 0 || history[history.Count - 1] != line))
            {
                history.Add(line);
                if (history.Count > HistoryLimit) history.RemoveAt(0);
            }
            buffer.Clear(); cursor = 0; draft = ""; draftCursor = 0; historyIndex = history.Count;
            return line;
        }

        internal string ReadLine()
        {
            if (!console) return input.ReadLine();
            lock (gate) { reading = true; Paint(); }
            while (true)
            {
                lock (gate)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        if (key.Key == ConsoleKey.Z && (key.Modifiers & ConsoleModifiers.Control) != 0 && buffer.Length == 0)
                        {
                            Erase(); reading = false; return null;
                        }
                        if (ApplyKey(key))
                        {
                            cursor = buffer.Length; Paint(); Console.WriteLine();
                            string line = AcceptLine();
                            visible = false; reading = false;
                            return line;
                        }
                        Paint();
                    }
                }
                Thread.Sleep(10);
            }
        }

        // Called under the same gate as local input and command execution.
        internal void BeginConnection(string command)
        {
            if (console && visible) Erase();
            TerminalOutput.InputPrompt();
            Console.WriteLine("[connection] " + command);
        }

        internal void EndConnection()
        {
            if (console && reading) Paint();
        }

        private void Erase()
        {
            int width = Math.Max(1, Console.BufferWidth);
            startRow = Math.Min(startRow, Console.BufferHeight - 1);
            Console.SetCursorPosition(0, startRow);
            Console.Write(new string(' ', Math.Min(painted, (Console.BufferHeight - startRow) * width - 1)));
            Console.SetCursorPosition(0, startRow);
            visible = false;
        }

        private void Paint()
        {
            if (visible) Erase();
            if (Console.CursorLeft != 0) Console.WriteLine();
            startRow = Console.CursorTop;
            string text = "odyssey> " + buffer;
            int width = Math.Max(1, Console.BufferWidth);
            // Keep the edited tail within the console's available buffer for very long pasted lines.
            int capacity = Math.Max(1, (Console.BufferHeight - 1) * width - 10);
            int skip = Math.Max(0, cursor - capacity / 2);
            if (skip > 0 || text.Length > capacity)
                text = "odyssey> " + buffer.ToString(skip, Math.Min(buffer.Length - skip, capacity));
            TerminalOutput.InputPrompt();
            Console.Write(text.Substring(9));
            painted = text.Length;
            startRow = Math.Max(0, Console.CursorTop - text.Length / width);
            int position = 9 + cursor - skip;
            Console.SetCursorPosition(position % width, Math.Min(Console.BufferHeight - 1, startRow + position / width));
            visible = true;
        }
    }
}
