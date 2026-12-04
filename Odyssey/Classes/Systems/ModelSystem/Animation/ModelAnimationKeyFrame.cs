// Odyssey SDK: ModelAnimationKeyFrame.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    /// <summary>Provides model animation keyframe functionality in the Odyssey.Classes.Systems.ModelSystem.Animation namespace.</summary>
    public sealed class ModelAnimationKeyframe
    {
        /// <summary>Gets the time.</summary>
        public double Time { get; private set; }

        /// <summary>Gets the value.</summary>
        public ModelVector4 Value { get; private set; }

        /// <summary>Initializes a new instance of <c>ModelAnimationKeyframe</c>.</summary>
        /// <param name="time">The time value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: time.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid keyframe value..</exception>
        public ModelAnimationKeyframe(
            double time,
            ModelVector4 value)
        {
            if (time < 0.0 ||
                double.IsNaN(time) ||
                double.IsInfinity(time))
            {
                throw new ArgumentOutOfRangeException("time");
            }

            double[] components = value.ToArray();

            foreach (double component in components)
            {
                if (double.IsNaN(component) ||
                    double.IsInfinity(component))
                {
                    throw new ArgumentException(
                        "Invalid keyframe value.", "value");
                }
            }

            Time = time;
            Value = value;
        }

        /// <summary>Initializes a new instance of <c>ModelAnimationKeyframe</c>.</summary>
        /// <param name="time">The time value.</param>
        /// <param name="value">The value value.</param>
        public ModelAnimationKeyframe(
            double time,
            ModelVector3 value)
            : this(
                time,
                new ModelVector4(
                    value.X,
                    value.Y,
                    value.Z,
                    0.0))
        {
        }

        /// <summary>Initializes a new instance of <c>ModelAnimationKeyframe</c>.</summary>
        /// <param name="time">The time value.</param>
        /// <param name="value">The value value.</param>
        public ModelAnimationKeyframe(
            double time,
            ModelQuaternion value)
            : this(
                time,
                new ModelVector4(
                    value.X,
                    value.Y,
                    value.Z,
                    value.W))
        {
        }

        /// <summary>Gets vector3.</summary>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector3 GetVector3()
        {
            return new ModelVector3(
                Value.X,
                Value.Y,
                Value.Z);
        }

        /// <summary>Gets quaternion.</summary>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelQuaternion GetQuaternion()
        {
            return new ModelQuaternion(
                Value.X,
                Value.Y,
                Value.Z,
                Value.W);
        }
    }
}