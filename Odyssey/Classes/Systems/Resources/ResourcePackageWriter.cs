// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>A successfully written package file and its optional previous-file backup.</summary>
    public sealed class ResourcePackageOutput
    {
        /// <summary>Absolute output filename.</summary>
        public string Path { get; internal set; }
        /// <summary>Backup path, or empty for a newly created/unchanged file.</summary>
        public string BackupPath { get; internal set; }
        /// <summary>Whether the bytes differed from the existing file.</summary>
        public bool Changed { get; internal set; }
    }
    /// <summary>Writes a bounded flat resource package with preflight checks and rollback on publication failure.</summary>
    /// <remarks>Each replacement is atomic. The package is not a filesystem transaction: other processes may briefly observe intermediate files. On failure, successfully written files are restored only if no external process changed them. Hosts must apply installation/project protection before calling.</remarks>
    public static class ResourcePackageWriter
    {
        private sealed class Pending { internal string Path; internal byte[] Original, Bytes; internal bool Written; internal ResourcePackageOutput Output; }
        /// <summary>Writes flat filenames under one directory. Replacement permission is explicit; existing files can receive unique backups. All inputs are validated before publication.</summary>
        public static ReadOnlyCollection<ResourcePackageOutput> Write(string directory, IDictionary<string, byte[]> resources, bool overwrite, bool backupExisting)
        {
            if (resources == null) throw new ArgumentNullException("resources"); string root = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (resources.Count > 100000 || resources.Values.Sum(bytes => bytes == null ? 0L : bytes.Length) > 268435456) throw new InvalidDataException("Resource package exceeds 100,000 entries or 256 MiB.");
            var pending = new List<Pending>(); var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase); long originalSize = 0;
            foreach (var resource in resources)
            {
                string name = resource.Key; if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name == "." || name == ".." || !names.Add(name)) throw new ArgumentException("Use unique flat resource filenames."); if (resource.Value == null) throw new ArgumentException("Resource bytes are missing: " + name);
                string path = Path.GetFullPath(Path.Combine(root, name)); if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new IOException("Resource path leaves the selected package directory."); NoLinks(path); if (Directory.Exists(path)) throw new IOException("A directory occupies the output filename: " + path);
                byte[] original = null; if (File.Exists(path)) { originalSize += new FileInfo(path).Length; if (originalSize > 268435456) throw new InvalidDataException("Existing package files exceed the 256 MiB rollback limit."); original = File.ReadAllBytes(path); if (!overwrite && !original.SequenceEqual(resource.Value)) throw new IOException("Output exists and replacement was not allowed: " + path); }
                pending.Add(new Pending { Path = path, Bytes = (byte[])resource.Value.Clone(), Original = original, Output = new ResourcePackageOutput { Path = path, BackupPath = "" } });
            }
            try
            {
                foreach (var item in pending)
                {
                    NoLinks(item.Path); if (!Matches(item.Path, item.Original)) throw new IOException("Output changed during package preparation: " + item.Path);
                    if (item.Original != null && item.Original.SequenceEqual(item.Bytes)) continue;
                    item.Output.BackupPath = ResourceFileWriter.Write(item.Path, item.Bytes, item.Original != null, backupExisting) ?? ""; item.Written = item.Output.Changed = true;
                }
            }
            catch (Exception failure)
            {
                var errors = new List<Exception> { failure };
                foreach (var item in pending.Where(p => p.Written).Reverse())
                {
                    try { NoLinks(item.Path); if (!Matches(item.Path, item.Bytes)) throw new IOException("Output changed externally; rollback retained that edit and its backup: " + item.Path); if (item.Original == null) File.Delete(item.Path); else ResourceFileWriter.Write(item.Path, item.Original, true, false); }
                    catch (Exception error) { errors.Add(error); }
                }
                if (errors.Count > 1) throw new AggregateException("Package write failed and some files could not be restored. Review the listed paths and backups before continuing.", errors);
                throw new IOException("Package write failed; previously written files were restored. " + failure.Message, failure);
            }
            return pending.Select(item => item.Output).ToList().AsReadOnly();
        }
        private static bool Matches(string path, byte[] bytes) { return bytes == null ? !File.Exists(path) : File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(bytes); }
        private static void NoLinks(string path) { var file = new FileInfo(path); while (file != null) { if ((File.Exists(file.FullName) || Directory.Exists(file.FullName)) && (File.GetAttributes(file.FullName) & FileAttributes.ReparsePoint) != 0) throw new IOException("Package destination contains a file/directory link: " + file.FullName); file = file.Directory == null ? null : new FileInfo(file.Directory.FullName); } }
    }
}
