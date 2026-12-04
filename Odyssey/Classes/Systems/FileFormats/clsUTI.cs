using System;
using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Represents an Odyssey Engine Universal Template
    /// Item (UTI) resource.
    ///
    /// UTI resources use the Generic File Format (GFF)
    /// to store item definitions, properties, descriptions,
    /// base item references and associated metadata.
    /// </summary>
    public class clsUTI : clsGFF
    {
        #region Constants

        public const int ResourceType = 2025;

        public const string ResourceExtension = "uti";

        public const string ResourceSignature = "UTI ";

        #endregion

        #region Constructors

        /// <summary>
        /// Initialises an empty UTI resource for the
        /// specified KOTOR game version.
        /// </summary>
        /// <param name="KotorVerIndex">
        /// Game version index.
        /// 0 = Knights of the Old Republic.
        /// 1 = Knights of the Old Republic II.
        /// </param>
        public clsUTI(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            this.KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Initialises a UTI resource from an existing
        /// file stream.
        /// </summary>
        public clsUTI(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Initialises a UTI resource from raw binary data.
        ///
        /// Suitable for resources extracted from BIFF,
        /// ERF, MOD and RIM archives.
        /// </summary>
        public clsUTI(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Initialises a UTI resource directly from
        /// a file on disk.
        /// </summary>
        public clsUTI(
            string filepath,
            int KotorVerIndex)
            : base(filepath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}