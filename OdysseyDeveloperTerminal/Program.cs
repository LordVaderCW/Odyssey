// Odyssey SDK: Program.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Provides program functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal static class Program
    {
        /// <summary>Performs the main operation.</summary>
        /// <param name="args">The args value.</param>
        /// <returns>The value of <c>exitCode</c>.</returns>
        private static int Main(string[] args)
        {
            int exitCode = Run(args);
            // Run disposes the session before returning. Scripts or plugins may
            // have started foreground threads; they must not keep the CLI alive.
            // MCP retains its connection-controlled shutdown behavior.
            if (!(args.Length == 1 && args[0] == "--mcp"))
                Environment.Exit(exitCode);
            return exitCode;
        }

        /// <summary>Runs the current object.</summary>
        /// <param name="args">The args value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int Run(string[] args)
        {
            try
            {
                TerminalOutput.Initialize();
                if (args.Length == 1 && args[0] == "--mcp") return McpServer.Run();
                using (TerminalShell shell = new TerminalShell())
                {
                    if (args.Length != 0)
                        return shell.Execute(args);

                    TerminalOutput.Banner();
                    while (!shell.ExitRequested)
                    {
                        TerminalOutput.Prompt(null);
                        string line = Console.ReadLine();
                        if (line == null) break;
                        shell.ExecuteLine(line);
                    }
                    return 0;
                }
            }
            catch (Exception error)
            {
                TerminalOutput.Error("Terminal failed: " + error.Message);
                return 1;
            }
        }
    }
}
