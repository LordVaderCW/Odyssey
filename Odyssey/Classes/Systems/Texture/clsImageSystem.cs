using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using Odyssey.Classes.Systems.Texture.Decoding;
using Odyssey.Classes.Systems.FileFormats.Media;

namespace Odyssey.Classes.Systems.Texture
{
    // #########################################################################
    // Odyssey Image System
    // Copyright (C) 2026. LordVaderCW.
    //
    // Supported image systems:
    //
    // JPG  - JPEG image loading and writing.
    // PNG  - PNG image loading and writing.
    // TGA  - TGA image loading, writing and RLE compression.
    // TPC  - Native Odyssey Engine texture decoding and preservation.
    // DXT  - Managed DXT1 and DXT5 decoding through clsTPCSystem.
    // TXI  - Texture information loading and writing.
    //
    // Architectural improvements:
    //
    // 1. Independent image format subsystems.
    // 2. No Windows Forms dependencies.
    // 3. No Microsoft.VisualBasic dependencies.
    // 4. No native TpcTool dependency for managed DXT decoding.
    // 5. Original TPC resource preservation.
    // 6. Correct bitmap stride handling.
    // 7. Standardized BGR and BGRA pixel buffers.
    // 8. TGA RLE compression support.
    // 9. Standard image importing and conversion.
    // 10. TXI metadata preservation.
    //
    // Compatibility:
    //
    // C# 4.0
    // .NET Framework 4.0
    // Visual Studio 2010
    // #########################################################################

    public class clsImageSystem
    {
        #region Image Format Systems

        private readonly clsJPGSystem _jpgSystem;
        private readonly clsPNGSystem _pngSystem;
        private readonly clsTGASystem _tgaSystem;
        private readonly clsTPCSystem _tpcSystem;
        private readonly clsTXISystem _txiSystem;

        // DXT1 and DXT5 decoding is handled internally
        // by clsTPCSystem through the managed decoder.

        #endregion

        #region Constructors

        public clsImageSystem()
        {
            this._jpgSystem = new clsJPGSystem();
            this._pngSystem = new clsPNGSystem();
            this._tgaSystem = new clsTGASystem();
            this._tpcSystem = new clsTPCSystem();
            this._txiSystem = new clsTXISystem();

            this.Clear();
        }

        #endregion

        #region Image System Accessors

        public clsJPGSystem JPGSystem
        {
            get { return this._jpgSystem; }
        }

        public clsPNGSystem PNGSystem
        {
            get { return this._pngSystem; }
        }

        public clsTGASystem TGASystem
        {
            get { return this._tgaSystem; }
        }

        public clsTPCSystem TPCSystem
        {
            get { return this._tpcSystem; }
        }

        public clsTXISystem TXISystem
        {
            get { return this._txiSystem; }
        }

        #endregion

        #region Image Properties

        public byte[] PxData { get; set; }

        public byte[] TPCData { get; set; }

        public byte[] OriginalTPCData { get; set; }

        public byte[] PixelData { get; set; }

        public short XSize { get; set; }

        public short YSize { get; set; }

        public short BitsPerPixel { get; set; }

        public string FileName { get; set; }

        public string SourceFormat { get; private set; }

        public bool NeedToFlipForWriting { get; set; }

        public int DataSize { get; set; }

        public int Encoding { get; set; }

        public int MipMapCount { get; set; }

        public int DecodeCommand { get; set; }

        public byte Flag1 { get; set; }

        public byte Flag2 { get; set; }

        public byte Flag3 { get; set; }

        public byte Flag4 { get; set; }

        public string ImageInfoText { get; private set; }

        public bool UseTGARLECompression { get; set; }

        #endregion

        #region Calculated Properties

        public bool HasPixelData
        {
            get
            {
                return this.PixelData != null &&
                       this.PixelData.Length > 0;
            }
        }

        public bool HasTPCData
        {
            get
            {
                return this.TPCData != null &&
                       this.TPCData.Length > 0;
            }
        }

        public bool HasOriginalTPCData
        {
            get
            {
                return this.OriginalTPCData != null &&
                       this.OriginalTPCData.Length > 0;
            }
        }

