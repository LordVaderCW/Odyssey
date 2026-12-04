using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public struct ModelVector3
    {
        public double X;
        public double Y;
        public double Z;

        public ModelVector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static ModelVector3 Zero
        {
            get { return new ModelVector3(0, 0, 0); }
        }

        public static ModelVector3 One
        {
            get { return new ModelVector3(1, 1, 1); }
        }

        public static ModelVector3 UnitX
        {
            get { return new ModelVector3(1, 0, 0); }
        }

        public static ModelVector3 UnitY
        {
            get { return new ModelVector3(0, 1, 0); }
        }

        public static ModelVector3 UnitZ
        {
            get { return new ModelVector3(0, 0, 1); }
        }

        public double LengthSquared
        {
            get { return X * X + Y * Y + Z * Z; }
        }

        public double Length
        {
            get { return System.Math.Sqrt(LengthSquared); }
        }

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

        public ModelVector3 Normalized()
        {
            double length = Length;

            if (length == 0.0)
                return Zero;

            return this / length;
        }

        public static double Dot(
            ModelVector3 a,
            ModelVector3 b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z;
        }

        public static ModelVector3 Cross(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X);
        }

        public static double Distance(
            ModelVector3 a,
            ModelVector3 b)
        {
            return (a - b).Length;
        }

        public static ModelVector3 Lerp(
            ModelVector3 a,
            ModelVector3 b,
            double amount)
        {
            return a + (b - a) * amount;
        }

        public static ModelVector3 Min(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                System.Math.Min(a.X, b.X),
                System.Math.Min(a.Y, b.Y),
                System.Math.Min(a.Z, b.Z));
        }

        public static ModelVector3 Max(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                System.Math.Max(a.X, b.X),
                System.Math.Max(a.Y, b.Y),
                System.Math.Max(a.Z, b.Z));
        }

        public double[] ToArray()
        {
            return new double[] { X, Y, Z };
        }

        public static ModelVector3 operator +(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.X + b.X,
                a.Y + b.Y,
                a.Z + b.Z);
        }

        public static ModelVector3 operator -(
            ModelVector3 a,
            ModelVector3 b)
        {
            return new ModelVector3(
                a.X - b.X,
                a.Y - b.Y,
                a.Z - b.Z);
        }

        public static ModelVector3 operator -(
            ModelVector3 value)
        {
            return new ModelVector3(
                -value.X, -value.Y, -value.Z);
        }

        public static ModelVector3 operator *(
            ModelVector3 value,
            double scalar)
        {
            return new ModelVector3(
                value.X * scalar,
                value.Y * scalar,
                value.Z * scalar);
        }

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