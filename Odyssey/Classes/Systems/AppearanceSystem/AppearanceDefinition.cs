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
        public const string EmptyValue = "****";

        private AppearanceModelSet _modelSet;

        public AppearanceDefinition()
        {
            Reset();
        }

        public int RowLabel { get; set; }

        public string AppearanceName { get; set; }

        public string BaseModelName { get; set; }

        public string EnvironmentMap { get; set; }

        public string Race { get; set; }

        public string ModelType { get; set; }

        public string Gender { get; set; }

        public string EvilTexture { get; set; }

        public string NormalHead { get; set; }

        public AppearanceSize Size { get; set; }

        public AppearanceMovementRate MovementRate
        {
            get;
            set;
        }

        public AppearanceModelNaming ModelNaming
        {
            get;
            set;
        }

        public bool AutoCreateSequentialEntries
        {
            get;
            set;
        }

        public float HitRadius { get; set; }

        public float PersonalSpace { get; set; }

        public float CreaturePersonalSpace { get; set; }

        public float PreferredAttackDistance { get; set; }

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

        public bool HasBaseModelName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    BaseModelName);
            }
        }

        public bool HasAppearanceName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    AppearanceName);
            }
        }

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
        public AppearanceDefinition Clone()
        {
            AppearanceDefinition result =
                (AppearanceDefinition)MemberwiseClone();

            result._modelSet = _modelSet.Clone();

            return result;
        }

        public override string ToString()
        {
            return AppearanceName ?? String.Empty;
        }
    }
}

