// Odyssey SDK: ErrorDetails.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ErrorSystem
{
    /// <summary>Provides error details functionality in the Odyssey.Classes.Systems.ErrorSystem namespace.</summary>
    public sealed class ErrorDetails
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ErrorDetails</c>.</summary>
        public ErrorDetails()
        {
            Title = string.Empty;
            Subtitle = string.Empty;
            Category = string.Empty;
            Summary = string.Empty;
            Impact = string.Empty;
            NextStep = string.Empty;
            LikelyCause = string.Empty;
            RecoveryGuidance = string.Empty;
            ExceptionType = string.Empty;
            ExceptionMessage = string.Empty;
            UserMessage = string.Empty;

            Severity = ErrorSeverity.Error;
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the title.</summary>
        public string Title { get; set; }

        /// <summary>Gets or sets the subtitle.</summary>
        public string Subtitle { get; set; }

        /// <summary>Gets or sets the category.</summary>
        public string Category { get; set; }

        /// <summary>Gets or sets the summary.</summary>
        public string Summary { get; set; }

        /// <summary>Gets or sets the impact.</summary>
        public string Impact { get; set; }

        /// <summary>Gets or sets the next step.</summary>
        public string NextStep { get; set; }

        /// <summary>Gets or sets the likely cause.</summary>
        public string LikelyCause { get; set; }

        /// <summary>Gets or sets the recovery guidance.</summary>
        public string RecoveryGuidance { get; set; }

        /// <summary>Gets or sets the exception type.</summary>
        public string ExceptionType { get; set; }

        /// <summary>Gets or sets the exception message.</summary>
        public string ExceptionMessage { get; set; }

        /// <summary>Gets or sets the user message.</summary>
        public string UserMessage { get; set; }

        /// <summary>Gets or sets the severity.</summary>
        public ErrorSeverity Severity { get; set; }

        /// <summary>Gets or sets the is terminating.</summary>
        public bool IsTerminating { get; set; }

        /// <summary>Gets or sets the is unhandled.</summary>
        public bool IsUnhandled { get; set; }

        /// <summary>Gets whether the critical condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCritical
        {
            get
            {
                return Severity >= ErrorSeverity.Critical;
            }
        }

        /// <summary>Gets whether the fatal condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsFatal
        {
            get
            {
                return Severity == ErrorSeverity.Fatal;
            }
        }

        #endregion

        #region Information System

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>Summary</c>.</returns>
        public override string ToString()
        {
            return Summary;
        }

        #endregion
    }
}