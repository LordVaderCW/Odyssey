// Odyssey SDK: AppearanceDefinition.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Odyssey.Classes.Systems.AppearanceSystem
{
    /// <summary>
    /// Represents the configuration of an Odyssey
    /// appearance definition.
    /// </summary>
    [Serializable]
    public sealed class AppearanceDefinition
    {
        /// <summary>Stores the empty value.</summary>
        public const string EmptyValue = "****";

        /// <summary>Stores the model set.</summary>
        private AppearanceModelSet _modelSet;

        /// <summary>Initializes a new instance of <c>AppearanceDefinition</c>.</summary>
        public AppearanceDefinition()
        {
            Reset();
        }

        /// <summary>Gets or sets the row label.</summary>
        public int RowLabel { get; set; }

        /// <summary>Gets or sets the appearance name.</summary>
        public string AppearanceName { get; set; }

        /// <summary>Gets or sets the base model name.</summary>
        public string BaseModelName { get; set; }

        /// <summary>Gets or sets the environment map.</summary>
        public string EnvironmentMap { get; set; }

        /// <summary>Gets or sets the race.</summary>
        public string Race { get; set; }

        /// <summary>Gets or sets the model type.</summary>
        public string ModelType { get; set; }

        /// <summary>Gets or sets the gender.</summary>
        public string Gender { get; set; }

        /// <summary>Gets or sets the evil texture.</summary>
        public string EvilTexture { get; set; }

        /// <summary>Gets or sets the normal head.</summary>
        public string NormalHead { get; set; }

        /// <summary>Gets or sets the size.</summary>
        public AppearanceSize Size { get; set; }

        /// <summary>Gets or sets the movement rate.</summary>
        public AppearanceMovementRate MovementRate
        {
            get;
            set;
        }

        /// <summary>Gets or sets the model naming.</summary>
        public AppearanceModelNaming ModelNaming
        {
            get;
            set;
        }

        /// <summary>Gets or sets the auto create sequential entries.</summary>
        public bool AutoCreateSequentialEntries
        {
            get;
            set;
        }

        /// <summary>Gets or sets the hit radius.</summary>
        public float HitRadius { get; set; }

        /// <summary>Gets or sets the personal space.</summary>
        public float PersonalSpace { get; set; }

        /// <summary>Gets or sets the creature personal space.</summary>
        public float CreaturePersonalSpace { get; set; }

        /// <summary>Gets or sets the preferred attack distance.</summary>
        public float PreferredAttackDistance { get; set; }

        /// <summary>Gets or sets the model set.</summary>
        public AppearanceModelSet ModelSet
        {
            get { return _modelSet; }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                _modelSet = value;
            }
        }

        /// <summary>Gets whether this object has base model name.</summary>
        public bool HasBaseModelName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    BaseModelName);
            }
        }

        /// <summary>Gets whether this object has appearance name.</summary>
        public bool HasAppearanceName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    AppearanceName);
            }
        }

        /// <summary>Gets whether the sequential naming condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSequentialNaming
        {
            get
            {
                return ModelNaming ==
                    AppearanceModelNaming.Sequential;
            }
        }

        /// <summary>
        /// Restores the default appearance configuration.
        /// </summary>
        public void Reset()
        {
            RowLabel = 512;

            AppearanceName = "placeholder for name";
            BaseModelName = String.Empty;

            EnvironmentMap = "DEFAULT";
            Race = "PMBAL";
            ModelType = "B";

            Gender = EmptyValue;
            EvilTexture = EmptyValue;
            NormalHead = "77";

            Size = AppearanceSize.Small;

            MovementRate =
                AppearanceMovementRate.Normal;

            ModelNaming =
                AppearanceModelNaming.Uniform;

            AutoCreateSequentialEntries = false;

            HitRadius = 0.25f;
            PersonalSpace = 0.35f;
            CreaturePersonalSpace = 0.4f;
            PreferredAttackDistance = 0.5f;

            _modelSet = new AppearanceModelSet();
        }

        /// <summary>
        /// Validates the appearance configuration.
        /// </summary>
        public void Validate()
        {
            if (RowLabel < 0)
            {
                throw new InvalidOperationException(
                    "The appearance row label cannot be negative.");
            }

            if (!HasAppearanceName)
            {
                throw new InvalidOperationException(
                    "An appearance name must be specified.");
            }

            if (!Enum.IsDefined(
                typeof(AppearanceSize), Size))
            {
                throw new InvalidOperationException(
                    "The appearance size is invalid.");
            }

            if (!Enum.IsDefined(
                typeof(AppearanceMovementRate),
                MovementRate))
            {
                throw new InvalidOperationException(
                    "The appearance movement rate is invalid.");
            }

            if (!Enum.IsDefined(
                typeof(AppearanceModelNaming),
                ModelNaming))
            {
                throw new InvalidOperationException(
                    "The model naming method is invalid.");
            }

            ValidateDistance(
                HitRadius,
                "HitRadius");

            ValidateDistance(
                PersonalSpace,
                "PersonalSpace");

            ValidateDistance(
                CreaturePersonalSpace,
                "CreaturePersonalSpace");

            ValidateDistance(
                PreferredAttackDistance,
                "PreferredAttackDistance");

            if (AutoCreateSequentialEntries &&
                !IsSequentialNaming)
            {
                throw new InvalidOperationException(
                    "Automatic sequential entries require " +
                    "sequential model naming.");
            }

            if (AutoCreateSequentialEntries &&
                !HasBaseModelName)
            {
                throw new InvalidOperationException(
                    "Sequential entry generation requires " +
                    "a base model name.");
            }
        }

        /// <summary>Validates distance.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="propertyName">The property name value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateDistance(
            float value,
            string propertyName)
        {
            if (Single.IsNaN(value) ||
                Single.IsInfinity(value) ||
                value < 0.0f)
            {
                throw new InvalidOperationException(
                    propertyName +
                    " must be a finite, non-negative value.");
            }
        }

        /// <summary>
        /// Creates an independent copy of this definition.
        /// </summary>
        /// <returns>The value of <c>result</c>.</returns>
        public AppearanceDefinition Clone()
        {
            AppearanceDefinition result =
                (AppearanceDefinition)MemberwiseClone();

            result._modelSet = _modelSet.Clone();

            return result;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>AppearanceName ?? String.Empty</c>.</returns>
        public override string ToString()
        {
            return AppearanceName ?? String.Empty;
        }
    }
}

