// Odyssey SDK: clsErrorReporter.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides error reporter functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public static class clsErrorReporter
    {
        #region Constants

        /// <summary>Stores the section separator.</summary>
        public const string SectionSeparator =
            "============================================================";

        /// <summary>Stores the maximum exception depth.</summary>
        public const int MaximumExceptionDepth = 32;

        /// <summary>Stores the maximum exception count.</summary>
        public const int MaximumExceptionCount = 128;

        #endregion

        #region Report Configuration

        /// <summary>Gets or sets the include machine information.</summary>
        public static bool IncludeMachineInformation
        {
            get;
            set;
        }

        /// <summary>Gets or sets the include user information.</summary>
        public static bool IncludeUserInformation
        {
            get;
            set;
        }

        /// <summary>Gets or sets the include directory information.</summary>
        public static bool IncludeDirectoryInformation
        {
            get;
            set;
        }

        /// <summary>Gets or sets the include exception data.</summary>
        public static bool IncludeExceptionData
        {
            get;
            set;
        }

        /// <summary>Gets or sets the include fusion logs.</summary>
        public static bool IncludeFusionLogs
        {
            get;
            set;
        }

        #endregion

        #region Constructors

        /// <summary>Initializes shared state for <c>clsErrorReporter</c>.</summary>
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

        /// <summary>Creates report.</summary>
        /// <param name="exception">The exception value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Creates report.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <returns>The resulting <c>ErrorReport</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Creates report.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <param name="isUnhandled">The is unhandled value.</param>
        /// <param name="subsystem">The subsystem value.</param>
        /// <param name="operation">The operation value.</param>
        /// <returns>The value of <c>report</c>.</returns>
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

        /// <summary>Builds diagnostic text.</summary>
        /// <param name="report">The report value.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: report.</exception>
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

        /// <summary>Appends report header.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="report">The report value.</param>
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

        /// <summary>Appends error overview.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="report">The report value.</param>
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

        /// <summary>Appends error context.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="report">The report value.</param>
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

        /// <summary>Appends process information.</summary>
        /// <param name="builder">The builder value.</param>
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

        /// <summary>Gets odyssey assembly name.</summary>
        /// <returns>The value of <c>typeof(clsErrorReporter) .Assembly .GetName() .Name</c>.</returns>
        public static string GetOdysseyAssemblyName()
        {
            return typeof(clsErrorReporter)
                .Assembly
                .GetName()
                .Name;
        }

        /// <summary>Gets odyssey assembly version.</summary>
        /// <returns>The value of <c>version == null ? &quot;Unknown&quot; : version.ToString()</c>.</returns>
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

        /// <summary>Gets host application name.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetHostApplicationName()
        {
            Assembly assembly =
                Assembly.GetEntryAssembly();

            if (assembly == null)
                return AppDomain.CurrentDomain.FriendlyName;

            return assembly.GetName().Name;
        }

        /// <summary>Gets host application version.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Provides exception reference comparer functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
        private sealed class ExceptionReferenceComparer :
            IEqualityComparer<Exception>
        {
            /// <summary>Performs the equals operation.</summary>
            /// <param name="first">The first value.</param>
            /// <param name="second">The second value.</param>
            /// <returns>The value of <c>object.ReferenceEquals( first, second)</c>.</returns>
            public bool Equals(
                Exception first,
                Exception second)
            {
                return object.ReferenceEquals(
                    first,
                    second);
            }

            /// <summary>Returns a hash code for this object's equality comparison.</summary>
            /// <param name="exception">The exception value.</param>
            /// <returns>The value of <c>RuntimeHelpers.GetHashCode( exception)</c>.</returns>
            public int GetHashCode(
                Exception exception)
            {
                return RuntimeHelpers.GetHashCode(
                    exception);
            }
        }

        /// <summary>Provides exception traversal context functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
        private sealed class ExceptionTraversalContext
        {
            /// <summary>Stores the visited.</summary>
            public readonly HashSet<Exception> Visited =
                new HashSet<Exception>(
                    new ExceptionReferenceComparer());

            /// <summary>Stores the count.</summary>
            public int Count;
        }

        /// <summary>Appends exception tree.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="exception">The exception value.</param>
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

        /// <summary>Appends exception details.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="exception">The exception value.</param>
        /// <param name="sectionTitle">The section title value.</param>
        /// <param name="depth">The depth value.</param>
        /// <param name="context">The context value.</param>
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

        /// <summary>Appends special exception details.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="exception">The exception value.</param>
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

        /// <summary>Appends exception data.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="exception">The exception value.</param>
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

        /// <summary>Gets exception h result.</summary>
        /// <param name="exception">The exception value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the safe get value operation.</summary>
        /// <param name="getter">The getter callback.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the safe object to string operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Appends section.</summary>
        /// <param name="builder">The builder value.</param>
        /// <param name="title">The title value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: builder.</exception>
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