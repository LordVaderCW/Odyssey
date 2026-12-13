// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.Dialogue.Alignment;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Providers
{
    /// <summary>Acoustically aligned words and phonemes, with explicit pronunciation review items.</summary>
    public sealed class ForcedAlignmentResult
    {
        /// <summary>Creates a version-one alignment result.</summary>
        public ForcedAlignmentResult() { Format = "odyssey.alignment"; Version = 1; Words = new WordRecognitionResult(); Phonemes = new PhonemeResource(); ReviewWords = new List<string>(); }
        /// <summary>Protocol discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Protocol version.</summary>
        public int Version { get; set; }
        /// <summary>Acoustically aligned word intervals, not recognition guesses.</summary>
        public WordRecognitionResult Words { get; set; }
        /// <summary>Acoustically aligned ARPABET intervals. Confidence zero means unavailable.</summary>
        public PhonemeResource Phonemes { get; set; }
        /// <summary>Words whose model-generated pronunciation requires listening review.</summary>
        public List<string> ReviewWords { get; set; }
        /// <summary>Rejects incomplete, estimated, malformed or out-of-range alignment output.</summary>
        public void Validate()
        {
            if (Format != "odyssey.alignment" || Version != 1 || Words == null || Phonemes == null || ReviewWords == null || ReviewWords.Count > 100000)
                throw new FormatException("Invalid alignment envelope.");
            Words.Validate(); Phonemes.Validate();
            if (Phonemes.Estimated || Phonemes.Items.Count == 0 || Words.Words.Count == 0) throw new FormatException("Acoustic alignment returned no usable phonemes.");
            var symbols = new HashSet<string>("AA AE AH AO AW AY B CH D DH EH ER EY F G HH IH IY JH K L M N NG OW OY P R S SH T TH UH UW V W Y Z ZH SIL".Split(' '));
            foreach (var phone in Phonemes.Items) if (phone.End > Words.Duration + 0.001 || !symbols.Contains(phone.Symbol)) throw new FormatException("Alignment contains unknown or out-of-range phonemes.");
            double end = 0;
            foreach (var word in Words.Words) { if (word.Start < end || word.End <= word.Start || word.End > Words.Duration + 0.001) throw new FormatException("Invalid aligned word interval."); end = word.End; }
            foreach (string word in ReviewWords) if (String.IsNullOrEmpty(word) || word.Length > 256) throw new FormatException("Invalid pronunciation review item.");
        }
        /// <summary>Reads a bounded, typed JSON result without object activation.</summary>
        public static ForcedAlignmentResult FromJson(string json)
        {
            if (json == null || json.Length > 32000000) throw new FormatException("Alignment exceeds 32 MB.");
            var codec = new JavaScriptSerializer { MaxJsonLength = 32000000, RecursionLimit = 64 };
            var envelope = codec.DeserializeObject(json) as Dictionary<string, object>;
            if (envelope == null || !envelope.ContainsKey("Format") || !envelope.ContainsKey("Version") || !envelope.ContainsKey("Words") || !envelope.ContainsKey("Phonemes") || !envelope.ContainsKey("ReviewWords")) throw new FormatException("Missing alignment envelope.");
            var value = codec.Deserialize<ForcedAlignmentResult>(json);
            if (value == null) throw new FormatException("Missing alignment."); value.Validate(); return value;
        }
    }

    /// <summary>Local MFA process boundary. The SDK never loads its Python, Kaldi or model dependencies.</summary>
    public sealed class ExternalForcedAlignmentProvider : IForcedAlignmentProvider
    {
        private readonly string runtime, worker, models;
        /// <summary>Configures an installed alignment environment, worker script and local model directory.</summary>
        public ExternalForcedAlignmentProvider(string runtimeDirectory, string workerPath, string modelDirectory)
        {
            runtime = Path.GetFullPath(runtimeDirectory); worker = Path.GetFullPath(workerPath); models = Path.GetFullPath(modelDirectory);
            if (!File.Exists(Path.Combine(runtime, "python.exe")) || !File.Exists(worker) || !File.Exists(Path.Combine(models, "english_us_arpa.zip")) || !File.Exists(Path.Combine(models, "english_us_arpa.dict")))
                throw new InvalidOperationException("Install the local alignment backend using OdysseyLipSync/Providers/Setup-AlignmentProvider.ps1.");
        }
        /// <summary>Aligns a supplied transcript against the entire recording; long recordings should use recognized-word segmentation.</summary>
        public PhonemeResource Align(PcmAudio audio, string transcript, string language, CancellationToken cancellation)
        {
            if (audio == null || String.IsNullOrWhiteSpace(transcript)) throw new ArgumentException("Audio and transcript are required.");
            var words = new WordRecognitionResult { Language = language, Duration = audio.Duration, Provider = "User-supplied transcript" };
            words.Words.Add(new RecognizedWord { Text = transcript, Start = 0, End = audio.Duration });
            return AlignWords(audio, words, cancellation).Phonemes;
        }
        /// <summary>Uses recognition times only to partition the recording, then acoustically realigns every word and phoneme.</summary>
        public ForcedAlignmentResult AlignWords(PcmAudio audio, WordRecognitionResult transcript, CancellationToken cancellation)
        {
            if (audio == null || transcript == null) throw new ArgumentNullException("audio");
            transcript.Validate(); cancellation.ThrowIfCancellationRequested();
            if (transcript.Language != "en" || transcript.Words.Count == 0 || Math.Abs(transcript.Duration - audio.Duration) > 0.1)
                throw new ArgumentException("The English transcript must describe this recording and contain spoken words.");
            string job = Path.Combine(Path.GetTempPath(), "OdysseyAlignment-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(job);
            try
            {
                string request = Path.Combine(job, "request.json"), output = Path.Combine(job, "alignment.json");
                File.WriteAllBytes(Path.Combine(job, "audio.wav"), audio.ToWave());
                var codec = new JavaScriptSerializer { MaxJsonLength = 16000000 };
                File.WriteAllText(request, codec.Serialize(new { Format = "odyssey.alignment-request", Version = 1, AudioPath = Path.Combine(job, "audio.wav"), ModelDirectory = models, Recognition = transcript }), Encoding.UTF8);
                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo(Path.Combine(runtime, "python.exe"), Quote(worker) + " --request " + Quote(request) + " --output " + Quote(output))
                    { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = job };
                    process.StartInfo.EnvironmentVariables["PATH"] = runtime + ";" + Path.Combine(runtime,"Scripts") + ";" + Path.Combine(runtime,"Library/bin") + ";" + Environment.GetEnvironmentVariable("PATH");
                    process.StartInfo.EnvironmentVariables["MFA_ROOT_DIR"] = Path.Combine(job, "mfa");
                    process.StartInfo.EnvironmentVariables["PYTHONUTF8"] = "1";
                    var log = new StringBuilder(); object gate = new object();
                    DataReceivedEventHandler capture = delegate(object sender, DataReceivedEventArgs e) { if (e.Data != null) lock (gate) { log.AppendLine(e.Data); if (log.Length > 48000) log.Remove(0, log.Length - 48000); } };
                    process.OutputDataReceived += capture; process.ErrorDataReceived += capture;
                    bool started = false;
                    try
                    {
                        started = process.Start(); if (!started) throw new IOException("Cannot launch alignment worker.");
                        process.BeginOutputReadLine(); process.BeginErrorReadLine(); var clock = Stopwatch.StartNew();
                        while (!process.WaitForExit(100)) { cancellation.ThrowIfCancellationRequested(); if (clock.Elapsed.TotalMinutes > 45) throw new TimeoutException("Alignment exceeded 45 minutes."); }
                        process.WaitForExit(); cancellation.ThrowIfCancellationRequested();
                        if (process.ExitCode != 0) throw new InvalidOperationException("Acoustic alignment failed: " + log);
                    }
                    finally
                    {
                        // Terminate the owned Python/MFA/Kaldi process tree on cancellation, not just its parent.
                        if (started && !process.HasExited)
                        {
                            using (var kill = Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "taskkill.exe"), "/PID " + process.Id + " /T /F") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true })) { kill.WaitForExit(5000); }
                            process.WaitForExit(5000);
                        }
                    }
                }
                if (!File.Exists(output) || new FileInfo(output).Length > 32000000) throw new FormatException("Missing or oversized alignment output.");
                return ForcedAlignmentResult.FromJson(File.ReadAllText(output, Encoding.UTF8));
            }
            finally { try { Directory.Delete(job, true); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
        }
        private static string Quote(string path) { if (path.IndexOfAny(new[] {'"','\r','\n'}) >= 0) throw new ArgumentException("Invalid provider path."); return "\"" + path + "\""; }
    }
}
