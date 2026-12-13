// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Serialization
{
    /// <summary>Typed, bounded JSON interchange for .ophn, .olip and .ofac.</summary>
    public static class PerformanceResourceSerializer
    {
        /// <summary>Serializes a calibrated rig mapping.</summary>
        public static string WriteRig(Characters.FacialRigProfile value) { if(value==null) throw new ArgumentNullException("value");value.Validate();return Codec().Serialize(value); }
        /// <summary>Reads and validates a rig profile.</summary>
        public static Characters.FacialRigProfile ReadRig(string json) { Envelope(json,"orig");var value=Codec().Deserialize<Characters.FacialRigProfile>(json);value.Validate();return value; }
        /// <summary>Serializes a validated viseme profile.</summary>
        public static string WriteVisemes(Visemes.VisemeProfile value) { if (value == null) throw new ArgumentNullException("value"); value.Validate(); return Codec().Serialize(value); }
        /// <summary>Reads a validated viseme profile.</summary>
        public static Visemes.VisemeProfile ReadVisemes(string json)
        { Envelope(json, "ovis"); var value = Codec().Deserialize<Visemes.VisemeProfile>(json); value.Validate(); return value; }
        /// <summary>Serializes validated phonetic intervals.</summary>
        public static string WritePhonemes(PhonemeResource value) { if (value == null) throw new ArgumentNullException("value"); value.Validate(); return Codec().Serialize(value); }
        /// <summary>Reads and validates a phonetic JSON resource.</summary>
        public static PhonemeResource ReadPhonemes(string json) { Envelope(json, "ophn"); var value = Codec().Deserialize<PhonemeResource>(json); value.Validate(); return value; }
        /// <summary>Serializes validated facial curves.</summary>
        public static string WriteAnimation(FacialAnimation value) { if (value == null) throw new ArgumentNullException("value"); value.Validate(); return Codec().Serialize(value); }
        /// <summary>Reads and validates a facial animation JSON resource.</summary>
        public static FacialAnimation ReadAnimation(string json) { Envelope(json, null); var value = Codec().Deserialize<FacialAnimation>(json); value.Validate(); return value; }
        /// <summary>Reads a bounded UTF-8 interchange file.</summary>
        public static string ReadFile(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > 32000000) throw new FormatException("Resource exceeds 32 MB.");
                using (var reader = new StreamReader(stream, new System.Text.UTF8Encoding(false, true), true)) return reader.ReadToEnd();
            }
        }
        private static JavaScriptSerializer Codec() { return new JavaScriptSerializer { MaxJsonLength = 32000000, RecursionLimit = 64 }; }
        private static void Envelope(string json, string format)
        {
            if (json == null || json.Length > 32000000) throw new FormatException("Invalid resource size.");
            var envelope = Codec().DeserializeObject(json) as Dictionary<string, object>;
            if (envelope == null || !envelope.ContainsKey("Format") || !envelope.ContainsKey("Version") || (format != "ovis" && format != "orig" && !envelope.ContainsKey("DialogueId")) || (format != null && !Object.Equals(envelope["Format"], format))) throw new FormatException("Missing resource envelope.");
        }
    }
}
