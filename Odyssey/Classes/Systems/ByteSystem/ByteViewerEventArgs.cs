// Odyssey SDK: ByteViewerEventArgs.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>Provides byte offset changed event args functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
    public sealed class ByteOffsetChangedEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>ByteOffsetChangedEventArgs</c>.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="value">The value value.</param>
        public ByteOffsetChangedEventArgs(
            long offset,
            byte? value)
        {
            Offset = offset;
            Value = value;
        }

        /// <summary>Gets the offset.</summary>
        public long Offset { get; private set; }

        /// <summary>Gets the value.</summary>
        public byte? Value { get; private set; }
    }

    /// <summary>Provides byte range changed event args functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
    public sealed class ByteRangeChangedEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>ByteRangeChangedEventArgs</c>.</summary>
        /// <param name="range">The range value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: range.</exception>
        public ByteRangeChangedEventArgs(ByteRange range)
        {
            if (range == null)
            {
                throw new ArgumentNullException("range");
            }

            Range = range;
        }

        /// <summary>Gets the range.</summary>
        public ByteRange Range { get; private set; }
    }

    /// <summary>Provides byte source changed event args functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
    public sealed class ByteSourceChangedEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>ByteSourceChangedEventArgs</c>.</summary>
        /// <param name="sourcePath">The source path value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="storageMode">The storage mode value.</param>
        public ByteSourceChangedEventArgs(
            string sourcePath,
            long length,
            ByteStorageMode storageMode)
        {
            SourcePath = sourcePath ?? String.Empty;
            Length = length;
            StorageMode = storageMode;
        }

        /// <summary>Gets the source path.</summary>
        public string SourcePath { get; private set; }

        /// <summary>Gets the length.</summary>
        public long Length { get; private set; }

        /// <summary>Gets the storage mode.</summary>
        public ByteStorageMode StorageMode
        {
            get;
            private set;
        }
    }

    /// <summary>Provides byte search completed event args functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
    public sealed class ByteSearchCompletedEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>ByteSearchCompletedEventArgs</c>.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="patternLength">The pattern length value.</param>
        /// <param name="wrapped">The wrapped value.</param>
        public ByteSearchCompletedEventArgs(
            long offset,
            int patternLength,
            bool wrapped)
        {
            Offset = offset;
            PatternLength = patternLength;
            Wrapped = wrapped;
        }

        /// <summary>Gets the offset.</summary>
        public long Offset { get; private set; }

        /// <summary>Gets the pattern length.</summary>
        public int PatternLength { get; private set; }

        /// <summary>Gets the wrapped.</summary>
        public bool Wrapped { get; private set; }

        /// <summary>Gets the found.</summary>
        public bool Found
        {
            get { return Offset >= 0L; }
        }
    }

    /// <summary>Provides byte operation progress event args functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
    public sealed class ByteOperationProgressEventArgs :
        EventArgs
    {
        /// <summary>Initializes a new instance of <c>ByteOperationProgressEventArgs</c>.</summary>
        /// <param name="operation">The operation value.</param>
        /// <param name="processedBytes">The processed bytes value.</param>
        /// <param name="totalBytes">The total bytes value.</param>
        public ByteOperationProgressEventArgs(
            string operation,
            long processedBytes,
            long totalBytes)
        {
            Operation = operation ?? String.Empty;
            ProcessedBytes = processedBytes;
            TotalBytes = totalBytes;
        }

        /// <summary>Gets the operation.</summary>
        public string Operation { get; private set; }

        /// <summary>Gets the processed bytes.</summary>
        public long ProcessedBytes { get; private set; }

        /// <summary>Gets the total bytes.</summary>
        public long TotalBytes { get; private set; }

        /// <summary>Gets the percentage.</summary>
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