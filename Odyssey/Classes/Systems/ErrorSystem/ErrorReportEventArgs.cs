using System;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public sealed class ErrorReportEventArgs : EventArgs
    {
        #region Constructors

        public ErrorReportEventArgs(
            ErrorReport report)
        {
            if (report == null)
                throw new ArgumentNullException("report");

            Report = report;
        }

        #endregion

        #region Properties

        public ErrorReport Report
        {
            get;
            private set;
        }

        public Exception Exception
        {
            get
            {
                return Report.Exception;
            }
        }

        public ErrorDetails Details
        {
            get
            {
                return Report.Details;
            }
        }

        public ErrorSeverity Severity
        {
            get
            {
                return Report.Severity;
            }
        }

        public bool IsTerminating
        {
            get
            {
                return Report.IsTerminating;
            }
        }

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