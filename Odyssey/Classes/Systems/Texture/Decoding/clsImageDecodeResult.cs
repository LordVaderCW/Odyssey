// Odyssey SDK: clsImageDecodeResult.cs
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
using System.Drawing.Imaging;

namespace Odyssey.Classes.Systems.Texture.Decoding
{
    /// <summary>Provides image decode result functionality in the Odyssey.Classes.Systems.Texture.Decoding namespace.</summary>
    public class clsImageDecodeResult
    {
        #region Properties

        /// <summary>Gets or sets the tpc data.</summary>
        public byte[] TPCData { get; set; }

        /// <summary>Gets or sets the pixel data.</summary>
        public byte[] PixelData { get; set; }

        /// <summary>Gets or sets the x size.</summary>
        public short XSize { get; set; }

        /// <summary>Gets or sets the y size.</summary>
        public short YSize { get; set; }

        /// <summary>Gets or sets the bytes per pixel.</summary>
        public int BytesPerPixel { get; set; }

        /// <summary>Gets or sets the pixel format.</summary>
        public PixelFormat PixelFormat { get; set; }

        /// <summary>Gets or sets the image info text.</summary>
        public string ImageInfoText { get; set; }

        /// <summary>Gets or sets the need to flip for writing.</summary>
        public bool NeedToFlipForWriting { get; set; }

        /// <summary>Gets or sets the data size.</summary>
        public int DataSize { get; set; }

        /// <summary>Gets or sets the encoding.</summary>
        public int Encoding { get; set; }

        /// <summary>Gets or sets the mip map count.</summary>
        public int MipMapCount { get; set; }

        /// <summary>Gets or sets the flag1.</summary>
        public byte Flag1 { get; set; }

        /// <summary>Gets or sets the flag2.</summary>
        public byte Flag2 { get; set; }

        /// <summary>Gets or sets the flag3.</summary>
        public byte Flag3 { get; set; }

        /// <summary>Gets or sets the flag4.</summary>
        public byte Flag4 { get; set; }

        /// <summary>Gets the stride.</summary>
        public int Stride
        {
            get
            {
                return checked(
                    this.XSize * this.BytesPerPixel);
            }
        }

        /// <summary>Gets whether the compressed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCompressed
        {
            get
            {
                return this.DataSize > 0;
            }
        }

        /// <summary>Gets whether this object has alpha.</summary>
        public bool HasAlpha
        {
            get
            {
                return this.BytesPerPixel == 4;
            }
        }

        /// <summary>Gets whether this object has txi data.</summary>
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

    /// <summary>Provides tga decode result functionality in the Odyssey.Classes.Systems.Texture.Decoding namespace.</summary>
    public class clsTGADecodeResult
    {
        #region Header Properties

        /// <summary>Gets or sets the id length.</summary>
        public byte IDLength { get; set; }

        /// <summary>Gets or sets the colour map type.</summary>
        public byte ColourMapType { get; set; }

        /// <summary>Gets or sets the image type.</summary>
        public byte ImageType { get; set; }

        /// <summary>Gets or sets the colour map first index.</summary>
        public int ColourMapFirstIndex { get; set; }

        /// <summary>Gets or sets the colour map length.</summary>
        public int ColourMapLength { get; set; }

        /// <summary>Gets or sets the colour map entry size.</summary>
        public byte ColourMapEntrySize { get; set; }

        /// <summary>Gets or sets the x origin.</summary>
        public int XOrigin { get; set; }

        /// <summary>Gets or sets the y origin.</summary>
        public int YOrigin { get; set; }

        /// <summary>Gets or sets the width.</summary>
        public int Width { get; set; }

        /// <summary>Gets or sets the height.</summary>
        public int Height { get; set; }

        /// <summary>Gets or sets the source bits per pixel.</summary>
        public int SourceBitsPerPixel { get; set; }

        /// <summary>Gets or sets the image descriptor.</summary>
        public byte ImageDescriptor { get; set; }

        /// <summary>Gets or sets the image id.</summary>
        public byte[] ImageID { get; set; }

        #endregion

        #region Decoded Image Properties

        /// <summary>Gets or sets the bits per pixel.</summary>
        public int BitsPerPixel { get; set; }

        /// <summary>Gets or sets the bytes per pixel.</summary>
        public int BytesPerPixel { get; set; }

        /// <summary>Gets or sets the alpha bits.</summary>
        public int AlphaBits { get; set; }

        /// <summary>Gets or sets the pixel format.</summary>
        public PixelFormat PixelFormat { get; set; }

        /// <summary>Gets or sets the pixel data.</summary>
        public byte[] PixelData { get; set; }

        /// <summary>Gets or sets the is compressed.</summary>
        public bool IsCompressed { get; set; }

        /// <summary>Gets or sets the is grayscale.</summary>
        public bool IsGrayscale { get; set; }

        /// <summary>Gets or sets the is top origin.</summary>
        public bool IsTopOrigin { get; set; }

        /// <summary>Gets or sets the is right origin.</summary>
        public bool IsRightOrigin { get; set; }

        #endregion

        #region Calculated Properties

        /// <summary>Gets the stride.</summary>
        public int Stride
        {
            get
            {
                return checked(
                    this.Width * this.BytesPerPixel);
            }
        }

        /// <summary>Gets the pixel count.</summary>
        public int PixelCount
        {
            get
            {
                return checked(
                    this.Width * this.Height);
            }
        }

        /// <summary>Gets the data size.</summary>
        public int DataSize
        {
            get
            {
                return this.PixelData == null
                    ? 0
                    : this.PixelData.Length;
            }
        }

        /// <summary>Gets whether this object has alpha.</summary>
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

        /// <summary>Gets the compression name.</summary>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
