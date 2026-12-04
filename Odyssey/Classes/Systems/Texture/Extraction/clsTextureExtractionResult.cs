using System;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public class TextureExtractionResult
    {
        public TextureResourceEntry Resource { get; set; }

        public string OutputPath { get; set; }

        public bool Success { get; set; }

        public Exception Error { get; set; }

        public string ErrorMessage
        {
            get
            {
                return this.Error == null
                    ? string.Empty
                    : this.Error.Message;
            }
        }

        public override string ToString()
        {
            if (this.Success)
            {
                return "Exported: " + this.OutputPath;
            }

            return "Failed: " + this.ErrorMessage;
        }
    }
}