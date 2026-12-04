// Odyssey SDK: clsExceptionClassifier.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Reflection;
using System.Security;
using System.Runtime.InteropServices;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides exception classifier functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public static class clsExceptionClassifier
    {
        #region Exception Classification System

        /// <summary>Performs the classify exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <returns>The value of <c>ClassifyException( exception, isTerminating, false)</c>.</returns>
        public static ErrorDetails ClassifyException(
            Exception exception,
            bool isTerminating)
        {
            return ClassifyException(
                exception,
                isTerminating,
                false);
        }

        /// <summary>Performs the classify exception operation.</summary>
        /// <param name="exception">The exception value.</param>
        /// <param name="isTerminating">The is terminating value.</param>
        /// <param name="isUnhandled">The is unhandled value.</param>
        /// <returns>The value of <c>details</c>.</returns>
        public static ErrorDetails ClassifyException(
            Exception exception,
            bool isTerminating,
            bool isUnhandled)
        {
            ErrorDetails details =
                new ErrorDetails();

            details.IsTerminating = isTerminating;

            details.IsUnhandled = isUnhandled;

            details.Severity = isTerminating
                ? ErrorSeverity.Fatal
                : ErrorSeverity.Error;

            details.Title = isTerminating
                ? "Critical Error Detected"
                : isUnhandled
                    ? "Unhandled Error Detected"
                    : "Operation Error Detected";

            details.Subtitle =
                "Odyssey captured the failure and " +
                "prepared a structured diagnostic report.";

            details.Category =
                "General application exception";

            details.ExceptionType =
                exception == null
                    ? "Unknown"
                    : exception.GetType().FullName;

            details.ExceptionMessage =
                exception == null
                    ? "No exception message was provided."
                    : exception.Message;

            details.Summary =
                GetDiagnosticSummary(exception);

            details.Impact =
                "The current operation could not complete.";

            details.NextStep =
                "Review the diagnostic report before " +
                "retrying the operation.";

            details.LikelyCause =
                "An exception occurred during execution.";

            details.RecoveryGuidance =
                "Preserve the diagnostic report and " +
                "review the exception details.";

            details.UserMessage =
                "Odyssey encountered an exception.";

            if (exception is FileNotFoundException)
            {
                SetClassification(
                    details,
                    "Required File Missing",
                    "File system / missing file",
                    "A required file could not be located.",
                    "Check the expected file path.",
                    "A resource, configuration file or " +
                    "assembly is missing or was moved.",
                    "Restore the missing file or correct " +
                    "the configured path.");
            }
            else if (exception is DirectoryNotFoundException)
            {
                SetClassification(
                    details,
                    "Required Folder Missing",
                    "File system / missing directory",
                    "A required directory is unavailable.",
                    "Verify the configured directory.",
                    "The directory was moved, removed " +
                    "or is currently inaccessible.",
                    "Restore the directory or update " +
                    "the configured path.");
            }
            else if (exception is DllNotFoundException)
            {
                SetClassification(
                    details,
                    "Required DLL Missing",
                    "Native dependency / missing DLL",
                    "A native dependency could not load.",
                    "Check the dependency installation.",
                    "A native library or one of its " +
                    "dependencies could not be located.",
                    "Restore the required DLL and verify " +
                    "its architecture and search path.");
            }
            else if (exception is FileLoadException)
            {
                SetClassification(
                    details,
                    "File Or Assembly Load Failed",
                    "Assembly loading / incompatible file",
                    "A required file could not be loaded.",
                    "Review assembly and Fusion details.",
                    "The runtime rejected a file because " +
                    "of version, trust, policy or " +
                    "dependency problems.",
                    "Restore the expected assembly " +
                    "and verify its dependencies.");
            }
            else if (exception is BadImageFormatException)
            {
                SetClassification(
                    details,
                    "Incompatible File Or DLL",
                    "Binary format / architecture mismatch",
                    "A binary dependency is incompatible.",
                    "Check the file format and architecture.",
                    "A binary may be corrupted, invalid " +
                    "or built for another architecture.",
                    "Use a dependency compatible with " +
                    "the current process architecture.");
            }
            else if (exception is ReflectionTypeLoadException)
            {
                SetClassification(
                    details,
                    "Type Loading Failed",
                    "Reflection / assembly type loading",
                    "One or more types could not load.",
                    "Review the Loader Exceptions section.",
                    "An assembly references unavailable " +
                    "or incompatible types.",
                    "Restore missing dependencies or " +
                    "update the affected assembly.");
            }
            else if (exception is EntryPointNotFoundException)
            {
                SetClassification(
                    details,
                    "Native Entry Point Missing",
                    "Native dependency / missing function",
                    "A required native function is unavailable.",
                    "Verify the native library version.",
                    "The DLL does not export the " +
                    "requested function.",
                    "Install the expected native library " +
                    "and verify the P/Invoke declaration.");
            }
            else if (exception is TypeLoadException)
            {
                SetClassification(
                    details,
                    "Managed Type Loading Failed",
                    "Managed assembly / type loading",
                    "A required managed type could not load.",
                    "Check assembly compatibility.",
                    "The expected type is missing or " +
                    "incompatible with the current assembly.",
                    "Restore the correct assembly version.");
            }
            else if (exception is MissingMethodException)
            {
                SetClassification(
                    details,
                    "Required Method Missing",
                    "Managed assembly / API mismatch",
                    "A required method is unavailable.",
                    "Check referenced assembly versions.",
                    "The loaded assembly does not expose " +
                    "the expected method signature.",
                    "Rebuild against the correct API " +
                    "or restore the expected dependency.");
            }
            else if (exception is InvalidDataException)
            {
                SetClassification(
                    details,
                    "Invalid Resource Data",
                    "Resource processing / invalid data",
                    "The resource could not be processed.",
                    "Verify the resource format and contents.",
                    "The resource may contain malformed, " +
                    "unsupported or corrupted data.",
                    "Restore a valid resource and verify " +
                    "the expected game and format version.");
            }
            else if (exception is EndOfStreamException)
            {
                SetClassification(
                    details,
                    "Unexpected End Of Stream",
                    "Binary processing / incomplete data",
                    "The resource ended before the " +
                    "expected data could be read.",
                    "Check resource size and binary offsets.",
                    "The resource may be truncated or " +
                    "contain invalid size information.",
                    "Restore the complete resource and " +
                    "verify the binary parser.");
            }
            else if (exception is PathTooLongException)
            {
                SetClassification(
                    details,
                    "File Path Too Long",
                    "File system / path length",
                    "The configured path cannot be processed.",
                    "Move the resource to a shorter path.",
                    "The path exceeds a supported limit.",
                    "Shorten directory and file names.");
            }
            else if (exception is UnauthorizedAccessException)
            {
                SetClassification(
                    details,
                    "Access Denied",
                    "Security / file system permissions",
                    "Access to a resource was denied.",
                    "Check the resource permissions.",
                    "The process lacks the required access " +
                    "or the destination is protected.",
                    "Use an authorised, accessible path.");
            }
            else if (exception is SecurityException)
            {
                SetClassification(
                    details,
                    "Security Restriction",
                    "Runtime security / permissions",
                    "The runtime rejected an operation.",
                    "Review the applicable security policy.",
                    "The operation requires permissions " +
                    "that are not available.",
                    "Correct the permissions or use an " +
                    "authorised execution environment.");
            }
            else if (exception is IOException)
            {
                SetClassification(
                    details,
                    "Input Or Output Failure",
                    "File system / input and output",
                    "A file operation could not complete.",
                    "Check file availability and storage.",
                    "The file may be locked, inaccessible " +
                    "or affected by a storage failure.",
                    "Resolve the underlying I/O problem " +
                    "before retrying.");
            }
            else if (exception is ArgumentOutOfRangeException)
            {
                SetClassification(
                    details,
                    "Argument Outside Valid Range",
                    "Programming / argument validation",
                    "An invalid value reached a function.",
                    "Review the supplied argument.",
                    "The value exceeds the range supported " +
                    "by the operation.",
                    "Correct the argument before retrying.");
            }
            else if (exception is ArgumentNullException)
            {
                SetClassification(
                    details,
                    "Required Argument Missing",
                    "Programming / null argument",
                    "A required argument was not supplied.",
                    "Check the calling function.",
                    "A null value was passed where an " +
                    "initialised object was required.",
                    "Initialise the required argument.");
            }
            else if (exception is ArgumentException)
            {
                SetClassification(
                    details,
                    "Invalid Function Argument",
                    "Programming / argument validation",
                    "The supplied argument is invalid.",
                    "Review the function requirements.",
                    "The argument does not satisfy the " +
                    "operation's validation rules.",
                    "Correct the supplied value.");
            }
            else if (exception is IndexOutOfRangeException)
            {
                SetClassification(
                    details,
                    "Invalid Collection Index",
                    "Programming / collection bounds",
                    "An invalid collection index was used.",
                    "Check array and resource indices.",
                    "An index exceeds the available " +
                    "collection boundaries.",
                    "Validate indices and resource counts.");
            }
            else if (exception is NullReferenceException)
            {
                SetClassification(
                    details,
                    "Uninitialised Object Reference",
                    "Programming / null reference",
                    "An unavailable object was accessed.",
                    "Inspect the reported stack trace.",
                    "An object was not initialised or " +
                    "was unexpectedly set to null.",
                    "Correct object initialisation and " +
                    "reference validation.");
            }
            else if (exception is ObjectDisposedException)
            {
                SetClassification(
                    details,
                    "Disposed Object Accessed",
                    "Runtime / object lifetime",
                    "An object is no longer available.",
                    "Review the object's lifetime.",
                    "A stream, resource or object was " +
                    "used after disposal.",
                    "Create a valid replacement instance " +
                    "and correct disposal ordering.");
            }
            else if (exception is InvalidOperationException)
            {
                SetClassification(
                    details,
                    "Invalid Operation",
                    "Runtime / invalid object state",
                    "The operation is not currently valid.",
                    "Review the object's current state.",
                    "The operation was invoked before " +
                    "its prerequisites were satisfied.",
                    "Complete the required initialisation " +
                    "or correct the operation sequence.");
            }
            else if (exception is NotSupportedException)
            {
                SetClassification(
                    details,
                    "Unsupported Operation",
                    "Compatibility / unsupported feature",
                    "The requested operation is unsupported.",
                    "Check format and feature compatibility.",
                    "The resource or runtime does not " +
                    "support the requested operation.",
                    "Use a supported format or operation.");
            }
            else if (exception is FormatException)
            {
                SetClassification(
                    details,
                    "Invalid Value Format",
                    "Data conversion / invalid format",
                    "A value could not be interpreted.",
                    "Review the supplied data format.",
                    "The value does not match the " +
                    "expected representation.",
                    "Correct the value or conversion rules.");
            }
            else if (exception is OverflowException)
            {
                SetClassification(
                    details,
                    "Numeric Overflow",
                    "Arithmetic / numeric range",
                    "A numeric value exceeded its range.",
                    "Check resource sizes and calculations.",
                    "A calculation or conversion exceeded " +
                    "the destination numeric type.",
                    "Validate numeric ranges and offsets.");
            }
            else if (exception is DivideByZeroException)
            {
                SetClassification(
                    details,
                    "Division By Zero",
                    "Arithmetic / invalid calculation",
                    "A calculation could not complete.",
                    "Inspect the calculation inputs.",
                    "A divisor contained a zero value.",
                    "Validate the divisor before division.");
            }
            else if (exception is OutOfMemoryException)
            {
                SetClassification(
                    details,
                    "Insufficient Memory",
                    "Runtime / memory allocation",
                    "A memory allocation failed.",
                    "Stop the affected operation.",
                    "The process exhausted available " +
                    "memory or address space.",
                    "Reduce resource sizes or restart " +
                    "the host application.");

                details.Severity = ErrorSeverity.Critical;
            }
            else if (exception is AccessViolationException)
            {
                SetClassification(
                    details,
                    "Invalid Memory Access",
                    "Native runtime / memory access",
                    "An invalid memory address was accessed.",
                    "Stop the affected operation.",
                    "Native or unsafe code may have " +
                    "accessed invalid memory.",
                    "Restart the application and inspect " +
                    "native dependency compatibility.");

                details.Severity = ErrorSeverity.Critical;
            }
            else if (exception is SEHException)
            {
                SetClassification(
                    details,
                    "Native Runtime Exception",
                    "Native runtime / unmanaged exception",
                    "An unmanaged operation failed.",
                    "Review native dependency diagnostics.",
                    "An unmanaged component raised " +
                    "a structured exception.",
                    "Inspect the native component and " +
                    "restart if application state is unsafe.");

                details.Severity = ErrorSeverity.Critical;
            }
            else if (exception is OperationCanceledException)
            {
                SetClassification(
                    details,
                    "Operation Cancelled",
                    "Execution / cancellation",
                    "The current operation was cancelled.",
                    "Retry the operation if required.",
                    "A cancellation request interrupted " +
                    "the operation.",
                    "No recovery is normally required.");

                details.Severity = ErrorSeverity.Information;
            }
            else if (exception is TimeoutException)
            {
                SetClassification(
                    details,
                    "Operation Timed Out",
                    "Execution / timeout",
                    "The operation exceeded its time limit.",
                    "Check the operation and retry.",
                    "A dependency or operation did not " +
                    "respond within the expected time.",
                    "Resolve the underlying delay before " +
                    "retrying.");
            }
            else if (exception is AggregateException)
            {
                SetClassification(
                    details,
                    "Multiple Exceptions Detected",
                    "Execution / aggregate exception",
                    "One or more operations failed.",
                    "Review all nested exception details.",
                    "Multiple failures were collected " +
                    "into a single exception.",
                    "Resolve the individual failures " +
                    "reported in the exception tree.");
            }

            ApplyTerminationStatus(details);

            return details;
        }

        #endregion

        #region Classification Utilities

        /// <summary>Sets classification.</summary>
        /// <param name="details">The details value.</param>
        /// <param name="title">The title value.</param>
        /// <param name="category">The category value.</param>
        /// <param name="impact">The impact value.</param>
        /// <param name="nextStep">The next step value.</param>
        /// <param name="likelyCause">The likely cause value.</param>
        /// <param name="recoveryGuidance">The recovery guidance value.</param>
        private static void SetClassification(
            ErrorDetails details,
            string title,
            string category,
            string impact,
            string nextStep,
            string likelyCause,
            string recoveryGuidance)
        {
            details.Title = title;

            details.Category = category;

            details.Impact = impact;

            details.NextStep = nextStep;

            details.LikelyCause = likelyCause;

            details.RecoveryGuidance = recoveryGuidance;

            details.UserMessage = impact;
        }

        /// <summary>Applies termination status.</summary>
        /// <param name="details">The details value.</param>
        private static void ApplyTerminationStatus(
            ErrorDetails details)
        {
            if (!details.IsTerminating)
                return;

            details.Severity = ErrorSeverity.Fatal;

            details.Impact +=
                " The host application is terminating.";

            details.NextStep =
                "Preserve the diagnostic report and " +
                "restart the host application.";

            details.RecoveryGuidance +=
                " Execution cannot safely be assumed " +
                "to continue.";
        }

        #endregion

        #region Diagnostic Summary System

        /// <summary>Gets diagnostic summary.</summary>
        /// <param name="exception">The exception value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetDiagnosticSummary(
            Exception exception)
        {
            if (exception == null)
                return "No exception details were provided.";

            FileNotFoundException missingFile =
                exception as FileNotFoundException;

            if (missingFile != null)
            {
                return "File not found" +
                    FormatFileName(missingFile.FileName);
            }

            FileLoadException fileLoad =
                exception as FileLoadException;

            if (fileLoad != null)
            {
                return "File or assembly load failed" +
                    FormatFileName(fileLoad.FileName);
            }

            BadImageFormatException badImage =
                exception as BadImageFormatException;

            if (badImage != null)
            {
                return "Invalid binary format" +
                    FormatFileName(badImage.FileName) +
                    ". " +
                    badImage.Message;
            }

            return exception.GetType().FullName +
                ": " +
                exception.Message;
        }

        /// <summary>Formats file name.</summary>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string FormatFileName(
            string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return ": file name unavailable.";

            return ": " + fileName;
        }

        #endregion
    }
}