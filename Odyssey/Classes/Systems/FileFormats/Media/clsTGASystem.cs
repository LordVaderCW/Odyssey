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

    public class clsTGASystem
    {
        #region Constants

        public const int HeaderSize = 18;

        public const byte ImageTypeTrueColour = 2;
        public const byte ImageTypeGrayscale = 3;
        public const byte ImageTypeRLETrueColour = 10;
        public const byte ImageTypeRLEGrayscale = 11;

        private const byte DescriptorRightOrigin = 0x10;
        private const byte DescriptorTopOrigin = 0x20;

        #endregion

        #region Image Loading

        public Image LoadImage(byte[] imageData)
        {
            return this.CreateBitmap(
                this.Decode(imageData));
        }

        public Image LoadImage(string filepath)
        {
            return this.LoadImage(
                File.ReadAllBytes(filepath));
        }

        public clsTGADecodeResult Decode(string filepath)
        {
            return this.Decode(
                File.ReadAllBytes(filepath));
        }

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

        private static byte ExpandFiveBitChannel(
            int value)
        {
            return (byte)(
                (value << 3) |
                (value >> 2));
        }

        #endregion

        #region Binary Reading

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
