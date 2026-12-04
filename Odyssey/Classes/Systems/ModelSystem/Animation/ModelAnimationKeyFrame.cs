using System;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Animation
{
    public sealed class ModelAnimationKeyframe
    {
        public double Time { get; private set; }

        public ModelVector4 Value { get; private set; }

        public ModelAnimationKeyframe(
            double time,
            ModelVector4 value)
        {
            if (time < 0.0 ||
                double.IsNaN(time) ||
                double.IsInfinity(time))
            {
                throw new ArgumentOutOfRangeException("time");
            }

            double[] components = value.ToArray();

            foreach (double component in components)
            {
                if (double.IsNaN(component) ||
                    double.IsInfinity(component))
                {
                    throw new ArgumentException(
                        "Invalid keyframe value.", "value");
                }
            }

            Time = time;
            Value = value;
        }

        public ModelAnimationKeyframe(
            double time,
            ModelVector3 value)
            : this(
                time,
                new ModelVector4(
                    value.X,
                    value.Y,
                    value.Z,
                    0.0))
        {
        }

        public ModelAnimationKeyframe(
            double time,
            ModelQuaternion value)
            : this(
                time,
                new ModelVector4(
                    value.X,
                    value.Y,
                    value.Z,
                    value.W))
        {
        }

        public ModelVector3 GetVector3()
        {
            return new ModelVector3(
                Value.X,
                Value.Y,
                Value.Z);
        }

        public ModelQuaternion GetQuaternion()
        {
            return new ModelQuaternion(
                Value.X,
                Value.Y,
                Value.Z,
                Value.W);
        }
    }
}