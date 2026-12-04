using System;
using System.Collections;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources
{
    public sealed class clsResourceTypeSelector
    {
        private readonly Dictionary<string, int> _resourceTypes;
        private readonly HashSet<string> _selectedTypes;

        public clsResourceTypeSelector()
            : this(GetDefaultResourceTypeID)
        {
        }

        public clsResourceTypeSelector(
            Func<string, int> resourceTypeResolver)
        {
            if (resourceTypeResolver == null)
            {
                throw new ArgumentNullException(
                    "resourceTypeResolver");
            }

            _resourceTypes = new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase);

            _selectedTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            string[] extensions = new string[]
            {
                "are", "git", "ifo", "ncs",
                "pth", "utc", "utd", "ute",
                "utm", "utp", "uts", "utt",
                "utw"
            };

            foreach (string extension in extensions)
            {
                RegisterResourceType(
                    extension,
                    resourceTypeResolver(extension));
            }
        }

        public int Count
        {
            get { return _selectedTypes.Count; }
        }

        public bool HasSelection
        {
            get { return Count > 0; }
        }

        public Hashtable SelectedResTypes
        {
            get
            {
                if (!HasSelection)
                {
                    return null;
                }

                Hashtable result = new Hashtable();

                foreach (string extension in _selectedTypes)
                {
                    result[_resourceTypes[extension]] = 0;
                }

                return result;
            }
        }

        public string[] AvailableResourceTypes
        {
            get
            {
                string[] result =
                    new string[_resourceTypes.Count];

                _resourceTypes.Keys.CopyTo(result, 0);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        public string[] SelectedResourceTypes
        {
            get
            {
                string[] result =
                    new string[_selectedTypes.Count];

                _selectedTypes.CopyTo(result);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        public void RegisterResourceType(
            string extension,
            int resourceTypeID)
        {
            extension = NormaliseExtension(extension);

            if (resourceTypeID < 0 ||
                resourceTypeID > UInt16.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "resourceTypeID");
            }

            _resourceTypes[extension] = resourceTypeID;
        }

        public void SetSelected(
            string extension,
            bool selected)
        {
            extension = NormaliseExtension(extension);

            if (!_resourceTypes.ContainsKey(extension))
            {
                throw new ArgumentException(
                    "Unsupported resource type: " + extension,
                    "extension");
            }

            if (selected)
            {
                _selectedTypes.Add(extension);
            }
            else
            {
                _selectedTypes.Remove(extension);
            }
        }

        public void Select(string extension)
        {
            SetSelected(extension, true);
        }

        public void Deselect(string extension)
        {
            SetSelected(extension, false);
        }

        public bool IsSelected(string extension)
        {
            return _selectedTypes.Contains(
                NormaliseExtension(extension));
        }

        public void SelectAll()
        {
            foreach (string extension in _resourceTypes.Keys)
            {
                _selectedTypes.Add(extension);
            }
        }

        public void Clear()
        {
            _selectedTypes.Clear();
        }

        public int[] GetSelectedResourceTypeIDs()
        {
            HashSet<int> ids = new HashSet<int>();

            foreach (string extension in _selectedTypes)
            {
                ids.Add(_resourceTypes[extension]);
            }

            int[] result = new int[ids.Count];

            ids.CopyTo(result);
            Array.Sort(result);

            return result;
        }

        private static string NormaliseExtension(string extension)
        {
            if (String.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A resource extension is required.",
                    "extension");
            }

            extension = extension.Trim()
                .TrimStart('.')
                .ToLowerInvariant();

            if (extension.Length == 0)
            {
                throw new ArgumentException(
                    "Invalid resource extension.",
                    "extension");
            }

            return extension;
        }

        private static int GetDefaultResourceTypeID(
            string extension)
        {
            switch (NormaliseExtension(extension))
            {
                case "ncs": return 2010;
                case "are": return 2012;
                case "ifo": return 2014;
                case "git": return 2023;
                case "utc": return 2027;
                case "utt": return 2032;
                case "uts": return 2035;
                case "ute": return 2040;
                case "utd": return 2042;
                case "utp": return 2044;
                case "utm": return 2051;
                case "utw": return 2058;
                case "pth": return 3003;

                default:
                    throw new ArgumentException(
                        "Unknown resource extension.",
                        "extension");
            }
        }
    }
}