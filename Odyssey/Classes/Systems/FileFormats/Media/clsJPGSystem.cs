using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public class clsJPGSystem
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
            this.WriteFile(
                outputPath,
                image,
                95L);
        }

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
