using System;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Defines the execution configuration of an external plugin command.
    /// </summary>
    [Serializable]
    public class clsPluginCommand
    {
        public string Executable;
        public string Arguments;
        public string WorkingDirectory;

        public string OutputMode;
        public string OutputExtension;

        public bool CaptureStdOut;
        public bool CaptureStdErr;

        public int TimeoutMS;

        public bool WaitForExit;
        public bool ShowWindow;
        public bool OverwriteOutput;

        public int SuccessExitCode;
        public bool TreatStdErrAsFailure;

        public string SectionName;
        public bool Enabled;
        public string DisabledReason;

        public clsPluginCommand()
        {
            Reset();
        }

        /// <summary>
        /// Restores the default command configuration.
        /// </summary>
        public void Reset()
        {
            Executable = String.Empty;
            Arguments = String.Empty;
            WorkingDirectory = "{plugin_dir}";

            OutputMode = "File";
            OutputExtension = ".txt";

            CaptureStdOut = true;
            CaptureStdErr = true;

            TimeoutMS = 15000;

            WaitForExit = true;
            ShowWindow = false;
            OverwriteOutput = true;

            SuccessExitCode = 0;
            TreatStdErrAsFailure = false;

            SectionName = "Command";
            Enabled = true;
            DisabledReason = String.Empty;
        }

        public bool HasTimeout
        {
            get { return TimeoutMS > 0; }
        }

        public bool ProducesOutput
        {
            get
            {
                return !String.Equals(
                    OutputMode,
                    "none",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        public bool UsesStandardOutput
        {
            get
            {
                return String.Equals(
                           OutputMode,
                           "stdout",
                           StringComparison.OrdinalIgnoreCase)
                    || String.Equals(
                           OutputMode,
                           "stdoutfile",
                           StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Validates the command configuration before execution.
        /// </summary>
        public void Validate()
        {
            if (!Enabled)
            {
                throw new InvalidOperationException(
                    String.IsNullOrWhiteSpace(DisabledReason)
                    ? "The plugin command is disabled."
                    : DisabledReason);
            }

            if (String.IsNullOrWhiteSpace(Executable))
            {
                throw new InvalidOperationException(
                    "No plugin executable has been specified.");
            }

            if (TimeoutMS < 0)
            {
                throw new InvalidOperationException(
                    "The plugin timeout cannot be negative.");
            }

            string mode = (OutputMode ?? String.Empty)
                .Trim().ToLowerInvariant();

            if (mode != "file" &&
                mode != "none" &&
                mode != "stdout" &&
                mode != "stdoutfile")
            {
                throw new InvalidOperationException(
                    "Unsupported plugin output mode: " + OutputMode);
            }

            if (WaitForExit && UsesStandardOutput && !CaptureStdOut)
            {
                throw new InvalidOperationException(
                    "Standard output capture must be enabled.");
            }
        }

        public clsPluginCommand Clone()
        {
            return (clsPluginCommand)MemberwiseClone();
        }

        public override string ToString()
        {
            return Executable ?? String.Empty;
        }
    }
}