// Odyssey SDK: clsPluginCommand.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Defines the execution configuration of an external plugin command.
    /// </summary>
    [Serializable]
    public class clsPluginCommand
    {
        /// <summary>Stores the executable.</summary>
        public string Executable;
        /// <summary>Stores the arguments.</summary>
        public string Arguments;
        /// <summary>Stores the working directory.</summary>
        public string WorkingDirectory;

        /// <summary>Stores the output mode.</summary>
        public string OutputMode;
        /// <summary>Stores the output extension.</summary>
        public string OutputExtension;

        /// <summary>Stores the capture std out.</summary>
        public bool CaptureStdOut;
        /// <summary>Stores the capture std err.</summary>
        public bool CaptureStdErr;

        /// <summary>Stores the timeout ms.</summary>
        public int TimeoutMS;

        /// <summary>Stores the wait for exit.</summary>
        public bool WaitForExit;
        /// <summary>Stores the show window.</summary>
        public bool ShowWindow;
        /// <summary>Stores the overwrite output.</summary>
        public bool OverwriteOutput;

        /// <summary>Stores the success exit code.</summary>
        public int SuccessExitCode;
        /// <summary>Stores the treat std err as failure.</summary>
        public bool TreatStdErrAsFailure;

        /// <summary>Stores the section name.</summary>
        public string SectionName;
        /// <summary>Stores the enabled.</summary>
        public bool Enabled;
        /// <summary>Stores the disabled reason.</summary>
        public string DisabledReason;

        /// <summary>Initializes a new instance of <c>clsPluginCommand</c>.</summary>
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

        /// <summary>Gets whether this object has timeout.</summary>
        public bool HasTimeout
        {
            get { return TimeoutMS > 0; }
        }

        /// <summary>Gets the produces output.</summary>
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

        /// <summary>Gets the uses standard output.</summary>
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

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(clsPluginCommand)MemberwiseClone()</c>.</returns>
        public clsPluginCommand Clone()
        {
            return (clsPluginCommand)MemberwiseClone();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Executable ?? String.Empty</c>.</returns>
        public override string ToString()
        {
            return Executable ?? String.Empty;
        }
    }
}