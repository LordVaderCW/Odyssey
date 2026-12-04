using System;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Globalization;

namespace Odyssey.Classes.Global.Shared
{
    public sealed class clsProgressMeter : IDisposable
    {
        #region Backing Fields

        private readonly object _syncRoot;
        private readonly Stopwatch _stopwatch;
        private readonly StringBuilder _details;
        private readonly CancellationTokenSource _cancellation;

        private int _minimum;
        private int _maximum;
        private int _progress;
        private int _stepAmount;

        private bool _allowCancel;
        private bool _cancelRequested;
        private bool _detailsVisible;
        private bool _completed;
        private bool _disposed;

        private string _operationTitle;
        private string _operationSubtitle;
        private string _operation;
        private string _message;
        private string _status;

        #endregion

        #region Events

        public event EventHandler ProgressChanged;
        public event EventHandler CancelRequested;
        public event EventHandler OperationCompleted;
        public event EventHandler DetailsChanged;

        #endregion

        #region Constructors

        public clsProgressMeter()
            : this(100)
        {
        }

        public clsProgressMeter(int maximum)
        {
            if (maximum < 1)
            {
                throw new ArgumentOutOfRangeException(
                    "maximum");
            }

            _syncRoot = new object();
            _details = new StringBuilder();
            _cancellation = new CancellationTokenSource();

            _minimum = 0;
            _maximum = maximum;
            _progress = 0;
            _stepAmount = 1;

            _allowCancel = true;
            _detailsVisible = true;

            _operationTitle = String.Empty;
            _operationSubtitle = String.Empty;
            _operation = String.Empty;
            _message = String.Empty;
            _status = String.Empty;

            _stopwatch = Stopwatch.StartNew();
        }

        #endregion

        #region Public Properties

        public bool CancelWasRequested
        {
            get
            {
                lock (_syncRoot)
                {
                    return _cancelRequested;
                }
            }
        }

        public bool AllowCancel
        {
            get
            {
                lock (_syncRoot)
                {
                    return _allowCancel &&
                           !_cancelRequested &&
                           !_completed &&
                           !_disposed;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureActive();
                    _allowCancel = value;
                }

                RaiseProgressChanged();
            }
        }

        public CancellationToken CancellationToken
        {
            get
            {
                lock (_syncRoot)
                {
                    EnsureNotDisposed();
                    return _cancellation.Token;
                }
            }
        }

        public string OperationTitle
        {
            get
            {
                lock (_syncRoot)
                {
                    return _operationTitle;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureActive();

                    _operationTitle =
                        value ?? String.Empty;
                }

                RaiseProgressChanged();
            }
        }

        public string OperationSubtitle
        {
            get
            {
                lock (_syncRoot)
                {
                    return _operationSubtitle;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureActive();

                    _operationSubtitle =
                        value ?? String.Empty;
                }

                RaiseProgressChanged();
            }
        }

        public string Operation
        {
            get
            {
                lock (_syncRoot)
                {
                    return _operation;
                }
            }

            set
            {
                SetTextValue(
                    ref _operation,
                    value,
                    "Operation");
            }
        }

        public string Message
        {
            get
            {
                lock (_syncRoot)
                {
                    return _message;
                }
            }

            set
            {
                SetTextValue(
                    ref _message,
                    value,
                    "Message");
            }
        }

        public string Status
        {
            get
            {
                lock (_syncRoot)
                {
                    return _status;
                }
            }

            set
            {
                SetTextValue(
                    ref _status,
                    value,
                    "Status");
            }
        }

        public int Minimum
        {
            get
            {
                lock (_syncRoot)
                {
                    return _minimum;
                }
            }
        }

        public int Maximum
        {
            get
            {
                lock (_syncRoot)
                {
                    return _maximum;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureActive();

                    if (value <= _minimum)
                    {
                        throw new ArgumentOutOfRangeException(
                            "value");
                    }

                    _maximum = value;

                    if (_progress > _maximum)
                    {
                        _progress = _maximum;
                    }
                }

                RaiseProgressChanged();
            }
        }

