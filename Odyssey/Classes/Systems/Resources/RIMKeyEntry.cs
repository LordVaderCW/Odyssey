// Odyssey SDK: RIMKeyEntry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Represents an individual resource entry within
    /// a RIM V1.0 resource archive.
    /// </summary>
    [Serializable]
    public class RIMKeyEntry
    {
        #region Constants

        /// <summary>Stores the entry size.</summary>
        public const int EntrySize = 32;
        /// <summary>Stores the resource name length.</summary>
        public const int ResourceNameLength = 16;

        #endregion

        #region Original Public Fields

        /// <summary>Stores the resource name.</summary>
        public string _ResourceName;
        /// <summary>Stores the res type.</summary>
        public int _ResType;
        /// <summary>Stores the res type str.</summary>
        public string _ResTypeStr;
        /// <summary>Stores the resource id.</summary>
        public int _ResourceID;
        /// <summary>Stores the offset.</summary>
        public int _Offset;
        /// <summary>Stores the length.</summary>
        public int _Length;
        /// <summary>Stores the index.</summary>
        public int _Index;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes an empty resource entry.
        /// </summary>
        public RIMKeyEntry()
        {
            _ResourceName = string.Empty;
            _ResType = 0;
            _ResTypeStr = string.Empty;
            _ResourceID = 0;
            _Offset = 0;
            _Length = 0;
            _Index = -1;
        }

        /// <summary>
        /// Initializes a complete RIM resource entry.
        /// </summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <param name="resType">The res type value.</param>
        /// <param name="resourceID">The resource id value.</param>
        /// <param name="offset">The offset value.</param>
        /// <param name="length">The length value.</param>
        /// <param name="index">The index value.</param>
        public RIMKeyEntry(
            string resourceName,
            int resType,
            int resourceID,
            int offset,
            int length,
            int index)
            : this()
        {
            if (resourceName == null)
            {
                throw new ArgumentNullException(
                    "resourceName");
            }

            _ResourceName = resourceName;
            _ResType = resType;
            _ResourceID = resourceID;
            _Offset = offset;
            _Length = length;
            _Index = index;

            RefreshResourceType();
        }

        #endregion

        #region Resource Properties

        /// <summary>
        /// Gets or sets the resource reference name.
        /// </summary>
        public string ResourceName
        {
            get
            {
                return _ResourceName;
            }
            set
            {
                _ResourceName = value ?? string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the resource type identifier.
        /// </summary>
        public int ResourceTypeID
        {
            get
            {
                return _ResType;
            }
            set
            {
                _ResType = value;

                RefreshResourceType();
            }
        }

        /// <summary>
        /// Returns the unsigned resource type identifier.
        /// </summary>
        [CLSCompliant(false)]
        public uint UnsignedResourceTypeID
        {
            get
            {
                return unchecked((uint)_ResType);
            }
        }

        /// <summary>
        /// Gets or sets the resource identifier.
        /// </summary>
        public int ResourceID
        {
            get
            {
                return _ResourceID;
            }
            set
            {
                _ResourceID = value;
            }
        }

        /// <summary>
        /// Returns the unsigned resource identifier.
        /// </summary>
        [CLSCompliant(false)]
        public uint UnsignedResourceID
        {
            get
            {
                return unchecked((uint)_ResourceID);
            }
        }

        /// <summary>
        /// Gets or sets the resource table index.
        /// </summary>
        public int Index
        {
            get
            {
                return _Index;
            }
            set
            {
                _Index = value;
            }
        }

        /// <summary>
        /// Returns the resource extension.
        /// </summary>
        public string Extension
        {
            get
            {
                return ResourceTypeRegistry.GetExtension(
                    _ResType);
            }
        }

        /// <summary>
        /// Returns the complete resource filename.
        /// </summary>
        public string Filename
        {
            get
            {
                return string.Format(
                    "{0}.{1}",
                    _ResourceName,
                    Extension);
            }
        }

        #endregion

        #region Resource Data Properties

        /// <summary>
        /// Returns the absolute resource data offset.
        /// </summary>
        public long DataOffset
        {
            get
            {
                return unchecked((uint)_Offset);
            }
        }

        /// <summary>
        /// Returns the resource data length in bytes.
        /// </summary>
        public long DataLength
        {
            get
            {
                return unchecked((uint)_Length);
            }
        }

        /// <summary>
        /// Returns the exclusive ending offset of the resource.
        /// </summary>
        public long EndOffset
        {
            get
            {
                return DataOffset + DataLength;
            }
        }

        /// <summary>
        /// Determines whether the resource contains no data.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return DataLength == 0;
            }
        }

        /// <summary>
        /// Determines whether the resource type is registered.
        /// </summary>
        public bool IsKnownResourceType
        {
            get
            {
                return ResourceTypeRegistry.IsKnownResourceType(
                    _ResType);
            }
        }

        #endregion

        #region Resource Operations

        /// <summary>
        /// Refreshes the original resource type string field.
        /// </summary>
        public void RefreshResourceType()
        {
            _ResTypeStr =
                ResourceTypeRegistry.GetExtension(_ResType);
        }

        /// <summary>
        /// Determines whether the resource data lies entirely
        /// within the specified archive length.
        /// </summary>
        /// <param name="archiveLength">The archive length value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsWithinArchive(long archiveLength)
        {
            if (archiveLength < 0)
            {
                return false;
            }

            return DataOffset <= archiveLength &&
                   EndOffset <= archiveLength;
        }

        /// <summary>
        /// Creates an independent copy of this resource entry.
        /// </summary>
        /// <returns>The resulting <c>RIMKeyEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public RIMKeyEntry Clone()
        {
            return new RIMKeyEntry(
                _ResourceName,
                _ResType,
                _ResourceID,
                _Offset,
                _Length,
                _Index);
        }

        /// <summary>
        /// Returns a descriptive representation of the resource.
        /// </summary>
        /// <returns>The value of <c>string.Format( &quot;{0} [{1} bytes]&quot;, Filename, DataLength)</c>.</returns>
        public override string ToString()
        {
            return string.Format(
                "{0} [{1} bytes]",
                Filename,
                DataLength);
        }

        #endregion
    }
}