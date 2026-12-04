// Odyssey SDK: clsByteViewer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Odyssey.Classes.Systems.ByteSystem.Storage;
using Odyssey.Classes.Systems.ByteSystem.Search;

namespace Odyssey.Classes.Systems.ByteSystem
{
    /// <summary>
    /// Provides a UI-independent binary inspection,
    /// navigation, searching and export system.
    /// </summary>
    public sealed class clsByteViewer : IDisposable
    {
        #region Constants

        /// <summary>Stores the default bytes per row.</summary>
        public const int DefaultBytesPerRow = 16;

        /// <summary>Stores the maximum bytes per row.</summary>
        public const int MaximumBytesPerRow = 256;

        /// <summary>Stores the default export buffer size.</summary>
        public const int DefaultExportBufferSize =
            64 * 1024;

        /// <summary>Stores the maximum materialized bytes.</summary>
        public const int MaximumMaterializedBytes =
            16 * 1024 * 1024;

        /// <summary>Stores the maximum materialized hex dump bytes.</summary>
        public const int MaximumMaterializedHexDumpBytes =
            1024 * 1024;

        #endregion

        #region Private Fields

        /// <summary>Stores the state lock.</summary>
        private readonly object _stateLock =
            new object();

        /// <summary>Stores the source.</summary>
        private SourceHandle _source;

        /// <summary>Stores the disposed.</summary>
        private bool _disposed;

        /// <summary>Stores the source generation.</summary>
        private long _sourceGeneration;
        /// <summary>Stores the search generation.</summary>
        private long _searchGeneration;

        /// <summary>Stores the current offset.</summary>
        private long _currentOffset = -1L;
        /// <summary>Stores the last find offset.</summary>
        private long _lastFindOffset = -1L;

        /// <summary>Stores the last pattern.</summary>
        private byte[] _lastPattern;

        /// <summary>Stores the selection.</summary>
        private ByteRange _selection =
            ByteRange.Empty;

        /// <summary>Stores the visible range.</summary>
        private ByteRange _visibleRange =
            ByteRange.Empty;

        /// <summary>Stores the display mode.</summary>
        private ByteDisplayMode _displayMode =
            ByteDisplayMode.Hexdump;

        /// <summary>Stores the find mode.</summary>
        private ByteFindMode _findMode =
            ByteFindMode.Hex;

        /// <summary>Stores the byte order.</summary>
        private ByteOrder _byteOrder =
            ByteOrder.LittleEndian;

        /// <summary>Stores the bytes per row.</summary>
        private int _bytesPerRow =
            DefaultBytesPerRow;

        /// <summary>Stores the ansi code page.</summary>
        private int _ansiCodePage =
            Encoding.Default.CodePage;

        /// <summary>Stores the include hex dump header.</summary>
        private bool _includeHexDumpHeader = true;

        /// <summary>Stores the event context.</summary>
        private SynchronizationContext _eventContext;

        #endregion

        #region Source Lifetime Management

        /// <summary>Provides source handle functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
        private sealed class SourceHandle
        {
            /// <summary>Stores the sync.</summary>
            private readonly object _sync =
                new object();

            /// <summary>Stores the owns source.</summary>
            private readonly bool _ownsSource;

            /// <summary>Stores the references.</summary>
            private int _references = 1;

            /// <summary>Initializes a new instance of <c>SourceHandle</c>.</summary>
            /// <param name="source">The source value.</param>
            /// <param name="ownsSource">The owns source value.</param>
            public SourceHandle(
                IByteDataSource source,
                bool ownsSource)
            {
                Source = source;
                _ownsSource = ownsSource;
            }

            /// <summary>Gets the source.</summary>
            public IByteDataSource Source
            {
                get;
                private set;
            }

            /// <summary>Performs the acquire operation.</summary>
            /// <exception cref="ObjectDisposedException">An explicit check fails: SourceHandle.</exception>
            public void Acquire()
            {
                lock (_sync)
                {
                    if (_references <= 0)
                    {
                        throw new ObjectDisposedException(
                            "SourceHandle");
                    }

                    checked
                    {
                        _references++;
                    }
                }
            }

            /// <summary>Releases the current object.</summary>
            /// <exception cref="InvalidOperationException">An explicit check fails: Invalid source reference count..</exception>
            public void Release()
            {
                bool dispose;

                lock (_sync)
                {
                    if (_references <= 0)
                    {
                        throw new InvalidOperationException(
                            "Invalid source reference count.");
                    }

                    _references--;

                    dispose =
                        _references == 0 &&
                        _ownsSource;
                }

                if (dispose)
                {
                    Source.Dispose();
                }
            }
        }

        /// <summary>Provides source lease functionality in the Odyssey.Classes.Systems.ByteSystem namespace.</summary>
        private sealed class SourceLease : IDisposable
        {
            /// <summary>Stores the handle.</summary>
            private SourceHandle _handle;

            /// <summary>Initializes a new instance of <c>SourceLease</c>.</summary>
            /// <param name="handle">The handle value.</param>
            /// <param name="generation">The generation value.</param>
            public SourceLease(
                SourceHandle handle,
                long generation)
            {
                handle.Acquire();

                _handle = handle;
                Generation = generation;
            }

            /// <summary>Gets the generation.</summary>
            public long Generation
            {
                get;
                private set;
            }

            /// <summary>Gets the source.</summary>
            public IByteDataSource Source
            {
                get
                {
                    if (_handle == null)
                    {
                        throw new ObjectDisposedException(
                            "SourceLease");
                    }

                    return _handle.Source;
                }
            }

            /// <summary>Releases this object's resources and updates its disposed state.</summary>
            public void Dispose()
            {
                SourceHandle handle =
                    Interlocked.Exchange(
                        ref _handle,
                        null);

                if (handle != null)
                {
                    handle.Release();
                }
            }
        }

        /// <summary>Performs the acquire source operation.</summary>
        /// <returns>The resulting <c>SourceLease</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No binary resource is loaded..</exception>
        private SourceLease AcquireSource()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null)
                {
                    throw new InvalidOperationException(
                        "No binary resource is loaded.");
                }

