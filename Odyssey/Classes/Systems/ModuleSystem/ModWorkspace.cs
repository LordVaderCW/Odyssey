// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Odyssey.Classes.Global.Settings;

namespace Odyssey.Classes.Systems.ModuleSystem
{
    /// <summary>Creates, imports and verifies SDK-authored assets in the Game directory.</summary>
    /// <remarks>Defaults to Game beside the running application, independently of the current working directory.
    /// Pass a checkout's Game path explicitly to author source assets. No installed game paths are used.
    /// Hosts should serialize edits to a shared mod manifest.</remarks>
    public sealed class ModWorkspace
    {
        /// <summary>The XML manifest filename stored inside each mod directory.</summary>
        public const string ManifestFileName = "mod.xml";

        /// <summary>Serializes version-one mod metadata without serializing asset contents.</summary>
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(ModManifest));

        /// <summary>Creates a workspace using Game beside the running host. Does not write files.</summary>
        public ModWorkspace() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Game")) { }

        /// <summary>Creates a workspace at an explicit Game directory. Does not write files.</summary>
        /// <param name="gameDirectory">The Game directory itself, not a game installation or mod directory.</param>
        public ModWorkspace(string gameDirectory)
        {
            if (String.IsNullOrWhiteSpace(gameDirectory)) throw new ArgumentException("A Game directory is required.", "gameDirectory");
            RootDirectory = Path.GetFullPath(gameDirectory);
        }

        /// <summary>Gets the absolute Game root for this workspace.</summary>
        public string RootDirectory { get; private set; }

