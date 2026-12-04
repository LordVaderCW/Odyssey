using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing.Imaging;

namespace Odyssey.Classes.Systems.Texture.Decoding
{
    public class clsImageDecodeResult
    {
        #region Properties

        public byte[] TPCData { get; set; }

        public byte[] PixelData { get; set; }

        public short XSize { get; set; }

        public short YSize { get; set; }

        public int BytesPerPixel { get; set; }

        public PixelFormat PixelFormat { get; set; }

        public string ImageInfoText { get; set; }

        public bool NeedToFlipForWriting { get; set; }

        public int DataSize { get; set; }

        public int Encoding { get; set; }

        public int MipMapCount { get; set; }

        public byte Flag1 { get; set; }

        public byte Flag2 { get; set; }

        public byte Flag3 { get; set; }

        public byte Flag4 { get; set; }

        public int Stride
        {
            get
            {
                return checked(
                    this.XSize * this.BytesPerPixel);
            }
        }

        public bool IsCompressed
        {
            get
            {
                return this.DataSize > 0;
            }
        }

        public bool HasAlpha
        {
            get
            {
                return this.BytesPerPixel == 4;
            }
        }

        public bool HasTXIData
        {
            get
            {
                return !string.IsNullOrEmpty(
                    this.ImageInfoText);
            }
        }

        #endregion
    }

    public class clsTGADecodeResult
    {
        #region Header Properties

        public byte IDLength { get; set; }

        public byte ColourMapType { get; set; }

        public byte ImageType { get; set; }

        public int ColourMapFirstIndex { get; set; }

        public int ColourMapLength { get; set; }

        public byte ColourMapEntrySize { get; set; }

        public int XOrigin { get; set; }

        public int YOrigin { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public int SourceBitsPerPixel { get; set; }

        public byte ImageDescriptor { get; set; }

        public byte[] ImageID { get; set; }

        #endregion

        #region Decoded Image Properties

        public int BitsPerPixel { get; set; }

        public int BytesPerPixel { get; set; }

        public int AlphaBits { get; set; }

        public PixelFormat PixelFormat { get; set; }

        public byte[] PixelData { get; set; }

        public bool IsCompressed { get; set; }

        public bool IsGrayscale { get; set; }

        public bool IsTopOrigin { get; set; }

        public bool IsRightOrigin { get; set; }

        #endregion

        #region Calculated Properties

        public int Stride
        {
            get
            {
                return checked(
                    this.Width * this.BytesPerPixel);
            }
        }

        public int PixelCount
        {
            get
            {
                return checked(
                    this.Width * this.Height);
            }
        }

        public int DataSize
        {
            get
            {
                return this.PixelData == null
                    ? 0
                    : this.PixelData.Length;
            }
        }

        public bool HasAlpha
        {
            get
            {
                return this.BytesPerPixel == 4 &&
                    (this.AlphaBits > 0 ||
                     (this.IsGrayscale &&
                      this.SourceBitsPerPixel == 16));
            }
        }

        public string CompressionName
        {
            get
            {
                return this.IsCompressed
                    ? "RLE"
                    : "Uncompressed";
            }
        }

        #endregion

        public override string ToString()
        {
            return string.Format(
                "{0} x {1}, {2} bpp, {3}",
                this.Width,
                this.Height,
                this.SourceBitsPerPixel,
                this.CompressionName);
        }
    }



}
