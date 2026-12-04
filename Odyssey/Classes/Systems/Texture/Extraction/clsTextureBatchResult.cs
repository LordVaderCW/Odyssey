using System.Collections.Generic;

namespace Odyssey.Classes.Systems.FileFormats.Media
{
    public class TextureBatchResult
    {
        public TextureBatchResult()
        {
            this.Entries =
                new List<TextureExtractionResult>();
        }

        public int RequestedCount { get; set; }

        public string ExportFormat { get; set; }

        public string OutputPath { get; set; }

        public List<TextureExtractionResult> Entries
        {
            get;
            private set;
        }

        public int ProcessedCount
        {
            get
            {
                return this.Entries.Count;
            }
        }

        public int ExportedCount
        {
            get
            {
                int count = 0;

                foreach (TextureExtractionResult entry
                    in this.Entries)
                {
                    if (entry.Success)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int FailedCount
        {
            get
            {
                return this.ProcessedCount -
                    this.ExportedCount;
            }
        }

        public bool Success
        {
            get
            {
                return this.ProcessedCount ==
                       this.RequestedCount &&
                       this.FailedCount == 0;
            }
        }

        public override string ToString()
        {
            return string.Format(
                "Batch export complete. " +
                "Exported {0} of {1} textures. " +
                "Failed: {2}.",
                this.ExportedCount,
                this.RequestedCount,
                this.FailedCount);
        }
    }
}