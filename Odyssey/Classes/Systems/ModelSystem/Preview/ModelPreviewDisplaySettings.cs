// Odyssey SDK: ModelPreviewDisplaySettings.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using Odyssey.Classes.Global.Shared.MathFunctions;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Provides model preview display settings functionality in the Odyssey.Classes.Systems.ModelSystem.Preview namespace.</summary>
    public sealed class ModelPreviewDisplaySettings
    {
        /// <summary>Stores the rotation speed.</summary>
        private double _rotationSpeed;
        /// <summary>Stores the zoom.</summary>
        private double _zoom;

        /// <summary>Gets or sets the wireframe.</summary>
        public bool Wireframe { get; set; }
        /// <summary>Gets or sets the show textures.</summary>
        public bool ShowTextures { get; set; }
        /// <summary>Gets or sets the show skeleton.</summary>
        public bool ShowSkeleton { get; set; }
        /// <summary>Gets or sets the show grid.</summary>
        public bool ShowGrid { get; set; }
        /// <summary>Gets or sets the show emitters.</summary>
        public bool ShowEmitters { get; set; }

        /// <summary>Gets or sets the auto rotate.</summary>
        public bool AutoRotate { get; set; }

        /// <summary>Gets or sets the rotation axis.</summary>
        public ModelPreviewAxis RotationAxis { get; set; }

        /// <summary>Gets or sets the camera target.</summary>
        public ModelVector3 CameraTarget { get; set; }

        /// <summary>Gets or sets the camera position.</summary>
        public ModelVector3 CameraPosition { get; set; }

        /// <summary>Gets or sets the model rotation.</summary>
        public ModelQuaternion ModelRotation { get; set; }

        /// <summary>Gets or sets the rotation speed.</summary>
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

        /// <summary>Gets or sets the zoom.</summary>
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

        /// <summary>Initializes a new instance of <c>ModelPreviewDisplaySettings</c>.</summary>
        public ModelPreviewDisplaySettings()
        {
            Reset();
        }

        /// <summary>Resets the current object.</summary>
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

        /// <summary>Updates the current object.</summary>
        /// <param name="elapsedSeconds">The elapsed seconds value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: elapsedSeconds.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: Invalid rotation axis..</exception>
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

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>ModelPreviewDisplaySettings</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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