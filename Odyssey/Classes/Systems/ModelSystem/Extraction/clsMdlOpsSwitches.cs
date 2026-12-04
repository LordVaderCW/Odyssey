// Odyssey SDK: clsMdlOpsSwitches.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.ModelSystem.Extraction
{
    /// <summary>Provides mdl ops switches functionality in the Odyssey.Classes.Systems.ModelSystem.Extraction namespace.</summary>
    public sealed class clsMdlOpsSwitches
    {
        /// <summary>Stores the selected res ref.</summary>
        private string _selectedResRef;
        /// <summary>Stores the model extraction path.</summary>
        private string _modelExtractionPath;

        /// <summary>Stores the available model count.</summary>
        private int _availableModelCount;
        /// <summary>Stores the number to extract.</summary>
        private int _numberToExtract;

        /// <summary>Stores the output format.</summary>
        private ModelOutputFormat _outputFormat;

        /// <summary>Stores the extract animations.</summary>
        private bool _extractAnimations;
        /// <summary>Stores the convert skin.</summary>
        private bool _convertSkin;
        /// <summary>Stores the export textures.</summary>
        private bool _exportTextures;
        /// <summary>Stores the keep intermediate files.</summary>
        private bool _keepIntermediateFiles;
        /// <summary>Stores the export mdl align data.</summary>
        private bool _exportMdlAlignData;

        /// <summary>Initializes a new instance of <c>clsMdlOpsSwitches</c>.</summary>
        public clsMdlOpsSwitches()
        {
            Reset();
        }

        /// <summary>Initializes a new instance of <c>clsMdlOpsSwitches</c>.</summary>
        /// <param name="selectedResRef">The selected res ref value.</param>
        /// <param name="availableModelCount">The available model count value.</param>
        public clsMdlOpsSwitches(
            string selectedResRef,
            int availableModelCount)
            : this()
        {
            ConfigureModelContext(
                selectedResRef,
                availableModelCount);
        }

        /// <summary>Initializes a new instance of <c>clsMdlOpsSwitches</c>.</summary>
        /// <param name="selectedResRef">The selected res ref value.</param>
        /// <param name="availableModelCount">The available model count value.</param>
        /// <param name="extractionPath">The extraction path value.</param>
        public clsMdlOpsSwitches(
            string selectedResRef,
            int availableModelCount,
            string extractionPath)
            : this(selectedResRef, availableModelCount)
        {
            ModelExtractionPath = extractionPath;
        }

        /// <summary>Gets the selected res ref.</summary>
        public string SelectedResRef
        {
            get { return _selectedResRef; }
        }

        /// <summary>Gets the available model count.</summary>
        public int AvailableModelCount
        {
            get { return _availableModelCount; }
        }

        /// <summary>Gets the detected model count.</summary>
        public int DetectedModelCount
        {
            get { return _availableModelCount; }
        }

        /// <summary>Gets or sets the number to extract.</summary>
        public int NumberToExtract
        {
            get { return _numberToExtract; }

            set
            {
                if (value < 1 ||
                    value > _availableModelCount)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _numberToExtract = value;
            }
        }

        /// <summary>Gets the extract all models.</summary>
        public bool ExtractAllModels
        {
            get
            {
                return _numberToExtract ==
                       _availableModelCount;
            }
        }

        /// <summary>Gets the remaining model count.</summary>
        public int RemainingModelCount
        {
            get
            {
                return _availableModelCount -
                       _numberToExtract;
            }
        }

        /// <summary>Gets or sets the model extraction path.</summary>
        public string ModelExtractionPath
        {
            get { return _modelExtractionPath; }

            set
            {
                _modelExtractionPath =
                    (value ?? String.Empty).Trim();
            }
        }

        /// <summary>Gets whether this object has extraction path.</summary>
        public bool HasExtractionPath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    _modelExtractionPath);
            }
        }

        /// <summary>Gets the extraction directory exists.</summary>
        public bool ExtractionDirectoryExists
        {
            get
            {
                return HasExtractionPath &&
                    Directory.Exists(_modelExtractionPath);
            }
        }

        /// <summary>Gets or sets the output format.</summary>
        public ModelOutputFormat OutputFormat
        {
            get { return _outputFormat; }

            set
            {
                if (!Enum.IsDefined(
                    typeof(ModelOutputFormat), value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                _outputFormat = value;

                UpdateMdlOpsDependentOptions();
            }
        }

        /// <summary>Gets the binary mdl mdx only.</summary>
        public bool BinaryMdlMdxOnly
        {
            get
            {
                return _outputFormat ==
                    ModelOutputFormat.BinaryMdlMdx;
            }
        }

        /// <summary>Gets the requires mdl ops.</summary>
        public bool RequiresMdlOps
        {
            get { return !BinaryMdlMdxOnly; }
        }

        /// <summary>Gets or sets the extract animations.</summary>
        public bool ExtractAnimations
        {
            get
            {
                return RequiresMdlOps &&
                    _extractAnimations;
            }

            set { _extractAnimations = value; }
        }

        /// <summary>Gets or sets the convert skin.</summary>
        public bool ConvertSkin
        {
            get
            {
                return RequiresMdlOps && _convertSkin;
            }

            set { _convertSkin = value; }
        }

        /// <summary>Gets or sets the export textures.</summary>
        public bool ExportTextures
        {
            get
            {
                return RequiresMdlOps && _exportTextures;
            }

            set
            {
                _exportTextures =
                    RequiresMdlOps && value;
            }
        }

        /// <summary>Gets or sets the keep intermediate files.</summary>
        public bool KeepIntermediateFiles
        {
            get
            {
                return BinaryMdlMdxOnly ||
                    _keepIntermediateFiles;
            }

            set
            {
                _keepIntermediateFiles =
                    BinaryMdlMdxOnly || value;
            }
        }

        /// <summary>Gets or sets the export mdl align data.</summary>
        public bool ExportMdlAlignData
        {
            get { return _exportMdlAlignData; }
            set { _exportMdlAlignData = value; }
        }

        /// <summary>Gets or sets the mdl align data only.</summary>
        public bool MdlAlignDataOnly
        {
            get { return !_exportMdlAlignData; }
            set { _exportMdlAlignData = !value; }
        }

        /// <summary>Configures model context.</summary>
        /// <param name="selectedResRef">The selected res ref value.</param>
        /// <param name="availableModelCount">The available model count value.</param>
        public void ConfigureModelContext(
            string selectedResRef,
            int availableModelCount)
        {
            _selectedResRef =
                (selectedResRef ?? String.Empty).Trim();

            _availableModelCount =
                Math.Max(1, availableModelCount);

            _numberToExtract = Math.Max(
                1,
                Math.Min(
                    _numberToExtract,
                    _availableModelCount));
        }

        /// <summary>Updates mdl ops dependent options.</summary>
        private void UpdateMdlOpsDependentOptions()
        {
            if (BinaryMdlMdxOnly)
            {
                _exportTextures = false;
                _keepIntermediateFiles = true;
            }
        }

        /// <summary>Selects ascii output.</summary>
        public void SelectAsciiOutput()
        {
            OutputFormat = ModelOutputFormat.Ascii;
        }

        /// <summary>Selects binary output.</summary>
        public void SelectBinaryOutput()
        {
            OutputFormat =
                ModelOutputFormat.BinaryMdlMdx;
        }

        /// <summary>Selects all models.</summary>
        public void SelectAllModels()
        {
            NumberToExtract = _availableModelCount;
        }

        /// <summary>Selects single model.</summary>
        public void SelectSingleModel()
        {
            NumberToExtract = 1;
        }

        /// <summary>Configures conversion.</summary>
        /// <param name="extractAnimations">The extract animations value.</param>
        /// <param name="convertSkin">The convert skin value.</param>
        /// <param name="exportTextures">The export textures value.</param>
        /// <param name="keepIntermediateFiles">The keep intermediate files value.</param>
        public void ConfigureConversion(
            bool extractAnimations,
            bool convertSkin,
            bool exportTextures,
            bool keepIntermediateFiles)
        {
            ExtractAnimations = extractAnimations;
            ConvertSkin = convertSkin;
            ExportTextures = exportTextures;

            KeepIntermediateFiles =
                keepIntermediateFiles;
        }

        /// <summary>Checks extraction directory.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No model extraction path is configured..</exception>
        public void EnsureExtractionDirectory()
        {
            if (!HasExtractionPath)
            {
                throw new InvalidOperationException(
                    "No model extraction path is configured.");
            }

            Directory.CreateDirectory(
                _modelExtractionPath);
        }

        /// <summary>Gets output file path.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>Path.Combine( _modelExtractionPath, resRef + &quot;.&quot; + extension.ToLowerInvariant())</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No extraction path is configured..</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid model resource name.; Expected an MDL or MDX extension..</exception>
        public string GetOutputFilePath(
            string resRef,
            string extension)
        {
            if (!HasExtractionPath)
            {
                throw new InvalidOperationException(
                    "No extraction path is configured.");
            }

            if (String.IsNullOrWhiteSpace(resRef) ||
                resRef.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0 ||
                resRef == "." ||
                resRef == "..")
            {
                throw new ArgumentException(
                    "Invalid model resource name.",
                    "resRef");
            }

            extension =
                (extension ?? String.Empty)
                .Trim()
                .TrimStart('.');

            if (!String.Equals(
                    extension, "mdl",
                    StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(
                    extension, "mdx",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Expected an MDL or MDX extension.",
                    "extension");
            }

            return Path.Combine(
                _modelExtractionPath,
                resRef + "." + extension.ToLowerInvariant());
        }

        /// <summary>Gets mdl output path.</summary>
        /// <returns>The value of <c>GetOutputFilePath( _selectedResRef, &quot;mdl&quot;)</c>.</returns>
        public string GetMdlOutputPath()
        {
            return GetOutputFilePath(
                _selectedResRef, "mdl");
        }

        /// <summary>Gets mdx output path.</summary>
        /// <returns>The value of <c>GetOutputFilePath( _selectedResRef, &quot;mdx&quot;)</c>.</returns>
        public string GetMdxOutputPath()
        {
            return GetOutputFilePath(
                _selectedResRef, "mdx");
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: An extraction path is required.; Invalid model extraction count..</exception>
        public void Validate()
        {
            if (!HasExtractionPath)
            {
                throw new InvalidOperationException(
                    "An extraction path is required.");
            }

            if (_numberToExtract < 1 ||
                _numberToExtract > _availableModelCount)
            {
                throw new InvalidOperationException(
                    "Invalid model extraction count.");
            }

            Path.GetFullPath(_modelExtractionPath);
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            _selectedResRef = String.Empty;
            _modelExtractionPath = String.Empty;

            _availableModelCount = 1;
            _numberToExtract = 1;

            _outputFormat = ModelOutputFormat.Ascii;

            _extractAnimations = false;
            _convertSkin = false;
            _exportTextures = false;
            _keepIntermediateFiles = false;
            _exportMdlAlignData = true;
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(clsMdlOpsSwitches)MemberwiseClone()</c>.</returns>
        public clsMdlOpsSwitches Clone()
        {
            return (clsMdlOpsSwitches)MemberwiseClone();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetInformation()
        {
            return String.Format(
                "Model: {0}\r\n" +
                "Detected models: {1}\r\n" +
                "Models to extract: {2}\r\n" +
                "Output format: {3}\r\n" +
                "Requires MDLOps: {4}\r\n" +
                "Extract animations: {5}\r\n" +
                "Convert skin: {6}\r\n" +
                "Export textures: {7}\r\n" +
                "Keep intermediate files: {8}\r\n" +
                "Export alignment data: {9}\r\n" +
                "Alignment data only: {10}\r\n" +
                "Extraction path: {11}",
                SelectedResRef,
                AvailableModelCount,
                NumberToExtract,
                OutputFormat,
                RequiresMdlOps,
                ExtractAnimations,
                ConvertSkin,
                ExportTextures,
                KeepIntermediateFiles,
                ExportMdlAlignData,
                MdlAlignDataOnly,
                ModelExtractionPath);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }
    }
}