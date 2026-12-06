// Odyssey SDK: RegressionTests.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.MapSystem;
using Odyssey.Classes.Systems.Resources;

namespace OdysseyDeveloperTerminal
{
    /// <summary>
    /// Regression fixtures are generated beneath a unique temporary directory.
    /// No game discovery, persisted settings, native audio or plugins are invoked.
    /// </summary>
    internal static class RegressionTests
    {
        /// <summary>Stores the assertions.</summary>
        private static int assertions;

        /// <summary>Runs the current object.</summary>
        /// <returns>The value of <c>exitCode</c>.</returns>
        /// <exception cref="IOException">An explicit check fails: Unexpected self-test cleanup path..</exception>
        internal static int Run()
        {
            assertions = 0;
            string temporaryRoot = Path.GetFullPath(Path.GetTempPath());
            string root = Path.Combine(temporaryRoot,
                "OdysseySelfTest-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            TerminalOutput.Heading("Regression tests");
            TerminalOutput.Line("Temporary test files: " + root);
            int exitCode = 0;
            try
            {
                TestMaps(Directory.CreateDirectory(Path.Combine(root, "maps")).FullName);
                TerminalOutput.Success("PASS: XML and legacy BFD map loading");
                TestResources(Directory.CreateDirectory(Path.Combine(root, "resources")).FullName);
                TerminalOutput.Success("PASS: resource indexes, invalidation and isolation");
                assertions += TerminalRegressionTests.Run(root);
                assertions += TerminalThemeRegressionTests.Run(root);
                assertions += TerminalUsabilityRegressionTests.Run(root);
                TerminalOutput.Success("PASS: terminal workflows, exports, editors and SDK demonstrations");
                assertions += ModWorkspaceRegressionTests.Run(root);
                TerminalOutput.Success("PASS: mod workspace paths, XML manifests and asset integrity");
                assertions += InspectionRegressionTests.Run(root);
                TerminalOutput.Success("PASS: model identity, malformed diagnostics, dependency precedence and terminal source/prompt handling");
                TerminalOutput.Success("PASS: " + assertions + " assertions");
            }
            catch (Exception error)
            {
                TerminalOutput.Error("FAIL: " + error);
                exitCode = 1;
            }
            finally
            {
                try
                {
                    // Delete only this run's immediate, generated temp child.
                    if (!String.Equals(Path.GetDirectoryName(Path.GetFullPath(root)),
                        temporaryRoot.TrimEnd(Path.DirectorySeparatorChar),
                        StringComparison.OrdinalIgnoreCase) ||
                        !Path.GetFileName(root).StartsWith("OdysseySelfTest-", StringComparison.Ordinal))
                        throw new IOException("Unexpected self-test cleanup path.");
                    Directory.Delete(root, true);
                }
                catch (Exception error)
                {
                    TerminalOutput.Error("Fixture cleanup failed: " + error.Message);
                    exitCode = 1;
                }
            }
            return exitCode;
        }

        /// <summary>Checks the current object.</summary>
        /// <param name="condition">The condition value.</param>
        /// <param name="message">The message value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
            assertions++;
        }

        /// <summary>Performs the throws operation.</summary>
        /// <param name="action">The action value.</param>
        /// <param name="message">The message value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static void Throws<T>(Action action, string message) where T : Exception
        {
            try { action(); }
            catch (T) { assertions++; return; }
            throw new InvalidOperationException(message);
        }

        /// <summary>Performs the make map operation.</summary>
        /// <param name="version">The version value.</param>
        /// <returns>The value of <c>map</c>.</returns>
        private static MapInfo MakeMap(string version)
        {
            MapInfo map = new MapInfo();
            map.Version = version;
            map.AddMap(new MapInfo.Map("fixture", "module", "assembler", "calibrator")
            {
                L = true, S = true, LXMul = 1.25M, LYMul = 2.5M,
                LXOff = -12, SXOff = 34
            });
            return map;
        }

