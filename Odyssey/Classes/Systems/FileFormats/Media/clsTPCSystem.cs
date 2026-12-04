// Odyssey SDK: clsTPCSystem.cs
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
using Odyssey.Classes.Systems.Texture.Decoding;
using System.IO;
using System.Drawing.Imaging;
using Odyssey.Classes.Systems.Texture;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    //  ##############################################################################
    //  TPC SYSTEM
    //  This is the main texture decoding subsystem.
    //  The TPC format is particularly important because it contains the native texture resources used by the Odyssey engine.
    //  ##############################################################################
    //  TPC texture structure
    //  
    //  TPC header — 128 bytes (Dimensions, encoding, data size, mipmap count and additional header information)
    //  Base texture - MIP LEVEL 0 (Uncompressed RGB/RGBA or compressed DXT blocks)
    //
    //  ############      
    //  ############    #########
    //  ############    #########   #####           
    //  ############    #########   #####   ###     Additional Bitmaps
    //  ############    #########   #####   ###     Successively smaller texture levels.
    //
    //  Embedded TXI information
    //  Optional texture properties and rendering directives
    //  envmaptexture CM_Baremetal (example)
    //  
    // The following implementation supports standard uncompressed RGB/RGBA textures and compressed DXT1/DXT5 textures. 
    // It also calculates mipmap sizes using the actual image dimensions.

    /// <summary>Provides tpc system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public class clsTPCSystem
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        public const int HeaderSize = 128;

        /// <summary>Stores the encoding rgb.</summary>
        public const int EncodingRGB = 2;

        /// <summary>Stores the encoding rgba.</summary>
        public const int EncodingRGBA = 4;

        #endregion

        #region Texture Decoding

        /// <summary>Decodes the current object.</summary>
        /// <param name="sourceData">The source data bytes.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: sourceData.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The TPC header is incomplete.; The TPC base texture is incomplete..</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: The compressed TPC layout is not supported.; Unsupported compressed TPC encoding..</exception>
        public clsImageDecodeResult Decode(
            byte[] sourceData)
        {
            if (sourceData == null)
            {
                throw new ArgumentNullException(
                    "sourceData");
            }

            if (sourceData.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The TPC header is incomplete.");
            }

            clsImageDecodeResult result =
                new clsImageDecodeResult();

            using (MemoryStream stream =
                new MemoryStream(sourceData, false))
            {
                using (BinaryReader reader =
                    new BinaryReader(stream))
                {
                    result.DataSize =
                        reader.ReadInt32();

                    result.Flag1 = reader.ReadByte();
                    result.Flag2 = reader.ReadByte();
                    result.Flag3 = reader.ReadByte();
                    result.Flag4 = reader.ReadByte();

                    result.XSize = reader.ReadInt16();
                    result.YSize = reader.ReadInt16();

                    result.Encoding = reader.ReadByte();

                    result.MipMapCount =
                        reader.ReadByte();
                }
            }

            ValidateHeader(result);

            result.TPCData =
                (byte[])sourceData.Clone();

            int width = result.XSize;
            int height = result.YSize;

            bool compressed = result.DataSize > 0;

            int baseLevelSize = GetMipLevelSize(
                width,
                height,
                result.Encoding,
                compressed);

            if ((long)HeaderSize + baseLevelSize >
                sourceData.Length)
            {
                throw new InvalidDataException(
                    "The TPC base texture is incomplete.");
            }

            byte[] baseLevel = new byte[baseLevelSize];

            Buffer.BlockCopy(
                sourceData,
                HeaderSize,
                baseLevel,
                0,
                baseLevelSize);

            if (compressed)
            {
                if (result.DataSize != baseLevelSize)
                {
                    throw new NotSupportedException(
                        "The compressed TPC layout is not supported.");
                }

                result.BytesPerPixel = 4;

                result.PixelFormat =
                    PixelFormat.Format32bppArgb;

                switch (result.Encoding)
                {
                    case EncodingRGB:

                        result.PixelData =
                            clsDXTSystem.DecodeDXT1(
                                baseLevel,
                                width,
                                height);

                        break;

                    case EncodingRGBA:

                        result.PixelData =
                            clsDXTSystem.DecodeDXT5(
                                baseLevel,
                                width,
                                height);

                        break;

                    default:

                        throw new NotSupportedException(
                            "Unsupported compressed TPC encoding.");
                }
            }
            else
            {
                result.BytesPerPixel =
                    result.Encoding == EncodingRGB
                    ? 3
                    : 4;

                result.PixelFormat =
                    result.BytesPerPixel == 3
                    ? PixelFormat.Format24bppRgb
                    : PixelFormat.Format32bppArgb;

                result.PixelData = baseLevel;

                SwapRedBlueChannels(
                    result.PixelData,
                    checked(width * height),
                    result.BytesPerPixel);
            }

            // Normalize all decoded pixels to top-left origin.

            clsImageSystem.FlipImageVertically(
                result.PixelData,
                checked(width * result.BytesPerPixel),
                height);

            result.NeedToFlipForWriting = false;

            result.ImageInfoText = ReadImageInfoText(
                sourceData,
                width,
                height,
                result.MipMapCount,
                result.Encoding,
                compressed);

            return result;
        }

        #endregion

        #region Header Validation

        /// <summary>Validates header.</summary>
        /// <param name="result">The result value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid TPC image dimensions.; Invalid TPC data size.; Invalid TPC mipmap count..</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: Unsupported TPC mipmap layout..</exception>
        private static void ValidateHeader(
            clsImageDecodeResult result)
        {
            if (result.XSize <= 0 ||
                result.YSize <= 0)
            {
                throw new InvalidDataException(
                    "Invalid TPC image dimensions.");
            }

            if (result.DataSize < 0)
            {
                throw new InvalidDataException(
                    "Invalid TPC data size.");
            }

            if (result.Encoding != EncodingRGB &&
                result.Encoding != EncodingRGBA)
            {
                throw new NotSupportedException(
                    "Unsupported TPC encoding: " +
                    result.Encoding);
            }

            if (result.MipMapCount <= 0)
            {
                throw new InvalidDataException(
                    "Invalid TPC mipmap count.");
            }

            int width = result.XSize;
            int height = result.YSize;

            int maximumMipCount = 1;

            while (width > 1 || height > 1)
            {
                width = Math.Max(1, width / 2);
                height = Math.Max(1, height / 2);

                maximumMipCount++;
            }

            if (result.MipMapCount > maximumMipCount)
            {
                throw new NotSupportedException(
                    "Unsupported TPC mipmap layout.");
            }
        }

        #endregion

        #region Mipmap Calculations

        /// <summary>Gets mip level size.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="compressed">The compressed value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: width; height.</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: Unsupported TPC encoding..</exception>
        public static int GetMipLevelSize(
            int width,
            int height,
            int encoding,
            bool compressed)
        {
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

            if (encoding != EncodingRGB &&
                encoding != EncodingRGBA)
            {
                throw new NotSupportedException(
                    "Unsupported TPC encoding.");
            }

            checked
            {
                if (compressed)
                {
                    int blocksX = Math.Max(
                        1,
                        (width + 3) / 4);

                    int blocksY = Math.Max(
                        1,
                        (height + 3) / 4);

                    int bytesPerBlock =
                        encoding == EncodingRGB
                        ? 8
                        : 16;

                    return blocksX *
                        blocksY *
                        bytesPerBlock;
                }

                int bytesPerPixel =
                    encoding == EncodingRGB
                    ? 3
                    : 4;

                return width *
                    height *
                    bytesPerPixel;
            }
        }

        /// <summary>Gets mip chain size.</summary>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="mipMapCount">The mip map count value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="compressed">The compressed value.</param>
        /// <returns>The value of <c>totalSize</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: mipMapCount.</exception>
        public static int GetMipChainSize(
            int width,
            int height,
            int mipMapCount,
            int encoding,
            bool compressed)
        {
            if (mipMapCount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "mipMapCount");
            }

            int totalSize = 0;

            checked
            {
                for (int i = 0; i < mipMapCount; i++)
                {
                    totalSize += GetMipLevelSize(
                        width,
                        height,
                        encoding,
                        compressed);

                    width = Math.Max(1, width / 2);
                    height = Math.Max(1, height / 2);
                }
            }

            return totalSize;
        }

        // Retained for compatibility with legacy callers.
        // Prefer GetMipChainSize for new code.

        /// <summary>Performs the mip level2 bytes operation.</summary>
        /// <param name="mipLevel">The mip level value.</param>
        /// <param name="dxtBytesPerTexel">The dxt bytes per texel value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: dxtBytesPerTexel.</exception>
        public int MipLevel2Bytes(
            int mipLevel,
            int dxtBytesPerTexel)
        {
            int[] legacySizes = new int[]
            {
                0,
                16,
                32,
                48,
                112,
                368,
                1392,
                5488,
                21872,
                87408,
                349552,
                1398128
            };

            if (mipLevel < 0 ||
                mipLevel >= legacySizes.Length)
            {
                return 0;
            }

            if (dxtBytesPerTexel <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "dxtBytesPerTexel");
            }

            return checked((int)Math.Round(
                legacySizes[mipLevel] *
                (dxtBytesPerTexel / 16.0)));
        }

        #endregion

        #region Pixel Conversion

        /// <summary>Performs the swap red blue channels operation.</summary>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="pixelCount">The pixel count value.</param>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        private static void SwapRedBlueChannels(
            byte[] pixelData,
            int pixelCount,
            int bytesPerPixel)
        {
            for (int i = 0; i < pixelCount; i++)
            {
                int offset = i * bytesPerPixel;

                byte red = pixelData[offset];

                pixelData[offset] =
                    pixelData[offset + 2];

                pixelData[offset + 2] = red;
            }
        }

        #endregion

        #region TXI Information

        /// <summary>Reads image info text.</summary>
        /// <param name="sourceData">The source data bytes.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="mipMapCount">The mip map count value.</param>
        /// <param name="encoding">The encoding value.</param>
        /// <param name="compressed">The compressed value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: The TPC mipmap chain is incomplete..</exception>
        private static string ReadImageInfoText(
            byte[] sourceData,
            int width,
            int height,
            int mipMapCount,
            int encoding,
            bool compressed)
        {
            int textureSize = GetMipChainSize(
                width,
                height,
                mipMapCount,
                encoding,
                compressed);

            int textOffset = checked(
                HeaderSize + textureSize);

            if (textOffset > sourceData.Length)
            {
                throw new InvalidDataException(
                    "The TPC mipmap chain is incomplete.");
            }

            if (textOffset == sourceData.Length)
            {
                return string.Empty;
            }

            int textLength =
                sourceData.Length - textOffset;

            return System.Text.Encoding.ASCII
                .GetString(
                    sourceData,
                    textOffset,
                    textLength)
                .TrimEnd('\0');
        }

        #endregion

        #region TPC Writing

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="tpcData">The tpc data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: tpcData.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The TPC data is incomplete..</exception>
        public void WriteFile(
            string outputPath,
            byte[] tpcData)
        {
            if (tpcData == null)
            {
                throw new ArgumentNullException(
                    "tpcData");
            }

            if (tpcData.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The TPC data is incomplete.");
            }

            File.WriteAllBytes(
                outputPath,
                tpcData);
        }

        #endregion
    }
}
