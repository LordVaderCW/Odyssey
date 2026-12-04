using System;
using System.IO;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    public sealed class clsModuleEditorMissingItemSelector
    {
        #region Fields

        private string _projectPath;

        private ModuleItemSource _selectedSource;

        private bool _userPaletteAvailable;

        private bool _globalTemplatesAvailable;

        private bool _templatesBifAvailable;

        #endregion

        #region Constructors

        public clsModuleEditorMissingItemSelector()
        {
            Reset();
        }

        public clsModuleEditorMissingItemSelector(
            string projectPath)
            : this()
        {
            this.ProjectPath = projectPath;
        }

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

        public bool HasProjectPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ProjectPath);
            }
        }

        public bool ProjectDirectoryExists
        {
            get
            {
                return this.HasProjectPath &&
                    Directory.Exists(this.ProjectPath);
            }
        }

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

        public bool HasSelection
        {
            get
            {
                return this.SelectedSource !=
                    ModuleItemSource.None;
            }
        }

        public bool HasAvailableSources
        {
            get
            {
                return this.UserPaletteAvailable ||
                    this.GlobalTemplatesAvailable ||
                    this.TemplatesBifAvailable;
            }
        }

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

        public event EventHandler SelectionChanged;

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

        public void SelectUserPalette()
        {
            SelectSource(ModuleItemSource.UserPalette);
        }

        public void SelectGlobalTemplates()
        {
            SelectSource(
                ModuleItemSource.GlobalTemplates);
        }

        public void SelectTemplatesBif()
        {
            SelectSource(ModuleItemSource.TemplatesBif);
        }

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

        public bool SelectOnlyAvailableSource()
        {
            if (this.AvailableSourceCount != 1)
            {
                return false;
            }

            return SelectFirstAvailableSource();
        }

        public void ClearSelection()
        {
            SelectSource(ModuleItemSource.None);
        }

        private void ValidateCurrentSelection()
        {
            if (this.HasSelection &&
                !IsSourceAvailable(this.SelectedSource))
            {
                ClearSelection();
            }
        }

        public ModuleItemSource ConfirmSelection()
        {
            if (!this.CanConfirm)
            {
                throw new InvalidOperationException(
                    "No available resource source has been selected.");
            }

            return this.SelectedSource;
        }

        public void CancelSelection()
        {
            ClearSelection();
        }

        #endregion

        #region Source Information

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

        public string GetSelectedSourceName()
        {
            return GetSourceName(this.SelectedSource);
        }

        public override string ToString()
        {
            return GetSelectedSourceName();
        }

        #endregion

        #region Object Management

        public void Reset()
        {
            this._projectPath = String.Empty;

            this._userPaletteAvailable = false;

            this._globalTemplatesAvailable = false;

            this._templatesBifAvailable = false;

            ClearSelection();
        }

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