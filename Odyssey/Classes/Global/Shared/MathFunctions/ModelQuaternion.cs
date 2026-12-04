using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public struct ModelQuaternion
    {
        public double X;
        public double Y;
        public double Z;
        public double W;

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

        public static ModelQuaternion Identity
        {
            get
            {
                return new ModelQuaternion(0, 0, 0, 1);
            }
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

        public ModelQuaternion Conjugate()
        {
            return new ModelQuaternion(-X, -Y, -Z, W);
        }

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

        public static double Dot(
            ModelQuaternion a,
            ModelQuaternion b)
        {
            return a.X * b.X +
                   a.Y * b.Y +
                   a.Z * b.Z +
                   a.W * b.W;
        }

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

        public double[] ToArray()
        {
            return new double[] { X, Y, Z, W };
        }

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