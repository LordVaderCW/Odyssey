// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml.Serialization;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;

namespace OdysseyDesktop.Services
{
    /// <summary>A persistent terminal process owned only by this desktop window. Call from a worker, one command at a time.</summary>
    public sealed class DesktopTerminal : IDisposable
    {
        private Process process;
        private string gameIdentity;
        public int ProcessId { get { try { return process == null || process.HasExited ? 0 : process.Id; } catch (InvalidOperationException) { return 0; } } }
        public string ExecutablePath { get; private set; }
        public DesktopTerminal(string executablePath) { ExecutablePath = executablePath; }

        private void EnsureStarted(Action<string, bool> output)
        {
            if (ProcessId != 0) return;
            Dispose();
            if (!File.Exists(ExecutablePath)) throw new FileNotFoundException("Build OdysseyDeveloperTerminal in the same configuration as the desktop first.", ExecutablePath);
            var ready = new System.Threading.Tasks.TaskCompletionSource<bool>();
            process = new Process { StartInfo = new ProcessStartInfo(ExecutablePath) {
                WorkingDirectory = Path.GetDirectoryName(ExecutablePath), UseShellExecute = false,
                CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
            }, EnableRaisingEvents = true };
            process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs args) {
                if (args.Data != null && args.Data.Contains("Local command connection ready. PID:")) ready.TrySetResult(true);
            };
            // Drain both streams; command output is delivered once, through the SDK connection.
            process.ErrorDataReceived += delegate { };
            process.Exited += delegate { ready.TrySetException(new IOException("The terminal exited before its command connection was ready.")); };
            try
            {
                process.Start(); process.BeginOutputReadLine(); process.BeginErrorReadLine();
                if (System.Threading.Tasks.Task.WaitAny(new[] { ready.Task }, 10000) < 0)
                    throw new TimeoutException("The terminal did not open its command connection within ten seconds.");
                ready.Task.GetAwaiter().GetResult();
            }
            catch { Dispose(); throw; }
            output("Connected to desktop terminal PID " + process.Id + ". This session keeps its own open documents.\r\n", false);
        }

        public int Execute(string command, OdysseyGameContext game, Action<string, bool> output, Options settingsSnapshot = null, CancellationToken cancellation = default(CancellationToken))
        {
            cancellation.ThrowIfCancellationRequested(); EnsureStarted(output); cancellation.ThrowIfCancellationRequested();
            if (game != null) game.EnsureAvailable();
            string identity = game == null ? "" : game.Version + ":" + game.DirectoryPath;
            var profile = game == null ? null : game.Configuration;
            if (profile != null)
                using (var writer = new StringWriter())
                {
                    if (settingsSnapshot == null) new XmlSerializer(typeof(GameInstallationProfile)).Serialize(writer, profile);
                    else new XmlSerializer(typeof(Options)).Serialize(writer, settingsSnapshot);
                    identity += writer.ToString();
                }
            if (game != null && identity != gameIdentity)
            {
                int code;
                if (profile == null)
                {
                    // The terminal tokenizer accepts quoted Windows paths; use forward slashes to avoid trailing escapes.
                    string path = game.DirectoryPath.Replace('\\', '/');
                    code = TerminalCommandClient.Execute(process.Id, "game set " + (game.Version + 1) + " \"" + path + "\"", output, cancellation);
                }
                else
                {
                    // Transfer this immutable game snapshot, even if desktop settings change during the command.
                    var settings = settingsSnapshot;
                    if (settings == null)
                    {
                        settings = new Options { bUseOverrideFiles = true };
                        settings.GameInstallations.Add(profile);
                        if (game.Version == 0) settings.defaultKotORLocation = game.DirectoryPath; else settings.defaultKotORLocation2 = game.DirectoryPath;
                    }
                    string path = Path.Combine(Path.GetTempPath(), "OdysseyDesktop-profile-" + Guid.NewGuid().ToString("N") + ".xml");
                    try
                    {
                        UserSettings.SaveSettings(settings, path);
                        code = TerminalCommandClient.Execute(process.Id, "game profile " + (game.Version + 1) + " \"" + path.Replace('\\', '/') + "\"", output, cancellation);
                    }
                    finally { try { if (File.Exists(path)) File.Delete(path); } catch (IOException error) { output("Temporary profile cleanup: " + error.Message + Environment.NewLine, true); } }
                }
                if (code != 0) return code;
            }
            gameIdentity = identity;
            return TerminalCommandClient.Execute(process.Id, command, output, cancellation);
        }

        public void Dispose()
        {
            var owned = process; process = null; gameIdentity = null;
            if (owned == null) return;
            try { if (!owned.HasExited) owned.StandardInput.Close(); }
            catch (IOException) { }
            catch (InvalidOperationException) { }
            finally { owned.Dispose(); }
        }
    }
}
