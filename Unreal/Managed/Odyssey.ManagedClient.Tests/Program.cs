// Odyssey SDK: Program.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using Odyssey.ManagedClient;

if (args.Length != 1 && args.Length != 3)
    throw new ArgumentException("Usage: <OdysseyDeveloperTerminal.exe> [<KotOR directory> <KotOR II directory>]");
string executable = Path.GetFullPath(args[0]);
int checks = 0;
// Records a passing assertion or throws immediately with the failed check's description.
void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException(description);
    checks++;
    Console.WriteLine("PASS: " + description);
}

Check(Environment.Is64BitProcess, "Managed client runs in a 64-bit process");
await using (var client = new OdysseyClient())
{
    await client.ConnectAsync(executable);
    Check(client.IsConnected, "Connect and initialize the MCP session");
    var version = await client.ExecuteAsync("version");
    Check(version.Success && version.Output.Contains("32-bit"), "64-bit C# client communicates with the x86 Odyssey SDK host");
    Check((await client.HelpAsync("game")).Output.Contains("game set"), "Read terminal help");
    Check((await client.ExecuteAsync("demo table")).Success, "Create in-memory demo data");
    Check((await client.ExecuteAsync("2da set 0 label \"Managed C#\"")).Success, "Edit session data");
    Check((await client.ExecuteAsync("2da get 0 label")).Output.Contains("Managed C#"), "State persists between calls");
    try { await client.ConnectAsync(executable); throw new Exception("Duplicate connect was accepted"); }
    catch (InvalidOperationException) { Check(client.IsConnected, "Duplicate connect does not destroy the existing session"); }
    Check(!(await client.ExecuteAsync("unknown-command")).Success, "Command errors return a failed result");
    Check((await client.ExecuteAsync("2da get 0 label")).Output.Contains("Managed C#"), "Command error preserves session state");
    var unicode = await client.ExecuteAsync("sdk eval 'Console.WriteLine(\"Café Ω {text}\"); Console.Error.WriteLine(\"diagnostic\");'");
    Check(unicode.Success && unicode.Output.Contains("Café Ω {text}") && unicode.Error.Contains("diagnostic"), "Capture Unicode and stderr without corrupting the protocol");
    var large = await client.ExecuteAsync("sdk eval 'Console.Write(new string((char)120, 100000));'");
    Check(large.Success && large.Truncated && large.Output.Length <= 65536, "Report bounded, truncated output");
    var parallel = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.ExecuteAsync("version")));
    Check(parallel.All(result => result.Success), "Serialize concurrent callers in one session");
    Check((await client.ResetAsync()).Success, "Reset the session");
    Check(!(await client.ExecuteAsync("2da show")).Success, "Reset discards the previous table");

    if (args.Length == 3)
        for (int game = 1; game <= 2; game++)
        {
            Check((await client.ConfigureGameAsync(game, args[game])).Success, $"Configure installed game {game}");
            Check((await client.ExecuteAsync("resource list appearance 5")).Output.Contains("appearance.2da"), $"Read game {game} resource index");
            Check((await client.ExecuteAsync("tlk open " + OdysseyClient.Quote(Path.Combine(args[game], "dialog.tlk")))).Success,
                $"Read game {game} dialogue table");
            Check((await client.ExecuteAsync("tlk get 0")).Output.Contains("Bad StrRef"), $"Read game {game} dialogue string");
            var table = await client.ExecuteAsync("sdk eval 'using (var t = cls2DABinarySerializer.Deserialize(session.App.GetGameResource(session.GameIndex, \"appearance\", \"2da\"))) { Console.WriteLine(t.Rows.Count); }'");
            Check(table.Success && table.Output.Contains(game == 1 ? "509" : "671"), $"Deserialize game {game} appearance table through the SDK");
        }
}

await using (var client = new OdysseyClient(TimeSpan.FromSeconds(2)))
{
    await client.ConnectAsync(executable);
    try
    {
        await client.ExecuteAsync("sdk eval 'System.Threading.Thread.Sleep(10000);'");
        throw new Exception("Expected a timeout");
    }
    catch (TimeoutException) { Check(!client.IsConnected, "Timeout stops the host instead of retaining an uncertain session"); }
    await client.ConnectAsync(executable);
    Check((await client.ExecuteAsync("version")).Success, "Explicit reconnect works after timeout");
    using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(600));
    try
    {
        await client.ExecuteAsync("sdk eval 'System.Threading.Thread.Sleep(10000);'", cancel.Token);
        throw new Exception("Expected cancellation");
    }
    catch (OperationCanceledException) { Check(!client.IsConnected, "Cancellation stops the active host"); }
}
Console.WriteLine($"PASS: {checks} checks. Game data was read without exports or edits.");
