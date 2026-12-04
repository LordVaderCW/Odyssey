using System;

namespace Odyssey.Classes.Global.Shared.MathFunctions
{
    public struct ModelTransform
    {
        public ModelVector3 Position;
        public ModelQuaternion Rotation;
        public ModelVector3 Scale;

        public ModelTransform(
            ModelVector3 position,
            ModelQuaternion rotation,
            ModelVector3 scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }

        public ModelTransform(
            ModelVector3 position,
            ModelQuaternion rotation,
            double uniformScale)
        {
            Position = position;
            Rotation = rotation;

            Scale = new ModelVector3(
                uniformScale,
                uniformScale,
                uniformScale);
        }

        public static ModelTransform Identity
        {
            get
            {
                return new ModelTransform(
                    ModelVector3.Zero,
                    ModelQuaternion.Identity,
                    ModelVector3.One);
            }
        }

        public ModelMatrix4x4 ToMatrix()
        {
            return ModelMatrix4x4.CreateTransform(
                Position,
                Rotation,
                Scale);
        }

        public ModelVector3 TransformPoint(
            ModelVector3 point)
        {
            return ToMatrix().TransformPoint(point);
        }

        public ModelVector3 TransformDirection(
            ModelVector3 direction)
        {
            return ToMatrix().TransformDirection(direction);
        }

        public static ModelTransform Interpolate(
            ModelTransform a,
            ModelTransform b,
            double amount)
        {
            return new ModelTransform(
                ModelVector3.Lerp(
                    a.Position, b.Position, amount),

                ModelQuaternion.Slerp(
                    a.Rotation, b.Rotation, amount),

                ModelVector3.Lerp(
                    a.Scale, b.Scale, amount));
        }

        public static ModelMatrix4x4 Combine(
            ModelTransform parent,
            ModelTransform child)
        {
            return parent.ToMatrix() * child.ToMatrix();
        }
    }
}