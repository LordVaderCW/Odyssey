// Odyssey SDK: ModelAnimationController.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    /// <summary>Provides model animation controller functionality in the Odyssey.Classes.Systems.ModelSystem.Animation namespace.</summary>
    public sealed class ModelAnimationController
    {
        /// <summary>Stores the document.</summary>
        private readonly ModelDocument _document;

        /// <summary>Stores the clip.</summary>
        private ModelAnimationClip _clip;

        /// <summary>Stores the position.</summary>
        private double _position;
        /// <summary>Stores the speed.</summary>
        private double _speed = 1.0;

        /// <summary>Stores the playing.</summary>
        private bool _playing;
        /// <summary>Stores the loop.</summary>
        private bool _loop;

        /// <summary>Notifies subscribers about the playback changed.</summary>
        public event Action<string, bool> PlaybackChanged;

        /// <summary>Initializes a new instance of <c>ModelAnimationController</c>.</summary>
        /// <param name="document">The document value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: document.</exception>
        public ModelAnimationController(ModelDocument document)
        {
            if (document == null)
                throw new ArgumentNullException("document");

            _document = document;
        }

        /// <summary>Gets the document.</summary>
        public ModelDocument Document
        {
            get { return _document; }
        }

        /// <summary>Gets the current clip.</summary>
        public ModelAnimationClip CurrentClip
        {
            get { return _clip; }
        }

        /// <summary>Gets whether this object has clip.</summary>
        public bool HasClip
        {
            get { return _clip != null; }
        }

        /// <summary>Gets whether the playing condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaying
        {
            get { return _playing; }
        }

        /// <summary>Gets the position.</summary>
        public double Position
        {
            get { return _position; }
        }

        /// <summary>Gets the duration.</summary>
        public double Duration
        {
            get
            {
                return _clip == null ? 0.0 : _clip.Duration;
            }
        }

        /// <summary>Gets the normalized position.</summary>
        public double NormalizedPosition
        {
            get
            {
                return Duration <= 0.0
                    ? 0.0
                    : Position / Duration;
            }
        }

        /// <summary>Gets or sets the playback speed.</summary>
        public double PlaybackSpeed
        {
            get { return _speed; }

            set
            {
                if (value <= 0.0 ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _speed = value;
            }
        }

        /// <summary>Gets or sets the loop.</summary>
        public bool Loop
        {
            get { return _loop; }
            set { _loop = value; }
        }

        /// <summary>Selects clip.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void SelectClip(int index)
        {
            if (index < 0 ||
                index >= _document.Animations.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            _clip = _document.Animations[index];
            _position = 0.0;
            _playing = false;

            RaisePlaybackChanged("select");
        }

        /// <summary>Selects clip.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: name.</exception>
        public void SelectClip(string name)
        {
            ModelAnimationClip clip =
                _document.FindAnimation(name);

            if (clip == null)
                throw new ArgumentException(
                    "Animation not found: " + name, "name");

            SelectClip(_document.Animations.IndexOf(clip));
        }

        /// <summary>Performs the play operation.</summary>
        public void Play()
        {
            EnsureClip();

            if (_playing)
                return;

            if (Duration <= 0.0)
                return;

            if (_position >= Duration)
                _position = 0.0;

            _playing = true;

            RaisePlaybackChanged("toggle");
        }

        /// <summary>Performs the pause operation.</summary>
        public void Pause()
        {
            if (!_playing)
                return;

            _playing = false;

            RaisePlaybackChanged("toggle");
        }

        /// <summary>Performs the toggle playback operation.</summary>
        public void TogglePlayback()
        {
            if (_playing)
                Pause();
            else
                Play();
        }

        /// <summary>Stops the current object.</summary>
        public void Stop()
        {
            _playing = false;
            _position = 0.0;

            RaisePlaybackChanged("stop");
        }

        /// <summary>Clears clip.</summary>
        public void ClearClip()
        {
            _clip = null;
            _playing = false;
            _position = 0.0;

            RaisePlaybackChanged("stop");
        }

        /// <summary>Performs the seek operation.</summary>
        /// <param name="seconds">The seconds value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: seconds.</exception>
        public void Seek(double seconds)
        {
            EnsureClip();

            if (double.IsNaN(seconds) ||
                double.IsInfinity(seconds))
            {
                throw new ArgumentOutOfRangeException(
                    "seconds");
            }

            _position = System.Math.Max(
                0.0,
                System.Math.Min(Duration, seconds));

            RaisePlaybackChanged("seek");
        }

        /// <summary>Performs the seek normalized operation.</summary>
        /// <param name="amount">The amount value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: amount.</exception>
        public void SeekNormalized(double amount)
        {
            if (amount < 0.0 || amount > 1.0 ||
                double.IsNaN(amount))
            {
                throw new ArgumentOutOfRangeException(
                    "amount");
            }

            Seek(Duration * amount);
        }

        /// <summary>Updates the current object.</summary>
        /// <param name="elapsedSeconds">The elapsed seconds value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: elapsedSeconds.</exception>
        public void Update(double elapsedSeconds)
        {
            if (elapsedSeconds < 0.0 ||
                double.IsNaN(elapsedSeconds) ||
                double.IsInfinity(elapsedSeconds))
            {
                throw new ArgumentOutOfRangeException(
                    "elapsedSeconds");
            }

            if (!_playing || _clip == null)
                return;

            double next =
                _position + elapsedSeconds * _speed;

            if (double.IsInfinity(next))
                throw new ArgumentOutOfRangeException(
                    "elapsedSeconds");

            if (next >= Duration)
            {
                if (_loop && Duration > 0.0)
                {
                    _position = next % Duration;

                    RaisePlaybackChanged("loop");
                }
                else
                {
                    _position = Duration;
                    _playing = false;

                    RaisePlaybackChanged("finished");
                }
            }
            else
            {
                _position = next;
            }
        }

        /// <summary>Performs the evaluate local transform operation.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The resulting <c>ModelTransform</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: nodeIndex.</exception>
        public ModelTransform EvaluateLocalTransform(
            int nodeIndex)
        {
            if (nodeIndex < 0 ||
                nodeIndex >= _document.Nodes.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "nodeIndex");
            }

            ModelTransform result =
                _document.Nodes[nodeIndex].LocalTransform;

            if (_clip == null)
                return result;

            ModelAnimationTrack translation =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Translation);

            ModelAnimationTrack rotation =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Rotation);

            ModelAnimationTrack scale =
                _clip.FindTrack(
                    nodeIndex,
                    ModelAnimationTrackType.Scale);

            if (translation != null)
                result.Position =
                    translation.EvaluateVector3(_position);

            if (rotation != null)
                result.Rotation =
                    rotation.EvaluateQuaternion(_position);

            if (scale != null)
                result.Scale =
                    scale.EvaluateVector3(_position);

            return result;
        }

        /// <summary>Performs the evaluate world matrix operation.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public ModelMatrix4x4 EvaluateWorldMatrix(int nodeIndex)
        {
            _document.ValidateHierarchy(nodeIndex);

            ModelMatrix4x4 result =
                ModelMatrix4x4.Identity;

            int current = nodeIndex;

            while (current >= 0)
            {
                result =
                    EvaluateLocalTransform(current).ToMatrix() *
                    result;

                current =
                    _document.Nodes[current].ParentIndex;
            }

            return result;
        }

        /// <summary>Performs the evaluate pose operation.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public ModelMatrix4x4[] EvaluatePose()
        {
            ModelMatrix4x4[] result =
                new ModelMatrix4x4[_document.NodeCount];

            for (int i = 0; i < result.Length; i++)
                result[i] = EvaluateWorldMatrix(i);

            return result;
        }

        /// <summary>Checks clip.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No animation clip is selected..</exception>
        private void EnsureClip()
        {
            if (_clip == null)
                throw new InvalidOperationException(
                    "No animation clip is selected.");
        }

        /// <summary>Performs the raise playback changed operation.</summary>
        /// <param name="reason">The reason value.</param>
        private void RaisePlaybackChanged(string reason)
        {
            Action<string, bool> handler = PlaybackChanged;

            if (handler != null)
                handler(reason, _playing);
        }
    }
}