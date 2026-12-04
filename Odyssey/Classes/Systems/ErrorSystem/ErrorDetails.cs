using System;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public sealed class ErrorDetails
    {
        #region Constructors

        public ErrorDetails()
        {
            Title = string.Empty;
            Subtitle = string.Empty;
            Category = string.Empty;
            Summary = string.Empty;
            Impact = string.Empty;
            NextStep = string.Empty;
            LikelyCause = string.Empty;
            RecoveryGuidance = string.Empty;
            ExceptionType = string.Empty;
            ExceptionMessage = string.Empty;
            UserMessage = string.Empty;

            Severity = ErrorSeverity.Error;
        }

        #endregion

        #region Properties

        public string Title { get; set; }

        public string Subtitle { get; set; }

        public string Category { get; set; }

        public string Summary { get; set; }

        public string Impact { get; set; }

        public string NextStep { get; set; }

        public string LikelyCause { get; set; }

        public string RecoveryGuidance { get; set; }

        public string ExceptionType { get; set; }

        public string ExceptionMessage { get; set; }

        public string UserMessage { get; set; }

        public ErrorSeverity Severity { get; set; }

        public bool IsTerminating { get; set; }

        public bool IsUnhandled { get; set; }

        public bool IsCritical
        {
            get
            {
                return Severity >= ErrorSeverity.Critical;
            }
        }

        public bool IsFatal
        {
            get
            {
                return Severity == ErrorSeverity.Fatal;
            }
        }

        #endregion

        #region Information System

        public override string ToString()
        {
            return Summary;
        }

        #endregion
    }
}