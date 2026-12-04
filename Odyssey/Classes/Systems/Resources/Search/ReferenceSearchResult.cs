using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.Resources.Search
{
    public sealed class ReferenceSearchResult
    {
        public ReferenceSearchResult()
        {
            KotorVersionIndex = -1;
            ResourceName = String.Empty;
            ResourceType = String.Empty;
            ArchivePath = String.Empty;
            ResourcePath = String.Empty;
            FieldPath = String.Empty;
            MatchedValue = String.Empty;
            ResourceID = -1;
            LineNumber = -1;
            ByteOffset = -1;
            Scope = ReferenceSearchScope.None;
        }

        public int KotorVersionIndex { get; set; }

        public string ResourceName { get; set; }

        public string ResourceType { get; set; }

        public string ArchivePath { get; set; }

        public string ResourcePath { get; set; }

        public string FieldPath { get; set; }

        public string MatchedValue { get; set; }

        public int ResourceID { get; set; }

        public int LineNumber { get; set; }

        public long ByteOffset { get; set; }

        public ReferenceSearchScope Scope { get; set; }

        public string FileName
        {
            get
            {
                if (String.IsNullOrEmpty(ResourceType))
                {
                    return ResourceName ?? String.Empty;
                }

                return (ResourceName ?? String.Empty) +
                       "." +
                       ResourceType.TrimStart('.');
            }
        }

        public bool IsArchivedResource
        {
            get
            {
                return !String.IsNullOrEmpty(ArchivePath);
            }
        }

        public ReferenceSearchResult Clone()
        {
            return (ReferenceSearchResult)MemberwiseClone();
        }

        public override string ToString()
        {
            string result = FileName;

            if (!String.IsNullOrEmpty(FieldPath))
            {
                result += " : " + FieldPath;
            }

            if (LineNumber > 0)
            {
                result += " (Line " +
                    LineNumber.ToString(
                        CultureInfo.InvariantCulture) +
                    ")";
            }

            return result;
        }
    }
}