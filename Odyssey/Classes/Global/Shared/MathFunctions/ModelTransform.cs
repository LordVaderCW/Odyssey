// Odyssey SDK: ModelTransform.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model transform functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelTransform
    {
        /// <summary>Stores the position.</summary>
        public ModelVector3 Position;
        /// <summary>Stores the rotation.</summary>
        public ModelQuaternion Rotation;
        /// <summary>Stores the scale.</summary>
        public ModelVector3 Scale;

        /// <summary>Initializes a new instance of <c>ModelTransform</c>.</summary>
        /// <param name="position">The position value.</param>
        /// <param name="rotation">The rotation value.</param>
        /// <param name="scale">The scale value.</param>
        public ModelTransform(
            ModelVector3 position,
            ModelQuaternion rotation,
            ModelVector3 scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }

        /// <summary>Initializes a new instance of <c>ModelTransform</c>.</summary>
        /// <param name="position">The position value.</param>
        /// <param name="rotation">The rotation value.</param>
        /// <param name="uniformScale">The uniform scale value.</param>
        public ModelTransform(
            ModelVector3 position,
            ModelQuaternion rotation,
            double uniformScale)
        {
            Position = position;
            Rotation = rotation;

            Scale = new ModelVector3(
                uniformScale,
                uniformScale,
                uniformScale);
        }

        /// <summary>Gets the identity.</summary>
        public static ModelTransform Identity
        {
            get
            {
                return new ModelTransform(
                    ModelVector3.Zero,
                    ModelQuaternion.Identity,
                    ModelVector3.One);
            }
        }

        /// <summary>Performs the to matrix operation.</summary>
        /// <returns>The value of <c>ModelMatrix4x4.CreateTransform( Position, Rotation, Scale)</c>.</returns>
        public ModelMatrix4x4 ToMatrix()
        {
            return ModelMatrix4x4.CreateTransform(
                Position,
                Rotation,
                Scale);
        }

        /// <summary>Performs the transform point operation.</summary>
        /// <param name="point">The point value.</param>
        /// <returns>The value of <c>ToMatrix().TransformPoint(point)</c>.</returns>
        public ModelVector3 TransformPoint(
            ModelVector3 point)
        {
            return ToMatrix().TransformPoint(point);
        }

        /// <summary>Performs the transform direction operation.</summary>
        /// <param name="direction">The direction value.</param>
        /// <returns>The value of <c>ToMatrix().TransformDirection(direction)</c>.</returns>
        public ModelVector3 TransformDirection(
            ModelVector3 direction)
        {
            return ToMatrix().TransformDirection(direction);
        }

        /// <summary>Performs the interpolate operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="amount">The amount value.</param>
        /// <returns>The resulting <c>ModelTransform</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelTransform Interpolate(
            ModelTransform a,
            ModelTransform b,
            double amount)
        {
            return new ModelTransform(
                ModelVector3.Lerp(
                    a.Position, b.Position, amount),

                ModelQuaternion.Slerp(
                    a.Rotation, b.Rotation, amount),

                ModelVector3.Lerp(
                    a.Scale, b.Scale, amount));
        }

        /// <summary>Combines the current object.</summary>
        /// <param name="parent">The parent value.</param>
        /// <param name="child">The child value.</param>
        /// <returns>The value of <c>parent.ToMatrix() * child.ToMatrix()</c>.</returns>
        public static ModelMatrix4x4 Combine(
            ModelTransform parent,
            ModelTransform child)
        {
            return parent.ToMatrix() * child.ToMatrix();
        }
    }
}