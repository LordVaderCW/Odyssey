using System.IO;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Global.Shared
{
    public class clsGlobalVars : clsGFF
    {
        #region Constructors

        public clsGlobalVars(int KotorVerIndex)
            : base(KotorVerIndex)
        {
        }

        public clsGlobalVars(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        public clsGlobalVars(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        public clsGlobalVars(
            string filepath,
            int KotorVerIndex)
            : base(filepath, KotorVerIndex, true)
        {
        }

        #endregion
    }
}