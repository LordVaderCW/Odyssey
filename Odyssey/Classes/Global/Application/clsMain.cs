using System;
using System.IO;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Global.Application
{
    public sealed class clsMain : IDisposable
    {
        #region Fields

        private bool disposed;

        #endregion

        #region Application Properties

        public OdysseyContext Context
        {
            get;
            private set;
        }

        public clsResourceManager Resources
        {
            get;
            private set;
        }

        public clsResourceExtractor Extractor
        {
            get;
            private set;
        }

        public bool IsInitialized
        {
            get
            {
                return !disposed && Context != null;
            }
        }

        public Options CurrentSettings
        {
            get
            {
                EnsureInitialized();

                return Context.Settings;
            }
        }

        #endregion

        #region Application Initialization

        public OdysseyInitializationResult Initialize()
        {
            return Initialize(
                UserSettings.GetSettings());
        }

        public OdysseyInitializationResult Initialize(
            Options settings)
        {
            if (disposed)
            {
                throw new ObjectDisposedException("clsMain");
            }

            OdysseyContext context =
                new OdysseyContext(settings);

            clsResourceManager resources =
                new clsResourceManager(context);

            Context = context;

            Resources = resources;

            Extractor = new clsResourceExtractor(
                resources);

            return new OdysseyInitializationResult(
                context);
        }

        private void EnsureInitialized()
        {
            if (disposed)
            {
                throw new ObjectDisposedException("clsMain");
            }

            if (!IsInitialized)
            {
                throw new InvalidOperationException(
                    "Initialize Odyssey first.");
            }
        }

        #endregion

        #region Game Installation Management

        public OdysseyGameContext GetGame(int version)
        {
            EnsureInitialized();

            return Context.GetGame(version);
        }

        public bool hasKotor1()
        {
            return GetGame(0).IsAvailable;
        }

        public bool hasKotor2()
        {
            return GetGame(1).IsAvailable;
        }

        public bool IsOnly1KotORInstalled()
        {
            return hasKotor1() ^ hasKotor2();
        }

        public int GetUniqueKotorInstalledVersion()
        {
            if (!IsOnly1KotORInstalled())
            {
                return -1;
            }

            return hasKotor1() ? 0 : 1;
        }

        #endregion

        #region Application Settings

        public void SaveSettings()
        {
            UserSettings.SaveSettings(
                CurrentSettings);
        }

        #endregion

        #region Game Resource Retrieval

        public byte[] GetGameResource(
            int version,
            string resRef,
            string type)
        {
            EnsureInitialized();

            return Resources.GetGameResource(
                version,
                resRef,
                type);
        }

        public byte[] GetBIFFResourceData(
            int version,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetBIFFResourceData(
                version,
                resRef,
                type);
        }

        public byte[] GetTemplateBifResourceData(
            int version,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetTemplateBifResourceData(
                version,
                resRef,
                type);
        }

        #endregion

        #region BIF Resource Management

        public static byte[] GetBIFFResource(
            string path,
            int id)
        {
            return clsResourceManager.GetBIFFResource(
                path,
                id);
        }

        public static void ExportBiffResource(
            string path,
            string output,
            int id)
        {
            byte[] data = GetBIFFResource(
                path,
                id);

            WriteByteArray(
                output,
                data);
        }

        public void ExportBiffResource(
            int version,
            string resRef,
            int type,
            string output)
        {
            byte[] data = GetBIFFResourceData(
                version,
                resRef,
                type);

            if (data == null)
            {
                throw new FileNotFoundException(
                    "Resource not found: " + resRef);
            }

            WriteByteArray(
                output,
                data);
        }

        #endregion

        #region RIM Resource Management

        public byte[] GetRIMResource(
            string path,
            int index)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                index);
        }

        #endregion

        #region ERF Resource Management

        public byte[] GetERFResource(
            string path,
            int index)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                index);
        }

        public byte[] GetERFResource(
            string path,
            string resRef,
            int type)
        {
            EnsureInitialized();

            return Resources.GetArchiveResource(
                path,
                resRef,
                type);
        }

        #endregion

        #region Resource Type Identification

        public static short GetIDForRsrcType(
            string type)
        {
            return clsResourceTypeRegistry.GetIDForRsrcType(
                type);
        }

        public static string GetRsrcTypeForID(
            int id)
        {
            return clsResourceTypeRegistry.GetRsrcTypeForID(
                id);
        }

        #endregion

        #region File Operations

        public static byte[] ReadByteArray(
            string path)
        {
            return File.ReadAllBytes(path);
        }

        public static void WriteByteArray(
            string path,
            byte[] data)
        {
            clsResourceExtractor.WriteByteArray(
                path,
                data,
                true);
        }

        #endregion

        #region String Utilities

        public static string TrimAfterDash(
            string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            int index = value.IndexOf('-');

            if (index < 0)
            {
                return value;
            }

            return value.Substring(
                0,
                index).TrimEnd();
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            disposed = true;

            Context = null;
            Resources = null;
            Extractor = null;
        }

        #endregion
    }
}