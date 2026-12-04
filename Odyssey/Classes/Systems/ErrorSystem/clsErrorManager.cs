// Odyssey SDK: clsErrorManager.cs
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
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides error manager functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public static class clsErrorManager
    {
        #region Constants

        /// <summary>Stores the default maximum history.</summary>
        public const int DefaultMaximumHistory = 100;

        #endregion

        #region Fields

        /// <summary>Stores the synchronization root.</summary>
        private static readonly object synchronizationRoot =
            new object();

        /// <summary>Stores the history.</summary>
        private static readonly List<ErrorReport> history =
            new List<ErrorReport>();

        /// <summary>Stores the logger.</summary>
        private static clsErrorLogger logger;

        /// <summary>Stores the initialized.</summary>
        private static bool initialized;

        /// <summary>Stores the global handlers registered.</summary>
        private static bool globalHandlersRegistered;

        /// <summary>Stores the maximum history.</summary>
        private static int maximumHistory =
            DefaultMaximumHistory;

        /// <summary>Stores the total reported.</summary>
        private static long totalReported;

        /// <summary>Stores the total unhandled.</summary>
        private static long totalUnhandled;

        /// <summary>Stores the total critical.</summary>
        private static long totalCritical;

        /// <summary>Stores the total fatal.</summary>
        private static long totalFatal;

        /// <summary>Stores the last report.</summary>
        private static ErrorReport lastReport;

        /// <summary>Stores the reporting exception.</summary>
        [ThreadStatic]
        private static bool reportingException;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the error reported.</summary>
        public static event EventHandler<ErrorReportEventArgs>
            ErrorReported;

        /// <summary>Notifies subscribers about the critical error reported.</summary>
        public static event EventHandler<ErrorReportEventArgs>
            CriticalErrorReported;

        /// <summary>Notifies subscribers about the fatal error reported.</summary>
        public static event EventHandler<ErrorReportEventArgs>
            FatalErrorReported;

        /// <summary>Notifies subscribers about the unhandled error reported.</summary>
        public static event EventHandler<ErrorReportEventArgs>
            UnhandledErrorReported;

        #endregion

        #region Properties

        /// <summary>Gets whether the initialized condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets the global handlers registered.</summary>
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

        /// <summary>Gets or sets the automatic logging.</summary>
        public static bool AutomaticLogging
        {
            get;
            set;
        }

        /// <summary>Gets or sets the observe unobserved task exceptions.</summary>
        public static bool ObserveUnobservedTaskExceptions
        {
            get;
            set;
        }

        /// <summary>Gets the logger.</summary>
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

        /// <summary>Gets or sets the maximum history.</summary>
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

        /// <summary>Gets the history count.</summary>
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

        /// <summary>Gets the last report.</summary>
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

        /// <summary>Gets the total reported.</summary>
        public static long TotalReported
        {
            get
            {
                return Interlocked.Read(
                    ref totalReported);
            }
        }

        /// <summary>Gets the total unhandled.</summary>
        public static long TotalUnhandled
        {
            get
            {
                return Interlocked.Read(
                    ref totalUnhandled);
            }
        }

        /// <summary>Gets the total critical.</summary>
        public static long TotalCritical
        {
            get
            {
                return Interlocked.Read(
                    ref totalCritical);
            }
        }

        /// <summary>Gets the total fatal.</summary>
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

        /// <summary>Initializes shared state for <c>clsErrorManager</c>.</summary>
        static clsErrorManager()
        {
            AutomaticLogging = true;

            ObserveUnobservedTaskExceptions = false;
        }

        #endregion

        #region Initialisation System

        /// <summary>Initializes the current object.</summary>
        public static void Initialize()
        {
            Initialize(
                clsErrorLogger.GetDefaultLogDirectory(),
                false);
        }

        /// <summary>Initializes the current object.</summary>
        /// <param name="registerGlobalHandlers">The register global handlers value.</param>
        public static void Initialize(
            bool registerGlobalHandlers)
        {
            Initialize(
                clsErrorLogger.GetDefaultLogDirectory(),
                registerGlobalHandlers);
        }

        /// <summary>Initializes the current object.</summary>
        /// <param name="logDirectory">The log directory value.</param>
        /// <param name="registerGlobalHandlers">The register global handlers value.</param>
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

        /// <summary>Checks initialized.</summary>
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

        /// <summary>Performs the shutdown operation.</summary>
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

        /// <summary>Registers global exception handlers.</summary>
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

        /// <summary>Unregisters global exception handlers.</summary>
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

        /// <summary>Performs the on unhandled exception operation.</summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="arguments">The arguments value.</param>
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

        /// <summary>Performs the on unobserved task exception operation.</summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="arguments">The arguments value.</param>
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

        /// <summary>Performs the report exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the report exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the report exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the report exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <param name="isUnhandled">The is unhandled value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the report message operation.</summary>
        /// <param name="message">The message value.</param>
        /// <param name="severity">The severity value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A diagnostic message is required..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: severity.</exception>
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

        /// <summary>Performs the report warning operation.</summary>
        /// <param name="message">The message value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the report information operation.</summary>
        /// <param name="message">The message value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the publish report operation.</summary>
        /// <param name="report">The report value.</param>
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

        /// <summary>Performs the raise report events operation.</summary>
        /// <param name="report">The report value.</param>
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

        /// <summary>Performs the invoke event handlers operation.</summary>
        /// <param name="handlers">The handlers value.</param>
        /// <param name="arguments">The arguments value.</param>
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

        /// <summary>Performs the trim history operation.</summary>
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

        /// <summary>Gets history.</summary>
        /// <returns>The value of <c>history.ToArray()</c>.</returns>
        public static ErrorReport[] GetHistory()
        {
            lock (synchronizationRoot)
            {
                return history.ToArray();
            }
        }

        /// <summary>Gets history.</summary>
        /// <param name="minimumSeverity">The minimum severity value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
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

        /// <summary>Gets subsystem history.</summary>
        /// <param name="subsystem">The subsystem value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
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

        /// <summary>Gets report.</summary>
        /// <param name="reportID">The report id value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Clears history.</summary>
        public static void ClearHistory()
        {
            lock (synchronizationRoot)
            {
                history.Clear();

                lastReport = null;
            }
        }

        /// <summary>Resets statistics.</summary>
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

        /// <summary>Writes emergency diagnostic.</summary>
        /// <param name="exception">The exception value.</param>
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

        /// <summary>Writes emergency message.</summary>
        /// <param name="message">The message value.</param>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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