// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Odyssey.Classes.Systems.Dialogue.Script;

namespace Odyssey.Classes.Systems.Dialogue.Serialization
{
    /// <summary>Bounded, typed JSON project IO. No runtime type resolver or object deserialization is used.</summary>
    public static class DialogueProjectSerializer
    {
        private const int MaximumLength = 32000000;
        /// <summary>Validates and encodes a project as version-one JSON.</summary>
        public static string Serialize(DialogueProject project)
        {
            Validate(project);
            var codec=Codec();codec.RegisterConverters(new JavaScriptConverter[]{StableProperties.Instance});
            return codec.Serialize(project);
        }
        // Reflection's cached property enumeration order can change after another
        // thread looks up one property. Snapshot equality must not depend on that
        // cache state. Keep the schema and values, but emit DTO members consistently.
        private sealed class StableProperties : JavaScriptConverter
        {
            internal static readonly StableProperties Instance=new StableProperties();
            private static readonly Type[] Types={typeof(DialogueProject),typeof(DialogueLine),typeof(TimelineMarker),
                typeof(Animation.FacialAnimation),typeof(Animation.FacialCurve),typeof(Animation.FacialKey),typeof(Animation.CurveGenerationSettings),typeof(Animation.SpeechCurveSettings),
                typeof(Phonetics.PhonemeResource),typeof(Phonetics.TimedPhoneme),typeof(Characters.FacialRigProfile),typeof(Characters.FacialRigBinding),typeof(Characters.FacialBoneReference)};
            private static readonly Dictionary<Type,System.Reflection.PropertyInfo[]> Properties=BuildProperties();
            private static Dictionary<Type,System.Reflection.PropertyInfo[]> BuildProperties()
            {
                var result=new Dictionary<Type,System.Reflection.PropertyInfo[]>();
                foreach(var type in Types){var properties=type.GetProperties(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public);
                    Array.Sort(properties,delegate(System.Reflection.PropertyInfo a,System.Reflection.PropertyInfo b){return StringComparer.Ordinal.Compare(a.Name,b.Name);});result.Add(type,properties);}
                return result;
            }
            public override IEnumerable<Type> SupportedTypes {get{return Types;}}
            public override IDictionary<string,object> Serialize(object value,JavaScriptSerializer serializer)
            {
                // Keys dominate large projects; avoid reflection for each numeric
                // member while retaining the same alphabetical member order.
                var key=value as Animation.FacialKey;
                if(key!=null)
                {
                    var fields=new Dictionary<string,object>(key.AutoKeyed?8:7);
                    if(key.AutoKeyed)fields.Add("AutoKeyed",true);
                    fields.Add("InTangent",key.InTangent);
                    fields.Add("InWeight",key.InWeight);
                    fields.Add("Interpolation",key.Interpolation);
                    fields.Add("OutTangent",key.OutTangent);
                    fields.Add("OutWeight",key.OutWeight);
                    fields.Add("Time",key.Time);
                    if(key.TransitionPoint)fields.Add("TransitionPoint",true);
                    fields.Add("Value",key.Value);
                    return fields;
                }
                var result=new Dictionary<string,object>();
                foreach(var property in Properties[value.GetType()])
                    if(property.CanRead&&property.GetIndexParameters().Length==0&&!Attribute.IsDefined(property,typeof(ScriptIgnoreAttribute)))result.Add(property.Name,property.GetValue(value,null));
                return result;
            }
            public override object Deserialize(IDictionary<string,object> dictionary,Type type,JavaScriptSerializer serializer)
            {throw new NotSupportedException("The stable member converter is only registered for writing.");}
        }
        /// <summary>Decodes a bounded project, rejecting unsupported schemas and invalid references.</summary>
        public static DialogueProject Deserialize(string json)
        {
            if (json == null || json.Length > MaximumLength) throw new FormatException("Invalid project size.");
            var codec = Codec();
            // Constructors have defaults; require a real envelope instead of accepting an empty object.
            var envelope = codec.DeserializeObject(json) as Dictionary<string, object>;
            if (envelope == null || !envelope.ContainsKey("Format") || !envelope.ContainsKey("Version") || !envelope.ContainsKey("Id") || !envelope.ContainsKey("Lines"))
                throw new FormatException("Missing project envelope.");
            var lineObjects = envelope["Lines"] as object[];
            if (lineObjects == null) throw new FormatException("Dialogue lines must be an array.");
            foreach (object item in lineObjects)
            {
                var fields = item as Dictionary<string,object>;
                if (fields == null || !fields.ContainsKey("Id")) throw new FormatException("Dialogue identifier is required.");
            }
            var project = codec.Deserialize<DialogueProject>(json); Validate(project); return project;
        }
        /// <summary>Loads a bounded UTF-8 JSON resource.</summary>
        public static DialogueProject Load(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > MaximumLength) throw new FormatException("Project exceeds 32 MB.");
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true)) return Deserialize(reader.ReadToEnd());
            }
        }
        /// <summary>Atomically saves a validated resource, retaining the previous file as .bak.</summary>
        public static void Save(DialogueProject project, string path) { WriteAtomic(path, Serialize(project)); }
        /// <summary>Writes UTF-8 using a same-directory temporary file and atomic replacement.</summary>
        public static void WriteAtomic(string path, string text)
        {
            path = Path.GetFullPath(path); string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false))) { writer.Write(text); writer.Flush(); stream.Flush(true); }
                if (File.Exists(path)) File.Replace(temporary, path, path + ".bak"); else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        /// <summary>Checks identities, references, relative paths, numerical ranges and schema version.</summary>
        public static void Validate(DialogueProject project)
        {
            Guid id;
            if (project == null || project.Format != "odlg" || project.Version != 1) throw new FormatException("Unsupported dialogue project format/version.");
            if (!Guid.TryParseExact(project.Id, "D", out id) || project.Name == null || project.Screenplay == null || project.Lines == null || project.Lines.Count > 100000)
                throw new FormatException("Invalid project metadata or line count.");
            if (Array.IndexOf(new[] { 24, 25, 30, 48, 50, 60, 120 }, project.FramesPerSecond) < 0) throw new FormatException("Unsupported frame rate.");
            if(!Enum.IsDefined(typeof(Animation.FacialInterpolation),project.GenerationInterpolation))throw new FormatException("Invalid generation interpolation.");
            if(project.GenerationSettings==null)project.GenerationSettings=new Animation.CurveGenerationSettings();project.GenerationSettings.Validate();
            if(project.Rig!=null)project.Rig.Validate();
            if(!Finite(project.AnticipationSeconds) || project.AnticipationSeconds<0 || project.AnticipationSeconds>.2)throw new FormatException("Speech preparation must be between 0 and 0.2 seconds.");
            if(!Finite(project.WordsPerMinute) || project.WordsPerMinute<40 || project.WordsPerMinute>400)throw new FormatException("Speaking rate must be between 40 and 400 words per minute.");
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in project.Lines)
            {
                if (line == null || !Guid.TryParseExact(line.Id, "D", out id) || !ids.Add(line.Id)) throw new FormatException("Invalid or duplicate dialogue identifier.");
                if (line.Text == null || line.Character == null || line.Chapter == null || line.Scene == null || line.Language == null || line.Emotion == null || line.Direction == null || line.StageDirections == null || line.BranchContext == null || line.Takes == null || line.Branches == null)
                    throw new FormatException("Null dialogue field.");
                if (!Enum.IsDefined(typeof(DialogueStatus), line.Status) || !Finite(line.Intensity) || line.Intensity < 0 || line.Intensity > 1 || !Finite(line.PauseSeconds) || line.PauseSeconds < 0 || line.PauseSeconds > 3600)
                    throw new FormatException("Invalid dialogue status, intensity or pause.");
                if(line.Markers==null||line.Markers.Count>10000)throw new FormatException("Invalid marker list.");
                foreach(var marker in line.Markers) if(marker==null||marker.Name==null||marker.Name.Length>200||!Finite(marker.Time)||marker.Time<0||marker.Time>86400)throw new FormatException("Invalid timeline marker.");
                ValidatePath(line.AudioPath); foreach (var take in line.Takes) ValidatePath(take);
                if (line.Phonemes != null) { line.Phonemes.Validate(); if (line.Phonemes.DialogueId != line.Id) throw new FormatException("Phoneme owner does not match dialogue."); }
                if (line.Animation != null) { line.Animation.Validate(); if (line.Animation.DialogueId != line.Id) throw new FormatException("Animation owner does not match dialogue."); }
            }
            foreach (var line in project.Lines) foreach (var next in line.Branches) if (next == null || !ids.Contains(next)) throw new FormatException("Dangling dialogue branch.");
        }
        /// <summary>Rejects rooted or parent-traversing resource paths.</summary>
        public static void ValidatePath(string path)
        {
            if (path == null || Path.IsPathRooted(path) || path.IndexOf(':') >= 0 || path.IndexOfAny(Path.GetInvalidPathChars()) >= 0) throw new FormatException("Resource paths must be relative.");
            foreach (var part in path.Replace('\\', '/').Split('/')) if (part == "..") throw new FormatException("Resource paths may not escape the project.");
        }
        private static bool Finite(double value) { return !Double.IsNaN(value) && !Double.IsInfinity(value); }
        private static JavaScriptSerializer Codec() { return new JavaScriptSerializer { MaxJsonLength = MaximumLength, RecursionLimit = 64 }; }
    }
}
