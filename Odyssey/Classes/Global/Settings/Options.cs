using System;
using System.IO;

namespace Odyssey.Classes.Global.Settings
{
    [Serializable]
    public class Options
    {
        #region Resource Locations

        public string CurrentDataLocation;
        public string CurrentKotORLocation;
        public string CurrentModuleLocation;
        public string CurrentOverrideLocation;
        public string CurrentKeyFileLocation;
        public string CurrentRimsLocation;

        #endregion

        #region Constructors

        public Options()
        {
            this.ModuleExtractPath = string.Empty;
            this.bModelExtraction_EachModelInOwnDirectory = true;
        }

        #endregion

        #region Properties

        public bool bModelExtraction_ExtractAnimations { get; set; }

        public bool bModelExtraction_ConvertSkinToTrimesh { get; set; }

        public bool bModelExtraction_EachModelInOwnDirectory { get; set; }

        public string ModelExportLocation { get; set; }

        public string ModuleExtractPath { get; set; }

        public string defaultKotORLocation { get; set; }

        public string defaultKotORLocation2 { get; set; }

        public string defaultSaveLocation { get; set; }

        public string defaultImportLocation { get; set; }

        public bool bUseOverrideFiles { get; set; }

        public bool bAlwaysUnknownGFFasText { get; set; }

        public bool bAlwaysConvertTPC2TGA { get; set; }

        #endregion

        #region Game Paths

        public string KotorLocation(int index)
        {
            switch (index)
            {
                case 0:
                    return this.defaultKotORLocation;

                case 1:
                    return this.defaultKotORLocation2;

                default:
                    return null;
            }
        }

        public string KeyFileLocation(int index)
        {
            string location = this.KotorLocation(index);

            if (string.IsNullOrWhiteSpace(location))
            {
                return null;
            }

            return Path.Combine(location, "chitin.key");
        }

        #endregion
    }
}