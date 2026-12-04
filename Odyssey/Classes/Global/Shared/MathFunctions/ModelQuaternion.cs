// Odyssey SDK: ModelQuaternion.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model quaternion functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelQuaternion
    {
        /// <summary>Stores the x.</summary>
        public double X;
        /// <summary>Stores the y.</summary>
        public double Y;
        /// <summary>Stores the z.</summary>
        public double Z;
        /// <summary>Stores the w.</summary>
        public double W;

        /// <summary>Initializes a new instance of <c>ModelQuaternion</c>.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <param name="w">The w value.</param>
        public ModelQuaternion(
            double x,
            double y,
            double z,
            double w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        /// <summary>Gets the identity.</summary>
        public static ModelQuaternion Identity
        {
            get
            {
                return new ModelQuaternion(0, 0, 0, 1);
            }
        }

        /// <summary>Gets the length squared.</summary>
        public double LengthSquared
        {
            get
            {
                return X * X + Y * Y + Z * Z + W * W;
            }
        }

        /// <summary>Gets the length.</summary>
        public double Length
        {
            get { return System.Math.Sqrt(LengthSquared); }
        }

        /// <summary>Performs the normalized operation.</summary>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Cannot normalize an invalid quaternion..</exception>
        public ModelQuaternion Normalized()
        {
            double length = Length;

            if (length == 0.0 ||
                double.IsNaN(length) ||
                double.IsInfinity(length))
            {
                throw new InvalidOperationException(
                    "Cannot normalize an invalid quaternion.");
            }

            return new ModelQuaternion(
                X / length,
                Y / length,
                Z / length,
                W / length);
        }

        /// <summary>Performs the conjugate operation.</summary>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelQuaternion Conjugate()
        {
            return new ModelQuaternion(-X, -Y, -Z, W);
        }

        /// <summary>Performs the inverse operation.</summary>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Quaternion is not invertible..</exception>
        public ModelQuaternion Inverse()
        {
            double lengthSquared = LengthSquared;

            if (lengthSquared == 0.0)
                throw new InvalidOperationException(
                    "Quaternion is not invertible.");

            return new ModelQuaternion(
                -X / lengthSquared,
                -Y / lengthSquared,
                -Z / lengthSquared,
                W / lengthSquared);
        }

        /// <summary>Performs the from axis angle operation.</summary>
        /// <param name="axis">The axis value.</param>
        /// <param name="radians">The radians value.</param>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid axis-angle rotation.; Rotation axis cannot be zero..</exception>
        public static ModelQuaternion FromAxisAngle(
            ModelVector3 axis,
            double radians)
        {
            if (!axis.IsFinite ||
                double.IsNaN(radians) ||
                double.IsInfinity(radians))
            {
                throw new ArgumentException(
                    "Invalid axis-angle rotation.");
            }

            double length = axis.Length;

            if (length == 0.0)
            {
                if (radians == 0.0)
                    return Identity;

                throw new ArgumentException(
                    "Rotation axis cannot be zero.");
            }

            double halfAngle = radians * 0.5;
            double factor = System.Math.Sin(halfAngle) / length;

            return new ModelQuaternion(
                axis.X * factor,
                axis.Y * factor,
                axis.Z * factor,
                System.Math.Cos(halfAngle));
        }

        /// <summary>Performs the dot operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W</c>.</returns>
        public static double Dot(
            ModelQuaternion a,
            ModelQuaternion b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z +
                   a.W * b.W;
        }

        /// <summary>Performs the slerp operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="amount">The amount value.</param>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelQuaternion Slerp(
            ModelQuaternion a,
            ModelQuaternion b,
            double amount)
        {
            a = a.Normalized();
            b = b.Normalized();

            double dot = Dot(a, b);

            if (dot < 0.0)
            {
                b = new ModelQuaternion(
                    -b.X, -b.Y, -b.Z, -b.W);

                dot = -dot;
            }

            dot = System.Math.Max(
                -1.0, System.Math.Min(1.0, dot));

            if (dot > 0.9995)
            {
                return new ModelQuaternion(
                    a.X + (b.X - a.X) * amount,
                    a.Y + (b.Y - a.Y) * amount,
                    a.Z + (b.Z - a.Z) * amount,
                    a.W + (b.W - a.W) * amount)
                    .Normalized();
            }

            double angle = System.Math.Acos(dot);
            double sinAngle = System.Math.Sin(angle);

            double weightA =
                System.Math.Sin((1.0 - amount) * angle) /
                sinAngle;

            double weightB =
                System.Math.Sin(amount * angle) /
                sinAngle;

            return new ModelQuaternion(
                a.X * weightA + b.X * weightB,
                a.Y * weightA + b.Y * weightB,
                a.Z * weightA + b.Z * weightB,
                a.W * weightA + b.W * weightB)
                .Normalized();
        }

        /// <summary>Performs the rotate operation.</summary>
        /// <param name="vector">The vector value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector3 Rotate(ModelVector3 vector)
        {
            ModelQuaternion rotation = Normalized();

            ModelQuaternion value = new ModelQuaternion(
                vector.X, vector.Y, vector.Z, 0.0);

            ModelQuaternion result =
                rotation * value * rotation.Conjugate();

            return new ModelVector3(
                result.X, result.Y, result.Z);
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>new double[] { X, Y, Z, W }</c>.</returns>
        public double[] ToArray()
        {
            return new double[] { X, Y, Z, W };
        }

        /// <summary>Applies the <c>*</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelQuaternion</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelQuaternion operator *(
            ModelQuaternion a,
            ModelQuaternion b)
        {
            return new ModelQuaternion(
                a.W * b.X + a.X * b.W +
                a.Y * b.Z - a.Z * b.Y,

                a.W * b.Y - a.X * b.Z +
                a.Y * b.W + a.Z * b.X,

                a.W * b.Z + a.X * b.Y -
                a.Y * b.X + a.Z * b.W,

                a.W * b.W - a.X * b.X -
                a.Y * b.Y - a.Z * b.Z);
        }
    }
}