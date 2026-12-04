using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using Odyssey.Classes.Systems.Texture;
using Odyssey.Classes.Systems.Texture.Decoding;
using Odyssey.Classes.Systems.FileFormats.Media;

namespace Odyssey.Classes.Systems.Editor.Images
{
    public sealed class clsImageViewer : IDisposable
    {
        #region Constants

        public const double MinPreviewZoom = 0.1;

        public const double MaxPreviewZoom = 16.0;

        public const double DefaultPreviewZoom = 1.0;

        public const double DefaultZoomStep = 1.1;

        public const string CustomPreviewMode = "Custom Zoom";

        public const string DefaultExportFormat = "TGA";

        #endregion

        #region Private Fields

        private readonly clsImageSystem m_imageSystem;

        private Bitmap m_image;

        private clsImageDecodeResult m_decodeResult;

        private ImagePreviewMode m_previewMode;

        private double m_previewZoom;

        private Size m_fixedPreviewSize;

        private Size m_viewportSize;

        private string m_exportFormat;

        private string m_imageInfoText;

        private int m_bytesPerPixel;

        private bool m_isDisposed;

        #endregion

        #region Events

        public event EventHandler ImageChanged;

        public event EventHandler ImageDecoded;

        public event EventHandler ImageCleared;

        public event EventHandler PreviewChanged;

        public event EventHandler ImageExported;

        #endregion

        #region Constructors

        public clsImageViewer()
        {
            this.m_imageSystem = new clsImageSystem();

            this.m_previewMode =
                ImagePreviewMode.Actual;

            this.m_previewZoom =
                DefaultPreviewZoom;

            this.m_fixedPreviewSize =
                new Size(512, 512);

            this.m_viewportSize =
                Size.Empty;

            this.m_exportFormat =
                DefaultExportFormat;

            this.m_imageInfoText =
                string.Empty;
        }

        public clsImageViewer(
            Array data,
            string fileName)
            : this()
        {
            try
            {
                this.SetupTPCData(data, fileName);

                this.DecodeImage();
            }
            catch
            {
                this.Dispose();

                throw;
            }
        }

        #endregion

        #region Image System Properties

