using System;
using System.IO;

namespace Odyssey.Classes.Global.Application
{
    public sealed class OdysseyGameContext
    {
        public OdysseyGameContext(
            int version,
            string directory)
        {
            if (version != 0 && version != 1)
            {
                throw new ArgumentOutOfRangeException("version");
            }

            Version = version;

            DirectoryPath = String.IsNullOrWhiteSpace(directory)
                ? String.Empty
                : Path.GetFullPath(directory);
        }

        public int Version
        {
            get;
            private set;
        }

        public string DirectoryPath
        {
            get;
            private set;
        }

        public string GameName
        {
            get
            {
                return Version == 0
                    ? "KotOR I"
                    : "KotOR II: TSL";
            }
        }

        public string KeyPath
        {
            get
            {
                return Combine("chitin.key");
            }
        }

        public string DialogTlkPath
        {
            get
            {
                return Combine("dialog.tlk");
            }
        }

        public string OverridePath
        {
            get
            {
                return Combine("override");
            }
        }

        public string ModulesPath
        {
            get
            {
                return Combine("modules");
            }
        }

        public bool IsAvailable
        {
            get
            {
                return DirectoryPath.Length != 0 &&
                       File.Exists(KeyPath);
            }
        }

        private string Combine(string name)
        {
            return DirectoryPath.Length == 0
                ? String.Empty
                : Path.Combine(DirectoryPath, name);
        }

        public void EnsureAvailable()
        {
            if (!IsAvailable)
            {
                throw new DirectoryNotFoundException(
                    "Game installation unavailable: " + GameName);
            }
        }
    }
}