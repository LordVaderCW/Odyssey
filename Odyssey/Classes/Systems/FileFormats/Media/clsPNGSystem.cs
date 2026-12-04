using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public class clsPNGSystem
    {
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
