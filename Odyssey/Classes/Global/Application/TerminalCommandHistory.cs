// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Text and caret returned by history navigation.</summary>
    public sealed class TerminalHistoryLine
    {
        /// <summary>Editable command text.</summary>
        public string Text { get; internal set; }
        /// <summary>Zero-based caret position.</summary>
        public int Caret { get; internal set; }
    }
    /// <summary>Bounded session history with draft/caret restoration. Hosts serialize access; commands are never executed by history navigation.</summary>
    public sealed class TerminalCommandHistory
    {
        private readonly List<string> entries = new List<string>();
        private int position,draftCaret;
        private string draft = "";
        private int maximumEntries = 200;
        /// <summary>Maximum retained entries, from 1 to 1000. Lowering the limit immediately removes the oldest entries.</summary>
        public int MaximumEntries { get { return maximumEntries; } set { if (value < 1 || value > 1000) throw new ArgumentOutOfRangeException("value"); maximumEntries = value; Trim(); } }
        private void Trim() { if (entries.Count > maximumEntries) { int removed = entries.Count-maximumEntries; entries.RemoveRange(0,removed); position = Math.Max(0,position-removed); } }
        /// <summary>Session entries in oldest-first order.</summary>
        public ReadOnlyCollection<string> Entries { get { return entries.AsReadOnly(); } }
        /// <summary>Records a nonblank command, suppressing consecutive duplicates and retaining at most MaximumEntries entries.</summary>
        public void Add(string command)
        { if (command != null && command.Length > 32768) throw new ArgumentException("Command exceeds 32768 characters."); if (!String.IsNullOrWhiteSpace(command) && (entries.Count == 0 || entries[entries.Count-1] != command)) { entries.Add(command); Trim(); } position = entries.Count; draft = ""; draftCaret = 0; }
        /// <summary>Moves one step (-1 older, +1 newer), preserving an unfinished input and its caret.</summary>
        public TerminalHistoryLine Move(int direction,string current,int caret)
        {
            if (direction != -1 && direction != 1) throw new ArgumentOutOfRangeException("direction"); current = current ?? ""; if (current.Length > 32768) throw new ArgumentException("Draft exceeds 32768 characters."); caret = Math.Max(0,Math.Min(current.Length,caret));
            if (entries.Count == 0 || (position == entries.Count && direction > 0)) return new TerminalHistoryLine { Text = current,Caret = caret };
            if (position == entries.Count) { draft = current; draftCaret = caret; } position = Math.Max(0,Math.Min(entries.Count,position+direction));
            return position == entries.Count ? new TerminalHistoryLine { Text = draft,Caret = draftCaret } : new TerminalHistoryLine { Text = entries[position],Caret = entries[position].Length };
        }
        /// <summary>Clears retained commands and draft navigation.</summary>
        public void Clear() { entries.Clear(); position = draftCaret = 0; draft = ""; }
    }
}
