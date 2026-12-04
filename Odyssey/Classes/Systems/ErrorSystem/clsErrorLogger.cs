using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public sealed class clsErrorLogger
    {
        #region Fields

        private readonly object synchronizationRoot =
            new object();

        private string logDirectory;

        #endregion

        #region Constructors

        public clsErrorLogger()
            : this(GetDefaultLogDirectory())
        {
        }

        public clsErrorLogger(
            string logDirectory)
        {
            LogDirectory = logDirectory;

            Enabled = true;
        }

        #endregion

        #region Properties

        public bool Enabled
        {
            get;
            set;
        }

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

        public bool LogDirectoryExists
        {
            get
            {
                return Directory.Exists(
                    LogDirectory);
            }
        }

        public int LogCount
        {
            get
            {
                return GetLogFiles().Length;
            }
        }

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

        public string GetLatestLogFile()
        {
            string[] files =
                GetLogFiles();

            if (files.Length == 0)
                return null;

            return files[0];
        }

        public string ReadLatestLog()
        {
            string filePath =
                GetLatestLogFile();

            if (filePath == null)
                return string.Empty;

            return ReadLog(filePath);
        }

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

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}