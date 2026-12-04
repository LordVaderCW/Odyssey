using System;

namespace Odyssey.Classes.Systems.ByteSystem
{
    public sealed class ByteOffsetChangedEventArgs :
        EventArgs
    {
        public ByteOffsetChangedEventArgs(
            long offset,
            byte? value)
        {
            Offset = offset;
            Value = value;
        }

        public long Offset { get; private set; }

        public byte? Value { get; private set; }
    }

    public sealed class ByteRangeChangedEventArgs :
        EventArgs
    {
        public ByteRangeChangedEventArgs(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            Range = range;
        }

        public ByteRange Range { get; private set; }
    }

    public sealed class ByteSourceChangedEventArgs :
        EventArgs
    {
        public ByteSourceChangedEventArgs(
            string sourcePath,
            long length,
            ByteStorageMode storageMode)
        {
            SourcePath = sourcePath ?? String.Empty;
            Length = length;
            StorageMode = storageMode;
        }

        public string SourcePath { get; private set; }

        public long Length { get; private set; }

        public ByteStorageMode StorageMode
        {
            get;
            private set;
        }
    }

    public sealed class ByteSearchCompletedEventArgs :
        EventArgs
    {
        public ByteSearchCompletedEventArgs(
            long offset,
            int patternLength,
            bool wrapped)
        {
            Offset = offset;
            PatternLength = patternLength;
            Wrapped = wrapped;
        }

        public long Offset { get; private set; }

        public int PatternLength { get; private set; }

        public bool Wrapped { get; private set; }

        public bool Found
        {
            get { return Offset >= 0L; }
        }
    }

    public sealed class ByteOperationProgressEventArgs :
        EventArgs
    {
        public ByteOperationProgressEventArgs(
            string operation,
            long processedBytes,
            long totalBytes)
        {
            Operation = operation ?? String.Empty;
            ProcessedBytes = processedBytes;
            TotalBytes = totalBytes;
        }

        public string Operation { get; private set; }

        public long ProcessedBytes { get; private set; }

        public long TotalBytes { get; private set; }

        public double Percentage
        {
            get
            {
                if (TotalBytes <= 0L)
                {
                    return 100.0;
                }

                return Math.Max(
                    0.0,
                    Math.Min(
                        100.0,
                        (double)ProcessedBytes /
                        TotalBytes * 100.0));
            }
        }
    }
}