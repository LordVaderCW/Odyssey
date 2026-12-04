// Odyssey SDK: clsRefSearchCriteria.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;

using Odyssey.Classes.Global.Settings;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Provides ref search criteria functionality in the Odyssey.Classes.Systems.Resources.Search namespace.</summary>
    public sealed class clsRefSearchCriteria
    {
        /// <summary>Stores the file types.</summary>
        private readonly HashSet<string> _fileTypes;

        /// <summary>Stores the kotor version index.</summary>
        private int _kotorVersionIndex;
        /// <summary>Stores the search string.</summary>
        private string _searchString;
        /// <summary>Stores the scope.</summary>
        private ReferenceSearchScope _scope;

        /// <summary>Initializes a new instance of <c>clsRefSearchCriteria</c>.</summary>
        public clsRefSearchCriteria()
        {
            _fileTypes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            _kotorVersionIndex = -1;
            _searchString = String.Empty;
            _scope = ReferenceSearchScope.None;

            CaseSensitive = false;
        }

        /// <summary>Initializes a new instance of <c>clsRefSearchCriteria</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="searchString">The search string value.</param>
        public clsRefSearchCriteria(
            int kotorVersionIndex,
            string searchString)
            : this()
        {
            KotorVersionIndex = kotorVersionIndex;
            SearchString = searchString;
        }

        /// <summary>Gets or sets the kotor version index.</summary>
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

        /// <summary>Gets or sets the search string.</summary>
        public string SearchString
        {
            get { return _searchString; }
            set { _searchString = value ?? String.Empty; }
        }

        /// <summary>Gets or sets the case sensitive.</summary>
        public bool CaseSensitive { get; set; }

        /// <summary>Gets or sets the scope.</summary>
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

        /// <summary>Gets the effective scope.</summary>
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

        /// <summary>Gets or sets the search templates.</summary>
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

        /// <summary>Gets or sets the search ri ms.</summary>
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

        /// <summary>Gets or sets the search scripts.</summary>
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

        /// <summary>Gets or sets the search all bi fs.</summary>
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

        /// <summary>Gets the can search gff.</summary>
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

        /// <summary>Gets the can search script files.</summary>
        public bool CanSearchScriptFiles
        {
            get
            {
                return CanSearchGFF ||
                       HasScope(ReferenceSearchScope.Scripts);
            }
        }

        /// <summary>Gets the file type count.</summary>
        public int FileTypeCount
        {
            get { return _fileTypes.Count; }
        }

        /// <summary>Gets the file types.</summary>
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

        /// <summary>Gets the ht file types.</summary>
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

        /// <summary>Gets the comparison mode.</summary>
        public StringComparison ComparisonMode
        {
            get
            {
                return CaseSensitive
                    ? StringComparison.Ordinal
                    : StringComparison.OrdinalIgnoreCase;
            }
        }

        /// <summary>Evaluates the HasScope predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="scope">The scope value.</param>
        /// <returns>The value of <c>scope != ReferenceSearchScope.None &amp;&amp; (EffectiveScope &amp; scope) == scope</c>.</returns>
        public bool HasScope(ReferenceSearchScope scope)
        {
            return scope != ReferenceSearchScope.None &&
                   (EffectiveScope & scope) == scope;
        }

        /// <summary>Sets scope.</summary>
        /// <param name="scope">The scope value.</param>
        /// <param name="enabled">The enabled value.</param>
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

        /// <summary>Adds file type.</summary>
        /// <param name="extension">The extension value.</param>
        public void AddFileType(string extension)
        {
            _fileTypes.Add(NormaliseExtension(extension));
        }

        /// <summary>Removes file type.</summary>
        /// <param name="extension">The extension value.</param>
        public void RemoveFileType(string extension)
        {
            _fileTypes.Remove(NormaliseExtension(extension));
        }

        /// <summary>Evaluates the ContainsFileType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>_fileTypes.Contains( NormaliseExtension(extension))</c>.</returns>
        public bool ContainsFileType(string extension)
        {
            return _fileTypes.Contains(
                NormaliseExtension(extension));
        }

        /// <summary>Clears file types.</summary>
        public void ClearFileTypes()
        {
            _fileTypes.Clear();
        }

        /// <summary>Selects all gff types.</summary>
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

        /// <summary>Selects all script types.</summary>
        public void SelectAllScriptTypes()
        {
            AddFileType("nss");
            AddFileType("ncs");
        }

        /// <summary>Selects all file types.</summary>
        public void SelectAllFileTypes()
        {
            SelectAllGFFTypes();
            SelectAllScriptTypes();
        }

        /// <summary>Performs the matches operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Attempts to validate.</summary>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string error;

            if (!TryValidate(out error))
            {
                throw new InvalidOperationException(error);
            }
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Performs the normalise extension operation.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>extension</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A file extension is required.; Invalid file extension..</exception>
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