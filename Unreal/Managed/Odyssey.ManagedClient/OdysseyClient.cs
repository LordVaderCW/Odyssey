// Odyssey SDK: OdysseyClient.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Odyssey.ManagedClient;

/// <summary>
/// Managed connection to the .NET Framework Odyssey host. The host remains x86,
/// including its FMOD dependency; this client can run in a 64-bit process.
/// Each instance owns a session. No game paths or commands are executed at startup.
/// </summary>
public sealed class OdysseyClient : IAsyncDisposable
{
    /// <summary>Stores the gate.</summary>
    private readonly SemaphoreSlim gate = new(1, 1);
    /// <summary>Stores the timeout.</summary>
    private readonly TimeSpan timeout;
    /// <summary>Stores the process.</summary>
    private Process? process;
    /// <summary>Stores the error reader.</summary>
    private Task? errorReader;
    /// <summary>Stores the diagnostics.</summary>
    private readonly StringBuilder diagnostics = new();
    /// <summary>Stores the lifetime.</summary>
    private readonly CancellationTokenSource lifetime = new();
    /// <summary>Stores the next id.</summary>
    private int nextId;
    /// <summary>Stores the disposed.</summary>
    private bool disposed;

    /// <summary>Creates a pipe client with the selected command timeout.</summary>
    /// <param name="commandTimeout">Timeout between 1 second and 10 minutes, inclusive. Null selects 60 seconds.</param>
    /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: Timeout must be between 1 second and 10 minutes..</exception>
    public OdysseyClient(TimeSpan? commandTimeout = null)
    {
        timeout = commandTimeout ?? TimeSpan.FromSeconds(60);
        if (timeout < TimeSpan.FromSeconds(1) || timeout > TimeSpan.FromMinutes(10))
            throw new ArgumentOutOfRangeException(nameof(commandTimeout), "Timeout must be between 1 second and 10 minutes.");
    }

    /// <summary>Gets whether the client currently owns a terminal process that has not exited.</summary>
    public bool IsConnected
    {
        get
        {
            try { return process is { HasExited: false }; }
            catch (InvalidOperationException) { return false; }
        }
    }

