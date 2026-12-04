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

    public class clsTPCSystem
    {
        #region Constants

        public const int HeaderSize = 128;

        public const int EncodingRGB = 2;

        public const int EncodingRGBA = 4;

        #endregion

        #region Texture Decoding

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
