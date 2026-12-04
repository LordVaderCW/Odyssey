using System;

namespace Odyssey.Classes.Systems.PluginSystem
{
    /// <summary>
    /// Provides progress information for plugin operations.
    /// </summary>
    public class clsPluginProgressEventArgs : EventArgs
    {
        public string Message { get; private set; }
        public string Status { get; private set; }
        public int ProgressValue { get; private set; }

        public long ReceivedBytes { get; private set; }
        public long TotalBytes { get; private set; }

        public clsPluginProgressEventArgs(
            string messageText,
            string statusText,
            int progressValue)
            : this(messageText, statusText, progressValue, 0, -1)
        {
        }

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

        public bool HasKnownTotal
        {
            get { return TotalBytes > 0; }
        }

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

        public bool IsComplete
        {
            get { return ProgressValue == 100; }
        }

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