    /// <summary>Starts the specified terminal with --mcp and negotiates a private stdio session.</summary>
    /// <param name="executable">The executable value.</param>
    /// <param name="cancellation">The token used to request cancellation. The default is default.</param>
    /// <returns>A task that completes when the MCP session is ready.</returns>
    /// <exception cref="InvalidOperationException">An explicit check fails: Disconnect before changing the Odyssey host..</exception>
    /// <exception cref="FileNotFoundException">An explicit check fails: Odyssey terminal executable was not found..</exception>
    /// <exception cref="InvalidDataException">An explicit check fails: The host returned an unsupported MCP protocol version..</exception>
    /// <remarks>Each client owns its child process. Disconnect before changing the executable. Cancellation or transport failure during connection closes the attempted session. No game commands are executed at startup.</remarks>
    public async Task ConnectAsync(string executable, CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executable);
        await gate.WaitAsync(cancellation).ConfigureAwait(false);
        bool connecting = false;
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (IsConnected) throw new InvalidOperationException("Disconnect before changing the Odyssey host.");
            connecting = true;
            await StopProcessAsync().ConfigureAwait(false);
            executable = Path.GetFullPath(executable);
            if (!File.Exists(executable)) throw new FileNotFoundException("Odyssey terminal executable was not found.", executable);
            var start = new ProcessStartInfo(executable)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardInputEncoding = new UTF8Encoding(false),
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(executable)!
            };
            start.ArgumentList.Add("--mcp");
            process = Process.Start(start) ?? throw new IOException("Could not start the Odyssey terminal.");
            diagnostics.Clear();
            errorReader = DrainErrorsAsync(process);
            using var deadline = Deadline(cancellation);
            var result = await ExchangeAsync("initialize", new
            {
                protocolVersion = "2025-11-25",
                capabilities = new { },
                clientInfo = new { name = "odyssey-managed-client", version = "0.1.0" }
            }, deadline.Token).ConfigureAwait(false);
            if (result.GetProperty("protocolVersion").GetString() != "2025-11-25")
                throw new InvalidDataException("The host returned an unsupported MCP protocol version.");
            await SendAsync(new { jsonrpc = "2.0", method = "notifications/initialized" }, deadline.Token).ConfigureAwait(false);
        }
        catch when (connecting)
        {
            await StopProcessAsync().ConfigureAwait(false);
            throw;
        }
        finally { gate.Release(); }
    }

    /// <summary>Runs one terminal command. Scripts and plugins retain normal file/process access.</summary>
    /// <param name="command">The command value.</param>
    /// <param name="cancellation">The token used to request cancellation. The default is default.</param>
    /// <returns>The value of <c>CallAsync(&quot;terminal_execute&quot;, new { command }, cancellation)</c>.</returns>
    public Task<OdysseyResult> ExecuteAsync(string command, CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command);
        if (command.Length > 32768) throw new ArgumentException("A command may contain at most 32768 characters.", nameof(command));
        return CallAsync("terminal_execute", new { command }, cancellation);
    }

    /// <summary>Performs the help async operation.</summary>
    /// <param name="topic">The topic value. The default is &quot;&quot;.</param>
    /// <param name="cancellation">The token used to request cancellation. The default is default.</param>
    /// <returns>The resulting <c>Task&lt;OdysseyResult&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    public Task<OdysseyResult> HelpAsync(string topic = "", CancellationToken cancellation = default)
        => CallAsync("terminal_help", new { topic }, cancellation);

    /// <summary>Discards unsaved session state and configured game paths.</summary>
    /// <param name="cancellation">The token used to request cancellation. The default is default.</param>
    /// <returns>The resulting <c>Task&lt;OdysseyResult&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    public Task<OdysseyResult> ResetAsync(CancellationToken cancellation = default)
        => CallAsync("terminal_reset", new { }, cancellation);

    /// <summary>Configures game async.</summary>
    /// <param name="game">The game value.</param>
    /// <param name="directory">The directory value.</param>
    /// <param name="cancellation">The token used to request cancellation. The default is default.</param>
    /// <returns>The value of <c>ExecuteAsync($&quot;game set {game} {Quote(Path.GetFullPath(directory))}&quot;, cancellation)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: Game must be 1 or 2..</exception>
    public Task<OdysseyResult> ConfigureGameAsync(int game, string directory, CancellationToken cancellation = default)
    {
        if (game is not (1 or 2)) throw new ArgumentOutOfRangeException(nameof(game), "Game must be 1 or 2.");
        return ExecuteAsync($"game set {game} {Quote(Path.GetFullPath(directory))}", cancellation);
    }

    /// <summary>Performs the quote operation.</summary>
    /// <param name="argument">The argument value.</param>
    /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    public static string Quote(string argument)
        => "\"" + (argument ?? throw new ArgumentNullException(nameof(argument))).Replace("\"", "\"\"") + "\"";

    /// <summary>Performs the call async operation.</summary>
    /// <param name="name">The name value.</param>
    /// <param name="arguments">The arguments value.</param>
    /// <param name="cancellation">The token used to request cancellation.</param>
    /// <returns>The value of <c>result</c>.</returns>
    /// <exception cref="InvalidOperationException">An explicit check fails: Connect to Odyssey first. A stopped process cannot retain its previous session state..</exception>
    /// <exception cref="InvalidDataException">An explicit check fails: The host returned inconsistent command status..</exception>
    /// <exception cref="TimeoutException">An explicit check fails: The Odyssey command timed out. The host was stopped and in-memory session state was lost..</exception>
    private async Task<OdysseyResult> CallAsync(string name, object arguments, CancellationToken cancellation)
    {
        await gate.WaitAsync(cancellation).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (!IsConnected) throw new InvalidOperationException("Connect to Odyssey first. A stopped process cannot retain its previous session state.");
            using var deadline = Deadline(cancellation);
            var response = await ExchangeAsync("tools/call", new { name, arguments }, deadline.Token).ConfigureAwait(false);
            var data = response.GetProperty("structuredContent");
            var result = new OdysseyResult(data.GetProperty("exitCode").GetInt32(),
                data.GetProperty("stdout").GetString() ?? "", data.GetProperty("stderr").GetString() ?? "",
                data.GetProperty("truncated").GetBoolean());
            if (response.GetProperty("isError").GetBoolean() && result.Success)
                throw new InvalidDataException("The host returned inconsistent command status.");
            return result;
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested && !lifetime.IsCancellationRequested)
        {
            await StopProcessAsync().ConfigureAwait(false);
            throw new TimeoutException("The Odyssey command timed out. The host was stopped and in-memory session state was lost.");
        }
        catch
        {
            await StopProcessAsync().ConfigureAwait(false);
            throw;
        }
        finally { gate.Release(); }
    }

    /// <summary>Performs the deadline operation.</summary>
    /// <param name="cancellation">The token used to request cancellation.</param>
    /// <returns>The value of <c>source</c>.</returns>
    private CancellationTokenSource Deadline(CancellationToken cancellation)
    {
        var source = CancellationTokenSource.CreateLinkedTokenSource(cancellation, lifetime.Token);
        source.CancelAfter(timeout);
        return source;
    }

    /// <summary>Performs the send async operation.</summary>
    /// <param name="request">The request value.</param>
    /// <param name="cancellation">The token used to request cancellation.</param>
    /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    private async Task SendAsync(object request, CancellationToken cancellation)
    {
        string json = JsonSerializer.Serialize(request);
        await process!.StandardInput.WriteLineAsync(json.AsMemory(), cancellation).ConfigureAwait(false);
        await process.StandardInput.FlushAsync(cancellation).ConfigureAwait(false);
    }

    /// <summary>Performs the exchange async operation.</summary>
    /// <param name="method">The method value.</param>
    /// <param name="parameters">The parameters value.</param>
    /// <param name="cancellation">The token used to request cancellation.</param>
    /// <returns>The value of <c>root.GetProperty(&quot;result&quot;).Clone()</c>.</returns>
    /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
    /// <exception cref="InvalidDataException">An explicit check fails: Invalid JSON-RPC version.; Unexpected Odyssey response identifier..</exception>
    /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
    private async Task<JsonElement> ExchangeAsync(string method, object parameters, CancellationToken cancellation)
    {
        int id = ++nextId;
        await SendAsync(new { jsonrpc = "2.0", id, method, @params = parameters }, cancellation).ConfigureAwait(false);
        while (true)
        {
            string? line = await ReadBoundedLineAsync(process!.StandardOutput, cancellation).ConfigureAwait(false);
            if (line == null)
            {
                string detail;
                lock (diagnostics) detail = diagnostics.ToString();
                throw new IOException("The Odyssey host exited. " + detail);
            }
            using var message = JsonDocument.Parse(line);
            var root = message.RootElement;
            if (root.GetProperty("jsonrpc").GetString() != "2.0") throw new InvalidDataException("Invalid JSON-RPC version.");
            if (!root.TryGetProperty("id", out var responseId)) continue;
            if (responseId.GetInt32() != id) throw new InvalidDataException("Unexpected Odyssey response identifier.");
            if (root.TryGetProperty("error", out var error))
                throw new InvalidOperationException("Odyssey protocol error: " + error.GetProperty("message").GetString());
            return root.GetProperty("result").Clone();
        }
    }

    /// <summary>Reads bounded line async.</summary>
    /// <param name="reader">The reader value.</param>
    /// <param name="cancellation">The token used to request cancellation.</param>
    /// <returns>The resulting <c>Task&lt;string?&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    /// <exception cref="InvalidDataException">An explicit check fails: Odyssey response exceeded 4 MiB characters..</exception>
    private static async Task<string?> ReadBoundedLineAsync(StreamReader reader, CancellationToken cancellation)
    {
        // StreamReader handles UTF-8 split across pipe reads. Reading one character
        // from its buffered reader bounds allocations even if a host floods stdout.
        var line = new StringBuilder();
        char[] character = new char[1];
        while (await reader.ReadAsync(character.AsMemory(), cancellation).ConfigureAwait(false) != 0)
        {
            if (character[0] == '\n') return line.ToString();
            if (line.Length >= 4 * 1024 * 1024) throw new InvalidDataException("Odyssey response exceeded 4 MiB characters.");
            line.Append(character[0]);
        }
        return line.Length == 0 ? null : line.ToString();
    }

    /// <summary>Performs the drain errors async operation.</summary>
    /// <param name="child">The child value.</param>
    /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    private async Task DrainErrorsAsync(Process child)
    {
        char[] buffer = new char[2048];
        try
        {
            int read;
            while ((read = await child.StandardError.ReadAsync(buffer).ConfigureAwait(false)) > 0)
                lock (diagnostics)
                    diagnostics.Append(buffer, 0, Math.Min(read, 65536 - diagnostics.Length));
        }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
    }

    /// <summary>Stops process async.</summary>
    /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    private async Task StopProcessAsync()
    {
        var child = process;
        process = null;
        if (child == null) return;
        try
        {
            try { child.StandardInput.Close(); } catch (IOException) { }
            using var grace = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
            try { await child.WaitForExitAsync(grace.Token).ConfigureAwait(false); }
            catch (OperationCanceledException)
            {
                if (!child.HasExited) child.Kill(entireProcessTree: true);
                await child.WaitForExitAsync().ConfigureAwait(false);
            }
            if (errorReader != null) await errorReader.ConfigureAwait(false);
        }
        finally { child.Dispose(); errorReader = null; }
    }

    /// <summary>Releases resources used by async.</summary>
    /// <returns>The resulting <c>ValueTask</c> value. Detailed return conditions are not yet documented for this overload.</returns>
    public async ValueTask DisposeAsync()
    {
        lifetime.Cancel();
        await gate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (disposed) return;
            disposed = true;
            await StopProcessAsync().ConfigureAwait(false);
        }
        finally { gate.Release(); }
    }
}
