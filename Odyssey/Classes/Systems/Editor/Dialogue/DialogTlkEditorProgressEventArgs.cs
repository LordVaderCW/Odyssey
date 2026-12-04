using System;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    public sealed class DialogTlkEditorProgressEventArgs :
        EventArgs
    {
        public DialogTlkEditorProgressEventArgs(
            string operation,
            int processedEntries,
            int totalEntries)
        {
            if (totalEntries < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "totalEntries");
            }

            if (processedEntries < 0 ||
                processedEntries > totalEntries)
            {
                throw new ArgumentOutOfRangeException(
                    "processedEntries");
            }

            Operation = operation ?? String.Empty;
            ProcessedEntries = processedEntries;
            TotalEntries = totalEntries;
        }

        public string Operation
        {
            get;
            private set;
        }

        public int ProcessedEntries
        {
            get;
            private set;
        }

        public int TotalEntries
        {
            get;
            private set;
        }

        public double Percentage
        {
            get
            {
                if (TotalEntries == 0)
                {
                    return 100.0;
                }

                return
                    (double)ProcessedEntries /
                    TotalEntries * 100.0;
            }
        }

        public bool IsCompleted
        {
            get
            {
                return ProcessedEntries == TotalEntries;
            }
        }
    }
}