using System;

namespace OdysseyDeveloperTerminal
{
    internal static class Program
    {
        private static int Main(string[] args)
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
