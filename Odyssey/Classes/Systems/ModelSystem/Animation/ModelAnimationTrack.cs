// Odyssey SDK: ModelAnimationTrack.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    /// <summary>Provides model animation track functionality in the Odyssey.Classes.Systems.ModelSystem.Animation namespace.</summary>
    public sealed class ModelAnimationTrack
    {
        /// <summary>Stores the keys.</summary>
        private readonly List<ModelAnimationKeyframe> _keys;

        /// <summary>Gets the node index.</summary>
        public int NodeIndex { get; private set; }
        /// <summary>Gets the node name.</summary>
        public string NodeName { get; private set; }

        /// <summary>Gets the track type.</summary>
        public ModelAnimationTrackType TrackType
        {
            get;
            private set;
        }

        /// <summary>Initializes a new instance of <c>ModelAnimationTrack</c>.</summary>
        /// <param name="nodeIndex">The node index value.</param>
        /// <param name="nodeName">The node name value.</param>
        /// <param name="trackType">The track type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: nodeIndex; trackType.</exception>
        public ModelAnimationTrack(
            int nodeIndex,
            string nodeName,
            ModelAnimationTrackType trackType)
        {
            if (nodeIndex < 0)
                throw new ArgumentOutOfRangeException(
                    "nodeIndex");

            if (!Enum.IsDefined(
                typeof(ModelAnimationTrackType),
                trackType))
            {
                throw new ArgumentOutOfRangeException(
                    "trackType");
            }

            NodeIndex = nodeIndex;
            NodeName = nodeName ?? string.Empty;
            TrackType = trackType;

            _keys = new List<ModelAnimationKeyframe>();
        }

        /// <summary>Gets the keyframes.</summary>
        public ReadOnlyCollection<ModelAnimationKeyframe>
            Keyframes
        {
            get { return _keys.AsReadOnly(); }
        }

        /// <summary>Gets the keyframe count.</summary>
        public int KeyframeCount
        {
            get { return _keys.Count; }
        }

        /// <summary>Gets the duration.</summary>
        public double Duration
        {
            get
            {
                return _keys.Count == 0
                    ? 0.0
                    : _keys[_keys.Count - 1].Time;
            }
        }

        /// <summary>Gets the component count.</summary>
        public int ComponentCount
        {
            get
            {
                return TrackType ==
                    ModelAnimationTrackType.Rotation ? 4 : 3;
            }
        }

        /// <summary>Gets the gltf path.</summary>
        public string GLTFPath
        {
            get
            {
                switch (TrackType)
                {
                    case ModelAnimationTrackType.Translation:
                        return "translation";

                    case ModelAnimationTrackType.Rotation:
                        return "rotation";

                    case ModelAnimationTrackType.Scale:
                        return "scale";

                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        /// <summary>Adds keyframe.</summary>
        /// <param name="key">The key value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: key.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: Animation key times must increase..</exception>
        public void AddKeyframe(ModelAnimationKeyframe key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            if (_keys.Count > 0 &&
                key.Time <= _keys[_keys.Count - 1].Time)
            {
                throw new InvalidDataException(
                    "Animation key times must increase.");
            }

            if (TrackType == ModelAnimationTrackType.Rotation)
            {
                ModelQuaternion rotation =
                    key.GetQuaternion().Normalized();

                if (_keys.Count > 0)
                {
                    ModelQuaternion previous =
                        _keys[_keys.Count - 1].GetQuaternion();

                    if (ModelQuaternion.Dot(
                        previous, rotation) < 0.0)
                    {
                        rotation = new ModelQuaternion(
                            -rotation.X,
                            -rotation.Y,
                            -rotation.Z,
                            -rotation.W);
                    }
                }

                key = new ModelAnimationKeyframe(
                    key.Time, rotation);
            }

            _keys.Add(key);
        }

        /// <summary>Performs the evaluate operation.</summary>
        /// <param name="time">The time value.</param>
        /// <returns>The resulting <c>ModelVector4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: time.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The animation track has no keyframes..</exception>
        public ModelVector4 Evaluate(double time)
        {
            if (double.IsNaN(time) ||
                double.IsInfinity(time))
            {
                throw new ArgumentOutOfRangeException("time");
            }

            if (_keys.Count == 0)
                throw new InvalidOperationException(
                    "The animation track has no keyframes.");

            if (time <= _keys[0].Time)
                return _keys[0].Value;

            if (time >= Duration)
                return _keys[_keys.Count - 1].Value;

            int low = 0;
            int high = _keys.Count - 1;

            while (high - low > 1)
            {
                int middle = low + (high - low) / 2;

                if (_keys[middle].Time <= time)
                    low = middle;
                else
                    high = middle;
            }

            ModelAnimationKeyframe a = _keys[low];
            ModelAnimationKeyframe b = _keys[high];

            double amount =
                (time - a.Time) / (b.Time - a.Time);

            if (TrackType == ModelAnimationTrackType.Rotation)
            {
                ModelQuaternion rotation =
                    ModelQuaternion.Slerp(
                        a.GetQuaternion(),
                        b.GetQuaternion(),
                        amount);

                return new ModelVector4(
                    rotation.X,
                    rotation.Y,
                    rotation.Z,
                    rotation.W);
            }

            return ModelVector4.Lerp(
                a.Value,
                b.Value,
                amount);
        }

        /// <summary>Performs the evaluate vector3 operation.</summary>
        /// <param name="time">The time value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector3 EvaluateVector3(double time)
        {
            ModelVector4 value = Evaluate(time);

            return new ModelVector3(
                value.X,
                value.Y,
                value.Z);
        }

        /// <summary>Performs the evaluate quaternion operation.</summary>
        /// <param name="time">The time value.</param>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The track is not a rotation track..</exception>
        public ModelQuaternion EvaluateQuaternion(double time)
        {
            if (TrackType != ModelAnimationTrackType.Rotation)
                throw new InvalidOperationException(
                    "The track is not a rotation track.");

            ModelVector4 value = Evaluate(time);

            return new ModelQuaternion(
                value.X,
                value.Y,
                value.Z,
                value.W);
        }
    }
}