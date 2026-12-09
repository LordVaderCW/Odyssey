// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Global.Application
{
    /// <summary>Opt-in local command history, bounded to 1 MiB and serialized across host processes. Reading never executes commands.</summary>
    public static class TerminalHistoryStore
    {
        /// <summary>Loads oldest-first commands, keeping at most the requested number. Missing files return empty history.</summary>
        public static TerminalCommandHistory Load(string path,int maximumEntries)
        {
            var history = new TerminalCommandHistory { MaximumEntries = maximumEntries }; if (!File.Exists(path)) return history;
            using (var stream = new MemoryStream(ResourceImportService.Read(path,1048576),false)) using (var reader = XmlReader.Create(stream,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 1048576 })) {
                var entries = (string[])new XmlSerializer(typeof(string[])).Deserialize(reader); if (entries.Length > 1000) throw new InvalidDataException("History exceeds 1000 entries."); foreach (string entry in entries) history.Add(entry);
            } return history;
        }
        /// <summary>Appends one command, or clears history when command is null. Keeps the newest entries fitting 1 MiB, without making copies containing old history.</summary>
        public static void Append(string path,string command,int maximumEntries,Action<string> ensureWritableOutput)
        {
            string full = Path.GetFullPath(path),id; using (var hash = System.Security.Cryptography.SHA256.Create()) id = BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(full.ToUpperInvariant()))).Replace("-","");
            using (var mutex = new Mutex(false,"Local\\OdysseyHistory-"+id)) {
                bool held = false; try { try { held = mutex.WaitOne(3000); } catch (AbandonedMutexException) { held = true; } if (!held) throw new IOException("History is being updated by another host.");
                    ResourceImportService.NoLinks(full); if (ensureWritableOutput != null) ensureWritableOutput(full);
                    var history = command == null ? new TerminalCommandHistory { MaximumEntries = maximumEntries } : Load(full,maximumEntries); if (command != null) history.Add(command);
                    var entries = history.Entries.ToList(); byte[] bytes;
                    do { using (var stream = new MemoryStream()) { new XmlSerializer(typeof(string[])).Serialize(stream,entries.ToArray()); bytes = stream.ToArray(); } if (bytes.Length <= 1048576) break; entries.RemoveAt(0); } while (true);
                    ResourceFileWriter.Write(full,bytes,true,false);
                } finally { if (held) mutex.ReleaseMutex(); }
            }
        }
    }
}