        public bool HasImageInfo
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    this.ImageInfoText);
            }
        }

        public bool IsImageLoaded
        {
            get
            {
                return this.HasPixelData &&
                       this.XSize > 0 &&
                       this.YSize > 0;
            }
        }

        public bool HasAlpha
        {
            get
            {
                return this.BitsPerPixel == 32;
            }
        }

        public bool IsCompressedTPC
        {
            get
            {
                return this.SourceFormat == "TPC" &&
                       this.DataSize > 0;
            }
        }

        public bool IsDXT1
        {
            get
            {
                return this.IsCompressedTPC &&
                       this.Encoding == 2;
            }
        }

        public bool IsDXT5
        {
            get
            {
                return this.IsCompressedTPC &&
                       this.Encoding == 4;
            }
        }

        public int Width
        {
            get { return this.XSize; }
        }

        public int Height
        {
            get { return this.YSize; }
        }

        public int BytesPerPixel
        {
            get
            {
                return this.BitsPerPixel / 8;
            }
        }

        public int Stride
        {
            get
            {
                return checked(
                    this.XSize * this.BytesPerPixel);
            }
        }

        public int PixelCount
        {
            get
            {
                return checked(
                    (int)this.XSize * (int)this.YSize);
            }
        }

        public int PixelDataSize
        {
            get
            {
                return this.PixelData == null
                    ? 0
                    : this.PixelData.Length;
            }
        }

        public int OriginalTPCSize
        {
            get
            {
                return this.OriginalTPCData == null
                    ? 0
                    : this.OriginalTPCData.Length;
            }
        }

        public PixelFormat ImagePixelFormat
        {
            get
            {
                switch (this.BitsPerPixel)
                {
                    case 24:
                        return PixelFormat.Format24bppRgb;

                    case 32:
                        return PixelFormat.Format32bppArgb;

                    default:
                        return PixelFormat.Undefined;
                }
            }
        }

        public string CompressionName
        {
            get
            {
                if (this.IsDXT1)
                {
                    return "DXT1";
                }

                if (this.IsDXT5)
                {
                    return "DXT5";
                }

                if (this.IsCompressedTPC)
                {
                    return "Unknown TPC Compression";
                }

                return "Uncompressed Pixel Buffer";
            }
        }

        #endregion

        #region Data Initialization

        public void SetupPixelArray(Array data)
        {
            this.PxData = CopyByteArray(data);
        }

        public void SetupTPCData(
            Array data,
            string filename)
        {
            byte[] buffer = CopyByteArray(data);

            if (buffer.Length < 128)
            {
                throw new InvalidDataException(
                    "The TPC resource header is incomplete.");
            }

            byte[] originalBuffer =
                (byte[])buffer.Clone();

            this.Clear();

            this.TPCData = buffer;

            this.OriginalTPCData = originalBuffer;

            this.FileName = filename ?? string.Empty;

            this.SourceFormat = "TPC";
        }

        public void SetupPixelData(
            byte[] pixelData,
            int width,
            int height,
            int bitsPerPixel,
            string filename)
        {
            ValidatePixelBuffer(
                pixelData,
                width,
                height,
                bitsPerPixel);

            int requiredLength = checked(
                width * height * (bitsPerPixel / 8));

            byte[] buffer = new byte[requiredLength];

            Buffer.BlockCopy(
                pixelData,
                0,
                buffer,
                0,
                requiredLength);

            this.Clear();

            this.PixelData = buffer;

            this.XSize = checked((short)width);

            this.YSize = checked((short)height);

            this.BitsPerPixel =
                checked((short)bitsPerPixel);

            this.FileName =
                filename ?? string.Empty;

            this.SourceFormat = "RAW";

            this.DataSize = requiredLength;

            this.MipMapCount = 1;

            this.NeedToFlipForWriting = false;
        }

        private static byte[] CopyByteArray(Array data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            byte[] buffer = data as byte[];

            if (buffer == null)
            {
                throw new ArgumentException(
                    "The supplied array must be a byte array.",
                    "data");
            }

            return (byte[])buffer.Clone();
        }

        #endregion

        #region Automatic Image Loading

        public void LoadImageFile(string filepath)
        {
            ValidateInputPath(filepath);

            string formatName =
                Path.GetExtension(filepath);

            this.LoadImageData(
                File.ReadAllBytes(filepath),
                formatName,
                Path.GetFileName(filepath));
        }

        public void LoadImageData(
            byte[] imageData,
            string formatName,
            string filename)
        {
            ValidateImageData(imageData);

            switch (NormalizeFormat(formatName))
            {
                case "JPG":
                    this.ImportJPGImage(
                        imageData,
                        filename);
                    break;

                case "PNG":
                    this.ImportPNGImage(
                        imageData,
                        filename);
                    break;

                case "TGA":
                    this.ImportTGAImage(
                        imageData,
                        filename);
                    break;

                case "TPC":
                    this.ImportTPCImage(
                        imageData,
                        filename);
                    break;

                case "TXI":
                    this.ImportTXIData(imageData);
                    break;

                default:
                    throw new NotSupportedException(
                        "Unsupported image format: " +
                        formatName);
            }
        }

        #endregion

        #region TPC Loading

        public void LoadTPCFile(string filepath)
        {
            ValidateInputPath(filepath);

            this.SetupTPCData(
                File.ReadAllBytes(filepath),
                Path.GetFileName(filepath));
        }

        public clsImageDecodeResult ImportTPCImage(
            string filepath)
        {
            this.LoadTPCFile(filepath);

            return this.DecodeImage();
        }

        public clsImageDecodeResult ImportTPCImage(
            byte[] imageData,
            string filename)
        {
            this.SetupTPCData(
                imageData,
                filename);

            return this.DecodeImage();
        }

        #endregion

        #region TPC and DXT Decoding

        public clsImageDecodeResult DecodeImage()
        {
            // Always decode from the original complete TPC
            // resource when it is available.
            //
            // This prevents repeated decoding from attempting
            // to interpret a headerless payload as a TPC file.

            byte[] sourceData =
                this.OriginalTPCData ?? this.TPCData;

            if (sourceData == null)
            {
                throw new InvalidOperationException(
                    "No TPC image has been loaded.");
            }

            if (sourceData.Length < 128)
            {
                throw new InvalidDataException(
                    "The TPC resource header is incomplete.");
            }

            // clsTPCSystem handles:
            //
            // Uncompressed RGB.
            // Uncompressed RGBA.
            // Managed DXT1 decompression.
            // Managed DXT5 decompression.
            // Mipmap information.
            // Embedded TXI information.

            clsImageDecodeResult result =
                this._tpcSystem.Decode(sourceData);

            if (result == null)
            {
                throw new InvalidDataException(
                    "The TPC decoder returned no result.");
            }

            int bitsPerPixel = checked(
                result.BytesPerPixel * 8);

            ValidatePixelBuffer(
                result.PixelData,
                result.XSize,
                result.YSize,
                bitsPerPixel);

            int requiredLength = checked(
                result.XSize *
                result.YSize *
                result.BytesPerPixel);

            byte[] decodedPixels;

            if (result.PixelData.Length == requiredLength)
            {
                decodedPixels = result.PixelData;
            }
            else
            {
                // Exclude any additional mipmap data or
                // trailing bytes from the base image buffer.

                decodedPixels = new byte[requiredLength];

                Buffer.BlockCopy(
                    result.PixelData,
                    0,
                    decodedPixels,
                    0,
                    requiredLength);
            }

            if (!this.HasOriginalTPCData)
            {
                this.OriginalTPCData =
                    (byte[])sourceData.Clone();
            }

            this.TPCData = result.TPCData;

            this.PixelData = decodedPixels;

            this.XSize = result.XSize;

            this.YSize = result.YSize;

            this.BitsPerPixel =
                checked((short)bitsPerPixel);

            this.NeedToFlipForWriting =
                result.NeedToFlipForWriting;

            this.DataSize = result.DataSize;

            this.Encoding = result.Encoding;

            this.MipMapCount = result.MipMapCount;

            this.Flag1 = result.Flag1;
            this.Flag2 = result.Flag2;
            this.Flag3 = result.Flag3;
            this.Flag4 = result.Flag4;

            this.ImageInfoText =
                result.ImageInfoText ?? string.Empty;

            this.SourceFormat = "TPC";

            this.DecodeCommand = 0;

            // Preserve the original decoder command values
            // for compatibility and diagnostic purposes.

            if (result.DataSize > 0)
            {
                switch (result.Encoding)
                {
                    case 2:
                        this.DecodeCommand = 1;
                        break;

                    case 4:
                        this.DecodeCommand = 5;
                        break;
                }
            }

            result.PixelData = decodedPixels;

            return result;
        }

        #endregion

        #region Standard Image Loading

        // These methods return independent Image objects.
        // They do not modify the current image system state.
        //
        // The calling application owns the returned Image
        // and is responsible for disposing of it.

        public Image LoadJPGImage(byte[] imageData)
        {
            ValidateImageData(imageData);

            return this._jpgSystem.LoadImage(imageData);
        }

        public Image LoadJPGImage(string filepath)
        {
            ValidateInputPath(filepath);

            return this.LoadJPGImage(
                File.ReadAllBytes(filepath));
        }

        public Image LoadPNGImage(byte[] imageData)
        {
            ValidateImageData(imageData);

            return this._pngSystem.LoadImage(imageData);
        }

        public Image LoadPNGImage(string filepath)
        {
            ValidateInputPath(filepath);

            return this.LoadPNGImage(
                File.ReadAllBytes(filepath));
        }

        public Image LoadTGAImage(byte[] imageData)
        {
            ValidateImageData(imageData);

            return this._tgaSystem.LoadImage(imageData);
        }

        public Image LoadTGAImage(string filepath)
        {
            ValidateInputPath(filepath);

            return this._tgaSystem.LoadImage(filepath);
        }

        #endregion

        #region JPG Image Importing

        public void ImportJPGImage(string filepath)
        {
            ValidateInputPath(filepath);

            this.ImportJPGImage(
                File.ReadAllBytes(filepath),
                Path.GetFileName(filepath));
        }

        public void ImportJPGImage(
            byte[] imageData,
            string filename)
        {
            using (Image image =
                this.LoadJPGImage(imageData))
            {
                this.ImportStandardImage(
                    image,
                    filename,
                    "JPG",
                    false);
            }
        }

        #endregion

        #region PNG Image Importing

        public void ImportPNGImage(string filepath)
        {
            ValidateInputPath(filepath);

            this.ImportPNGImage(
                File.ReadAllBytes(filepath),
                Path.GetFileName(filepath));
        }

        public void ImportPNGImage(
            byte[] imageData,
            string filename)
        {
            using (Image image =
                this.LoadPNGImage(imageData))
            {
                // Use BGRA to preserve PNG transparency.

                this.ImportStandardImage(
                    image,
                    filename,
                    "PNG",
                    true);
            }
        }

        #endregion

        #region TGA Image Importing

        public clsTGADecodeResult ImportTGAImage(
            string filepath)
        {
            ValidateInputPath(filepath);

            return this.ImportTGAImage(
                File.ReadAllBytes(filepath),
                Path.GetFileName(filepath));
        }

        public clsTGADecodeResult ImportTGAImage(
            byte[] imageData,
            string filename)
        {
            ValidateImageData(imageData);

            clsTGADecodeResult result =
                this._tgaSystem.Decode(imageData);

            if (result == null)
            {
                throw new InvalidDataException(
                    "The TGA decoder returned no result.");
            }

            ValidatePixelBuffer(
                result.PixelData,
                result.Width,
                result.Height,
                result.BitsPerPixel);

            this.Clear();

            this.PixelData = result.PixelData;

            this.XSize =
                checked((short)result.Width);

            this.YSize =
                checked((short)result.Height);

            this.BitsPerPixel =
                checked((short)result.BitsPerPixel);

            this.FileName =
                filename ?? string.Empty;

            this.SourceFormat = "TGA";

            this.DataSize = result.DataSize;

            this.MipMapCount = 1;

            // clsTGASystem normalizes the source image
            // to top-left origin during decoding.

            this.NeedToFlipForWriting = false;

            return result;
        }

        #endregion

        #region Standard Image Importing

        public void ImportImage(
            Image image,
            string filename)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            this.ImportStandardImage(
                image,
                filename,
                "RAW",
                true);
        }

        private void ImportStandardImage(
            Image image,
            string filename,
            string sourceFormat,
            bool preserveAlpha)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            int width = image.Width;
            int height = image.Height;

            ValidateDimensions(width, height);

            int bitsPerPixel =
                preserveAlpha ? 32 : 24;

            int bytesPerPixel =
                bitsPerPixel / 8;

            PixelFormat pixelFormat =
                preserveAlpha
                ? PixelFormat.Format32bppArgb
                : PixelFormat.Format24bppRgb;

            int stride = checked(
                width * bytesPerPixel);

            int bufferLength = checked(
                stride * height);

            byte[] pixels = new byte[bufferLength];

            // Normalize the image into a known pixel format.
            //
            // This also supports indexed source images
            // without retaining palette dependencies.

            using (Bitmap bitmap = new Bitmap(
                width,
                height,
                pixelFormat))
            {
                using (Graphics graphics =
                    Graphics.FromImage(bitmap))
                {
                    graphics.CompositingMode =
                        CompositingMode.SourceCopy;

                    graphics.DrawImage(
                        image,
                        new Rectangle(
                            0,
                            0,
                            width,
                            height),
                        0,
                        0,
                        width,
                        height,
                        GraphicsUnit.Pixel);
                }

                Rectangle rectangle = new Rectangle(
                    0,
                    0,
                    width,
                    height);

                BitmapData bitmapData = bitmap.LockBits(
                    rectangle,
                    ImageLockMode.ReadOnly,
                    pixelFormat);

                try
                {
                    for (int y = 0; y < height; y++)
                    {
                        IntPtr source = IntPtr.Add(
                            bitmapData.Scan0,
                            checked(y * bitmapData.Stride));

                        Marshal.Copy(
                            source,
                            pixels,
                            y * stride,
                            stride);
                    }
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }
            }

            this.Clear();

            this.PixelData = pixels;

            this.XSize = checked((short)width);

            this.YSize = checked((short)height);

            this.BitsPerPixel =
                checked((short)bitsPerPixel);

            this.FileName =
                filename ?? string.Empty;

            this.SourceFormat = sourceFormat;

            this.DataSize = pixels.Length;

            this.MipMapCount = 1;

            this.NeedToFlipForWriting = false;
        }

        #endregion

        #region TXI Information Loading

        public string LoadTXIFile(string filepath)
        {
            ValidateInputPath(filepath);

            string text = File.ReadAllText(
                filepath,
                System.Text.Encoding.ASCII);

            this.SetImageInfoText(text);

            return this.ImageInfoText;
        }

        public string ImportTXIData(byte[] txiData)
        {
            if (txiData == null)
            {
                throw new ArgumentNullException("txiData");
            }

            string text =
                System.Text.Encoding.ASCII.GetString(
                    txiData);

            this.SetImageInfoText(text);

            return this.ImageInfoText;
        }

        public void SetImageInfoText(string text)
        {
            this.ImageInfoText =
                text ?? string.Empty;
        }

        public void ClearImageInfoText()
        {
            this.ImageInfoText = string.Empty;
        }

        #endregion

        #region TGA Image Writing

        public void WriteTGAFile(string outputPath)
        {
            this.WriteTGAFile(
                outputPath,
                this.UseTGARLECompression);
        }

        public void WriteTGAFile(
            string outputPath,
            bool useRLECompression)
        {
            this.EnsurePixelData();

            string fullPath =
                PrepareOutputPath(outputPath);

            this._tgaSystem.WriteFile(
                fullPath,
                this.XSize,
                this.YSize,
                this.BitsPerPixel,
                this.PixelData,
                useRLECompression);
        }

        #endregion

        #region PNG Image Writing

        public void WritePNGFile(string outputPath)
        {
            this.EnsurePixelData();

            string fullPath =
                PrepareOutputPath(outputPath);

            using (Bitmap bitmap =
                this.CreateBitmap())
            {
                this._pngSystem.WriteFile(
                    fullPath,
                    bitmap);
            }
        }

        #endregion

        #region JPG Image Writing

        public void WriteJPGFile(string outputPath)
        {
            this.WriteJPGFile(
                outputPath,
                Color.Black);
        }

        public void WriteJPGFile(
            string outputPath,
            Color backgroundColor)
        {
            this.EnsurePixelData();

            string fullPath =
                PrepareOutputPath(outputPath);

            using (Bitmap sourceBitmap =
                this.CreateBitmap())
            {
                // JPEG does not support alpha channels.
                //
                // Composite transparent pixels against
                // an explicitly defined background.

                using (Bitmap outputBitmap = new Bitmap(
                    sourceBitmap.Width,
                    sourceBitmap.Height,
                    PixelFormat.Format24bppRgb))
                {
                    using (Graphics graphics =
                        Graphics.FromImage(outputBitmap))
                    {
                        graphics.Clear(backgroundColor);

                        graphics.CompositingMode =
                            CompositingMode.SourceOver;

                        graphics.DrawImageUnscaled(
                            sourceBitmap,
                            0,
                            0);
                    }

                    this._jpgSystem.WriteFile(
                        fullPath,
                        outputBitmap);
                }
            }
        }

        #endregion

        #region TPC Image Writing

        public void WriteTPCFile(string outputPath)
        {
            // Export the complete original TPC resource.
            //
            // Never export decoded pixels or a headerless
            // TPC payload as a complete TPC file.

            if (!this.HasOriginalTPCData)
            {
                throw new InvalidOperationException(
                    "No original TPC resource is available. " +
                    "Encoding new TPC textures is not supported.");
            }

            if (this.OriginalTPCData.Length < 128)
            {
                throw new InvalidDataException(
                    "The original TPC resource is incomplete.");
            }

            string fullPath =
                PrepareOutputPath(outputPath);

            this._tpcSystem.WriteFile(
                fullPath,
                this.OriginalTPCData);
        }

        #endregion

        #region TXI Information Writing

        public void WriteTXIFile(
            string outputPath,
            string text)
        {
            string fullPath =
                PrepareOutputPath(outputPath);

            this._txiSystem.WriteFile(
                fullPath,
                text ?? string.Empty);
        }

        public void WriteTXIFile(string outputPath)
        {
            this.WriteTXIFile(
                outputPath,
                this.ImageInfoText);
        }

        #endregion

        #region Automatic Image Exporting

        public void ExportImage(
            string outputPath,
            string formatName)
        {
            switch (NormalizeFormat(formatName))
            {
                case "TGA":
                    this.WriteTGAFile(outputPath);
                    break;

                case "PNG":
                    this.WritePNGFile(outputPath);
                    break;

                case "JPG":
                    this.WriteJPGFile(outputPath);
                    break;

                case "TPC":
                    this.WriteTPCFile(outputPath);
                    break;

                case "TXI":
                    this.WriteTXIFile(outputPath);
                    break;

                default:
                    throw new NotSupportedException(
                        "Unsupported image export format: " +
                        formatName);
            }
        }

        public void ExportImage(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");
            }

            this.ExportImage(
                outputPath,
                Path.GetExtension(outputPath));
        }

        public void ExportImageWithTXI(
            string outputPath,
            string formatName)
        {
            string format =
                NormalizeFormat(formatName);

            if (format == "TXI")
            {
                throw new ArgumentException(
                    "An image export format is required.",
                    "formatName");
            }

            this.ExportImage(
                outputPath,
                format);

            if (this.HasImageInfo)
            {
                string txiPath =
                    Path.ChangeExtension(
                        outputPath,
                        ".txi");

                if (string.Equals(
                    Path.GetFullPath(outputPath),
                    Path.GetFullPath(txiPath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The TXI output path conflicts with " +
                        "the image output path.");
                }

                this.WriteTXIFile(txiPath);
            }
        }

        #endregion

        #region Format Information

        public static bool IsSupportedImageFormat(
            string formatName)
        {
            if (string.IsNullOrWhiteSpace(formatName))
            {
                return false;
            }

            switch (NormalizeFormat(formatName))
            {
                case "JPG":
                case "PNG":
                case "TGA":
                case "TPC":
                case "TXI":
                    return true;

                default:
                    return false;
            }
        }

        public bool CanExport(string formatName)
        {
            if (!IsSupportedImageFormat(formatName))
            {
                return false;
            }

            switch (NormalizeFormat(formatName))
            {
                case "TPC":
                    return this.HasOriginalTPCData &&
                           this.OriginalTPCData.Length >= 128;

                case "TXI":
                    return true;

                case "JPG":
                case "PNG":
                case "TGA":

                    return this.IsImageLoaded &&
                           (this.BitsPerPixel == 24 ||
                            this.BitsPerPixel == 32) &&
                           this.PixelData.LongLength >=
                           (long)this.XSize *
                           this.YSize *
                           this.BytesPerPixel;

                default:
                    return false;
            }
        }

        public static string[] GetSupportedImageFormats()
        {
            return new string[]
            {
                "JPG",
                "PNG",
                "TGA",
                "TPC",
                "TXI"
            };
        }

        public string DefaultExportName(
            string formatName)
        {
            string baseName =
                Path.GetFileNameWithoutExtension(
                    this.FileName);

            if (string.IsNullOrEmpty(baseName))
            {
                baseName = "image";
            }

            return baseName + "." +
                this.ExportExtension(formatName);
        }

        public string ExportExtension(
            string formatName)
        {
            switch (NormalizeFormat(formatName))
            {
                case "JPG":
                    return "jpg";

                case "PNG":
                    return "png";

                case "TGA":
                    return "tga";

                case "TPC":
                    return "tpc";

                case "TXI":
                    return "txi";

                default:
                    throw new NotSupportedException(
                        "Unsupported image format: " +
                        formatName);
            }
        }

        // Retained for compatibility with existing
        // consuming applications.

        public string ExportDialogFilter(
            string formatName)
        {
            return this.ExportExtension(formatName);
        }

        private static string NormalizeFormat(
            string formatName)
        {
            if (string.IsNullOrWhiteSpace(formatName))
            {
                throw new ArgumentException(
                    "An image format is required.",
                    "formatName");
            }

            string format = formatName
                .Trim()
                .TrimStart('.')
                .ToUpperInvariant();

            if (format == "JPEG")
            {
                return "JPG";
            }

            return format;
        }

        #endregion

        #region Image Information

        public string ImageSummary()
        {
            if (!this.IsImageLoaded)
            {
                return string.Empty;
            }

            return string.Format(
                "{0} x {1}  {2} bpp",
                this.XSize,
                this.YSize,
                this.BitsPerPixel);
        }

        public string DetailedImageSummary()
        {
            if (!this.IsImageLoaded)
            {
                return string.Empty;
            }

            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Filename: " + this.FileName);

            builder.AppendLine(
                "Source format: " + this.SourceFormat);

            builder.AppendLine(
                "Width: " + this.XSize);

            builder.AppendLine(
                "Height: " + this.YSize);

            builder.AppendLine(
                "Bits per pixel: " + this.BitsPerPixel);

            builder.AppendLine(
                "Bytes per pixel: " + this.BytesPerPixel);

            builder.AppendLine(
                "Stride: " + this.Stride);

            builder.AppendLine(
                "Pixel count: " + this.PixelCount);

            builder.AppendLine(
                "Pixel buffer size: " +
                this.PixelDataSize + " bytes");

            builder.AppendLine(
                "Alpha channel: " +
                (this.HasAlpha ? "Yes" : "No"));

            if (this.SourceFormat == "TPC")
            {
                builder.AppendLine(
                    "Compression: " +
                    this.CompressionName);

                builder.AppendLine(
                    "Encoding: " + this.Encoding);

                builder.AppendLine(
                    "Mipmaps: " + this.MipMapCount);

                builder.AppendLine(
                    "Original TPC size: " +
                    this.OriginalTPCSize + " bytes");
            }

            builder.AppendLine(
                "TXI information: " +
                (this.HasImageInfo ? "Yes" : "No"));

            return builder.ToString();
        }

        public override string ToString()
        {
            return this.ImageSummary();
        }

        #endregion

        #region Bitmap Creation

        public Bitmap CreateBitmap()
        {
            this.EnsurePixelData();

            PixelFormat pixelFormat =
                this.ImagePixelFormat;

            Bitmap bitmap = new Bitmap(
                this.XSize,
                this.YSize,
                pixelFormat);

            try
            {
                Rectangle rectangle = new Rectangle(
                    0,
                    0,
                    this.XSize,
                    this.YSize);

                BitmapData bitmapData = bitmap.LockBits(
                    rectangle,
                    ImageLockMode.WriteOnly,
                    pixelFormat);

                try
                {
                    int sourceStride = this.Stride;

                    // Copy each scanline independently.
                    //
                    // GDI+ may align its bitmap stride
                    // to a four-byte boundary.
                    //
                    // The source pixel buffer is tightly
                    // packed and contains no row padding.

                    for (int y = 0; y < this.YSize; y++)
                    {
                        IntPtr destination =
                            IntPtr.Add(
                                bitmapData.Scan0,
                                checked(y * bitmapData.Stride));

                        Marshal.Copy(
                            this.PixelData,
                            y * sourceStride,
                            destination,
                            sourceStride);
                    }
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        public Image CreateImage()
        {
            return this.CreateBitmap();
        }

        public byte[] GetPixelDataCopy()
        {
            this.EnsurePixelData();

            int requiredLength = checked(
                this.Stride * this.YSize);

            byte[] buffer = new byte[requiredLength];

            Buffer.BlockCopy(
                this.PixelData,
                0,
                buffer,
                0,
                requiredLength);

            return buffer;
        }

        #endregion

        #region Image Manipulation

        public void FlipVertically()
        {
            this.EnsurePixelData();

            FlipImageVertically(
                this.PixelData,
                this.Stride,
                this.YSize);
        }

        public void FlipHorizontally()
        {
            this.EnsurePixelData();

            FlipImageHorizontally(
                this.PixelData,
                this.XSize,
                this.YSize,
                this.BytesPerPixel);
        }

        public static void FlipImageVertically(
            ref Array pixelData,
            int stride,
            int ySize)
        {
            byte[] bytes = pixelData as byte[];

            if (bytes == null)
            {
                throw new ArgumentException(
                    "A byte array is required.",
                    "pixelData");
            }

            FlipImageVertically(
                bytes,
                stride,
                ySize);
        }

        public static void FlipImageVertically(
            byte[] pixelData,
            int stride,
            int ySize)
        {
            if (pixelData == null)
            {
                throw new ArgumentNullException(
                    "pixelData");
            }

            if (stride <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "stride");
            }

            if (ySize <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "ySize");
            }

            if ((long)stride * ySize >
                pixelData.Length)
            {
                throw new ArgumentException(
                    "The pixel buffer is too small.",
                    "pixelData");
            }

            byte[] tempRow = new byte[stride];

            for (int y = 0; y < ySize / 2; y++)
            {
                int topOffset = y * stride;

                int bottomOffset =
                    (ySize - y - 1) * stride;

                Buffer.BlockCopy(
                    pixelData,
                    topOffset,
                    tempRow,
                    0,
                    stride);

                Buffer.BlockCopy(
                    pixelData,
                    bottomOffset,
                    pixelData,
                    topOffset,
                    stride);

                Buffer.BlockCopy(
                    tempRow,
                    0,
                    pixelData,
                    bottomOffset,
                    stride);
            }
        }

        public static void FlipImageHorizontally(
            byte[] pixelData,
            int width,
            int height,
            int bytesPerPixel)
        {
            if (pixelData == null)
            {
                throw new ArgumentNullException(
                    "pixelData");
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "width");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "height");
            }

            if (bytesPerPixel != 3 &&
                bytesPerPixel != 4)
            {
                throw new NotSupportedException(
                    "Only BGR and BGRA pixels are supported.");
            }

            int stride = checked(
                width * bytesPerPixel);

            int requiredLength = checked(
                stride * height);

            if (pixelData.Length < requiredLength)
            {
                throw new ArgumentException(
                    "The pixel buffer is incomplete.",
                    "pixelData");
            }

            for (int y = 0; y < height; y++)
            {
                int rowOffset = y * stride;

                for (int x = 0; x < width / 2; x++)
                {
                    int leftOffset =
                        rowOffset +
                        x * bytesPerPixel;

                    int rightOffset =
                        rowOffset +
                        (width - x - 1) * bytesPerPixel;

                    for (int channel = 0;
                        channel < bytesPerPixel;
                        channel++)
                    {
                        byte value =
                            pixelData[leftOffset + channel];

                        pixelData[leftOffset + channel] =
                            pixelData[rightOffset + channel];

                        pixelData[rightOffset + channel] =
                            value;
                    }
                }
            }
        }

        public void SwapRedBlueChannels()
        {
            this.EnsurePixelData();

            int bytesPerPixel =
                this.BytesPerPixel;

            for (int i = 0; i < this.PixelCount; i++)
            {
                int offset =
                    i * bytesPerPixel;

                byte value =
                    this.PixelData[offset];

                this.PixelData[offset] =
                    this.PixelData[offset + 2];

                this.PixelData[offset + 2] =
                    value;
            }
        }

        #endregion

        #region Validation

        private void EnsurePixelData()
        {
            if (this.PixelData == null)
            {
                throw new InvalidOperationException(
                    "No decoded pixel data is available.");
            }

            ValidatePixelBuffer(
                this.PixelData,
                this.XSize,
                this.YSize,
                this.BitsPerPixel);
        }

        private static void ValidateDimensions(
            int width,
            int height)
        {
            if (width <= 0 ||
                width > short.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "width",
                    "Unsupported image width.");
            }

            if (height <= 0 ||
                height > short.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "height",
                    "Unsupported image height.");
            }
        }

        private static void ValidatePixelBuffer(
            byte[] pixelData,
            int width,
            int height,
            int bitsPerPixel)
        {
            if (pixelData == null)
            {
                throw new ArgumentNullException(
                    "pixelData");
            }

            ValidateDimensions(
                width,
                height);

            if (bitsPerPixel != 24 &&
                bitsPerPixel != 32)
            {
                throw new NotSupportedException(
                    "Only 24-bit BGR and 32-bit BGRA " +
                    "pixel buffers are supported.");
            }

            int requiredLength = checked(
                width * height * (bitsPerPixel / 8));

            if (pixelData.Length < requiredLength)
            {
                throw new InvalidDataException(
                    "The pixel buffer is incomplete.");
            }
        }

        private static void ValidateImageData(
            byte[] imageData)
        {
            if (imageData == null)
            {
                throw new ArgumentNullException(
                    "imageData");
            }

            if (imageData.Length == 0)
            {
                throw new InvalidDataException(
                    "The image resource is empty.");
            }
        }

        private static void ValidateInputPath(
            string filepath)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException(
                    "A valid file path is required.",
                    "filepath");
            }

            if (!File.Exists(filepath))
            {
                throw new FileNotFoundException(
                    "The specified file does not exist.",
                    filepath);
            }
        }

        private static string PrepareOutputPath(
            string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");
            }

            string fullPath =
                Path.GetFullPath(outputPath);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            return fullPath;
        }

        #endregion

        #region Reset

        public void Clear()
        {
            this.PxData = null;
            this.TPCData = null;
            this.OriginalTPCData = null;
            this.PixelData = null;

            this.XSize = 0;
            this.YSize = 0;
            this.BitsPerPixel = 0;

            this.FileName = string.Empty;
            this.SourceFormat = string.Empty;
            this.ImageInfoText = string.Empty;

            this.NeedToFlipForWriting = false;

            this.DataSize = 0;
            this.Encoding = 0;
            this.MipMapCount = 0;
            this.DecodeCommand = 0;

            this.Flag1 = 0;
            this.Flag2 = 0;
            this.Flag3 = 0;
            this.Flag4 = 0;

            // Export preferences are intentionally retained.
            // Loading another image must not reset the
            // application's chosen TGA compression setting.
        }

        #endregion
    }
}