        /// <summary>Tests maps.</summary>
        /// <param name="root">The root value.</param>
        private static void TestMaps(string root)
        {
            string xml = Path.Combine(root, "MapInfo.xml");
            string bfd = Path.Combine(root, "MapInfo.bfd");
            clsMapInfoStatus status = new clsMapInfoStatus(root);
            Check(!status.MapInfoFileExists, "Missing default map should be reported.");
            using (Stream stream = File.Create(bfd))
                new BinaryFormatter().Serialize(stream, MakeMap("binary"));

            status.LoadMapInfo();
            Check(status.MapInfo.Version == "binary", "Default discovery must find legacy BFD.");
            Check(status.MapCount == 1, "BFD map contents must survive loading.");

            clsMapInfoSerializer.Save(xml, MakeMap("xml"));
            status.LoadMapInfo();
            Check(status.MapInfo.Version == "xml", "XML should take precedence when both exist.");
            Check(status.MapInfo.GetMap(0).LXMul == 1.25M &&
                status.MapInfo.GetMap(0).LXOff == -12, "Map calibration must round-trip.");
            Check(status.MapInfoFilePath == xml, "Selected default path should be visible.");

            status.LoadMapInfo(bfd);
            Check(status.MapInfo.Version == "binary", "Explicit BFD must override XML discovery.");
            status.LoadMapInfo();
            Check(status.MapInfo.Version == "binary", "Explicit selection must remain selected.");
            status.ConfigureApplicationRoot(root);
            status.LoadMapInfo();
            Check(status.MapInfo.Version == "xml", "Root configuration must restore discovery.");

            string disguised = Path.Combine(root, "xml-content.bfd");
            File.Copy(xml, disguised);
            Check(clsMapInfoStatus.ReadMapInfoFile(disguised).Version == "xml",
                "XML detection must not depend on extension.");
            disguised = Path.Combine(root, "binary-content.xml");
            File.Copy(bfd, disguised);
            Check(clsMapInfoStatus.ReadMapInfoFile(disguised).Version == "binary",
                "BFD detection must not depend on extension.");

            Encoding[] encodings = { new UTF8Encoding(true), Encoding.Unicode,
                Encoding.BigEndianUnicode, Encoding.UTF32, new UTF32Encoding(true, true) };
            for (int i = 0; i < encodings.Length; i++)
            {
                string encoded = Path.Combine(root, "encoding" + i + ".dat");
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Encoding = encodings[i];
                using (XmlWriter writer = XmlWriter.Create(encoded, settings))
                    new System.Xml.Serialization.XmlSerializer(typeof(MapInfo)).Serialize(
                        writer, MakeMap("encoded"));
                Check(clsMapInfoStatus.ReadMapInfoFile(encoded).Version == "encoded",
                    "XML BOM and encoding must be supported: " + encodings[i].WebName);
            }

            string legacy = Path.Combine(root, "legacy.bfd");
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Binder = new FixtureMapBinder();
            using (Stream stream = File.Create(legacy))
                formatter.Serialize(stream, MakeMap("migration"));
            Throws<SerializationException>(delegate { clsMapInfoStatus.ReadMapInfoFile(legacy); },
                "Synthetic historical identity should require its migration formatter.");
            Check(clsMapInfoStatus.ReadMapInfoFile(legacy, formatter).Version == "migration",
                "Custom historical formatter fallback must remain supported.");

            File.WriteAllText(xml, "<MapInfo>");
            Throws<InvalidOperationException>(delegate { status.LoadMapInfo(); },
                "Malformed preferred XML must not silently fall back to BFD.");
            Throws<FileNotFoundException>(delegate {
                status.LoadMapInfo(Path.Combine(root, "missing.xml"));
            }, "An explicit missing path must not silently fall back.");

            clsMapInfoCreator creator = new clsMapInfoCreator();
            creator.Write(root);
            status.ConfigureApplicationRoot(root);
            status.LoadMapInfo();
            Check(status.MapCount == creator.MapInformation.Count && status.MapCount > 0,
                "Default map creator and status loader must work end to end.");
            File.Delete(xml);
            status.LoadMapInfo();
            Check(status.MapInfo.Version == "binary", "Removing XML must restore BFD discovery.");
        }

        /// <summary>Provides fixture map binder functionality in the OdysseyDeveloperTerminal namespace.</summary>
        private sealed class FixtureMapBinder : SerializationBinder
        {
            /// <summary>Performs the bind to name operation.</summary>
            /// <param name="type">The type value.</param>
            /// <param name="assemblyName">Receives assembly name when the operation returns; inspect the result before using this value.</param>
            /// <param name="typeName">Receives type name when the operation returns; inspect the result before using this value.</param>
            public override void BindToName(Type type, out string assemblyName, out string typeName)
            {
                assemblyName = type == typeof(MapInfo) ? "OdysseyHistoricalFixture" : null;
                typeName = type == typeof(MapInfo) ? "Legacy.MapInfo" : null;
            }

            /// <summary>Performs the bind to type operation.</summary>
            /// <param name="assemblyName">The assembly name value.</param>
            /// <param name="typeName">The type name value.</param>
            /// <returns>The value of <c>typeName == &quot;Legacy.MapInfo&quot; ? typeof(MapInfo) : Type.GetType(typeName + &quot;, &quot; + assemblyName, true)</c>.</returns>
            public override Type BindToType(string assemblyName, string typeName)
            {
                return typeName == "Legacy.MapInfo" ? typeof(MapInfo) :
                    Type.GetType(typeName + ", " + assemblyName, true);
            }
        }

