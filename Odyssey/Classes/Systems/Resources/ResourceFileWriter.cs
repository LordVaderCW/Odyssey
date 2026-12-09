// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Atomic resource persistence with optional, uniquely named backups of replaced files.</summary>
    public static class ResourceFileWriter
    {
        /// <summary>Writes complete bytes and returns the backup path, or null if no file was backed up.</summary>
        /// <remarks>The temporary file is flushed before installation. File.Replace creates the backup as part of replacement.
        /// A new destination is installed with File.Move, which refuses a file created concurrently by another writer.</remarks>
        public static string Write(string path, byte[] data, bool overwrite, bool backupExisting)
        {
            if (data == null) throw new ArgumentNullException("data");
            string full = Path.GetFullPath(path), directory = Path.GetDirectoryName(full);
            if (!overwrite && File.Exists(full)) throw new IOException("The destination already exists: " + full);
            Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, ".odyssey-save-" + Guid.NewGuid().ToString("N"));
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write)) { stream.Write(data, 0, data.Length); stream.Flush(true); }
                if (overwrite && File.Exists(full))
                {
                    string backup = backupExisting ? full + "." + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N") + ".bak" : null;
                    File.Replace(temporary, full, backup); return backup;
                }
                File.Move(temporary, full); return null;
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }
}
