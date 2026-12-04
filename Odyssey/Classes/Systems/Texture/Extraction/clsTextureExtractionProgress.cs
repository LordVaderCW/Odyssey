namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public class TextureExtractionProgress
    {
        public int CurrentIndex { get; set; }

        public int TotalCount { get; set; }

        public int ExportedCount { get; set; }

        public int FailedCount { get; set; }

        public TextureResourceEntry Resource { get; set; }

        public TextureExtractionResult Result { get; set; }

        public int Percentage
        {
            get
            {
                if (this.TotalCount <= 0)
                {
                    return 0;
                }

                return (int)(
                    ((long)this.CurrentIndex * 100L) /
                    this.TotalCount);
            }
        }

        public string Status
        {
            get
            {
                string resourceName =
                    this.Resource == null
                    ? "Unknown resource"
                    : this.Resource.ResRef;

                string operation =
                    this.Result != null &&
                    this.Result.Success
                    ? "Exported"
                    : "Failed";

                return string.Format(
                    "{0} {1} ({2}/{3})",
                    operation,
                    resourceName,
                    this.CurrentIndex,
                    this.TotalCount);
            }
        }
    }
}