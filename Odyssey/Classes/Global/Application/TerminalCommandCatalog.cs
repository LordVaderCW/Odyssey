// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
namespace Odyssey.Classes.Global.Application
{
    /// <summary>Top-level SDK terminal command suggestions. Arguments are validated by the running terminal.</summary>
    public static class TerminalCommandCatalog
    {
        /// <summary>Returns an independent array of commands supported by the matching terminal build.</summary>
        public static string[] Names { get { return new string[] { "help", "game", "resource", "archive", "types", "cache", "gff", "editor", "2da", "tlk", "map", "model", "image", "walkmesh", "bytes", "audio", "plugin", "unreal", "sdk", "inspect", "demo", "run", "selftest", "version", "clear", "exit" }; } }
        /// <summary>Returns matching root names only; does not execute a command or complete filenames.</summary>
        public static string[] Complete(string prefix) { var matches = new List<string>(); foreach (string name in Names) if (name.StartsWith(prefix ?? "",StringComparison.OrdinalIgnoreCase)) matches.Add(name); return matches.ToArray(); }
    }
}
