using System;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    public static class clsModuleOrientation
    {
        #region Constants

        public const double DegreesPerRadian =
            180.0 / Math.PI;

        public const double RadiansPerDegree =
            Math.PI / 180.0;

        public const double FullRotation = 360.0;

        public const double HalfRotation = 180.0;

        private const double Epsilon = 0.00000001;

        #endregion

        #region Numeric Validation

        public static void ValidateFinite(
            double value,
            string parameterName)
        {
            if (Double.IsNaN(value) ||
                Double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "The value must be finite.");
            }
        }

        #endregion

        #region Angle Conversion

        public static double DegreesToRadians(
            double degrees)
        {
            ValidateFinite(degrees, "degrees");

            return degrees * RadiansPerDegree;
        }

        public static double RadiansToDegrees(
            double radians)
        {
            ValidateFinite(radians, "radians");

            return radians * DegreesPerRadian;
        }

        public static double NormaliseDegrees(
            double degrees)
        {
            ValidateFinite(degrees, "degrees");

            degrees %= FullRotation;

            if (degrees < 0.0)
            {
                degrees += FullRotation;
            }

            return degrees;
        }

        public static double NormaliseSignedDegrees(
            double degrees)
        {
            degrees = NormaliseDegrees(degrees);

            if (degrees > HalfRotation)
            {
                degrees -= FullRotation;
            }

            return degrees;
        }

        public static double NormaliseRadians(
            double radians)
        {
            ValidateFinite(radians, "radians");

            radians %= Math.PI * 2.0;

            if (radians < 0.0)
            {
                radians += Math.PI * 2.0;
            }

            return radians;
        }

        public static double NormaliseSignedRadians(
            double radians)
        {
            radians = NormaliseRadians(radians);

            if (radians > Math.PI)
            {
                radians -= Math.PI * 2.0;
            }

            return radians;
        }

        #endregion

        #region XY Orientation

        public static double OrientationToAngle(
            float xOrientation,
            float yOrientation)
        {
            ValidateFinite(
                xOrientation,
                "xOrientation");

            ValidateFinite(
                yOrientation,
                "yOrientation");

            if (xOrientation == 0.0F &&
                yOrientation == 0.0F)
            {
                return 0.0;
            }

            double angle = Math.Atan2(
                xOrientation,
                yOrientation);

            return NormaliseDegrees(
                RadiansToDegrees(angle));
        }

        public static void AngleToOrientation(
            double angle,
            out float xOrientation,
            out float yOrientation)
        {
            double radians = DegreesToRadians(
                NormaliseDegrees(angle));

            xOrientation = (float)Math.Round(
                Math.Sin(radians),
                5);

            yOrientation = (float)Math.Round(
                Math.Cos(radians),
                5);
        }

        public static float GetXOrientation(
            double angle)
        {
            float x;
            float y;

            AngleToOrientation(
                angle,
                out x,
                out y);

            return x;
        }

        public static float GetYOrientation(
            double angle)
        {
            float x;
            float y;

            AngleToOrientation(
                angle,
                out x,
                out y);

            return y;
        }

        public static double GetOrientationMagnitude(
            float xOrientation,
            float yOrientation)
        {
            ValidateFinite(
                xOrientation,
                "xOrientation");

            ValidateFinite(
                yOrientation,
                "yOrientation");

            double x = xOrientation;
            double y = yOrientation;

            return Math.Sqrt(
                (x * x) + (y * y));
        }

        public static bool IsUnitOrientation(
            float xOrientation,
            float yOrientation)
        {
            double magnitude =
                GetOrientationMagnitude(
                    xOrientation,
                    yOrientation);

            return Math.Abs(
                magnitude - 1.0) <= 0.00002;
        }

        public static void NormaliseOrientation(
            ref float xOrientation,
            ref float yOrientation)
        {
            double magnitude =
                GetOrientationMagnitude(
                    xOrientation,
                    yOrientation);

            if (magnitude <= Epsilon)
            {
                throw new InvalidOperationException(
                    "A zero-length orientation cannot be normalised.");
            }

            xOrientation =
                (float)(xOrientation / magnitude);

            yOrientation =
                (float)(yOrientation / magnitude);
        }

        #endregion

        #region Door Bearing

        public static float AngleToDoorBearing(
            double angle)
        {
            angle = NormaliseDegrees(angle);

            return (float)DegreesToRadians(
                180.0 - angle);
        }

        public static double DoorBearingToAngle(
            float bearing)
        {
            ValidateFinite(bearing, "bearing");

            return NormaliseDegrees(
                180.0 - RadiansToDegrees(bearing));
        }

        #endregion

        #region Placeable Bearing

        public static float AngleToPlaceableBearing(
            double angle)
        {
            angle = NormaliseDegrees(angle);

            if (angle > 90.0)
            {
                return (float)DegreesToRadians(
                    270.0 - angle);
            }

            return (float)DegreesToRadians(
                -angle - 90.0);
        }

        public static double PlaceableBearingToAngle(
            float bearing)
        {
            ValidateFinite(bearing, "bearing");

            return NormaliseDegrees(
                270.0 - RadiansToDegrees(bearing));
        }

        #endregion

        #region Module Item Bearing

        public static float AngleToBearing(
            ModuleItemType itemType,
            double angle)
        {
            switch (itemType)
            {
                case ModuleItemType.Door:
                    return AngleToDoorBearing(angle);

                case ModuleItemType.Placeable:
                    return AngleToPlaceableBearing(angle);

                default:
                    throw new ArgumentException(
                        "This resource type does not use a scalar bearing.",
                        "itemType");
            }
        }

        public static double BearingToAngle(
            ModuleItemType itemType,
            float bearing)
        {
            switch (itemType)
            {
                case ModuleItemType.Door:
                    return DoorBearingToAngle(bearing);

                case ModuleItemType.Placeable:
                    return PlaceableBearingToAngle(
                        bearing);

                default:
                    throw new ArgumentException(
                        "This resource type does not use a scalar bearing.",
                        "itemType");
            }
        }

        #endregion

        #region Encounter Spawn Point Bearing

        public static float AngleToSpawnPointBearing(
            double angle)
        {
            return (float)DegreesToRadians(
                NormaliseSignedDegrees(angle));
        }

        public static double SpawnPointBearingToAngle(
            float bearing)
        {
            ValidateFinite(bearing, "bearing");

            return NormaliseDegrees(
                RadiansToDegrees(bearing));
        }

        #endregion

        #region Quaternion Management

        public static GFFType16 CreateQuaternion(
            float w,
            float x,
            float y,
            float z)
        {
            ValidateFinite(w, "w");
            ValidateFinite(x, "x");
            ValidateFinite(y, "y");
            ValidateFinite(z, "z");

            GFFType16 quaternion = new GFFType16();

            quaternion.W = w;
            quaternion.X = x;
            quaternion.Y = y;
            quaternion.Z = z;

            return quaternion;
        }

        public static GFFType16 IdentityQuaternion()
        {
            return CreateQuaternion(
                1.0F,
                0.0F,
                0.0F,
                0.0F);
        }

        public static GFFType16 CopyQuaternion(
            GFFType16 quaternion)
        {
            return CreateQuaternion(
                quaternion.W,
                quaternion.X,
                quaternion.Y,
                quaternion.Z);
        }

        public static double GetQuaternionMagnitude(
            GFFType16 quaternion)
        {
            double w = quaternion.W;
            double x = quaternion.X;
            double y = quaternion.Y;
            double z = quaternion.Z;

            ValidateFinite(w, "quaternion.W");
            ValidateFinite(x, "quaternion.X");
            ValidateFinite(y, "quaternion.Y");
            ValidateFinite(z, "quaternion.Z");

            return Math.Sqrt(
                (w * w) +
                (x * x) +
                (y * y) +
                (z * z));
        }

        public static bool IsUnitQuaternion(
            GFFType16 quaternion)
        {
            return Math.Abs(
                GetQuaternionMagnitude(quaternion) -
                1.0) <= 0.00001;
        }

        public static GFFType16 NormaliseQuaternion(
            GFFType16 quaternion)
        {
            double magnitude =
                GetQuaternionMagnitude(quaternion);

            if (magnitude <= Epsilon)
            {
                throw new ArgumentException(
                    "A zero-length quaternion is invalid.",
                    "quaternion");
            }

            return CreateQuaternion(
                (float)(quaternion.W / magnitude),
                (float)(quaternion.X / magnitude),
                (float)(quaternion.Y / magnitude),
                (float)(quaternion.Z / magnitude));
        }

        #endregion

        #region Euler Angles

        public static GFFType17 CreateEulerAngles(
            float x,
            float y,
            float z)
        {
            ValidateFinite(x, "x");
            ValidateFinite(y, "y");
            ValidateFinite(z, "z");

            GFFType17 angles = new GFFType17();

            angles.X = x;
            angles.Y = y;
            angles.Z = z;

            return angles;
        }

        public static GFFType17 CopyEulerAngles(
            GFFType17 angles)
        {
            return CreateEulerAngles(
                angles.X,
                angles.Y,
                angles.Z);
        }

        #endregion

        #region Euler To Quaternion

        public static GFFType16 EulerToQuaternion(
            GFFType17 angles)
        {
            return EulerToQuaternion(
                angles.X,
                angles.Y,
                angles.Z);
        }

        public static GFFType16 EulerToQuaternion(
            float xDegrees,
            float yDegrees,
            float zDegrees)
        {
            double x = DegreesToRadians(xDegrees);
            double y = DegreesToRadians(yDegrees);
            double z = DegreesToRadians(zDegrees);

            double cx = Math.Cos(x / 2.0);
            double cy = Math.Cos(y / 2.0);
            double cz = Math.Cos(z / 2.0);

            double sx = Math.Sin(x / 2.0);
            double sy = Math.Sin(y / 2.0);
            double sz = Math.Sin(z / 2.0);

            double qw =
                (cz * cy * cx) -
                (sz * sy * sx);

            double qx =
                (cz * cy * sx) -
                (sz * sy * cx);

            double qy =
                (cz * sy * cx) +
                (sz * cy * sx);

            double qz =
                (sz * cy * cx) -
                (cz * sy * sx);

            GFFType16 quaternion =
                CreateQuaternion(
                    (float)qw,
                    (float)qx,
                    (float)qy,
                    (float)qz);

            return NormaliseQuaternion(quaternion);
        }

        #endregion

        #region Quaternion To Euler

        public static GFFType17 QuaternionToEuler(
            GFFType16 quaternion)
        {
            quaternion = NormaliseQuaternion(
                quaternion);

            double w = quaternion.W;
            double x = quaternion.X;
            double y = quaternion.Y;
            double z = quaternion.Z;

            double m00 =
                1.0 - (2.0 * ((y * y) + (z * z)));

            double m01 =
                2.0 * ((x * y) - (w * z));

            double m10 =
                2.0 * ((x * y) + (w * z));

            double m11 =
                1.0 - (2.0 * ((x * x) + (z * z)));

            double m12 =
                2.0 * ((y * z) - (w * x));

            double m20 =
                2.0 * ((x * z) - (w * y));

            double m22 =
                1.0 - (2.0 * ((x * x) + (y * y)));

            double sinX = Math.Max(
                -1.0,
                Math.Min(1.0, -m12));

            double angleX = Math.Asin(sinX);

            double angleY;
            double angleZ;

            if (Math.Abs(sinX) < 0.9999999)
            {
                angleY = Math.Atan2(
                    -m20,
                    m22);

                angleZ = Math.Atan2(
                    m10,
                    m11);
            }
            else
            {
                angleY = 0.0;

                angleZ = Math.Atan2(
                    -m01,
                    m00);
            }

            return CreateEulerAngles(
                (float)RadiansToDegrees(angleX),
                (float)RadiansToDegrees(angleY),
                (float)RadiansToDegrees(angleZ));
        }

        #endregion

        #region Quaternion Comparison

        public static bool AreEquivalentQuaternions(
            GFFType16 first,
            GFFType16 second)
        {
            return AreEquivalentQuaternions(
                first,
                second,
                0.00001);
        }

        public static bool AreEquivalentQuaternions(
            GFFType16 first,
            GFFType16 second,
            double tolerance)
        {
            ValidateFinite(tolerance, "tolerance");

            if (tolerance < 0.0 ||
                tolerance > 1.0)
            {
                throw new ArgumentOutOfRangeException(
                    "tolerance");
            }

            first = NormaliseQuaternion(first);
            second = NormaliseQuaternion(second);

            double dot =
                ((double)first.W * second.W) +
                ((double)first.X * second.X) +
                ((double)first.Y * second.Y) +
                ((double)first.Z * second.Z);

            return Math.Abs(
                1.0 - Math.Min(
                    1.0,
                    Math.Abs(dot))) <= tolerance;
        }

        #endregion
    }
}