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
        public bool Success = false;
        public bool TimedOut = false;
        public bool ProcessStarted = false;
        public bool ProcessCompleted = false;

        public int ExitCode = -1;

        public string PluginId = "";
        public string PluginName = "";
        public string Action = "";
        public string Extension = "";

        public string StandardOutput = "";
        public string StandardError = "";

        public string InputPath = "";
        public string OutputPath = "";

        public string ExecutablePath = "";
        public string Arguments = "";
        public string WorkingDirectory = "";

        public string ErrorMessage = "";
        public string DiagnosticMessage = "";

        public string CommandSection = "Command";
        public string OutputMode = "";

        public bool OutputCreated = false;
        public bool CommandDisabled = false;

        public string DisabledReason = "";

        public TimeSpan ExecutionDuration = TimeSpan.Zero;

        public bool HasStandardOutput
        {
            get
            {
                return !String.IsNullOrWhiteSpace(StandardOutput);
            }
        }

        public bool HasStandardError
        {
            get
            {
                return !String.IsNullOrWhiteSpace(StandardError);
            }
        }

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