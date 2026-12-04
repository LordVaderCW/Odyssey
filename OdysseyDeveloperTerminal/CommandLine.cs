using System;
using System.Collections.Generic;
using System.Text;

namespace OdysseyDeveloperTerminal
{
    internal static class CommandLine
    {
        // Quotes group arguments; backslashes are always literal Windows path
        // characters. Double a matching quote inside a quoted argument to insert it.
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
