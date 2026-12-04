using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading and editing of UTW
    /// waypoint template resources.
    /// </summary>
    public class clsUTW : clsGFF
    {
        #region Constants

        public const int ResourceType = 2058;

        public const string ResourceExtension = "utw";
        public const string ResourceSignature = "UTW ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty waypoint resource.
        /// </summary>
        public clsUTW(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a waypoint resource from a file stream.
        /// </summary>
        public clsUTW(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a waypoint resource from binary data.
        /// </summary>
        public clsUTW(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a waypoint resource from a file.
        /// </summary>
        public clsUTW(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}