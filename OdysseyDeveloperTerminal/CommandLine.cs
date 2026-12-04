// Odyssey SDK: CommandLine.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Text;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Provides command line functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal static class CommandLine
    {
        // Quotes group arguments; backslashes are always literal Windows path
        // characters. Double a matching quote inside a quoted argument to insert it.
        /// <summary>Parses the current object.</summary>
        /// <param name="line">The line value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unclosed quote in command..</exception>
        internal static string[] Parse(string line)
        {
            List<string> result = new List<string>();
            StringBuilder token = new StringBuilder();
            char quote = '\0';
            bool started = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (quote != '\0')
                {
                    if (c == quote)
                    {
                        if (i + 1 < line.Length && line[i + 1] == quote)
                        { token.Append(c); i++; }
                        else quote = '\0';
                    }
                    else token.Append(c);
                }
                else if (c == '"' || c == '\'') { quote = c; started = true; }
                else if (Char.IsWhiteSpace(c))
                {
                    if (started) { result.Add(token.ToString()); token.Length = 0; started = false; }
                }
                else { token.Append(c); started = true; }
            }
            if (quote != '\0') throw new ArgumentException("Unclosed quote in command.");
            if (started) result.Add(token.ToString());
            return result.ToArray();
        }
    }
}
