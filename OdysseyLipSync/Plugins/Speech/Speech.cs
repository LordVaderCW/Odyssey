// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Odyssey SDK script, C# 4. Compiled at build time, never from project files.
using System;
using System.Reflection;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Alignment;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Providers;

[assembly: AssemblyVersion("1.0.0.0")]
namespace OdysseyLipSync.Plugins
{
    public static class Speech
    {
        public static WordRecognitionResult Recognize(string python, string worker, string model,
                                                       string recording, CancellationToken token)
        {
            return new ExternalWordRecognitionProvider(python, worker, model).Recognize(recording, "en", token);
        }

        public static ForcedAlignmentResult Align(string runtime, string worker, string models,
                                                  PcmAudio audio, WordRecognitionResult words, CancellationToken token)
        {
            return new ExternalForcedAlignmentProvider(runtime, worker, models).AlignWords(audio, words, token);
        }
    }
}
