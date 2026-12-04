// Odyssey SDK: clsModuleEditorOptions.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Provides module editor options functionality in the Odyssey.Classes.Systems.Editor.Modules namespace.</summary>
    public sealed class clsModuleEditorOptions
    {
        #region Constants

        /// <summary>Stores the minimum indicator size.</summary>
        public const decimal MinimumIndicatorSize = 1M;

        /// <summary>Stores the maximum indicator size.</summary>
        public const decimal MaximumIndicatorSize = 4M;

        /// <summary>Stores the default indicator size.</summary>
        public const decimal DefaultIndicatorSize = 2M;

        /// <summary>Stores the module file extension.</summary>
        public const string ModuleFileExtension = ".mod";

        #endregion

        #region Fields

        /// <summary>Stores the module element indicator size.</summary>
        private decimal _moduleElementIndicatorSize;

        /// <summary>Stores the module export path.</summary>
        private string _moduleExportPath;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsModuleEditorOptions</c>.</summary>
        public clsModuleEditorOptions()
        {
            Reset();
        }

        /// <summary>Initializes a new instance of <c>clsModuleEditorOptions</c>.</summary>
        /// <param name="indicatorSize">The indicator size value.</param>
        /// <param name="confirmDeletes">The confirm deletes value.</param>
        /// <param name="showLocatorRay">The show locator ray value.</param>
        /// <param name="moduleExportPath">The module export path value.</param>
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

        /// <summary>Gets or sets the module element indicator size.</summary>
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

        /// <summary>Gets or sets the confirm deletes.</summary>
        public bool ConfirmDeletes { get; set; }

        /// <summary>Gets or sets the show locator ray.</summary>
        public bool ShowLocatorRay { get; set; }

        /// <summary>Gets or sets the module export path.</summary>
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

        /// <summary>Gets whether this object has module export path.</summary>
        public bool HasModuleExportPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ModuleExportPath);
            }
        }

        /// <summary>Gets the module export directory.</summary>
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

        /// <summary>Gets the module export file name.</summary>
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

        /// <summary>Gets the module export name.</summary>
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

        /// <summary>Gets the export directory exists.</summary>
        public bool ExportDirectoryExists
        {
            get
            {
                return this.HasModuleExportPath &&
                    Directory.Exists(
                        this.ModuleExportDirectory);
            }
        }

        /// <summary>Gets the export file exists.</summary>
        public bool ExportFileExists
        {
            get
            {
                return this.HasModuleExportPath &&
                    File.Exists(this.ModuleExportPath);
            }
        }

        /// <summary>Gets the can export.</summary>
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

        /// <summary>Configures the current object.</summary>
        /// <param name="indicatorSize">The indicator size value.</param>
        /// <param name="confirmDeletes">The confirm deletes value.</param>
        /// <param name="showLocatorRay">The show locator ray value.</param>
        /// <param name="moduleExportPath">The module export path value.</param>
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

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            this.ModuleElementIndicatorSize =
                DefaultIndicatorSize;

            this.ConfirmDeletes = true;

            this.ShowLocatorRay = false;

            this.ModuleExportPath = String.Empty;
        }

        /// <summary>Clears module export path.</summary>
        public void ClearModuleExportPath()
        {
            this.ModuleExportPath = String.Empty;
        }

        /// <summary>Sets module export path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetModuleExportPath(string filePath)
        {
            this.ModuleExportPath =
                NormaliseModuleExportPath(filePath);
        }

        /// <summary>Sets module export path.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="moduleName">The module name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An export directory is required.; A module name is required.; The module name is invalid..</exception>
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

        /// <summary>Performs the normalise module export path operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Path.GetFullPath(filePath)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A module export path is required.; The module filename is invalid.; The module export file must use the .mod extension..</exception>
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

        /// <summary>Checks export directory.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No module export path has been configured..</exception>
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

        /// <summary>Attempts to validate export path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="requireExistingDirectory">The require existing directory value.</param>
        /// <param name="error">Receives error when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Validates export path.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validated export path.</summary>
        /// <param name="overwriteExisting">The overwrite existing value.</param>
        /// <returns>The value of <c>path</c>.</returns>
        /// <exception cref="IOException">An explicit check fails: The module export file already exists..</exception>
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

        /// <summary>Clones the current object.</summary>
        /// <returns>The resulting <c>clsModuleEditorOptions</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsModuleEditorOptions Clone()
        {
            return new clsModuleEditorOptions(
                this.ModuleElementIndicatorSize,
                this.ConfirmDeletes,
                this.ShowLocatorRay,
                this.ModuleExportPath);
        }

        /// <summary>Copies from.</summary>
        /// <param name="options">The options value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: options.</exception>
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