using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public sealed class ErrorReport
    {
        #region Constructors

        internal ErrorReport(
            Exception exception,
            ErrorDetails details,
            string subsystem,
            string operation)
        {
            if (details == null)
                throw new ArgumentNullException("details");

            ReportID = Guid.NewGuid();

            Timestamp = DateTime.UtcNow;

            Exception = exception;

            Details = details;

            Subsystem = subsystem ?? string.Empty;

            Operation = operation ?? string.Empty;

            DiagnosticText = string.Empty;

            LogFilePath = string.Empty;

            LoggingError = string.Empty;
        }

        #endregion

        #region Properties

        public Guid ReportID
        {
            get;
            private set;
        }

        public DateTime Timestamp
        {
            get;
            private set;
        }

        public DateTime LocalTimestamp
        {
            get
            {
                return Timestamp.ToLocalTime();
            }
        }

        public Exception Exception
        {
            get;
            private set;
        }

        public ErrorDetails Details
        {
            get;
            private set;
        }

        public string Subsystem
        {
            get;
            private set;
        }

        public string Operation
        {
            get;
            private set;
        }

        public string DiagnosticText
        {
            get;
            internal set;
        }

        public string LogFilePath
        {
            get;
            internal set;
        }

        public string LoggingError
        {
            get;
            internal set;
        }

        public ErrorSeverity Severity
        {
            get
            {
                return Details.Severity;
            }
        }

        public bool IsTerminating
        {
            get
            {
                return Details.IsTerminating;
            }
        }

        public bool IsUnhandled
        {
            get
            {
                return Details.IsUnhandled;
            }
        }

        public bool HasException
        {
            get
            {
                return Exception != null;
            }
        }

        public bool HasBeenLogged
        {
            get
            {
                return !string.IsNullOrEmpty(
                    LogFilePath);
            }
        }

        public string SuggestedFileName
        {
            get
            {
                return "Odyssey_Error_" +
                    Timestamp.ToString(
                        "yyyyMMdd_HHmmss_fff",
                        CultureInfo.InvariantCulture) +
                    "_" +
                    ReportID.ToString("N") +
                    ".log";
            }
        }

        #endregion

        #region Report Export System

        public void Save(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "A report file path is required.",
                    "filePath");

            File.WriteAllText(
                filePath,
                DiagnosticText,
                new UTF8Encoding(false));
        }

        public void Write(Stream output)
        {
            if (output == null)
                throw new ArgumentNullException("output");

            if (!output.CanWrite)
                throw new ArgumentException(
                    "The output stream is not writable.",
                    "output");

            byte[] data =
                Encoding.UTF8.GetBytes(
                    DiagnosticText);

            output.Write(
                data,
                0,
                data.Length);
        }

        public byte[] ToByteArray()
        {
            return Encoding.UTF8.GetBytes(
                DiagnosticText);
        }

        #endregion

        #region Information System

        public override string ToString()
        {
            return DiagnosticText;
        }

        #endregion
    }
}