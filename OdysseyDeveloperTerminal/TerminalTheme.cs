// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using Odyssey.Classes.Global.Application;
namespace OdysseyDeveloperTerminal
{
    internal enum ThemeColor { Prompt, Heading, Text, Muted, Success, Warning, Error, Background }
    /// <summary>Console adapter for the SDK palette shared with desktop hosts.</summary>
    internal sealed class TerminalTheme
    {
        private TerminalPalette palette = new TerminalPalette();
        internal ConsoleColor this[ThemeColor role] { get { return palette[(TerminalColorRole)role]; } }
        internal static TerminalTheme Load(string path) { return new TerminalTheme { palette = TerminalPalette.Load(path) }; }
    }
}