        public int Progress
        {
            get
            {
                lock (_syncRoot)
                {
                    return _progress;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureActive();

                    _progress = Math.Max(
                        _minimum,
                        Math.Min(_maximum, value));
                }

                RaiseProgressChanged();
            }
        }

        public int StepAmount
        {
            get
            {
                lock (_syncRoot)
                {
                    return _stepAmount;
                }
            }

            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                lock (_syncRoot)
                {
                    EnsureActive();
                    _stepAmount = value;
                }
            }
        }

        public int Percent
        {
            get
            {
                lock (_syncRoot)
                {
                    double range =
                        (double)_maximum - _minimum;

                    if (range <= 0.0)
                    {
                        return 0;
                    }

                    double completed =
                        (double)_progress - _minimum;

                    return (int)Math.Round(
                        completed / range * 100.0);
                }
            }
        }

        public TimeSpan Elapsed
        {
            get
            {
                lock (_syncRoot)
                {
                    return _stopwatch.Elapsed;
                }
            }
        }

        public string ElapsedText
        {
            get { return FormatTimeSpan(Elapsed); }
        }

        public TimeSpan? EstimatedRemaining
        {
            get
            {
                lock (_syncRoot)
                {
                    double completed =
                        (double)_progress - _minimum;

                    double total =
                        (double)_maximum - _minimum;

                    if (_completed ||
                        completed >= total)
                    {
                        return TimeSpan.Zero;
                    }

                    if (completed <= 0.0 ||
                        _cancelRequested)
                    {
                        return null;
                    }

                    double seconds =
                        _stopwatch.Elapsed.TotalSeconds *
                        ((total - completed) / completed);

                    if (seconds >= TimeSpan.MaxValue.TotalSeconds)
                    {
                        return null;
                    }

                    return TimeSpan.FromSeconds(seconds);
                }
            }
        }

        public string Details
        {
            get
            {
                lock (_syncRoot)
                {
                    return _details.ToString();
                }
            }
        }

        public bool DetailsVisible
        {
            get
            {
                lock (_syncRoot)
                {
                    return _detailsVisible;
                }
            }

            set
            {
                lock (_syncRoot)
                {
                    EnsureNotDisposed();
                    _detailsVisible = value;
                }

                RaiseProgressChanged();
            }
        }

        public bool IsCompleted
        {
            get
            {
                lock (_syncRoot)
                {
                    return _completed;
                }
            }
        }

        public bool IsDisposed
        {
            get
            {
                lock (_syncRoot)
                {
                    return _disposed;
                }
            }
        }

        #endregion

        #region Legacy Compatibility Properties

        public int progress
        {
            set { Progress = value; }
        }

        public int stepAmount
        {
            set { StepAmount = value; }
        }

        public string message
        {
            set { Message = value; }
        }

        public string status
        {
            set { Status = value; }
        }

        public int maxvalue
        {
            set { Maximum = Math.Max(1, value); }
        }

        #endregion

        #region Progress Management

        public void SetRange(int minimum, int maximum)
        {
            if (maximum <= minimum)
            {
                throw new ArgumentException(
                    "Maximum must be greater than minimum.");
            }

            lock (_syncRoot)
            {
                EnsureActive();

                _minimum = minimum;
                _maximum = maximum;

                _progress = Math.Max(
                    _minimum,
                    Math.Min(_maximum, _progress));
            }

            RaiseProgressChanged();
        }

        public void StepUp()
        {
            lock (_syncRoot)
            {
                EnsureActive();

                long nextValue =
                    (long)_progress + _stepAmount;

                _progress = (int)Math.Min(
                    (long)_maximum,
                    nextValue);
            }

            RaiseProgressChanged();
        }

        public void stepUp()
        {
            StepUp();
        }