                return new SourceLease(
                    _source,
                    _sourceGeneration);
            }
        }

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the source changed.</summary>
        public event EventHandler<ByteSourceChangedEventArgs>
            SourceChanged;

        /// <summary>Notifies subscribers about the current byte changed.</summary>
        public event EventHandler<ByteOffsetChangedEventArgs>
            CurrentByteChanged;

        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler<ByteRangeChangedEventArgs>
            SelectionChanged;

        /// <summary>Notifies subscribers about the visible range changed.</summary>
        public event EventHandler<ByteRangeChangedEventArgs>
            VisibleRangeChanged;

        /// <summary>Notifies subscribers about the search completed.</summary>
        public event EventHandler<ByteSearchCompletedEventArgs>
            SearchCompleted;

        /// <summary>Notifies subscribers about the operation progress.</summary>
        public event EventHandler<ByteOperationProgressEventArgs>
            OperationProgress;

        /// <summary>Notifies subscribers about the display mode changed.</summary>
        public event EventHandler DisplayModeChanged;

        /// <summary>Notifies subscribers about the find mode changed.</summary>
        public event EventHandler FindModeChanged;

        /// <summary>Notifies subscribers about the byte order changed.</summary>
        public event EventHandler ByteOrderChanged;

        /// <summary>Notifies subscribers about the bytes per row changed.</summary>
        public event EventHandler BytesPerRowChanged;

        /// <summary>Notifies subscribers about the ansi code page changed.</summary>
        public event EventHandler AnsiCodePageChanged;

        /// <summary>Notifies subscribers about the hex dump options changed.</summary>
        public event EventHandler HexDumpOptionsChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        public clsByteViewer()
        {
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        public clsByteViewer(byte[] bytes)
        {
            Load(bytes);
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public clsByteViewer(string path)
        {
            Load(
                path,
                ByteStorageMode.Automatic);
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="storageMode">The storage mode value.</param>
        public clsByteViewer(
            string path,
            ByteStorageMode storageMode)
        {
            Load(path, storageMode);
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public clsByteViewer(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public clsByteViewer(
            Stream stream,
            bool ownsStream)
        {
            Load(stream, ownsStream);
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="source">The source value.</param>
        public clsByteViewer(IByteDataSource source)
            : this(source, false)
        {
        }

        /// <summary>Initializes a new instance of <c>clsByteViewer</c>.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="ownsSource">The owns source value.</param>
        public clsByteViewer(
            IByteDataSource source,
            bool ownsSource)
        {
            SetDataSource(source, ownsSource);
        }

        #endregion

        #region Source Properties

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get
            {
                lock (_stateLock)
                {
                    return _disposed;
                }
            }
        }

        /// <summary>Gets whether this object has source.</summary>
        public bool HasSource
        {
            get
            {
                lock (_stateLock)
                {
                    return !_disposed &&
                        _source != null;
                }
            }
        }

        /// <summary>Gets whether this object has data.</summary>
        public bool HasData
        {
            get
            {
                return Length > 0L;
            }
        }

        /// <summary>Gets the length.</summary>
        public long Length
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _source == null
                        ? 0L
                        : _source.Source.Length;
                }
            }
        }

        /// <summary>Gets the source path.</summary>
        public string SourcePath
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _source == null
                        ? String.Empty
                        : _source.Source.SourcePath;
                }
            }
        }

        /// <summary>Gets the storage mode.</summary>
        public ByteStorageMode StorageMode
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _source == null
                        ? ByteStorageMode.Automatic
                        : _source.Source.StorageMode;
                }
            }
        }

        /// <summary>Gets the can materialize resource.</summary>
        public bool CanMaterializeResource
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _source != null &&
                        _source.Source.Length <=
                            MaximumMaterializedBytes;
                }
            }
        }

        /// <summary>Gets the resource type.</summary>
        public string ResourceType
        {
            get
            {
                SourceLease lease;

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_source == null)
                    {
                        return "Unknown";
                    }

                    lease = AcquireSource();
                }

                using (lease)
                {
                    return DetectResourceTypeCore(
                        lease.Source);
                }
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>Gets the current offset.</summary>
        public long CurrentOffset
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _currentOffset;
                }
            }
        }

        /// <summary>Gets the current offset hex.</summary>
        public string CurrentOffsetHex
        {
            get
            {
                return FormatOffset(CurrentOffset);
            }
        }

        /// <summary>Gets the current byte.</summary>
        public byte? CurrentByte
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_source == null ||
                        _currentOffset < 0L ||
                        _currentOffset >=
                            _source.Source.Length)
                    {
                        return null;
                    }

                    return _source.Source.ReadByte(
                        _currentOffset);
                }
            }
        }

        /// <summary>Gets whether this object has current byte.</summary>
        public bool HasCurrentByte
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _source != null &&
                        _currentOffset >= 0L &&
                        _currentOffset <
                            _source.Source.Length;
                }
            }
        }

        #endregion

        #region Selection Properties

        /// <summary>Gets the selection.</summary>
        public ByteRange Selection
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _selection;
                }
            }
        }

        /// <summary>Gets the selection start.</summary>
        public long SelectionStart
        {
            get
            {
                ByteRange range = Selection;

                return range.IsEmpty
                    ? -1L
                    : range.StartOffset;
            }
        }

        /// <summary>Gets the selection length.</summary>
        public long SelectionLength
        {
            get
            {
                return Selection.Length;
            }
        }

        /// <summary>Gets the selection end.</summary>
        public long SelectionEnd
        {
            get
            {
                ByteRange range = Selection;

                return range.IsEmpty
                    ? -1L
                    : range.EndOffsetExclusive - 1L;
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return !Selection.IsEmpty;
            }
        }

        #endregion

        #region Visible Range Properties

        /// <summary>Gets the visible range.</summary>
        public ByteRange VisibleRange
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _visibleRange;
                }
            }
        }

        /// <summary>Gets the first visible offset.</summary>
        public long FirstVisibleOffset
        {
            get
            {
                ByteRange range = VisibleRange;

                return range.IsEmpty
                    ? -1L
                    : range.StartOffset;
            }
        }

        /// <summary>Gets the last visible offset.</summary>
        public long LastVisibleOffset
        {
            get
            {
                ByteRange range = VisibleRange;

                return range.IsEmpty
                    ? -1L
                    : range.EndOffsetExclusive - 1L;
            }
        }

        /// <summary>Gets the visible byte count.</summary>
        public long VisibleByteCount
        {
            get
            {
                return VisibleRange.Length;
            }
        }

        /// <summary>Gets whether this object has visible range.</summary>
        public bool HasVisibleRange
        {
            get
            {
                return !VisibleRange.IsEmpty;
            }
        }

        #endregion

        #region Search Properties

        /// <summary>Gets the last find offset.</summary>
        public long LastFindOffset
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _lastFindOffset;
                }
            }
        }

        /// <summary>Gets the last search pattern.</summary>
        public byte[] LastSearchPattern
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _lastPattern == null
                        ? new byte[0]
                        : (byte[])_lastPattern.Clone();
                }
            }
        }

        /// <summary>Gets whether this object has search pattern.</summary>
        public bool HasSearchPattern
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _lastPattern != null &&
                        _lastPattern.Length > 0;
                }
            }
        }

        /// <summary>Gets or sets the find mode.</summary>
        public ByteFindMode FindMode
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _findMode;
                }
            }
            set
            {
                if (!Enum.IsDefined(
                    typeof(ByteFindMode),
                    value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_findMode == value)
                    {
                        return;
                    }

                    _findMode = value;

                    ResetSearchCore();
                }

                RaiseEvent(
                    FindModeChanged,
                    EventArgs.Empty);
            }
        }

        #endregion

        #region Configuration Properties

        /// <summary>Gets or sets the display mode.</summary>
        public ByteDisplayMode DisplayMode
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _displayMode;
                }
            }
            set
            {
                if (!Enum.IsDefined(
                    typeof(ByteDisplayMode),
                    value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_displayMode == value)
                    {
                        return;
                    }

                    _displayMode = value;
                }

                RaiseEvent(
                    DisplayModeChanged,
                    EventArgs.Empty);
            }
        }

        /// <summary>Gets or sets the byte order.</summary>
        public ByteOrder ByteOrder
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _byteOrder;
                }
            }
            set
            {
                ValidateByteOrder(value);

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_byteOrder == value)
                    {
                        return;
                    }

                    _byteOrder = value;
                }

                RaiseEvent(
                    ByteOrderChanged,
                    EventArgs.Empty);
            }
        }

        /// <summary>Gets or sets the bytes per row.</summary>
        public int BytesPerRow
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _bytesPerRow;
                }
            }
            set
            {
                ValidateBytesPerRow(value);

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_bytesPerRow == value)
                    {
                        return;
                    }

                    _bytesPerRow = value;
                }

                RaiseEvent(
                    BytesPerRowChanged,
                    EventArgs.Empty);
            }
        }

        /// <summary>Gets or sets the ansi code page.</summary>
        public int AnsiCodePage
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _ansiCodePage;
                }
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                Encoding.GetEncoding(value);

                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_ansiCodePage == value)
                    {
                        return;
                    }

                    _ansiCodePage = value;

                    ResetSearchCore();
                }

                RaiseEvent(
                    AnsiCodePageChanged,
                    EventArgs.Empty);
            }
        }

        /// <summary>Gets the ansi encoding.</summary>
        public Encoding AnsiEncoding
        {
            get
            {
                return Encoding.GetEncoding(
                    AnsiCodePage);
            }
        }

        /// <summary>Gets or sets the include hex dump header.</summary>
        public bool IncludeHexDumpHeader
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _includeHexDumpHeader;
                }
            }
            set
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    if (_includeHexDumpHeader == value)
                    {
                        return;
                    }

                    _includeHexDumpHeader = value;
                }

                RaiseEvent(
                    HexDumpOptionsChanged,
                    EventArgs.Empty);
            }
        }

        /// <summary>Gets or sets the event synchronization context.</summary>
        public SynchronizationContext
            EventSynchronizationContext
        {
            get
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    return _eventContext;
                }
            }
            set
            {
                lock (_stateLock)
                {
                    ThrowIfDisposed();

                    _eventContext = value;
                }
            }
        }

        #endregion

        #region Resource Loading

        /// <summary>Loads the current object.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        public void Load(byte[] bytes)
        {
            IByteDataSource source =
                ByteDataSourceFactory.FromBytes(bytes);

            AdoptSource(source);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void Load(string path)
        {
            Load(
                path,
                ByteStorageMode.Automatic);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="storageMode">The storage mode value.</param>
        public void Load(
            string path,
            ByteStorageMode storageMode)
        {
            IByteDataSource source =
                ByteDataSourceFactory.Open(
                    path,
                    storageMode);

            AdoptSource(source);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void Load(Stream stream)
        {
            Load(stream, false);
        }

        /// <summary>Loads the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public void Load(
            Stream stream,
            bool ownsStream)
        {
            IByteDataSource source =
                ByteDataSourceFactory.FromStream(
                    stream,
                    ownsStream);

            AdoptSource(source);
        }

        /// <summary>Loads file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void LoadFile(string path)
        {
            Load(path);
        }

        /// <summary>Loads file.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="storageMode">The storage mode value.</param>
        public void LoadFile(
            string path,
            ByteStorageMode storageMode)
        {
            Load(path, storageMode);
        }

        /// <summary>Sets bytes.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        public void SetBytes(byte[] bytes)
        {
            Load(bytes);
        }

        /// <summary>Loads stream.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        public void LoadStream(Stream stream)
        {
            Load(stream, false);
        }

        /// <summary>Loads stream.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        public void LoadStream(
            Stream stream,
            bool ownsStream)
        {
            Load(stream, ownsStream);
        }

        /// <summary>Loads stream region.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="ownsStream">The owns stream value.</param>
        /// <param name="sourcePath">The source path value.</param>
        public void LoadStreamRegion(
            Stream stream,
            long offset,
            long length,
            bool ownsStream,
            string sourcePath)
        {
            IByteDataSource source =
                ByteDataSourceFactory.FromStreamRegion(
                    stream,
                    offset,
                    length,
                    ownsStream,
                    sourcePath);

            AdoptSource(source);
        }

        /// <summary>Performs the adopt source operation.</summary>
        /// <param name="source">The source value.</param>
        private void AdoptSource(IByteDataSource source)
        {
            bool adopted = false;

            try
            {
                ReplaceSource(
                    source,
                    true,
                    out adopted);
            }
            finally
            {
                if (!adopted)
                {
                    source.Dispose();
                }
            }
        }

        /// <summary>Sets data source.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="ownsSource">The owns source value.</param>
        public void SetDataSource(
            IByteDataSource source,
            bool ownsSource)
        {
            bool adopted;

            ReplaceSource(
                source,
                ownsSource,
                out adopted);
        }

        /// <summary>Replaces source.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="ownsSource">The owns source value.</param>
        /// <param name="adopted">Receives adopted when the operation returns; inspect the result before using this value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        /// <exception cref="ObjectDisposedException">An explicit check fails: source.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The source is already attached..</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The source length is invalid..</exception>
        private void ReplaceSource(
            IByteDataSource source,
            bool ownsSource,
            out bool adopted)
        {
            adopted = false;

            if (source == null)
            {
                throw new ArgumentNullException(
                    "source");
            }

            if (source.IsDisposed)
            {
                throw new ObjectDisposedException(
                    "source");
            }

            SourceHandle previous;

            ByteSourceChangedEventArgs sourceArgs;

            ByteOffsetChangedEventArgs offsetArgs;

            ByteRangeChangedEventArgs visibleArgs;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source != null &&
                    Object.ReferenceEquals(
                        _source.Source,
                        source))
                {
                    throw new InvalidOperationException(
                        "The source is already attached.");
                }

                long length = source.Length;

                if (length < 0L)
                {
                    throw new InvalidDataException(
                        "The source length is invalid.");
                }

                byte? firstByte = length > 0L
                    ? (byte?)source.ReadByte(0L)
                    : null;

                long currentOffset =
                    length > 0L ? 0L : -1L;

                ByteRange visibleRange =
                    new ByteRange(
                        0L,
                        Math.Min(
                            256L,
                            length));

                sourceArgs =
                    new ByteSourceChangedEventArgs(
                        source.SourcePath,
                        length,
                        source.StorageMode);

                offsetArgs =
                    new ByteOffsetChangedEventArgs(
                        currentOffset,
                        firstByte);

                visibleArgs =
                    new ByteRangeChangedEventArgs(
                        visibleRange);

                previous = _source;

                _source = new SourceHandle(
                    source,
                    ownsSource);

                adopted = true;

                unchecked
                {
                    _sourceGeneration++;
                }

                _currentOffset = currentOffset;

                _selection = ByteRange.Empty;

                _visibleRange = visibleRange;

                ResetSearchCore();
            }

            if (previous != null)
            {
                previous.Release();
            }

            RaiseEvent(
                SourceChanged,
                sourceArgs);

            RaiseEvent(
                CurrentByteChanged,
                offsetArgs);

            RaiseEvent(
                SelectionChanged,
                new ByteRangeChangedEventArgs(
                    ByteRange.Empty));

            RaiseEvent(
                VisibleRangeChanged,
                visibleArgs);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            SourceHandle previous;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                previous = _source;

                _source = null;

                unchecked
                {
                    _sourceGeneration++;
                }

                _currentOffset = -1L;

                _selection = ByteRange.Empty;

                _visibleRange = ByteRange.Empty;

                ResetSearchCore();
            }

            if (previous != null)
            {
                previous.Release();
            }

            RaiseEvent(
                SourceChanged,
                new ByteSourceChangedEventArgs(
                    String.Empty,
                    0L,
                    ByteStorageMode.Automatic));

            RaiseEvent(
                CurrentByteChanged,
                new ByteOffsetChangedEventArgs(
                    -1L,
                    null));

            RaiseEvent(
                SelectionChanged,
                new ByteRangeChangedEventArgs(
                    ByteRange.Empty));

            RaiseEvent(
                VisibleRangeChanged,
                new ByteRangeChangedEventArgs(
                    ByteRange.Empty));
        }

        #endregion

        #region Offset Formatting

        /// <summary>Attempts to parse offset.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="offset">Receives offset when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryParseOffset(
            string text,
            out long offset)
        {
            offset = 0L;

            if (String.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string cleaned = text.Trim();

            NumberStyles style =
                NumberStyles.Integer;

            if (cleaned.StartsWith(
                "0x",
                StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(2);

                style = NumberStyles.HexNumber;
            }
            else if (cleaned.EndsWith(
                "h",
                StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(
                    0,
                    cleaned.Length - 1);

                style = NumberStyles.HexNumber;
            }

            long value;

            if (!Int64.TryParse(
                cleaned,
                style,
                CultureInfo.InvariantCulture,
                out value))
            {
                return false;
            }

            if (value < 0L)
            {
                return false;
            }

            offset = value;

            return true;
        }

        /// <summary>Parses offset.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>offset</c>.</returns>
        /// <exception cref="FormatException">An explicit check fails: The byte offset is invalid..</exception>
        public static long ParseOffset(string text)
        {
            long offset;

            if (!TryParseOffset(
                text,
                out offset))
            {
                throw new FormatException(
                    "The byte offset is invalid.");
            }

            return offset;
        }

        /// <summary>Formats offset.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string FormatOffset(long offset)
        {
            if (offset < 0L)
            {
                return "N/A";
            }

            return "0x" + offset.ToString(
                "X16",
                CultureInfo.InvariantCulture);
        }

        #endregion

        #region Navigation

        /// <summary>Evaluates the IsValidOffset predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>_source != null &amp;&amp; offset &gt;= 0L &amp;&amp; offset &lt; _source.Source.Length</c>.</returns>
        public bool IsValidOffset(long offset)
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                return _source != null &&
                    offset >= 0L &&
                    offset < _source.Source.Length;
            }
        }

        /// <summary>Performs the jump to offset operation.</summary>
        /// <param name="offset">The offset value.</param>
        public void JumpToOffset(long offset)
        {
            JumpToOffset(offset, true);
        }

        /// <summary>Performs the jump to offset operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="selectByte">The select byte value.</param>
        public void JumpToOffset(
            long offset,
            bool selectByte)
        {
            ByteOffsetChangedEventArgs offsetArgs;

            ByteRangeChangedEventArgs selectionArgs =
                null;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                ValidateOffsetCore(offset);

                byte value =
                    _source.Source.ReadByte(offset);

                _currentOffset = offset;

                offsetArgs =
                    new ByteOffsetChangedEventArgs(
                        offset,
                        value);

                if (selectByte)
                {
                    _selection =
                        new ByteRange(offset, 1L);

                    selectionArgs =
                        new ByteRangeChangedEventArgs(
                            _selection);
                }

                ResetSearchCore();
            }

            RaiseEvent(
                CurrentByteChanged,
                offsetArgs);

            if (selectionArgs != null)
            {
                RaiseEvent(
                    SelectionChanged,
                    selectionArgs);
            }
        }

        /// <summary>Attempts to jump to offset.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryJumpToOffset(string text)
        {
            long offset;

            if (!TryParseOffset(
                text,
                out offset))
            {
                return false;
            }

            return TryJumpToOffset(offset);
        }

        /// <summary>Attempts to jump to offset.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>TryNavigate( offset, false, false)</c>.</returns>
        public bool TryJumpToOffset(long offset)
        {
            return TryNavigate(
                offset,
                false,
                false);
        }

        /// <summary>Moves offset.</summary>
        /// <param name="displacement">The displacement value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: No current byte is available..</exception>
        public void MoveOffset(long displacement)
        {
            ByteOffsetChangedEventArgs offsetArgs;

            ByteRangeChangedEventArgs selectionArgs;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_currentOffset < 0L)
                {
                    throw new InvalidOperationException(
                        "No current byte is available.");
                }

                long offset = checked(
                    _currentOffset + displacement);

                ValidateOffsetCore(offset);

                byte value =
                    _source.Source.ReadByte(offset);

                _currentOffset = offset;

                _selection =
                    new ByteRange(offset, 1L);

                ResetSearchCore();

                offsetArgs =
                    new ByteOffsetChangedEventArgs(
                        offset,
                        value);

                selectionArgs =
                    new ByteRangeChangedEventArgs(
                        _selection);
            }

            RaiseEvent(
                CurrentByteChanged,
                offsetArgs);

            RaiseEvent(
                SelectionChanged,
                selectionArgs);
        }

        /// <summary>Attempts to move offset.</summary>
        /// <param name="displacement">The displacement value.</param>
        /// <returns>The value of <c>TryNavigate( displacement, true, false)</c>.</returns>
        public bool TryMoveOffset(long displacement)
        {
            return TryNavigate(
                displacement,
                true,
                false);
        }

        /// <summary>Moves next byte.</summary>
        /// <returns>The value of <c>TryNavigate( 1L, true, false)</c>.</returns>
        public bool MoveNextByte()
        {
            return TryNavigate(
                1L,
                true,
                false);
        }

        /// <summary>Moves previous byte.</summary>
        /// <returns>The value of <c>TryNavigate( -1L, true, false)</c>.</returns>
        public bool MovePreviousByte()
        {
            return TryNavigate(
                -1L,
                true,
                false);
        }

        /// <summary>Moves to start.</summary>
        public void MoveToStart()
        {
            TryNavigate(
                0L,
                false,
                false);
        }

        /// <summary>Moves to end.</summary>
        public void MoveToEnd()
        {
            TryNavigate(
                0L,
                false,
                true);
        }

        /// <summary>Moves next row.</summary>
        /// <returns>The value of <c>TryNavigate( BytesPerRow, true, false)</c>.</returns>
        public bool MoveNextRow()
        {
            return TryNavigate(
                BytesPerRow,
                true,
                false);
        }

        /// <summary>Moves previous row.</summary>
        /// <returns>The value of <c>TryNavigate( -BytesPerRow, true, false)</c>.</returns>
        public bool MovePreviousRow()
        {
            return TryNavigate(
                -BytesPerRow,
                true,
                false);
        }

        /// <summary>Attempts to navigate.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="relative">The relative value.</param>
        /// <param name="moveToEnd">The move to end value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool TryNavigate(
            long value,
            bool relative,
            bool moveToEnd)
        {
            ByteOffsetChangedEventArgs offsetArgs;

            ByteRangeChangedEventArgs selectionArgs;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null ||
                    _source.Source.Length == 0L)
                {
                    return false;
                }

                long length =
                    _source.Source.Length;

                long offset;

                if (moveToEnd)
                {
                    offset = length - 1L;
                }
                else if (relative)
                {
                    if (_currentOffset < 0L)
                    {
                        return false;
                    }

                    try
                    {
                        offset = checked(
                            _currentOffset + value);
                    }
                    catch (OverflowException)
                    {
                        return false;
                    }
                }
                else
                {
                    offset = value;
                }

                if (offset < 0L ||
                    offset >= length)
                {
                    return false;
                }

                byte currentValue =
                    _source.Source.ReadByte(offset);

                _currentOffset = offset;

                _selection =
                    new ByteRange(offset, 1L);

                ResetSearchCore();

                offsetArgs =
                    new ByteOffsetChangedEventArgs(
                        offset,
                        currentValue);

                selectionArgs =
                    new ByteRangeChangedEventArgs(
                        _selection);
            }

            RaiseEvent(
                CurrentByteChanged,
                offsetArgs);

            RaiseEvent(
                SelectionChanged,
                selectionArgs);

            return true;
        }

        #endregion

        #region Selection Management

        /// <summary>Selects range.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        public void SelectRange(
            long startOffset,
            long length)
        {
            SelectRange(
                new ByteRange(
                    startOffset,
                    length));
        }

        /// <summary>Selects range.</summary>
        /// <param name="range">The range value.</param>
        public void SelectRange(ByteRange range)
        {
            ByteRange selection;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                ValidateRangeCore(range);

                selection = range.IsEmpty
                    ? ByteRange.Empty
                    : range;

                _selection = selection;
            }

            RaiseEvent(
                SelectionChanged,
                new ByteRangeChangedEventArgs(
                    selection));
        }

        /// <summary>Selects offsets.</summary>
        /// <param name="firstOffset">The first offset value.</param>
        /// <param name="lastOffset">The last offset value.</param>
        public void SelectOffsets(
            long firstOffset,
            long lastOffset)
        {
            ValidateInclusiveOffsets(
                firstOffset,
                lastOffset);

            SelectRange(
                firstOffset,
                checked(
                    lastOffset -
                    firstOffset + 1L));
        }

        /// <summary>Selects all.</summary>
        public void SelectAll()
        {
            ByteRange range;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                long length = _source == null
                    ? 0L
                    : _source.Source.Length;

                range = new ByteRange(
                    0L,
                    length);

                _selection = range;
            }

            RaiseEvent(
                SelectionChanged,
                new ByteRangeChangedEventArgs(
                    range));
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                _selection = ByteRange.Empty;
            }

            RaiseEvent(
                SelectionChanged,
                new ByteRangeChangedEventArgs(
                    ByteRange.Empty));
        }

        /// <summary>Evaluates the IsSelected predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsSelected(long offset)
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                return !_selection.IsEmpty &&
                    offset >=
                        _selection.StartOffset &&
                    offset <
                        _selection.EndOffsetExclusive;
            }
        }

        #endregion

        #region Visible Range Management

        /// <summary>Sets visible range.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        public void SetVisibleRange(
            long startOffset,
            long length)
        {
            SetVisibleRange(
                new ByteRange(
                    startOffset,
                    length));
        }

        /// <summary>Sets visible range.</summary>
        /// <param name="range">The range value.</param>
        public void SetVisibleRange(ByteRange range)
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                ValidateRangeCore(range);

                _visibleRange = range;
            }

            RaiseEvent(
                VisibleRangeChanged,
                new ByteRangeChangedEventArgs(
                    range));
        }

        /// <summary>Sets visible offsets.</summary>
        /// <param name="firstOffset">The first offset value.</param>
        /// <param name="lastOffset">The last offset value.</param>
        public void SetVisibleOffsets(
            long firstOffset,
            long lastOffset)
        {
            ValidateInclusiveOffsets(
                firstOffset,
                lastOffset);

            SetVisibleRange(
                firstOffset,
                checked(
                    lastOffset -
                    firstOffset + 1L));
        }

        /// <summary>Sets visible window.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="maximumLength">The maximum length value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: startOffset; maximumLength.</exception>
        public void SetVisibleWindow(
            long startOffset,
            long maximumLength)
        {
            if (startOffset < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "startOffset");
            }

            if (maximumLength < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "maximumLength");
            }

            ByteRange range;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                long sourceLength = _source == null
                    ? 0L
                    : _source.Source.Length;

                long offset = Math.Min(
                    startOffset,
                    sourceLength);

                long length = Math.Min(
                    maximumLength,
                    sourceLength - offset);

                range = new ByteRange(
                    offset,
                    length);

                _visibleRange = range;
            }

            RaiseEvent(
                VisibleRangeChanged,
                new ByteRangeChangedEventArgs(
                    range));
        }

        /// <summary>Sets entire resource visible.</summary>
        public void SetEntireResourceVisible()
        {
            ByteRange range;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                long length = _source == null
                    ? 0L
                    : _source.Source.Length;

                range = new ByteRange(
                    0L,
                    length);

                _visibleRange = range;
            }

            RaiseEvent(
                VisibleRangeChanged,
                new ByteRangeChangedEventArgs(
                    range));
        }

        /// <summary>Clears visible range.</summary>
        public void ClearVisibleRange()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                _visibleRange = ByteRange.Empty;
            }

            RaiseEvent(
                VisibleRangeChanged,
                new ByteRangeChangedEventArgs(
                    ByteRange.Empty));
        }

        /// <summary>Evaluates the IsVisible predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsVisible(long offset)
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                return !_visibleRange.IsEmpty &&
                    offset >=
                        _visibleRange.StartOffset &&
                    offset <
                        _visibleRange.EndOffsetExclusive;
            }
        }

        /// <summary>Gets visible range text.</summary>
        /// <returns>The value of <c>VisibleRange.ToString()</c>.</returns>
        public string GetVisibleRangeText()
        {
            return VisibleRange.ToString();
        }

        #endregion

        #region Binary Reading

        /// <summary>Reads byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>lease.Source.ReadByte(offset)</c>.</returns>
        public byte ReadByte(long offset)
        {
            using (SourceLease lease = AcquireSource())
            {
                return lease.Source.ReadByte(offset);
            }
        }

        /// <summary>Gets byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>ReadByte(offset)</c>.</returns>
        public byte GetByte(long offset)
        {
            return ReadByte(offset);
        }

        /// <summary>Attempts to get byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="value">Receives value when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetByte(
            long offset,
            out byte value)
        {
            value = 0;

            SourceLease lease;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null ||
                    offset < 0L ||
                    offset >= _source.Source.Length)
                {
                    return false;
                }

                lease = AcquireSource();
            }

            using (lease)
            {
                value =
                    lease.Source.ReadByte(offset);

                return true;
            }
        }

        /// <summary>Attempts to read byte.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="value">Receives value when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>TryGetByte( offset, out value)</c>.</returns>
        public bool TryReadByte(
            long offset,
            out byte value)
        {
            return TryGetByte(
                offset,
                out value);
        }

        /// <summary>Reads the current object.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        /// <exception cref="IOException">An explicit check fails: Invalid source read count..</exception>
        public int Read(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            ValidateBuffer(
                buffer,
                bufferOffset,
                count);

            using (SourceLease lease = AcquireSource())
            {
                if (offset < 0L ||
                    offset > lease.Source.Length)
                {
                    throw new ArgumentOutOfRangeException(
                        "offset");
                }

                int requested = (int)Math.Min(
                    (long)count,
                    lease.Source.Length - offset);

                if (requested == 0)
                {
                    return 0;
                }

                int read = lease.Source.Read(
                    offset,
                    buffer,
                    bufferOffset,
                    requested);

                if (read < 0 ||
                    read > requested)
                {
                    throw new IOException(
                        "Invalid source read count.");
                }

                return read;
            }
        }

        /// <summary>Reads bytes.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>ReadBytes( new ByteRange( offset, count))</c>.</returns>
        public byte[] ReadBytes(
            long offset,
            int count)
        {
            return ReadBytes(
                new ByteRange(
                    offset,
                    count));
        }

        /// <summary>Reads bytes.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>ReadBytes( new ByteRange( offset, count))</c>.</returns>
        public byte[] ReadBytes(
            long offset,
            long count)
        {
            return ReadBytes(
                new ByteRange(
                    offset,
                    count));
        }

        /// <summary>Reads bytes.</summary>
        /// <param name="range">The range value.</param>
        /// <returns>The value of <c>ReadRangeCore( lease.Source, range)</c>.</returns>
        public byte[] ReadBytes(ByteRange range)
        {
            using (SourceLease lease = AcquireSource())
            {
                return ReadRangeCore(
                    lease.Source,
                    range);
            }
        }

        /// <summary>Gets bytes.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>ReadBytes( offset, length)</c>.</returns>
        public byte[] GetBytes(
            long offset,
            long length)
        {
            return ReadBytes(
                offset,
                length);
        }

        /// <summary>Gets bytes.</summary>
        /// <param name="range">The range value.</param>
        /// <returns>The value of <c>ReadBytes(range)</c>.</returns>
        public byte[] GetBytes(ByteRange range)
        {
            return ReadBytes(range);
        }

        /// <summary>Gets data.</summary>
        /// <returns>The value of <c>GetRangeBytes(0)</c>.</returns>
        public byte[] GetData()
        {
            return GetRangeBytes(0);
        }

        /// <summary>Gets selected bytes.</summary>
        /// <returns>The value of <c>GetRangeBytes(1)</c>.</returns>
        public byte[] GetSelectedBytes()
        {
            return GetRangeBytes(1);
        }

        /// <summary>Gets visible bytes.</summary>
        /// <returns>The value of <c>GetRangeBytes(2)</c>.</returns>
        public byte[] GetVisibleBytes()
        {
            return GetRangeBytes(2);
        }

        /// <summary>Gets range bytes.</summary>
        /// <param name="rangeType">The range type value.</param>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private byte[] GetRangeBytes(int rangeType)
        {
            SourceLease lease;

            ByteRange range;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null)
                {
                    return new byte[0];
                }

                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);
            }

            using (lease)
            {
                return ReadRangeCore(
                    lease.Source,
                    range);
            }
        }

        /// <summary>Evaluates the CanReadValue predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteCount">The byte count value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool CanReadValue(
            long offset,
            int byteCount)
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null ||
                    offset < 0L ||
                    byteCount < 0)
                {
                    return false;
                }

                long length =
                    _source.Source.Length;

                return offset <= length &&
                    (long)byteCount <=
                        length - offset;
            }
        }

        /// <summary>Reads exactly.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        public void ReadExactly(
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            ValidateBuffer(
                buffer,
                bufferOffset,
                count);

            using (SourceLease lease = AcquireSource())
            {
                ValidateRange(
                    lease.Source,
                    new ByteRange(
                        offset,
                        count));

                ReadExactly(
                    lease.Source,
                    offset,
                    buffer,
                    bufferOffset,
                    count);
            }
        }

        /// <summary>Reads range core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static byte[] ReadRangeCore(
            IByteDataSource source,
            ByteRange range)
        {
            ValidateRange(
                source,
                range);

            if (range.Length >
                MaximumMaterializedBytes)
            {
                throw new InvalidOperationException(
                    "The requested range exceeds the " +
                    "materialisation limit. Use a " +
                    "buffered read or streaming export.");
            }

            byte[] result =
                new byte[(int)range.Length];

            if (result.Length > 0)
            {
                ReadExactly(
                    source,
                    range.StartOffset,
                    result,
                    0,
                    result.Length);
            }

            return result;
        }

        /// <summary>Reads exactly.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <exception cref="EndOfStreamException">An explicit validation or operation check in this member fails.</exception>
        private static void ReadExactly(
            IByteDataSource source,
            long offset,
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            int total = 0;

            while (total < count)
            {
                int read = source.Read(
                    offset + total,
                    buffer,
                    bufferOffset + total,
                    count - total);

                if (read <= 0 ||
                    read > count - total)
                {
                    throw new EndOfStreamException(
                        "The source did not return " +
                        "the requested binary data.");
                }

                total += read;
            }
        }

        #endregion

        #region Byte Inspection

        /// <summary>Performs the inspect operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>InspectCore( lease.Source, offset, order)</c>.</returns>
        public ByteInspectionResult Inspect(long offset)
        {
            SourceLease lease;

            ByteOrder order;

            lock (_stateLock)
            {
                lease = AcquireSource();

                order = _byteOrder;
            }

            using (lease)
            {
                return InspectCore(
                    lease.Source,
                    offset,
                    order);
            }
        }

        /// <summary>Performs the inspect operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>InspectCore( lease.Source, offset, byteOrder)</c>.</returns>
        public ByteInspectionResult Inspect(
            long offset,
            ByteOrder byteOrder)
        {
            using (SourceLease lease = AcquireSource())
            {
                return InspectCore(
                    lease.Source,
                    offset,
                    byteOrder);
            }
        }

        /// <summary>Performs the inspect byte operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>Inspect(offset)</c>.</returns>
        public ByteInspectionResult InspectByte(
            long offset)
        {
            return Inspect(offset);
        }

        /// <summary>Performs the inspect byte operation.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>Inspect( offset, byteOrder)</c>.</returns>
        public ByteInspectionResult InspectByte(
            long offset,
            ByteOrder byteOrder)
        {
            return Inspect(
                offset,
                byteOrder);
        }

        /// <summary>Performs the inspect current byte operation.</summary>
        /// <returns>The resulting <c>ByteInspectionResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ByteInspectionResult InspectCurrentByte()
        {
            SourceLease lease;

            long offset;

            ByteOrder order;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null ||
                    _currentOffset < 0L)
                {
                    return null;
                }

                lease = AcquireSource();

                offset = _currentOffset;

                order = _byteOrder;
            }

            using (lease)
            {
                return InspectCore(
                    lease.Source,
                    offset,
                    order);
            }
        }

        /// <summary>Performs the inspect core operation.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="order">The order value.</param>
        /// <returns>The resulting <c>ByteInspectionResult</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        private static ByteInspectionResult InspectCore(
            IByteDataSource source,
            long offset,
            ByteOrder order)
        {
            ValidateByteOrder(order);

            if (offset < 0L ||
                offset >= source.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }

            int count = (int)Math.Min(
                8L,
                source.Length - offset);

            byte[] bytes =
                new byte[count];

            ReadExactly(
                source,
                offset,
                bytes,
                0,
                count);

            return new ByteInspectionResult(
                offset,
                bytes,
                order);
        }

        #endregion

        #region Numerical Reading

        /// <summary>Reads numerical bytes.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>bytes</c>.</returns>
        private byte[] ReadNumericalBytes(
            long offset,
            int count,
            ByteOrder? byteOrder)
        {
            SourceLease lease;

            ByteOrder order;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                order = byteOrder.HasValue
                    ? byteOrder.Value
                    : _byteOrder;

                ValidateByteOrder(order);

                lease = AcquireSource();
            }

            using (lease)
            {
                byte[] bytes = ReadRangeCore(
                    lease.Source,
                    new ByteRange(
                        offset,
                        count));

                bool sourceIsLittleEndian =
                    order == ByteOrder.LittleEndian;

                if (sourceIsLittleEndian !=
                    BitConverter.IsLittleEndian)
                {
                    Array.Reverse(bytes);
                }

                return bytes;
            }
        }

        /// <summary>Reads u int8.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>ReadByte(offset)</c>.</returns>
        public byte ReadUInt8(long offset)
        {
            return ReadByte(offset);
        }

        /// <summary>Reads int8.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>unchecked( (sbyte)ReadByte(offset))</c>.</returns>
        public sbyte ReadInt8(long offset)
        {
            return unchecked(
                (sbyte)ReadByte(offset));
        }

        /// <summary>Reads u int16.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt16( ReadNumericalBytes( offset, 2, null), 0)</c>.</returns>
        public ushort ReadUInt16(long offset)
        {
            return BitConverter.ToUInt16(
                ReadNumericalBytes(
                    offset, 2, null),
                0);
        }

        /// <summary>Reads u int16.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt16( ReadNumericalBytes( offset, 2, byteOrder), 0)</c>.</returns>
        public ushort ReadUInt16(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt16(
                ReadNumericalBytes(
                    offset, 2, byteOrder),
                0);
        }

        /// <summary>Reads int16.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToInt16( ReadNumericalBytes( offset, 2, null), 0)</c>.</returns>
        public short ReadInt16(long offset)
        {
            return BitConverter.ToInt16(
                ReadNumericalBytes(
                    offset, 2, null),
                0);
        }

        /// <summary>Reads int16.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToInt16( ReadNumericalBytes( offset, 2, byteOrder), 0)</c>.</returns>
        public short ReadInt16(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt16(
                ReadNumericalBytes(
                    offset, 2, byteOrder),
                0);
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt32( ReadNumericalBytes( offset, 4, null), 0)</c>.</returns>
        public uint ReadUInt32(long offset)
        {
            return BitConverter.ToUInt32(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt32( ReadNumericalBytes( offset, 4, byteOrder), 0)</c>.</returns>
        public uint ReadUInt32(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt32(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        /// <summary>Reads int32.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToInt32( ReadNumericalBytes( offset, 4, null), 0)</c>.</returns>
        public int ReadInt32(long offset)
        {
            return BitConverter.ToInt32(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        /// <summary>Reads int32.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToInt32( ReadNumericalBytes( offset, 4, byteOrder), 0)</c>.</returns>
        public int ReadInt32(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt32(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        /// <summary>Reads u int64.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt64( ReadNumericalBytes( offset, 8, null), 0)</c>.</returns>
        public ulong ReadUInt64(long offset)
        {
            return BitConverter.ToUInt64(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

        /// <summary>Reads u int64.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToUInt64( ReadNumericalBytes( offset, 8, byteOrder), 0)</c>.</returns>
        public ulong ReadUInt64(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt64(
                ReadNumericalBytes(
                    offset, 8, byteOrder),
                0);
        }

        /// <summary>Reads int64.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToInt64( ReadNumericalBytes( offset, 8, null), 0)</c>.</returns>
        public long ReadInt64(long offset)
        {
            return BitConverter.ToInt64(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

        /// <summary>Reads int64.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToInt64( ReadNumericalBytes( offset, 8, byteOrder), 0)</c>.</returns>
        public long ReadInt64(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt64(
                ReadNumericalBytes(
                    offset, 8, byteOrder),
                0);
        }

        /// <summary>Reads single.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToSingle( ReadNumericalBytes( offset, 4, null), 0)</c>.</returns>
        public float ReadSingle(long offset)
        {
            return BitConverter.ToSingle(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        /// <summary>Reads single.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToSingle( ReadNumericalBytes( offset, 4, byteOrder), 0)</c>.</returns>
        public float ReadSingle(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToSingle(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        /// <summary>Reads double.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>BitConverter.ToDouble( ReadNumericalBytes( offset, 8, null), 0)</c>.</returns>
        public double ReadDouble(long offset)
        {
            return BitConverter.ToDouble(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

        /// <summary>Reads double.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="byteOrder">The byte order value.</param>
        /// <returns>The value of <c>BitConverter.ToDouble( ReadNumericalBytes( offset, 8, byteOrder), 0)</c>.</returns>
        public double ReadDouble(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToDouble(
                ReadNumericalBytes(
                    offset, 8, byteOrder),
                0);
        }

        #endregion

        #region Byte Classification

        /// <summary>Evaluates the IsPrintableAscii predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt;= 32 &amp;&amp; value &lt;= 126</c>.</returns>
        public static bool IsPrintableAscii(byte value)
        {
            return value >= 32 &&
                value <= 126;
        }

        /// <summary>Evaluates the IsControlByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &lt; 32 || value == 127</c>.</returns>
        public static bool IsControlByte(byte value)
        {
            return value < 32 ||
                value == 127;
        }

        /// <summary>Evaluates the IsHighAscii predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt;= 128</c>.</returns>
        public static bool IsHighAscii(byte value)
        {
            return value >= 128;
        }

        /// <summary>Evaluates the IsNullByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value == 0</c>.</returns>
        public static bool IsNullByte(byte value)
        {
            return value == 0;
        }

        /// <summary>Evaluates the IsNonPrintableByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>!IsPrintableAscii(value)</c>.</returns>
        public static bool IsNonPrintableByte(byte value)
        {
            return !IsPrintableAscii(value);
        }

        /// <summary>Evaluates the IsWhitespaceByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value == 32 || (value &gt;= 9 &amp;&amp; value &lt;= 13)</c>.</returns>
        public static bool IsWhitespaceByte(byte value)
        {
            return value == 32 ||
                (value >= 9 && value <= 13);
        }

        /// <summary>Evaluates the IsNumericByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt;= 48 &amp;&amp; value &lt;= 57</c>.</returns>
        public static bool IsNumericByte(byte value)
        {
            return value >= 48 &&
                value <= 57;
        }

        /// <summary>Evaluates the IsAlphabeticByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>(value &gt;= 65 &amp;&amp; value &lt;= 90) || (value &gt;= 97 &amp;&amp; value &lt;= 122)</c>.</returns>
        public static bool IsAlphabeticByte(byte value)
        {
            return
                (value >= 65 && value <= 90) ||
                (value >= 97 && value <= 122);
        }

        /// <summary>Evaluates the IsPunctuationByte predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsPunctuationByte(byte value)
        {
            return IsPrintableAscii(value) &&
                !IsWhitespaceByte(value) &&
                !IsNumericByte(value) &&
                !IsAlphabeticByte(value);
        }

        /// <summary>Performs the to printable ascii operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>IsPrintableAscii(value) ? (char)value : &apos;.&apos;</c>.</returns>
        public static char ToPrintableAscii(byte value)
        {
            return IsPrintableAscii(value)
                ? (char)value
                : '.';
        }

        /// <summary>Performs the classify byte operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>classification</c>.</returns>
        public static ByteClassification ClassifyByte(
            byte value)
        {
            ByteClassification classification =
                ByteClassification.None;

            if (IsNullByte(value))
            {
                classification |=
                    ByteClassification.Null;
            }

            if (IsControlByte(value))
            {
                classification |=
                    ByteClassification.Control;
            }

            if (IsPrintableAscii(value))
            {
                classification |=
                    ByteClassification.PrintableAscii;
            }
            else
            {
                classification |=
                    ByteClassification.NonPrintable;
            }

            if (IsHighAscii(value))
            {
                classification |=
                    ByteClassification.HighAscii;
            }

            if (IsWhitespaceByte(value))
            {
                classification |=
                    ByteClassification.Whitespace;
            }

            if (IsNumericByte(value))
            {
                classification |=
                    ByteClassification.Numeric;
            }

            if (IsAlphabeticByte(value))
            {
                classification |=
                    ByteClassification.Alphabetic;
            }

            if (IsPunctuationByte(value))
            {
                classification |=
                    ByteClassification.Punctuation;
            }

            return classification;
        }

        /// <summary>Gets byte classification.</summary>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>ClassifyByte( ReadByte(offset))</c>.</returns>
        public ByteClassification GetByteClassification(
            long offset)
        {
            return ClassifyByte(
                ReadByte(offset));
        }

        /// <summary>Evaluates the HasByteClassification predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="offset">The offset value.</param>
        /// <param name="classification">The classification value.</param>
        /// <returns>The value of <c>(actual &amp; classification) == classification</c>.</returns>
        public bool HasByteClassification(
            long offset,
            ByteClassification classification)
        {
            ByteClassification actual =
                GetByteClassification(offset);

            return (actual & classification) ==
                classification;
        }

        #endregion

        #region Search Pattern Construction

        /// <summary>Parses hex pattern.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>pattern</c>.</returns>
        /// <exception cref="FormatException">An explicit check fails: The hexadecimal pattern is invalid..</exception>
        public static byte[] ParseHexPattern(string text)
        {
            byte[] pattern;

            if (!TryParseHexPattern(
                text,
                out pattern))
            {
                throw new FormatException(
                    "The hexadecimal pattern is invalid.");
            }

            return pattern;
        }

        /// <summary>Attempts to parse hex pattern.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="pattern">Receives pattern when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryParseHexPattern(
            string text,
            out byte[] pattern)
        {
            pattern = new byte[0];

            if (String.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            List<byte> bytes =
                new List<byte>();

            int highNibble = -1;

            bool prefixPending = false;

            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];

                if (Char.IsWhiteSpace(character) ||
                    character == ',' ||
                    character == '-')
                {
                    if (highNibble >= 0 ||
                        prefixPending)
                    {
                        return false;
                    }

                    continue;
                }

                if (highNibble < 0 &&
                    !prefixPending &&
                    character == '0' &&
                    i + 1 < text.Length &&
                    (text[i + 1] == 'x' ||
                     text[i + 1] == 'X'))
                {
                    prefixPending = true;

                    i++;

                    continue;
                }

                int nibble =
                    GetHexadecimalNibble(character);

                if (nibble < 0)
                {
                    return false;
                }

                if (highNibble < 0)
                {
                    highNibble = nibble;
                }
                else
                {
                    bytes.Add(
                        (byte)(
                            (highNibble << 4) |
                            nibble));

                    highNibble = -1;

                    prefixPending = false;
                }
            }

            if (highNibble >= 0 ||
                prefixPending ||
                bytes.Count == 0)
            {
                return false;
            }

            pattern = bytes.ToArray();

            return true;
        }

        /// <summary>Gets hexadecimal nibble.</summary>
        /// <param name="character">The character value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int GetHexadecimalNibble(
            char character)
        {
            if (character >= '0' &&
                character <= '9')
            {
                return character - '0';
            }

            if (character >= 'A' &&
                character <= 'F')
            {
                return character - 'A' + 10;
            }

            if (character >= 'a' &&
                character <= 'f')
            {
                return character - 'a' + 10;
            }

            return -1;
        }

        /// <summary>Builds find pattern.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>BuildFindPatternCore( text, mode, codePage)</c>.</returns>
        public byte[] BuildFindPattern(string text)
        {
            ByteFindMode mode;

            int codePage;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                mode = _findMode;

                codePage = _ansiCodePage;
            }

            return BuildFindPatternCore(
                text,
                mode,
                codePage);
        }

        /// <summary>Builds find pattern.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <returns>The value of <c>BuildFindPatternCore( text, mode, AnsiCodePage)</c>.</returns>
        public byte[] BuildFindPattern(
            string text,
            ByteFindMode mode)
        {
            return BuildFindPatternCore(
                text,
                mode,
                AnsiCodePage);
        }

        /// <summary>Builds find pattern core.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="ansiCodePage">The ansi code page value.</param>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: text.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: mode.</exception>
        private static byte[] BuildFindPatternCore(
            string text,
            ByteFindMode mode,
            int ansiCodePage)
        {
            if (text == null)
            {
                throw new ArgumentNullException(
                    "text");
            }

            if (!Enum.IsDefined(
                typeof(ByteFindMode),
                mode))
            {
                throw new ArgumentOutOfRangeException(
                    "mode");
            }

            if (mode == ByteFindMode.Hex)
            {
                return ParseHexPattern(text);
            }

            // Case-insensitive comparison supports
            // both ANSI and Ansi enum naming.
            if (String.Equals(
                mode.ToString(),
                "ANSI",
                StringComparison.OrdinalIgnoreCase))
            {
                return Encoding.GetEncoding(
                    ansiCodePage,
                    EncoderFallback.ExceptionFallback,
                    DecoderFallback.ExceptionFallback)
                    .GetBytes(text);
            }

            return BytePatternSearch.BuildFindPattern(
                text,
                mode);
        }

        #endregion

        #region Binary Searching

        /// <summary>Resets search.</summary>
        public void ResetSearch()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                ResetSearchCore();
            }
        }

        /// <summary>Resets search core.</summary>
        private void ResetSearchCore()
        {
            _lastFindOffset = -1L;

            _lastPattern = null;

            unchecked
            {
                _searchGeneration++;
            }
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The value of <c>Find( BuildFindPattern(text))</c>.</returns>
        public long Find(string text)
        {
            return Find(
                BuildFindPattern(text));
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <returns>The value of <c>Find( text, mode, CancellationToken.None)</c>.</returns>
        public long Find(
            string text,
            ByteFindMode mode)
        {
            return Find(
                text,
                mode,
                CancellationToken.None);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(
            string text,
            ByteFindMode mode,
            CancellationToken cancellationToken)
        {
            return ExecuteSearch(
                BuildFindPattern(text, mode),
                false,
                false,
                null,
                cancellationToken);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(byte[] pattern)
        {
            return ExecuteSearch(
                pattern,
                false,
                false,
                null,
                CancellationToken.None);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(
            byte[] pattern,
            CancellationToken cancellationToken)
        {
            return ExecuteSearch(
                pattern,
                false,
                false,
                null,
                cancellationToken);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <returns>The value of <c>Find( pattern, startOffset, wrap, CancellationToken.None)</c>.</returns>
        public long Find(
            byte[] pattern,
            long startOffset,
            bool wrap)
        {
            return Find(
                pattern,
                startOffset,
                wrap,
                CancellationToken.None);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(
            byte[] pattern,
            long startOffset,
            bool wrap,
            CancellationToken cancellationToken)
        {
            return ExecuteSearch(
                pattern,
                false,
                wrap,
                startOffset,
                cancellationToken);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(
            string text,
            ByteFindMode mode,
            long startOffset,
            bool wrap)
        {
            return Find(
                text,
                mode,
                startOffset,
                wrap,
                CancellationToken.None);
        }

        /// <summary>Finds the current object.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long Find(
            string text,
            ByteFindMode mode,
            long startOffset,
            bool wrap,
            CancellationToken cancellationToken)
        {
            return Find(
                BuildFindPattern(text, mode),
                startOffset,
                wrap,
                cancellationToken);
        }

        /// <summary>Finds next.</summary>
        /// <returns>The value of <c>FindNext(true)</c>.</returns>
        public long FindNext()
        {
            return FindNext(true);
        }

        /// <summary>Finds next.</summary>
        /// <param name="wrap">The wrap value.</param>
        /// <returns>The value of <c>FindNext( wrap, CancellationToken.None)</c>.</returns>
        public long FindNext(bool wrap)
        {
            return FindNext(
                wrap,
                CancellationToken.None);
        }

        /// <summary>Finds next.</summary>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long FindNext(
            bool wrap,
            CancellationToken cancellationToken)
        {
            return ExecuteSearch(
                null,
                true,
                wrap,
                null,
                cancellationToken);
        }

        /// <summary>Finds next.</summary>
        /// <param name="text">The text value.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long FindNext(string text)
        {
            return ExecuteSearch(
                BuildFindPattern(text),
                true,
                true,
                null,
                CancellationToken.None);
        }

        /// <summary>Finds next.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <returns>The value of <c>FindNext( text, mode, wrap, CancellationToken.None)</c>.</returns>
        public long FindNext(
            string text,
            ByteFindMode mode,
            bool wrap)
        {
            return FindNext(
                text,
                mode,
                wrap,
                CancellationToken.None);
        }

        /// <summary>Finds next.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public long FindNext(
            string text,
            ByteFindMode mode,
            bool wrap,
            CancellationToken cancellationToken)
        {
            return ExecuteSearch(
                BuildFindPattern(text, mode),
                true,
                wrap,
                null,
                cancellationToken);
        }

        /// <summary>Executes search.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="findNext">The find next value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="explicitStartOffset">The explicit start offset value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pattern.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The search pattern cannot be empty..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: No binary resource is loaded..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: startOffset.</exception>
        private long ExecuteSearch(
            byte[] pattern,
            bool findNext,
            bool wrap,
            long? explicitStartOffset,
            CancellationToken cancellationToken)
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            SourceLease lease;

            byte[] searchPattern;

            long startOffset;

            long sourceLength;

            long searchGeneration;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (pattern == null)
                {
                    if (!findNext)
                    {
                        throw new ArgumentNullException(
                            "pattern");
                    }

                    if (_lastPattern == null)
                    {
                        return -1L;
                    }

                    pattern = _lastPattern;
                }

                if (pattern.Length == 0)
                {
                    throw new ArgumentException(
                        "The search pattern cannot be empty.",
                        "pattern");
                }

                if (_source == null)
                {
                    throw new InvalidOperationException(
                        "No binary resource is loaded.");
                }

                searchPattern =
                    (byte[])pattern.Clone();

                sourceLength =
                    _source.Source.Length;

                if (explicitStartOffset.HasValue)
                {
                    startOffset =
                        explicitStartOffset.Value;
                }
                else
                {
                    bool samePattern =
                        PatternsEqual(
                            _lastPattern,
                            searchPattern);

                    startOffset =
                        findNext &&
                        samePattern &&
                        _lastFindOffset >= 0L
                            ? _lastFindOffset + 1L
                            : 0L;
                }

                if (startOffset < 0L ||
                    startOffset > sourceLength)
                {
                    throw new ArgumentOutOfRangeException(
                        "startOffset");
                }

                lease = AcquireSource();

                unchecked
                {
                    _searchGeneration++;
                }

                searchGeneration =
                    _searchGeneration;
            }

            long foundOffset = -1L;

            bool wrapped = false;

            ByteOffsetChangedEventArgs offsetArgs =
                null;

            ByteRangeChangedEventArgs selectionArgs =
                null;

            using (lease)
            {
                IByteDataSource source =
                    lease.Source;

                if (startOffset < sourceLength &&
                    searchPattern.LongLength <=
                        sourceLength - startOffset)
                {
                    foundOffset =
                        BytePatternSearch.Find(
                            source,
                            searchPattern,
                            startOffset,
                            sourceLength,
                            cancellationToken,
                            delegate(
                                long processed,
                                long total)
                            {
                                ValidateSearchGeneration(
                                    lease.Generation,
                                    searchGeneration);

                                ReportProgress(
                                    "Binary Search",
                                    processed,
                                    total);
                            });
                }

                if (foundOffset < 0L &&
                    wrap &&
                    startOffset > 0L)
                {
                    long extra = Math.Min(
                        searchPattern.LongLength - 1L,
                        sourceLength - startOffset);

                    long wrapEnd =
                        startOffset + extra;

                    if (searchPattern.LongLength <=
                        wrapEnd)
                    {
                        foundOffset =
                            BytePatternSearch.Find(
                                source,
                                searchPattern,
                                0L,
                                wrapEnd,
                                cancellationToken,
                                delegate(
                                    long processed,
                                    long total)
                                {
                                    ValidateSearchGeneration(
                                        lease.Generation,
                                        searchGeneration);

                                    ReportProgress(
                                        "Wrapped Binary Search",
                                        processed,
                                        total);
                                });

                        wrapped =
                            foundOffset >= 0L;
                    }
                }

                cancellationToken
                    .ThrowIfCancellationRequested();

                lock (_stateLock)
                {
                    ValidateSearchGenerationCore(
                        lease.Generation,
                        searchGeneration);

                    cancellationToken
                        .ThrowIfCancellationRequested();

                    if (foundOffset >= 0L)
                    {
                        byte value =
                            source.ReadByte(
                                foundOffset);

                        _currentOffset =
                            foundOffset;

                        _selection =
                            new ByteRange(
                                foundOffset,
                                searchPattern.LongLength);

                        offsetArgs =
                            new ByteOffsetChangedEventArgs(
                                foundOffset,
                                value);

                        selectionArgs =
                            new ByteRangeChangedEventArgs(
                                _selection);
                    }

                    _lastPattern =
                        searchPattern;

                    _lastFindOffset =
                        foundOffset;
                }
            }

            if (offsetArgs != null)
            {
                RaiseEvent(
                    CurrentByteChanged,
                    offsetArgs);
            }

            if (selectionArgs != null)
            {
                RaiseEvent(
                    SelectionChanged,
                    selectionArgs);
            }

            RaiseEvent(
                SearchCompleted,
                new ByteSearchCompletedEventArgs(
                    foundOffset,
                    searchPattern.Length,
                    wrapped));

            return foundOffset;
        }

        /// <summary>Finds all.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="maximumResults">The maximum results value.</param>
        /// <returns>The value of <c>FindAll( text, mode, maximumResults, CancellationToken.None)</c>.</returns>
        public IList<long> FindAll(
            string text,
            ByteFindMode mode,
            int maximumResults)
        {
            return FindAll(
                text,
                mode,
                maximumResults,
                CancellationToken.None);
        }

        /// <summary>Finds all.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="maximumResults">The maximum results value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>IList&lt;long&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public IList<long> FindAll(
            string text,
            ByteFindMode mode,
            int maximumResults,
            CancellationToken cancellationToken)
        {
            return FindAll(
                BuildFindPattern(text, mode),
                0L,
                maximumResults,
                cancellationToken);
        }

        /// <summary>Finds all.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="maximumResults">The maximum results value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>IList&lt;long&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pattern.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The pattern cannot be empty..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: maximumResults; startOffset.</exception>
        public IList<long> FindAll(
            byte[] pattern,
            long startOffset,
            int maximumResults,
            CancellationToken cancellationToken)
        {
            if (pattern == null)
            {
                throw new ArgumentNullException(
                    "pattern");
            }

            if (pattern.Length == 0)
            {
                throw new ArgumentException(
                    "The pattern cannot be empty.",
                    "pattern");
            }

            if (maximumResults <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "maximumResults");
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            byte[] searchPattern =
                (byte[])pattern.Clone();

            using (SourceLease lease = AcquireSource())
            {
                if (startOffset < 0L ||
                    startOffset >
                        lease.Source.Length)
                {
                    throw new ArgumentOutOfRangeException(
                        "startOffset");
                }

                if (searchPattern.LongLength >
                    lease.Source.Length - startOffset)
                {
                    return new List<long>();
                }

                return BytePatternSearch.FindAll(
                    lease.Source,
                    searchPattern,
                    startOffset,
                    maximumResults,
                    cancellationToken);
            }
        }

        /// <summary>Finds bytes.</summary>
        /// <param name="source">The source bytes.</param>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <returns>The resulting <c>long</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: source; pattern.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: startOffset.</exception>
        public static long FindBytes(
            byte[] source,
            byte[] pattern,
            long startOffset)
        {
            if (source == null)
            {
                throw new ArgumentNullException(
                    "source");
            }

            if (pattern == null)
            {
                throw new ArgumentNullException(
                    "pattern");
            }

            if (startOffset < 0L ||
                startOffset > source.LongLength)
            {
                throw new ArgumentOutOfRangeException(
                    "startOffset");
            }

            if (pattern.Length == 0 ||
                pattern.LongLength >
                    source.LongLength - startOffset)
            {
                return -1L;
            }

            byte[] searchPattern =
                (byte[])pattern.Clone();

            using (IByteDataSource dataSource =
                ByteDataSourceFactory.FromBytes(source))
            {
                return BytePatternSearch.Find(
                    dataSource,
                    searchPattern,
                    startOffset,
                    dataSource.Length,
                    CancellationToken.None,
                    null);
            }
        }

        /// <summary>Performs the patterns equal operation.</summary>
        /// <param name="first">The first bytes.</param>
        /// <param name="second">The second bytes.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool PatternsEqual(
            byte[] first,
            byte[] second)
        {
            if (first == null ||
                second == null)
            {
                return false;
            }

            if (first.Length != second.Length)
            {
                return false;
            }

            for (int i = 0; i < first.Length; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Validates search generation.</summary>
        /// <param name="sourceGeneration">The source generation value.</param>
        /// <param name="searchGeneration">The search generation value.</param>
        private void ValidateSearchGeneration(
            long sourceGeneration,
            long searchGeneration)
        {
            lock (_stateLock)
            {
                ValidateSearchGenerationCore(
                    sourceGeneration,
                    searchGeneration);
            }
        }

        /// <summary>Validates search generation core.</summary>
        /// <param name="sourceGeneration">The source generation value.</param>
        /// <param name="searchGeneration">The search generation value.</param>
        /// <exception cref="OperationCanceledException">An explicit validation or operation check in this member fails.</exception>
        private void ValidateSearchGenerationCore(
            long sourceGeneration,
            long searchGeneration)
        {
            if (_disposed ||
                sourceGeneration !=
                    _sourceGeneration ||
                searchGeneration !=
                    _searchGeneration)
            {
                throw new OperationCanceledException(
                    "The search was superseded by " +
                    "another viewer operation.");
            }
        }

        #endregion

        #region Asynchronous Searching

        /// <summary>Finds async.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The value of <c>FindAsync( pattern, 0L, false, cancellationToken)</c>.</returns>
        public Task<long> FindAsync(
            string text,
            ByteFindMode mode,
            CancellationToken cancellationToken)
        {
            byte[] pattern =
                BuildFindPattern(text, mode);

            return FindAsync(
                pattern,
                0L,
                false,
                cancellationToken);
        }

        /// <summary>Finds async.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task&lt;long&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pattern.</exception>
        public Task<long> FindAsync(
            byte[] pattern,
            long startOffset,
            bool wrap,
            CancellationToken cancellationToken)
        {
            if (pattern == null)
            {
                throw new ArgumentNullException(
                    "pattern");
            }

            byte[] searchPattern =
                (byte[])pattern.Clone();

            return Task.Factory.StartNew<long>(
                delegate
                {
                    return Find(
                        searchPattern,
                        startOffset,
                        wrap,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        /// <summary>Finds async.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task&lt;long&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task<long> FindAsync(
            string text,
            ByteFindMode mode,
            long startOffset,
            bool wrap,
            CancellationToken cancellationToken)
        {
            return FindAsync(
                BuildFindPattern(text, mode),
                startOffset,
                wrap,
                cancellationToken);
        }

        /// <summary>Finds next async.</summary>
        /// <param name="wrap">The wrap value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task&lt;long&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task<long> FindNextAsync(
            bool wrap,
            CancellationToken cancellationToken)
        {
            return Task.Factory.StartNew<long>(
                delegate
                {
                    return FindNext(
                        wrap,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        /// <summary>Finds all async.</summary>
        /// <param name="text">The text value.</param>
        /// <param name="mode">The mode value.</param>
        /// <param name="maximumResults">The maximum results value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task&lt;IList&lt;long&gt;&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task<IList<long>> FindAllAsync(
            string text,
            ByteFindMode mode,
            int maximumResults,
            CancellationToken cancellationToken)
        {
            return FindAllAsync(
                BuildFindPattern(text, mode),
                0L,
                maximumResults,
                cancellationToken);
        }

        /// <summary>Finds all async.</summary>
        /// <param name="pattern">The pattern bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="maximumResults">The maximum results value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task&lt;IList&lt;long&gt;&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pattern.</exception>
        public Task<IList<long>> FindAllAsync(
            byte[] pattern,
            long startOffset,
            int maximumResults,
            CancellationToken cancellationToken)
        {
            if (pattern == null)
            {
                throw new ArgumentNullException(
                    "pattern");
            }

            byte[] searchPattern =
                (byte[])pattern.Clone();

            return Task.Factory.StartNew<IList<long>>(
                delegate
                {
                    return FindAll(
                        searchPattern,
                        startOffset,
                        maximumResults,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        #endregion

        #region Resource Detection

        /// <summary>Performs the detect resource type operation.</summary>
        /// <returns>The value of <c>ResourceType</c>.</returns>
        public string DetectResourceType()
        {
            return ResourceType;
        }

        /// <summary>Performs the detect resource type core operation.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The value of <c>DetectResourceType(header)</c>.</returns>
        private static string DetectResourceTypeCore(
            IByteDataSource source)
        {
            int count = (int)Math.Min(
                16L,
                source.Length);

            byte[] header =
                new byte[count];

            ReadExactly(
                source,
                0L,
                header,
                0,
                count);

            return DetectResourceType(header);
        }

        /// <summary>Performs the detect resource type operation.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string DetectResourceType(
            byte[] bytes)
        {
            if (bytes == null ||
                bytes.Length == 0)
            {
                return "Unknown";
            }

            if (bytes.Length >= 8 &&
                bytes[0] == 137 &&
                bytes[1] == 80 &&
                bytes[2] == 78 &&
                bytes[3] == 71 &&
                bytes[4] == 13 &&
                bytes[5] == 10 &&
                bytes[6] == 26 &&
                bytes[7] == 10)
            {
                return "PNG";
            }

            if (bytes.Length >= 3 &&
                bytes[0] == 255 &&
                bytes[1] == 216 &&
                bytes[2] == 255)
            {
                return "JPEG";
            }

            if (bytes.Length >= 2 &&
                bytes[0] == 66 &&
                bytes[1] == 77)
            {
                return "Bitmap";
            }

            if (HasSignature(bytes, "ID3"))
            {
                return "MP3/ID3";
            }

            if (HasSignature(bytes, "NCS V1.0"))
            {
                return "NCS";
            }

            if (HasSignature(bytes, "GIF87a") ||
                HasSignature(bytes, "GIF89a"))
            {
                return "GIF";
            }

            if (HasSignature(bytes, "2DA V2.b"))
            {
                return "2DA";
            }

            if (bytes.Length < 4)
            {
                return "Unknown";
            }

            string magic =
                Encoding.ASCII.GetString(
                    bytes,
                    0,
                    4);

            switch (magic)
            {
                case "GFF ":
                    return "GFF";

                case "ERF ":
                    return "ERF";

                case "MOD ":
                    return "MOD";

                case "SAV ":
                    return "SAV";

                case "HAK ":
                    return "HAK";

                case "RIM ":
                    return "RIM";

                case "BIFF":
                case "BIF ":
                    return "BIFF";

                case "KEY ":
                    return "KEY";

                case "TLK ":
                    return "TLK";

                case "2DA ":
                    return "2DA";

                case "SSF ":
                    return "SSF";

                case "BWM ":
                    return "BWM";

                case "TPC ":
                    return "TPC";

                case "WAV ":
                    return "WAV";

                case "OggS":
                    return "OGG";

                case "DDS ":
                    return "DDS";

                case "RIFF":

                    if (bytes.Length >= 12 &&
                        Encoding.ASCII.GetString(
                            bytes,
                            8,
                            4) == "WAVE")
                    {
                        return "RIFF/WAV";
                    }

                    return "RIFF";

                case "UTC ":
                case "UTD ":
                case "UTI ":
                case "UTM ":
                case "UTP ":
                case "UTS ":
                case "UTT ":
                case "UTW ":
                case "UTE ":
                case "DLG ":
                case "ARE ":
                case "GIT ":
                case "IFO ":
                case "JRL ":
                case "FAC ":
                case "GUI ":
                case "GVT ":
                case "NFO ":
                case "PT  ":
                case "ITP ":
                    return magic.Trim() + " (GFF)";

                default:
                    return "Unknown";
            }
        }

        /// <summary>Performs the detect file resource type operation.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <returns>The value of <c>DetectResourceType(header)</c>.</returns>
        public static string DetectFileResourceType(
            string path)
        {
            using (FileStream stream =
                new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                byte[] header =
                    new byte[16];

                int total = 0;

                while (total < header.Length)
                {
                    int read = stream.Read(
                        header,
                        total,
                        header.Length - total);

                    if (read == 0)
                    {
                        break;
                    }

                    total += read;
                }

                if (total != header.Length)
                {
                    Array.Resize(
                        ref header,
                        total);
                }

                return DetectResourceType(header);
            }
        }

        /// <summary>Evaluates the HasSignature predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="signature">The signature value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool HasSignature(
            byte[] bytes,
            string signature)
        {
            if (bytes == null ||
                bytes.Length < signature.Length)
            {
                return false;
            }

            for (int i = 0;
                i < signature.Length;
                i++)
            {
                if (bytes[i] !=
                    (byte)signature[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Gets file header.</summary>
        /// <param name="maximumLength">The maximum length value.</param>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: maximumLength.</exception>
        public byte[] GetFileHeader(int maximumLength)
        {
            if (maximumLength < 0 ||
                maximumLength >
                    MaximumMaterializedBytes)
            {
                throw new ArgumentOutOfRangeException(
                    "maximumLength");
            }

            using (SourceLease lease = AcquireSource())
            {
                long length = Math.Min(
                    (long)maximumLength,
                    lease.Source.Length);

                return ReadRangeCore(
                    lease.Source,
                    new ByteRange(
                        0L,
                        length));
            }
        }

        /// <summary>Gets file signature.</summary>
        /// <returns>The value of <c>GetFileSignature(4)</c>.</returns>
        public string GetFileSignature()
        {
            return GetFileSignature(4);
        }

        /// <summary>Gets file signature.</summary>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>Encoding.ASCII.GetString( GetFileHeader(length))</c>.</returns>
        public string GetFileSignature(int length)
        {
            return Encoding.ASCII.GetString(
                GetFileHeader(length));
        }

        /// <summary>Gets file version.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetFileVersion()
        {
            using (SourceLease lease = AcquireSource())
            {
                if (lease.Source.Length < 8L)
                {
                    return String.Empty;
                }

                byte[] bytes = ReadRangeCore(
                    lease.Source,
                    new ByteRange(
                        4L,
                        4L));

                return Encoding.ASCII
                    .GetString(bytes)
                    .Trim('\0', ' ');
            }
        }

        #endregion

        #region Text Decoding

        /// <summary>Decodes text.</summary>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>encoding.GetString( GetData())</c>.</returns>
        public string DecodeText(Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetData());
        }

        /// <summary>Decodes text.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>DecodeText( startOffset, (long)count, encoding)</c>.</returns>
        public string DecodeText(
            long startOffset,
            int count,
            Encoding encoding)
        {
            return DecodeText(
                startOffset,
                (long)count,
                encoding);
        }

        /// <summary>Decodes text.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="count">The count value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>encoding.GetString( ReadBytes( startOffset, count))</c>.</returns>
        public string DecodeText(
            long startOffset,
            long count,
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                ReadBytes(
                    startOffset,
                    count));
        }

        /// <summary>Decodes text.</summary>
        /// <param name="range">The range value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>encoding.GetString( ReadBytes(range))</c>.</returns>
        public string DecodeText(
            ByteRange range,
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                ReadBytes(range));
        }

        /// <summary>Decodes selected text.</summary>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>encoding.GetString( GetSelectedBytes())</c>.</returns>
        public string DecodeSelectedText(
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetSelectedBytes());
        }

        /// <summary>Decodes visible text.</summary>
        /// <param name="encoding">The encoding value.</param>
        /// <returns>The value of <c>encoding.GetString( GetVisibleBytes())</c>.</returns>
        public string DecodeVisibleText(
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetVisibleBytes());
        }

        /// <summary>Gets display encoding.</summary>
        /// <returns>The value of <c>GetDisplayEncodingCore( mode, codePage)</c>.</returns>
        public Encoding GetDisplayEncoding()
        {
            ByteDisplayMode mode;

            int codePage;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                mode = _displayMode;

                codePage = _ansiCodePage;
            }

            return GetDisplayEncodingCore(
                mode,
                codePage);
        }

        /// <summary>Gets display encoding.</summary>
        /// <param name="mode">The mode value.</param>
        /// <returns>The value of <c>GetDisplayEncodingCore( mode, Encoding.Default.CodePage)</c>.</returns>
        public static Encoding GetDisplayEncoding(
            ByteDisplayMode mode)
        {
            return GetDisplayEncodingCore(
                mode,
                Encoding.Default.CodePage);
        }

        /// <summary>Gets display encoding core.</summary>
        /// <param name="mode">The mode value.</param>
        /// <param name="ansiCodePage">The ansi code page value.</param>
        /// <returns>The resulting <c>Encoding</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: mode.</exception>
        private static Encoding GetDisplayEncodingCore(
            ByteDisplayMode mode,
            int ansiCodePage)
        {
            switch (mode)
            {
                case ByteDisplayMode.Ansi:
                    return Encoding.GetEncoding(
                        ansiCodePage);

                case ByteDisplayMode.ASCII:
                    return Encoding.ASCII;

                case ByteDisplayMode.UTF8:
                    return Encoding.UTF8;

                case ByteDisplayMode.Unicode:
                    return Encoding.Unicode;

                case ByteDisplayMode.UnicodeBigEndian:
                    return Encoding.BigEndianUnicode;

                default:
                    throw new ArgumentException(
                        "The display mode does not " +
                        "represent a text encoding.",
                        "mode");
            }
        }

        /// <summary>Gets display text.</summary>
        /// <returns>The value of <c>GetDisplayTextCore(0)</c>.</returns>
        public string GetDisplayText()
        {
            return GetDisplayTextCore(0);
        }

        /// <summary>Gets selected display text.</summary>
        /// <returns>The value of <c>GetDisplayTextCore(1)</c>.</returns>
        public string GetSelectedDisplayText()
        {
            return GetDisplayTextCore(1);
        }

        /// <summary>Gets visible display text.</summary>
        /// <returns>The value of <c>GetDisplayTextCore(2)</c>.</returns>
        public string GetVisibleDisplayText()
        {
            return GetDisplayTextCore(2);
        }

        /// <summary>Gets display text core.</summary>
        /// <param name="rangeType">The range type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string GetDisplayTextCore(
            int rangeType)
        {
            SourceLease lease;

            ByteRange range;

            ByteDisplayMode mode;

            int codePage;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null)
                {
                    return String.Empty;
                }

                lease = AcquireSource();

                mode = _displayMode;

                codePage = _ansiCodePage;

                bytesPerRow = _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);
            }

            using (lease)
            {
                if (mode ==
                    ByteDisplayMode.Hexdump)
                {
                    return BuildHexDumpCore(
                        lease.Source,
                        range,
                        bytesPerRow,
                        includeHeader);
                }

                Encoding encoding =
                    GetDisplayEncodingCore(
                        mode,
                        codePage);

                return encoding.GetString(
                    ReadRangeCore(
                        lease.Source,
                        range));
            }
        }

        #endregion

        #region Printable ASCII Formatting

        /// <summary>Gets ascii text.</summary>
        /// <returns>The value of <c>BuildAsciiTextCore( GetData())</c>.</returns>
        public string GetAsciiText()
        {
            return BuildAsciiTextCore(
                GetData());
        }

        /// <summary>Gets selected ascii text.</summary>
        /// <returns>The value of <c>BuildAsciiTextCore( GetSelectedBytes())</c>.</returns>
        public string GetSelectedAsciiText()
        {
            return BuildAsciiTextCore(
                GetSelectedBytes());
        }

        /// <summary>Gets visible ascii text.</summary>
        /// <returns>The value of <c>BuildAsciiTextCore( GetVisibleBytes())</c>.</returns>
        public string GetVisibleAsciiText()
        {
            return BuildAsciiTextCore(
                GetVisibleBytes());
        }

        /// <summary>Builds ascii text.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>BuildAsciiTextCore( ReadBytes( startOffset, length))</c>.</returns>
        public string BuildAsciiText(
            long startOffset,
            long length)
        {
            return BuildAsciiTextCore(
                ReadBytes(
                    startOffset,
                    length));
        }

        /// <summary>Builds ascii text.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <returns>The value of <c>BuildAsciiTextCore(bytes)</c>.</returns>
        public static string BuildAsciiText(
            byte[] bytes)
        {
            return BuildAsciiTextCore(bytes);
        }

        /// <summary>Builds ascii text core.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static string BuildAsciiTextCore(
            byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(
                    "bytes");
            }

            if (bytes.LongLength >
                MaximumMaterializedBytes)
            {
                throw new InvalidOperationException(
                    "The ASCII text exceeds the " +
                    "materialisation limit.");
            }

            char[] characters =
                new char[bytes.Length];

            for (int i = 0;
                i < bytes.Length;
                i++)
            {
                characters[i] =
                    ToPrintableAscii(bytes[i]);
            }

            return new String(characters);
        }

        #endregion

        #region Hexadecimal String Formatting

        /// <summary>Gets hex string.</summary>
        /// <returns>The value of <c>BuildHexString( GetData(), &quot; &quot;)</c>.</returns>
        public string GetHexString()
        {
            return BuildHexString(
                GetData(),
                " ");
        }

        /// <summary>Gets hex string.</summary>
        /// <param name="separator">The separator value.</param>
        /// <returns>The value of <c>BuildHexString( GetData(), separator)</c>.</returns>
        public string GetHexString(string separator)
        {
            return BuildHexString(
                GetData(),
                separator);
        }

        /// <summary>Gets hex string.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>BuildHexString( ReadBytes( startOffset, length), &quot; &quot;)</c>.</returns>
        public string GetHexString(
            long startOffset,
            long length)
        {
            return BuildHexString(
                ReadBytes(
                    startOffset,
                    length),
                " ");
        }

        /// <summary>Gets selected hex string.</summary>
        /// <returns>The value of <c>BuildHexString( GetSelectedBytes(), &quot; &quot;)</c>.</returns>
        public string GetSelectedHexString()
        {
            return BuildHexString(
                GetSelectedBytes(),
                " ");
        }

        /// <summary>Gets visible hex string.</summary>
        /// <returns>The value of <c>BuildHexString( GetVisibleBytes(), &quot; &quot;)</c>.</returns>
        public string GetVisibleHexString()
        {
            return BuildHexString(
                GetVisibleBytes(),
                " ");
        }

        /// <summary>Builds hex string.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <returns>The value of <c>BuildHexString( bytes, &quot; &quot;)</c>.</returns>
        public static string BuildHexString(
            byte[] bytes)
        {
            return BuildHexString(
                bytes,
                " ");
        }

        /// <summary>Builds hex string.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="separator">The separator value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes; separator.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public static string BuildHexString(
            byte[] bytes,
            string separator)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(
                    "bytes");
            }

            if (separator == null)
            {
                throw new ArgumentNullException(
                    "separator");
            }

            if (bytes.Length == 0)
            {
                return String.Empty;
            }

            long characterCount =
                bytes.LongLength * 2L +
                (bytes.LongLength - 1L) *
                    separator.Length;

            if (bytes.LongLength >
                    MaximumMaterializedBytes ||
                characterCount >
                    MaximumMaterializedBytes * 4L)
            {
                throw new InvalidOperationException(
                    "The hexadecimal string exceeds " +
                    "the materialisation limit.");
            }

            StringBuilder result =
                new StringBuilder(
                    (int)characterCount);

            const string digits =
                "0123456789ABCDEF";

            for (int i = 0;
                i < bytes.Length;
                i++)
            {
                if (i > 0)
                {
                    result.Append(separator);
                }

                byte value = bytes[i];

                result.Append(
                    digits[value >> 4]);

                result.Append(
                    digits[value & 15]);
            }

            return result.ToString();
        }

        #endregion

        #region Hexadecimal Dump Formatting

        /// <summary>Gets hex dump.</summary>
        /// <returns>The value of <c>GetHexDumpCore(0)</c>.</returns>
        public string GetHexDump()
        {
            return GetHexDumpCore(0);
        }

        /// <summary>Gets hex dump.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The value of <c>BuildHexDumpText( startOffset, length)</c>.</returns>
        public string GetHexDump(
            long startOffset,
            long length)
        {
            return BuildHexDumpText(
                startOffset,
                length);
        }

        /// <summary>Gets selected hex dump.</summary>
        /// <returns>The value of <c>GetHexDumpCore(1)</c>.</returns>
        public string GetSelectedHexDump()
        {
            return GetHexDumpCore(1);
        }

        /// <summary>Gets visible hex dump.</summary>
        /// <returns>The value of <c>GetHexDumpCore(2)</c>.</returns>
        public string GetVisibleHexDump()
        {
            return GetHexDumpCore(2);
        }

        /// <summary>Gets hex dump core.</summary>
        /// <param name="rangeType">The range type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string GetHexDumpCore(
            int rangeType)
        {
            SourceLease lease;

            ByteRange range;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                ThrowIfDisposed();

                if (_source == null)
                {
                    return String.Empty;
                }

                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);

                bytesPerRow =
                    _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;
            }

            using (lease)
            {
                return BuildHexDumpCore(
                    lease.Source,
                    range,
                    bytesPerRow,
                    includeHeader);
            }
        }

        /// <summary>Builds hex dump text.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string BuildHexDumpText(
            long startOffset,
            long length)
        {
            SourceLease lease;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                lease = AcquireSource();

                bytesPerRow =
                    _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;
            }

            using (lease)
            {
                return BuildHexDumpCore(
                    lease.Source,
                    new ByteRange(
                        startOffset,
                        length),
                    bytesPerRow,
                    includeHeader);
            }
        }

        /// <summary>Builds hex dump text.</summary>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <param name="includeHeader">The include header value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string BuildHexDumpText(
            long startOffset,
            long length,
            int bytesPerRow,
            bool includeHeader)
        {
            using (SourceLease lease = AcquireSource())
            {
                return BuildHexDumpCore(
                    lease.Source,
                    new ByteRange(
                        startOffset,
                        length),
                    bytesPerRow,
                    includeHeader);
            }
        }

        /// <summary>Builds hex dump text.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string BuildHexDumpText(
            byte[] bytes,
            long startOffset,
            long length)
        {
            return BuildHexDumpText(
                bytes,
                startOffset,
                length,
                DefaultBytesPerRow,
                true);
        }

        /// <summary>Builds hex dump text.</summary>
        /// <param name="bytes">The bytes bytes.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <param name="includeHeader">The include header value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: bytes.</exception>
        public static string BuildHexDumpText(
            byte[] bytes,
            long startOffset,
            long length,
            int bytesPerRow,
            bool includeHeader)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(
                    "bytes");
            }

            using (IByteDataSource source =
                ByteDataSourceFactory.FromBytes(bytes))
            {
                return BuildHexDumpCore(
                    source,
                    new ByteRange(
                        startOffset,
                        length),
                    bytesPerRow,
                    includeHeader);
            }
        }

        /// <summary>Builds hex dump core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <param name="includeHeader">The include header value.</param>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static string BuildHexDumpCore(
            IByteDataSource source,
            ByteRange range,
            int bytesPerRow,
            bool includeHeader)
        {
            ValidateRange(
                source,
                range);

            ValidateBytesPerRow(
                bytesPerRow);

            if (range.Length >
                MaximumMaterializedHexDumpBytes)
            {
                throw new InvalidOperationException(
                    "The hexadecimal dump exceeds " +
                    "the materialisation limit. " +
                    "Use streaming export.");
            }

            using (StringWriter writer =
                new StringWriter(
                    CultureInfo.InvariantCulture))
            {
                WriteHexDumpCore(
                    source,
                    range,
                    writer,
                    bytesPerRow,
                    includeHeader,
                    CancellationToken.None,
                    null);

                return writer.ToString();
            }
        }

        /// <summary>Writes hex dump core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="writer">The writer value.</param>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <param name="includeHeader">The include header value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Invalid source read count..</exception>
        private static void WriteHexDumpCore(
            IByteDataSource source,
            ByteRange range,
            TextWriter writer,
            int bytesPerRow,
            bool includeHeader,
            CancellationToken cancellationToken,
            Action<long, long> progress)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            ValidateRange(
                source,
                range);

            ValidateBytesPerRow(
                bytesPerRow);

            cancellationToken
                .ThrowIfCancellationRequested();

            int hexWidth =
                bytesPerRow * 3 - 1;

            int asciiStart =
                18 + hexWidth + 4;

            int lineLength =
                asciiStart + bytesPerRow;

            if (includeHeader)
            {
                StringBuilder header =
                    new StringBuilder();

                header.Append(
                    "OFFSET".PadRight(18));

                for (int i = 0;
                    i < bytesPerRow;
                    i++)
                {
                    if (i > 0)
                    {
                        header.Append(' ');
                    }

                    header.Append(
                        i.ToString(
                            "X2",
                            CultureInfo.InvariantCulture));
                }

                header.Append("    ASCII");

                writer.WriteLine(
                    header.ToString());

                writer.WriteLine(
                    new String('-', 16) +
                    "  " +
                    new String('-', hexWidth) +
                    "    " +
                    new String('-', bytesPerRow));
            }

            if (range.IsEmpty)
            {
                if (progress != null)
                {
                    progress(0L, 0L);
                }

                return;
            }

            byte[] buffer =
                new byte[DefaultExportBufferSize];

            char[] line =
                new char[lineLength];

            const string digits =
                "0123456789ABCDEF";

            long position =
                range.StartOffset;

            long rowOffset =
                position -
                position % bytesPerRow;

            int bufferPosition = 0;

            int bufferLength = 0;

            while (position <
                range.EndOffsetExclusive)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                for (int i = 0;
                    i < line.Length;
                    i++)
                {
                    line[i] = ' ';
                }

                string offsetText =
                    rowOffset.ToString(
                        "X16",
                        CultureInfo.InvariantCulture);

                offsetText.CopyTo(
                    0,
                    line,
                    0,
                    16);

                int firstColumn =
                    (int)(
                        position -
                        rowOffset);

                for (int column = firstColumn;
                    column < bytesPerRow;
                    column++)
                {
                    if (position >=
                        range.EndOffsetExclusive)
                    {
                        break;
                    }

                    if (bufferPosition >=
                        bufferLength)
                    {
                        int requested =
                            (int)Math.Min(
                                (long)buffer.Length,
                                range.EndOffsetExclusive -
                                    position);

                        bufferLength =
                            source.Read(
                                position,
                                buffer,
                                0,
                                requested);

                        bufferPosition = 0;

                        if (bufferLength <= 0 ||
                            bufferLength > requested)
                        {
                            throw new EndOfStreamException(
                                "Invalid source read count.");
                        }

                        if (progress != null)
                        {
                            progress(
                                position -
                                    range.StartOffset,
                                range.Length);
                        }
                    }

                    byte value =
                        buffer[bufferPosition++];

                    int hexIndex =
                        18 + column * 3;

                    line[hexIndex] =
                        digits[value >> 4];

                    line[hexIndex + 1] =
                        digits[value & 15];

                    line[asciiStart + column] =
                        ToPrintableAscii(value);

                    position++;
                }

                writer.WriteLine(
                    line,
                    0,
                    line.Length);

                if (position <
                    range.EndOffsetExclusive)
                {
                    rowOffset += bytesPerRow;
                }
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            if (progress != null)
            {
                progress(
                    range.Length,
                    range.Length);
            }
        }

        #endregion

        #region Streaming Hexadecimal Export

        /// <summary>Exports hex dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                0,
                CancellationToken.None);
        }

        /// <summary>Exports hex dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void ExportHexDump(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                lease = AcquireSource();

                bytesPerRow =
                    _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;
            }

            using (lease)
            {
                ExportHexDumpCore(
                    lease.Source,
                    range,
                    path,
                    bytesPerRow,
                    includeHeader,
                    cancellationToken);
            }
        }

        /// <summary>Exports visible hex dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportVisibleHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                2,
                CancellationToken.None);
        }

        /// <summary>Exports selected hex dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportSelectedHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                1,
                CancellationToken.None);
        }

        /// <summary>Exports dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportDump(string path)
        {
            ExportHexDump(path);
        }

        /// <summary>Exports dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        public void ExportDump(
            string path,
            long startOffset,
            long length)
        {
            ExportHexDump(
                path,
                new ByteRange(
                    startOffset,
                    length),
                CancellationToken.None);
        }

        /// <summary>Exports visible dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportVisibleDump(string path)
        {
            ExportVisibleHexDump(path);
        }

        /// <summary>Exports selected dump.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportSelectedDump(string path)
        {
            ExportSelectedHexDump(path);
        }

        /// <summary>Exports hex dump range.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="rangeType">The range type value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportHexDumpRange(
            string path,
            int rangeType,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            ByteRange range;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);

                bytesPerRow =
                    _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;
            }

            using (lease)
            {
                ExportHexDumpCore(
                    lease.Source,
                    range,
                    path,
                    bytesPerRow,
                    includeHeader,
                    cancellationToken);
            }
        }

        /// <summary>Exports hex dump core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <param name="includeHeader">The include header value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportHexDumpCore(
            IByteDataSource source,
            ByteRange range,
            string path,
            int bytesPerRow,
            bool includeHeader,
            CancellationToken cancellationToken)
        {
            ValidateRange(
                source,
                range);

            WriteOutputFile(
                source,
                path,
                cancellationToken,
                delegate(Stream stream)
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            stream,
                            Encoding.ASCII,
                            DefaultExportBufferSize))
                    {
                        WriteHexDumpCore(
                            source,
                            range,
                            writer,
                            bytesPerRow,
                            includeHeader,
                            cancellationToken,
                            delegate(
                                long processed,
                                long total)
                            {
                                ReportProgress(
                                    "Hexadecimal Export",
                                    processed,
                                    total);
                            });
                    }
                });
        }

        /// <summary>Writes hex dump.</summary>
        /// <param name="writer">The writer value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void WriteHexDump(
            TextWriter writer,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            int bytesPerRow;

            bool includeHeader;

            lock (_stateLock)
            {
                lease = AcquireSource();

                bytesPerRow =
                    _bytesPerRow;

                includeHeader =
                    _includeHexDumpHeader;
            }

            using (lease)
            {
                WriteHexDumpCore(
                    lease.Source,
                    range,
                    writer,
                    bytesPerRow,
                    includeHeader,
                    cancellationToken,
                    null);
            }
        }

        #endregion

        #region Streaming Binary Export

        /// <summary>Exports binary.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportBinary(string path)
        {
            ExportBinaryRange(
                path,
                0,
                CancellationToken.None);
        }

        /// <summary>Exports binary.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="startOffset">The start offset value.</param>
        /// <param name="length">The length value.</param>
        public void ExportBinary(
            string path,
            long startOffset,
            long length)
        {
            ExportBinary(
                path,
                new ByteRange(
                    startOffset,
                    length),
                CancellationToken.None);
        }

        /// <summary>Exports binary.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void ExportBinary(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                ExportBinaryCore(
                    lease.Source,
                    range,
                    path,
                    cancellationToken);
            }
        }

        /// <summary>Exports selected binary.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportSelectedBinary(string path)
        {
            ExportBinaryRange(
                path,
                1,
                CancellationToken.None);
        }

        /// <summary>Exports visible binary.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportVisibleBinary(string path)
        {
            ExportBinaryRange(
                path,
                2,
                CancellationToken.None);
        }

        /// <summary>Exports binary range.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="rangeType">The range type value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportBinaryRange(
            string path,
            int rangeType,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            ByteRange range;

            lock (_stateLock)
            {
                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);
            }

            using (lease)
            {
                ExportBinaryCore(
                    lease.Source,
                    range,
                    path,
                    cancellationToken);
            }
        }

        /// <summary>Exports binary core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportBinaryCore(
            IByteDataSource source,
            ByteRange range,
            string path,
            CancellationToken cancellationToken)
        {
            ValidateRange(
                source,
                range);

            WriteOutputFile(
                source,
                path,
                cancellationToken,
                delegate(Stream stream)
                {
                    CopyRangeCore(
                        source,
                        range,
                        stream,
                        cancellationToken,
                        delegate(
                            long processed,
                            long total)
                        {
                            ReportProgress(
                                "Binary Export",
                                processed,
                                total);
                        });
                });
        }

        /// <summary>Copies to.</summary>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void CopyTo(
            Stream destination,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                CopyRangeCore(
                    lease.Source,
                    range,
                    destination,
                    cancellationToken,
                    null);
            }
        }

        /// <summary>Copies to.</summary>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void CopyTo(
            Stream destination,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                CopyRangeCore(
                    lease.Source,
                    new ByteRange(
                        0L,
                        lease.Source.Length),
                    destination,
                    cancellationToken,
                    null);
            }
        }

        /// <summary>Copies range core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="destination">The destination used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: destination.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: destination.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Invalid source read count..</exception>
        private static void CopyRangeCore(
            IByteDataSource source,
            ByteRange range,
            Stream destination,
            CancellationToken cancellationToken,
            Action<long, long> progress)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(
                    "destination");
            }

            if (!destination.CanWrite)
            {
                throw new ArgumentException(
                    "The destination stream " +
                    "is not writable.",
                    "destination");
            }

            ValidateRange(
                source,
                range);

            cancellationToken
                .ThrowIfCancellationRequested();

            byte[] buffer =
                new byte[DefaultExportBufferSize];

            long position =
                range.StartOffset;

            while (position <
                range.EndOffsetExclusive)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int requested =
                    (int)Math.Min(
                        (long)buffer.Length,
                        range.EndOffsetExclusive -
                            position);

                int read = source.Read(
                    position,
                    buffer,
                    0,
                    requested);

                if (read <= 0 ||
                    read > requested)
                {
                    throw new EndOfStreamException(
                        "Invalid source read count.");
                }

                destination.Write(
                    buffer,
                    0,
                    read);

                position += read;

                if (progress != null)
                {
                    progress(
                        position -
                            range.StartOffset,
                        range.Length);
                }
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            if (range.IsEmpty &&
                progress != null)
            {
                progress(0L, 0L);
            }
        }

        #endregion

        #region Streaming ASCII Export

        /// <summary>Exports ascii.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportAscii(string path)
        {
            ExportAsciiRange(
                path,
                0,
                CancellationToken.None);
        }

        /// <summary>Exports selected ascii.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportSelectedAscii(string path)
        {
            ExportAsciiRange(
                path,
                1,
                CancellationToken.None);
        }

        /// <summary>Exports visible ascii.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        public void ExportVisibleAscii(string path)
        {
            ExportAsciiRange(
                path,
                2,
                CancellationToken.None);
        }

        /// <summary>Exports ascii.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void ExportAscii(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                ExportAsciiCore(
                    lease.Source,
                    range,
                    path,
                    cancellationToken);
            }
        }

        /// <summary>Exports ascii range.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="rangeType">The range type value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportAsciiRange(
            string path,
            int rangeType,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            ByteRange range;

            lock (_stateLock)
            {
                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);
            }

            using (lease)
            {
                ExportAsciiCore(
                    lease.Source,
                    range,
                    path,
                    cancellationToken);
            }
        }

        /// <summary>Exports ascii core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportAsciiCore(
            IByteDataSource source,
            ByteRange range,
            string path,
            CancellationToken cancellationToken)
        {
            ValidateRange(
                source,
                range);

            WriteOutputFile(
                source,
                path,
                cancellationToken,
                delegate(Stream stream)
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            stream,
                            Encoding.ASCII,
                            DefaultExportBufferSize))
                    {
                        WriteAsciiCore(
                            source,
                            range,
                            writer,
                            cancellationToken,
                            delegate(
                                long processed,
                                long total)
                            {
                                ReportProgress(
                                    "ASCII Export",
                                    processed,
                                    total);
                            });
                    }
                });
        }

        /// <summary>Writes ascii.</summary>
        /// <param name="writer">The writer value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void WriteAscii(
            TextWriter writer,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                WriteAsciiCore(
                    lease.Source,
                    range,
                    writer,
                    cancellationToken,
                    null);
            }
        }

        /// <summary>Writes ascii core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="writer">The writer value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Invalid source read count..</exception>
        private static void WriteAsciiCore(
            IByteDataSource source,
            ByteRange range,
            TextWriter writer,
            CancellationToken cancellationToken,
            Action<long, long> progress)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            ValidateRange(
                source,
                range);

            cancellationToken
                .ThrowIfCancellationRequested();

            byte[] buffer =
                new byte[DefaultExportBufferSize];

            char[] characters =
                new char[DefaultExportBufferSize];

            long position =
                range.StartOffset;

            while (position <
                range.EndOffsetExclusive)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int requested =
                    (int)Math.Min(
                        (long)buffer.Length,
                        range.EndOffsetExclusive -
                            position);

                int read = source.Read(
                    position,
                    buffer,
                    0,
                    requested);

                if (read <= 0 ||
                    read > requested)
                {
                    throw new EndOfStreamException(
                        "Invalid source read count.");
                }

                for (int i = 0; i < read; i++)
                {
                    characters[i] =
                        ToPrintableAscii(
                            buffer[i]);
                }

                writer.Write(
                    characters,
                    0,
                    read);

                position += read;

                if (progress != null)
                {
                    progress(
                        position -
                            range.StartOffset,
                        range.Length);
                }
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            if (range.IsEmpty &&
                progress != null)
            {
                progress(0L, 0L);
            }
        }

        #endregion

        #region Streaming Decoded Text Export

        /// <summary>Exports decoded text.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        public void ExportDecodedText(
            string path,
            Encoding sourceEncoding,
            Encoding outputEncoding)
        {
            ExportDecodedTextRange(
                path,
                0,
                sourceEncoding,
                outputEncoding,
                CancellationToken.None);
        }

        /// <summary>Exports selected decoded text.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        public void ExportSelectedDecodedText(
            string path,
            Encoding sourceEncoding,
            Encoding outputEncoding)
        {
            ExportDecodedTextRange(
                path,
                1,
                sourceEncoding,
                outputEncoding,
                CancellationToken.None);
        }

        /// <summary>Exports visible decoded text.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        public void ExportVisibleDecodedText(
            string path,
            Encoding sourceEncoding,
            Encoding outputEncoding)
        {
            ExportDecodedTextRange(
                path,
                2,
                sourceEncoding,
                outputEncoding,
                CancellationToken.None);
        }

        /// <summary>Exports decoded text.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void ExportDecodedText(
            string path,
            ByteRange range,
            Encoding sourceEncoding,
            Encoding outputEncoding,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                ExportDecodedTextCore(
                    lease.Source,
                    range,
                    path,
                    sourceEncoding,
                    outputEncoding,
                    cancellationToken);
            }
        }

        /// <summary>Exports decoded text range.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="rangeType">The range type value.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        private void ExportDecodedTextRange(
            string path,
            int rangeType,
            Encoding sourceEncoding,
            Encoding outputEncoding,
            CancellationToken cancellationToken)
        {
            SourceLease lease;

            ByteRange range;

            lock (_stateLock)
            {
                lease = AcquireSource();

                range = ResolveRangeCore(
                    rangeType,
                    lease.Source.Length);
            }

            using (lease)
            {
                ExportDecodedTextCore(
                    lease.Source,
                    range,
                    path,
                    sourceEncoding,
                    outputEncoding,
                    cancellationToken);
            }
        }

        /// <summary>Exports decoded text core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: sourceEncoding; outputEncoding.</exception>
        private void ExportDecodedTextCore(
            IByteDataSource source,
            ByteRange range,
            string path,
            Encoding sourceEncoding,
            Encoding outputEncoding,
            CancellationToken cancellationToken)
        {
            if (sourceEncoding == null)
            {
                throw new ArgumentNullException(
                    "sourceEncoding");
            }

            if (outputEncoding == null)
            {
                throw new ArgumentNullException(
                    "outputEncoding");
            }

            ValidateRange(
                source,
                range);

            Encoding input =
                (Encoding)sourceEncoding.Clone();

            Encoding output =
                (Encoding)outputEncoding.Clone();

            WriteOutputFile(
                source,
                path,
                cancellationToken,
                delegate(Stream stream)
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            stream,
                            output,
                            DefaultExportBufferSize))
                    {
                        WriteDecodedTextCore(
                            source,
                            range,
                            writer,
                            input,
                            cancellationToken,
                            delegate(
                                long processed,
                                long total)
                            {
                                ReportProgress(
                                    "Decoded Text Export",
                                    processed,
                                    total);
                            });
                    }
                });
        }

        /// <summary>Writes decoded text.</summary>
        /// <param name="writer">The writer value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        public void WriteDecodedText(
            TextWriter writer,
            ByteRange range,
            Encoding encoding,
            CancellationToken cancellationToken)
        {
            using (SourceLease lease = AcquireSource())
            {
                WriteDecodedTextCore(
                    lease.Source,
                    range,
                    writer,
                    encoding,
                    cancellationToken,
                    null);
            }
        }

        /// <summary>Writes decoded text core.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <param name="writer">The writer value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <param name="progress">The callback receiving progress updates.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        /// <exception cref="EndOfStreamException">An explicit check fails: Invalid source read count..</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The decoder made no progress..</exception>
        private static void WriteDecodedTextCore(
            IByteDataSource source,
            ByteRange range,
            TextWriter writer,
            Encoding encoding,
            CancellationToken cancellationToken,
            Action<long, long> progress)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            ValidateEncoding(encoding);

            ValidateRange(
                source,
                range);

            cancellationToken
                .ThrowIfCancellationRequested();

            Decoder decoder =
                encoding.GetDecoder();

            byte[] buffer =
                new byte[DefaultExportBufferSize];

            char[] characters =
                new char[DefaultExportBufferSize];

            long position =
                range.StartOffset;

            while (position <
                range.EndOffsetExclusive)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int requested =
                    (int)Math.Min(
                        (long)buffer.Length,
                        range.EndOffsetExclusive -
                            position);

                int read = source.Read(
                    position,
                    buffer,
                    0,
                    requested);

                if (read <= 0 ||
                    read > requested)
                {
                    throw new EndOfStreamException(
                        "Invalid source read count.");
                }

                int consumed = 0;

                while (consumed < read)
                {
                    cancellationToken
                        .ThrowIfCancellationRequested();

                    int bytesUsed;

                    int charsUsed;

                    bool completed;

                    decoder.Convert(
                        buffer,
                        consumed,
                        read - consumed,
                        characters,
                        0,
                        characters.Length,
                        false,
                        out bytesUsed,
                        out charsUsed,
                        out completed);

                    if (bytesUsed == 0 &&
                        charsUsed == 0)
                    {
                        throw new InvalidDataException(
                            "The decoder made no progress.");
                    }

                    if (charsUsed > 0)
                    {
                        writer.Write(
                            characters,
                            0,
                            charsUsed);
                    }

                    consumed += bytesUsed;
                }

                position += read;

                if (progress != null)
                {
                    progress(
                        position -
                            range.StartOffset,
                        range.Length);
                }
            }

            bool flushCompleted = false;

            while (!flushCompleted)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();

                int bytesUsed;

                int charsUsed;

                decoder.Convert(
                    buffer,
                    0,
                    0,
                    characters,
                    0,
                    characters.Length,
                    true,
                    out bytesUsed,
                    out charsUsed,
                    out flushCompleted);

                if (charsUsed > 0)
                {
                    writer.Write(
                        characters,
                        0,
                        charsUsed);
                }

                if (!flushCompleted &&
                    charsUsed == 0)
                {
                    throw new InvalidDataException(
                        "The decoder could not flush " +
                        "its remaining data.");
                }
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            if (range.IsEmpty &&
                progress != null)
            {
                progress(0L, 0L);
            }
        }

        #endregion

        #region Output File Management

        /// <summary>Writes output file.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <param name="writer">The writer callback.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A valid output path is required..</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        private static void WriteOutputFile(
            IByteDataSource source,
            string path,
            CancellationToken cancellationToken,
            Action<Stream> writer)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A valid output path is required.",
                    "path");
            }

            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            string fullPath =
                Path.GetFullPath(path);

            if (!String.IsNullOrWhiteSpace(
                source.SourcePath))
            {
                string sourcePath =
                    Path.GetFullPath(
                        source.SourcePath);

                if (String.Equals(
                    sourcePath,
                    fullPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new IOException(
                        "The output file cannot overwrite " +
                        "the currently loaded source.");
                }
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ".tmp");

            cancellationToken
                .ThrowIfCancellationRequested();

            try
            {
                using (FileStream stream =
                    new FileStream(
                        temporaryPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None,
                        DefaultExportBufferSize,
                        FileOptions.SequentialScan))
                {
                    writer(stream);
                }

                cancellationToken
                    .ThrowIfCancellationRequested();

                if (File.Exists(fullPath))
                {
                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        #endregion

        #region Asynchronous Export

        /// <summary>Exports hex dump async.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task ExportHexDumpAsync(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            return Task.Factory.StartNew(
                delegate
                {
                    ExportHexDump(
                        path,
                        range,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        /// <summary>Exports binary async.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task ExportBinaryAsync(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            return Task.Factory.StartNew(
                delegate
                {
                    ExportBinary(
                        path,
                        range,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        /// <summary>Exports ascii async.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public Task ExportAsciiAsync(
            string path,
            ByteRange range,
            CancellationToken cancellationToken)
        {
            return Task.Factory.StartNew(
                delegate
                {
                    ExportAscii(
                        path,
                        range,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        /// <summary>Exports decoded text async.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="range">The range value.</param>
        /// <param name="sourceEncoding">The source encoding value.</param>
        /// <param name="outputEncoding">The output encoding value.</param>
        /// <param name="cancellationToken">The token used to request cancellation.</param>
        /// <returns>The resulting <c>Task</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: sourceEncoding; outputEncoding.</exception>
        public Task ExportDecodedTextAsync(
            string path,
            ByteRange range,
            Encoding sourceEncoding,
            Encoding outputEncoding,
            CancellationToken cancellationToken)
        {
            if (sourceEncoding == null)
            {
                throw new ArgumentNullException(
                    "sourceEncoding");
            }

            if (outputEncoding == null)
            {
                throw new ArgumentNullException(
                    "outputEncoding");
            }

            Encoding input =
                (Encoding)sourceEncoding.Clone();

            Encoding output =
                (Encoding)outputEncoding.Clone();

            return Task.Factory.StartNew(
                delegate
                {
                    ExportDecodedText(
                        path,
                        range,
                        input,
                        output,
                        cancellationToken);
                },
                cancellationToken,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        #endregion

        #region Status Information

        /// <summary>Gets status text.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetStatusText()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                long length = _source == null
                    ? 0L
                    : _source.Source.Length;

                ByteStorageMode storageMode =
                    _source == null
                        ? ByteStorageMode.Automatic
                        : _source.Source.StorageMode;

                return String.Format(
                    CultureInfo.InvariantCulture,
                    "Size: {0:N0} bytes | " +
                    "Offset: {1} | " +
                    "Visible: {2} | " +
                    "Selected: {3:N0} bytes | " +
                    "Storage: {4} | " +
                    "Display: {5} | " +
                    "Byte Order: {6}",
                    length,
                    FormatOffset(_currentOffset),
                    _visibleRange,
                    _selection.Length,
                    storageMode,
                    _displayMode,
                    _byteOrder);
            }
        }

        /// <summary>Gets status.</summary>
        /// <returns>The value of <c>GetStatusText()</c>.</returns>
        public string GetStatus()
        {
            return GetStatusText();
        }

        /// <summary>Gets status.</summary>
        /// <param name="message">The message value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetStatus(string message)
        {
            string status =
                GetStatusText();

            if (String.IsNullOrWhiteSpace(message))
            {
                return status;
            }

            return message + " | " + status;
        }

        #endregion

        #region Internal Range Management

        /// <summary>Resolves range core.</summary>
        /// <param name="rangeType">The range type value.</param>
        /// <param name="sourceLength">The source length value.</param>
        /// <returns>The resulting <c>ByteRange</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: rangeType.</exception>
        private ByteRange ResolveRangeCore(
            int rangeType,
            long sourceLength)
        {
            switch (rangeType)
            {
                case 0:

                    return new ByteRange(
                        0L,
                        sourceLength);

                case 1:

                    return _selection;

                case 2:

                    return _visibleRange;

                default:

                    throw new ArgumentOutOfRangeException(
                        "rangeType");
            }
        }

        #endregion

        #region Validation

        /// <summary>Validates offset core.</summary>
        /// <param name="offset">The offset value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: offset.</exception>
        private void ValidateOffsetCore(long offset)
        {
            if (_source == null ||
                offset < 0L ||
                offset >= _source.Source.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "offset");
            }
        }

        /// <summary>Validates range core.</summary>
        /// <param name="range">The range value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: No binary resource is loaded..</exception>
        private void ValidateRangeCore(ByteRange range)
        {
            if (_source == null)
            {
                throw new InvalidOperationException(
                    "No binary resource is loaded.");
            }

            ValidateRange(
                _source.Source,
                range);
        }

        /// <summary>Validates range.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="range">The range value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source; range.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: range.</exception>
        private static void ValidateRange(
            IByteDataSource source,
            ByteRange range)
        {
            if (source == null)
            {
                throw new ArgumentNullException(
                    "source");
            }

            if (range == null)
            {
                throw new ArgumentNullException(
                    "range");
            }

            if (!range.IsWithin(source.Length))
            {
                throw new ArgumentOutOfRangeException(
                    "range",
                    "The range extends beyond " +
                    "the binary resource.");
            }
        }

        /// <summary>Validates inclusive offsets.</summary>
        /// <param name="firstOffset">The first offset value.</param>
        /// <param name="lastOffset">The last offset value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: firstOffset; lastOffset.</exception>
        private static void ValidateInclusiveOffsets(
            long firstOffset,
            long lastOffset)
        {
            if (firstOffset < 0L)
            {
                throw new ArgumentOutOfRangeException(
                    "firstOffset");
            }

            if (lastOffset < firstOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "lastOffset");
            }
        }

        /// <summary>Validates bytes per row.</summary>
        /// <param name="bytesPerRow">The bytes per row value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bytesPerRow.</exception>
        private static void ValidateBytesPerRow(
            int bytesPerRow)
        {
            if (bytesPerRow < 1 ||
                bytesPerRow > MaximumBytesPerRow)
            {
                throw new ArgumentOutOfRangeException(
                    "bytesPerRow");
            }
        }

        /// <summary>Validates byte order.</summary>
        /// <param name="byteOrder">The byte order value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: byteOrder.</exception>
        private static void ValidateByteOrder(
            ByteOrder byteOrder)
        {
            if (!Enum.IsDefined(
                typeof(ByteOrder),
                byteOrder))
            {
                throw new ArgumentOutOfRangeException(
                    "byteOrder");
            }
        }

        /// <summary>Validates encoding.</summary>
        /// <param name="encoding">The encoding value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: encoding.</exception>
        private static void ValidateEncoding(
            Encoding encoding)
        {
            if (encoding == null)
            {
                throw new ArgumentNullException(
                    "encoding");
            }
        }

        /// <summary>Validates buffer.</summary>
        /// <param name="buffer">The buffer bytes.</param>
        /// <param name="bufferOffset">The buffer offset value.</param>
        /// <param name="count">The count value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: buffer.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: bufferOffset; count.</exception>
        private static void ValidateBuffer(
            byte[] buffer,
            int bufferOffset,
            int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(
                    "buffer");
            }

            if (bufferOffset < 0 ||
                bufferOffset > buffer.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "bufferOffset");
            }

            if (count < 0 ||
                count >
                    buffer.Length - bufferOffset)
            {
                throw new ArgumentOutOfRangeException(
                    "count");
            }
        }

        /// <summary>Performs the throw if disposed operation.</summary>
        /// <exception cref="ObjectDisposedException">An explicit validation or operation check in this member fails.</exception>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    GetType().FullName);
            }
        }

        #endregion

        #region Event Dispatch

        /// <summary>Performs the report progress operation.</summary>
        /// <param name="operation">The operation value.</param>
        /// <param name="processed">The processed value.</param>
        /// <param name="total">The total value.</param>
        private void ReportProgress(
            string operation,
            long processed,
            long total)
        {
            RaiseEvent(
                OperationProgress,
                new ByteOperationProgressEventArgs(
                    operation,
                    processed,
                    total));
        }

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        /// <param name="arguments">The arguments value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        private void RaiseEvent<T>(
            EventHandler<T> handler,
            T arguments)
            where T : EventArgs
        {
            if (handler == null)
            {
                return;
            }

            SynchronizationContext context;

            lock (_stateLock)
            {
                if (_disposed)
                {
                    return;
                }

                context = _eventContext;
            }

            if (context == null)
            {
                handler(
                    this,
                    arguments);
            }
            else
            {
                context.Post(
                    delegate(object state)
                    {
                        lock (_stateLock)
                        {
                            if (_disposed)
                            {
                                return;
                            }
                        }

                        handler(
                            this,
                            arguments);
                    },
                    null);
            }
        }

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        /// <param name="arguments">The arguments value.</param>
        private void RaiseEvent(
            EventHandler handler,
            EventArgs arguments)
        {
            if (handler == null)
            {
                return;
            }

            SynchronizationContext context;

            lock (_stateLock)
            {
                if (_disposed)
                {
                    return;
                }

                context = _eventContext;
            }

            if (context == null)
            {
                handler(
                    this,
                    arguments);
            }
            else
            {
                context.Post(
                    delegate(object state)
                    {
                        lock (_stateLock)
                        {
                            if (_disposed)
                            {
                                return;
                            }
                        }

                        handler(
                            this,
                            arguments);
                    },
                    null);
            }
        }

        #endregion

        #region Disposal

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose()
        {
            SourceHandle previous;

            lock (_stateLock)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;

                previous = _source;

                _source = null;

                unchecked
                {
                    _sourceGeneration++;
                    _searchGeneration++;
                }

                _currentOffset = -1L;

                _lastFindOffset = -1L;

                _lastPattern = null;

                _selection = ByteRange.Empty;

                _visibleRange = ByteRange.Empty;

                _eventContext = null;

                SourceChanged = null;

                CurrentByteChanged = null;

                SelectionChanged = null;

                VisibleRangeChanged = null;

                SearchCompleted = null;

                OperationProgress = null;

                DisplayModeChanged = null;

                FindModeChanged = null;

                ByteOrderChanged = null;

                BytesPerRowChanged = null;

                AnsiCodePageChanged = null;

                HexDumpOptionsChanged = null;
            }

            if (previous != null)
            {
                previous.Release();
            }

            GC.SuppressFinalize(this);
        }

        #endregion
    }
}