        public clsImageSystem ImageSystem
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem;
            }
        }

        public clsImageDecodeResult DecodeResult
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_decodeResult;
            }
        }

        public bool HasImage
        {
            get
            {
                return !this.m_isDisposed &&
                    this.m_image != null;
            }
        }

        public bool IsDecoded
        {
            get
            {
                return this.HasImage &&
                    this.m_decodeResult != null;
            }
        }

        public bool IsDisposed
        {
            get
            {
                return this.m_isDisposed;
            }
        }

        #endregion

        #region Image Properties

        public string FileName
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem.FileName ??
                    string.Empty;
            }
        }

        public int Width
        {
            get
            {
                return this.HasImage
                    ? this.m_image.Width
                    : 0;
            }
        }

        public int Height
        {
            get
            {
                return this.HasImage
                    ? this.m_image.Height
                    : 0;
            }
        }

        public Size ImageSize
        {
            get
            {
                return new Size(
                    this.Width,
                    this.Height);
            }
        }

        public int BytesPerPixel
        {
            get
            {
                return this.HasImage
                    ? this.m_bytesPerPixel
                    : 0;
            }
        }

        public int BitsPerPixel
        {
            get
            {
                return this.BytesPerPixel * 8;
            }
        }

        public PixelFormat PixelFormat
        {
            get
            {
                return this.HasImage
                    ? this.m_image.PixelFormat
                    : PixelFormat.Undefined;
            }
        }

        public long PixelCount
        {
            get
            {
                return (long)this.Width *
                    (long)this.Height;
            }
        }

        public long PixelDataSize
        {
            get
            {
                return this.PixelCount *
                    this.BytesPerPixel;
            }
        }

        public double AspectRatio
        {
            get
            {
                if (this.Height == 0)
                {
                    return 0.0;
                }

                return (double)this.Width /
                    (double)this.Height;
            }
        }

        public bool IsSquare
        {
            get
            {
                return this.HasImage &&
                    this.Width == this.Height;
            }
        }

        public bool IsLandscape
        {
            get
            {
                return this.HasImage &&
                    this.Width > this.Height;
            }
        }

        public bool IsPortrait
        {
            get
            {
                return this.HasImage &&
                    this.Height > this.Width;
            }
        }

        public bool IsPowerOfTwo
        {
            get
            {
                return this.HasImage &&
                    IsPowerOfTwoDimension(this.Width) &&
                    IsPowerOfTwoDimension(this.Height);
            }
        }

        public bool HasAlphaChannel
        {
            get
            {
                return this.HasImage &&
                    Image.IsAlphaPixelFormat(
                        this.m_image.PixelFormat);
            }
        }

        #endregion

        #region Image Metadata

        public string ImageInfoText
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageInfoText;
            }

            set
            {
                this.EnsureNotDisposed();

                this.m_imageInfoText =
                    value ?? string.Empty;
            }
        }

        public int MipMapCount
        {
            get
            {
                return this.IsDecoded
                    ? Convert.ToInt32(
                        this.m_decodeResult.MipMapCount)
                    : 0;
            }
        }

        public int Flag1
        {
            get
            {
                return this.IsDecoded
                    ? Convert.ToInt32(
                        this.m_decodeResult.Flag1)
                    : 0;
            }
        }

        public int Flag2
        {
            get
            {
                return this.IsDecoded
                    ? Convert.ToInt32(
                        this.m_decodeResult.Flag2)
                    : 0;
            }
        }

        public int Flag3
        {
            get
            {
                return this.IsDecoded
                    ? Convert.ToInt32(
                        this.m_decodeResult.Flag3)
                    : 0;
            }
        }

        public int Flag4
        {
            get
            {
                return this.IsDecoded
                    ? Convert.ToInt32(
                        this.m_decodeResult.Flag4)
                    : 0;
            }
        }

        public string Flag1Hex
        {
            get
            {
                return this.Flag1.ToString("X2");
            }
        }

        public string Flag2Hex
        {
            get
            {
                return this.Flag2.ToString("X2");
            }
        }

        public string Flag3Hex
        {
            get
            {
                return this.Flag3.ToString("X2");
            }
        }

        public string Flag4Hex
        {
            get
            {
                return this.Flag4.ToString("X2");
            }
        }

        #endregion

        #region Preview Properties

        public ImagePreviewMode PreviewMode
        {
            get
            {
                return this.m_previewMode;
            }

            set
            {
                this.SetPreviewMode(value);
            }
        }

        public double PreviewZoom
        {
            get
            {
                return this.m_previewZoom;
            }

            set
            {
                this.SetPreviewZoom(value);
            }
        }

        public double PreviewZoomPercentage
        {
            get
            {
                return this.m_previewZoom * 100.0;
            }
        }

        public Size FixedPreviewSize
        {
            get
            {
                return this.m_fixedPreviewSize;
            }

            set
            {
                this.SetFixedPreviewSize(value);
            }
        }

        public Size ViewportSize
        {
            get
            {
                return this.m_viewportSize;
            }

            set
            {
                this.SetViewportSize(value);
            }
        }

        public Size PreviewSize
        {
            get
            {
                return this.GetPreviewLayout().PreviewSize;
            }
        }

        public Point PreviewLocation
        {
            get
            {
                return this.GetPreviewLayout().PreviewLocation;
            }
        }

        public Rectangle PreviewBounds
        {
            get
            {
                return this.GetPreviewLayout().PreviewBounds;
            }
        }

        public double EffectivePreviewZoom
        {
            get
            {
                return this.GetPreviewLayout().Zoom;
            }
        }

        public bool CanZoomIn
        {
            get
            {
                return this.HasImage &&
                    this.EffectivePreviewZoom <
                    MaxPreviewZoom;
            }
        }

        public bool CanZoomOut
        {
            get
            {
                return this.HasImage &&
                    this.EffectivePreviewZoom >
                    MinPreviewZoom;
            }
        }

        #endregion

        #region Export Properties

        public string ExportFormat
        {
            get
            {
                return this.m_exportFormat;
            }

            set
            {
                this.SetExportFormat(value);
            }
        }

        public string ExportExtension
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem.ExportExtension(
                    this.m_exportFormat);
            }
        }

        public string DefaultExportName
        {
            get
            {
                this.EnsureImageAvailable();

                return this.m_imageSystem.DefaultExportName(
                    this.m_exportFormat);
            }
        }

        #endregion

        #region Image Loading

        public void SetupPixelArray(Array data)
        {
            this.EnsureNotDisposed();

            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            this.ClearImage();

            this.m_imageSystem.SetupPixelArray(data);
        }

        public void SetupTPCData(
            Array data,
            string fileName)
        {
            this.EnsureNotDisposed();

            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException(
                    "An image file name is required.",
                    "fileName");
            }

            this.ClearImage();

            this.m_imageSystem.SetupTPCData(
                data,
                fileName);
        }

        public void OpenTPCFile(string filePath)
        {
            this.EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An image file path is required.",
                    "filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The TPC image file was not found.",
                    filePath);
            }

            byte[] data = File.ReadAllBytes(filePath);

            this.SetupTPCData(
                data,
                Path.GetFileName(filePath));

            this.DecodeImage();
        }

        public void LoadTPCImage(
            Array data,
            string fileName)
        {
            this.SetupTPCData(
                data,
                fileName);

            this.DecodeImage();
        }

        #endregion

        #region Image Decoding

        public clsImageDecodeResult DecodeImage()
        {
            this.EnsureNotDisposed();

            this.ClearImage();

            clsImageDecodeResult result =
                this.m_imageSystem.DecodeImage();

            if (result == null)
            {
                throw new InvalidDataException(
                    "The image decoder returned no result.");
            }

            this.CreateAndReplaceImage(
                result.BytesPerPixel,
                result.PixelFormat);

            this.m_decodeResult = result;

            this.m_imageInfoText =
                result.ImageInfoText ?? string.Empty;

            this.OnImageChanged();

            this.OnImageDecoded();

            this.OnPreviewChanged();

            return result;
        }

        public void ShowImage(
            int bytesPerPixel,
            PixelFormat pixelFormat)
        {
            this.EnsureNotDisposed();

            this.CreateAndReplaceImage(
                bytesPerPixel,
                pixelFormat);

            this.m_decodeResult = null;

            this.m_imageInfoText = string.Empty;

            this.OnImageChanged();

            this.OnPreviewChanged();
        }

        private void CreateAndReplaceImage(
            int bytesPerPixel,
            PixelFormat pixelFormat)
        {
            int width = Convert.ToInt32(
                this.m_imageSystem.XSize);

            int height = Convert.ToInt32(
                this.m_imageSystem.YSize);

            Array pixelData =
                this.m_imageSystem.PixelData;

            Bitmap bitmap = CreateBitmap(
                pixelData,
                width,
                height,
                bytesPerPixel,
                pixelFormat);

            try
            {
                this.m_imageSystem.BitsPerPixel =
                    checked((short)(bytesPerPixel * 8));
            }
            catch
            {
                bitmap.Dispose();

                throw;
            }

            this.DisposeCurrentImage();

            this.m_image = bitmap;

            this.m_bytesPerPixel = bytesPerPixel;
        }

        #endregion

        #region Bitmap Construction

        public static Bitmap CreateBitmap(
            Array pixelData,
            int width,
            int height,
            int bytesPerPixel,
            PixelFormat pixelFormat)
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

            if (bytesPerPixel <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "bytesPerPixel");
            }

            int bitsPerPixel =
                Image.GetPixelFormatSize(pixelFormat);

            if (bitsPerPixel == 0 ||
                bitsPerPixel !=
                checked(bytesPerPixel * 8))
            {
                throw new ArgumentException(
                    "The pixel format does not match " +
                    "the supplied bytes per pixel.",
                    "pixelFormat");
            }

            int sourceStride =
                checked(width * bytesPerPixel);

            int requiredLength =
                checked(sourceStride * height);

            byte[] bytes = ConvertPixelArrayToBytes(
                pixelData);

            if (bytes.Length < requiredLength)
            {
                throw new InvalidDataException(
                    "The pixel array is smaller than " +
                    "the required image dimensions.");
            }

            Bitmap bitmap = new Bitmap(
                width,
                height,
                pixelFormat);

            try
            {
                if (pixelFormat ==
                    PixelFormat.Format8bppIndexed)
                {
                    ApplyGrayscalePalette(bitmap);
                }

                Rectangle bounds = new Rectangle(
                    0,
                    0,
                    width,
                    height);

                BitmapData bitmapData = bitmap.LockBits(
                    bounds,
                    ImageLockMode.WriteOnly,
                    pixelFormat);

                try
                {
                    if (Math.Abs((long)bitmapData.Stride) <
                        sourceStride)
                    {
                        throw new InvalidDataException(
                            "The destination bitmap stride " +
                            "is smaller than the source row.");
                    }

                    for (int y = 0; y < height; y++)
                    {
                        int sourceOffset =
                            checked(y * sourceStride);

                        int destinationOffset =
                            checked(y * bitmapData.Stride);

                        IntPtr destination =
                            IntPtr.Add(
                                bitmapData.Scan0,
                                destinationOffset);

                        Marshal.Copy(
                            bytes,
                            sourceOffset,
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

        private static byte[] ConvertPixelArrayToBytes(
            Array pixelData)
        {
            if (pixelData == null)
            {
                throw new ArgumentNullException(
                    "pixelData");
            }

            byte[] bytes = pixelData as byte[];

            if (bytes != null)
            {
                return bytes;
            }

            int byteLength;

            try
            {
                byteLength = Buffer.ByteLength(pixelData);
            }
            catch (ArgumentException exception)
            {
                throw new ArgumentException(
                    "The pixel array must contain " +
                    "primitive binary values.",
                    "pixelData",
                    exception);
            }

            byte[] result = new byte[byteLength];

            Buffer.BlockCopy(
                pixelData,
                0,
                result,
                0,
                byteLength);

            return result;
        }

        private static void ApplyGrayscalePalette(
            Bitmap bitmap)
        {
            ColorPalette palette = bitmap.Palette;

            for (int i = 0;
                i < palette.Entries.Length;
                i++)
            {
                palette.Entries[i] =
                    Color.FromArgb(
                        255,
                        i,
                        i,
                        i);
            }

            bitmap.Palette = palette;
        }

        #endregion

        #region Bitmap Access

        public Bitmap GetBitmap()
        {
            this.EnsureImageAvailable();

            return (Bitmap)this.m_image.Clone();
        }

        public byte[] GetPixelData()
        {
            this.EnsureImageAvailable();

            byte[] bytes = ConvertPixelArrayToBytes(
                this.m_imageSystem.PixelData);

            return (byte[])bytes.Clone();
        }

        public Color GetPixel(
            int x,
            int y)
        {
            this.EnsureImageAvailable();

            if (x < 0 || x >= this.Width)
            {
                throw new ArgumentOutOfRangeException(
                    "x");
            }

            if (y < 0 || y >= this.Height)
            {
                throw new ArgumentOutOfRangeException(
                    "y");
            }

            return this.m_image.GetPixel(x, y);
        }

        public Bitmap GetPreviewBitmap()
        {
            return this.GetPreviewBitmap(
                InterpolationMode.HighQualityBicubic);
        }

        public Bitmap GetPreviewBitmap(
            InterpolationMode interpolationMode)
        {
            this.EnsureImageAvailable();

            Size previewSize =
                this.GetPreviewLayout().PreviewSize;

            return this.CreateResizedBitmap(
                previewSize.Width,
                previewSize.Height,
                interpolationMode);
        }

        public Bitmap CreateResizedBitmap(
            int width,
            int height)
        {
            return this.CreateResizedBitmap(
                width,
                height,
                InterpolationMode.HighQualityBicubic);
        }

        public Bitmap CreateResizedBitmap(
            int width,
            int height,
            InterpolationMode interpolationMode)
        {
            this.EnsureImageAvailable();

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

            if (width == this.Width &&
                height == this.Height)
            {
                return this.GetBitmap();
            }

            Bitmap bitmap = new Bitmap(
                width,
                height,
                PixelFormat.Format32bppArgb);

            try
            {
                using (Graphics graphics =
                    Graphics.FromImage(bitmap))
                {
                    graphics.CompositingMode =
                        CompositingMode.SourceCopy;

                    graphics.CompositingQuality =
                        CompositingQuality.HighQuality;

                    graphics.InterpolationMode =
                        interpolationMode;

                    graphics.PixelOffsetMode =
                        PixelOffsetMode.HighQuality;

                    using (ImageAttributes attributes =
                        new ImageAttributes())
                    {
                        attributes.SetWrapMode(
                            WrapMode.TileFlipXY);

                        graphics.DrawImage(
                            this.m_image,
                            new Rectangle(
                                0,
                                0,
                                width,
                                height),
                            0,
                            0,
                            this.Width,
                            this.Height,
                            GraphicsUnit.Pixel,
                            attributes);
                    }
                }

                return bitmap;
            }
            catch
            {
                bitmap.Dispose();

                throw;
            }
        }

        #endregion

        #region Preview Mode Management

        public void SetPreviewMode(
            ImagePreviewMode mode)
        {
            this.EnsureNotDisposed();

            if (!Enum.IsDefined(
                typeof(ImagePreviewMode),
                mode))
            {
                throw new ArgumentOutOfRangeException(
                    "mode");
            }

            this.m_previewMode = mode;

            if (mode == ImagePreviewMode.Actual)
            {
                this.m_previewZoom =
                    DefaultPreviewZoom;
            }

            this.OnPreviewChanged();
        }

        public void SetPreviewMode(string mode)
        {
            this.EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(mode))
            {
                throw new ArgumentException(
                    "A preview mode is required.",
                    "mode");
            }

            mode = mode.Trim();

            if (string.Equals(
                mode,
                "Actual",
                StringComparison.OrdinalIgnoreCase))
            {
                this.ShowActualSize();

                return;
            }

            if (string.Equals(
                mode,
                "Fit",
                StringComparison.OrdinalIgnoreCase))
            {
                this.ShowFitSize();

                return;
            }

            if (string.Equals(
                mode,
                CustomPreviewMode,
                StringComparison.OrdinalIgnoreCase))
            {
                this.SetPreviewMode(
                    ImagePreviewMode.CustomZoom);

                return;
            }

            Size size = ParsePreviewSize(mode);

            if (size.IsEmpty)
            {
                throw new ArgumentException(
                    "Unsupported preview mode: " + mode,
                    "mode");
            }

            this.SetFixedPreviewSize(size);
        }

        public void ShowActualSize()
        {
            this.SetPreviewMode(
                ImagePreviewMode.Actual);
        }

        public void ShowFitSize()
        {
            this.SetPreviewMode(
                ImagePreviewMode.Fit);
        }

        public void SetFixedPreviewSize(
            int width,
            int height)
        {
            this.SetFixedPreviewSize(
                new Size(width, height));
        }

        public void SetFixedPreviewSize(
            Size size)
        {
            this.EnsureNotDisposed();

            ValidateSize(size, "size");

            this.m_fixedPreviewSize = size;

            this.m_previewMode =
                ImagePreviewMode.FixedSize;

            this.OnPreviewChanged();
        }

        public void SetViewportSize(
            int width,
            int height)
        {
            this.SetViewportSize(
                new Size(width, height));
        }

        public void SetViewportSize(Size size)
        {
            this.EnsureNotDisposed();

            if (size.Width < 0 ||
                size.Height < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "size");
            }

            this.m_viewportSize = size;

            this.OnPreviewChanged();
        }

        #endregion

        #region Zoom Management

        public void SetPreviewZoom(double zoom)
        {
            this.EnsureNotDisposed();

            if (double.IsNaN(zoom) ||
                double.IsInfinity(zoom) ||
                zoom <= 0.0)
            {
                throw new ArgumentOutOfRangeException(
                    "zoom");
            }

            this.m_previewZoom =
                ClampPreviewZoom(zoom);

            this.m_previewMode =
                ImagePreviewMode.CustomZoom;

            this.OnPreviewChanged();
        }

        public void SetPreviewZoomPercentage(
            double percentage)
        {
            this.SetPreviewZoom(
                percentage / 100.0);
        }

        public void ZoomIn()
        {
            this.ZoomIn(DefaultZoomStep);
        }

        public void ZoomIn(double factor)
        {
            this.EnsureImageAvailable();

            ValidateZoomFactor(factor);

            this.SetPreviewZoom(
                this.EffectivePreviewZoom * factor);
        }

        public void ZoomOut()
        {
            this.ZoomOut(DefaultZoomStep);
        }

        public void ZoomOut(double factor)
        {
            this.EnsureImageAvailable();

            ValidateZoomFactor(factor);

            this.SetPreviewZoom(
                this.EffectivePreviewZoom / factor);
        }

        public void ApplyWheelZoom(int delta)
        {
            this.EnsureImageAvailable();

            if (delta == 0)
            {
                return;
            }

            double steps =
                (double)delta / 120.0;

            double factor = Math.Pow(
                DefaultZoomStep,
                steps);

            double zoom =
                this.EffectivePreviewZoom * factor;

            this.SetPreviewZoom(
                ClampPreviewZoom(zoom));
        }

        public void ResetZoom()
        {
            this.ShowActualSize();
        }

        public static double ClampPreviewZoom(
            double zoom)
        {
            if (double.IsNaN(zoom))
            {
                throw new ArgumentOutOfRangeException(
                    "zoom");
            }

            return Math.Max(
                MinPreviewZoom,
                Math.Min(
                    MaxPreviewZoom,
                    zoom));
        }

        private static void ValidateZoomFactor(
            double factor)
        {
            if (double.IsNaN(factor) ||
                double.IsInfinity(factor) ||
                factor <= 1.0)
            {
                throw new ArgumentOutOfRangeException(
                    "factor",
                    "The zoom factor must exceed 1.0.");
            }
        }

        #endregion

        #region Preview Calculations

        public ImagePreviewLayout GetPreviewLayout()
        {
            this.EnsureNotDisposed();

            if (!this.HasImage)
            {
                return new ImagePreviewLayout(
                    this.m_previewMode,
                    Size.Empty,
                    this.m_viewportSize,
                    Size.Empty,
                    Point.Empty,
                    0.0);
            }

            Size imageSize = this.ImageSize;

            Size previewSize;

            double zoom;

            switch (this.m_previewMode)
            {
                case ImagePreviewMode.Actual:

                    zoom = 1.0;

                    previewSize = imageSize;

                    break;

                case ImagePreviewMode.Fit:

                    zoom = CalculateFitZoom(
                        imageSize,
                        this.m_viewportSize);

                    previewSize = CalculateScaledSize(
                        imageSize,
                        zoom);

                    break;

                case ImagePreviewMode.FixedSize:

                    zoom = CalculateFitZoom(
                        imageSize,
                        this.m_fixedPreviewSize);

                    previewSize = CalculateScaledSize(
                        imageSize,
                        zoom);

                    break;

                case ImagePreviewMode.CustomZoom:

                    zoom = this.m_previewZoom;

                    previewSize = CalculateScaledSize(
                        imageSize,
                        zoom);

                    break;

                default:

                    throw new InvalidOperationException(
                        "Invalid image preview mode.");
            }

            Point location = CalculateCenteredLocation(
                previewSize,
                this.m_viewportSize);

            return new ImagePreviewLayout(
                this.m_previewMode,
                imageSize,
                this.m_viewportSize,
                previewSize,
                location,
                zoom);
        }

        public static double CalculateFitZoom(
            Size imageSize,
            Size targetSize)
        {
            ValidateSize(
                imageSize,
                "imageSize");

            if (targetSize.Width < 0 ||
                targetSize.Height < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "targetSize");
            }

            if (targetSize.Width == 0 ||
                targetSize.Height == 0)
            {
                return 1.0;
            }

            double horizontalScale =
                (double)targetSize.Width /
                (double)imageSize.Width;

            double verticalScale =
                (double)targetSize.Height /
                (double)imageSize.Height;

            return Math.Min(
                horizontalScale,
                verticalScale);
        }

        public static Size CalculateScaledSize(
            Size imageSize,
            double zoom)
        {
            ValidateSize(
                imageSize,
                "imageSize");

            if (double.IsNaN(zoom) ||
                double.IsInfinity(zoom) ||
                zoom <= 0.0)
            {
                throw new ArgumentOutOfRangeException(
                    "zoom");
            }

            int width = Math.Max(
                1,
                checked((int)Math.Round(
                    imageSize.Width * zoom)));

            int height = Math.Max(
                1,
                checked((int)Math.Round(
                    imageSize.Height * zoom)));

            return new Size(width, height);
        }

        public static Point CalculateCenteredLocation(
            Size previewSize,
            Size viewportSize)
        {
            if (previewSize.Width < 0 ||
                previewSize.Height < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "previewSize");
            }

            if (viewportSize.Width < 0 ||
                viewportSize.Height < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "viewportSize");
            }

            int x = 0;

            int y = 0;

            if (previewSize.Width <
                viewportSize.Width)
            {
                x = (viewportSize.Width -
                    previewSize.Width) / 2;
            }

            if (previewSize.Height <
                viewportSize.Height)
            {
                y = (viewportSize.Height -
                    previewSize.Height) / 2;
            }

            return new Point(x, y);
        }

        public static Size ParsePreviewSize(
            string previewMode)
        {
            if (string.IsNullOrWhiteSpace(previewMode))
            {
                return Size.Empty;
            }

            string[] parts = previewMode.Split(
                new char[] { 'x', 'X' },
                StringSplitOptions.None);

            if (parts.Length != 2)
            {
                return Size.Empty;
            }

            int width;

            int height;

            if (!int.TryParse(
                parts[0].Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out width))
            {
                return Size.Empty;
            }

            if (!int.TryParse(
                parts[1].Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out height))
            {
                return Size.Empty;
            }

            if (width <= 0 || height <= 0)
            {
                return Size.Empty;
            }

            return new Size(width, height);
        }

        #endregion

        #region Preview Coordinate Conversion

        public Point ImageToPreviewPoint(
            Point imagePoint)
        {
            this.EnsureImageAvailable();

            ImagePreviewLayout layout =
                this.GetPreviewLayout();

            double scaleX =
                (double)layout.PreviewSize.Width /
                this.Width;

            double scaleY =
                (double)layout.PreviewSize.Height /
                this.Height;

            return new Point(
                checked(
                    layout.PreviewLocation.X +
                    (int)Math.Floor(
                        imagePoint.X * scaleX)),
                checked(
                    layout.PreviewLocation.Y +
                    (int)Math.Floor(
                        imagePoint.Y * scaleY)));
        }

        public Point PreviewToImagePoint(
            Point previewPoint)
        {
            this.EnsureImageAvailable();

            ImagePreviewLayout layout =
                this.GetPreviewLayout();

            double scaleX =
                (double)layout.PreviewSize.Width /
                this.Width;

            double scaleY =
                (double)layout.PreviewSize.Height /
                this.Height;

            return new Point(
                checked((int)Math.Floor(
                    ((double)previewPoint.X -
                    layout.PreviewLocation.X) / scaleX)),
                checked((int)Math.Floor(
                    ((double)previewPoint.Y -
                    layout.PreviewLocation.Y) / scaleY)));
        }

        public bool IsPointInsideImage(
            Point imagePoint)
        {
            return this.HasImage &&
                imagePoint.X >= 0 &&
                imagePoint.Y >= 0 &&
                imagePoint.X < this.Width &&
                imagePoint.Y < this.Height;
        }

        public bool IsPointInsidePreview(
            Point previewPoint)
        {
            return this.HasImage &&
                this.GetPreviewLayout()
                    .PreviewBounds.Contains(
                        previewPoint);
        }

        public Color GetPreviewPixel(
            Point previewPoint)
        {
            Point imagePoint =
                this.PreviewToImagePoint(
                    previewPoint);

            return this.GetPixel(
                imagePoint.X,
                imagePoint.Y);
        }

        #endregion

        #region TPC and Pixel Utilities

        public int MipLevel2Bytes(
            int mipLevel,
            int dxtBytesPerTexel)
        {
            this.EnsureNotDisposed();

            if (mipLevel < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "mipLevel");
            }

            if (dxtBytesPerTexel <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dxtBytesPerTexel");
            }

            clsTPCSystem tpcSystem =
                new clsTPCSystem();

            return tpcSystem.MipLevel2Bytes(
                mipLevel,
                dxtBytesPerTexel);
        }

        public static void FlipImageVertically(
            ref Array pixelData,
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

            clsImageSystem.FlipImageVertically(
                ref pixelData,
                stride,
                ySize);
        }

        public static bool IsPowerOfTwoDimension(
            int value)
        {
            return value > 0 &&
                (value & (value - 1)) == 0;
        }

        #endregion

        #region Export Configuration

        public void SetExportFormat(string format)
        {
            this.EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(format))
            {
                throw new ArgumentException(
                    "An export format is required.",
                    "format");
            }

            format = format.Trim().ToUpperInvariant();

            string extension =
                this.m_imageSystem.ExportExtension(
                    format);

            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new NotSupportedException(
                    "Unsupported image export format: " +
                    format);
            }

            this.m_exportFormat = format;
        }

        public string GetExportExtension(
            string format)
        {
            this.EnsureNotDisposed();

            if (string.IsNullOrWhiteSpace(format))
            {
                throw new ArgumentException(
                    "An export format is required.",
                    "format");
            }

            return this.m_imageSystem.ExportExtension(
                format.Trim().ToUpperInvariant());
        }

        public string GetDefaultExportName(
            string format)
        {
            this.EnsureImageAvailable();

            if (string.IsNullOrWhiteSpace(format))
            {
                throw new ArgumentException(
                    "An export format is required.",
                    "format");
            }

            return this.m_imageSystem.DefaultExportName(
                format.Trim().ToUpperInvariant());
        }

        #endregion

        #region Image Exporting

        public void ExportImage(string outputPath)
        {
            this.ExportImage(
                outputPath,
                this.m_exportFormat);
        }

        public void ExportImage(
            string outputPath,
            string format)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            this.SetExportFormat(format);

            this.m_imageSystem.ExportImage(
                outputPath,
                this.m_exportFormat);

            this.OnImageExported();
        }

        public void ExportImage(
            string outputPath,
            string format,
            bool exportTXI)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            this.SetExportFormat(format);

            this.m_imageSystem.ExportImage(
                outputPath,
                this.m_exportFormat);

            if (exportTXI &&
                !string.IsNullOrEmpty(
                    this.m_imageInfoText))
            {
                this.WriteTXIFile(
                    Path.ChangeExtension(
                        outputPath,
                        ".txi"),
                    this.m_imageInfoText);
            }

            this.OnImageExported();
        }

        public void ExportImageWithTXISelection(
            string outputPath,
            string format,
            int selectionStart,
            int selectionLength)
        {
            this.EnsureImageAvailable();

            string selectedText =
                this.GetImageInfoSelection(
                    selectionStart,
                    selectionLength);

            ValidateOutputPath(outputPath);

            this.SetExportFormat(format);

            this.m_imageSystem.ExportImage(
                outputPath,
                this.m_exportFormat);

            if (selectedText.Length > 0)
            {
                this.WriteTXIFile(
                    Path.ChangeExtension(
                        outputPath,
                        ".txi"),
                    selectedText);
            }

            this.OnImageExported();
        }

        public void WriteTGAFile(
            string outputPath)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            this.m_imageSystem.WriteTGAFile(
                outputPath);

            this.OnImageExported();
        }

        public void SaveBitmap(
            string outputPath,
            ImageFormat format)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            if (format == null)
            {
                throw new ArgumentNullException(
                    "format");
            }

            this.m_image.Save(
                outputPath,
                format);

            this.OnImageExported();
        }

        public void SavePreviewBitmap(
            string outputPath,
            ImageFormat format)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            if (format == null)
            {
                throw new ArgumentNullException(
                    "format");
            }

            using (Bitmap bitmap =
                this.GetPreviewBitmap())
            {
                bitmap.Save(
                    outputPath,
                    format);
            }

            this.OnImageExported();
        }

        public byte[] GetImageBytes(
            ImageFormat format)
        {
            this.EnsureImageAvailable();

            if (format == null)
            {
                throw new ArgumentNullException(
                    "format");
            }

            using (MemoryStream stream =
                new MemoryStream())
            {
                this.m_image.Save(
                    stream,
                    format);

                return stream.ToArray();
            }
        }

        public byte[] GetPreviewImageBytes(
            ImageFormat format)
        {
            this.EnsureImageAvailable();

            if (format == null)
            {
                throw new ArgumentNullException(
                    "format");
            }

            using (Bitmap bitmap =
                this.GetPreviewBitmap())
            {
                using (MemoryStream stream =
                    new MemoryStream())
                {
                    bitmap.Save(
                        stream,
                        format);

                    return stream.ToArray();
                }
            }
        }

        #endregion

        #region TXI Metadata Exporting

        public string GetImageInfoSelection(
            int selectionStart,
            int selectionLength)
        {
            this.EnsureNotDisposed();

            if (selectionStart < 0 ||
                selectionStart >
                this.m_imageInfoText.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "selectionStart");
            }

            if (selectionLength < 0 ||
                selectionLength >
                this.m_imageInfoText.Length -
                selectionStart)
            {
                throw new ArgumentOutOfRangeException(
                    "selectionLength");
            }

            return this.m_imageInfoText.Substring(
                selectionStart,
                selectionLength);
        }

        public void WriteTXIFile(
            string outputPath)
        {
            this.WriteTXIFile(
                outputPath,
                this.m_imageInfoText);
        }

        public void WriteTXIFile(
            string outputPath,
            string text)
        {
            this.EnsureNotDisposed();

            ValidateOutputPath(outputPath);

            this.m_imageSystem.WriteTXIFile(
                outputPath,
                text ?? string.Empty);
        }

        public void WriteTXISelection(
            string outputPath,
            int selectionStart,
            int selectionLength)
        {
            string text =
                this.GetImageInfoSelection(
                    selectionStart,
                    selectionLength);

            this.WriteTXIFile(
                outputPath,
                text);
        }

        #endregion

        #region Image Information

        public string ImageSummary()
        {
            this.EnsureImageAvailable();

            return this.m_imageSystem.ImageSummary();
        }

        public string GetInformation()
        {
            this.EnsureNotDisposed();

            if (!this.HasImage)
            {
                return "No image is loaded.";
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                "Image Viewer\r\n" +
                "File name: {0}\r\n" +
                "Width: {1}\r\n" +
                "Height: {2}\r\n" +
                "Bytes per pixel: {3}\r\n" +
                "Bits per pixel: {4}\r\n" +
                "Pixel format: {5}\r\n" +
                "Pixel count: {6}\r\n" +
                "Pixel data size: {7} bytes\r\n" +
                "Aspect ratio: {8:0.0000}\r\n" +
                "Alpha channel: {9}\r\n" +
                "Power-of-two dimensions: {10}\r\n" +
                "Mipmap count: {11}\r\n" +
                "Flag 1: 0x{12}\r\n" +
                "Flag 2: 0x{13}\r\n" +
                "Flag 3: 0x{14}\r\n" +
                "Flag 4: 0x{15}\r\n" +
                "Preview mode: {16}\r\n" +
                "Effective preview zoom: {17:0.00}%\r\n" +
                "Export format: {18}",
                this.FileName,
                this.Width,
                this.Height,
                this.BytesPerPixel,
                this.BitsPerPixel,
                this.PixelFormat,
                this.PixelCount,
                this.PixelDataSize,
                this.AspectRatio,
                this.HasAlphaChannel,
                this.IsPowerOfTwo,
                this.MipMapCount,
                this.Flag1Hex,
                this.Flag2Hex,
                this.Flag3Hex,
                this.Flag4Hex,
                this.PreviewMode,
                this.EffectivePreviewZoom * 100.0,
                this.ExportFormat);
        }

        public string GetPreviewInformation()
        {
            return this.GetPreviewLayout()
                .GetInformation();
        }

        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion

        #region Validation

        private static void ValidateSize(
            Size size,
            string parameterName)
        {
            if (size.Width <= 0 ||
                size.Height <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "Image dimensions must be positive.");
            }
        }

        private static void ValidateOutputPath(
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

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (Directory.Exists(fullPath))
            {
                throw new IOException(
                    "The output path refers to a directory.");
            }
        }

        private void EnsureNotDisposed()
        {
            if (this.m_isDisposed)
            {
                throw new ObjectDisposedException(
                    "clsImageViewer");
            }
        }

        private void EnsureImageAvailable()
        {
            this.EnsureNotDisposed();

            if (!this.HasImage)
            {
                throw new InvalidOperationException(
                    "No image is currently loaded.");
            }
        }

        #endregion

        #region Event Management

        private void OnImageChanged()
        {
            EventHandler handler =
                this.ImageChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnImageDecoded()
        {
            EventHandler handler =
                this.ImageDecoded;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnImageCleared()
        {
            EventHandler handler =
                this.ImageCleared;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnPreviewChanged()
        {
            EventHandler handler =
                this.PreviewChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnImageExported()
        {
            EventHandler handler =
                this.ImageExported;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Image Management

        public void ClearImage()
        {
            this.EnsureNotDisposed();

            bool hadImage = this.HasImage;

            this.DisposeCurrentImage();

            this.m_decodeResult = null;

            this.m_imageInfoText =
                string.Empty;

            this.m_bytesPerPixel = 0;

            this.m_previewZoom =
                DefaultPreviewZoom;

            if (hadImage)
            {
                this.OnImageCleared();

                this.OnImageChanged();

                this.OnPreviewChanged();
            }
        }

        public void Reset()
        {
            this.EnsureNotDisposed();

            this.ClearImage();

            this.m_previewMode =
                ImagePreviewMode.Actual;

            this.m_previewZoom =
                DefaultPreviewZoom;

            this.m_fixedPreviewSize =
                new Size(512, 512);

            this.m_viewportSize =
                Size.Empty;

            this.m_exportFormat =
                DefaultExportFormat;

            this.OnPreviewChanged();
        }

        private void DisposeCurrentImage()
        {
            if (this.m_image != null)
            {
                this.m_image.Dispose();

                this.m_image = null;
            }
        }

        #endregion

        #region Disposal

        public void Dispose()
        {
            if (this.m_isDisposed)
            {
                return;
            }

            this.m_isDisposed = true;

            this.DisposeCurrentImage();

            this.m_decodeResult = null;

            this.m_imageInfoText =
                string.Empty;

            this.ImageChanged = null;

            this.ImageDecoded = null;

            this.ImageCleared = null;

            this.PreviewChanged = null;

            this.ImageExported = null;

            GC.SuppressFinalize(this);
        }

        #endregion
    }
}