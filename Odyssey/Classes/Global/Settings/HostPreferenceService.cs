// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Global.Settings
{
    /// <summary>A reviewed settings write with stale-file protection, backup and transaction rollback.</summary>
    public sealed class HostPreferenceSavePlan
    {
        internal readonly ResourceImportPlan transaction = new ResourceImportPlan();
        /// <summary>Created backup paths.</summary>
        public string[] Backups { get { return transaction.Backups; } }
        /// <summary>Adds a related configuration file to the same backed-up transaction; expected bytes are captured before editing.</summary>
        public void AddConfiguration(string path,byte[] bytes,byte[] original)
        {
            if (bytes == null || bytes.Length > 1048576) throw new ArgumentException("Configuration must contain at most 1 MiB.");
            string full = Path.GetFullPath(path); ResourceImportService.NoLinks(full);
            if (transaction.writes.Count >= 8) throw new InvalidOperationException("A preference transaction supports at most eight files.");
            foreach (var item in transaction.writes) if (String.Equals(item.Path,full,StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Configuration destinations must be distinct.");
            if (!ResourceImportService.Matches(full,original)) throw new IOException("Configuration changed outside this window: "+full);
            if (transaction.guard != null) transaction.guard(full);
            transaction.writes.Add(new ResourceImportPlan.Write { Path = full,Bytes = (byte[])bytes.Clone(),Original = original == null ? null : (byte[])original.Clone() });
        }
        /// <summary>Writes the prepared preferences once. Changed destinations invalidate the plan.</summary>
        public void Apply(CancellationToken cancellation) { transaction.Apply(cancellation); }
    }
    /// <summary>Bounded XML preferences for SDK hosts. Loading never executes compiler paths or changes installations.</summary>
    public static class HostPreferenceService
    {
        /// <summary>Loads a version-1 XML file, or defaults when absent. Malformed files are preserved and errors propagate.</summary>
        public static SdkHostPreferences Load(string path)
        { return File.Exists(path) ? Parse(ResourceImportService.Read(path,1048576)) : new SdkHostPreferences(); }
        /// <summary>Parses at most 1 MiB with external entities prohibited, then validates values.</summary>
        public static SdkHostPreferences Parse(byte[] bytes)
        {
            if (bytes == null) throw new ArgumentNullException("bytes"); if (bytes.Length > 1048576) throw new InvalidDataException("Host preferences exceed 1 MiB.");
            using (var stream = new MemoryStream(bytes,false)) using (var reader = XmlReader.Create(stream,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 1048576 })) {
                var serializer = new XmlSerializer(typeof(SdkHostPreferences)); serializer.UnknownElement += delegate(object sender, XmlElementEventArgs e) { throw new InvalidDataException("Unknown preference: "+e.Element.Name); }; var result = (SdkHostPreferences)serializer.Deserialize(reader); if (result == null) throw new InvalidDataException("Host preference document is empty."); result.Validate(); return result;
            }
        }
        /// <summary>Serializes validated host preferences without filesystem changes.</summary>
        public static byte[] Serialize(SdkHostPreferences preferences)
        {
            if (preferences == null) throw new ArgumentNullException("preferences"); preferences.Validate();
            using (var stream = new MemoryStream()) { using (var writer = XmlWriter.Create(stream,new XmlWriterSettings { Encoding = new UTF8Encoding(false),Indent = true })) new XmlSerializer(typeof(SdkHostPreferences)).Serialize(writer,preferences); if (stream.Length > 1048576) throw new InvalidDataException("Host preferences exceed 1 MiB."); return stream.ToArray(); }
        }
        /// <summary>Returns an independent, validated draft suitable for an Options form.</summary>
        public static SdkHostPreferences Clone(SdkHostPreferences preferences) { return Parse(Serialize(preferences)); }
        /// <summary>Prepares a settings replacement using bytes captured when editing began; null means the file was absent. No file is changed until Apply.</summary>
        public static HostPreferenceSavePlan PrepareSave(SdkHostPreferences preferences,string path,byte[] original,Action<string> ensureWritableOutput)
        {
            string full = Path.GetFullPath(path); ResourceImportService.NoLinks(full); if (ensureWritableOutput != null) ensureWritableOutput(full); if (!ResourceImportService.Matches(full,original)) throw new IOException("Preferences changed outside this window. Reload them before applying edits.");
            var plan = new HostPreferenceSavePlan(); plan.transaction.guard = ensureWritableOutput; plan.transaction.backup = true; plan.transaction.writes.Add(new ResourceImportPlan.Write { Path = full,Bytes = Serialize(preferences),Original = original == null ? null : (byte[])original.Clone() }); return plan;
        }
    }
}
