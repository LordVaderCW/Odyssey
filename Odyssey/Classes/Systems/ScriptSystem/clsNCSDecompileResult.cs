using System;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.PluginSystem;

namespace Odyssey.Classes.Systems.ScriptSystem
{
    /// <summary>
    /// Contains the source and execution information generated
    /// by an NCS decompilation operation.
    /// </summary>
    public sealed class clsNCSDecompileResult
    {
        public string Filename { get; private set; }
        public string ResRef { get; private set; }

        public int KotorVersionIndex { get; private set; }
        public int GameNumber { get; private set; }

        public string WorkingDirectory { get; private set; }
        public string InputPath { get; private set; }
        public string OutputPath { get; private set; }

        public string SourceText { get; private set; }

        public clsPluginExecutionResult ExecutionResult
        {
            get;
            private set;
        }

        internal clsNCSDecompileResult(
            string filename,
            string resref,
            int kotorVersionIndex,
            int gameNumber,
            string workingDirectory,
            string inputPath,
            string outputPath,
            string sourceText,
            clsPluginExecutionResult executionResult)
        {
            Filename = filename;
            ResRef = resref;

            KotorVersionIndex = kotorVersionIndex;
            GameNumber = gameNumber;

            WorkingDirectory = workingDirectory;
            InputPath = inputPath;
            OutputPath = outputPath;

            SourceText = sourceText ?? String.Empty;
            ExecutionResult = executionResult;
        }

        public bool Success
        {
            get
            {
                return ExecutionResult != null &&
                       ExecutionResult.Success &&
                       ExecutionResult.ProcessCompleted;
            }
        }

        public bool HasSource
        {
            get
            {
                return !String.IsNullOrWhiteSpace(SourceText);
            }
        }

        public int SourceLength
        {
            get { return SourceText.Length; }
        }

        public string SourceFilename
        {
            get { return Path.GetFileName(OutputPath); }
        }

        public void SaveSource(
            string filePath,
            bool overwrite = false)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            Directory.CreateDirectory(
                Path.GetDirectoryName(fullPath));

            using (FileStream stream = new FileStream(
                fullPath,
                overwrite ? FileMode.Create : FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                using (StreamWriter writer = new StreamWriter(
                    stream,
                    new UTF8Encoding(false)))
                {
                    writer.Write(SourceText);
                }
            }
        }

        /// <summary>
        /// Removes the generated NCS and NSS workspace.
        /// The in-memory source remains available.
        /// </summary>
        public void DeleteWorkspace()
        {
            if (Directory.Exists(WorkingDirectory))
            {
                Directory.Delete(WorkingDirectory, true);
            }
        }

        public override string ToString()
        {
            return SourceFilename;
        }
    }
}