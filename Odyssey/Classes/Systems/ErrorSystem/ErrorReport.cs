// Odyssey SDK: ErrorReport.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides error report functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public sealed class ErrorReport
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ErrorReport</c>.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="details">The details value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: details.</exception>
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

        /// <summary>Gets the report id.</summary>
        public Guid ReportID
        {
            get;
            private set;
        }

        /// <summary>Gets the timestamp.</summary>
        public DateTime Timestamp
        {
            get;
            private set;
        }

        /// <summary>Gets the local timestamp.</summary>
        public DateTime LocalTimestamp
        {
            get
            {
                return Timestamp.ToLocalTime();
            }
        }

        /// <summary>Gets the exception.</summary>
        public Exception Exception
        {
            get;
            private set;
        }

        /// <summary>Gets the details.</summary>
        public ErrorDetails Details
        {
            get;
            private set;
        }

        /// <summary>Gets the subsystem.</summary>
        public string Subsystem
        {
            get;
            private set;
        }

        /// <summary>Gets the operation.</summary>
        public string Operation
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the diagnostic text.</summary>
        public string DiagnosticText
        {
            get;
            internal set;
        }

        /// <summary>Gets or sets the log file path.</summary>
        public string LogFilePath
        {
            get;
            internal set;
        }

        /// <summary>Gets or sets the logging error.</summary>
        public string LoggingError
        {
            get;
            internal set;
        }

        /// <summary>Gets the severity.</summary>
        public ErrorSeverity Severity
        {
            get
            {
                return Details.Severity;
            }
        }

        /// <summary>Gets whether the terminating condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTerminating
        {
            get
            {
                return Details.IsTerminating;
            }
        }

        /// <summary>Gets whether the unhandled condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsUnhandled
        {
            get
            {
                return Details.IsUnhandled;
            }
        }

        /// <summary>Gets whether this object has exception.</summary>
        public bool HasException
        {
            get
            {
                return Exception != null;
            }
        }

        /// <summary>Gets whether this object has been logged.</summary>
        public bool HasBeenLogged
        {
            get
            {
                return !string.IsNullOrEmpty(
                    LogFilePath);
            }
        }

        /// <summary>Gets the suggested file name.</summary>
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

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A report file path is required..</exception>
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

        /// <summary>Writes the current object.</summary>
        /// <param name="output">The output used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: output.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The output stream is not writable..</exception>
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

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>Encoding.UTF8.GetBytes( DiagnosticText)</c>.</returns>
        public byte[] ToByteArray()
        {
            return Encoding.UTF8.GetBytes(
                DiagnosticText);
        }

        #endregion

        #region Information System

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>DiagnosticText</c>.</returns>
        public override string ToString()
        {
            return DiagnosticText;
        }

        #endregion
    }
}