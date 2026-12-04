// Odyssey SDK: clsNCSDecompileResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
        /// <summary>Gets the filename.</summary>
        public string Filename { get; private set; }
        /// <summary>Gets the res ref.</summary>
        public string ResRef { get; private set; }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex { get; private set; }
        /// <summary>Gets the game number.</summary>
        public int GameNumber { get; private set; }

        /// <summary>Gets the working directory.</summary>
        public string WorkingDirectory { get; private set; }
        /// <summary>Gets the input path.</summary>
        public string InputPath { get; private set; }
        /// <summary>Gets the output path.</summary>
        public string OutputPath { get; private set; }

        /// <summary>Gets the source text.</summary>
        public string SourceText { get; private set; }

        /// <summary>Gets the execution result.</summary>
        public clsPluginExecutionResult ExecutionResult
        {
            get;
            private set;
        }

        /// <summary>Initializes a new instance of <c>clsNCSDecompileResult</c>.</summary>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="resref">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="gameNumber">The game number value.</param>
        /// <param name="workingDirectory">The working directory value.</param>
        /// <param name="inputPath">The path of the input file to read.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="sourceText">The source text value.</param>
        /// <param name="executionResult">The execution result value.</param>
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

        /// <summary>Gets the success.</summary>
        public bool Success
        {
            get
            {
                return ExecutionResult != null &&
                       ExecutionResult.Success &&
                       ExecutionResult.ProcessCompleted;
            }
        }

        /// <summary>Gets whether this object has source.</summary>
        public bool HasSource
        {
            get
            {
                return !String.IsNullOrWhiteSpace(SourceText);
            }
        }

        /// <summary>Gets the source length.</summary>
        public int SourceLength
        {
            get { return SourceText.Length; }
        }

        /// <summary>Gets the source filename.</summary>
        public string SourceFilename
        {
            get { return Path.GetFileName(OutputPath); }
        }

        /// <summary>Saves source.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <exception cref="ArgumentException">An explicit check fails: filePath.</exception>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>SourceFilename</c>.</returns>
        public override string ToString()
        {
            return SourceFilename;
        }
    }
}