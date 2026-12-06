// Odyssey SDK: clsMain.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.ModuleSystem;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Owns an Odyssey application session, game contexts, resource catalogue and extractor.</summary>
    /// <remarks>Call Initialize with host-supplied Options for in-memory configuration. Dispose the session after use. A disposed instance cannot be reused. Shared mutable session operations should be serialized by the host.</remarks>
    public sealed class clsMain : IDisposable
    {
        #region Fields

        /// <summary>Stores the disposed.</summary>
        private bool disposed;

        #endregion

        #region Application Properties

        /// <summary>Gets the current game and settings context, or null before initialization and after disposal.</summary>
        public OdysseyContext Context
        {
            get;
            private set;
        }

        /// <summary>Gets the resource manager for this session, or null before initialization and after disposal.</summary>
        public clsResourceManager Resources
        {
            get;
            private set;
        }

        /// <summary>Gets the resource extractor for this session, or null before initialization and after disposal.</summary>
        public clsResourceExtractor Extractor
        {
            get;
            private set;
        }

        /// <summary>Gets whether the session has a context and has not been disposed.</summary>
        public bool IsInitialized
        {
            get
            {
                return !disposed && Context != null;
            }
        }

        /// <summary>Gets the Options object used to initialize the current context.</summary>
        /// <remarks>Throws when the session is uninitialized or disposed. Changing this object does not recalculate the installation paths already captured by the game contexts.</remarks>
        public Options CurrentSettings
        {
            get
            {
                EnsureInitialized();

                return Context.Settings;
            }
        }

        #endregion

        #region Application Initialization

        /// <summary>Initializes the session from UserSettings.</summary>
        /// <returns>A snapshot indicating which game installations are available.</returns>
        /// <remarks>Loads the settings obtained by UserSettings.GetSettings. Use Initialize(Options) when the host should supply its own paths instead.</remarks>
        public OdysseyInitializationResult Initialize()
        {
            return Initialize(
                UserSettings.GetSettings());
        }

        /// <summary>Initializes or replaces the session context using the supplied settings.</summary>
        /// <param name="settings">Non-null host configuration. Installation paths are captured when the context is created.</param>
        /// <returns>A snapshot of game availability based on the presence of each installation's chitin.key.</returns>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsMain.</exception>
        /// <remarks>Creates a new resource manager and extractor. Does not save settings or require either game to be available. Throws ObjectDisposedException after disposal and ArgumentNullException for null settings.</remarks>
        public OdysseyInitializationResult Initialize(
            Options settings)
        {
            return Initialize(settings, new ModWorkspace());
        }

        /// <summary>Initializes the session with host settings and an explicit mod development workspace.</summary>
        /// <param name="settings">Installed-game settings; no game installation is required for mod authoring.</param>
        /// <param name="mods">Workspace to expose through Context.Mods. Initialization does not create files.</param>
        /// <returns>A snapshot of installed-game availability.</returns>
        public OdysseyInitializationResult Initialize(Options settings, ModWorkspace mods)
        {
            if (disposed)
            {
                throw new ObjectDisposedException("clsMain");
            }

            OdysseyContext context =
                new OdysseyContext(settings, mods);

            clsResourceManager resources =
                new clsResourceManager(context);

            Context = context;

            Resources = resources;

            Extractor = new clsResourceExtractor(
                resources);

            return new OdysseyInitializationResult(
                context);
        }

        /// <summary>Checks initialized.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsMain.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Initialize Odyssey first..</exception>
        private void EnsureInitialized()
        {
            if (disposed)
            {
                throw new ObjectDisposedException("clsMain");
            }

            if (!IsInitialized)
            {
                throw new InvalidOperationException(
                    "Initialize Odyssey first.");
            }
        }

        #endregion

        #region Game Installation Management

        /// <summary>Gets the selected game's context after checking session initialization.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The selected context, which may describe an unavailable installation.</returns>
        public OdysseyGameContext GetGame(int version)
        {
            EnsureInitialized();

            return Context.GetGame(version);
        }

        /// <summary>Checks whether the configured KotOR directory contains chitin.key.</summary>
        /// <returns>True when the first game's context reports an available installation; otherwise false.</returns>
        public bool hasKotor1()
        {
            return GetGame(0).IsAvailable;
        }

        /// <summary>Checks whether the configured KotOR II directory contains chitin.key.</summary>
        /// <returns>True when the second game's context reports an available installation; otherwise false.</returns>
        public bool hasKotor2()
        {
            return GetGame(1).IsAvailable;
        }

        /// <summary>Checks whether exactly one configured game is available.</summary>
        /// <returns>True when exactly one game is available; false when both or neither are available.</returns>
        public bool IsOnly1KotORInstalled()
        {
            return hasKotor1() ^ hasKotor2();
        }

        /// <summary>Gets the SDK index of the only available configured game.</summary>
        /// <returns>0 for KotOR or 1 for KotOR II when exactly one is available; otherwise -1.</returns>
        public int GetUniqueKotorInstalledVersion()
        {
            if (!IsOnly1KotORInstalled())
            {
                return -1;
            }

            return hasKotor1() ? 0 : 1;
        }

        #endregion

        #region Application Settings

        /// <summary>Persists the current session settings through UserSettings.</summary>
        /// <remarks>This operation writes application settings. It requires an initialized, undisposed session.</remarks>
        public void SaveSettings()
        {
            UserSettings.SaveSettings(
                CurrentSettings);
        }

        #endregion

        #region Game Resource Retrieval

        /// <summary>Reads a named game resource through the session's resource manager.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resource bytes, or null if no matching global resource exists.</returns>
        /// <remarks>Uses the configured Override preference before KEY/BIF lookup. Does not implement full module-specific game-engine precedence. Throws if the session is unavailable, the arguments are invalid, or the installation cannot be read.</remarks>
        public byte[] GetGameResource(
            int version,
            string resRef,
            string type)
        {
            EnsureInitialized();

            return Resources.GetGameResource(
                version,
                resRef,
                type);
        }

        /// <summary>Reads a named resource directly through the KEY/BIF catalogue.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resource bytes, or null when the KEY catalogue has no matching entry.</returns>
        public byte[] GetBIFFResourceData(
            int version,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetBIFFResourceData(
                version,
                resRef,
                type);
        }

        /// <summary>Reads a KEY/BIF resource using the catalogue's template-BIF filter.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The resource bytes, or null when no matching template entry exists.</returns>
        public byte[] GetTemplateBifResourceData(
            int version,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetTemplateBifResourceData(
                version,
                resRef,
                type);
        }

        #endregion

        #region BIF Resource Management

        /// <summary>Reads a resource by its numeric ID from the specified BIF file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="id">The id value.</param>
        /// <returns>The resource bytes returned by the BIF reader.</returns>
        public static byte[] GetBIFFResource(
            string path,
            int id)
        {
            return clsResourceManager.GetBIFFResource(
                path,
                id);
        }

        /// <summary>Reads a BIF resource and writes its bytes to the output file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="output">The output value.</param>
        /// <param name="id">The id value.</param>
        /// <remarks>This convenience method permits replacement of an existing output. Use clsResourceExtractor.WriteByteArray with overwrite=false for create-only output.</remarks>
        public static void ExportBiffResource(
            string path,
            string output,
            int id)
        {
            byte[] data = GetBIFFResource(
                path,
                id);

            WriteByteArray(
                output,
                data);
        }

        /// <summary>Reads a BIF resource and writes its bytes to the output file.</summary>
        /// <param name="version">SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <param name="output">The output value.</param>
        /// <exception cref="FileNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <remarks>This convenience method permits replacement of an existing output. Use clsResourceExtractor.WriteByteArray with overwrite=false for create-only output.</remarks>
        public void ExportBiffResource(
            int version,
            string resRef,
            int type,
            string output)
        {
            byte[] data = GetBIFFResourceData(
                version,
                resRef,
                type);

            if (data == null)
            {
                throw new FileNotFoundException(
                    "Resource not found: " + resRef);
            }

            WriteByteArray(
                output,
                data);
        }

        #endregion

        #region RIM Resource Management

        /// <summary>Reads the selected resource entry from a RIM archive.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The selected entry's bytes; an invalid entry index throws.</returns>
        public byte[] GetRIMResource(
            string path,
            int index)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                index);
        }

        #endregion

        #region ERF Resource Management

        /// <summary>Reads an ERF-family archive resource by catalogue index.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The selected entry's bytes; an invalid index throws.</returns>
        public byte[] GetERFResource(
            string path,
            int index)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                index);
        }

        /// <summary>Looks up an ERF-family archive resource by reference and numeric type.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="type">The type value.</param>
        /// <returns>The matching resource bytes, or null when no entry matches.</returns>
        public byte[] GetERFResource(
            string path,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                resRef,
                type);
        }

        #endregion

        #region Resource Type Identification

        /// <summary>Resolves a resource extension through the shared resource-type registry.</summary>
        /// <param name="type">The type value.</param>
        /// <returns>The registry's numeric type ID; see the registry contract for unknown extensions.</returns>
        public static short GetIDForRsrcType(
            string type)
        {
            return clsResourceTypeRegistry.GetIDForRsrcType(
                type);
        }

        /// <summary>Resolves a numeric resource type through the shared registry.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The extension reported by the registry for the supplied ID.</returns>
        public static string GetRsrcTypeForID(
            int id)
        {
            return clsResourceTypeRegistry.GetRsrcTypeForID(
                id);
        }

        #endregion

        #region File Operations

        /// <summary>Reads the complete file into a new byte array.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>All file bytes. File and access failures propagate from File.ReadAllBytes.</returns>
        public static byte[] ReadByteArray(
            string path)
        {
            return File.ReadAllBytes(path);
        }

        /// <summary>Writes bytes to a file, replacing existing content.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="data">The data bytes.</param>
        /// <remarks>Delegates to clsResourceExtractor.WriteByteArray with overwrite=true. Does not create a missing parent directory.</remarks>
        public static void WriteByteArray(
            string path,
            byte[] data)
        {
            clsResourceExtractor.WriteByteArray(
                path,
                data,
                true);
        }

        #endregion

        #region String Utilities

        /// <summary>Returns the text before the first hyphen, trimming trailing whitespace from that prefix.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The original string when it contains no hyphen; otherwise its trimmed prefix. Null input throws ArgumentNullException.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: value.</exception>
        public static string TrimAfterDash(
            string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            int index = value.IndexOf('-');

            if (index < 0)
            {
                return value;
            }

            return value.Substring(
                0,
                index).TrimEnd();
        }

        #endregion

        #region IDisposable

        /// <summary>Marks the session disposed and releases its context, manager and extractor references.</summary>
        /// <remarks>Repeated disposal is harmless. Initialization and session operations are rejected afterward.</remarks>
        public void Dispose()
        {
            disposed = true;

            Context = null;
            Resources = null;
            Extractor = null;
        }

        #endregion
    }
}
