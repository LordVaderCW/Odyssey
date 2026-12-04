// Odyssey SDK: ModelMatrix4x4.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    /// <summary>Provides model matrix4x4 functionality in the Odyssey.Classes.Global.Shared.MathFunctions namespace.</summary>
    public struct ModelMatrix4x4
    {
        /// <summary>Stores the m11, m12, m13, m14.</summary>
        public double M11, M12, M13, M14;
        /// <summary>Stores the m21, m22, m23, m24.</summary>
        public double M21, M22, M23, M24;
        /// <summary>Stores the m31, m32, m33, m34.</summary>
        public double M31, M32, M33, M34;
        /// <summary>Stores the m41, m42, m43, m44.</summary>
        public double M41, M42, M43, M44;

        /// <summary>Initializes a new instance of <c>ModelMatrix4x4</c>.</summary>
        /// <param name="m11">The m11 value.</param>
        /// <param name="m12">The m12 value.</param>
        /// <param name="m13">The m13 value.</param>
        /// <param name="m14">The m14 value.</param>
        /// <param name="m21">The m21 value.</param>
        /// <param name="m22">The m22 value.</param>
        /// <param name="m23">The m23 value.</param>
        /// <param name="m24">The m24 value.</param>
        /// <param name="m31">The m31 value.</param>
        /// <param name="m32">The m32 value.</param>
        /// <param name="m33">The m33 value.</param>
        /// <param name="m34">The m34 value.</param>
        /// <param name="m41">The m41 value.</param>
        /// <param name="m42">The m42 value.</param>
        /// <param name="m43">The m43 value.</param>
        /// <param name="m44">The m44 value.</param>
        public ModelMatrix4x4(
            double m11, double m12, double m13, double m14,
            double m21, double m22, double m23, double m24,
            double m31, double m32, double m33, double m34,
            double m41, double m42, double m43, double m44)
        {
            M11 = m11;
            M12 = m12;
            M13 = m13;
            M14 = m14;

            M21 = m21;
            M22 = m22;
            M23 = m23;
            M24 = m24;

            M31 = m31;
            M32 = m32;
            M33 = m33;
            M34 = m34;

            M41 = m41;
            M42 = m42;
            M43 = m43;
            M44 = m44;
        }

        /// <summary>Gets the identity.</summary>
        public static ModelMatrix4x4 Identity
        {
            get
            {
                return new ModelMatrix4x4(
                    1, 0, 0, 0,
                    0, 1, 0, 0,
                    0, 0, 1, 0,
                    0, 0, 0, 1);
            }
        }

        /// <summary>Creates translation.</summary>
        /// <param name="position">The position value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public static ModelMatrix4x4 CreateTranslation(
            ModelVector3 position)
        {
            ModelMatrix4x4 result = Identity;

            result.M14 = position.X;
            result.M24 = position.Y;
            result.M34 = position.Z;

            return result;
        }

        /// <summary>Creates scale.</summary>
        /// <param name="scale">The scale value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public static ModelMatrix4x4 CreateScale(
            ModelVector3 scale)
        {
            ModelMatrix4x4 result = Identity;

            result.M11 = scale.X;
            result.M22 = scale.Y;
            result.M33 = scale.Z;

            return result;
        }

        /// <summary>Creates rotation.</summary>
        /// <param name="quaternion">The quaternion value.</param>
        /// <returns>The resulting <c>ModelMatrix4x4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelMatrix4x4 CreateRotation(
            ModelQuaternion quaternion)
        {
            ModelQuaternion q = quaternion.Normalized();

            double xx = q.X * q.X;
            double yy = q.Y * q.Y;
            double zz = q.Z * q.Z;

            double xy = q.X * q.Y;
            double xz = q.X * q.Z;
            double yz = q.Y * q.Z;

            double wx = q.W * q.X;
            double wy = q.W * q.Y;
            double wz = q.W * q.Z;

            return new ModelMatrix4x4(
                1 - 2 * (yy + zz),
                2 * (xy - wz),
                2 * (xz + wy),
                0,

                2 * (xy + wz),
                1 - 2 * (xx + zz),
                2 * (yz - wx),
                0,

                2 * (xz - wy),
                2 * (yz + wx),
                1 - 2 * (xx + yy),
                0,

                0, 0, 0, 1);
        }

        /// <summary>Creates transform.</summary>
        /// <param name="position">The position value.</param>
        /// <param name="rotation">The rotation value.</param>
        /// <param name="scale">The scale value.</param>
        /// <returns>The value of <c>CreateTranslation(position) * CreateRotation(rotation) * CreateScale(scale)</c>.</returns>
        public static ModelMatrix4x4 CreateTransform(
            ModelVector3 position,
            ModelQuaternion rotation,
            ModelVector3 scale)
        {
            return CreateTranslation(position) *
                   CreateRotation(rotation) *
                   CreateScale(scale);
        }

        /// <summary>Performs the transform point operation.</summary>
        /// <param name="point">The point value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Invalid homogeneous coordinate..</exception>
        public ModelVector3 TransformPoint(
            ModelVector3 point)
        {
            double x = M11 * point.X +
                       M12 * point.Y +
                       M13 * point.Z + M14;

            double y = M21 * point.X +
                       M22 * point.Y +
                       M23 * point.Z + M24;

            double z = M31 * point.X +
                       M32 * point.Y +
                       M33 * point.Z + M34;

            double w = M41 * point.X +
                       M42 * point.Y +
                       M43 * point.Z + M44;

            if (w == 0.0)
                throw new InvalidOperationException(
                    "Invalid homogeneous coordinate.");

            return new ModelVector3(
                x / w, y / w, z / w);
        }

        /// <summary>Performs the transform direction operation.</summary>
        /// <param name="direction">The direction value.</param>
        /// <returns>The resulting <c>ModelVector3</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelVector3 TransformDirection(
            ModelVector3 direction)
        {
            return new ModelVector3(
                M11 * direction.X +
                M12 * direction.Y +
                M13 * direction.Z,

                M21 * direction.X +
                M22 * direction.Y +
                M23 * direction.Z,

                M31 * direction.X +
                M32 * direction.Y +
                M33 * direction.Z);
        }

        /// <summary>Performs the to row major array operation.</summary>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] ToRowMajorArray()
        {
            return new double[]
            {
                M11, M12, M13, M14,
                M21, M22, M23, M24,
                M31, M32, M33, M34,
                M41, M42, M43, M44
            };
        }

        /// <summary>Performs the to column major array operation.</summary>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] ToColumnMajorArray()
        {
            return new double[]
            {
                M11, M21, M31, M41,
                M12, M22, M32, M42,
                M13, M23, M33, M43,
                M14, M24, M34, M44
            };
        }

        /// <summary>Performs the transpose operation.</summary>
        /// <returns>The resulting <c>ModelMatrix4x4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public ModelMatrix4x4 Transpose()
        {
            return new ModelMatrix4x4(
                M11, M21, M31, M41,
                M12, M22, M32, M42,
                M13, M23, M33, M43,
                M14, M24, M34, M44);
        }

        /// <summary>Applies the <c>*</c> operator to the supplied operands.</summary>
        /// <param name="a">The a value.</param>
        /// <param name="b">The b value.</param>
        /// <returns>The resulting <c>ModelMatrix4x4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModelMatrix4x4 operator *(
            ModelMatrix4x4 a,
            ModelMatrix4x4 b)
        {
            double[] left = a.ToRowMajorArray();
            double[] right = b.ToRowMajorArray();
            double[] result = new double[16];

            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    double value = 0.0;

                    for (int k = 0; k < 4; k++)
                    {
                        value += left[row * 4 + k] *
                                 right[k * 4 + column];
                    }

                    result[row * 4 + column] = value;
                }
            }

            return new ModelMatrix4x4(
                result[0], result[1], result[2], result[3],
                result[4], result[5], result[6], result[7],
                result[8], result[9], result[10], result[11],
                result[12], result[13], result[14], result[15]);
        }

        /// <summary>Performs the from column major array operation.</summary>
        /// <param name="values">The values value.</param>
        /// <returns>The resulting <c>ModelMatrix4x4</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: values.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A matrix requires sixteen values..</exception>
        public static ModelMatrix4x4 FromColumnMajorArray(
    double[] values)
        {
            if (values == null)
                throw new ArgumentNullException("values");

            if (values.Length != 16)
                throw new ArgumentException(
                    "A matrix requires sixteen values.", "values");

            return new ModelMatrix4x4(
                values[0], values[4], values[8], values[12],
                values[1], values[5], values[9], values[13],
                values[2], values[6], values[10], values[14],
                values[3], values[7], values[11], values[15]);
        }

        /// <summary>Performs the inverse operation.</summary>
        /// <returns>The value of <c>FromColumnMajorArray(result)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: The matrix is singular or invalid..</exception>
        public ModelMatrix4x4 Inverse()
        {
            double[] source = ToRowMajorArray();

            double[,] rows = new double[4, 8];

            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                    rows[row, column] = source[row * 4 + column];

                rows[row, row + 4] = 1.0;
            }

            for (int column = 0; column < 4; column++)
            {
                int pivot = column;

                for (int row = column + 1; row < 4; row++)
                {
                    if (System.Math.Abs(rows[row, column]) >
                        System.Math.Abs(rows[pivot, column]))
                    {
                        pivot = row;
                    }
                }

                double pivotValue = rows[pivot, column];

                if (double.IsNaN(pivotValue) ||
                    double.IsInfinity(pivotValue) ||
                    System.Math.Abs(pivotValue) < 1e-15)
                {
                    throw new InvalidOperationException(
                        "The matrix is singular or invalid.");
                }

                for (int k = 0; k < 8; k++)
                {
                    double temporary = rows[column, k];

                    rows[column, k] = rows[pivot, k];
                    rows[pivot, k] = temporary;
                }

                double divisor = rows[column, column];

                for (int k = 0; k < 8; k++)
                    rows[column, k] /= divisor;

                for (int row = 0; row < 4; row++)
                {
                    if (row == column)
                        continue;

                    double factor = rows[row, column];

                    for (int k = 0; k < 8; k++)
                        rows[row, k] -= factor * rows[column, k];
                }
            }

            double[] result = new double[16];

            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    result[column * 4 + row] =
                        rows[row, column + 4];
                }
            }

            return FromColumnMajorArray(result);
        }
    }
}