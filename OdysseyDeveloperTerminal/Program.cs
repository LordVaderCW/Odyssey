// Odyssey SDK: Program.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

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
                if (args.Length > 0 && args[0] == "--connect") return TerminalCommandConnection.RunClient(args);
                if (args.Length == 1 && args[0] == "--connections") return TerminalCommandConnection.ListConnections();
                using (TerminalShell shell = new TerminalShell())
                {
                    bool disableConnection = args.Length == 1 && args[0] == "--no-connection";
                    if (args.Length != 0 && !disableConnection)
                        return shell.Execute(args);

                    TerminalOutput.Banner();
                    object commandGate = new object();
                    // Capture once: remote SDK scripts receive EOF instead of consuming the user's input.
                    TextReader localInput = Console.In;
                    var prompt = new InteractivePrompt(commandGate, localInput);
                    using (TerminalCommandConnection connection = disableConnection ? null : new TerminalCommandConnection(shell, commandGate, prompt))
                    {
                        if (connection != null) connection.Start();
                        while (!shell.ExitRequested)
                        {
                            string line = prompt.ReadLine();
                            if (line == null) break;
                            lock (commandGate) shell.ExecuteLine(line);
                        }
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
