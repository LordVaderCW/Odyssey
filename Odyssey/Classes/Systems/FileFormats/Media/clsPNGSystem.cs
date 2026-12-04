// Odyssey SDK: clsPNGSystem.cs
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
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    /// <summary>Provides png system functionality in the Odyssey.Classes.Systems.FileFormats.Media namespace.</summary>
    public class clsPNGSystem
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
        /// <exception cref="ArgumentNullException">An explicit check fails: image.</exception>
        public void WriteFile(
            string outputPath,
            Image image)
        {
            if (image == null)
            {
                throw new ArgumentNullException("image");
            }

            image.Save(
                outputPath,
                ImageFormat.Png);
        }
    }
}
