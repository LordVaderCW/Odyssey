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

        public const int DefaultBytesPerRow = 16;

        public const int MaximumBytesPerRow = 256;

        public const int DefaultExportBufferSize =
            64 * 1024;

        public const int MaximumMaterializedBytes =
            16 * 1024 * 1024;

        public const int MaximumMaterializedHexDumpBytes =
            1024 * 1024;

        #endregion

        #region Private Fields

        private readonly object _stateLock =
            new object();

        private SourceHandle _source;

        private bool _disposed;

        private long _sourceGeneration;
        private long _searchGeneration;

        private long _currentOffset = -1L;
        private long _lastFindOffset = -1L;

        private byte[] _lastPattern;

        private ByteRange _selection =
            ByteRange.Empty;

        private ByteRange _visibleRange =
            ByteRange.Empty;

        private ByteDisplayMode _displayMode =
            ByteDisplayMode.Hexdump;

        private ByteFindMode _findMode =
            ByteFindMode.Hex;

        private ByteOrder _byteOrder =
            ByteOrder.LittleEndian;

        private int _bytesPerRow =
            DefaultBytesPerRow;

        private int _ansiCodePage =
            Encoding.Default.CodePage;

        private bool _includeHexDumpHeader = true;

        private SynchronizationContext _eventContext;

        #endregion

        #region Source Lifetime Management

        private sealed class SourceHandle
        {
            private readonly object _sync =
                new object();

            private readonly bool _ownsSource;

            private int _references = 1;

            public SourceHandle(
                IByteDataSource source,
                bool ownsSource)
            {
                Source = source;
                _ownsSource = ownsSource;
            }

            public IByteDataSource Source
            {
                get;
                private set;
            }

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

        private sealed class SourceLease : IDisposable
        {
            private SourceHandle _handle;

            public SourceLease(
                SourceHandle handle,
                long generation)
            {
                handle.Acquire();

                _handle = handle;
                Generation = generation;
            }

            public long Generation
            {
                get;
                private set;
            }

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

        public event EventHandler<ByteSourceChangedEventArgs>
            SourceChanged;

        public event EventHandler<ByteOffsetChangedEventArgs>
            CurrentByteChanged;

        public event EventHandler<ByteRangeChangedEventArgs>
            SelectionChanged;

        public event EventHandler<ByteRangeChangedEventArgs>
            VisibleRangeChanged;

        public event EventHandler<ByteSearchCompletedEventArgs>
            SearchCompleted;

        public event EventHandler<ByteOperationProgressEventArgs>
            OperationProgress;

        public event EventHandler DisplayModeChanged;

        public event EventHandler FindModeChanged;

        public event EventHandler ByteOrderChanged;

        public event EventHandler BytesPerRowChanged;

        public event EventHandler AnsiCodePageChanged;

        public event EventHandler HexDumpOptionsChanged;

        #endregion

        #region Constructors

        public clsByteViewer()
        {
        }

        public clsByteViewer(byte[] bytes)
        {
            Load(bytes);
        }

        public clsByteViewer(string path)
        {
            Load(
                path,
                ByteStorageMode.Automatic);
        }

        public clsByteViewer(
            string path,
            ByteStorageMode storageMode)
        {
            Load(path, storageMode);
        }

        public clsByteViewer(Stream stream)
            : this(stream, false)
        {
        }

        public clsByteViewer(
            Stream stream,
            bool ownsStream)
        {
            Load(stream, ownsStream);
        }

        public clsByteViewer(IByteDataSource source)
            : this(source, false)
        {
        }

        public clsByteViewer(
            IByteDataSource source,
            bool ownsSource)
        {
            SetDataSource(source, ownsSource);
        }

        #endregion

        #region Source Properties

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

        public bool HasData
        {
            get
            {
                return Length > 0L;
            }
        }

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

        public string CurrentOffsetHex
        {
            get
            {
                return FormatOffset(CurrentOffset);
            }
        }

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

        public long SelectionLength
        {
            get
            {
                return Selection.Length;
            }
        }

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

        public bool HasSelection
        {
            get
            {
                return !Selection.IsEmpty;
            }
        }

        #endregion

        #region Visible Range Properties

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

        public long VisibleByteCount
        {
            get
            {
                return VisibleRange.Length;
            }
        }

        public bool HasVisibleRange
        {
            get
            {
                return !VisibleRange.IsEmpty;
            }
        }

        #endregion

        #region Search Properties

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

        public Encoding AnsiEncoding
        {
            get
            {
                return Encoding.GetEncoding(
                    AnsiCodePage);
            }
        }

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

        public void Load(byte[] bytes)
        {
            IByteDataSource source =
                ByteDataSourceFactory.FromBytes(bytes);

            AdoptSource(source);
        }

        public void Load(string path)
        {
            Load(
                path,
                ByteStorageMode.Automatic);
        }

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

        public void Load(Stream stream)
        {
            Load(stream, false);
        }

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

        public void LoadFile(string path)
        {
            Load(path);
        }

        public void LoadFile(
            string path,
            ByteStorageMode storageMode)
        {
            Load(path, storageMode);
        }

        public void SetBytes(byte[] bytes)
        {
            Load(bytes);
        }

        public void LoadStream(Stream stream)
        {
            Load(stream, false);
        }

        public void LoadStream(
            Stream stream,
            bool ownsStream)
        {
            Load(stream, ownsStream);
        }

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

        public void JumpToOffset(long offset)
        {
            JumpToOffset(offset, true);
        }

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

        public bool TryJumpToOffset(long offset)
        {
            return TryNavigate(
                offset,
                false,
                false);
        }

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

        public bool TryMoveOffset(long displacement)
        {
            return TryNavigate(
                displacement,
                true,
                false);
        }

        public bool MoveNextByte()
        {
            return TryNavigate(
                1L,
                true,
                false);
        }

        public bool MovePreviousByte()
        {
            return TryNavigate(
                -1L,
                true,
                false);
        }

        public void MoveToStart()
        {
            TryNavigate(
                0L,
                false,
                false);
        }

        public void MoveToEnd()
        {
            TryNavigate(
                0L,
                false,
                true);
        }

        public bool MoveNextRow()
        {
            return TryNavigate(
                BytesPerRow,
                true,
                false);
        }

        public bool MovePreviousRow()
        {
            return TryNavigate(
                -BytesPerRow,
                true,
                false);
        }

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

        public void SelectRange(
            long startOffset,
            long length)
        {
            SelectRange(
                new ByteRange(
                    startOffset,
                    length));
        }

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

        public void SetVisibleRange(
            long startOffset,
            long length)
        {
            SetVisibleRange(
                new ByteRange(
                    startOffset,
                    length));
        }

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

        public string GetVisibleRangeText()
        {
            return VisibleRange.ToString();
        }

        #endregion

        #region Binary Reading

        public byte ReadByte(long offset)
        {
            using (SourceLease lease = AcquireSource())
            {
                return lease.Source.ReadByte(offset);
            }
        }

        public byte GetByte(long offset)
        {
            return ReadByte(offset);
        }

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

        public bool TryReadByte(
            long offset,
            out byte value)
        {
            return TryGetByte(
                offset,
                out value);
        }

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

        public byte[] ReadBytes(
            long offset,
            int count)
        {
            return ReadBytes(
                new ByteRange(
                    offset,
                    count));
        }

        public byte[] ReadBytes(
            long offset,
            long count)
        {
            return ReadBytes(
                new ByteRange(
                    offset,
                    count));
        }

        public byte[] ReadBytes(ByteRange range)
        {
            using (SourceLease lease = AcquireSource())
            {
                return ReadRangeCore(
                    lease.Source,
                    range);
            }
        }

        public byte[] GetBytes(
            long offset,
            long length)
        {
            return ReadBytes(
                offset,
                length);
        }

        public byte[] GetBytes(ByteRange range)
        {
            return ReadBytes(range);
        }

        public byte[] GetData()
        {
            return GetRangeBytes(0);
        }

        public byte[] GetSelectedBytes()
        {
            return GetRangeBytes(1);
        }

        public byte[] GetVisibleBytes()
        {
            return GetRangeBytes(2);
        }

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

        public ByteInspectionResult InspectByte(
            long offset)
        {
            return Inspect(offset);
        }

        public ByteInspectionResult InspectByte(
            long offset,
            ByteOrder byteOrder)
        {
            return Inspect(
                offset,
                byteOrder);
        }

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

        public byte ReadUInt8(long offset)
        {
            return ReadByte(offset);
        }

        public sbyte ReadInt8(long offset)
        {
            return unchecked(
                (sbyte)ReadByte(offset));
        }

        public ushort ReadUInt16(long offset)
        {
            return BitConverter.ToUInt16(
                ReadNumericalBytes(
                    offset, 2, null),
                0);
        }

        public ushort ReadUInt16(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt16(
                ReadNumericalBytes(
                    offset, 2, byteOrder),
                0);
        }

        public short ReadInt16(long offset)
        {
            return BitConverter.ToInt16(
                ReadNumericalBytes(
                    offset, 2, null),
                0);
        }

        public short ReadInt16(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt16(
                ReadNumericalBytes(
                    offset, 2, byteOrder),
                0);
        }

        public uint ReadUInt32(long offset)
        {
            return BitConverter.ToUInt32(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        public uint ReadUInt32(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt32(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        public int ReadInt32(long offset)
        {
            return BitConverter.ToInt32(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        public int ReadInt32(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt32(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        public ulong ReadUInt64(long offset)
        {
            return BitConverter.ToUInt64(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

        public ulong ReadUInt64(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToUInt64(
                ReadNumericalBytes(
                    offset, 8, byteOrder),
                0);
        }

        public long ReadInt64(long offset)
        {
            return BitConverter.ToInt64(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

        public long ReadInt64(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToInt64(
                ReadNumericalBytes(
                    offset, 8, byteOrder),
                0);
        }

        public float ReadSingle(long offset)
        {
            return BitConverter.ToSingle(
                ReadNumericalBytes(
                    offset, 4, null),
                0);
        }

        public float ReadSingle(
            long offset,
            ByteOrder byteOrder)
        {
            return BitConverter.ToSingle(
                ReadNumericalBytes(
                    offset, 4, byteOrder),
                0);
        }

        public double ReadDouble(long offset)
        {
            return BitConverter.ToDouble(
                ReadNumericalBytes(
                    offset, 8, null),
                0);
        }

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

        public static bool IsPrintableAscii(byte value)
        {
            return value >= 32 &&
                value <= 126;
        }

        public static bool IsControlByte(byte value)
        {
            return value < 32 ||
                value == 127;
        }

        public static bool IsHighAscii(byte value)
        {
            return value >= 128;
        }

        public static bool IsNullByte(byte value)
        {
            return value == 0;
        }

        public static bool IsNonPrintableByte(byte value)
        {
            return !IsPrintableAscii(value);
        }

        public static bool IsWhitespaceByte(byte value)
        {
            return value == 32 ||
                (value >= 9 && value <= 13);
        }

        public static bool IsNumericByte(byte value)
        {
            return value >= 48 &&
                value <= 57;
        }

        public static bool IsAlphabeticByte(byte value)
        {
            return
                (value >= 65 && value <= 90) ||
                (value >= 97 && value <= 122);
        }

        public static bool IsPunctuationByte(byte value)
        {
            return IsPrintableAscii(value) &&
                !IsWhitespaceByte(value) &&
                !IsNumericByte(value) &&
                !IsAlphabeticByte(value);
        }

        public static char ToPrintableAscii(byte value)
        {
            return IsPrintableAscii(value)
                ? (char)value
                : '.';
        }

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

        public ByteClassification GetByteClassification(
            long offset)
        {
            return ClassifyByte(
                ReadByte(offset));
        }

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

        public byte[] BuildFindPattern(
            string text,
            ByteFindMode mode)
        {
            return BuildFindPatternCore(
                text,
                mode,
                AnsiCodePage);
        }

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

        public void ResetSearch()
        {
            lock (_stateLock)
            {
                ThrowIfDisposed();

                ResetSearchCore();
            }
        }

        private void ResetSearchCore()
        {
            _lastFindOffset = -1L;

            _lastPattern = null;

            unchecked
            {
                _searchGeneration++;
            }
        }

        public long Find(string text)
        {
            return Find(
                BuildFindPattern(text));
        }

        public long Find(
            string text,
            ByteFindMode mode)
        {
            return Find(
                text,
                mode,
                CancellationToken.None);
        }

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

        public long Find(byte[] pattern)
        {
            return ExecuteSearch(
                pattern,
                false,
                false,
                null,
                CancellationToken.None);
        }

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

        public long FindNext()
        {
            return FindNext(true);
        }

        public long FindNext(bool wrap)
        {
            return FindNext(
                wrap,
                CancellationToken.None);
        }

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

        public long FindNext(string text)
        {
            return ExecuteSearch(
                BuildFindPattern(text),
                true,
                true,
                null,
                CancellationToken.None);
        }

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

        public string DetectResourceType()
        {
            return ResourceType;
        }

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

        public string GetFileSignature()
        {
            return GetFileSignature(4);
        }

        public string GetFileSignature(int length)
        {
            return Encoding.ASCII.GetString(
                GetFileHeader(length));
        }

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

        public string DecodeText(Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetData());
        }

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

        public string DecodeText(
            ByteRange range,
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                ReadBytes(range));
        }

        public string DecodeSelectedText(
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetSelectedBytes());
        }

        public string DecodeVisibleText(
            Encoding encoding)
        {
            ValidateEncoding(encoding);

            return encoding.GetString(
                GetVisibleBytes());
        }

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

        public static Encoding GetDisplayEncoding(
            ByteDisplayMode mode)
        {
            return GetDisplayEncodingCore(
                mode,
                Encoding.Default.CodePage);
        }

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

        public string GetDisplayText()
        {
            return GetDisplayTextCore(0);
        }

        public string GetSelectedDisplayText()
        {
            return GetDisplayTextCore(1);
        }

        public string GetVisibleDisplayText()
        {
            return GetDisplayTextCore(2);
        }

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

        public string GetAsciiText()
        {
            return BuildAsciiTextCore(
                GetData());
        }

        public string GetSelectedAsciiText()
        {
            return BuildAsciiTextCore(
                GetSelectedBytes());
        }

        public string GetVisibleAsciiText()
        {
            return BuildAsciiTextCore(
                GetVisibleBytes());
        }

        public string BuildAsciiText(
            long startOffset,
            long length)
        {
            return BuildAsciiTextCore(
                ReadBytes(
                    startOffset,
                    length));
        }

        public static string BuildAsciiText(
            byte[] bytes)
        {
            return BuildAsciiTextCore(bytes);
        }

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

        public string GetHexString()
        {
            return BuildHexString(
                GetData(),
                " ");
        }

        public string GetHexString(string separator)
        {
            return BuildHexString(
                GetData(),
                separator);
        }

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

        public string GetSelectedHexString()
        {
            return BuildHexString(
                GetSelectedBytes(),
                " ");
        }

        public string GetVisibleHexString()
        {
            return BuildHexString(
                GetVisibleBytes(),
                " ");
        }

        public static string BuildHexString(
            byte[] bytes)
        {
            return BuildHexString(
                bytes,
                " ");
        }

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

        public string GetHexDump()
        {
            return GetHexDumpCore(0);
        }

        public string GetHexDump(
            long startOffset,
            long length)
        {
            return BuildHexDumpText(
                startOffset,
                length);
        }

        public string GetSelectedHexDump()
        {
            return GetHexDumpCore(1);
        }

        public string GetVisibleHexDump()
        {
            return GetHexDumpCore(2);
        }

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

        public void ExportHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                0,
                CancellationToken.None);
        }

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

        public void ExportVisibleHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                2,
                CancellationToken.None);
        }

        public void ExportSelectedHexDump(string path)
        {
            ExportHexDumpRange(
                path,
                1,
                CancellationToken.None);
        }

        public void ExportDump(string path)
        {
            ExportHexDump(path);
        }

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

        public void ExportVisibleDump(string path)
        {
            ExportVisibleHexDump(path);
        }

        public void ExportSelectedDump(string path)
        {
            ExportSelectedHexDump(path);
        }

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

        public void ExportBinary(string path)
        {
            ExportBinaryRange(
                path,
                0,
                CancellationToken.None);
        }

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

        public void ExportSelectedBinary(string path)
        {
            ExportBinaryRange(
                path,
                1,
                CancellationToken.None);
        }

        public void ExportVisibleBinary(string path)
        {
            ExportBinaryRange(
                path,
                2,
                CancellationToken.None);
        }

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

        public void ExportAscii(string path)
        {
            ExportAsciiRange(
                path,
                0,
                CancellationToken.None);
        }

        public void ExportSelectedAscii(string path)
        {
            ExportAsciiRange(
                path,
                1,
                CancellationToken.None);
        }

        public void ExportVisibleAscii(string path)
        {
            ExportAsciiRange(
                path,
                2,
                CancellationToken.None);
        }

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

        public string GetStatus()
        {
            return GetStatusText();
        }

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

        private static void ValidateEncoding(
            Encoding encoding)
        {
            if (encoding == null)
            {
                throw new ArgumentNullException(
                    "encoding");
            }
        }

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