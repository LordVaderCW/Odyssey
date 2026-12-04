// Odyssey SDK: clsResourceExtractor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Odyssey.Classes.Systems.Resources
{
    /// <summary>Writes resource bytes and batches of catalogue entries with an explicit overwrite policy.</summary>
    public sealed class clsResourceExtractor
    {
        #region Fields

        /// <summary>Stores the manager.</summary>
        private readonly clsResourceManager manager;

        #endregion

        #region Constructor

        /// <summary>Initializes a new instance of <c>clsResourceExtractor</c>.</summary>
        /// <param name="manager">The manager value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: manager.</exception>
        public clsResourceExtractor(
            clsResourceManager manager)
        {
            if (manager == null)
            {
                throw new ArgumentNullException("manager");
            }

            this.manager = manager;
        }

        #endregion

        #region File Writing

        /// <summary>Writes the supplied bytes using either create-only or replacement mode.</summary>
        /// <param name="path">Destination file path. The parent directory must already exist.</param>
        /// <param name="data">Non-null bytes to write, including an empty array for an empty file.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        /// <remarks>overwrite=false uses FileMode.CreateNew and fails if the file exists. overwrite=true uses FileMode.Create. The parent directory must exist. The file is closed before returning; no backup is created.</remarks>
        public static void WriteByteArray(
            string path,
            byte[] data,
            bool overwrite)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            FileMode mode = overwrite
                ? FileMode.Create
                : FileMode.CreateNew;

            using (FileStream stream =
                new FileStream(
                    path,
                    mode,
                    FileAccess.Write,
                    FileShare.None))
            {
                stream.Write(
                    data,
                    0,
                    data.Length);
            }
        }

        #endregion

        #region Resource Extraction

        /// <summary>Writes each selected resource into the output directory.</summary>
        /// <param name="entries">The entries value.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <param name="cancellation">The token used to request cancellation.</param>
        /// <param name="progress">Optional callback receiving the count written and the completed file path. Invoked synchronously on the calling thread.</param>
        /// <returns>The number of resources successfully written when the operation completes.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: entries.</exception>
        /// <remarks>Creates the output directory. Checks cancellation before each entry and invokes progress after each write. A failure or cancellation leaves files already written in place; the batch is not transactional.</remarks>
        public int Extract(
            IEnumerable<clsResourceCatalog.Entry> entries,
            string directory,
            bool overwrite,
            CancellationToken cancellation,
            Action<int, string> progress)
        {
            if (entries == null)
            {
                throw new ArgumentNullException("entries");
            }

            directory = Path.GetFullPath(directory);

            Directory.CreateDirectory(directory);

            int count = 0;

            foreach (clsResourceCatalog.Entry entry in entries)
            {
                cancellation.ThrowIfCancellationRequested();

                clsResourceManager.ValidateName(
                    entry.FileName);

                string path = Path.Combine(
                    directory,
                    entry.FileName);

                byte[] data = manager.Read(entry);

                WriteByteArray(
                    path,
                    data,
                    overwrite);

                count++;

                if (progress != null)
                {
                    progress(count, path);
                }
            }

            return count;
        }

        #endregion

        #region Archive Extraction

        /// <summary>Filters archive entries by numeric type and extracts them using the supplied write policy.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="types">The types value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <param name="cancellation">The token used to request cancellation.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        /// <returns>The number of resources written when extraction completes.</returns>
        /// <remarks>A null type filter selects all entries. Uses Extract for directory creation, cancellation, progress and overwrite handling.</remarks>
        public int ExtractArchive(
            string path,
            string directory,
            IEnumerable<int> types,
            bool overwrite,
            CancellationToken cancellation,
            Action<int, string> progress)
        {
            HashSet<int> filter = types == null
                ? null
                : new HashSet<int>(types);

            List<clsResourceCatalog.Entry> entries =
                new List<clsResourceCatalog.Entry>();

            foreach (clsResourceCatalog.Entry entry
                in manager.Catalog.ReadArchive(path))
            {
                if (filter == null ||
                    filter.Contains(entry.ResourceType))
                {
                    entries.Add(entry);
                }
            }

            return Extract(
                entries,
                directory,
                overwrite,
                cancellation,
                progress);
        }

        #endregion
    }
}