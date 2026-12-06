// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Xml;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.ModuleSystem;

namespace OdysseyDeveloperTerminal
{
    /// <summary>Exercises mod authoring with disposable fixtures; community assets are never edited by selftest.</summary>
    internal static class ModWorkspaceRegressionTests
    {
        /// <summary>Counts successful checks in the current run.</summary>
        private static int checks;

        /// <summary>Records a successful check or reports its failure.</summary>
        /// <param name="condition">Condition expected to be true.</param>
        /// <param name="message">Failure description.</param>
        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
            checks++;
        }

        /// <summary>Verifies that an operation rejects invalid input with the expected exception.</summary>
        /// <param name="action">Operation to invoke.</param>
        /// <param name="message">Failure description.</param>
        /// <typeparam name="T">Expected exception type.</typeparam>
        private static void Throws<T>(Action action, string message) where T : Exception
        {
            try { action(); }
            catch (T) { checks++; return; }
            throw new InvalidOperationException(message);
        }

        /// <summary>Runs temporary workspace, manifest and integrity fixtures.</summary>
        /// <param name="root">An existing disposable test directory.</param>
        /// <returns>The number of successful checks.</returns>
        internal static int Run(string root)
        {
            checks = 0;
            string gameRoot = Path.Combine(root, "authored game assets");
            ModWorkspace workspace = new ModWorkspace(gameRoot);
            Check(!Directory.Exists(gameRoot), "Constructing a workspace must not write files.");
            Check(new ModWorkspace().RootDirectory == Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Game"),
                "The default Game root must be beside the host, not the working directory.");
            using (clsMain app = new clsMain())
            {
                app.Initialize(new Options(), workspace);
                Check(Object.ReferenceEquals(app.Context.Mods, workspace), "Hosts must be able to supply their development Game root.");
            }

            ModManifest manifest = workspace.CreateMod(KotorGameVersion.Kotor2, "MOD", "Test Author", "Test Mod");
            string directory = Path.Combine(gameRoot, "K2", "MOD", "Test Author", "Test Mod");
            string xmlPath = Path.Combine(directory, ModWorkspace.ManifestFileName);
            Check(workspace.GetModDirectory(manifest) == directory, "Mod layout must retain author and mod names, including spaces.");
            Check(Directory.Exists(Path.Combine(gameRoot, "K1")) && Directory.Exists(Path.Combine(gameRoot, "K2")),
                "Both game roots must be created.");
            Throws<IOException>(() => workspace.CreateMod(KotorGameVersion.Kotor2, "MOD", "Test Author", "Test Mod"),
                "Creating a mod must not overwrite an existing manifest.");
            Throws<ArgumentOutOfRangeException>(() => workspace.CreateMod(KotorGameVersion.Unknown, "MOD", "Author", "Name"),
                "Unknown game indexes must be rejected.");

            string source = Path.Combine(root, "source asset.bin");
            byte[] original = new byte[] { 0, 1, 2, 3, 255 };
            File.WriteAllBytes(source, original);
            ModFile entry = workspace.ImportFile(manifest, source, "nested/asset.bin", "asset");
            Check(entry.Size == original.Length && entry.Sha256.Length == 64 && entry.Path == "nested/asset.bin",
                "Imported content must have a relative path, size and checksum.");
            Throws<IOException>(() => workspace.ImportFile(manifest, source, "nested/asset.bin", "asset"),
                "Import must not overwrite an asset.");
            manifest.Description = "A & B <example> Ω";
            manifest.Version = "test-version";
            workspace.SaveManifest(manifest, true);
            ModManifest loaded = workspace.LoadManifest(xmlPath);
            Check(loaded.Description == manifest.Description && loaded.Version == manifest.Version && loaded.Files.Count == 1,
                "XML must round-trip Unicode, metadata and file entries.");
            workspace.VerifyFiles(loaded);
            checks++;
            Check(!File.ReadAllText(xmlPath).Contains(root), "Manifest files must not embed absolute machine paths.");

            string destination = workspace.GetAssetPath(loaded, "nested/asset.bin");
            File.WriteAllBytes(destination, new byte[] { 0, 1, 2, 4, 255 });
            Throws<InvalidDataException>(() => workspace.VerifyFiles(loaded), "A same-size asset edit must fail checksum verification.");
            workspace.RegisterFile(loaded, "nested\\asset.bin", "asset");
            Check(loaded.Files.Count == 1 && loaded.Files[0].Path == "nested/asset.bin", "Re-registering must refresh one inventory entry.");
            workspace.VerifyFiles(loaded);
            checks++;
            File.Delete(destination);
            Throws<FileNotFoundException>(() => workspace.VerifyFiles(loaded), "A missing asset must fail verification.");
            Check(File.ReadAllBytes(source)[3] == 3, "Importing and editing a mod must not modify the source file.");

            foreach (string badPath in new[] { "../outside.bin", "nested/../../outside.bin", "C:\\outside.bin", "\\\\server\\share\\file",
                "asset:stream", "folder//file", "folder/CON.txt", "folder/name. ", "mod.xml" })
            {
                string candidate = badPath;
                Throws<ArgumentException>(() => workspace.GetAssetPath(manifest, candidate), "Invalid asset path accepted: " + candidate);
            }
            manifest.Author = "../escape";
            Throws<ArgumentException>(() => workspace.SaveManifest(manifest, true), "Author traversal must be rejected before creating directories.");
            manifest.Author = "Test Author";
            manifest.Game = "K3";
            Throws<InvalidDataException>(() => workspace.SaveManifest(manifest, true), "Invalid game IDs must be rejected.");
            manifest.Game = "K2";
            manifest.SchemaVersion = 2;
            Throws<InvalidDataException>(() => workspace.SaveManifest(manifest, true), "Future schema versions must be rejected.");
            manifest.SchemaVersion = 1;
            manifest.Files.Add(new ModFile { Path = "NESTED/ASSET.BIN", Size = entry.Size, Sha256 = entry.Sha256 });
            Throws<InvalidDataException>(() => workspace.SaveManifest(manifest, true), "Duplicate Windows paths must be rejected.");
            manifest.Files.RemoveAt(1);

            string validXml = File.ReadAllText(xmlPath);
            File.WriteAllText(xmlPath, validXml.Replace("schemaVersion=\"1\"", "schemaVersion=\"2\""));
            Throws<InvalidDataException>(() => workspace.LoadManifest(xmlPath), "Future XML schema versions must not be silently loaded.");
            File.WriteAllText(xmlPath, validXml.Replace("schemaVersion=\"1\"", ""));
            Throws<InvalidDataException>(() => workspace.LoadManifest(xmlPath), "A missing schema version must be rejected.");
            File.WriteAllText(xmlPath, validXml.Replace("author=\"Test Author\"", "author=\"Other Author\""));
            Throws<InvalidDataException>(() => workspace.LoadManifest(xmlPath), "The manifest identity must agree with its directory.");
            File.WriteAllText(xmlPath, "<!DOCTYPE OdysseyMod [<!ENTITY external SYSTEM 'file:///missing'>]><OdysseyMod schemaVersion=\"1\"/>");
            Throws<XmlException>(() => workspace.LoadManifest(xmlPath), "DTD processing must be prohibited.");
            File.WriteAllText(xmlPath, validXml);

            ModManifest k1 = workspace.CreateMod(KotorGameVersion.Kotor1, "Override", "Test Author", "Test Mod");
            Check(workspace.GetModDirectory(k1) != directory && k1.Game == "K1", "K1 and K2 assets must remain isolated.");
            Throws<ArgumentException>(() => workspace.LoadManifest(source), "Manifest reads outside the workspace must be rejected.");

            // Copy the complete fixture to another Game root to exercise portable relative file entries.
            File.WriteAllBytes(destination, original);
            ModWorkspace relocated = new ModWorkspace(Path.Combine(root, "relocated", "Game"));
            string relocatedDirectory = relocated.GetModDirectory(manifest);
            Directory.CreateDirectory(Path.Combine(relocatedDirectory, "nested"));
            File.Copy(xmlPath, Path.Combine(relocatedDirectory, ModWorkspace.ManifestFileName));
            File.Copy(destination, Path.Combine(relocatedDirectory, "nested", "asset.bin"));
            relocated.VerifyFiles(relocated.LoadManifest(Path.Combine(relocatedDirectory, ModWorkspace.ManifestFileName)));
            checks++;
            return checks;
        }
    }
}
