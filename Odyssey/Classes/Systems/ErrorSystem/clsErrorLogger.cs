// Odyssey SDK: clsErrorLogger.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides error logger functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public sealed class clsErrorLogger
    {
        #region Fields

        /// <summary>Stores the synchronization root.</summary>
        private readonly object synchronizationRoot =
            new object();

        /// <summary>Stores the log directory.</summary>
        private string logDirectory;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsErrorLogger</c>.</summary>
        public clsErrorLogger()
            : this(GetDefaultLogDirectory())
        {
        }

        /// <summary>Initializes a new instance of <c>clsErrorLogger</c>.</summary>
        /// <param name="logDirectory">The log directory value.</param>
        public clsErrorLogger(
            string logDirectory)
        {
            LogDirectory = logDirectory;

            Enabled = true;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the enabled.</summary>
        public bool Enabled
        {
            get;
            set;
        }

        /// <summary>Gets or sets the log directory.</summary>
        public string LogDirectory
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return logDirectory;
                }
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "A log directory is required.",
                        "value");

                string fullPath =
                    Path.GetFullPath(value);

                lock (synchronizationRoot)
                {
                    logDirectory = fullPath;
                }
            }
        }

        /// <summary>Gets the log directory exists.</summary>
        public bool LogDirectoryExists
        {
            get
            {
                return Directory.Exists(
                    LogDirectory);
            }
        }

        /// <summary>Gets the log count.</summary>
        public int LogCount
        {
            get
            {
                return GetLogFiles().Length;
            }
        }

        /// <summary>Gets the total log size.</summary>
        public long TotalLogSize
        {
            get
            {
                long size = 0;

                foreach (string filePath
                    in GetLogFiles())
                {
                    FileInfo information =
                        new FileInfo(filePath);

                    size = checked(
                        size + information.Length);
                }

                return size;
            }
        }

        #endregion

        #region Directory System

        /// <summary>Gets default log directory.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetDefaultLogDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder
                        .LocalApplicationData),
                "Odyssey",
                "Logs",
                "Errors");
        }

        /// <summary>Checks log directory.</summary>
        public void EnsureLogDirectory()
        {
            lock (synchronizationRoot)
            {
                Directory.CreateDirectory(
                    logDirectory);
            }
        }

        #endregion

        #region Error Logging System

        /// <summary>Performs the log operation.</summary>
        /// <param name="report">The report value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: report.</exception>
        public string Log(ErrorReport report)
        {
            if (report == null)
                throw new ArgumentNullException("report");

            if (!Enabled)
                return null;

            lock (synchronizationRoot)
            {
                Directory.CreateDirectory(
                    logDirectory);

                string filePath =
                    Path.Combine(
                        logDirectory,
                        report.SuggestedFileName);

                byte[] data =
                    report.ToByteArray();

                using (FileStream stream =
                    new FileStream(
                        filePath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.Read))
                {
                    stream.Write(
                        data,
                        0,
                        data.Length);

                    stream.Flush(true);
                }

                report.LogFilePath = filePath;

                report.LoggingError = string.Empty;

                return filePath;
            }
        }

        /// <summary>Attempts to log.</summary>
        /// <param name="report">The report value.</param>
        /// <param name="filePath">Receives file path when the operation returns; inspect the result before using this value.</param>
        /// <param name="errorMessage">Receives error message when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryLog(
            ErrorReport report,
            out string filePath,
            out string errorMessage)
        {
            filePath = null;

            errorMessage = null;

            try
            {
                filePath = Log(report);

                return !string.IsNullOrEmpty(filePath);
            }
            catch (Exception exception)
            {
                errorMessage =
                    exception.GetType().FullName +
                    ": " +
                    exception.Message;

                if (report != null)
                    report.LoggingError = errorMessage;

                return false;
            }
        }

        #endregion

        #region Log Retrieval System

        /// <summary>Gets log files.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string[] GetLogFiles()
        {
            lock (synchronizationRoot)
            {
                if (!Directory.Exists(logDirectory))
                    return new string[0];

                string[] files =
                    Directory.GetFiles(
                        logDirectory,
                        "Odyssey_Error_*.log",
                        SearchOption.TopDirectoryOnly);

                Array.Sort(
                    files,
                    StringComparer.OrdinalIgnoreCase);

                Array.Reverse(files);

                return files;
            }
        }

        /// <summary>Gets latest log file.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetLatestLogFile()
        {
            string[] files =
                GetLogFiles();

            if (files.Length == 0)
                return null;

            return files[0];
        }

        /// <summary>Reads latest log.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string ReadLatestLog()
        {
            string filePath =
                GetLatestLogFile();

            if (filePath == null)
                return string.Empty;

            return ReadLog(filePath);
        }

        /// <summary>Reads log.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>File.ReadAllText( filePath, Encoding.UTF8)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A log file path is required..</exception>
        public string ReadLog(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "A log file path is required.",
                    "filePath");

            return File.ReadAllText(
                filePath,
                Encoding.UTF8);
        }

        #endregion

        #region Log Maintenance System

        /// <summary>Deletes logs older than.</summary>
        /// <param name="maximumAge">The maximum age value.</param>
        /// <returns>The value of <c>deleted</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: maximumAge.</exception>
        public int DeleteLogsOlderThan(
            TimeSpan maximumAge)
        {
            if (maximumAge < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(
                    "maximumAge");

            DateTime cutoff =
                DateTime.UtcNow.Subtract(maximumAge);

            int deleted = 0;

            lock (synchronizationRoot)
            {
                foreach (string filePath
                    in GetLogFiles())
                {
                    if (File.GetLastWriteTimeUtc(filePath)
                        >= cutoff)
                        continue;

                    File.Delete(filePath);

                    deleted++;
                }
            }

            return deleted;
        }

        /// <summary>Clears logs.</summary>
        /// <returns>The value of <c>deleted</c>.</returns>
        public int ClearLogs()
        {
            int deleted = 0;

            lock (synchronizationRoot)
            {
                foreach (string filePath
                    in GetLogFiles())
                {
                    File.Delete(filePath);

                    deleted++;
                }
            }

            return deleted;
        }

        #endregion

        #region Information System

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Odyssey Error Logger");

            builder.AppendLine(
                "Enabled: " + Enabled);

            builder.AppendLine(
                "Log directory: " +
                LogDirectory);

            builder.AppendLine(
                "Log count: " +
                LogCount);

            builder.AppendLine(
                "Total log size: " +
                TotalLogSize +
                " bytes");

            return builder.ToString();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}