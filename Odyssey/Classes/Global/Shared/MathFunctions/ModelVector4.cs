using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public struct ModelVector4
    {
        public double X;
        public double Y;
        public double Z;
        public double W;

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

        public static ModelVector4 Zero
        {
            get { return new ModelVector4(0, 0, 0, 0); }
        }

        public double LengthSquared
        {
            get
            {
                return X * X + Y * Y + Z * Z + W * W;
            }
        }

        public double Length
        {
            get { return System.Math.Sqrt(LengthSquared); }
        }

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

        public static double Dot(
            ModelVector4 a,
            ModelVector4 b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z +
                   a.W * b.W;
        }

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

        public double[] ToArray()
        {
            return new double[] { X, Y, Z, W };
        }
    }
}