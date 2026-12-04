// Odyssey SDK: clsPluginExecutionResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Text;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Contains the result and diagnostic information produced
    /// by an external plugin operation.
    /// </summary>
    [Serializable]
    public class clsPluginExecutionResult
    {
        /// <summary>Stores the success.</summary>
        public bool Success = false;
        /// <summary>Stores the timed out.</summary>
        public bool TimedOut = false;
        /// <summary>Stores the process started.</summary>
        public bool ProcessStarted = false;
        /// <summary>Stores the process completed.</summary>
        public bool ProcessCompleted = false;

        /// <summary>Stores the exit code.</summary>
        public int ExitCode = -1;

        /// <summary>Stores the plugin id.</summary>
        public string PluginId = "";
        /// <summary>Stores the plugin name.</summary>
        public string PluginName = "";
        /// <summary>Stores the action.</summary>
        public string Action = "";
        /// <summary>Stores the extension.</summary>
        public string Extension = "";

        /// <summary>Stores the standard output.</summary>
        public string StandardOutput = "";
        /// <summary>Stores the standard error.</summary>
        public string StandardError = "";

        /// <summary>Stores the input path.</summary>
        public string InputPath = "";
        /// <summary>Stores the output path.</summary>
        public string OutputPath = "";

        /// <summary>Stores the executable path.</summary>
        public string ExecutablePath = "";
        /// <summary>Stores the arguments.</summary>
        public string Arguments = "";
        /// <summary>Stores the working directory.</summary>
        public string WorkingDirectory = "";

        /// <summary>Stores the error message.</summary>
        public string ErrorMessage = "";
        /// <summary>Stores the diagnostic message.</summary>
        public string DiagnosticMessage = "";

        /// <summary>Stores the command section.</summary>
        public string CommandSection = "Command";
        /// <summary>Stores the output mode.</summary>
        public string OutputMode = "";

        /// <summary>Stores the output created.</summary>
        public bool OutputCreated = false;
        /// <summary>Stores the command disabled.</summary>
        public bool CommandDisabled = false;

        /// <summary>Stores the disabled reason.</summary>
        public string DisabledReason = "";

        /// <summary>Stores the execution duration.</summary>
        public TimeSpan ExecutionDuration = TimeSpan.Zero;

        /// <summary>Gets whether this object has standard output.</summary>
        public bool HasStandardOutput
        {
            get
            {
                return !String.IsNullOrWhiteSpace(StandardOutput);
            }
        }

        /// <summary>Gets whether this object has standard error.</summary>
        public bool HasStandardError
        {
            get
            {
                return !String.IsNullOrWhiteSpace(StandardError);
            }
        }

        /// <summary>Gets whether this object has error.</summary>
        public bool HasError
        {
            get
            {
                return !String.IsNullOrWhiteSpace(ErrorMessage);
            }
        }

        /// <summary>
        /// Throws an exception if the operation failed.
        /// </summary>
        public void EnsureSuccess()
        {
            if (Success)
            {
                return;
            }

            if (TimedOut)
            {
                throw new TimeoutException(GetDiagnosticReport());
            }

            throw new InvalidOperationException(
                GetDiagnosticReport());
        }

        /// <summary>
        /// Builds a detailed diagnostic report for the operation.
        /// </summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetDiagnosticReport()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Plugin: " + PluginName);
            builder.AppendLine("Plugin ID: " + PluginId);
            builder.AppendLine("Action: " + Action);
            builder.AppendLine("Extension: " + Extension);
            builder.AppendLine("Command: " + CommandSection);
            builder.AppendLine("Success: " + Success);
            builder.AppendLine("Timed Out: " + TimedOut);
            builder.AppendLine("Process Started: " + ProcessStarted);
            builder.AppendLine("Process Completed: " + ProcessCompleted);
            builder.AppendLine("Exit Code: " + ExitCode);
            builder.AppendLine("Duration: " + ExecutionDuration);

            builder.AppendLine();
            builder.AppendLine("Executable: " + ExecutablePath);
            builder.AppendLine("Arguments: " + Arguments);
            builder.AppendLine("Working Directory: " + WorkingDirectory);
            builder.AppendLine("Input: " + InputPath);
            builder.AppendLine("Output: " + OutputPath);
            builder.AppendLine("Output Created: " + OutputCreated);

            if (HasError)
            {
                builder.AppendLine();
                builder.AppendLine("Error:");
                builder.AppendLine(ErrorMessage);
            }

            if (!String.IsNullOrWhiteSpace(DiagnosticMessage))
            {
                builder.AppendLine();
                builder.AppendLine("Diagnostics:");
                builder.AppendLine(DiagnosticMessage);
            }

            if (HasStandardOutput)
            {
                builder.AppendLine();
                builder.AppendLine("Standard Output:");
                builder.AppendLine(StandardOutput);
            }

            if (HasStandardError)
            {
                builder.AppendLine();
                builder.AppendLine("Standard Error:");
                builder.AppendLine(StandardError);
            }

            return builder.ToString();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (Success)
            {
                return ProcessCompleted
                    ? "Success"
                    : "Process Started";
            }

            if (CommandDisabled)
            {
                return String.IsNullOrWhiteSpace(DisabledReason)
                    ? "Command Disabled"
                    : DisabledReason;
            }

            if (TimedOut)
            {
                return "Timed Out";
            }

            return HasError ? ErrorMessage : "Failed";
        }
    }
}