// Odyssey SDK: ModelVector2.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model vector2 functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelVector2
    {
        /// <summary>Stores the x.</summary>
        public double X;
        /// <summary>Stores the y.</summary>
        public double Y;

        /// <summary>Initializes a new instance of <c>ModelVector2</c>.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        public ModelVector2(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Gets the zero.</summary>
        public static ModelVector2 Zero
        {
            get { return new ModelVector2(0.0, 0.0); }
        }

        /// <summary>Gets the one.</summary>
        public static ModelVector2 One
        {
            get { return new ModelVector2(1.0, 1.0); }
        }

        /// <summary>Gets the length squared.</summary>
        public double LengthSquared
        {
            get { return X * X + Y * Y; }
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
                       !double.IsInfinity(Y);
            }
        }

        /// <summary>Performs the normalized operation.</summary>
        /// <returns>The resulting <c>ModelVector2</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector2 Normalized()
        {
            double length = Length;

            if (length == 0.0)
                return Zero;

            return this / length;
        }

        /// <summary>Performs the dot operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>a.X * b.X + a.Y * b.Y</c>.</returns>
        public static double Dot(
            ModelVector2 a,
            ModelVector2 b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        /// <summary>Performs the distance operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>(a - b).Length</c>.</returns>
        public static double Distance(
            ModelVector2 a,
            ModelVector2 b)
        {
            return (a - b).Length;
        }

        /// <summary>Performs the lerp operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="amount">The amount value.</param>
        /// <returns>The value of <c>a + (b - a) * amount</c>.</returns>
        public static ModelVector2 Lerp(
            ModelVector2 a,
            ModelVector2 b,
            double amount)
        {
            return a + (b - a) * amount;
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>new double[] { X, Y }</c>.</returns>
        public double[] ToArray()
        {
            return new double[] { X, Y };
        }

        /// <summary>Applies the <c>+</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector2</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector2 operator +(
            ModelVector2 a,
            ModelVector2 b)
        {
            return new ModelVector2(a.X + b.X, a.Y + b.Y);
        }

        /// <summary>Applies the <c>-</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelVector2</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector2 operator -(
            ModelVector2 a,
            ModelVector2 b)
        {
            return new ModelVector2(a.X - b.X, a.Y - b.Y);
        }

        /// <summary>Applies the <c>*</c> operator to the supplied operands.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="scalar">The scalar value.</param>
        /// <returns>The resulting <c>ModelVector2</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector2 operator *(
            ModelVector2 value,
            double scalar)
        {
            return new ModelVector2(
                value.X * scalar,
                value.Y * scalar);
        }

        /// <summary>Applies the <c>/</c> operator to the supplied operands.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="scalar">The scalar value.</param>
        /// <returns>The resulting <c>ModelVector2</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="DivideByZeroException">An explicit validation or operation check in this member fails.</exception>
        public static ModelVector2 operator /(
            ModelVector2 value,
            double scalar)
        {
            if (scalar == 0.0)
                throw new DivideByZeroException();

            return new ModelVector2(
                value.X / scalar,
                value.Y / scalar);
        }
    }
}