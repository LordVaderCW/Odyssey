// Odyssey SDK: clsDXTSystem.cs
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
using System.IO;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    //  ##############################################################################
    //  
    //  DXT System Decoder. 
    //  
    //  DXT compression works on blocks of 4 × 4 pixels.
    //  DXT1/BC1 [16 Decoded Pixels (8bytes)]               DXT5 / BC3  [16 Decoded Pixels (16bytes)]    
    //  X X X X                                             #######X    Per compressed block
    //  X X X X  Per compressed blockColour endpoints       #####XXX    Separate interpolated alpha information
    //  X X X X  and colour indices,                        ###XXXXX    and colour information.
    //  X X X X  with optional 1-bit transparency.          #XXXXXXX    
    //  
    //  The implementation below produces BGRA pixel buffers directly, 
    //  without requiring unsafe code, pinned arrays or native DLL calls.
    // 
    //  This depricates the need for TPC Tool. 
    //  ##############################################################################



    /// <summary>Provides dxt system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public static class clsDXTSystem
    {
        #region DXT1 Decoding

        /// <summary>Decodes dxt1.</summary>
        /// <param name="sourceData">The source data bytes.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <returns>The value of <c>output</c>.</returns>
        public static byte[] DecodeDXT1(
            byte[] sourceData,
            int width,
            int height)
        {
            ValidateSource(
                sourceData,
                width,
                height,
                8);

            byte[] output = new byte[
                checked(width * height * 4)];

            byte[] colours = new byte[16];

            int blocksX = (width + 3) / 4;
            int blocksY = (height + 3) / 4;

            int offset = 0;

            for (int blockY = 0;
                blockY < blocksY;
                blockY++)
            {
                for (int blockX = 0;
                    blockX < blocksX;
                    blockX++)
                {
                    ushort colour0 =
                        ReadUInt16(sourceData, offset);

                    ushort colour1 =
                        ReadUInt16(sourceData, offset + 2);

                    uint indices =
                        ReadUInt32(sourceData, offset + 4);

                    BuildColourTable(
                        colour0,
                        colour1,
                        colours,
                        false);

                    for (int y = 0; y < 4; y++)
                    {
                        for (int x = 0; x < 4; x++)
                        {
                            int pixelX = blockX * 4 + x;
                            int pixelY = blockY * 4 + y;

                            if (pixelX >= width ||
                                pixelY >= height)
                            {
                                continue;
                            }

                            int pixelIndex = y * 4 + x;

                            int colourIndex = (int)(
                                (indices >>
                                (pixelIndex * 2)) & 3U);

                            int colourOffset =
                                colourIndex * 4;

                            int outputOffset =
                                (pixelY * width + pixelX) * 4;

                            output[outputOffset] =
                                colours[colourOffset];

                            output[outputOffset + 1] =
                                colours[colourOffset + 1];

                            output[outputOffset + 2] =
                                colours[colourOffset + 2];

                            output[outputOffset + 3] =
                                colours[colourOffset + 3];
                        }
                    }

                    offset += 8;
                }
            }

            return output;
        }

        #endregion

        #region DXT5 Decoding

        /// <summary>Decodes dxt5.</summary>
        /// <param name="sourceData">The source data bytes.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <returns>The value of <c>output</c>.</returns>
        public static byte[] DecodeDXT5(
            byte[] sourceData,
            int width,
            int height)
        {
            ValidateSource(
                sourceData,
                width,
                height,
                16);

            byte[] output = new byte[
                checked(width * height * 4)];

            byte[] colours = new byte[16];

            byte[] alphaTable = new byte[8];

            int blocksX = (width + 3) / 4;
            int blocksY = (height + 3) / 4;

            int offset = 0;

            for (int blockY = 0;
                blockY < blocksY;
                blockY++)
            {
                for (int blockX = 0;
                    blockX < blocksX;
                    blockX++)
                {
                    byte alpha0 = sourceData[offset];

                    byte alpha1 = sourceData[offset + 1];

                    BuildAlphaTable(
                        alpha0,
                        alpha1,
                        alphaTable);

                    ulong alphaIndices = 0;

                    for (int i = 0; i < 6; i++)
                    {
                        alphaIndices |=
                            (ulong)sourceData[
                                offset + 2 + i]
                            << (i * 8);
                    }

                    ushort colour0 =
                        ReadUInt16(
                            sourceData,
                            offset + 8);

                    ushort colour1 =
                        ReadUInt16(
                            sourceData,
                            offset + 10);

                    uint colourIndices =
                        ReadUInt32(
                            sourceData,
                            offset + 12);

                    BuildColourTable(
                        colour0,
                        colour1,
                        colours,
                        true);

                    for (int y = 0; y < 4; y++)
                    {
                        for (int x = 0; x < 4; x++)
                        {
                            int pixelX = blockX * 4 + x;
                            int pixelY = blockY * 4 + y;

                            if (pixelX >= width ||
                                pixelY >= height)
                            {
                                continue;
                            }

                            int pixelIndex = y * 4 + x;

                            int colourIndex = (int)(
                                (colourIndices >>
                                (pixelIndex * 2)) & 3U);

                            int alphaIndex = (int)(
                                (alphaIndices >>
                                (pixelIndex * 3)) & 7UL);

                            int colourOffset =
                                colourIndex * 4;

                            int outputOffset =
                                (pixelY * width + pixelX) * 4;

                            output[outputOffset] =
                                colours[colourOffset];

                            output[outputOffset + 1] =
                                colours[colourOffset + 1];

                            output[outputOffset + 2] =
                                colours[colourOffset + 2];

                            output[outputOffset + 3] =
                                alphaTable[alphaIndex];
                        }
                    }

                    offset += 16;
                }
            }

            return output;
        }

        #endregion

        #region Colour Interpolation

        /// <summary>Builds colour table.</summary>
        /// <param name="colour0">The colour0 value.</param>
        /// <param name="colour1">The colour1 value.</param>
        /// <param name="table">The table bytes.</param>
        /// <param name="forceFourColours">The force four colours value.</param>
        private static void BuildColourTable(
            ushort colour0,
            ushort colour1,
            byte[] table,
            bool forceFourColours)
        {
            DecodeRGB565(
                colour0,
                table,
                0);

            DecodeRGB565(
                colour1,
                table,
                4);

            table[3] = 255;
            table[7] = 255;

            if (colour0 > colour1 ||
                forceFourColours)
            {
                for (int channel = 0;
                    channel < 3;
                    channel++)
                {
                    table[8 + channel] = (byte)(
                        (2 * table[channel] +
                        table[4 + channel]) / 3);

                    table[12 + channel] = (byte)(
                        (table[channel] +
                        2 * table[4 + channel]) / 3);
                }

                table[11] = 255;
                table[15] = 255;
            }
            else
            {
                for (int channel = 0;
                    channel < 3;
                    channel++)
                {
                    table[8 + channel] = (byte)(
                        (table[channel] +
                        table[4 + channel]) / 2);

                    table[12 + channel] = 0;
                }

                table[11] = 255;
                table[15] = 0;
            }
        }

        /// <summary>Decodes rgb565.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="output">The output bytes.</param>
        /// <param name="offset">The offset value.</param>
        private static void DecodeRGB565(
            ushort value,
            byte[] output,
            int offset)
        {
            int red = (value >> 11) & 31;

            int green = (value >> 5) & 63;

            int blue = value & 31;

            // Convert RGB565 to BGRA8888.

            output[offset] = (byte)(
                (blue << 3) | (blue >> 2));

            output[offset + 1] = (byte)(
                (green << 2) | (green >> 4));

            output[offset + 2] = (byte)(
                (red << 3) | (red >> 2));

            output[offset + 3] = 255;
        }

        #endregion

        #region Alpha Interpolation

        /// <summary>Builds alpha table.</summary>
        /// <param name="alpha0">The alpha0 value.</param>
        /// <param name="alpha1">The alpha1 value.</param>
        /// <param name="table">The table bytes.</param>
        private static void BuildAlphaTable(
            byte alpha0,
            byte alpha1,
            byte[] table)
        {
            table[0] = alpha0;
            table[1] = alpha1;

            if (alpha0 > alpha1)
            {
                for (int i = 1; i <= 6; i++)
                {
                    table[i + 1] = (byte)(
                        ((7 - i) * alpha0 +
                        i * alpha1) / 7);
                }
            }
            else
            {
                for (int i = 1; i <= 4; i++)
                {
                    table[i + 1] = (byte)(
                        ((5 - i) * alpha0 +
                        i * alpha1) / 5);
                }

                table[6] = 0;
                table[7] = 255;
            }
        }

        #endregion

        #region Binary Reading

        /// <summary>Reads u int16.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The value of <c>(ushort)( data[offset] | (data[offset + 1] &lt;&lt; 8))</c>.</returns>
        private static ushort ReadUInt16(
            byte[] data,
            int offset)
        {
            return (ushort)(
                data[offset] |
                (data[offset + 1] << 8));
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="offset">The offset value.</param>
        /// <returns>The resulting <c>uint</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static uint ReadUInt32(
            byte[] data,
            int offset)
        {
            return
                (uint)data[offset] |
                ((uint)data[offset + 1] << 8) |
                ((uint)data[offset + 2] << 16) |
                ((uint)data[offset + 3] << 24);
        }

        #endregion

        #region Validation

        /// <summary>Validates source.</summary>
        /// <param name="sourceData">The source data bytes.</param>
        /// <param name="width">The width value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="bytesPerBlock">The bytes per block value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: sourceData.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: width; height.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The compressed texture data is incomplete..</exception>
        private static void ValidateSource(
            byte[] sourceData,
            int width,
            int height,
            int bytesPerBlock)
        {
            if (sourceData == null)
            {
                throw new ArgumentNullException(
                    "sourceData");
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

            long blocksX = (width + 3L) / 4L;

            long blocksY = (height + 3L) / 4L;

            long requiredLength =
                blocksX * blocksY * bytesPerBlock;

            if (sourceData.Length < requiredLength)
            {
                throw new InvalidDataException(
                    "The compressed texture data is incomplete.");
            }
        }

        #endregion
    }
}
