using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public struct ModelVector2
    {
        public double X;
        public double Y;

        public ModelVector2(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static ModelVector2 Zero
        {
            get { return new ModelVector2(0.0, 0.0); }
        }

        public static ModelVector2 One
        {
            get { return new ModelVector2(1.0, 1.0); }
        }

        public double LengthSquared
        {
            get { return X * X + Y * Y; }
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
                       !double.IsInfinity(Y);
            }
        }

        public ModelVector2 Normalized()
        {
            double length = Length;

            if (length == 0.0)
                return Zero;

            return this / length;
        }

        public static double Dot(
            ModelVector2 a,
            ModelVector2 b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static double Distance(
            ModelVector2 a,
            ModelVector2 b)
        {
            return (a - b).Length;
        }

        public static ModelVector2 Lerp(
            ModelVector2 a,
            ModelVector2 b,
            double amount)
        {
            return a + (b - a) * amount;
        }

        public double[] ToArray()
        {
            return new double[] { X, Y };
        }

        public static ModelVector2 operator +(
            ModelVector2 a,
            ModelVector2 b)
        {
            return new ModelVector2(a.X + b.X, a.Y + b.Y);
        }

        public static ModelVector2 operator -(
            ModelVector2 a,
            ModelVector2 b)
        {
            return new ModelVector2(a.X - b.X, a.Y - b.Y);
        }

        public static ModelVector2 operator *(
            ModelVector2 value,
            double scalar)
        {
            return new ModelVector2(
                value.X * scalar,
                value.Y * scalar);
        }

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