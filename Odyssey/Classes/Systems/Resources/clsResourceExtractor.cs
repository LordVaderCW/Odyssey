using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsResourceExtractor
    {
        #region Fields

        private readonly clsResourceManager manager;

        #endregion

        #region Constructor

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