using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Texture.Extraction
{
    public sealed class clsTPCFileSaveType
    {
        #region Backing Fields

        private int _detectedTextureCount;
        private int _numberOfTexturesToExtract;
        private TextureSaveFormat _saveFormat;

        #endregion

        #region Constructors

        public clsTPCFileSaveType()
            : this(1, TextureSaveFormat.TPC)
        {
        }

        public clsTPCFileSaveType(int count)
            : this(count, TextureSaveFormat.TPC)
        {
        }

        public clsTPCFileSaveType(
            int count,
            TextureSaveFormat format)
        {
            ConfigureTextureContext(count);
            SaveFormat = format;
        }

        #endregion

        #region Properties

        public int DetectedTextureCount
        {
            get { return _detectedTextureCount; }
        }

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

        public string FileExtension
        {
            get { return "." + SaveType; }
        }

        public bool ExtractAllTextures
        {
            get
            {
                return _numberOfTexturesToExtract ==
                    _detectedTextureCount;
            }
        }

        public bool HasMultipleTextures
        {
            get { return _detectedTextureCount > 1; }
        }

        public int RemainingTextureCount
        {
            get
            {
                return _detectedTextureCount -
                    _numberOfTexturesToExtract;
            }
        }

        public bool IsTPC
        {
            get { return _saveFormat == TextureSaveFormat.TPC; }
        }

        public bool IsTGA
        {
            get { return _saveFormat == TextureSaveFormat.TGA; }
        }

        public bool IsPNG
        {
            get { return _saveFormat == TextureSaveFormat.PNG; }
        }

        public bool IsJPG
        {
            get { return _saveFormat == TextureSaveFormat.JPG; }
        }

        #endregion

        #region Configuration

        public void ConfigureTextureContext(int count)
        {
            _detectedTextureCount = Math.Max(1, count);
            _numberOfTexturesToExtract = 1;
        }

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

        public void SelectAllTextures()
        {
            _numberOfTexturesToExtract =
                _detectedTextureCount;
        }

        public void SelectSingleTexture()
        {
            _numberOfTexturesToExtract = 1;
        }

        public void SelectTPC()
        {
            SaveFormat = TextureSaveFormat.TPC;
        }

        public void SelectTGA()
        {
            SaveFormat = TextureSaveFormat.TGA;
        }

        public void SelectPNG()
        {
            SaveFormat = TextureSaveFormat.PNG;
        }

        public void SelectJPG()
        {
            SaveFormat = TextureSaveFormat.JPG;
        }

        public void Reset()
        {
            _numberOfTexturesToExtract = 1;
            _saveFormat = TextureSaveFormat.TPC;
        }

        #endregion

        #region Information

        public static TextureSaveFormat[] GetSupportedFormats()
        {
            return (TextureSaveFormat[])Enum.GetValues(
                typeof(TextureSaveFormat));
        }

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

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}