        /// <summary>Creates the Game root and the K1 and K2 directories if absent.</summary>
        public void EnsureDirectories()
        {
            CheckLinks(RootDirectory);
            foreach (string game in new[] { "K1", "K2" })
            {
                string path = Path.Combine(RootDirectory, game);
                CheckLinks(path);
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>Resolves a mod directory without creating it.</summary>
        /// <param name="manifest">Mod identity; game, type, author and name determine the directory.</param>
        /// <returns>The absolute directory under this workspace.</returns>
        public string GetModDirectory(ModManifest manifest)
        {
            if (manifest == null) throw new ArgumentNullException("manifest");
            if (manifest.Game != "K1" && manifest.Game != "K2") throw new InvalidDataException("Mod game must be K1 or K2.");
            ValidateSegment(manifest.ModType);
            ValidateSegment(manifest.Author);
            ValidateSegment(manifest.Name);
            string result = Path.Combine(RootDirectory, manifest.Game, manifest.ModType, manifest.Author, manifest.Name);
            CheckLinks(result);
            return result;
        }

        /// <summary>Creates a mod directory and its initial manifest, refusing to overwrite an existing manifest.</summary>
        /// <param name="game">Kotor1 or Kotor2; Unknown is rejected.</param>
        /// <param name="modType">Category directory, for example MOD.</param>
        /// <param name="author">Author directory name.</param>
        /// <param name="name">Mod directory name.</param>
        /// <returns>The new manifest. Existing assets in the directory are left intact and can be registered.</returns>
        public ModManifest CreateMod(KotorGameVersion game, string modType, string author, string name)
        {
            if (game != KotorGameVersion.Kotor1 && game != KotorGameVersion.Kotor2)
                throw new ArgumentOutOfRangeException("game");
            ModManifest manifest = new ModManifest {
                Game = game == KotorGameVersion.Kotor1 ? "K1" : "K2", ModType = modType, Author = author, Name = name
            };
            SaveManifest(manifest, false);
            return manifest;
        }

        /// <summary>Returns a contained asset path for SDK editor/export APIs. Does not create or overwrite anything.</summary>
        /// <param name="manifest">The mod identity.</param>
        /// <param name="relativePath">Relative file path beneath the mod directory; traversal and absolute paths are rejected.</param>
        /// <returns>The absolute asset path. Callers create any nested parent directories needed by their exporter.</returns>
        public string GetAssetPath(ModManifest manifest, string relativePath)
        {
            string normalized = NormalizeRelativePath(relativePath);
            if (String.Equals(normalized, ManifestFileName, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("mod.xml is reserved for the manifest.", "relativePath");
            string result = Path.Combine(GetModDirectory(manifest), normalized.Replace('/', Path.DirectorySeparatorChar));
            CheckLinks(result);
            return result;
        }

        /// <summary>Records or refreshes an existing asset's size and SHA-256 without modifying its contents.</summary>
        /// <param name="manifest">Manifest to update in memory; call SaveManifest to persist the inventory.</param>
        /// <param name="relativePath">File path relative to the mod directory.</param>
        /// <param name="role">Descriptive role such as asset or notes.</param>
        /// <returns>The recorded file entry.</returns>
        public ModFile RegisterFile(ModManifest manifest, string relativePath, string role)
        {
            ValidateManifest(manifest);
            string path = GetAssetPath(manifest, relativePath);
            ModFile entry = DescribeFile(path, NormalizeRelativePath(relativePath), role);
            int index = manifest.Files.FindIndex(file => String.Equals(NormalizeRelativePath(file.Path), entry.Path, StringComparison.OrdinalIgnoreCase));
            if (index < 0) manifest.Files.Add(entry); else manifest.Files[index] = entry;
            return entry;
        }

        /// <summary>Copies an external file into a mod without overwriting existing content and registers its hash.</summary>
        /// <param name="manifest">Manifest to update in memory; save explicitly after all imports.</param>
        /// <param name="sourcePath">The source file to copy. It is never modified.</param>
        /// <param name="relativePath">Destination file path relative to the mod directory.</param>
        /// <param name="role">Descriptive role such as asset or notes.</param>
        /// <returns>The recorded imported file entry.</returns>
        public ModFile ImportFile(ModManifest manifest, string sourcePath, string relativePath, string role)
        {
            ValidateManifest(manifest);
            string destination = GetAssetPath(manifest, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(sourcePath, destination, false);
            return RegisterFile(manifest, relativePath, role);
        }

        /// <summary>Imports resource bytes from an archive or editor without overwriting an existing asset.</summary>
        /// <remarks>Updates the manifest in memory. Call SaveManifest explicitly to persist the inventory.</remarks>
        public ModFile ImportBytes(ModManifest manifest, byte[] data, string relativePath, string role)
        {
            if (data == null) throw new ArgumentNullException("data");
            ValidateManifest(manifest);
            string destination = GetAssetPath(manifest, relativePath);
            Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(destination, data, false, false);
            try { return RegisterFile(manifest, relativePath, role); }
            catch { File.Delete(destination); throw; }
        }

        /// <summary>Saves validated metadata atomically to the mod's mod.xml file.</summary>
        /// <param name="manifest">Metadata to serialize; file hashes can be verified separately with VerifyFiles.</param>
        /// <param name="overwrite">True explicitly permits replacing an existing manifest; assets are never overwritten.</param>
        public void SaveManifest(ModManifest manifest, bool overwrite)
        {
            ValidateManifest(manifest);
            string directory = GetModDirectory(manifest);
            string path = Path.Combine(directory, ManifestFileName);
            CheckLinks(path);
            if (!overwrite && File.Exists(path)) throw new IOException("A mod manifest already exists: " + path);
            EnsureDirectories();
            Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                using (XmlWriter writer = XmlWriter.Create(stream, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
                {
                    XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
                    namespaces.Add("", "");
                    Serializer.Serialize(writer, manifest, namespaces);
                }
                if (overwrite && File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        /// <summary>Loads a version-one manifest from its canonical location in this workspace.</summary>
        /// <param name="manifestPath">Path to Game/K1-or-K2/type/author/name/mod.xml.</param>
        /// <returns>Validated metadata; VerifyFiles checks the current asset bytes separately.</returns>
        public ModManifest LoadManifest(string manifestPath)
        {
            string path = Path.GetFullPath(manifestPath);
            CheckLinks(path);
            ModManifest manifest;
            XmlReaderSettings settings = new XmlReaderSettings {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4194304
            };
            using (XmlReader reader = XmlReader.Create(path, settings))
            {
                reader.MoveToContent();
                if (reader.LocalName != "OdysseyMod" || reader.GetAttribute("schemaVersion") != "1")
                    throw new InvalidDataException("Expected an OdysseyMod manifest with schemaVersion=1.");
                manifest = (ModManifest)Serializer.Deserialize(reader);
            }
            ValidateManifest(manifest);
            string expected = Path.Combine(GetModDirectory(manifest), ManifestFileName);
            if (!String.Equals(path, expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Manifest identity does not match its Game/game/type/author/name directory.");
            return manifest;
        }

        /// <summary>Checks every listed file against its recorded size and SHA-256; throws for missing or changed content.</summary>
        /// <param name="manifest">The manifest whose assets should be checked.</param>
        public void VerifyFiles(ModManifest manifest)
        {
            ValidateManifest(manifest);
            foreach (ModFile file in manifest.Files)
            {
                ModFile actual = DescribeFile(GetAssetPath(manifest, file.Path), file.Path, file.Role);
                if (actual.Size != file.Size || !String.Equals(actual.Sha256, file.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Mod file has changed: " + file.Path);
            }
        }

        /// <summary>Checks identity, relative inventory paths and checksum field formats without reading assets.</summary>
        /// <param name="manifest">Manifest to validate.</param>
        private void ValidateManifest(ModManifest manifest)
        {
            GetModDirectory(manifest);
            if (manifest.SchemaVersion != 1) throw new InvalidDataException("Unsupported mod manifest schema version.");
            if (manifest.Files == null) throw new InvalidDataException("A Files inventory is required.");
            HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ModFile file in manifest.Files)
            {
                if (file == null) throw new InvalidDataException("A mod file entry cannot be null.");
                GetAssetPath(manifest, file.Path);
                if (!paths.Add(NormalizeRelativePath(file.Path))) throw new InvalidDataException("Duplicate mod file: " + file.Path);
                if (file.Size < 0 || !IsHash(file.Sha256)) throw new InvalidDataException("Invalid size or SHA-256 for " + file.Path);
            }
        }

        /// <summary>Reads a file once to record its size and SHA-256 digest.</summary>
        /// <param name="path">Absolute file path.</param>
        /// <param name="relativePath">Portable path stored in the manifest.</param>
        /// <param name="role">Descriptive file role.</param>
        /// <returns>The file inventory entry.</returns>
        private static ModFile DescribeFile(string path, string relativePath, string role)
        {
            using (FileStream stream = File.OpenRead(path))
            using (SHA256 algorithm = SHA256.Create())
                return new ModFile { Path = relativePath, Role = role, Size = stream.Length,
                    Sha256 = BitConverter.ToString(algorithm.ComputeHash(stream)).Replace("-", "").ToLowerInvariant() };
        }

        /// <summary>Checks the format of a SHA-256 hexadecimal digest.</summary>
        /// <param name="value">Digest text.</param>
        /// <returns>True for exactly 64 hexadecimal digits.</returns>
        private static bool IsHash(string value)
        {
            if (value == null || value.Length != 64) return false;
            foreach (char c in value) if (!Uri.IsHexDigit(c)) return false;
            return true;
        }

        /// <summary>Validates each relative path segment and normalizes directory separators.</summary>
        /// <param name="path">Relative asset path.</param>
        /// <returns>The path with forward slashes.</returns>
        private static string NormalizeRelativePath(string path)
        {
            if (String.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path)) throw new ArgumentException("An asset path must be relative.", "path");
            string normalized = path.Replace('\\', '/');
            foreach (string segment in normalized.Split('/')) ValidateSegment(segment);
            return normalized;
        }

        /// <summary>Rejects traversal, invalid filename characters and Windows device names.</summary>
        /// <param name="segment">One directory or file name.</param>
        private static void ValidateSegment(string segment)
        {
            if (String.IsNullOrWhiteSpace(segment) || segment == "." || segment == ".." ||
                segment.EndsWith(".", StringComparison.Ordinal) || segment.EndsWith(" ", StringComparison.Ordinal) ||
                segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || segment.IndexOfAny(new[] { '/', '\\', ':' }) >= 0)
                throw new ArgumentException("Invalid mod directory or file name: " + segment);
            string stem = segment.Split('.')[0].ToUpperInvariant();
            if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" || stem == "CONIN$" || stem == "CONOUT$" ||
                (stem.Length == 4 && (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)) &&
                 "123456789¹²³".IndexOf(stem[3]) >= 0))
                throw new ArgumentException("Reserved Windows name: " + segment);
        }

        /// <summary>Checks workspace containment and rejects existing reparse points within the workspace.</summary>
        /// <param name="path">Absolute path to inspect, which need not exist yet.</param>
        private void CheckLinks(string path)
        {
            string root = RootDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string current = Path.GetFullPath(path);
            string normalized = current.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!normalized.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The path must be inside this Game workspace.", "path");
            while (true)
            {
                if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Mod paths must not traverse junctions or symbolic links: " + current);
                normalized = current.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (String.Equals(normalized, root, StringComparison.OrdinalIgnoreCase)) break;
                current = Path.GetDirectoryName(current);
            }
        }
    }
}
