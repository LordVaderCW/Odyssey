using System;
using Odyssey.Classes.Global.Application;

namespace OdysseyDeveloperTerminal
{
    internal static class Program
    {
        static int Main(string[] args)
        {
            // Arguments execute one command; no arguments opens the prompt.
            if (args.Length != 0)
            {
                bool exit;
                return Execute(args, out exit);
            }

            Console.WriteLine("Odyssey Developer Terminal");
            Console.WriteLine("Type 'help' for commands or 'exit' to close.");
            Console.WriteLine();

            while (true)
            {
                Console.Write("odyssey> ");
                string line = Console.ReadLine();
                if (line == null) // EOF, including closed redirected input.
                    return 0;

                string[] command = line.Split(
                    (char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (command.Length == 0)
                    continue;

                bool exit;
                Execute(command, out exit);
                if (exit)
                    return 0;
            }
        }

        private static int Execute(string[] args, out bool exit)
        {
            exit = false;
            if (args.Length != 1)
            {
                Console.Error.WriteLine("These commands take no arguments. Type 'help' for usage.");
                return 2;
            }

            try
            {
                // Both invocation modes share this dispatcher. Add future
                // SDK commands here and describe them in PrintHelp below.
                switch (args[0].ToLowerInvariant())
                {
                    case "help":
                    case "?":
                    case "--help":
                        PrintHelp();
                        return 0;
                    case "selftest":
                        return RegressionTests.Run();
                    case "version":
                        Console.WriteLine("Terminal: " + typeof(Program).Assembly.GetName().Version);
                        Console.WriteLine("Odyssey:  " + typeof(clsMain).Assembly.GetName().Version);
                        Console.WriteLine("Process:  " + (IntPtr.Size * 8) + "-bit");
                        return 0;
                    case "clear":
                    case "cls":
                        Console.Clear();
                        return 0;
                    case "exit":
                    case "quit":
                        exit = true;
                        return 0;
                    default:
                        Console.Error.WriteLine("Unknown command: " + args[0] + ". Type 'help' for commands.");
                        return 2;
                }
            }
            catch (Exception error)
            {
                // A failed SDK operation must not end an interactive session.
                Console.Error.WriteLine("Command failed: " + error.Message);
                return 1;
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Commands (case insensitive):");
            Console.WriteLine("  help, ?       Show available commands.");
            Console.WriteLine("  selftest      Run map and resource regression tests using temporary fixtures.");
            Console.WriteLine("  version       Show terminal/library versions and process architecture.");
            Console.WriteLine("  clear, cls    Clear the console screen.");
            Console.WriteLine("  exit, quit    Close the terminal.");
            Console.WriteLine();
            Console.WriteLine("Self-tests do not read or modify installed games or saved settings.");
            Console.WriteLine("You can also run one command directly: OdysseyDeveloperTerminal.exe selftest");
        }
    }
}
