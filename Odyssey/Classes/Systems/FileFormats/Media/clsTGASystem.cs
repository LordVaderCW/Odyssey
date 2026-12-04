// Odyssey SDK: clsTGASystem.cs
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
using System.Runtime.InteropServices;
using Odyssey.Classes.Systems.Texture.Decoding;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    //  ###############################################################################
    //  The TGA subsystem now writes exclusively from decoded BGR or BGRA pixel data. #
    //  This ensures the exported image does not accidentally contain TPC headers,    #
    //  compressed blocks, mipmaps or embedded TXI information.                       #
    //  ###############################################################################
    //      The TGA header remains exactly 18 bytes!    #
    //  Offset	Size	Field                           #
    //  0	    1	    Image ID length                 #
    //  1	    1	    Colour map type                 #
    //  2	    1	    Image type                      #
    //  3	    5	    Colour map specification        #
    //  8	    2	    X origin                        #
    //  10	    2	    Y origin                        #
    //  12	    2	    Width                           #   
    //  14	    2	    Height                          #
    //  16	    1	    Pixel depth                     #  
    //  17	    1	    Image descriptor                #
    //  ================================================== 
    //  This approach also avoids allocating an additional copy of the entire image simply to flip it vertically. (Memory matters!)
    //  The implementation will support the following TGA image types:
    //  TGA type	Description	                Reading	    Writing
    //  1	        Colour-mapped	            No	        No
    //  2	        Uncompressed true-colour	Yes	        Yes
    //  3	        Uncompressed grayscale	    Yes	        Yes
    //  9	        RLE colour-mapped	        No	        No
    //  10	        RLE true-colour	            Yes	        Yes
    //  11	        RLE grayscale	            Yes	        Yes
    //  
    //  It will also support 16-bit true-colour input, converting it into 32-bit BGRA for compatibility with the central image system.
    //    
    //  TGA image orientation
    //  The TGA descriptor specifies the direction in which the pixels are stored. All loaded textures will be normalized to top-left origin.
    //  
    //  Descriptor BITS
    //  Direction       Bit-Code
    //  Top-Left        0x20
    //  Top-Right       0x30
    //  Bottom-Left     0x00
    //  Bottom-Right    0x10
    //  
    //  The decoder handles all four orientations automatically, preventing inverted or horizontally mirrored textures.
    //  
    //  
    //  
    //  
    //  
    //  
    //  
    //  
    //  
    //  
    //  
    //  

    /// <summary>Provides tga system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public class clsTGASystem
    {
        #region Constants

        /// <summary>Stores the header size.</summary>
        public const int HeaderSize = 18;

        /// <summary>Stores the image type true colour.</summary>
        public const byte ImageTypeTrueColour = 2;
        /// <summary>Stores the image type grayscale.</summary>
        public const byte ImageTypeGrayscale = 3;
        /// <summary>Stores the image type rle true colour.</summary>
        public const byte ImageTypeRLETrueColour = 10;
        /// <summary>Stores the image type rle grayscale.</summary>
        public const byte ImageTypeRLEGrayscale = 11;

        /// <summary>Stores the descriptor right origin.</summary>
        private const byte DescriptorRightOrigin = 0x10;
        /// <summary>Stores the descriptor top origin.</summary>
        private const byte DescriptorTopOrigin = 0x20;

        #endregion

        #region Image Loading

        /// <summary>Loads image.</summary>
        /// <param name="imageData">The image data bytes.</param>
        /// <returns>The value of <c>this.CreateBitmap( this.Decode(imageData))</c>.</returns>
        public Image LoadImage(byte[] imageData)
        {
            return this.CreateBitmap(
                this.Decode(imageData));
        }

        /// <summary>Loads image.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>this.LoadImage( File.ReadAllBytes(filepath))</c>.</returns>
        public Image LoadImage(string filepath)
        {
            return this.LoadImage(
                File.ReadAllBytes(filepath));
        }

        /// <summary>Decodes the current object.</summary>
        /// <param name="filepath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>this.Decode( File.ReadAllBytes(filepath))</c>.</returns>
        public clsTGADecodeResult Decode(string filepath)
        {
            return this.Decode(
                File.ReadAllBytes(filepath));
        }

        /// <summary>Decodes the current object.</summary>
        /// <param name="imageData">The image data bytes.</param>
        /// <returns>The value of <c>this.DecodeImage(reader)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: imageData.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The TGA header is incomplete..</exception>
        public clsTGADecodeResult Decode(byte[] imageData)
        {
            if (imageData == null)
            {
                throw new ArgumentNullException("imageData");
            }

            if (imageData.Length < HeaderSize)
            {
                throw new InvalidDataException(
                    "The TGA header is incomplete.");
            }

            using (MemoryStream stream =
                new MemoryStream(imageData, false))
            {
                using (BinaryReader reader =
                    new BinaryReader(stream))
                {
                    return this.DecodeImage(reader);
                }
            }
        }

        #endregion

        #region TGA Decoding

        /// <summary>Decodes image.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private clsTGADecodeResult DecodeImage(
            BinaryReader reader)
        {
            clsTGADecodeResult result =
                new clsTGADecodeResult();

            result.IDLength = reader.ReadByte();
            result.ColourMapType = reader.ReadByte();
            result.ImageType = reader.ReadByte();

            result.ColourMapFirstIndex =
                reader.ReadUInt16();

            result.ColourMapLength =
                reader.ReadUInt16();

            result.ColourMapEntrySize =
                reader.ReadByte();

            result.XOrigin = reader.ReadUInt16();
            result.YOrigin = reader.ReadUInt16();

            result.Width = reader.ReadUInt16();
            result.Height = reader.ReadUInt16();

            result.SourceBitsPerPixel =
                reader.ReadByte();

            result.ImageDescriptor =
                reader.ReadByte();

            this.ValidateHeader(result);

            result.IsTopOrigin =
                (result.ImageDescriptor &
                 DescriptorTopOrigin) != 0;

            result.IsRightOrigin =
                (result.ImageDescriptor &
                 DescriptorRightOrigin) != 0;

            result.AlphaBits =
                result.ImageDescriptor & 0x0F;

            result.IsCompressed =
                result.ImageType ==
                    ImageTypeRLETrueColour ||
                result.ImageType ==
                    ImageTypeRLEGrayscale;

            result.IsGrayscale =
                result.ImageType ==
                    ImageTypeGrayscale ||
                result.ImageType ==
                    ImageTypeRLEGrayscale;

            // Skip the optional image identification field.

            result.ImageID =
                ReadExactBytes(reader, result.IDLength);

            int sourceBytesPerPixel =
                result.SourceBitsPerPixel / 8;

            // Normalize grayscale to BGR.
            // Normalize 16-bit true-colour to BGRA.

            if (result.IsGrayscale)
            {
                result.BytesPerPixel =
                    sourceBytesPerPixel == 2 ? 4 : 3;
            }
            else
            {
                result.BytesPerPixel =
                    sourceBytesPerPixel == 2
                    ? 4
                    : sourceBytesPerPixel;
            }

            result.BitsPerPixel =
                result.BytesPerPixel * 8;

            result.PixelFormat =
                result.BytesPerPixel == 3
                ? PixelFormat.Format24bppRgb
                : PixelFormat.Format32bppArgb;

            int pixelCount = checked(
                result.Width * result.Height);

            int outputLength = checked(
                pixelCount * result.BytesPerPixel);

            result.PixelData = new byte[outputLength];

            if (result.IsCompressed)
            {
                this.DecodeRLE(
                    reader,
                    result,
                    sourceBytesPerPixel,
                    pixelCount);
            }
            else
            {
                this.DecodeUncompressed(
                    reader,
                    result,
                    sourceBytesPerPixel,
                    pixelCount);
            }

            return result;
        }

        #endregion

        #region Header Validation

        /// <summary>Validates header.</summary>
        /// <param name="result">The result value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid TGA image dimensions..</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: Colour-mapped TGA images are not supported.; Unsupported TGA true-colour depth.; Unsupported TGA grayscale depth..</exception>
        private void ValidateHeader(
            clsTGADecodeResult result)
        {
            if (result.Width <= 0 ||
                result.Height <= 0)
            {
                throw new InvalidDataException(
                    "Invalid TGA image dimensions.");
            }

            if (result.ColourMapType != 0)
            {
                throw new NotSupportedException(
                    "Colour-mapped TGA images are not supported.");
            }

            if ((result.ImageDescriptor & 0xC0) != 0)
            {
                throw new NotSupportedException(
                    "Interleaved or reserved TGA layouts " +
                    "are not supported.");
            }

            switch (result.ImageType)
            {
                case ImageTypeTrueColour:
                case ImageTypeRLETrueColour:

                    if (result.SourceBitsPerPixel != 16 &&
                        result.SourceBitsPerPixel != 24 &&
                        result.SourceBitsPerPixel != 32)
                    {
                        throw new NotSupportedException(
                            "Unsupported TGA true-colour depth.");
                    }

                    break;

                case ImageTypeGrayscale:
                case ImageTypeRLEGrayscale:

                    if (result.SourceBitsPerPixel != 8 &&
                        result.SourceBitsPerPixel != 16)
                    {
                        throw new NotSupportedException(
                            "Unsupported TGA grayscale depth.");
                    }

                    break;

                default:

                    throw new NotSupportedException(
                        "Unsupported TGA image type: " +
                        result.ImageType);
            }
        }

        #endregion

        #region Uncompressed Decoding

        /// <summary>Decodes uncompressed.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="result">The result value.</param>
        /// <param name="sourceBytesPerPixel">The source bytes per pixel value.</param>
        /// <param name="pixelCount">The pixel count value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: The TGA pixel data is incomplete..</exception>
        private void DecodeUncompressed(
            BinaryReader reader,
            clsTGADecodeResult result,
            int sourceBytesPerPixel,
            int pixelCount)
        {
            long requiredLength =
                (long)pixelCount * sourceBytesPerPixel;

            long remainingLength =
                reader.BaseStream.Length -
                reader.BaseStream.Position;

            if (remainingLength < requiredLength)
            {
                throw new InvalidDataException(
                    "The TGA pixel data is incomplete.");
            }

            byte[] sourcePixel =
                new byte[sourceBytesPerPixel];

            for (int i = 0; i < pixelCount; i++)
            {
                ReadPixel(reader, sourcePixel);

                this.WriteDecodedPixel(
                    result,
                    sourcePixel,
                    i);
            }
        }

        #endregion

        #region RLE Decoding

        /// <summary>Decodes rle.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="result">The result value.</param>
        /// <param name="sourceBytesPerPixel">The source bytes per pixel value.</param>
        /// <param name="pixelCount">The pixel count value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void DecodeRLE(
            BinaryReader reader,
            clsTGADecodeResult result,
            int sourceBytesPerPixel,
            int pixelCount)
        {
            byte[] sourcePixel =
                new byte[sourceBytesPerPixel];

            int currentPixel = 0;

            while (currentPixel < pixelCount)
            {
                byte packetHeader = reader.ReadByte();

                int packetCount =
                    (packetHeader & 0x7F) + 1;

                bool isRunLengthPacket =
                    (packetHeader & 0x80) != 0;

                if (packetCount >
                    pixelCount - currentPixel)
                {
                    throw new InvalidDataException(
                        "The TGA RLE packet exceeds " +
                        "the image boundaries.");
                }

                if (isRunLengthPacket)
                {
                    ReadPixel(reader, sourcePixel);

                    for (int i = 0;
                        i < packetCount;
                        i++)
                    {
                        this.WriteDecodedPixel(
                            result,
                            sourcePixel,
                            currentPixel);

                        currentPixel++;
                    }
                }
                else
                {
                    for (int i = 0;
                        i < packetCount;
                        i++)
                    {
                        ReadPixel(reader, sourcePixel);

                        this.WriteDecodedPixel(
                            result,
                            sourcePixel,
                            currentPixel);

                        currentPixel++;
                    }
                }
            }
        }

        #endregion

        #region Pixel Conversion

        /// <summary>Writes decoded pixel.</summary>
        /// <param name="result">The result value.</param>
        /// <param name="sourcePixel">The source pixel bytes.</param>
        /// <param name="pixelIndex">The pixel index value.</param>
        private void WriteDecodedPixel(
            clsTGADecodeResult result,
            byte[] sourcePixel,
            int pixelIndex)
        {
            int x = pixelIndex % result.Width;
            int y = pixelIndex / result.Width;

            // Normalize horizontal orientation.

            if (result.IsRightOrigin)
            {
                x = result.Width - x - 1;
            }

            // Normalize vertical orientation.

            if (!result.IsTopOrigin)
            {
                y = result.Height - y - 1;
            }

            int destinationOffset = checked(
                (y * result.Width + x) *
                result.BytesPerPixel);

            byte[] destination = result.PixelData;

            if (result.IsGrayscale)
            {
                byte intensity = sourcePixel[0];

                destination[destinationOffset] =
                    intensity;

                destination[destinationOffset + 1] =
                    intensity;

                destination[destinationOffset + 2] =
                    intensity;

                if (result.BytesPerPixel == 4)
                {
                    destination[destinationOffset + 3] =
                        sourcePixel[1];
                }

                return;
            }

            if (result.SourceBitsPerPixel == 16)
            {
                ushort packed = (ushort)(
                    sourcePixel[0] |
                    (sourcePixel[1] << 8));

                int blue = packed & 0x1F;

                int green =
                    (packed >> 5) & 0x1F;

                int red =
                    (packed >> 10) & 0x1F;

                destination[destinationOffset] =
                    ExpandFiveBitChannel(blue);

                destination[destinationOffset + 1] =
                    ExpandFiveBitChannel(green);

                destination[destinationOffset + 2] =
                    ExpandFiveBitChannel(red);

                destination[destinationOffset + 3] =
                    result.AlphaBits > 0
                    ? ((packed & 0x8000) != 0
                        ? (byte)255
                        : (byte)0)
                    : (byte)255;

                return;
            }

            // Standard TGA pixels are already BGR or BGRA.

            destination[destinationOffset] =
                sourcePixel[0];

            destination[destinationOffset + 1] =
                sourcePixel[1];

            destination[destinationOffset + 2] =
                sourcePixel[2];

            if (result.BytesPerPixel == 4)
            {
                destination[destinationOffset + 3] =
                    result.AlphaBits > 0
                    ? sourcePixel[3]
                    : (byte)255;
            }
        }

        /// <summary>Performs the expand five bit channel operation.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>(byte)( (value &lt;&lt; 3) | (value &gt;&gt; 2))</c>.</returns>
        private static byte ExpandFiveBitChannel(
            int value)
        {
            return (byte)(
                (value << 3) |
                (value >> 2));
        }

        #endregion

        #region Binary Reading

        /// <summary>Reads pixel.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="pixel">The pixel bytes.</param>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of TGA pixel data..</exception>
        private static void ReadPixel(
            BinaryReader reader,
            byte[] pixel)
        {
            int offset = 0;

            while (offset < pixel.Length)
            {
                int bytesRead = reader.Read(
                    pixel,
                    offset,
                    pixel.Length - offset);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException(
                        "Unexpected end of TGA pixel data.");
                }

                offset += bytesRead;
            }
        }

        /// <summary>Reads exact bytes.</summary>
        /// <param name="reader">The reader used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="count">The count value.</param>
        /// <returns>The value of <c>data</c>.</returns>
        /// <exception cref="EndOfStreamException">An explicit check fails: Unexpected end of TGA data..</exception>
        private static byte[] ReadExactBytes(
            BinaryReader reader,
            int count)
        {
            byte[] data = reader.ReadBytes(count);

            if (data.Length != count)
            {
                throw new EndOfStreamException(
                    "Unexpected end of TGA data.");
            }

            return data;
        }

        #endregion

        #region Bitmap Creation

        /// <summary>Creates bitmap.</summary>
        /// <param name="result">The result value.</param>
        /// <returns>The value of <c>bitmap</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: result.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The decoded TGA pixel buffer is empty.; Invalid TGA image dimensions.; The decoded pixel buffer is incomplete..</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: Unsupported decoded pixel format..</exception>
        public Bitmap CreateBitmap(
            clsTGADecodeResult result)
        {
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            if (result.PixelData == null)
            {
                throw new InvalidDataException(
                    "The decoded TGA pixel buffer is empty.");
            }

            if (result.Width <= 0 ||
                result.Height <= 0)
            {
                throw new InvalidDataException(
                    "Invalid TGA image dimensions.");
            }

            PixelFormat pixelFormat;

            if (result.BytesPerPixel == 3)
            {
                pixelFormat =
                    PixelFormat.Format24bppRgb;
            }
            else if (result.BytesPerPixel == 4)
            {
                pixelFormat =
                    PixelFormat.Format32bppArgb;
            }
            else
            {
                throw new NotSupportedException(
                    "Unsupported decoded pixel format.");
            }

            int sourceStride = checked(
                result.Width * result.BytesPerPixel);

            int requiredLength = checked(
                sourceStride * result.Height);

            if (result.PixelData.Length < requiredLength)
            {
                throw new InvalidDataException(
                    "The decoded pixel buffer is incomplete.");
            }

            Bitmap bitmap = new Bitmap(
                result.Width,
                result.Height,
                pixelFormat);

            try
            {
                Rectangle rectangle = new Rectangle(
                    0,
                    0,
                    result.Width,
                    result.Height);

                BitmapData bitmapData = bitmap.LockBits(
                    rectangle,
                    ImageLockMode.WriteOnly,
                    pixelFormat);

                try
                {
                    for (int y = 0;
                        y < result.Height;
                        y++)
                    {
                        IntPtr destination =
                            IntPtr.Add(
                                bitmapData.Scan0,
                                y * bitmapData.Stride);

                        Marshal.Copy(
                            result.PixelData,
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

        #endregion

        #region Compatibility Method

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="xSize">The x size value.</param>
        /// <param name="ySize">The y size value.</param>
        /// <param name="bitsPerPixel">The bits per pixel value.</param>
        /// <param name="dataSize">The data size value.</param>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="tpcData">The tpc data bytes.</param>
        public void WriteFile(
            string outputPath,
            short xSize,
            short ySize,
            short bitsPerPixel,
            int dataSize,
            byte[] pixelData,
            byte[] tpcData)
        {
            this.WriteFile(
                outputPath,
                xSize,
                ySize,
                bitsPerPixel,
                pixelData,
                false);
        }

        #endregion

        #region TGA Writing

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bitsPerPixel">The bits per pixel value.</param>
        /// <param name="pixelData">The pixel data bytes.</param>
        public void WriteFile(
            string outputPath,
            int width,
            int height,
            int bitsPerPixel,
            byte[] pixelData)
        {
            this.WriteFile(
                outputPath,
                width,
                height,
                bitsPerPixel,
                pixelData,
                false);
        }

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bitsPerPixel">The bits per pixel value.</param>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="useRLECompression">The use rle compression value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An output path is required..</exception>
        /// <exception cref="ArgumentNullException">An explicit check fails: pixelData.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: width; height.</exception>
        /// <exception cref="NotSupportedException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The pixel buffer is incomplete..</exception>
        public void WriteFile(
            string outputPath,
            int width,
            int height,
            int bitsPerPixel,
            byte[] pixelData,
            bool useRLECompression)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "An output path is required.",
                    "outputPath");
            }

            if (pixelData == null)
            {
                throw new ArgumentNullException("pixelData");
            }

            if (width <= 0 || width > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException("width");
            }

            if (height <= 0 || height > ushort.MaxValue)
            {
                throw new ArgumentOutOfRangeException("height");
            }

            if (bitsPerPixel != 8 &&
                bitsPerPixel != 24 &&
                bitsPerPixel != 32)
            {
                throw new NotSupportedException(
                    "Only 8-bit grayscale, 24-bit BGR " +
                    "and 32-bit BGRA output is supported.");
            }

            int bytesPerPixel = bitsPerPixel / 8;

            int stride = checked(
                width * bytesPerPixel);

            int requiredLength = checked(
                stride * height);

            if (pixelData.Length < requiredLength)
            {
                throw new InvalidDataException(
                    "The pixel buffer is incomplete.");
            }

            bool grayscale = bitsPerPixel == 8;

            byte imageType;

            if (grayscale)
            {
                imageType = useRLECompression
                    ? ImageTypeRLEGrayscale
                    : ImageTypeGrayscale;
            }
            else
            {
                imageType = useRLECompression
                    ? ImageTypeRLETrueColour
                    : ImageTypeTrueColour;
            }

            using (FileStream stream = new FileStream(
                outputPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            {
                using (BinaryWriter writer =
                    new BinaryWriter(stream))
                {
                    this.WriteHeader(
                        writer,
                        width,
                        height,
                        bitsPerPixel,
                        imageType);

                    if (useRLECompression)
                    {
                        this.WriteRLE(
                            writer,
                            pixelData,
                            width,
                            height,
                            bytesPerPixel);
                    }
                    else
                    {
                        this.WriteUncompressed(
                            writer,
                            pixelData,
                            stride,
                            height);
                    }
                }
            }
        }

        /// <summary>Writes header.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bitsPerPixel">The bits per pixel value.</param>
        /// <param name="imageType">The image type value.</param>
        private void WriteHeader(
            BinaryWriter writer,
            int width,
            int height,
            int bitsPerPixel,
            byte imageType)
        {
            // Image identification.

            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write(imageType);

            // Colour map specification.

            writer.Write((ushort)0);
            writer.Write((ushort)0);
            writer.Write((byte)0);

            // Image origins.

            writer.Write((ushort)0);
            writer.Write((ushort)0);

            // Image dimensions.

            writer.Write((ushort)width);
            writer.Write((ushort)height);

            // Pixel depth.

            writer.Write((byte)bitsPerPixel);

            // Bottom-left origin.
            // Eight alpha bits for 32-bit images.

            byte descriptor =
                bitsPerPixel == 32
                ? (byte)8
                : (byte)0;

            writer.Write(descriptor);
        }

        /// <summary>Writes uncompressed.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="stride">The stride value.</param>
        /// <param name="height">The height value.</param>
        private void WriteUncompressed(
            BinaryWriter writer,
            byte[] pixelData,
            int stride,
            int height)
        {
            // Write bottom-up without copying the image.

            for (int y = height - 1; y >= 0; y--)
            {
                writer.Write(
                    pixelData,
                    y * stride,
                    stride);
            }
        }

        #endregion

        #region RLE Encoding

        /// <summary>Writes rle.</summary>
        /// <param name="writer">The writer used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        private void WriteRLE(
            BinaryWriter writer,
            byte[] pixelData,
            int width,
            int height,
            int bytesPerPixel)
        {
            int stride = checked(
                width * bytesPerPixel);

            // Encode each scanline independently.
            // TGA packets contain at most 128 pixels.

            for (int y = height - 1; y >= 0; y--)
            {
                int rowOffset = y * stride;

                int x = 0;

                while (x < width)
                {
                    int runLength = GetRunLength(
                        pixelData,
                        rowOffset,
                        x,
                        width,
                        bytesPerPixel);

                    if (runLength >= 2)
                    {
                        writer.Write((byte)(
                            0x80 | (runLength - 1)));

                        writer.Write(
                            pixelData,
                            rowOffset + x * bytesPerPixel,
                            bytesPerPixel);

                        x += runLength;
                    }
                    else
                    {
                        int rawStart = x;
                        int rawCount = 1;

                        x++;

                        while (x < width &&
                               rawCount < 128)
                        {
                            int nextRun = GetRunLength(
                                pixelData,
                                rowOffset,
                                x,
                                width,
                                bytesPerPixel);

                            if (nextRun >= 2)
                            {
                                break;
                            }

                            rawCount++;
                            x++;
                        }

                        writer.Write(
                            (byte)(rawCount - 1));

                        writer.Write(
                            pixelData,
                            rowOffset +
                                rawStart * bytesPerPixel,
                            rawCount * bytesPerPixel);
                    }
                }
            }
        }

        /// <summary>Gets run length.</summary>
        /// <param name="pixelData">The pixel data bytes.</param>
        /// <param name="rowOffset">The row offset value.</param>
        /// <param name="startPixel">The start pixel value.</param>
        /// <param name="width">The width value.</param>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        private static int GetRunLength(
            byte[] pixelData,
            int rowOffset,
            int startPixel,
            int width,
            int bytesPerPixel)
        {
            int count = 1;

            int firstOffset =
                rowOffset +
                startPixel * bytesPerPixel;

            while (count < 128 &&
                   startPixel + count < width)
            {
                int nextOffset =
                    rowOffset +
                    (startPixel + count) *
                    bytesPerPixel;

                if (!PixelsEqual(
                    pixelData,
                    firstOffset,
                    nextOffset,
                    bytesPerPixel))
                {
                    break;
                }

                count++;
            }

            return count;
        }

        /// <summary>Performs the pixels equal operation.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="firstOffset">The first offset value.</param>
        /// <param name="secondOffset">The second offset value.</param>
        /// <param name="bytesPerPixel">The bytes per pixel value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool PixelsEqual(
            byte[] data,
            int firstOffset,
            int secondOffset,
            int bytesPerPixel)
        {
            for (int i = 0; i < bytesPerPixel; i++)
            {
                if (data[firstOffset + i] !=
                    data[secondOffset + i])
                {
                    return false;
                }
            }

            return true;
        }

        #endregion
    }


}
