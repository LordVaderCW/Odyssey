using System;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    public sealed class ModelPreviewDisplaySettings
    {
        private double _rotationSpeed;
        private double _zoom;

        public bool Wireframe { get; set; }
        public bool ShowTextures { get; set; }
        public bool ShowSkeleton { get; set; }
        public bool ShowGrid { get; set; }
        public bool ShowEmitters { get; set; }

        public bool AutoRotate { get; set; }

        public ModelPreviewAxis RotationAxis { get; set; }

        public ModelVector3 CameraTarget { get; set; }

        public ModelVector3 CameraPosition { get; set; }

        public ModelQuaternion ModelRotation { get; set; }

        public double RotationSpeed
        {
            get { return _rotationSpeed; }

            set
            {
                if (double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _rotationSpeed = value;
            }
        }

        public double Zoom
        {
            get { return _zoom; }

            set
            {
                if (value <= 0.0 ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _zoom = value;
            }
        }

        public ModelPreviewDisplaySettings()
        {
            Reset();
        }

        public void Reset()
        {
            Wireframe = false;
            ShowTextures = true;
            ShowSkeleton = false;
            ShowGrid = true;
            ShowEmitters = true;

            AutoRotate = false;

            RotationAxis = ModelPreviewAxis.Z;

            RotationSpeed = 0.5;

            Zoom = 1.0;

            CameraTarget = ModelVector3.Zero;

            CameraPosition =
                new ModelVector3(3, -3, 2);

            ModelRotation =
                ModelQuaternion.Identity;
        }

        public void Update(double elapsedSeconds)
        {
            if (elapsedSeconds < 0.0 ||
                double.IsNaN(elapsedSeconds) ||
                double.IsInfinity(elapsedSeconds))
            {
                throw new ArgumentOutOfRangeException(
                    "elapsedSeconds");
            }

            if (!AutoRotate)
                return;

            ModelVector3 axis;

            switch (RotationAxis)
            {
                case ModelPreviewAxis.X:
                    axis = ModelVector3.UnitX;
                    break;

                case ModelPreviewAxis.Y:
                    axis = ModelVector3.UnitY;
                    break;

                case ModelPreviewAxis.Z:
                    axis = ModelVector3.UnitZ;
                    break;

                default:
                    throw new InvalidOperationException(
                        "Invalid rotation axis.");
            }

            ModelQuaternion rotation =
                ModelQuaternion.FromAxisAngle(
                    axis,
                    RotationSpeed * elapsedSeconds);

            ModelRotation =
                (rotation * ModelRotation).Normalized();
        }

        public ModelPreviewDisplaySettings Clone()
        {
            return new ModelPreviewDisplaySettings
            {
                Wireframe = Wireframe,
                ShowTextures = ShowTextures,
                ShowSkeleton = ShowSkeleton,
                ShowGrid = ShowGrid,
                ShowEmitters = ShowEmitters,

                AutoRotate = AutoRotate,
                RotationAxis = RotationAxis,
                RotationSpeed = RotationSpeed,

                Zoom = Zoom,

                CameraTarget = CameraTarget,
                CameraPosition = CameraPosition,

                ModelRotation = ModelRotation
            };
        }
    }
}