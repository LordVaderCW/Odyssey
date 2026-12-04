// Odyssey SDK: ReferenceSearchResult.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Provides reference search result functionality in the Odyssey.Classes.Systems.Resources.Search namespace.</summary>
    public sealed class ReferenceSearchResult
    {
        /// <summary>Initializes a new instance of <c>ReferenceSearchResult</c>.</summary>
        public ReferenceSearchResult()
        {
            KotorVersionIndex = -1;
            ResourceName = String.Empty;
            ResourceType = String.Empty;
            ArchivePath = String.Empty;
            ResourcePath = String.Empty;
            FieldPath = String.Empty;
            MatchedValue = String.Empty;
            ResourceID = -1;
            LineNumber = -1;
            ByteOffset = -1;
            Scope = ReferenceSearchScope.None;
        }

        /// <summary>Gets or sets the kotor version index.</summary>
        public int KotorVersionIndex { get; set; }

        /// <summary>Gets or sets the resource name.</summary>
        public string ResourceName { get; set; }

        /// <summary>Gets or sets the resource type.</summary>
        public string ResourceType { get; set; }

        /// <summary>Gets or sets the archive path.</summary>
        public string ArchivePath { get; set; }

        /// <summary>Gets or sets the resource path.</summary>
        public string ResourcePath { get; set; }

        /// <summary>Gets or sets the field path.</summary>
        public string FieldPath { get; set; }

        /// <summary>Gets or sets the matched value.</summary>
        public string MatchedValue { get; set; }

        /// <summary>Gets or sets the resource id.</summary>
        public int ResourceID { get; set; }

        /// <summary>Gets or sets the line number.</summary>
        public int LineNumber { get; set; }

        /// <summary>Gets or sets the byte offset.</summary>
        public long ByteOffset { get; set; }

        /// <summary>Gets or sets the scope.</summary>
        public ReferenceSearchScope Scope { get; set; }

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                if (String.IsNullOrEmpty(ResourceType))
                {
                    return ResourceName ?? String.Empty;
                }

                return (ResourceName ?? String.Empty) +
                       "." +
                       ResourceType.TrimStart('.');
            }
        }

        /// <summary>Gets whether the archived resource condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsArchivedResource
        {
            get
            {
                return !String.IsNullOrEmpty(ArchivePath);
            }
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(ReferenceSearchResult)MemberwiseClone()</c>.</returns>
        public ReferenceSearchResult Clone()
        {
            return (ReferenceSearchResult)MemberwiseClone();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public override string ToString()
        {
            string result = FileName;

            if (!String.IsNullOrEmpty(FieldPath))
            {
                result += " : " + FieldPath;
            }

            if (LineNumber > 0)
            {
                result += " (Line " +
                    LineNumber.ToString(
                        CultureInfo.InvariantCulture) +
                    ")";
            }

            return result;
        }
    }
}