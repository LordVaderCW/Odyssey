using System;
using System.Collections;
using System.Collections.Generic;

using Odyssey.Classes.Global.Settings;

namespace Odyssey.Classes.Systems.Resources.Search
{
    public sealed class clsRefSearchCriteria
    {
        private readonly HashSet<string> _fileTypes;

        private int _kotorVersionIndex;
        private string _searchString;
        private ReferenceSearchScope _scope;

        public clsRefSearchCriteria()
        {
            _fileTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            _kotorVersionIndex = -1;
            _searchString = String.Empty;
            _scope = ReferenceSearchScope.None;

            CaseSensitive = false;
        }

        public clsRefSearchCriteria(
            int kotorVersionIndex,
            string searchString)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;
            SearchString = searchString;
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }

            set
            {
                if (value != -1 &&
                    !clsKotorVersionSelector.IsValidVersion(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _kotorVersionIndex = value;
            }
        }

        public string SearchString
        {
            get { return _searchString; }
            set { _searchString = value ?? String.Empty; }
        }

        public bool CaseSensitive { get; set; }

        public ReferenceSearchScope Scope
        {
            get { return _scope; }

            set
            {
                if ((value & ~ReferenceSearchScope.All) !=
                    ReferenceSearchScope.None)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _scope = value;
            }
        }

        public ReferenceSearchScope EffectiveScope
        {
            get
            {
                ReferenceSearchScope result = _scope;

                if ((result & ReferenceSearchScope.AllBIFs) != 0)
                {
                    result |= ReferenceSearchScope.Templates;
                    result |= ReferenceSearchScope.Scripts;
                }

                return result;
            }
        }

        public bool SearchTemplates
        {
            get
            {
                return HasScope(
                    ReferenceSearchScope.Templates);
            }

            set
            {
                SetScope(
                    ReferenceSearchScope.Templates,
                    value);
            }
        }

        public bool SearchRIMs
        {
            get
            {
                return HasScope(
                    ReferenceSearchScope.RIMs);
            }

            set
            {
                SetScope(
                    ReferenceSearchScope.RIMs,
                    value);
            }
        }

        public bool SearchScripts
        {
            get
            {
                return HasScope(
                    ReferenceSearchScope.Scripts);
            }

            set
            {
                SetScope(
                    ReferenceSearchScope.Scripts,
                    value);
            }
        }

        public bool SearchAllBIFs
        {
            get
            {
                return HasScope(
                    ReferenceSearchScope.AllBIFs);
            }

            set
            {
                SetScope(
                    ReferenceSearchScope.AllBIFs,
                    value);
            }
        }

        public bool CanSearchGFF
        {
            get
            {
                ReferenceSearchScope supported =
                    ReferenceSearchScope.Templates |
                    ReferenceSearchScope.RIMs |
                    ReferenceSearchScope.AllBIFs |
                    ReferenceSearchScope.Override |
                    ReferenceSearchScope.Modules;

                return (EffectiveScope & supported) != 0;
            }
        }

        public bool CanSearchScriptFiles
        {
            get
            {
                return CanSearchGFF ||
                       HasScope(ReferenceSearchScope.Scripts);
            }
        }

        public int FileTypeCount
        {
            get { return _fileTypes.Count; }
        }

        public string[] FileTypes
        {
            get
            {
                string[] result =
                    new string[_fileTypes.Count];

                _fileTypes.CopyTo(result);

                Array.Sort(
                    result,
                    StringComparer.OrdinalIgnoreCase);

                return result;
            }
        }

        public Hashtable htFileTypes
        {
            get
            {
                Hashtable result = new Hashtable(
                    StringComparer.OrdinalIgnoreCase);

                foreach (string extension in _fileTypes)
                {
                    result[extension] = String.Empty;
                }

                return result;
            }
        }

        public StringComparison ComparisonMode
        {
            get
            {
                return CaseSensitive
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;
            }
        }

        public bool HasScope(ReferenceSearchScope scope)
        {
            return scope != ReferenceSearchScope.None &&
                   (EffectiveScope & scope) == scope;
        }

        public void SetScope(
            ReferenceSearchScope scope,
            bool enabled)
        {
            if (enabled)
            {
                Scope = _scope | scope;
            }
            else
            {
                Scope = _scope & ~scope;
            }
        }

        public void AddFileType(string extension)
        {
            _fileTypes.Add(NormaliseExtension(extension));
        }

        public void RemoveFileType(string extension)
        {
            _fileTypes.Remove(NormaliseExtension(extension));
        }

        public bool ContainsFileType(string extension)
        {
            return _fileTypes.Contains(
                NormaliseExtension(extension));
        }

        public void ClearFileTypes()
        {
            _fileTypes.Clear();
        }

        public void SelectAllGFFTypes()
        {
            string[] extensions = new string[]
            {
                "are", "git", "ifo", "gff",
                "dlg", "fac", "jrl", "pth",
                "utc", "utd", "ute", "uti",
                "utm", "utp", "uts", "utt",
                "utw"
            };

            foreach (string extension in extensions)
            {
                AddFileType(extension);
            }
        }

        public void SelectAllScriptTypes()
        {
            AddFileType("nss");
            AddFileType("ncs");
        }

        public void SelectAllFileTypes()
        {
            SelectAllGFFTypes();
            SelectAllScriptTypes();
        }

        public bool Matches(string value)
        {
            if (value == null ||
                String.IsNullOrEmpty(_searchString))
            {
                return false;
            }

            return value.IndexOf(
                _searchString,
                ComparisonMode) >= 0;
        }

        public bool TryValidate(out string error)
        {
            if (!clsKotorVersionSelector.IsValidVersion(
                _kotorVersionIndex))
            {
                error = "Select a valid KotOR game version.";
                return false;
            }

            if (String.IsNullOrWhiteSpace(_searchString))
            {
                error = "Enter a search string.";
                return false;
            }

            if (_scope == ReferenceSearchScope.None)
            {
                error = "Select at least one search scope.";
                return false;
            }

            if (_fileTypes.Count == 0)
            {
                error = "Select at least one resource type.";
                return false;
            }

            foreach (string extension in _fileTypes)
            {
                bool isScript =
                    extension == "nss" ||
                    extension == "ncs";

                if (isScript && !CanSearchScriptFiles)
                {
                    error = "The selected scope does not support scripts.";
                    return false;
                }

                if (!isScript && !CanSearchGFF)
                {
                    error = "The selected scope does not support GFF resources.";
                    return false;
                }
            }

            error = String.Empty;
            return true;
        }

        public void Validate()
        {
            string error;

            if (!TryValidate(out error))
            {
                throw new InvalidOperationException(error);
            }
        }

        public clsRefSearchCriteria Clone()
        {
            clsRefSearchCriteria result =
                new clsRefSearchCriteria();

            result.KotorVersionIndex = KotorVersionIndex;
            result.SearchString = SearchString;
            result.CaseSensitive = CaseSensitive;
            result.Scope = Scope;

            foreach (string extension in _fileTypes)
            {
                result.AddFileType(extension);
            }

            return result;
        }

        private static string NormaliseExtension(
            string extension)
        {
            if (String.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A file extension is required.",
                    "extension");
            }

            extension = extension.Trim()
                .TrimStart('.')
                .ToLowerInvariant();

            if (extension.Length == 0)
            {
                throw new ArgumentException(
                    "Invalid file extension.",
                    "extension");
            }

            return extension;
        }
    }
}