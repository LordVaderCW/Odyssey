// Odyssey SDK: clsImageViewer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides image viewer functionality in the Odyssey.Classes.Systems.Editor.Images namespace.</summary>
    public sealed class clsImageViewer : IDisposable
    {
        #region Constants

        /// <summary>Stores the min preview zoom.</summary>
        public const double MinPreviewZoom = 0.1;

        /// <summary>Stores the max preview zoom.</summary>
        public const double MaxPreviewZoom = 16.0;

        /// <summary>Stores the default preview zoom.</summary>
        public const double DefaultPreviewZoom = 1.0;

        /// <summary>Stores the default zoom step.</summary>
        public const double DefaultZoomStep = 1.1;

        /// <summary>Stores the custom preview mode.</summary>
        public const string CustomPreviewMode = "Custom Zoom";

        /// <summary>Stores the default export format.</summary>
        public const string DefaultExportFormat = "TGA";

        #endregion

        #region Private Fields

        /// <summary>Stores the m image system.</summary>
        private readonly clsImageSystem m_imageSystem;

        /// <summary>Stores the m image.</summary>
        private Bitmap m_image;

        /// <summary>Stores the m decode result.</summary>
        private clsImageDecodeResult m_decodeResult;

        /// <summary>Stores the m preview mode.</summary>
        private ImagePreviewMode m_previewMode;

        /// <summary>Stores the m preview zoom.</summary>
        private double m_previewZoom;

        /// <summary>Stores the m fixed preview size.</summary>
        private Size m_fixedPreviewSize;

        /// <summary>Stores the m viewport size.</summary>
        private Size m_viewportSize;

        /// <summary>Stores the m export format.</summary>
        private string m_exportFormat;

        /// <summary>Stores the m image info text.</summary>
        private string m_imageInfoText;

        /// <summary>Stores the m bytes per pixel.</summary>
        private int m_bytesPerPixel;

        /// <summary>Stores the m is disposed.</summary>
        private bool m_isDisposed;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the image changed.</summary>
        public event EventHandler ImageChanged;

        /// <summary>Notifies subscribers about the image decoded.</summary>
        public event EventHandler ImageDecoded;

        /// <summary>Notifies subscribers about the image cleared.</summary>
        public event EventHandler ImageCleared;

        /// <summary>Notifies subscribers about the preview changed.</summary>
        public event EventHandler PreviewChanged;

        /// <summary>Notifies subscribers about the image exported.</summary>
        public event EventHandler ImageExported;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsImageViewer</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>clsImageViewer</c>.</summary>
        /// <param name="data">The data value.</param>
        /// <param name="fileName">The file-system path used by this operation.</param>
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

        /// <summary>Gets the image system.</summary>
        public clsImageSystem ImageSystem
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem;
            }
        }

        /// <summary>Gets the decode result.</summary>
        public clsImageDecodeResult DecodeResult
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_decodeResult;
            }
        }

        /// <summary>Gets whether this object has image.</summary>
        public bool HasImage
        {
            get
            {
                return !this.m_isDisposed &&
                    this.m_image != null;
            }
        }

        /// <summary>Gets whether the decoded condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDecoded
        {
            get
            {
                return this.HasImage &&
                    this.m_decodeResult != null;
            }
        }

        /// <summary>Gets whether the disposed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDisposed
        {
            get
            {
                return this.m_isDisposed;
            }
        }

        #endregion

        #region Image Properties

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem.FileName ??
                    string.Empty;
            }
        }

        /// <summary>Gets the width.</summary>
        public int Width
        {
            get
            {
                return this.HasImage
                    ? this.m_image.Width
                    : 0;
            }
        }

        /// <summary>Gets the height.</summary>
        public int Height
        {
            get
            {
                return this.HasImage
                    ? this.m_image.Height
                    : 0;
            }
        }

        /// <summary>Gets the image size.</summary>
        public Size ImageSize
        {
            get
            {
                return new Size(
                    this.Width,
                    this.Height);
            }
        }

        /// <summary>Gets the bytes per pixel.</summary>
        public int BytesPerPixel
        {
            get
            {
                return this.HasImage
                    ? this.m_bytesPerPixel
                    : 0;
            }
        }

        /// <summary>Gets the bits per pixel.</summary>
        public int BitsPerPixel
        {
            get
            {
                return this.BytesPerPixel * 8;
            }
        }

        /// <summary>Gets the pixel format.</summary>
        public PixelFormat PixelFormat
        {
            get
            {
                return this.HasImage
                    ? this.m_image.PixelFormat
                    : PixelFormat.Undefined;
            }
        }

        /// <summary>Gets the pixel count.</summary>
        public long PixelCount
        {
            get
            {
                return (long)this.Width *
                    (long)this.Height;
            }
        }

        /// <summary>Gets the pixel data size.</summary>
        public long PixelDataSize
        {
            get
            {
                return this.PixelCount *
                    this.BytesPerPixel;
            }
        }

        /// <summary>Gets the aspect ratio.</summary>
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

        /// <summary>Gets whether the square condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSquare
        {
            get
            {
                return this.HasImage &&
                    this.Width == this.Height;
            }
        }

        /// <summary>Gets whether the landscape condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLandscape
        {
            get
            {
                return this.HasImage &&
                    this.Width > this.Height;
            }
        }

        /// <summary>Gets whether the portrait condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPortrait
        {
            get
            {
                return this.HasImage &&
                    this.Height > this.Width;
            }
        }

        /// <summary>Gets whether the power of two condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPowerOfTwo
        {
            get
            {
                return this.HasImage &&
                    IsPowerOfTwoDimension(this.Width) &&
                    IsPowerOfTwoDimension(this.Height);
            }
        }

        /// <summary>Gets whether this object has alpha channel.</summary>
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

        /// <summary>Gets or sets the image info text.</summary>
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

        /// <summary>Gets the mip map count.</summary>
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

        /// <summary>Gets the flag1.</summary>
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

        /// <summary>Gets the flag2.</summary>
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

        /// <summary>Gets the flag3.</summary>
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

        /// <summary>Gets the flag4.</summary>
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

        /// <summary>Gets the flag1 hex.</summary>
        public string Flag1Hex
        {
            get
            {
                return this.Flag1.ToString("X2");
            }
        }

        /// <summary>Gets the flag2 hex.</summary>
        public string Flag2Hex
        {
            get
            {
                return this.Flag2.ToString("X2");
            }
        }

        /// <summary>Gets the flag3 hex.</summary>
        public string Flag3Hex
        {
            get
            {
                return this.Flag3.ToString("X2");
            }
        }

        /// <summary>Gets the flag4 hex.</summary>
        public string Flag4Hex
        {
            get
            {
                return this.Flag4.ToString("X2");
            }
        }

        #endregion

        #region Preview Properties

        /// <summary>Gets or sets the preview mode.</summary>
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

        /// <summary>Gets or sets the preview zoom.</summary>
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

        /// <summary>Gets the preview zoom percentage.</summary>
        public double PreviewZoomPercentage
        {
            get
            {
                return this.m_previewZoom * 100.0;
            }
        }

        /// <summary>Gets or sets the fixed preview size.</summary>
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

        /// <summary>Gets or sets the viewport size.</summary>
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

        /// <summary>Gets the preview size.</summary>
        public Size PreviewSize
        {
            get
            {
                return this.GetPreviewLayout().PreviewSize;
            }
        }

        /// <summary>Gets the preview location.</summary>
        public Point PreviewLocation
        {
            get
            {
                return this.GetPreviewLayout().PreviewLocation;
            }
        }

        /// <summary>Gets the preview bounds.</summary>
        public Rectangle PreviewBounds
        {
            get
            {
                return this.GetPreviewLayout().PreviewBounds;
            }
        }

        /// <summary>Gets the effective preview zoom.</summary>
        public double EffectivePreviewZoom
        {
            get
            {
                return this.GetPreviewLayout().Zoom;
            }
        }

        /// <summary>Gets the can zoom in.</summary>
        public bool CanZoomIn
        {
            get
            {
                return this.HasImage &&
                    this.EffectivePreviewZoom <
                    MaxPreviewZoom;
            }
        }

        /// <summary>Gets the can zoom out.</summary>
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

        /// <summary>Gets or sets the export format.</summary>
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

        /// <summary>Gets the export extension.</summary>
        public string ExportExtension
        {
            get
            {
                this.EnsureNotDisposed();

                return this.m_imageSystem.ExportExtension(
                    this.m_exportFormat);
            }
        }

        /// <summary>Gets the default export name.</summary>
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

        /// <summary>Performs the setup pixel array operation.</summary>
        /// <param name="data">The data value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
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

        /// <summary>Performs the setup tpc data operation.</summary>
        /// <param name="data">The data value.</param>
        /// <param name="fileName">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An image file name is required..</exception>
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

        /// <summary>Opens tpc file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An image file path is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The TPC image file was not found..</exception>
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

        /// <summary>Loads tpc image.</summary>
        /// <param name="data">The data value.</param>
        /// <param name="fileName">The file-system path used by this operation.</param>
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

        /// <summary>Decodes image.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The image decoder returned no result..</exception>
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

        /// <summary>Shows image.</summary>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        /// <param name="pixelFormat">The pixel format value.</param>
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

        /// <summary>Creates and replace image.</summary>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        /// <param name="pixelFormat">The pixel format value.</param>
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

        /// <summary>Creates bitmap.</summary>
        /// <param name="pixelData">The pixel data value.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        /// <param name="pixelFormat">The pixel format value.</param>
        /// <returns>The value of <c>bitmap</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pixelData.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: width; height; bytesPerPixel.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: pixelFormat.</exception>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Converts pixel array to bytes.</summary>
        /// <param name="pixelData">The pixel data value.</param>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: pixelData.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: pixelData.</exception>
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

        /// <summary>Applies grayscale palette.</summary>
        /// <param name="bitmap">The bitmap value.</param>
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

        /// <summary>Gets bitmap.</summary>
        /// <returns>The value of <c>(Bitmap)this.m_image.Clone()</c>.</returns>
        public Bitmap GetBitmap()
        {
            this.EnsureImageAvailable();

            return (Bitmap)this.m_image.Clone();
        }

        /// <summary>Gets pixel data.</summary>
        /// <returns>The value of <c>(byte[])bytes.Clone()</c>.</returns>
        public byte[] GetPixelData()
        {
            this.EnsureImageAvailable();

            byte[] bytes = ConvertPixelArrayToBytes(
                this.m_imageSystem.PixelData);

            return (byte[])bytes.Clone();
        }

        /// <summary>Gets pixel.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <returns>The value of <c>this.m_image.GetPixel(x, y)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: x; y.</exception>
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

        /// <summary>Gets preview bitmap.</summary>
        /// <returns>The value of <c>this.GetPreviewBitmap( InterpolationMode.HighQualityBicubic)</c>.</returns>
        public Bitmap GetPreviewBitmap()
        {
            return this.GetPreviewBitmap(
                InterpolationMode.HighQualityBicubic);
        }

        /// <summary>Gets preview bitmap.</summary>
        /// <param name="interpolationMode">The interpolation mode value.</param>
        /// <returns>The resulting <c>Bitmap</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Creates resized bitmap.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <returns>The value of <c>this.CreateResizedBitmap( width, height, InterpolationMode.HighQualityBicubic)</c>.</returns>
        public Bitmap CreateResizedBitmap(
            int width,
            int height)
        {
            return this.CreateResizedBitmap(
                width,
                height,
                InterpolationMode.HighQualityBicubic);
        }

        /// <summary>Creates resized bitmap.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="interpolationMode">The interpolation mode value.</param>
        /// <returns>The resulting <c>Bitmap</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: width; height.</exception>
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

        /// <summary>Sets preview mode.</summary>
        /// <param name="mode">The mode value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: mode.</exception>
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

        /// <summary>Sets preview mode.</summary>
        /// <param name="mode">The mode value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A preview mode is required.; mode.</exception>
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

        /// <summary>Shows actual size.</summary>
        public void ShowActualSize()
        {
            this.SetPreviewMode(
                ImagePreviewMode.Actual);
        }

        /// <summary>Shows fit size.</summary>
        public void ShowFitSize()
        {
            this.SetPreviewMode(
                ImagePreviewMode.Fit);
        }

        /// <summary>Sets fixed preview size.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        public void SetFixedPreviewSize(
            int width,
            int height)
        {
            this.SetFixedPreviewSize(
                new Size(width, height));
        }

        /// <summary>Sets fixed preview size.</summary>
        /// <param name="size">The size value.</param>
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

        /// <summary>Sets viewport size.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        public void SetViewportSize(
            int width,
            int height)
        {
            this.SetViewportSize(
                new Size(width, height));
        }

        /// <summary>Sets viewport size.</summary>
        /// <param name="size">The size value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: size.</exception>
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

        /// <summary>Sets preview zoom.</summary>
        /// <param name="zoom">The zoom value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: zoom.</exception>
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

        /// <summary>Sets preview zoom percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
        public void SetPreviewZoomPercentage(
            double percentage)
        {
            this.SetPreviewZoom(
                percentage / 100.0);
        }

        /// <summary>Performs the zoom in operation.</summary>
        public void ZoomIn()
        {
            this.ZoomIn(DefaultZoomStep);
        }

        /// <summary>Performs the zoom in operation.</summary>
        /// <param name="factor">The factor value.</param>
        public void ZoomIn(double factor)
        {
            this.EnsureImageAvailable();

            ValidateZoomFactor(factor);

            this.SetPreviewZoom(
                this.EffectivePreviewZoom * factor);
        }

        /// <summary>Performs the zoom out operation.</summary>
        public void ZoomOut()
        {
            this.ZoomOut(DefaultZoomStep);
        }

        /// <summary>Performs the zoom out operation.</summary>
        /// <param name="factor">The factor value.</param>
        public void ZoomOut(double factor)
        {
            this.EnsureImageAvailable();

            ValidateZoomFactor(factor);

            this.SetPreviewZoom(
                this.EffectivePreviewZoom / factor);
        }

        /// <summary>Applies wheel zoom.</summary>
        /// <param name="delta">The delta value.</param>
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

        /// <summary>Resets zoom.</summary>
        public void ResetZoom()
        {
            this.ShowActualSize();
        }

        /// <summary>Performs the clamp preview zoom operation.</summary>
        /// <param name="zoom">The zoom value.</param>
        /// <returns>The resulting <c>double</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: zoom.</exception>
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

        /// <summary>Validates zoom factor.</summary>
        /// <param name="factor">The factor value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: factor.</exception>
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

        /// <summary>Gets preview layout.</summary>
        /// <returns>The resulting <c>ImagePreviewLayout</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: Invalid image preview mode..</exception>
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

        /// <summary>Calculates fit zoom.</summary>
        /// <param name="imageSize">The image size value.</param>
        /// <param name="targetSize">The target size value.</param>
        /// <returns>The resulting <c>double</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: targetSize.</exception>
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

        /// <summary>Calculates scaled size.</summary>
        /// <param name="imageSize">The image size value.</param>
        /// <param name="zoom">The zoom value.</param>
        /// <returns>The resulting <c>Size</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: zoom.</exception>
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

        /// <summary>Calculates centered location.</summary>
        /// <param name="previewSize">The preview size value.</param>
        /// <param name="viewportSize">The viewport size value.</param>
        /// <returns>The resulting <c>Point</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: previewSize; viewportSize.</exception>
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

        /// <summary>Parses preview size.</summary>
        /// <param name="previewMode">The preview mode value.</param>
        /// <returns>The resulting <c>Size</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the image to preview point operation.</summary>
        /// <param name="imagePoint">The image point value.</param>
        /// <returns>The resulting <c>Point</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Performs the preview to image point operation.</summary>
        /// <param name="previewPoint">The preview point value.</param>
        /// <returns>The resulting <c>Point</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the IsPointInsideImage predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="imagePoint">The image point value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsPointInsideImage(
            Point imagePoint)
        {
            return this.HasImage &&
                imagePoint.X >= 0 &&
                imagePoint.Y >= 0 &&
                imagePoint.X < this.Width &&
                imagePoint.Y < this.Height;
        }

        /// <summary>Evaluates the IsPointInsidePreview predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="previewPoint">The preview point value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsPointInsidePreview(
            Point previewPoint)
        {
            return this.HasImage &&
                this.GetPreviewLayout()
                    .PreviewBounds.Contains(
                        previewPoint);
        }

        /// <summary>Gets preview pixel.</summary>
        /// <param name="previewPoint">The preview point value.</param>
        /// <returns>The value of <c>this.GetPixel( imagePoint.X, imagePoint.Y)</c>.</returns>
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

        /// <summary>Performs the mip level2 bytes operation.</summary>
        /// <param name="mipLevel">The mip level value.</param>
        /// <param name="dxtBytesPerTexel">The dxt bytes per texel value.</param>
        /// <returns>The value of <c>tpcSystem.MipLevel2Bytes( mipLevel, dxtBytesPerTexel)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: mipLevel; dxtBytesPerTexel.</exception>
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

        /// <summary>Performs the flip image vertically operation.</summary>
        /// <param name="pixelData">The pixel data value.</param>
        /// <param name="stride">The stride value.</param>
        /// <param name="ySize">The y size value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: pixelData.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: stride; ySize.</exception>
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

        /// <summary>Evaluates the IsPowerOfTwoDimension predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt; 0 &amp;&amp; (value &amp; (value - 1)) == 0</c>.</returns>
        public static bool IsPowerOfTwoDimension(
            int value)
        {
            return value > 0 &&
                (value & (value - 1)) == 0;
        }

        #endregion

        #region Export Configuration

        /// <summary>Sets export format.</summary>
        /// <param name="format">The format value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An export format is required..</exception>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets export extension.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The value of <c>this.m_imageSystem.ExportExtension( format.Trim().ToUpperInvariant())</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An export format is required..</exception>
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

        /// <summary>Gets default export name.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The value of <c>this.m_imageSystem.DefaultExportName( format.Trim().ToUpperInvariant())</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An export format is required..</exception>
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

        /// <summary>Exports image.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportImage(string outputPath)
        {
            this.ExportImage(
                outputPath,
                this.m_exportFormat);
        }

        /// <summary>Exports image.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="format">The format value.</param>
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

        /// <summary>Exports image.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="format">The format value.</param>
        /// <param name="exportTXI">The export txi value.</param>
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

        /// <summary>Exports image with txi selection.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="format">The format value.</param>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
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

        /// <summary>Writes tga file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void WriteTGAFile(
            string outputPath)
        {
            this.EnsureImageAvailable();

            ValidateOutputPath(outputPath);

            this.m_imageSystem.WriteTGAFile(
                outputPath);

            this.OnImageExported();
        }

        /// <summary>Saves bitmap.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="format">The format value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: format.</exception>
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

        /// <summary>Saves preview bitmap.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="format">The format value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: format.</exception>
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

        /// <summary>Gets image bytes.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: format.</exception>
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

        /// <summary>Gets preview image bytes.</summary>
        /// <param name="format">The format value.</param>
        /// <returns>The value of <c>stream.ToArray()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: format.</exception>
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

        /// <summary>Gets image info selection.</summary>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
        /// <returns>The value of <c>this.m_imageInfoText.Substring( selectionStart, selectionLength)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: selectionStart; selectionLength.</exception>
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

        /// <summary>Writes txi file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void WriteTXIFile(
            string outputPath)
        {
            this.WriteTXIFile(
                outputPath,
                this.m_imageInfoText);
        }

        /// <summary>Writes txi file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="text">The text value.</param>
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

        /// <summary>Writes txi selection.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="selectionStart">The selection start value.</param>
        /// <param name="selectionLength">The selection length value.</param>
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

        /// <summary>Performs the image summary operation.</summary>
        /// <returns>The value of <c>this.m_imageSystem.ImageSummary()</c>.</returns>
        public string ImageSummary()
        {
            this.EnsureImageAvailable();

            return this.m_imageSystem.ImageSummary();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets preview information.</summary>
        /// <returns>The value of <c>this.GetPreviewLayout() .GetInformation()</c>.</returns>
        public string GetPreviewInformation()
        {
            return this.GetPreviewLayout()
                .GetInformation();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.GetInformation()</c>.</returns>
        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion

        #region Validation

        /// <summary>Validates size.</summary>
        /// <param name="size">The size value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: Image dimensions must be positive..</exception>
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

        /// <summary>Validates output path.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output path refers to a directory..</exception>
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

        /// <summary>Checks not disposed.</summary>
        /// <exception cref="ObjectDisposedException">An explicit check fails: clsImageViewer.</exception>
        private void EnsureNotDisposed()
        {
            if (this.m_isDisposed)
            {
                throw new ObjectDisposedException(
                    "clsImageViewer");
            }
        }

        /// <summary>Checks image available.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No image is currently loaded..</exception>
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

        /// <summary>Performs the on image changed operation.</summary>
        private void OnImageChanged()
        {
            EventHandler handler =
                this.ImageChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on image decoded operation.</summary>
        private void OnImageDecoded()
        {
            EventHandler handler =
                this.ImageDecoded;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on image cleared operation.</summary>
        private void OnImageCleared()
        {
            EventHandler handler =
                this.ImageCleared;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on preview changed operation.</summary>
        private void OnPreviewChanged()
        {
            EventHandler handler =
                this.PreviewChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the on image exported operation.</summary>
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

        /// <summary>Clears image.</summary>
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

        /// <summary>Resets the current object.</summary>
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

        /// <summary>Releases resources used by current image.</summary>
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

        /// <summary>Releases this object's resources and updates its disposed state.</summary>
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