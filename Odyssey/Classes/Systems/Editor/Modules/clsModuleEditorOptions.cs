using System;
using System.IO;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    public sealed class clsModuleEditorOptions
    {
        #region Constants

        public const decimal MinimumIndicatorSize = 1M;

        public const decimal MaximumIndicatorSize = 4M;

        public const decimal DefaultIndicatorSize = 2M;

        public const string ModuleFileExtension = ".mod";

        #endregion

        #region Fields

        private decimal _moduleElementIndicatorSize;

        private string _moduleExportPath;

        #endregion

        #region Constructors

        public clsModuleEditorOptions()
        {
            Reset();
        }

        public clsModuleEditorOptions(
            decimal indicatorSize,
            bool confirmDeletes,
            bool showLocatorRay,
            string moduleExportPath)
        {
            Configure(
                indicatorSize,
                confirmDeletes,
                showLocatorRay,
                moduleExportPath);
        }

        #endregion

        #region Properties

        public decimal ModuleElementIndicatorSize
        {
            get
            {
                return this._moduleElementIndicatorSize;
            }
            set
            {
                this._moduleElementIndicatorSize =
                    Math.Max(
                        MinimumIndicatorSize,
                        Math.Min(
                            MaximumIndicatorSize,
                            value));
            }
        }

        public bool ConfirmDeletes { get; set; }

        public bool ShowLocatorRay { get; set; }

        public string ModuleExportPath
        {
            get
            {
                return this._moduleExportPath;
            }
            set
            {
                this._moduleExportPath =
                    value == null
                    ? String.Empty
                    : value.Trim();
            }
        }

        public bool HasModuleExportPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ModuleExportPath);
            }
        }

        public string ModuleExportDirectory
        {
            get
            {
                if (!this.HasModuleExportPath)
                {
                    return String.Empty;
                }

                return Path.GetDirectoryName(
                    Path.GetFullPath(this.ModuleExportPath));
            }
        }

        public string ModuleExportFileName
        {
            get
            {
                if (!this.HasModuleExportPath)
                {
                    return String.Empty;
                }

                return Path.GetFileName(
                    this.ModuleExportPath);
            }
        }

        public string ModuleExportName
        {
            get
            {
                if (!this.HasModuleExportPath)
                {
                    return String.Empty;
                }

                return Path.GetFileNameWithoutExtension(
                    this.ModuleExportPath);
            }
        }

        public bool ExportDirectoryExists
        {
            get
            {
                return this.HasModuleExportPath &&
                    Directory.Exists(
                        this.ModuleExportDirectory);
            }
        }

        public bool ExportFileExists
        {
            get
            {
                return this.HasModuleExportPath &&
                    File.Exists(this.ModuleExportPath);
            }
        }

        public bool CanExport
        {
            get
            {
                string error;

                return TryValidateExportPath(
                    this.ModuleExportPath,
                    true,
                    out error);
            }
        }

        #endregion

        #region Configuration

        public void Configure(
            decimal indicatorSize,
            bool confirmDeletes,
            bool showLocatorRay,
            string moduleExportPath)
        {
            this.ModuleElementIndicatorSize = indicatorSize;

            this.ConfirmDeletes = confirmDeletes;

            this.ShowLocatorRay = showLocatorRay;

            this.ModuleExportPath = moduleExportPath;
        }

        public void Reset()
        {
            this.ModuleElementIndicatorSize =
                DefaultIndicatorSize;

            this.ConfirmDeletes = true;

            this.ShowLocatorRay = false;

            this.ModuleExportPath = String.Empty;
        }

        public void ClearModuleExportPath()
        {
            this.ModuleExportPath = String.Empty;
        }

        public void SetModuleExportPath(string filePath)
        {
            this.ModuleExportPath =
                NormaliseModuleExportPath(filePath);
        }

        public void SetModuleExportPath(
            string directory,
            string moduleName)
        {
            if (String.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "An export directory is required.",
                    "directory");
            }

            if (String.IsNullOrWhiteSpace(moduleName))
            {
                throw new ArgumentException(
                    "A module name is required.",
                    "moduleName");
            }

            moduleName = moduleName.Trim();

            if (moduleName.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0 ||
                moduleName == "." ||
                moduleName == "..")
            {
                throw new ArgumentException(
                    "The module name is invalid.",
                    "moduleName");
            }

            SetModuleExportPath(
                Path.Combine(directory, moduleName));
        }

        #endregion

        #region Path Management

        public static string NormaliseModuleExportPath(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A module export path is required.",
                    "filePath");
            }

            filePath = Environment.ExpandEnvironmentVariables(
                filePath.Trim().Trim('"'));

            string fileName = Path.GetFileName(filePath);

            if (String.IsNullOrWhiteSpace(fileName) ||
                fileName == "." ||
                fileName == ".." ||
                fileName.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "The module filename is invalid.",
                    "filePath");
            }

            string extension = Path.GetExtension(filePath);

            if (String.IsNullOrEmpty(extension))
            {
                filePath += ModuleFileExtension;
            }
            else if (!String.Equals(
                extension,
                ModuleFileExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The module export file must use the .mod extension.",
                    "filePath");
            }

            return Path.GetFullPath(filePath);
        }

        public void EnsureExportDirectory()
        {
            if (!this.HasModuleExportPath)
            {
                throw new InvalidOperationException(
                    "No module export path has been configured.");
            }

            string path = NormaliseModuleExportPath(
                this.ModuleExportPath);

            string directory = Path.GetDirectoryName(path);

            Directory.CreateDirectory(directory);

            this.ModuleExportPath = path;
        }

        #endregion

        #region Validation

        public static bool TryValidateExportPath(
            string filePath,
            bool requireExistingDirectory,
            out string error)
        {
            error = String.Empty;

            try
            {
                string normalisedPath =
                    NormaliseModuleExportPath(filePath);

                string directory =
                    Path.GetDirectoryName(normalisedPath);

                if (Directory.Exists(normalisedPath))
                {
                    error =
                        "The export path refers to a directory.";

                    return false;
                }

                if (requireExistingDirectory &&
                    !Directory.Exists(directory))
                {
                    error =
                        "The module export directory does not exist.";

                    return false;
                }

                return true;
            }
            catch (ArgumentException ex)
            {
                error = ex.Message;
            }
            catch (NotSupportedException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
            {
                error = ex.Message;
            }
            catch (System.Security.SecurityException ex)
            {
                error = ex.Message;
            }

            return false;
        }

        public void ValidateExportPath()
        {
            string error;

            if (!TryValidateExportPath(
                this.ModuleExportPath,
                true,
                out error))
            {
                throw new InvalidOperationException(error);
            }
        }

        public string GetValidatedExportPath(
            bool overwriteExisting)
        {
            ValidateExportPath();

            string path = NormaliseModuleExportPath(
                this.ModuleExportPath);

            if (!overwriteExisting && File.Exists(path))
            {
                throw new IOException(
                    "The module export file already exists.");
            }

            return path;
        }

        #endregion

        #region Object Management

        public clsModuleEditorOptions Clone()
        {
            return new clsModuleEditorOptions(
                this.ModuleElementIndicatorSize,
                this.ConfirmDeletes,
                this.ShowLocatorRay,
                this.ModuleExportPath);
        }

        public void CopyFrom(clsModuleEditorOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException("options");
            }

            Configure(
                options.ModuleElementIndicatorSize,
                options.ConfirmDeletes,
                options.ShowLocatorRay,
                options.ModuleExportPath);
        }

        #endregion
    }
}