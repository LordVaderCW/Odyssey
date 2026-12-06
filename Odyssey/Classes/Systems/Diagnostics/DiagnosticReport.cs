// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Read-only inspection findings. Passing the listed checks is not proof of engine/runtime safety.</summary>
    public sealed class DiagnosticReport
    {
        /// <summary>Checks performed, including resource provenance where available.</summary>
        public List<string> Checks { get; private set; }
        /// <summary>Structural or inspection failures; inspectors cap detailed errors at 100.</summary>
        public List<string> Errors { get; private set; }
        /// <summary>Unresolved dependencies and other findings that need review.</summary>
        public List<string> Warnings { get; private set; }
        /// <summary>Inspection limits and context, not faults in the inspected resource.</summary>
        public List<string> Notes { get; private set; }
        /// <summary>Checks not performed, with reasons. These must not be counted as successful validation.</summary>
        public List<string> SkippedChecks { get; private set; }
        /// <summary>True if no errors were reported; warnings and untested behavior may remain.</summary>
        public bool Passed { get { return Errors.Count == 0; } }
        /// <summary>Creates an empty result.</summary>
        public DiagnosticReport()
        {
            Checks = new List<string>(); Errors = new List<string>(); Warnings = new List<string>();
            Notes = new List<string>(); SkippedChecks = new List<string>();
        }
        internal void Error(string message) { if (Errors.Count < 100) Errors.Add(message); }
        internal void Warn(string message) { if (Warnings.Count < 100) Warnings.Add(message); }
    }
}
