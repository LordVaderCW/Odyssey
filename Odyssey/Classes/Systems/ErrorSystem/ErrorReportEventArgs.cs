// Odyssey SDK: ErrorReportEventArgs.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides error report event args functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public sealed class ErrorReportEventArgs : EventArgs
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ErrorReportEventArgs</c>.</summary>
        /// <param name="report">The report value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: report.</exception>
        public ErrorReportEventArgs(
            ErrorReport report)
        {
            if (report == null)
                throw new ArgumentNullException("report");

            Report = report;
        }

        #endregion

        #region Properties

        /// <summary>Gets the report.</summary>
        public ErrorReport Report
        {
            get;
            private set;
        }

        /// <summary>Gets the exception.</summary>
        public Exception Exception
        {
            get
            {
                return Report.Exception;
            }
        }

        /// <summary>Gets the details.</summary>
        public ErrorDetails Details
        {
            get
            {
                return Report.Details;
            }
        }

        /// <summary>Gets the severity.</summary>
        public ErrorSeverity Severity
        {
            get
            {
                return Report.Severity;
            }
        }

        /// <summary>Gets whether the terminating condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTerminating
        {
            get
            {
                return Report.IsTerminating;
            }
        }

        /// <summary>Gets whether the unhandled condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsUnhandled
        {
            get
            {
                return Report.IsUnhandled;
            }
        }

        #endregion
    }
}