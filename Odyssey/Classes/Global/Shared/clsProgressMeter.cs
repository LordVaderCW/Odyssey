// Odyssey SDK: clsProgressMeter.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Globalization;

namespace Odyssey.Classes.Global.Shared
{
    /// <summary>Provides progress meter functionality in the Odyssey.Classes.Global.Shared namespace.</summary>
    public sealed class clsProgressMeter : IDisposable
    {
        #region Backing Fields

        /// <summary>Stores the sync root.</summary>
        private readonly object _syncRoot;
        /// <summary>Stores the stopwatch.</summary>
        private readonly Stopwatch _stopwatch;
        /// <summary>Stores the details.</summary>
        private readonly StringBuilder _details;
        /// <summary>Stores the cancellation.</summary>
        private readonly CancellationTokenSource _cancellation;

        /// <summary>Stores the minimum.</summary>
        private int _minimum;
        /// <summary>Stores the maximum.</summary>
        private int _maximum;
        /// <summary>Stores the progress.</summary>
        private int _progress;
        /// <summary>Stores the step amount.</summary>
        private int _stepAmount;

        /// <summary>Stores the allow cancel.</summary>
        private bool _allowCancel;
        /// <summary>Stores the cancel requested.</summary>
        private bool _cancelRequested;
        /// <summary>Stores the details visible.</summary>
        private bool _detailsVisible;
        /// <summary>Stores the completed.</summary>
        private bool _completed;
        /// <summary>Stores the disposed.</summary>
        private bool _disposed;

        /// <summary>Stores the operation title.</summary>
        private string _operationTitle;
        /// <summary>Stores the operation subtitle.</summary>
        private string _operationSubtitle;
        /// <summary>Stores the operation.</summary>
        private string _operation;
        /// <summary>Stores the message.</summary>
        private string _message;
        /// <summary>Stores the status.</summary>
        private string _status;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the progress changed.</summary>
        public event EventHandler ProgressChanged;
        /// <summary>Notifies subscribers about the cancel requested.</summary>
        public event EventHandler CancelRequested;
        /// <summary>Notifies subscribers about the operation completed.</summary>
        public event EventHandler OperationCompleted;
        /// <summary>Notifies subscribers about the details changed.</summary>
        public event EventHandler DetailsChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsProgressMeter</c>.</summary>
        public clsProgressMeter()
            : this(100)
        {
        }

        /// <summary>Initializes a new instance of <c>clsProgressMeter</c>.</summary>
        /// <param name="maximum">The maximum value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: maximum.</exception>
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

        /// <summary>Gets the cancel was requested.</summary>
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

        /// <summary>Gets or sets the allow cancel.</summary>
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

        /// <summary>Gets the cancellation token.</summary>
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

        /// <summary>Gets or sets the operation title.</summary>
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

        /// <summary>Gets or sets the operation subtitle.</summary>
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

        /// <summary>Gets or sets the operation.</summary>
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

        /// <summary>Gets or sets the message.</summary>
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

        /// <summary>Gets or sets the status.</summary>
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

        /// <summary>Gets the minimum.</summary>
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

        /// <summary>Gets or sets the maximum.</summary>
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

        /// <summary>Gets or sets the progress.</summary>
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

        /// <summary>Gets or sets the step amount.</summary>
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

        /// <summary>Gets the percent.</summary>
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

        /// <summary>Gets the elapsed.</summary>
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

        /// <summary>Gets the elapsed text.</summary>
        public string ElapsedText
        {
            get { return FormatTimeSpan(Elapsed); }
        }

        /// <summary>Gets the estimated remaining.</summary>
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

        /// <summary>Gets the details.</summary>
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

        /// <summary>Gets or sets the details visible.</summary>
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

        /// <summary>Gets whether the completed condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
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

        /// <summary>Sets the progress.</summary>
        public int progress
        {
            set { Progress = value; }
        }

        /// <summary>Sets the step amount.</summary>
        public int stepAmount
        {
            set { StepAmount = value; }
        }

        /// <summary>Sets the message.</summary>
        public string message
        {
            set { Message = value; }
        }

        /// <summary>Sets the status.</summary>
        public string status
        {
            set { Status = value; }
        }

        /// <summary>Sets the maxvalue.</summary>
        public int maxvalue
        {
            set { Maximum = Math.Max(1, value); }
        }

        #endregion

        #region Progress Management

        /// <summary>Sets range.</summary>
        /// <param name="minimum">The minimum value.</param>
        /// <param name="maximum">The maximum value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Maximum must be greater than minimum..</exception>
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

        /// <summary>Performs the step up operation.</summary>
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

        /// <summary>Performs the step up operation.</summary>
        public void stepUp()
        {
            StepUp();
        }

        /// <summary>Performs the increment operation.</summary>
        /// <param name="amount">The amount value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: amount.</exception>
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

        /// <summary>Performs the complete operation.</summary>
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

        /// <summary>Performs the request cancellation operation.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the throw if cancellation requested operation.</summary>
        /// <exception cref="OperationCanceledException">An explicit check fails: The operation was cancelled..</exception>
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

        /// <summary>Appends detail.</summary>
        /// <param name="text">The text value.</param>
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

        /// <summary>Clears details.</summary>
        public void ClearDetails()
        {
            lock (_syncRoot)
            {
                EnsureNotDisposed();
                _details.Length = 0;
            }

            RaiseDetailsChanged();
        }

        /// <summary>Shows details panel.</summary>
        public void ShowDetailsPanel()
        {
            DetailsVisible = true;
        }

        /// <summary>Performs the hide details panel operation.</summary>
        public void HideDetailsPanel()
        {
            DetailsVisible = false;
        }

        /// <summary>Appends detail internal.</summary>
        /// <param name="text">The text value.</param>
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

        /// <summary>Sets text value.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="prefix">The prefix value.</param>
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

        /// <summary>Formats time span.</summary>
        /// <param name="elapsed">The elapsed value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the raise progress changed operation.</summary>
        private void RaiseProgressChanged()
        {
            EventHandler handler = ProgressChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the raise details changed operation.</summary>
        private void RaiseDetailsChanged()
        {
            EventHandler handler = DetailsChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsProgressMeter.</exception>
        private void EnsureNotDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    "clsProgressMeter");
            }
        }

        /// <summary>Checks active.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The operation has already completed..</exception>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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