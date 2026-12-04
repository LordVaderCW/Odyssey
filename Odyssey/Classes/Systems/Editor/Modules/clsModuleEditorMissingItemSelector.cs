// Odyssey SDK: clsModuleEditorMissingItemSelector.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Provides module editor missing item selector functionality in the Odyssey.Classes.Systems.Editor.Modules namespace.</summary>
    public sealed class clsModuleEditorMissingItemSelector
    {
        #region Fields

        /// <summary>Stores the project path.</summary>
        private string _projectPath;

        /// <summary>Stores the selected source.</summary>
        private ModuleItemSource _selectedSource;

        /// <summary>Stores the user palette available.</summary>
        private bool _userPaletteAvailable;

        /// <summary>Stores the global templates available.</summary>
        private bool _globalTemplatesAvailable;

        /// <summary>Stores the templates bif available.</summary>
        private bool _templatesBifAvailable;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsModuleEditorMissingItemSelector</c>.</summary>
        public clsModuleEditorMissingItemSelector()
        {
            Reset();
        }

        /// <summary>Initializes a new instance of <c>clsModuleEditorMissingItemSelector</c>.</summary>
        /// <param name="projectPath">The project path value.</param>
        public clsModuleEditorMissingItemSelector(
            string projectPath)
            : this()
        {
            this.ProjectPath = projectPath;
        }

        /// <summary>Initializes a new instance of <c>clsModuleEditorMissingItemSelector</c>.</summary>
        /// <param name="projectPath">The project path value.</param>
        /// <param name="userPaletteAvailable">The user palette available value.</param>
        /// <param name="globalTemplatesAvailable">The global templates available value.</param>
        /// <param name="templatesBifAvailable">The templates bif available value.</param>
        public clsModuleEditorMissingItemSelector(
            string projectPath,
            bool userPaletteAvailable,
            bool globalTemplatesAvailable,
            bool templatesBifAvailable)
            : this(projectPath)
        {
            ConfigureAvailability(
                userPaletteAvailable,
                globalTemplatesAvailable,
                templatesBifAvailable);
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the project path.</summary>
        public string ProjectPath
        {
            get
            {
                return this._projectPath;
            }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    this._projectPath = String.Empty;
                    return;
                }

                string path = Path.GetFullPath(
                    value.Trim());

                if (!path.EndsWith(
                    Path.DirectorySeparatorChar.ToString()))
                {
                    path += Path.DirectorySeparatorChar;
                }

                this._projectPath = path;
            }
        }

        /// <summary>Gets whether this object has project path.</summary>
        public bool HasProjectPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ProjectPath);
            }
        }

        /// <summary>Gets the project directory exists.</summary>
        public bool ProjectDirectoryExists
        {
            get
            {
                return this.HasProjectPath &&
                    Directory.Exists(this.ProjectPath);
            }
        }

        /// <summary>Gets or sets the selected source.</summary>
        public ModuleItemSource SelectedSource
        {
            get
            {
                return this._selectedSource;
            }
            set
            {
                SelectSource(value);
            }
        }

        /// <summary>Gets or sets the user palette checked.</summary>
        public bool UserPaletteChecked
        {
            get
            {
                return this.SelectedSource ==
                    ModuleItemSource.UserPalette;
            }
            set
            {
                SetSourceChecked(
                    ModuleItemSource.UserPalette,
                    value);
            }
        }

        /// <summary>Gets or sets the global templates checked.</summary>
        public bool GlobalTemplatesChecked
        {
            get
            {
                return this.SelectedSource ==
                    ModuleItemSource.GlobalTemplates;
            }
            set
            {
                SetSourceChecked(
                    ModuleItemSource.GlobalTemplates,
                    value);
            }
        }

        /// <summary>Gets or sets the templates bif checked.</summary>
        public bool TemplatesBifChecked
        {
            get
            {
                return this.SelectedSource ==
                    ModuleItemSource.TemplatesBif;
            }
            set
            {
                SetSourceChecked(
                    ModuleItemSource.TemplatesBif,
                    value);
            }
        }

        /// <summary>Gets or sets the user palette available.</summary>
        public bool UserPaletteAvailable
        {
            get
            {
                return this._userPaletteAvailable;
            }
            set
            {
                this._userPaletteAvailable = value;

                ValidateCurrentSelection();
            }
        }

        /// <summary>Gets or sets the global templates available.</summary>
        public bool GlobalTemplatesAvailable
        {
            get
            {
                return this._globalTemplatesAvailable;
            }
            set
            {
                this._globalTemplatesAvailable = value;

                ValidateCurrentSelection();
            }
        }

        /// <summary>Gets or sets the templates bif available.</summary>
        public bool TemplatesBifAvailable
        {
            get
            {
                return this._templatesBifAvailable;
            }
            set
            {
                this._templatesBifAvailable = value;

                ValidateCurrentSelection();
            }
        }

        /// <summary>Gets whether this object has selection.</summary>
        public bool HasSelection
        {
            get
            {
                return this.SelectedSource !=
                    ModuleItemSource.None;
            }
        }

        /// <summary>Gets whether this object has available sources.</summary>
        public bool HasAvailableSources
        {
            get
            {
                return this.UserPaletteAvailable ||
                    this.GlobalTemplatesAvailable ||
                    this.TemplatesBifAvailable;
            }
        }

        /// <summary>Gets the available source count.</summary>
        public int AvailableSourceCount
        {
            get
            {
                int count = 0;

                if (this.UserPaletteAvailable)
                {
                    count++;
                }

                if (this.GlobalTemplatesAvailable)
                {
                    count++;
                }

                if (this.TemplatesBifAvailable)
                {
                    count++;
                }

                return count;
            }
        }

        /// <summary>Gets the can confirm.</summary>
        public bool CanConfirm
        {
            get
            {
                return this.HasSelection &&
                    IsSourceAvailable(this.SelectedSource);
            }
        }

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the selection changed.</summary>
        public event EventHandler SelectionChanged;

        /// <summary>Performs the on selection changed operation.</summary>
        private void OnSelectionChanged()
        {
            EventHandler handler = this.SelectionChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Availability

        /// <summary>Configures availability.</summary>
        /// <param name="userPaletteAvailable">The user palette available value.</param>
        /// <param name="globalTemplatesAvailable">The global templates available value.</param>
        /// <param name="templatesBifAvailable">The templates bif available value.</param>
        public void ConfigureAvailability(
            bool userPaletteAvailable,
            bool globalTemplatesAvailable,
            bool templatesBifAvailable)
        {
            this._userPaletteAvailable =
                userPaletteAvailable;

            this._globalTemplatesAvailable =
                globalTemplatesAvailable;

            this._templatesBifAvailable =
                templatesBifAvailable;

            ValidateCurrentSelection();
        }

        /// <summary>Evaluates the IsSourceAvailable predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsSourceAvailable(
            ModuleItemSource source)
        {
            switch (source)
            {
                case ModuleItemSource.UserPalette:
                    return this.UserPaletteAvailable;

                case ModuleItemSource.GlobalTemplates:
                    return this.GlobalTemplatesAvailable;

                case ModuleItemSource.TemplatesBif:
                    return this.TemplatesBifAvailable;

                default:
                    return false;
            }
        }

        /// <summary>Gets available sources.</summary>
        /// <returns>The value of <c>sources.ToArray()</c>.</returns>
        public ModuleItemSource[] GetAvailableSources()
        {
            List<ModuleItemSource> sources =
                new List<ModuleItemSource>();

            if (this.UserPaletteAvailable)
            {
                sources.Add(ModuleItemSource.UserPalette);
            }

            if (this.GlobalTemplatesAvailable)
            {
                sources.Add(
                    ModuleItemSource.GlobalTemplates);
            }

            if (this.TemplatesBifAvailable)
            {
                sources.Add(ModuleItemSource.TemplatesBif);
            }

            return sources.ToArray();
        }

        #endregion

        #region Selection

        /// <summary>Selects source.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: source.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The requested resource source is unavailable..</exception>
        public void SelectSource(ModuleItemSource source)
        {
            if (!Enum.IsDefined(
                typeof(ModuleItemSource),
                source))
            {
                throw new ArgumentOutOfRangeException(
                    "source");
            }

            if (source != ModuleItemSource.None &&
                !IsSourceAvailable(source))
            {
                throw new InvalidOperationException(
                    "The requested resource source is unavailable.");
            }

            if (this._selectedSource == source)
            {
                return;
            }

            this._selectedSource = source;

            OnSelectionChanged();
        }

        /// <summary>Attempts to select source.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySelectSource(
            ModuleItemSource source)
        {
            if (!Enum.IsDefined(
                typeof(ModuleItemSource),
                source))
            {
                return false;
            }

            if (source != ModuleItemSource.None &&
                !IsSourceAvailable(source))
            {
                return false;
            }

            SelectSource(source);

            return true;
        }

        /// <summary>Sets source checked.</summary>
        /// <param name="source">The source value.</param>
        /// <param name="isChecked">The is checked value.</param>
        private void SetSourceChecked(
            ModuleItemSource source,
            bool isChecked)
        {
            if (isChecked)
            {
                SelectSource(source);
            }
            else if (this.SelectedSource == source)
            {
                ClearSelection();
            }
        }

        /// <summary>Selects user palette.</summary>
        public void SelectUserPalette()
        {
            SelectSource(ModuleItemSource.UserPalette);
        }

        /// <summary>Selects global templates.</summary>
        public void SelectGlobalTemplates()
        {
            SelectSource(
                ModuleItemSource.GlobalTemplates);
        }

        /// <summary>Selects templates bif.</summary>
        public void SelectTemplatesBif()
        {
            SelectSource(ModuleItemSource.TemplatesBif);
        }

        /// <summary>Selects first available source.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool SelectFirstAvailableSource()
        {
            ModuleItemSource[] sources =
                GetAvailableSources();

            if (sources.Length == 0)
            {
                ClearSelection();
                return false;
            }

            SelectSource(sources[0]);

            return true;
        }

        /// <summary>Selects only available source.</summary>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool SelectOnlyAvailableSource()
        {
            if (this.AvailableSourceCount != 1)
            {
                return false;
            }

            return SelectFirstAvailableSource();
        }

        /// <summary>Clears selection.</summary>
        public void ClearSelection()
        {
            SelectSource(ModuleItemSource.None);
        }

        /// <summary>Validates current selection.</summary>
        private void ValidateCurrentSelection()
        {
            if (this.HasSelection &&
                !IsSourceAvailable(this.SelectedSource))
            {
                ClearSelection();
            }
        }

        /// <summary>Performs the confirm selection operation.</summary>
        /// <returns>The value of <c>this.SelectedSource</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No available resource source has been selected..</exception>
        public ModuleItemSource ConfirmSelection()
        {
            if (!this.CanConfirm)
            {
                throw new InvalidOperationException(
                    "No available resource source has been selected.");
            }

            return this.SelectedSource;
        }

        /// <summary>Cancels selection.</summary>
        public void CancelSelection()
        {
            ClearSelection();
        }

        #endregion

        #region Source Information

        /// <summary>Gets source name.</summary>
        /// <param name="source">The source value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: source.</exception>
        public static string GetSourceName(
            ModuleItemSource source)
        {
            switch (source)
            {
                case ModuleItemSource.UserPalette:
                    return "User Palette";

                case ModuleItemSource.GlobalTemplates:
                    return "Global Templates";

                case ModuleItemSource.TemplatesBif:
                    return "Templates BIF";

                case ModuleItemSource.None:
                    return "None";

                default:
                    throw new ArgumentOutOfRangeException(
                        "source");
            }
        }

        /// <summary>Gets selected source name.</summary>
        /// <returns>The value of <c>GetSourceName(this.SelectedSource)</c>.</returns>
        public string GetSelectedSourceName()
        {
            return GetSourceName(this.SelectedSource);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetSelectedSourceName()</c>.</returns>
        public override string ToString()
        {
            return GetSelectedSourceName();
        }

        #endregion

        #region Object Management

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            this._projectPath = String.Empty;

            this._userPaletteAvailable = false;

            this._globalTemplatesAvailable = false;

            this._templatesBifAvailable = false;

            ClearSelection();
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>selector</c>.</returns>
        public clsModuleEditorMissingItemSelector Clone()
        {
            clsModuleEditorMissingItemSelector selector =
                new clsModuleEditorMissingItemSelector(
                    this.ProjectPath,
                    this.UserPaletteAvailable,
                    this.GlobalTemplatesAvailable,
                    this.TemplatesBifAvailable);

            selector.SelectedSource = this.SelectedSource;

            return selector;
        }

        #endregion
    }
}