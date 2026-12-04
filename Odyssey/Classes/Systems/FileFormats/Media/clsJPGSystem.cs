// Odyssey SDK: clsJPGSystem.cs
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

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    /// <summary>Provides jpg system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public class clsJPGSystem
    {
        /// <summary>Loads image.</summary>
        /// <param name="imageData">The image data bytes.</param>
        /// <returns>The resulting <c>Image</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: imageData.</exception>
        public Image LoadImage(byte[] imageData)
        {
            if (imageData == null)
            {
                throw new ArgumentNullException(
                    "imageData");
            }

            using (MemoryStream stream =
                new MemoryStream(imageData, false))
            {
                using (Image image =
                    Image.FromStream(stream, true, true))
                {
                    return new Bitmap(image);
                }
            }
        }

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="image">The image value.</param>
        public void WriteFile(
            string outputPath,
            Image image)
        {
            this.WriteFile(
                outputPath,
                image,
                95L);
        }

        /// <summary>Writes file.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="image">The image value.</param>
        /// <param name="quality">The quality value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: image.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quality.</exception>
        /// <exception cref="NotSupportedException">An explicit check fails: The JPEG encoder is unavailable..</exception>
        public void WriteFile(
            string outputPath,
            Image image,
            long quality)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            if (quality < 0 || quality > 100)
            {
                throw new ArgumentOutOfRangeException(
                    "quality");
            }

            ImageCodecInfo codec = GetJPEGCodec();

            if (codec == null)
            {
                throw new NotSupportedException(
                    "The JPEG encoder is unavailable.");
            }

            using (EncoderParameters parameters =
                new EncoderParameters(1))
            {
                parameters.Param[0] =
                    new EncoderParameter(
                        System.Drawing.Imaging.Encoder.Quality,
                        quality);

                image.Save(
                    outputPath,
                    codec,
                    parameters);
            }
        }

        /// <summary>Gets jpeg codec.</summary>
        /// <returns>The resulting <c>ImageCodecInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static ImageCodecInfo GetJPEGCodec()
        {
            ImageCodecInfo[] codecs =
                ImageCodecInfo.GetImageEncoders();

            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID ==
                    ImageFormat.Jpeg.Guid)
                {
                    return codec;
                }
            }

            return null;
        }
    }
}
