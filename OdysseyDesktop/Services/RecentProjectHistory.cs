// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace OdysseyDesktop.Services
{
    public sealed class RecentProjectEntry
    {
        public string Path { get; set; }
        public DateTime OpenedUtc { get; set; }
    }
    public sealed class RecentProjectHistory
    {
        private readonly string path;
        public event EventHandler Changed;
        public int MaximumEntries { get; set; } = 10;
        public RecentProjectHistory(string settingsPath) { path = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(settingsPath), "recent-projects.xml"); }
        public List<RecentProjectEntry> Read()
        {
            if (!File.Exists(path)) return new List<RecentProjectEntry>();
            using (var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1048576 }))
            {
                reader.MoveToContent();
                var entries = reader.LocalName == "ArrayOfString"
                    ? ((List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(reader)).Select(p => new RecentProjectEntry { Path = p }).ToList()
                    : (List<RecentProjectEntry>)new XmlSerializer(typeof(List<RecentProjectEntry>)).Deserialize(reader);
                return entries.Where(e => e != null && !String.IsNullOrWhiteSpace(e.Path) && System.IO.Path.IsPathRooted(e.Path))
                    .GroupBy(e => e.Path, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).Take(Math.Max(0,Math.Min(100,MaximumEntries))).ToList();
            }
        }
        public void Record(string projectPath)
        {
            var entries = Read(); entries.RemoveAll(e => String.Equals(e.Path, projectPath, StringComparison.OrdinalIgnoreCase));
            entries.Insert(0, new RecentProjectEntry { Path = System.IO.Path.GetFullPath(projectPath), OpenedUtc = DateTime.UtcNow });
            Save(entries.Take(Math.Max(0,Math.Min(100,MaximumEntries))).ToList());
        }
        public void Remove(string projectPath) { var entries = Read(); entries.RemoveAll(e => String.Equals(e.Path, projectPath, StringComparison.OrdinalIgnoreCase)); Save(entries); }
        public void Clear() { Save(new List<RecentProjectEntry>()); }
        private void Save(List<RecentProjectEntry> entries)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write)) new XmlSerializer(typeof(List<RecentProjectEntry>)).Serialize(stream, entries);
                if (File.Exists(path)) File.Replace(temporary, path, null); else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
            var handler = Changed; if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
