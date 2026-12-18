// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.Dialogue.Alignment;

namespace Odyssey.Classes.Systems.Dialogue.Providers
{
    /// <summary>Replaceable acoustic word-recognition boundary, independent of Forms and animation.</summary>
    public interface IWordRecognitionProvider
    {
        /// <summary>Recognizes a local recording and returns acoustic word timings; requires no screenplay.</summary>
        WordRecognitionResult Recognize(string audioPath, string language, CancellationToken cancellation);
    }

    /// <summary>Runs the version-one local recognition protocol in an isolated Python worker, with bounded output and cancellation.</summary>
    public sealed class ExternalWordRecognitionProvider : IWordRecognitionProvider
    {
        private readonly string executable, worker, model;
        /// <summary>Configures an existing local interpreter, worker script and downloaded model directory.</summary>
        /// <param name="executablePath">Absolute Python interpreter path.</param>
        /// <param name="workerPath">Absolute recognition worker script path.</param>
        /// <param name="modelDirectory">Local acoustic model directory; runtime recognition performs no downloads.</param>
        public ExternalWordRecognitionProvider(string executablePath, string workerPath, string modelDirectory)
        {
            executable = Path.GetFullPath(executablePath); worker = Path.GetFullPath(workerPath); model = Path.GetFullPath(modelDirectory);
            if (!File.Exists(executable) || !File.Exists(worker) || !Directory.Exists(model))
                throw new InvalidOperationException("Local speech provider is not installed. Run OdysseyLipSync/Providers/Setup-SpeechProvider.ps1, or configure ODYSSEY_SPEECH_PYTHON, ODYSSEY_SPEECH_WORKER and ODYSSEY_SPEECH_MODEL.");
        }

        /// <summary>Invokes acoustic recognition with a 30-minute timeout and returns validated word timings.</summary>
        /// <param name="audioPath">Existing local WAV or MP3 recording.</param>
        /// <param name="language">Language code; the supplied small.en worker supports en.</param>
        /// <param name="cancellation">Kills the owned child process when cancellation is requested.</param>
        /// <returns>Acoustic transcript with model provenance.</returns>
        public WordRecognitionResult Recognize(string audioPath, string language, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            string input = Path.GetFullPath(audioPath);
            if (!File.Exists(input)) throw new FileNotFoundException("Recognition audio does not exist.", input);
            string directory = Path.Combine(Path.GetTempPath(), "OdysseySpeech-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                string request = Path.Combine(directory, "request.json"), output = Path.Combine(directory, "words.json");
                var parameters = new Dictionary<string, object> { { "Format", "odyssey.speech-request" }, { "Version", 1 }, { "AudioPath", input }, { "Language", language }, { "ModelDirectory", model } };
                File.WriteAllText(request, new JavaScriptSerializer().Serialize(parameters), Encoding.UTF8);
                var log = new StringBuilder(); object logLock = new object();
                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo(executable, Quote(worker) + " --request " + Quote(request) + " --output " + Quote(output))
                    { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = directory };
                    process.StartInfo.EnvironmentVariables["HF_HUB_OFFLINE"] = "1";
                    process.StartInfo.EnvironmentVariables["PYTHONUTF8"] = "1";
                    DataReceivedEventHandler capture = delegate(object sender, DataReceivedEventArgs args)
                    {
                        if (args.Data == null) return;
                        lock (logLock) { if (log.Length < 60000) log.AppendLine(args.Data.Substring(0, Math.Min(args.Data.Length, 4096))); }
                    };
                    process.OutputDataReceived += capture; process.ErrorDataReceived += capture;
                    bool started = false;
                    try
                    {
                        started = process.Start();
                        if (!started) throw new InvalidOperationException("Speech worker could not start.");
                        process.BeginOutputReadLine(); process.BeginErrorReadLine();
                        var timer = Stopwatch.StartNew();
                        while (!process.WaitForExit(100))
                        {
                            cancellation.ThrowIfCancellationRequested();
                            if (timer.Elapsed.TotalMinutes > 30) throw new TimeoutException("Speech recognition exceeded 30 minutes.");
                        }
                        process.WaitForExit(); cancellation.ThrowIfCancellationRequested();
                        if (process.ExitCode != 0) throw new InvalidOperationException("Speech recognition failed: " + log.ToString());
                    }
                    finally
                    {
                        if (started && !process.HasExited) { process.Kill(); process.WaitForExit(5000); }
                        process.OutputDataReceived -= capture; process.ErrorDataReceived -= capture;
                    }
                }
                if (!File.Exists(output) || new FileInfo(output).Length > 16000000) throw new FormatException("Speech worker output is missing or exceeds 16 MB.");
                return WordRecognitionResult.FromJson(File.ReadAllText(output, Encoding.UTF8));
            }
            finally
            {
                // Temporary scanner/worker handles must not replace the recognition result or cancellation.
                // Delete only the unique job directory this invocation created.
                try { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        private static string Quote(string argument)
        {
            if (argument.IndexOf('"') >= 0 || argument.IndexOf('\n') >= 0 || argument.IndexOf('\r') >= 0) throw new ArgumentException("Invalid local provider path.");
            return "\"" + argument + "\"";
        }
    }
}