        /// <summary>Tests resources.</summary>
        /// <param name="root">The root value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Concurrent lookup returned incorrect data..</exception>
        private static void TestResources(string root)
        {
            string first = Directory.CreateDirectory(Path.Combine(root, "game1")).FullName;
            string second = Directory.CreateDirectory(Path.Combine(root, "game2")).FullName;
            WriteGame(first, "sample", 10);
            WriteGame(second, "sample", 30);
            Options options = new Options { defaultKotORLocation = first,
                defaultKotORLocation2 = second, bUseOverrideFiles = true };
            OdysseyContext context = new OdysseyContext(options);
            clsResourceManager manager = new clsResourceManager(context);
            Check(manager.GetBIFFResourceData(0, "SAMPLE", 2017)[0] == 10,
                "KEY lookup must be case insensitive and retain first-match priority.");
            Check(manager.GetTemplateBifResourceData(0, "sample", 2017)[0] == 20,
                "Template lookup must use templates.bif even with a duplicate name.");
            Check(manager.GetBIFFResourceData(1, "sample", 2017)[0] == 30,
                "Game installations must have independent indexes.");
            Check(manager.GetBIFFResourceData(0, "missing", 2017) == null &&
                manager.GetBIFFResourceData(0, "sample", 999) == null,
                "Missing name/type must preserve null behaviour.");

            clsResourceCatalog.Entry[] entries = manager.Catalog.ReadKey(context.Kotor1);
            clsResourceCatalog.Entry original = entries[0];
            Check(Object.ReferenceEquals(original, manager.Catalog.ReadKey(context.Kotor1)[0]),
                "Unchanged KEY must reuse cached entry instances.");
            entries[0] = null;
            Check(manager.Catalog.ReadKey(context.Kotor1)[0] != null,
                "Returned arrays must not allow mutation of the cache.");

            string bif = Path.Combine(first, "other.bif");
            DateTime stamp = File.GetLastWriteTimeUtc(bif);
            WriteBiff(bif, 40, 8);
            File.SetLastWriteTimeUtc(bif, stamp); // Size alone must invalidate.
            Check(manager.GetBIFFResourceData(0, "sample", 2017)[0] == 40,
                "BIF size change must refresh cached offsets.");
            WriteBiff(bif, 50, 8, true);
            File.SetLastWriteTimeUtc(bif, stamp.AddSeconds(10));
            Check(manager.GetBIFFResourceData(0, "sample", 2017)[0] == 50,
                "Same-size BIF timestamp change must refresh resource IDs and offsets.");

            string key = Path.Combine(first, "chitin.key");
            DateTime keyStamp = File.GetLastWriteTimeUtc(key);
            WriteKey(first, "renamed");
            File.SetLastWriteTimeUtc(key, keyStamp.AddSeconds(10));
            Check(manager.GetBIFFResourceData(0, "sample", 2017) == null &&
                manager.GetBIFFResourceData(0, "renamed", 2017)[0] == 50,
                "KEY changes must invalidate name indexes.");
            Check(!Object.ReferenceEquals(original, manager.Catalog.ReadKey(context.Kotor1)[0]),
                "Changed KEY must be reparsed.");

            keyStamp = File.GetLastWriteTimeUtc(key);
            WriteKey(first, "manual");
            File.SetLastWriteTimeUtc(key, keyStamp);
            manager.ClearCache();
            Check(manager.GetBIFFResourceData(0, "manual", 2017)[0] == 50 &&
                manager.GetBIFFResourceData(0, "renamed", 2017) == null,
                "Explicit reset must cover edits preserving size and timestamps.");

            string overrideDirectory = Directory.CreateDirectory(Path.Combine(first, "override")).FullName;
            string overrideFile = Path.Combine(overrideDirectory, "manual.2da");
            File.WriteAllBytes(overrideFile, new byte[] { 70 });
            Check(manager.GetGameResource(0, "manual", "2da")[0] == 70,
                "Override files must retain priority.");
            File.WriteAllBytes(overrideFile, new byte[] { 71 });
            Check(manager.GetGameResource(0, "manual", "2da")[0] == 71,
                "Override payloads must not be cached.");
            File.Delete(overrideFile);
            Check(manager.GetGameResource(0, "manual", "2da")[0] == 50,
                "Deleting override must expose BIF again.");

            string rim = Path.Combine(root, "fixture.rim");
            WriteRim(rim, "one", 80, 0);
            Check(manager.GetArchiveResource(rim, "ONE", 2017)[0] == 80 &&
                manager.GetArchiveResource(rim, 0)[0] == 80, "RIM name/index lookup must agree.");
            clsResourceCatalog.Entry archiveEntry = manager.Catalog.ReadArchive(rim)[0];
            Check(Object.ReferenceEquals(archiveEntry, manager.Catalog.ReadArchive(rim)[0]),
                "Repeated archive lookup must reuse parsed entries.");
            WriteRim(rim, "two", 81, 8);
            Check(manager.GetArchiveResource(rim, "one", 2017) == null &&
                manager.GetArchiveResource(rim, "two", 2017)[0] == 81,
                "Changed RIM must refresh names and offsets.");
            Throws<ArgumentOutOfRangeException>(delegate { manager.GetArchiveResource(rim, 1); },
                "Archive index bounds must remain checked.");

            Parallel.For(0, 64, delegate(int i)
            {
                if (i % 8 == 0) manager.ClearCache();
                if (manager.GetBIFFResourceData(0, "manual", 2017)[0] != 50 ||
                    manager.GetBIFFResourceData(1, "sample", 2017)[0] != 30)
                    throw new InvalidOperationException("Concurrent lookup returned incorrect data.");
            });
            Check(true, "Concurrent reads and resets must be safe.");
            File.Delete(rim);
            Throws<FileNotFoundException>(delegate { manager.GetArchiveResource(rim, 0); },
                "Deleted archive must not be served from stale cache.");
            File.WriteAllBytes(bif, new byte[20]);
            Throws<InvalidDataException>(delegate { manager.GetBIFFResourceData(0, "manual", 2017); },
                "Malformed changed BIF must not use old offsets.");
            WriteBiff(bif, 90, 0);
            Check(manager.GetBIFFResourceData(0, "manual", 2017)[0] == 90,
                "A failed parse must not poison subsequent reads.");
            File.Delete(key);
            Throws<FileNotFoundException>(delegate { manager.GetBIFFResourceData(0, "manual", 2017); },
                "Deleted KEY must not be served from stale cache.");
        }

