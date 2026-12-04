using System;

namespace Odyssey.Classes.Global.Settings
{
    public sealed class clsKotorVersionSelector
    {
        private KotorGameVersion _selectedVersion;
        private string _fileName;

        public clsKotorVersionSelector()
        {
            _selectedVersion = KotorGameVersion.Unknown;
            _fileName = String.Empty;
        }

        public clsKotorVersionSelector(int kotorVersionIndex)
            : this()
        {
            SelectVersion(kotorVersionIndex);
        }

        public clsKotorVersionSelector(KotorGameVersion version)
            : this()
        {
            SelectVersion(version);
        }

        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value ?? String.Empty; }
        }

        public KotorGameVersion SelectedVersion
        {
            get { return _selectedVersion; }
        }

        public int KotorVerIndexSelected
        {
            get { return (int)_selectedVersion; }
        }

        public bool HasSelection
        {
            get
            {
                return IsValidVersion(
                    (int)_selectedVersion);
            }
        }

        public string GameName
        {
            get { return GetGameName(_selectedVersion); }
        }

        public void SelectVersion(int kotorVersionIndex)
        {
            if (!IsValidVersion(kotorVersionIndex))
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            _selectedVersion =
                (KotorGameVersion)kotorVersionIndex;
        }

        public void SelectVersion(KotorGameVersion version)
        {
            SelectVersion((int)version);
        }

        public void ClearSelection()
        {
            _selectedVersion = KotorGameVersion.Unknown;
        }

        public int GetRequiredVersionIndex()
        {
            if (!HasSelection)
            {
                throw new InvalidOperationException(
                    "A KotOR game version has not been selected.");
            }

            return (int)_selectedVersion;
        }

        public static bool IsValidVersion(int versionIndex)
        {
            return versionIndex == 0 || versionIndex == 1;
        }

        public static string GetGameName(KotorGameVersion version)
        {
            switch (version)
            {
                case KotorGameVersion.Kotor1:
                    return "Star Wars: Knights of the Old Republic";

                case KotorGameVersion.Kotor2:
                    return "Star Wars: Knights of the Old Republic II";

                default:
                    return "Unknown";
            }
        }
    }
}