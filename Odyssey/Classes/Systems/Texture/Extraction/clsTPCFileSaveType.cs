// Odyssey SDK: clsTPCFileSaveType.cs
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

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    /// <summary>Provides tpc file save type functionality in the Odyssey.Classes.Systems.Texture.Extraction namespace.</summary>
    public sealed class clsTPCFileSaveType
    {
        #region Backing Fields

        /// <summary>Stores the detected texture count.</summary>
        private int _detectedTextureCount;
        /// <summary>Stores the number of textures to extract.</summary>
        private int _numberOfTexturesToExtract;
        /// <summary>Stores the save format.</summary>
        private TextureSaveFormat _saveFormat;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsTPCFileSaveType</c>.</summary>
        public clsTPCFileSaveType()
            : this(1, TextureSaveFormat.TPC)
        {
        }

        /// <summary>Initializes a new instance of <c>clsTPCFileSaveType</c>.</summary>
        /// <param name="count">The count value.</param>
        public clsTPCFileSaveType(int count)
            : this(count, TextureSaveFormat.TPC)
        {
        }

        /// <summary>Initializes a new instance of <c>clsTPCFileSaveType</c>.</summary>
        /// <param name="count">The count value.</param>
        /// <param name="format">The format value.</param>
        public clsTPCFileSaveType(
            int count,
            TextureSaveFormat format)
        {
            ConfigureTextureContext(count);
            SaveFormat = format;
        }

        #endregion

        #region Properties

        /// <summary>Gets the detected texture count.</summary>
        public int DetectedTextureCount
        {
            get { return _detectedTextureCount; }
        }

        /// <summary>Gets or sets the number of textures to extract.</summary>
        public int NumberOfTexturesToExtract
        {
            get { return _numberOfTexturesToExtract; }
            set
            {
                if (value < 1 ||
                    value > _detectedTextureCount)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _numberOfTexturesToExtract = value;
            }
        }

        /// <summary>Gets or sets the save format.</summary>
        public TextureSaveFormat SaveFormat
        {
            get { return _saveFormat; }
            set
            {
                if (!Enum.IsDefined(
                    typeof(TextureSaveFormat), value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _saveFormat = value;
            }
        }

        /// <summary>Gets or sets the save type.</summary>
        public string SaveType
        {
            get
            {
                return _saveFormat.ToString()
                    .ToLowerInvariant();
            }
            set
            {
                SetSaveType(value);
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get { return "." + SaveType; }
        }

        /// <summary>Gets the extract all textures.</summary>
        public bool ExtractAllTextures
        {
            get
            {
                return _numberOfTexturesToExtract ==
                    _detectedTextureCount;
            }
        }

        /// <summary>Gets whether this object has multiple textures.</summary>
        public bool HasMultipleTextures
        {
            get { return _detectedTextureCount > 1; }
        }

        /// <summary>Gets the remaining texture count.</summary>
        public int RemainingTextureCount
        {
            get
            {
                return _detectedTextureCount -
                    _numberOfTexturesToExtract;
            }
        }

        /// <summary>Gets whether the tpc condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTPC
        {
            get { return _saveFormat == TextureSaveFormat.TPC; }
        }

        /// <summary>Gets whether the tga condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTGA
        {
            get { return _saveFormat == TextureSaveFormat.TGA; }
        }

        /// <summary>Gets whether the png condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPNG
        {
            get { return _saveFormat == TextureSaveFormat.PNG; }
        }

        /// <summary>Gets whether the jpg condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsJPG
        {
            get { return _saveFormat == TextureSaveFormat.JPG; }
        }

        #endregion

        #region Configuration

        /// <summary>Configures texture context.</summary>
        /// <param name="count">The count value.</param>
        public void ConfigureTextureContext(int count)
        {
            _detectedTextureCount = Math.Max(1, count);
            _numberOfTexturesToExtract = 1;
        }

        /// <summary>Sets save type.</summary>
        /// <param name="saveType">The save type value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A texture save format is required.; saveType.</exception>
        public void SetSaveType(string saveType)
        {
            if (String.IsNullOrWhiteSpace(saveType))
            {
                throw new ArgumentException(
                    "A texture save format is required.",
                    "saveType");
            }

            string format = saveType.Trim()
                .TrimStart('.')
                .ToLowerInvariant();

            switch (format)
            {
                case "tpc":
                    SaveFormat = TextureSaveFormat.TPC;
                    break;

                case "tga":
                    SaveFormat = TextureSaveFormat.TGA;
                    break;

                case "png":
                    SaveFormat = TextureSaveFormat.PNG;
                    break;

                case "jpg":
                case "jpeg":
                    SaveFormat = TextureSaveFormat.JPG;
                    break;

                default:
                    throw new ArgumentException(
                        "Unsupported texture format: " +
                        saveType,
                        "saveType");
            }
        }

        /// <summary>Configures the current object.</summary>
        /// <param name="detectedCount">The detected count value.</param>
        /// <param name="extractionCount">The extraction count value.</param>
        /// <param name="format">The format value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: extractionCount; format.</exception>
        public void Configure(
            int detectedCount,
            int extractionCount,
            TextureSaveFormat format)
        {
            int maximum = Math.Max(1, detectedCount);

            if (extractionCount < 1 ||
                extractionCount > maximum)
            {
                throw new ArgumentOutOfRangeException(
                    "extractionCount");
            }

            if (!Enum.IsDefined(
                typeof(TextureSaveFormat), format))
            {
                throw new ArgumentOutOfRangeException(
                    "format");
            }

            _detectedTextureCount = maximum;
            _numberOfTexturesToExtract = extractionCount;
            _saveFormat = format;
        }

        /// <summary>Selects all textures.</summary>
        public void SelectAllTextures()
        {
            _numberOfTexturesToExtract =
                _detectedTextureCount;
        }

        /// <summary>Selects single texture.</summary>
        public void SelectSingleTexture()
        {
            _numberOfTexturesToExtract = 1;
        }

        /// <summary>Selects tpc.</summary>
        public void SelectTPC()
        {
            SaveFormat = TextureSaveFormat.TPC;
        }

        /// <summary>Selects tga.</summary>
        public void SelectTGA()
        {
            SaveFormat = TextureSaveFormat.TGA;
        }

        /// <summary>Selects png.</summary>
        public void SelectPNG()
        {
            SaveFormat = TextureSaveFormat.PNG;
        }

        /// <summary>Selects jpg.</summary>
        public void SelectJPG()
        {
            SaveFormat = TextureSaveFormat.JPG;
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            _numberOfTexturesToExtract = 1;
            _saveFormat = TextureSaveFormat.TPC;
        }

        #endregion

        #region Information

        /// <summary>Gets supported formats.</summary>
        /// <returns>The value of <c>(TextureSaveFormat[])Enum.GetValues( typeof(TextureSaveFormat))</c>.</returns>
        public static TextureSaveFormat[] GetSupportedFormats()
        {
            return (TextureSaveFormat[])Enum.GetValues(
                typeof(TextureSaveFormat));
        }

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetInformation()
        {
            return String.Format(
                "Detected textures: {0}{3}" +
                "Textures to extract: {1}{3}" +
                "Save format: {2}",
                DetectedTextureCount,
                NumberOfTexturesToExtract,
                SaveType,
                Environment.NewLine);
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public clsTPCFileSaveType Clone()
        {
            clsTPCFileSaveType result =
                new clsTPCFileSaveType();

            result.Configure(
                DetectedTextureCount,
                NumberOfTexturesToExtract,
                SaveFormat);

            return result;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}