        /// <summary>Writes game.</summary>
        /// <param name="root">The root value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="value">The value value.</param>
        internal static void WriteGame(string root, string name, byte value)
        {
            WriteBiff(Path.Combine(root, "other.bif"), value, 0);
            WriteBiff(Path.Combine(root, "templates.bif"), (byte)(value + 10), 0);
            WriteKey(root, name);
        }

        /// <summary>Writes name.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="name">The name value.</param>
        private static void WriteName(BinaryWriter writer, string name)
        {
            byte[] bytes = new byte[16];
            Encoding.ASCII.GetBytes(name).CopyTo(bytes, 0);
            writer.Write(bytes);
        }

        /// <summary>Writes key.</summary>
        /// <param name="root">The root value.</param>
        /// <param name="name">The name value.</param>
        private static void WriteKey(string root, string name)
        {
            byte[] names = Encoding.ASCII.GetBytes("other.bif\0templates.bif\0");
            using (BinaryWriter writer = new BinaryWriter(File.Create(Path.Combine(root, "chitin.key"))))
            {
                writer.Write(Encoding.ASCII.GetBytes("KEY V1  "));
                writer.Write(2U); writer.Write(2U); writer.Write(64U);
                writer.Write((uint)(88 + names.Length)); writer.Write(new byte[40]);
                writer.Write(0U); writer.Write(88U); writer.Write((ushort)10); writer.Write((ushort)0);
                writer.Write(0U); writer.Write(98U); writer.Write((ushort)14); writer.Write((ushort)0);
                writer.Write(names);
                WriteName(writer, name); writer.Write((ushort)2017); writer.Write(7U);
                WriteName(writer, name); writer.Write((ushort)2017); writer.Write((1U << 20) | 7U);
            }
        }

        /// <summary>Writes biff.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="value">The value value.</param>
        /// <param name="padding">The padding value.</param>
        /// <param name="reverse">The reverse value. The default is false.</param>
        private static void WriteBiff(string path, byte value, int padding, bool reverse = false)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(Encoding.ASCII.GetBytes("BIFFV1  "));
                writer.Write(2U); writer.Write(0U); writer.Write(20U);
                writer.Write(reverse ? 7U : 99U); writer.Write((uint)(52 + padding));
                writer.Write(1U); writer.Write(2017U);
                writer.Write(reverse ? 99U : 7U); writer.Write((uint)(53 + padding));
                writer.Write(1U); writer.Write(2017U);
                writer.Write(new byte[padding]);
                writer.Write(reverse ? value : (byte)0);
                writer.Write(reverse ? (byte)0 : value);
            }
        }

        /// <summary>Writes rim.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="name">The name value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="padding">The padding value.</param>
        internal static void WriteRim(string path, string name, byte value, int padding)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIM V1.0"));
                writer.Write(0U); writer.Write(1U); writer.Write(20U);
                WriteName(writer, name); writer.Write(2017); writer.Write(0U);
                writer.Write((uint)(52 + padding)); writer.Write(1U);
                writer.Write(new byte[padding]); writer.Write(value);
            }
        }
    }
}
