using System;
using System.IO;

namespace Odyssey.Classes.Systems.ModelSystem.Extraction
{
    public sealed class clsMdlOpsSwitches
    {
        private string _selectedResRef;
        private string _modelExtractionPath;

        private int _availableModelCount;
        private int _numberToExtract;

        private ModelOutputFormat _outputFormat;

        private bool _extractAnimations;
        private bool _convertSkin;
        private bool _exportTextures;
        private bool _keepIntermediateFiles;
        private bool _exportMdlAlignData;

        public clsMdlOpsSwitches()
        {
            Reset();
        }

        public clsMdlOpsSwitches(
            string selectedResRef,
            int availableModelCount)
            : this()
        {
            ConfigureModelContext(
                selectedResRef,
                availableModelCount);
        }

        public clsMdlOpsSwitches(
            string selectedResRef,
            int availableModelCount,
            string extractionPath)
            : this(selectedResRef, availableModelCount)
        {
            ModelExtractionPath = extractionPath;
        }

        public string SelectedResRef
        {
            get { return _selectedResRef; }
        }

        public int AvailableModelCount
        {
            get { return _availableModelCount; }
        }

        public int DetectedModelCount
        {
            get { return _availableModelCount; }
        }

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

        public bool ExtractAllModels
        {
            get
            {
                return _numberToExtract ==
                       _availableModelCount;
            }
        }

        public int RemainingModelCount
        {
            get
            {
                return _availableModelCount -
                       _numberToExtract;
            }
        }

        public string ModelExtractionPath
        {
            get { return _modelExtractionPath; }

            set
            {
                _modelExtractionPath =
                    (value ?? String.Empty).Trim();
            }
        }

        public bool HasExtractionPath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    _modelExtractionPath);
            }
        }

        public bool ExtractionDirectoryExists
        {
            get
            {
                return HasExtractionPath &&
                    Directory.Exists(_modelExtractionPath);
            }
        }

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

        public bool BinaryMdlMdxOnly
        {
            get
            {
                return _outputFormat ==
                    ModelOutputFormat.BinaryMdlMdx;
            }
        }

        public bool RequiresMdlOps
        {
            get { return !BinaryMdlMdxOnly; }
        }

        public bool ExtractAnimations
        {
            get
            {
                return RequiresMdlOps &&
                    _extractAnimations;
            }

            set { _extractAnimations = value; }
        }

        public bool ConvertSkin
        {
            get
            {
                return RequiresMdlOps && _convertSkin;
            }

            set { _convertSkin = value; }
        }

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

        public bool ExportMdlAlignData
        {
            get { return _exportMdlAlignData; }
            set { _exportMdlAlignData = value; }
        }

        public bool MdlAlignDataOnly
        {
            get { return !_exportMdlAlignData; }
            set { _exportMdlAlignData = !value; }
        }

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

        private void UpdateMdlOpsDependentOptions()
        {
            if (BinaryMdlMdxOnly)
            {
                _exportTextures = false;
                _keepIntermediateFiles = true;
            }
        }

        public void SelectAsciiOutput()
        {
            OutputFormat = ModelOutputFormat.Ascii;
        }

        public void SelectBinaryOutput()
        {
            OutputFormat =
                ModelOutputFormat.BinaryMdlMdx;
        }

        public void SelectAllModels()
        {
            NumberToExtract = _availableModelCount;
        }

        public void SelectSingleModel()
        {
            NumberToExtract = 1;
        }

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

        public string GetMdlOutputPath()
        {
            return GetOutputFilePath(
                _selectedResRef, "mdl");
        }

        public string GetMdxOutputPath()
        {
            return GetOutputFilePath(
                _selectedResRef, "mdx");
        }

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

        public clsMdlOpsSwitches Clone()
        {
            return (clsMdlOpsSwitches)MemberwiseClone();
        }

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

        public override string ToString()
        {
            return GetInformation();
        }
    }
}