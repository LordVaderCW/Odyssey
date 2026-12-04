using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public static class clsErrorManager
    {
        #region Constants

        public const int DefaultMaximumHistory = 100;

        #endregion

        #region Fields

        private static readonly object synchronizationRoot =
            new object();

        private static readonly List<ErrorReport> history =
            new List<ErrorReport>();

        private static clsErrorLogger logger;

        private static bool initialized;

        private static bool globalHandlersRegistered;

        private static int maximumHistory =
            DefaultMaximumHistory;

        private static long totalReported;

        private static long totalUnhandled;

        private static long totalCritical;

        private static long totalFatal;

        private static ErrorReport lastReport;

        [ThreadStatic]
        private static bool reportingException;

        #endregion

        #region Events

        public static event EventHandler<ErrorReportEventArgs>
            ErrorReported;

        public static event EventHandler<ErrorReportEventArgs>
            CriticalErrorReported;

        public static event EventHandler<ErrorReportEventArgs>
            FatalErrorReported;

        public static event EventHandler<ErrorReportEventArgs>
            UnhandledErrorReported;

        #endregion

        #region Properties

        public static bool IsInitialized
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return initialized;
                }
            }
        }

        public static bool GlobalHandlersRegistered
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return globalHandlersRegistered;
                }
            }
        }

        public static bool AutomaticLogging
        {
            get;
            set;
        }

        public static bool ObserveUnobservedTaskExceptions
        {
            get;
            set;
        }

        public static clsErrorLogger Logger
        {
            get
            {
                EnsureInitialized();

                lock (synchronizationRoot)
                {
                    return logger;
                }
            }
        }

        public static int MaximumHistory
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return maximumHistory;
                }
            }

            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        "value");

                lock (synchronizationRoot)
                {
                    maximumHistory = value;

                    TrimHistory();
                }
            }
        }

        public static int HistoryCount
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return history.Count;
                }
            }
        }

        public static ErrorReport LastReport
        {
            get
            {
                lock (synchronizationRoot)
                {
                    return lastReport;
                }
            }
        }

        public static long TotalReported
        {
            get
            {
                return Interlocked.Read(
                    ref totalReported);
            }
        }

        public static long TotalUnhandled
        {
            get
            {
                return Interlocked.Read(
                    ref totalUnhandled);
            }
        }

        public static long TotalCritical
        {
            get
            {
                return Interlocked.Read(
                    ref totalCritical);
            }
        }

        public static long TotalFatal
        {
            get
            {
                return Interlocked.Read(
                    ref totalFatal);
            }
        }

        #endregion

        #region Constructors

        static clsErrorManager()
        {
            AutomaticLogging = true;

            ObserveUnobservedTaskExceptions = false;
        }

        #endregion

        #region Initialisation System

        public static void Initialize()
        {
            Initialize(
                clsErrorLogger.GetDefaultLogDirectory(),
                false);
        }

        public static void Initialize(
            bool registerGlobalHandlers)
        {
            Initialize(
                clsErrorLogger.GetDefaultLogDirectory(),
                registerGlobalHandlers);
        }

        public static void Initialize(
            string logDirectory,
            bool registerGlobalHandlers)
        {
            lock (synchronizationRoot)
            {
                if (!initialized)
                {
                    logger =
                        new clsErrorLogger(logDirectory);

                    initialized = true;
                }
                else
                {
                    logger.LogDirectory =
                        logDirectory;
                }

                if (registerGlobalHandlers)
                    RegisterGlobalExceptionHandlers();
            }
        }

        private static void EnsureInitialized()
        {
            lock (synchronizationRoot)
            {
                if (initialized)
                    return;

                logger =
                    new clsErrorLogger();

                initialized = true;
            }
        }

        public static void Shutdown()
        {
            lock (synchronizationRoot)
            {
                UnregisterGlobalExceptionHandlers();

                initialized = false;

                logger = null;
            }
        }

        #endregion

        #region Global Exception Handler System

        public static void RegisterGlobalExceptionHandlers()
        {
            EnsureInitialized();

            lock (synchronizationRoot)
            {
                if (globalHandlersRegistered)
                    return;

                AppDomain.CurrentDomain.UnhandledException +=
                    OnUnhandledException;

                TaskScheduler.UnobservedTaskException +=
                    OnUnobservedTaskException;

                globalHandlersRegistered = true;
            }
        }

        public static void UnregisterGlobalExceptionHandlers()
        {
            lock (synchronizationRoot)
            {
                if (!globalHandlersRegistered)
                    return;

                AppDomain.CurrentDomain.UnhandledException -=
                    OnUnhandledException;

                TaskScheduler.UnobservedTaskException -=
                    OnUnobservedTaskException;

                globalHandlersRegistered = false;
            }
        }

        private static void OnUnhandledException(
            object sender,
            UnhandledExceptionEventArgs arguments)
        {
            try
            {
                Exception exception =
                    arguments.ExceptionObject as Exception;

                if (exception == null)
                {
                    exception = new Exception(
                        "A non-Exception object was raised " +
                        "through the CLR exception handler.");
                }

                ReportException(
                    exception,
                    arguments.IsTerminating,
                    true,
                    "AppDomain",
                    "UnhandledException");
            }
            catch (Exception reportingFailure)
            {
                WriteEmergencyDiagnostic(
                    reportingFailure);
            }
        }

        private static void OnUnobservedTaskException(
            object sender,
            UnobservedTaskExceptionEventArgs arguments)
        {
            try
            {
                ReportException(
                    arguments.Exception,
                    false,
                    true,
                    "TaskScheduler",
                    "UnobservedTaskException");
            }
            catch (Exception reportingFailure)
            {
                WriteEmergencyDiagnostic(
                    reportingFailure);
            }
            finally
            {
                if (ObserveUnobservedTaskExceptions)
                    arguments.SetObserved();
            }
        }

        #endregion

        #region Exception Reporting System

        public static ErrorReport ReportException(
            Exception exception)
        {
            return ReportException(
                exception,
                false,
                false,
                string.Empty,
                string.Empty);
        }

        public static ErrorReport ReportException(
            Exception exception,
            string subsystem,
            string operation)
        {
            return ReportException(
                exception,
                false,
                false,
                subsystem,
                operation);
        }

        public static ErrorReport ReportException(
            Exception exception,
            bool isTerminating)
        {
            return ReportException(
                exception,
                isTerminating,
                false,
                string.Empty,
                string.Empty);
        }

        public static ErrorReport ReportException(
            Exception exception,
            bool isTerminating,
            bool isUnhandled,
            string subsystem,
            string operation)
        {
            if (reportingException)
            {
                WriteEmergencyDiagnostic(exception);

                return null;
            }

            reportingException = true;

            try
            {
                EnsureInitialized();

                ErrorReport report =
                    clsErrorReporter.CreateReport(
                        exception,
                        isTerminating,
                        isUnhandled,
                        subsystem,
                        operation);

                PublishReport(report);

                return report;
            }
            catch (Exception reportingFailure)
            {
                WriteEmergencyDiagnostic(exception);

                WriteEmergencyDiagnostic(
                    reportingFailure);

                return null;
            }
            finally
            {
                reportingException = false;
            }
        }

        #endregion

        #region Explicit Message Reporting System

        public static ErrorReport ReportMessage(
            string message,
            ErrorSeverity severity,
            string subsystem,
            string operation)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "A diagnostic message is required.",
                    "message");

            if (!Enum.IsDefined(
                typeof(ErrorSeverity),
                severity))
            {
                throw new ArgumentOutOfRangeException(
                    "severity");
            }

            if (reportingException)
                return null;

            reportingException = true;

            try
            {
                EnsureInitialized();

                ErrorDetails details =
                    new ErrorDetails();

                details.Title =
                    severity.ToString() +
                    " Report";

                details.Subtitle =
                    "Odyssey diagnostic message.";

                details.Category =
                    "Application diagnostic";

                details.Summary = message;

                details.ExceptionType = "None";

                details.ExceptionMessage = message;

                details.UserMessage = message;

                details.Severity = severity;

                details.Impact =
                    "Review the reported diagnostic message.";

                details.NextStep =
                    "Inspect the associated operation.";

                details.LikelyCause =
                    "An explicit diagnostic message " +
                    "was reported by the application.";

                details.RecoveryGuidance =
                    "Review the subsystem and operation context.";

                ErrorReport report =
                    new ErrorReport(
                        null,
                        details,
                        subsystem,
                        operation);

                report.DiagnosticText =
                    clsErrorReporter.BuildDiagnosticText(
                        report);

                PublishReport(report);

                return report;
            }
            catch (Exception reportingFailure)
            {
                WriteEmergencyDiagnostic(
                    reportingFailure);

                return null;
            }
            finally
            {
                reportingException = false;
            }
        }

        public static ErrorReport ReportWarning(
            string message,
            string subsystem,
            string operation)
        {
            return ReportMessage(
                message,
                ErrorSeverity.Warning,
                subsystem,
                operation);
        }

        public static ErrorReport ReportInformation(
            string message,
            string subsystem,
            string operation)
        {
            return ReportMessage(
                message,
                ErrorSeverity.Information,
                subsystem,
                operation);
        }

        #endregion

        #region Report Publication System

        private static void PublishReport(
            ErrorReport report)
        {
            clsErrorLogger activeLogger;

            lock (synchronizationRoot)
            {
                lastReport = report;

                if (maximumHistory > 0)
                {
                    history.Add(report);

                    TrimHistory();
                }

                activeLogger = logger;
            }

            Interlocked.Increment(
                ref totalReported);

            if (report.IsUnhandled)
            {
                Interlocked.Increment(
                    ref totalUnhandled);
            }

            if (report.Severity >= ErrorSeverity.Critical)
            {
                Interlocked.Increment(
                    ref totalCritical);
            }

            if (report.Severity == ErrorSeverity.Fatal)
            {
                Interlocked.Increment(
                    ref totalFatal);
            }

            if (AutomaticLogging &&
                activeLogger != null &&
                activeLogger.Enabled)
            {
                string filePath;

                string errorMessage;

                activeLogger.TryLog(
                    report,
                    out filePath,
                    out errorMessage);

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    WriteEmergencyMessage(
                        "Odyssey logging failure: " +
                        errorMessage);
                }
            }

            RaiseReportEvents(report);
        }

        #endregion

        #region Event Publication System

        private static void RaiseReportEvents(
            ErrorReport report)
        {
            ErrorReportEventArgs arguments =
                new ErrorReportEventArgs(report);

            InvokeEventHandlers(
                ErrorReported,
                arguments);

            if (report.IsUnhandled)
            {
                InvokeEventHandlers(
                    UnhandledErrorReported,
                    arguments);
            }

            if (report.Severity >= ErrorSeverity.Critical)
            {
                InvokeEventHandlers(
                    CriticalErrorReported,
                    arguments);
            }

            if (report.Severity == ErrorSeverity.Fatal)
            {
                InvokeEventHandlers(
                    FatalErrorReported,
                    arguments);
            }
        }

        private static void InvokeEventHandlers(
            EventHandler<ErrorReportEventArgs> handlers,
            ErrorReportEventArgs arguments)
        {
            if (handlers == null)
                return;

            foreach (Delegate item
                in handlers.GetInvocationList())
            {
                try
                {
                    EventHandler<ErrorReportEventArgs>
                        handler =
                            (EventHandler<ErrorReportEventArgs>)
                                item;

                    handler(
                        null,
                        arguments);
                }
                catch (Exception exception)
                {
                    WriteEmergencyDiagnostic(
                        exception);
                }
            }
        }

        #endregion

        #region Error History System

        private static void TrimHistory()
        {
            int excess =
                history.Count - maximumHistory;

            if (excess > 0)
            {
                history.RemoveRange(
                    0,
                    excess);
            }
        }

        public static ErrorReport[] GetHistory()
        {
            lock (synchronizationRoot)
            {
                return history.ToArray();
            }
        }

        public static ErrorReport[] GetHistory(
            ErrorSeverity minimumSeverity)
        {
            List<ErrorReport> results =
                new List<ErrorReport>();

            lock (synchronizationRoot)
            {
                foreach (ErrorReport report in history)
                {
                    if (report.Severity >= minimumSeverity)
                        results.Add(report);
                }
            }

            return results.ToArray();
        }

        public static ErrorReport[] GetSubsystemHistory(
            string subsystem)
        {
            List<ErrorReport> results =
                new List<ErrorReport>();

            lock (synchronizationRoot)
            {
                foreach (ErrorReport report in history)
                {
                    if (string.Equals(
                        report.Subsystem,
                        subsystem,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        results.Add(report);
                    }
                }
            }

            return results.ToArray();
        }

        public static ErrorReport GetReport(
            Guid reportID)
        {
            lock (synchronizationRoot)
            {
                if (lastReport != null &&
                    lastReport.ReportID == reportID)
                    return lastReport;

                foreach (ErrorReport report in history)
                {
                    if (report.ReportID == reportID)
                        return report;
                }
            }

            return null;
        }

        public static void ClearHistory()
        {
            lock (synchronizationRoot)
            {
                history.Clear();

                lastReport = null;
            }
        }

        public static void ResetStatistics()
        {
            Interlocked.Exchange(
                ref totalReported,
                0L);

            Interlocked.Exchange(
                ref totalUnhandled,
                0L);

            Interlocked.Exchange(
                ref totalCritical,
                0L);

            Interlocked.Exchange(
                ref totalFatal,
                0L);
        }

        #endregion

        #region Emergency Diagnostic System

        private static void WriteEmergencyDiagnostic(
            Exception exception)
        {
            try
            {
                if (exception == null)
                    return;

                WriteEmergencyMessage(
                    exception.ToString());
            }
            catch
            {
                // Prevent recursive diagnostic failures.
            }
        }

        private static void WriteEmergencyMessage(
            string message)
        {
            try
            {
                Trace.WriteLine(message);
            }
            catch
            {
                // Trace listeners may also fail.
            }

            try
            {
                Console.Error.WriteLine(message);
            }
            catch
            {
                // A console may not be available.
            }
        }

        #endregion

        #region Information System

        public static string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Odyssey Error Manager");

            builder.AppendLine(
                "Initialised: " +
                IsInitialized);

            builder.AppendLine(
                "Global handlers registered: " +
                GlobalHandlersRegistered);

            builder.AppendLine(
                "Automatic logging: " +
                AutomaticLogging);

            builder.AppendLine(
                "History count: " +
                HistoryCount);

            builder.AppendLine(
                "Maximum history: " +
                MaximumHistory);

            builder.AppendLine(
                "Total reported: " +
                TotalReported);

            builder.AppendLine(
                "Total unhandled: " +
                TotalUnhandled);

            builder.AppendLine(
                "Total critical: " +
                TotalCritical);

            builder.AppendLine(
                "Total fatal: " +
                TotalFatal);

            return builder.ToString();
        }

        #endregion
    }
}