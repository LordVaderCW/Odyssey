using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsPackageTypeSelector
    {
        #region Backing Fields

        private readonly HashSet<string> _packageTypes;

        private string _packageType;

        #endregion

        #region Constructors

        public clsPackageTypeSelector()
        {
            _packageTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            _packageTypes.Add("ERF");
            _packageTypes.Add("MOD");
            _packageTypes.Add("SAV");
            _packageTypes.Add("HAK");

            _packageType = String.Empty;
        }

        public clsPackageTypeSelector(string packageType)
            : this()
        {
            SelectPackageType(packageType);
        }

        #endregion

        #region Public Properties

        public string PackageType
        {
            get { return _packageType; }
        }

        public bool HasSelection
        {
            get
            {
                return !String.IsNullOrEmpty(_packageType);
            }
        }

        public string FileExtension
        {
            get
            {
                return HasSelection
                    ? "." + _packageType.ToLowerInvariant()
                    : String.Empty;
            }
        }

        public string ArchiveSignature
        {
            get
            {
                return HasSelection
                    ? _packageType.PadRight(4, ' ')
                    : String.Empty;
            }
        }

        public string[] AvailablePackageTypes
        {
            get
            {
                string[] result =
                    new string[_packageTypes.Count];

                _packageTypes.CopyTo(result);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        #endregion

        #region Public Methods

        public void SelectPackageType(string packageType)
        {
            packageType = NormalisePackageType(packageType);

            if (!_packageTypes.Contains(packageType))
            {
                throw new ArgumentException(
                    "Unsupported package type: " + packageType,
                    "packageType");
            }

            _packageType = packageType;
        }

        public bool TrySelectPackageType(string packageType)
        {
            if (!IsSupportedPackageType(packageType))
            {
                return false;
            }

            SelectPackageType(packageType);

            return true;
        }

        public bool IsSupportedPackageType(string packageType)
        {
            if (String.IsNullOrWhiteSpace(packageType))
            {
                return false;
            }

            return _packageTypes.Contains(
                NormalisePackageType(packageType));
        }

        public void RegisterPackageType(string packageType)
        {
            packageType = NormalisePackageType(packageType);

            if (packageType.Length != 3)
            {
                throw new ArgumentException(
                    "Package types must contain three characters.",
                    "packageType");
            }

            foreach (char character in packageType)
            {
                if (character < 'A' || character > 'Z')
                {
                    throw new ArgumentException(
                        "Package types must contain ASCII letters.",
                        "packageType");
                }
            }

            _packageTypes.Add(packageType);
        }

        public void ClearSelection()
        {
            _packageType = String.Empty;
        }

        public string GetRequiredPackageType()
        {
            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "A package type has not been selected.");
            }

            return _packageType;
        }

        public override string ToString()
        {
            return _packageType;
        }

        #endregion

        #region Internal Methods

        private static string NormalisePackageType(
            string packageType)
        {
            if (String.IsNullOrWhiteSpace(packageType))
            {
                throw new ArgumentException(
                    "A package type is required.",
                    "packageType");
            }

            return packageType.Trim()
                .TrimStart('.')
                .ToUpperInvariant();
        }

        #endregion
    }
}