// Odyssey SDK: ModelVector4.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model vector4 functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelVector4
    {
        /// <summary>Stores the x.</summary>
        public double X;
        /// <summary>Stores the y.</summary>
        public double Y;
        /// <summary>Stores the z.</summary>
        public double Z;
        /// <summary>Stores the w.</summary>
        public double W;

        /// <summary>Initializes a new instance of <c>ModelVector4</c>.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <param name="w">The w value.</param>
        public ModelVector4(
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

        /// <summary>Gets the zero.</summary>
        public static ModelVector4 Zero
        {
            get { return new ModelVector4(0, 0, 0, 0); }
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
        /// <returns>The resulting <c>ModelVector4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector4 Normalized()
        {
            double length = Length;

            if (length == 0.0)
                return Zero;

            return new ModelVector4(
                X / length,
                Y / length,
                Z / length,
                W / length);
        }

        /// <summary>Performs the dot operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The value of <c>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W</c>.</returns>
        public static double Dot(
            ModelVector4 a,
            ModelVector4 b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z +
                   a.W * b.W;
        }

        /// <summary>Performs the lerp operation.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <param name="amount">The amount value.</param>
        /// <returns>The resulting <c>ModelVector4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelVector4 Lerp(
            ModelVector4 a,
            ModelVector4 b,
            double amount)
        {
            return new ModelVector4(
                a.X + (b.X - a.X) * amount,
                a.Y + (b.Y - a.Y) * amount,
                a.Z + (b.Z - a.Z) * amount,
                a.W + (b.W - a.W) * amount);
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>new double[] { X, Y, Z, W }</c>.</returns>
        public double[] ToArray()
        {
            return new double[] { X, Y, Z, W };
        }
    }
}