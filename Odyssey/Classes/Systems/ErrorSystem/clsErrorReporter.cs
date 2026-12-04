using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    public static class clsErrorReporter
    {
        #region Constants

        public const string SectionSeparator =
            "============================================================";

        public const int MaximumExceptionDepth = 32;

        public const int MaximumExceptionCount = 128;

        #endregion

        #region Report Configuration

        public static bool IncludeMachineInformation
        {
            get;
            set;
        }

        public static bool IncludeUserInformation
        {
            get;
            set;
        }

        public static bool IncludeDirectoryInformation
        {
            get;
            set;
        }

        public static bool IncludeExceptionData
        {
            get;
            set;
        }

        public static bool IncludeFusionLogs
        {
            get;
            set;
        }

        #endregion

        #region Constructors

        static clsErrorReporter()
        {
            IncludeMachineInformation = false;

            IncludeUserInformation = false;

            IncludeDirectoryInformation = false;

            IncludeExceptionData = true;

            IncludeFusionLogs = true;
        }

        #endregion

        #region Report Creation System

        public static ErrorReport CreateReport(
            Exception exception)
        {
            return CreateReport(
                exception,
                false,
                false,
                string.Empty,
                string.Empty);
        }

        public static ErrorReport CreateReport(
            Exception exception,
            bool isTerminating)
        {
            return CreateReport(
                exception,
                isTerminating,
                false,
                string.Empty,
                string.Empty);
        }

        public static ErrorReport CreateReport(
            Exception exception,
            bool isTerminating,
            bool isUnhandled,
            string subsystem,
            string operation)
        {
            ErrorDetails details =
                clsExceptionClassifier.ClassifyException(
                    exception,
                    isTerminating,
                    isUnhandled);

            ErrorReport report =
                new ErrorReport(
                    exception,
                    details,
                    subsystem,
                    operation);

            report.DiagnosticText =
                BuildDiagnosticText(report);

            return report;
        }

        #endregion

        #region Diagnostic Text System

        public static string BuildDiagnosticText(
            ErrorReport report)
        {
            if (report == null)
                throw new ArgumentNullException("report");

            StringBuilder builder =
                new StringBuilder();

            AppendReportHeader(
                builder,
                report);

            AppendErrorOverview(
                builder,
                report);

            AppendSection(
                builder,
                "LIKELY CAUSE");

            builder.AppendLine(
                report.Details.LikelyCause);

            AppendSection(
                builder,
                "RECOVERY GUIDANCE");

            builder.AppendLine(
                report.Details.RecoveryGuidance);

            AppendErrorContext(
                builder,
                report);

            AppendExceptionTree(
                builder,
                report.Exception);

            AppendSection(
                builder,
                "END OF DIAGNOSTIC REPORT");

            return builder.ToString();
        }

        #endregion

        #region Report Header System

        private static void AppendReportHeader(
            StringBuilder builder,
            ErrorReport report)
        {
            AppendSection(
                builder,
                "ODYSSEY ERROR REPORT");

            builder.AppendLine(
                "Report ID: " +
                report.ReportID.ToString());

            builder.AppendLine(
                "Timestamp UTC: " +
                report.Timestamp.ToString(
                    "yyyy-MM-dd HH:mm:ss.fff",
                    CultureInfo.InvariantCulture));

            builder.AppendLine(
                "Timestamp Local: " +
                report.LocalTimestamp.ToString(
                    "yyyy-MM-dd HH:mm:ss.fff",
                    CultureInfo.InvariantCulture));

            builder.AppendLine(
                "Severity: " +
                report.Severity);

            builder.AppendLine(
                "Unhandled: " +
                report.IsUnhandled);

            builder.AppendLine(
                "Application terminating: " +
                report.IsTerminating);
        }

        #endregion

        #region Error Overview System

        private static void AppendErrorOverview(
            StringBuilder builder,
            ErrorReport report)
        {
            ErrorDetails details =
                report.Details;

            AppendSection(
                builder,
                "ERROR OVERVIEW");

            builder.AppendLine(
                "Title: " + details.Title);

            builder.AppendLine(
                "Category: " + details.Category);

            builder.AppendLine(
                "Summary: " + details.Summary);

            builder.AppendLine(
                "Exception type: " +
                details.ExceptionType);

            builder.AppendLine(
                "Message: " +
                details.ExceptionMessage);

            builder.AppendLine(
                "Impact: " +
                details.Impact);

            builder.AppendLine(
                "Recommended next step: " +
                details.NextStep);
        }

        #endregion

        #region Error Context System

        private static void AppendErrorContext(
            StringBuilder builder,
            ErrorReport report)
        {
            AppendSection(
                builder,
                "ERROR CONTEXT");

            builder.AppendLine(
                "Subsystem: " +
                report.Subsystem);

            builder.AppendLine(
                "Operation: " +
                report.Operation);

            builder.AppendLine(
                "Odyssey assembly: " +
                GetOdysseyAssemblyName());

            builder.AppendLine(
                "Odyssey version: " +
                GetOdysseyAssemblyVersion());

            builder.AppendLine(
                "Host application: " +
                GetHostApplicationName());

            builder.AppendLine(
                "Host version: " +
                GetHostApplicationVersion());

            builder.AppendLine(
                ".NET runtime: " +
                Environment.Version);

            builder.AppendLine(
                "Operating system: " +
                Environment.OSVersion);

            builder.AppendLine(
                "Process architecture: " +
                (Environment.Is64BitProcess
                    ? "64-bit"
                    : "32-bit"));

            builder.AppendLine(
                "Operating system architecture: " +
                (Environment.Is64BitOperatingSystem
                    ? "64-bit"
                    : "32-bit"));

            builder.AppendLine(
                "Processor count: " +
                Environment.ProcessorCount);

            builder.AppendLine(
                "Managed thread ID: " +
                Thread.CurrentThread.ManagedThreadId);

            builder.AppendLine(
                "Thread name: " +
                (Thread.CurrentThread.Name ??
                    "(unnamed)"));

            builder.AppendLine(
                "AppDomain: " +
                AppDomain.CurrentDomain.FriendlyName);

            builder.AppendLine(
                "Debugger attached: " +
                Debugger.IsAttached);

            AppendProcessInformation(builder);

            if (IncludeMachineInformation)
            {
                builder.AppendLine(
                    "Machine: " +
                    SafeGetValue(
                        delegate
                        {
                            return Environment.MachineName;
                        }));
            }

            if (IncludeUserInformation)
            {
                builder.AppendLine(
                    "User: " +
                    SafeGetValue(
                        delegate
                        {
                            return Environment.UserName;
                        }));
            }

            if (IncludeDirectoryInformation)
            {
                builder.AppendLine(
                    "Working directory: " +
                    SafeGetValue(
                        delegate
                        {
                            return Environment.CurrentDirectory;
                        }));

                builder.AppendLine(
                    "Application directory: " +
                    SafeGetValue(
                        delegate
                        {
                            return AppDomain.CurrentDomain
                                .BaseDirectory;
                        }));
            }
        }

        private static void AppendProcessInformation(
            StringBuilder builder)
        {
            try
            {
                using (Process process =
                    Process.GetCurrentProcess())
                {
                    builder.AppendLine(
                        "Process name: " +
                        process.ProcessName);

                    builder.AppendLine(
                        "Process ID: " +
                        process.Id);

                    builder.AppendLine(
                        "Working set: " +
                        process.WorkingSet64 +
                        " bytes");

                    builder.AppendLine(
                        "Private memory: " +
                        process.PrivateMemorySize64 +
                        " bytes");
                }
            }
            catch (Exception exception)
            {
                builder.AppendLine(
                    "Process information unavailable: " +
                    exception.Message);
            }
        }

        #endregion

        #region Assembly Information System

        public static string GetOdysseyAssemblyName()
        {
            return typeof(clsErrorReporter)
                .Assembly
                .GetName()
                .Name;
        }

        public static string GetOdysseyAssemblyVersion()
        {
            Version version =
                typeof(clsErrorReporter)
                    .Assembly
                    .GetName()
                    .Version;

            return version == null
                ? "Unknown"
                : version.ToString();
        }

        public static string GetHostApplicationName()
        {
            Assembly assembly =
                Assembly.GetEntryAssembly();

            if (assembly == null)
                return AppDomain.CurrentDomain.FriendlyName;

            return assembly.GetName().Name;
        }

        public static string GetHostApplicationVersion()
        {
            Assembly assembly =
                Assembly.GetEntryAssembly();

            if (assembly == null)
                return "Unknown";

            Version version =
                assembly.GetName().Version;

            return version == null
                ? "Unknown"
                : version.ToString();
        }

        #endregion

        #region Exception Tree System

        private sealed class ExceptionReferenceComparer :
            IEqualityComparer<Exception>
        {
            public bool Equals(
                Exception first,
                Exception second)
            {
                return object.ReferenceEquals(
                    first,
                    second);
            }

            public int GetHashCode(
                Exception exception)
            {
                return RuntimeHelpers.GetHashCode(
                    exception);
            }
        }

        private sealed class ExceptionTraversalContext
        {
            public readonly HashSet<Exception> Visited =
                new HashSet<Exception>(
                    new ExceptionReferenceComparer());

            public int Count;
        }

        private static void AppendExceptionTree(
            StringBuilder builder,
            Exception exception)
        {
            if (exception == null)
            {
                AppendSection(
                    builder,
                    "EXCEPTION DETAILS");

                builder.AppendLine(
                    "No exception details were provided.");

                return;
            }

            ExceptionTraversalContext context =
                new ExceptionTraversalContext();

            AppendExceptionDetails(
                builder,
                exception,
                "EXCEPTION DETAILS",
                0,
                context);
        }

        private static void AppendExceptionDetails(
            StringBuilder builder,
            Exception exception,
            string sectionTitle,
            int depth,
            ExceptionTraversalContext context)
        {
            if (exception == null)
                return;

            if (depth >= MaximumExceptionDepth)
            {
                builder.AppendLine(
                    "Maximum exception nesting depth reached.");

                return;
            }

            if (context.Count >= MaximumExceptionCount)
            {
                builder.AppendLine(
                    "Maximum exception count reached.");

                return;
            }

            if (!context.Visited.Add(exception))
            {
                builder.AppendLine(
                    "Repeated exception reference omitted.");

                return;
            }

            context.Count++;

            AppendSection(
                builder,
                sectionTitle);

            builder.AppendLine(
                "Exception number: " +
                context.Count);

            builder.AppendLine(
                "Nesting depth: " +
                depth);

            builder.AppendLine(
                "Type: " +
                exception.GetType().FullName);

            builder.AppendLine(
                "Message: " +
                exception.Message);

            builder.AppendLine(
                "Source: " +
                (exception.Source ?? string.Empty));

            builder.AppendLine(
                "Target site: " +
                SafeGetValue(
                    delegate
                    {
                        return exception.TargetSite == null
                            ? string.Empty
                            : exception.TargetSite.ToString();
                    }));

            builder.AppendLine(
                "HResult: " +
                GetExceptionHResult(exception));

            builder.AppendLine(
                "Help link: " +
                (exception.HelpLink ?? string.Empty));

            AppendSpecialExceptionDetails(
                builder,
                exception);

            if (IncludeExceptionData)
            {
                AppendExceptionData(
                    builder,
                    exception);
            }

            builder.AppendLine();

            builder.AppendLine("Stack trace:");

            builder.AppendLine(
                exception.StackTrace ??
                "(no stack trace provided)");

            ReflectionTypeLoadException loader =
                exception as ReflectionTypeLoadException;

            if (loader != null &&
                loader.LoaderExceptions != null)
            {
                AppendSection(
                    builder,
                    "LOADER EXCEPTIONS");

                for (int i = 0;
                    i < loader.LoaderExceptions.Length;
                    i++)
                {
                    AppendExceptionDetails(
                        builder,
                        loader.LoaderExceptions[i],
                        "LOADER EXCEPTION " + (i + 1),
                        depth + 1,
                        context);
                }
            }

            AggregateException aggregate =
                exception as AggregateException;

            if (aggregate != null)
            {
                AppendSection(
                    builder,
                    "AGGREGATE EXCEPTIONS");

                for (int i = 0;
                    i < aggregate.InnerExceptions.Count;
                    i++)
                {
                    AppendExceptionDetails(
                        builder,
                        aggregate.InnerExceptions[i],
                        "AGGREGATE EXCEPTION " + (i + 1),
                        depth + 1,
                        context);
                }
            }
            else if (exception.InnerException != null)
            {
                AppendExceptionDetails(
                    builder,
                    exception.InnerException,
                    "INNER EXCEPTION",
                    depth + 1,
                    context);
            }
        }

        #endregion

        #region Special Exception Information

        private static void AppendSpecialExceptionDetails(
            StringBuilder builder,
            Exception exception)
        {
            FileNotFoundException missingFile =
                exception as FileNotFoundException;

            if (missingFile != null)
            {
                builder.AppendLine(
                    "File name: " +
                    (missingFile.FileName ??
                        string.Empty));

                if (IncludeFusionLogs)
                {
                    builder.AppendLine(
                        "Fusion log: " +
                        SafeGetValue(
                            delegate
                            {
                                return missingFile.FusionLog;
                            }));
                }
            }

            FileLoadException fileLoad =
                exception as FileLoadException;

            if (fileLoad != null)
            {
                builder.AppendLine(
                    "File name: " +
                    (fileLoad.FileName ??
                        string.Empty));

                if (IncludeFusionLogs)
                {
                    builder.AppendLine(
                        "Fusion log: " +
                        SafeGetValue(
                            delegate
                            {
                                return fileLoad.FusionLog;
                            }));
                }
            }

            BadImageFormatException badImage =
                exception as BadImageFormatException;

            if (badImage != null)
            {
                builder.AppendLine(
                    "File name: " +
                    (badImage.FileName ??
                        string.Empty));

                if (IncludeFusionLogs)
                {
                    builder.AppendLine(
                        "Fusion log: " +
                        SafeGetValue(
                            delegate
                            {
                                return badImage.FusionLog;
                            }));
                }
            }

            ArgumentException argument =
                exception as ArgumentException;

            if (argument != null)
            {
                builder.AppendLine(
                    "Parameter name: " +
                    (argument.ParamName ??
                        string.Empty));
            }

            ArgumentOutOfRangeException range =
                exception as ArgumentOutOfRangeException;

            if (range != null)
            {
                builder.AppendLine(
                    "Actual value: " +
                    SafeObjectToString(
                        range.ActualValue));
            }

            ObjectDisposedException disposed =
                exception as ObjectDisposedException;

            if (disposed != null)
            {
                builder.AppendLine(
                    "Disposed object: " +
                    disposed.ObjectName);
            }

            TypeLoadException typeLoad =
                exception as TypeLoadException;

            if (typeLoad != null)
            {
                builder.AppendLine(
                    "Type name: " +
                    typeLoad.TypeName);
            }
        }

        #endregion

        #region Exception Data System

        private static void AppendExceptionData(
            StringBuilder builder,
            Exception exception)
        {
            try
            {
                if (exception.Data == null ||
                    exception.Data.Count == 0)
                    return;

                builder.AppendLine();

                builder.AppendLine(
                    "Additional exception data:");

                foreach (DictionaryEntry entry
                    in exception.Data)
                {
                    builder.AppendLine(
                        SafeObjectToString(entry.Key) +
                        ": " +
                        SafeObjectToString(entry.Value));
                }
            }
            catch (Exception dataException)
            {
                builder.AppendLine(
                    "Exception data unavailable: " +
                    dataException.Message);
            }
        }

        #endregion

        #region HResult System

        public static string GetExceptionHResult(
            Exception exception)
        {
            if (exception == null)
                return "Unavailable";

            try
            {
                int result =
                    Marshal.GetHRForException(exception);

                return "0x" +
                    result.ToString(
                        "X8",
                        CultureInfo.InvariantCulture);
            }
            catch
            {
                return "Unavailable";
            }
        }

        #endregion

        #region Diagnostic Utilities

        private static string SafeGetValue(
            Func<string> getter)
        {
            try
            {
                return getter() ?? string.Empty;
            }
            catch
            {
                return "(unavailable)";
            }
        }

        private static string SafeObjectToString(
            object value)
        {
            if (value == null)
                return "(null)";

            try
            {
                return value.ToString();
            }
            catch
            {
                return "(value unavailable)";
            }
        }

        public static void AppendSection(
            StringBuilder builder,
            string title)
        {
            if (builder == null)
                throw new ArgumentNullException("builder");

            if (builder.Length > 0)
                builder.AppendLine();

            builder.AppendLine(SectionSeparator);

            builder.AppendLine(title);

            builder.AppendLine(SectionSeparator);
        }

        #endregion
    }
}