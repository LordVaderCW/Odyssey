// Odyssey SDK: clsPluginProgressEventArgs.cs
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
    /// Provides progress information for plugin operations.
    /// </summary>
    public class clsPluginProgressEventArgs : EventArgs
    {
        /// <summary>Gets the message.</summary>
        public string Message { get; private set; }
        /// <summary>Gets the status.</summary>
        public string Status { get; private set; }
        /// <summary>Gets the progress value.</summary>
        public int ProgressValue { get; private set; }

        /// <summary>Gets the received bytes.</summary>
        public long ReceivedBytes { get; private set; }
        /// <summary>Gets the total bytes.</summary>
        public long TotalBytes { get; private set; }

        /// <summary>Initializes a new instance of <c>clsPluginProgressEventArgs</c>.</summary>
        /// <param name="messageText">The message text value.</param>
        /// <param name="statusText">The status text value.</param>
        /// <param name="progressValue">The progress value value.</param>
        public clsPluginProgressEventArgs(
            string messageText,
            string statusText,
            int progressValue)
            : this(messageText, statusText, progressValue, 0, -1)
        {
        }

        /// <summary>Initializes a new instance of <c>clsPluginProgressEventArgs</c>.</summary>
        /// <param name="messageText">The message text value.</param>
        /// <param name="statusText">The status text value.</param>
        /// <param name="progressValue">The progress value value.</param>
        /// <param name="receivedBytes">The received bytes value.</param>
        /// <param name="totalBytes">The total bytes value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: progressValue; receivedBytes; totalBytes.</exception>
        public clsPluginProgressEventArgs(
            string messageText,
            string statusText,
            int progressValue,
            long receivedBytes,
            long totalBytes)
        {
            if (progressValue < 0 || progressValue > 100)
            {
                throw new ArgumentOutOfRangeException("progressValue");
            }

            if (receivedBytes < 0)
            {
                throw new ArgumentOutOfRangeException("receivedBytes");
            }

            if (totalBytes < -1)
            {
                throw new ArgumentOutOfRangeException("totalBytes");
            }

            Message = messageText ?? String.Empty;
            Status = statusText ?? String.Empty;

            ProgressValue = progressValue;
            ReceivedBytes = receivedBytes;
            TotalBytes = totalBytes;
        }

        /// <summary>Gets whether this object has known total.</summary>
        public bool HasKnownTotal
        {
            get { return TotalBytes > 0; }
        }

        /// <summary>Gets the download percentage.</summary>
        public double DownloadPercentage
        {
            get
            {
                if (!HasKnownTotal)
                {
                    return -1.0;
                }

                return Math.Min(
                    100.0,
                    (double)ReceivedBytes / TotalBytes * 100.0);
            }
        }

        /// <summary>Gets whether the complete condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsComplete
        {
            get { return ProgressValue == 100; }
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            return String.Format(
                "{0}: {1} ({2}%)",
                Message,
                Status,
                ProgressValue);
        }
    }
}