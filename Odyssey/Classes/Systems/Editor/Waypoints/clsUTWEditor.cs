using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Waypoints
{
    public sealed class clsUTWEditor
    {
        #region Constants

        public const string ResourceExtension = ".utw";
        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;

        #endregion

        #region Backing Fields

        private readonly clsUTW _utw;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private string _editingFilePath;
        private bool _isDirectEdit;

        private int _nameLang;

        private string _templateResRef;
        private string _localizedName;
        private string _tag;
        private string _linkedTo;
        private string _description;
        private string _mapNote;
        private string _comment;

        private bool _hasMapNote;
        private bool _mapNoteEnabled;

        private string _originalTemplateResRef;
        private string _originalLocalizedName;
        private string _originalTag;
        private string _originalLinkedTo;
        private string _originalDescription;
        private string _originalMapNote;
        private string _originalComment;

        private bool _originalHasMapNote;
        private bool _originalMapNoteEnabled;

        private bool _nameModified;
        private bool _descriptionModified;
        private bool _mapNoteModified;

        #endregion

        #region Events

        public event EventHandler WaypointChanged;

        public event EventHandler WaypointLoaded;

        public event EventHandler WaypointSaved;

        public event EventHandler ChangesApplied;

        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        public clsUTWEditor(
            int kotorVersionIndex)
            : this(
                new clsUTW(kotorVersionIndex),
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        public clsUTWEditor(
            clsUTW waypoint,
            int kotorVersionIndex)
            : this(
                waypoint,
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        public clsUTWEditor(
            clsUTW waypoint,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                waypoint,
                kotorVersionIndex,
                dialogTlk,
                false,
                string.Empty)
        {
        }

        public clsUTWEditor(
            clsUTW waypoint,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                waypoint,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        public clsUTWEditor(
            clsUTW waypoint,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (waypoint == null)
            {
                throw new ArgumentNullException(
                    "waypoint");
            }

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (isDirectEdit &&
                string.IsNullOrWhiteSpace(editingPath))
            {
                throw new ArgumentException(
                    "Direct editing requires a file path.",
                    "editingPath");
            }

            _utw = waypoint;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;

            _isDirectEdit = isDirectEdit;

            _editingFilePath =
                string.IsNullOrWhiteSpace(editingPath)
                    ? string.Empty
                    : Path.GetFullPath(editingPath);

            _nameLang = DefaultLanguageID;

            Setup();
        }

        public clsUTWEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTW(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        public clsUTWEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTW(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        public clsUTWEditor(
            byte[] resourceData,
            int kotorVersionIndex)
            : this(
                new clsUTW(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTWEditor(
            byte[] resourceData,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTW(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        public clsUTWEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTW(
                    stream,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        public clsUTW UTW
        {
            get { return _utw; }
        }

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        public string GameName
        {
            get
            {
                return IsKotor1
                    ? "Knights of the Old Republic"
                    : "Knights of the Old Republic II";
            }
        }

        #endregion

        #region Editing Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(
                    _editingFilePath);
            }
        }

        public string EditingDirectory
        {
            get
            {
                return string.IsNullOrEmpty(
                    _editingFilePath)
                    ? string.Empty
                    : Path.GetDirectoryName(
                        _editingFilePath);
            }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        public bool HasEditingPath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                    File.Exists(_editingFilePath);
            }
        }

        public bool HasChanges
        {
            get
            {
                return
                    _templateResRef !=
                        _originalTemplateResRef ||

                    _localizedName !=
                        _originalLocalizedName ||

                    _tag != _originalTag ||

                    _linkedTo != _originalLinkedTo ||

                    _description !=
                        _originalDescription ||

                    _mapNote != _originalMapNote ||

                    _comment != _originalComment ||

                    _hasMapNote !=
                        _originalHasMapNote ||

                    _mapNoteEnabled !=
                        _originalMapNoteEnabled ||

                    _nameModified ||

                    _descriptionModified ||

                    _mapNoteModified;
            }
        }

        public bool IsValid
        {
            get { return ValidateWaypoint(); }
        }

        public bool CanSave
        {
            get
            {
                return HasEditingPath &&
                    IsValid;
            }
        }

        #endregion

        #region Waypoint Properties

        public string TemplateResRef
        {
            get { return _templateResRef; }

            set
            {
                SetStringValue(
                    ref _templateResRef,
                    value);
            }
        }

        public string LocalizedName
        {
            get { return _localizedName; }

            set
            {
                SetLocalizedValue(
                    ref _localizedName,
                    ref _nameModified,
                    value);
            }
        }

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        public string Tag
        {
            get { return _tag; }

            set
            {
                SetStringValue(
                    ref _tag,
                    value);
            }
        }

        public string LinkedTo
        {
            get { return _linkedTo; }

            set
            {
                SetStringValue(
                    ref _linkedTo,
                    value);
            }
        }

        public string Description
        {
            get { return _description; }

            set
            {
                SetLocalizedValue(
                    ref _description,
                    ref _descriptionModified,
                    value);
            }
        }

        public string MapNote
        {
            get { return _mapNote; }

            set
            {
                SetLocalizedValue(
                    ref _mapNote,
                    ref _mapNoteModified,
                    value);
            }
        }

        public string Comment
        {
            get { return _comment; }

            set
            {
                SetStringValue(
                    ref _comment,
                    value);
            }
        }

        public bool HasMapNote
        {
            get { return _hasMapNote; }

            set
            {
                SetBooleanValue(
                    ref _hasMapNote,
                    value);
            }
        }

        public bool MapNoteEnabled
        {
            get { return _mapNoteEnabled; }

            set
            {
                SetBooleanValue(
                    ref _mapNoteEnabled,
                    value);
            }
        }

        public int NameLang
        {
            get { return _nameLang; }

            set
            {
                SetLanguageID(value);
            }
        }

        public int LanguageID
        {
            get { return _nameLang; }

            set
            {
                SetLanguageID(value);
            }
        }

        #endregion

        #region Derived Properties

        public bool HasName
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _localizedName);
            }
        }

        public bool HasTag
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _tag);
            }
        }

        public bool HasTemplateResRef
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _templateResRef);
            }
        }

        public bool HasDescription
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _description);
            }
        }

        public bool HasComment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _comment);
            }
        }

        public bool HasLinkedWaypoint
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _linkedTo);
            }
        }

        public bool HasMapNoteField
        {
            get
            {
                return _utw.VerifyNodeExists(
                    "MapNote");
            }
        }

        public bool HasMapNoteText
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _mapNote);
            }
        }

        public bool IsMapNoteActive
        {
            get
            {
                return _hasMapNote &&
                    _mapNoteEnabled;
            }
        }

        public string DisplayName
        {
            get
            {
                if (HasName)
                {
                    return _localizedName;
                }

                if (HasTag)
                {
                    return _tag;
                }

                if (HasTemplateResRef)
                {
                    return _templateResRef;
                }

                return "(Unnamed Waypoint)";
            }
        }

        public string SuggestedFileName
        {
            get
            {
                if (HasTemplateResRef &&
                    IsValidResRef(_templateResRef))
                {
                    return _templateResRef +
                        ResourceExtension;
                }

                if (HasEditingPath)
                {
                    return Path.GetFileNameWithoutExtension(
                        _editingFilePath) +
                        ResourceExtension;
                }

                return "waypoint" +
                    ResourceExtension;
            }
        }

        #endregion

        #region Setup System

        public void Setup()
        {
            _templateResRef =
                ReadString("TemplateResRef");

            _localizedName =
                ReadLocalizedString("LocalizedName");

            _tag =
                ReadString("Tag");

            _linkedTo =
                ReadString("LinkedTo");

            _description =
                ReadLocalizedString("Description");

            _mapNote =
                ReadLocalizedString("MapNote");

            _comment =
                ReadString("Comment");

            _hasMapNote =
                ReadBoolean("HasMapNote");

            _mapNoteEnabled =
                ReadBoolean("MapNoteEnabled");

            CaptureOriginalValues();

            RaiseEvent(WaypointLoaded);
            RaiseEvent(WaypointChanged);
        }

        public void Reload()
        {
            Setup();
        }

        private string ReadString(
            string nodePath)
        {
            if (!_utw.VerifyNodeExists(nodePath))
            {
                return string.Empty;
            }

            return Convert.ToString(
                _utw.GetNodeValue(nodePath))
                ?? string.Empty;
        }

        private string ReadLocalizedString(
            string nodePath)
        {
            if (!_utw.VerifyNodeExists(nodePath))
            {
                return string.Empty;
            }

            return _utw.GetCExoLocStringNodeValue(
                nodePath,
                _dialogTlk)
                ?? string.Empty;
        }

        private bool ReadBoolean(
            string nodePath)
        {
            if (!_utw.VerifyNodeExists(nodePath))
            {
                return false;
            }

            return Convert.ToByte(
                _utw.GetNodeValue(nodePath)) != 0;
        }

        #endregion

        #region Editing System

        public void SetWaypointName(
            string name)
        {
            LocalizedName = name;
        }

        public void SetWaypointName(
            string name,
            int languageID)
        {
            SetLanguageID(languageID);

            _localizedName =
                name ?? string.Empty;

            _nameModified = true;

            RaiseEvent(WaypointChanged);
        }

        public void SetWaypointDescription(
            string description)
        {
            Description = description;
        }

        public void SetWaypointDescription(
            string description,
            int languageID)
        {
            SetLanguageID(languageID);

            _description =
                description ?? string.Empty;

            _descriptionModified = true;

            RaiseEvent(WaypointChanged);
        }

        public void SetWaypointMapNote(
            string mapNote)
        {
            MapNote = mapNote;
        }

        public void SetWaypointMapNote(
            string mapNote,
            int languageID)
        {
            SetLanguageID(languageID);

            _mapNote =
                mapNote ?? string.Empty;

            _mapNoteModified = true;

            RaiseEvent(WaypointChanged);
        }

        public void SetWaypointIdentity(
            string templateResRef,
            string tag,
            string name)
        {
            TemplateResRef = templateResRef;
            Tag = tag;
            LocalizedName = name;
        }

        public void SetWaypointLink(
            string linkedTo)
        {
            LinkedTo = linkedTo;
        }

        public void ClearWaypointLink()
        {
            LinkedTo = string.Empty;
        }

        public void ClearDescription()
        {
            Description = string.Empty;
        }

        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Map Note System

        public void EnableMapNote()
        {
            HasMapNote = true;
            MapNoteEnabled = true;
        }

        public void DisableMapNote()
        {
            MapNoteEnabled = false;
        }

        public void ConfigureMapNote(
            string mapNote,
            bool enabled)
        {
            MapNote = mapNote;

            HasMapNote = true;
            MapNoteEnabled = enabled;
        }

        public void ConfigureMapNote(
            string mapNote,
            bool enabled,
            int languageID)
        {
            SetWaypointMapNote(
                mapNote,
                languageID);

            HasMapNote = true;
            MapNoteEnabled = enabled;
        }

        public void RemoveMapNote()
        {
            MapNoteEnabled = false;
            HasMapNote = false;
            MapNote = string.Empty;
        }

        #endregion

        #region Language System

        public void SetLanguageID(
            int languageID)
        {
            if (languageID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "languageID");
            }

            if (_nameLang == languageID)
            {
                return;
            }

            if (_nameModified ||
                _descriptionModified ||
                _mapNoteModified)
            {
                throw new InvalidOperationException(
                    "Apply or reset pending localized " +
                    "text changes before changing language.");
            }

            _nameLang = languageID;

            RaiseEvent(WaypointChanged);
        }

        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        #endregion

        #region Change Tracking System

        private void SetStringValue(
            ref string target,
            string value)
        {
            string newValue =
                value ?? string.Empty;

            if (string.Equals(
                target,
                newValue,
                StringComparison.Ordinal))
            {
                return;
            }

            target = newValue;

            RaiseEvent(WaypointChanged);
        }

        private void SetLocalizedValue(
            ref string target,
            ref bool modified,
            string value)
        {
            string newValue =
                value ?? string.Empty;

            if (string.Equals(
                target,
                newValue,
                StringComparison.Ordinal))
            {
                return;
            }

            target = newValue;
            modified = true;

            RaiseEvent(WaypointChanged);
        }

        private void SetBooleanValue(
            ref bool target,
            bool value)
        {
            if (target == value)
            {
                return;
            }

            target = value;

            RaiseEvent(WaypointChanged);
        }

        private void CaptureOriginalValues()
        {
            _originalTemplateResRef =
                _templateResRef;

            _originalLocalizedName =
                _localizedName;

            _originalTag = _tag;

            _originalLinkedTo = _linkedTo;

            _originalDescription =
                _description;

            _originalMapNote = _mapNote;

            _originalComment = _comment;

            _originalHasMapNote =
                _hasMapNote;

            _originalMapNoteEnabled =
                _mapNoteEnabled;

            _nameModified = false;
            _descriptionModified = false;
            _mapNoteModified = false;
        }

        public void ResetChanges()
        {
            _templateResRef =
                _originalTemplateResRef;

            _localizedName =
                _originalLocalizedName;

            _tag = _originalTag;

            _linkedTo = _originalLinkedTo;

            _description =
                _originalDescription;

            _mapNote = _originalMapNote;

            _comment = _originalComment;

            _hasMapNote =
                _originalHasMapNote;

            _mapNoteEnabled =
                _originalMapNoteEnabled;

            _nameModified = false;
            _descriptionModified = false;
            _mapNoteModified = false;

            RaiseEvent(ChangesReset);
            RaiseEvent(WaypointChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        public static bool IsValidResRef(
            string resRef)
        {
            if (string.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            if (resRef.Length >
                MaximumResRefLength)
            {
                return false;
            }

            foreach (char character in resRef)
            {
                bool valid =
                    (character >= 'a' &&
                        character <= 'z') ||

                    (character >= 'A' &&
                        character <= 'Z') ||

                    (character >= '0' &&
                        character <= '9') ||

                    character == '_';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        public List<string> GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            string[] requiredFields =
            {
                "TemplateResRef",
                "LocalizedName",
                "Tag",
                "LinkedTo",
                "Description",
                "HasMapNote",
                "MapNoteEnabled",
                "Comment"
            };

            foreach (string field in requiredFields)
            {
                if (!_utw.VerifyNodeExists(field))
                {
                    errors.Add(
                        "Required UTW field is missing: " +
                        field);
                }
            }

            if (!IsValidResRef(_templateResRef))
            {
                errors.Add(
                    "TemplateResRef must contain between " +
                    "1 and 16 valid resource characters.");
            }

            if (_nameLang < 0)
            {
                errors.Add(
                    "The language ID is invalid.");
            }

            if (_mapNoteModified &&
                !HasMapNoteField)
            {
                errors.Add(
                    "The waypoint does not contain " +
                    "a MapNote field.");
            }

            if (_hasMapNote &&
                !HasMapNoteField)
            {
                errors.Add(
                    "Map notes cannot be enabled because " +
                    "the MapNote field is missing.");
            }

            if (_mapNoteEnabled &&
                !_hasMapNote)
            {
                errors.Add(
                    "MapNoteEnabled requires HasMapNote.");
            }

            return errors;
        }

        public bool ValidateWaypoint()
        {
            return GetValidationErrors().Count == 0;
        }

        public void Validate()
        {
            List<string> errors =
                GetValidationErrors();

            if (errors.Count == 0)
            {
                return;
            }

            throw new InvalidOperationException(
                string.Join(
                    Environment.NewLine,
                    errors.ToArray()));
        }

        public string GetValidationInformation()
        {
            List<string> errors =
                GetValidationErrors();

            if (errors.Count == 0)
            {
                return "The waypoint is valid.";
            }

            return string.Join(
                Environment.NewLine,
                errors.ToArray());
        }

        #endregion

        #region GFF Synchronization System

        public void SetGFFNodeValues()
        {
            Validate();

            if (_templateResRef !=
                _originalTemplateResRef)
            {
                _utw.SetNodeValue(
                    "TemplateResRef",
                    _templateResRef);
            }

            if (_nameModified)
            {
                _utw.SetCExoLocStringNodeValue(
                    "LocalizedName",
                    _localizedName,
                    _nameLang);
            }

            if (_tag != _originalTag)
            {
                _utw.SetNodeValue(
                    "Tag",
                    _tag);
            }

            if (_linkedTo != _originalLinkedTo)
            {
                _utw.SetNodeValue(
                    "LinkedTo",
                    _linkedTo);
            }

            if (_descriptionModified)
            {
                _utw.SetCExoLocStringNodeValue(
                    "Description",
                    _description,
                    _nameLang);
            }

            if (_mapNoteModified &&
                HasMapNoteField)
            {
                _utw.SetCExoLocStringNodeValue(
                    "MapNote",
                    _mapNote,
                    _nameLang);
            }

            if (_hasMapNote !=
                _originalHasMapNote)
            {
                _utw.SetNodeValue(
                    "HasMapNote",
                    (byte)(_hasMapNote ? 1 : 0));
            }

            if (_mapNoteEnabled !=
                _originalMapNoteEnabled)
            {
                _utw.SetNodeValue(
                    "MapNoteEnabled",
                    (byte)(_mapNoteEnabled ? 1 : 0));
            }

            if (_comment != _originalComment)
            {
                _utw.SetNodeValue(
                    "Comment",
                    _comment);
            }
        }

        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
            RaiseEvent(WaypointChanged);
        }

        public clsUTW BuildResource()
        {
            ApplyChanges();

            return _utw;
        }

        #endregion

        #region File Configuration System

        public void SetEditingFilePath(
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An editing file path is required.",
                    "filePath");
            }

            _editingFilePath =
                Path.GetFullPath(filePath);

            RaiseEvent(WaypointChanged);
        }

        public void SetDirectEditMode(
            bool enabled)
        {
            if (enabled && !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "An editing file path must be " +
                    "specified before enabling direct editing.");
            }

            _isDirectEdit = enabled;

            RaiseEvent(WaypointChanged);
        }

        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(filePath);

            SetDirectEditMode(true);
        }

        public void ClearEditingFilePath()
        {
            _isDirectEdit = false;
            _editingFilePath = string.Empty;

            RaiseEvent(WaypointChanged);
        }

        #endregion

        #region Saving System

        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No output file path has been specified.");
            }

            Save(_editingFilePath);
        }

        public void Save(
            string filePath)
        {
            Save(filePath, true);
        }

        public void Save(
            string filePath,
            bool overwrite)
        {
            string fullPath =
                ValidateOutputPath(
                    filePath,
                    overwrite);

            Validate();

            string directory =
                Path.GetDirectoryName(fullPath);

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ".tmp");

            try
            {
                SetGFFNodeValues();

                _utw.WriteFile(
                    temporaryPath,
                    clsUTW.ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The output file already exists.");
                    }

                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }

            _editingFilePath = fullPath;

            CaptureOriginalValues();

            RaiseEvent(WaypointSaved);
            RaiseEvent(WaypointChanged);
        }

        public void SaveAs(
            string filePath)
        {
            Save(filePath, false);
        }

        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(filePath, overwrite);
        }

        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "An output directory is required.",
                    "directory");
            }

            string filePath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(filePath, overwrite);

            return _editingFilePath;
        }

        private static string ValidateOutputPath(
            string filePath,
            bool overwrite)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "An output file path is required.",
                    "filePath");
            }

            string fullPath =
                Path.GetFullPath(filePath);

            if (!string.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The output file must use the UTW extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (Directory.Exists(fullPath))
            {
                throw new IOException(
                    "The output path is a directory.");
            }

            if (!overwrite &&
                File.Exists(fullPath))
            {
                throw new IOException(
                    "The output file already exists.");
            }

            return fullPath;
        }

        #endregion

        #region Information System

        public string GetEditorTitle()
        {
            return "Waypoint Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        public string GetEditorTitle(
            string name)
        {
            return "Waypoint Editor - " +
                (name ?? string.Empty);
        }

        public string GetWaypointInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Waypoint Name: " + DisplayName);

            information.AppendLine(
                "Template ResRef: " + TemplateResRef);

            information.AppendLine(
                "Tag: " + Tag);

            information.AppendLine(
                "Linked To: " + LinkedTo);

            information.AppendLine(
                "Description: " + Description);

            information.AppendLine(
                "Has Map Note: " + HasMapNote);

            information.AppendLine(
                "Map Note Enabled: " + MapNoteEnabled);

            information.AppendLine(
                "Map Note: " + MapNote);

            information.AppendLine(
                "Comment: " + Comment);

            information.AppendLine(
                "Language ID: " + LanguageID);

            return information.ToString();
        }

        public string GetInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Odyssey Waypoint Editor");

            information.AppendLine(
                "Game: " + GameName);

            information.AppendLine(
                "Editing Path: " + EditingFilePath);

            information.AppendLine(
                "Direct Edit: " + IsDirectEdit);

            information.AppendLine(
                "Has Changes: " + HasChanges);

            information.AppendLine(
                "Valid Resource: " + IsValid);

            information.AppendLine();

            information.Append(
                GetWaypointInformation());

            return information.ToString();
        }

        public string GetGFFInformation()
        {
            return _utw.ToString();
        }

        public void ExportInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetInformation(),
                Encoding.UTF8);
        }

        public void ExportGFFInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        private void RaiseEvent(
            EventHandler handler)
        {
            if (handler != null)
            {
                handler(
                    this,
                    EventArgs.Empty);
            }
        }

        #endregion
    }
}