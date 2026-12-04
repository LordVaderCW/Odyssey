// Odyssey SDK: ModelVector3.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model vector3 functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelVector3
    {
        /// <summary>Stores the x.</summary>
        public double X;
        /// <summary>Stores the y.</summary>
        public double Y;
        /// <summary>Stores the z.</summary>
        public double Z;

        /// <summary>Initializes a new instance of <c>ModelVector3</c>.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public ModelVector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>Gets the zero.</summary>
        public static ModelVector3 Zero
        {
            get { return new ModelVector3(0, 0, 0); }
        }

        /// <summary>Gets the one.</summary>
        public static ModelVector3 One
        {
            get { return new ModelVector3(1, 1, 1); }
        }

        /// <summary>Gets the unit x.</summary>
        public static ModelVector3 UnitX
        {
            get { return new ModelVector3(1, 0, 0); }
        }

        /// <summary>Gets the unit y.</summary>
        public static ModelVector3 UnitY
        {
            get { return new ModelVector3(0, 1, 0); }
        }

        /// <summary>Gets the unit z.</summary>
        public static ModelVector3 UnitZ
        {
            get { return new ModelVector3(0, 0, 1); }
        }

        /// <summary>Gets the length squared.</summary>
        public double LengthSquared
        {
            get { return X * X + Y * Y + Z * Z; }
        }

        /// <summary>Gets the length.</summary>
        public double Length
        {
            get { return System.Math.Sqrt(LengthSquared); }
        }

        /// <summary>Gets whether the finite condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsFinite
        {
            get
            {
                return !double.IsNaN(X) &&
                       !double.IsInfinity(X) &&
                       !double.IsNaN(Y) &&
                       !double.IsInfinity(Y) &&
                       !double.IsNaN(Z) &&
                       !double.IsInfinity(Z);
            }
        }

        /// <summary>Performs the normalized operation.</summary>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector3 Normalized()
        {
            double length = Length;

            if (length == 0.0)
                return Zero;

            return this / length;
        }

        /// <summary>Performs the dot operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>a.X * b.X + a.Y * b.Y + a.Z * b.Z</c>.</returns>
        public static double Dot(
            ModelVector3 a,
            ModelVector3 b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z;
        }

        /// <summary>Performs the cross operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 Cross(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X);
        }

        /// <summary>Performs the distance operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>(a - b).Length</c>.</returns>
        public static double Distance(
            ModelVector3 a,
            ModelVector3 b)
        {
            return (a - b).Length;
        }

        /// <summary>Performs the lerp operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="amount">The amount value.</param>
        /// <returns>The value of <c>a + (b - a) * amount</c>.</returns>
        public static ModelVector3 Lerp(
            ModelVector3 a,
            ModelVector3 b,
            double amount)
        {
            return a + (b - a) * amount;
        }

        /// <summary>Performs the min operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 Min(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                System.Math.Min(a.X, b.X),
                System.Math.Min(a.Y, b.Y),
                System.Math.Min(a.Z, b.Z));
        }

        /// <summary>Performs the max operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 Max(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                System.Math.Max(a.X, b.X),
                System.Math.Max(a.Y, b.Y),
                System.Math.Max(a.Z, b.Z));
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>new double[] { X, Y, Z }</c>.</returns>
        public double[] ToArray()
        {
            return new double[] { X, Y, Z };
        }

        /// <summary>Applies the <c>+</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 operator +(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.X + b.X,
                a.Y + b.Y,
                a.Z + b.Z);
        }

        /// <summary>Applies the <c>-</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 operator -(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.X - b.X,
                a.Y - b.Y,
                a.Z - b.Z);
        }

        /// <summary>Applies the <c>-</c> operator to the supplied operands.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 operator -(
            ModelVector3 value)
        {
            return new ModelVector3(
                -value.X, -value.Y, -value.Z);
        }

        /// <summary>Applies the <c>*</c> operator to the supplied operands.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="scalar">The scalar value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector3 operator *(
            ModelVector3 value,
            double scalar)
        {
            return new ModelVector3(
                value.X * scalar,
                value.Y * scalar,
                value.Z * scalar);
        }

        /// <summary>Applies the <c>/</c> operator to the supplied operands.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="scalar">The scalar value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="DivideByZeroException">An explicit validation or operation check in this member fails.</exception>
        public static ModelVector3 operator /(
            ModelVector3 value,
            double scalar)
        {
            if (scalar == 0.0)
                throw new DivideByZeroException();

            return new ModelVector3(
                value.X / scalar,
                value.Y / scalar,
                value.Z / scalar);
        }
    }
}