        public void Increment(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "amount");
            }

            lock (_syncRoot)
            {
                EnsureActive();

                long nextValue =
                    (long)_progress + amount;

                _progress = (int)Math.Min(
                    (long)_maximum,
                    nextValue);
            }

            RaiseProgressChanged();
        }

        public void Complete()
        {
            lock (_syncRoot)
            {
                EnsureNotDisposed();

                if (_completed)
                {
                    return;
                }

                if (!_cancelRequested)
                {
                    _progress = _maximum;
                    _status = "Completed";
                }
                else
                {
                    _status = "Cancelled";
                }

                _completed = true;
                _allowCancel = false;

                _stopwatch.Stop();

                AppendDetailInternal(_status);
            }

            RaiseDetailsChanged();
            RaiseProgressChanged();

            EventHandler handler = OperationCompleted;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Cancellation

        public bool RequestCancellation()
        {
            lock (_syncRoot)
            {
                EnsureNotDisposed();

                if (!_allowCancel ||
                    _cancelRequested ||
                    _completed)
                {
                    return false;
                }

                _cancelRequested = true;
                _allowCancel = false;

                _operation = "Cancellation requested...";

                AppendDetailInternal(
                    "Cancellation requested by user.");
            }

            _cancellation.Cancel();

            RaiseDetailsChanged();
            RaiseProgressChanged();

            EventHandler handler = CancelRequested;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }

            return true;
        }

        public void ThrowIfCancellationRequested()
        {
            if (CancelWasRequested)
            {
                throw new OperationCanceledException(
                    "The operation was cancelled.");
            }
        }

        #endregion

        #region Detail Logging

        public void AppendDetail(string text)
        {
            lock (_syncRoot)
            {
                EnsureNotDisposed();

                AppendDetailInternal(
                    text ?? String.Empty);
            }

            RaiseDetailsChanged();
        }

        public void ClearDetails()
        {
            lock (_syncRoot)
            {
                EnsureNotDisposed();
                _details.Length = 0;
            }

            RaiseDetailsChanged();
        }

        public void ShowDetailsPanel()
        {
            DetailsVisible = true;
        }

        public void HideDetailsPanel()
        {
            DetailsVisible = false;
        }

        private void AppendDetailInternal(string text)
        {
            if (_details.Length > 0)
            {
                _details.AppendLine();
            }

            _details.Append("[");
            _details.Append(
                DateTime.Now.ToString(
                    "HH:mm:ss",
                    CultureInfo.InvariantCulture));

            _details.Append("] ");
            _details.Append(text);
        }

        private void SetTextValue(
            ref string field,
            string value,
            string prefix)
        {
            bool detailAdded;

            lock (_syncRoot)
            {
                EnsureActive();

                field = value ?? String.Empty;
                detailAdded = field.Length > 0;

                if (detailAdded)
                {
                    AppendDetailInternal(
                        prefix + ": " + field);
                }
            }

            if (detailAdded)
            {
                RaiseDetailsChanged();
            }

            RaiseProgressChanged();
        }

        #endregion

        #region Internal Methods

        private static string FormatTimeSpan(TimeSpan elapsed)
        {
            long hours = (long)elapsed.TotalHours;

            if (hours > 0)
            {
                return String.Format(
                    CultureInfo.InvariantCulture,
                    "{0:00}:{1:00}:{2:00}",
                    hours,
                    elapsed.Minutes,
                    elapsed.Seconds);
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "{0:00}:{1:00}",
                elapsed.Minutes,
                elapsed.Seconds);
        }

        private void RaiseProgressChanged()
        {
            EventHandler handler = ProgressChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void RaiseDetailsChanged()
        {
            EventHandler handler = DetailsChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    "clsProgressMeter");
            }
        }

        private void EnsureActive()
        {
            EnsureNotDisposed();

            if (_completed)
            {
                throw new InvalidOperationException(
                    "The operation has already completed.");
            }
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            lock (_syncRoot)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
                _allowCancel = false;

                _stopwatch.Stop();
                _cancellation.Dispose();
            }

            ProgressChanged = null;
            CancelRequested = null;
            OperationCompleted = null;
            DetailsChanged = null;
        }

        #endregion
    }
}