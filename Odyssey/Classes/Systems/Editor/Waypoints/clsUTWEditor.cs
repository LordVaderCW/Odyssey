// Odyssey SDK: clsUTWEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Waypoints
{
    /// <summary>Provides utw editor functionality in the Odyssey.Classes.Systems.Editor.Waypoints namespace.</summary>
    public sealed class clsUTWEditor
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".utw";
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        #endregion

        #region Backing Fields

        /// <summary>Stores the utw.</summary>
        private readonly clsUTW _utw;
        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang;

        /// <summary>Stores the template res ref.</summary>
        private string _templateResRef;
        /// <summary>Stores the localized name.</summary>
        private string _localizedName;
        /// <summary>Stores the tag.</summary>
        private string _tag;
        /// <summary>Stores the linked to.</summary>
        private string _linkedTo;
        /// <summary>Stores the description.</summary>
        private string _description;
        /// <summary>Stores the map note.</summary>
        private string _mapNote;
        /// <summary>Stores the comment.</summary>
        private string _comment;

        /// <summary>Stores the has map note.</summary>
        private bool _hasMapNote;
        /// <summary>Stores the map note enabled.</summary>
        private bool _mapNoteEnabled;

        /// <summary>Stores the original template res ref.</summary>
        private string _originalTemplateResRef;
        /// <summary>Stores the original localized name.</summary>
        private string _originalLocalizedName;
        /// <summary>Stores the original tag.</summary>
        private string _originalTag;
        /// <summary>Stores the original linked to.</summary>
        private string _originalLinkedTo;
        /// <summary>Stores the original description.</summary>
        private string _originalDescription;
        /// <summary>Stores the original map note.</summary>
        private string _originalMapNote;
        /// <summary>Stores the original comment.</summary>
        private string _originalComment;

        /// <summary>Stores the original has map note.</summary>
        private bool _originalHasMapNote;
        /// <summary>Stores the original map note enabled.</summary>
        private bool _originalMapNoteEnabled;

        /// <summary>Stores the name modified.</summary>
        private bool _nameModified;
        /// <summary>Stores the description modified.</summary>
        private bool _descriptionModified;
        /// <summary>Stores the map note modified.</summary>
        private bool _mapNoteModified;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the waypoint changed.</summary>
        public event EventHandler WaypointChanged;

        /// <summary>Notifies subscribers about the waypoint loaded.</summary>
        public event EventHandler WaypointLoaded;

        /// <summary>Notifies subscribers about the waypoint saved.</summary>
        public event EventHandler WaypointSaved;

        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;

        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="waypoint">The waypoint value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="waypoint">The waypoint value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="waypoint">The waypoint value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="waypoint">The waypoint value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: waypoint.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTWEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Gets the utw.</summary>
        public clsUTW UTW
        {
            get { return _utw; }
        }

        /// <summary>Gets the dialog tlk.</summary>
        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        /// <summary>Gets whether this object has talk table.</summary>
        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        /// <summary>Gets the game name.</summary>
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

        /// <summary>Gets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        /// <summary>Gets the editing file name.</summary>
        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(
                    _editingFilePath);
            }
        }

        /// <summary>Gets the editing directory.</summary>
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

        /// <summary>Gets whether the direct edit condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        /// <summary>Gets whether the save game mode condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        /// <summary>Gets the editing file exists.</summary>
        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                    File.Exists(_editingFilePath);
            }
        }

        /// <summary>Gets whether this object has changes.</summary>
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

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return ValidateWaypoint(); }
        }

        /// <summary>Gets the can save.</summary>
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

        /// <summary>Gets or sets the template res ref.</summary>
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

        /// <summary>Gets or sets the localized name.</summary>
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

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        /// <summary>Gets or sets the tag.</summary>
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

        /// <summary>Gets or sets the linked to.</summary>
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

        /// <summary>Gets or sets the description.</summary>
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

        /// <summary>Gets or sets the map note.</summary>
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

        /// <summary>Gets or sets the comment.</summary>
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

        /// <summary>Gets or sets the has map note.</summary>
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

        /// <summary>Gets or sets the map note enabled.</summary>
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

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }

            set
            {
                SetLanguageID(value);
            }
        }

        /// <summary>Gets or sets the language id.</summary>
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

        /// <summary>Gets whether this object has name.</summary>
        public bool HasName
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _localizedName);
            }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _tag);
            }
        }

        /// <summary>Gets whether this object has template res ref.</summary>
        public bool HasTemplateResRef
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _templateResRef);
            }
        }

        /// <summary>Gets whether this object has description.</summary>
        public bool HasDescription
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _description);
            }
        }

        /// <summary>Gets whether this object has comment.</summary>
        public bool HasComment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _comment);
            }
        }

        /// <summary>Gets whether this object has linked waypoint.</summary>
        public bool HasLinkedWaypoint
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _linkedTo);
            }
        }

        /// <summary>Gets whether this object has map note field.</summary>
        public bool HasMapNoteField
        {
            get
            {
                return _utw.VerifyNodeExists(
                    "MapNote");
            }
        }

        /// <summary>Gets whether this object has map note text.</summary>
        public bool HasMapNoteText
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    _mapNote);
            }
        }

        /// <summary>Gets whether the map note active condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMapNoteActive
        {
            get
            {
                return _hasMapNote &&
                    _mapNoteEnabled;
            }
        }

        /// <summary>Gets the display name.</summary>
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

        /// <summary>Gets the suggested file name.</summary>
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

        /// <summary>Performs the setup operation.</summary>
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

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            Setup();
        }

        /// <summary>Reads string.</summary>
        /// <param name="nodePath">The node path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads localized string.</summary>
        /// <param name="nodePath">The node path value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Reads boolean.</summary>
        /// <param name="nodePath">The node path value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Sets waypoint name.</summary>
        /// <param name="name">The name value.</param>
        public void SetWaypointName(
            string name)
        {
            LocalizedName = name;
        }

        /// <summary>Sets waypoint name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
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

        /// <summary>Sets waypoint description.</summary>
        /// <param name="description">The description value.</param>
        public void SetWaypointDescription(
            string description)
        {
            Description = description;
        }

        /// <summary>Sets waypoint description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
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

        /// <summary>Sets waypoint map note.</summary>
        /// <param name="mapNote">The map note value.</param>
        public void SetWaypointMapNote(
            string mapNote)
        {
            MapNote = mapNote;
        }

        /// <summary>Sets waypoint map note.</summary>
        /// <param name="mapNote">The map note value.</param>
        /// <param name="languageID">The language id value.</param>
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

        /// <summary>Sets waypoint identity.</summary>
        /// <param name="templateResRef">The template res ref value.</param>
        /// <param name="tag">The tag value.</param>
        /// <param name="name">The name value.</param>
        public void SetWaypointIdentity(
            string templateResRef,
            string tag,
            string name)
        {
            TemplateResRef = templateResRef;
            Tag = tag;
            LocalizedName = name;
        }

        /// <summary>Sets waypoint link.</summary>
        /// <param name="linkedTo">The linked to value.</param>
        public void SetWaypointLink(
            string linkedTo)
        {
            LinkedTo = linkedTo;
        }

        /// <summary>Clears waypoint link.</summary>
        public void ClearWaypointLink()
        {
            LinkedTo = string.Empty;
        }

        /// <summary>Clears description.</summary>
        public void ClearDescription()
        {
            Description = string.Empty;
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Map Note System

        /// <summary>Performs the enable map note operation.</summary>
        public void EnableMapNote()
        {
            HasMapNote = true;
            MapNoteEnabled = true;
        }

        /// <summary>Performs the disable map note operation.</summary>
        public void DisableMapNote()
        {
            MapNoteEnabled = false;
        }

        /// <summary>Configures map note.</summary>
        /// <param name="mapNote">The map note value.</param>
        /// <param name="enabled">The enabled value.</param>
        public void ConfigureMapNote(
            string mapNote,
            bool enabled)
        {
            MapNote = mapNote;

            HasMapNote = true;
            MapNoteEnabled = enabled;
        }

        /// <summary>Configures map note.</summary>
        /// <param name="mapNote">The map note value.</param>
        /// <param name="enabled">The enabled value.</param>
        /// <param name="languageID">The language id value.</param>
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

        /// <summary>Removes map note.</summary>
        public void RemoveMapNote()
        {
            MapNoteEnabled = false;
            HasMapNote = false;
            MapNote = string.Empty;
        }

        #endregion

        #region Language System

        /// <summary>Sets language id.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Resets language id.</summary>
        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        #endregion

        #region Change Tracking System

        /// <summary>Sets string value.</summary>
        /// <param name="target">The target value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Sets localized value.</summary>
        /// <param name="target">The target value.</param>
        /// <param name="modified">The modified value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Sets boolean value.</summary>
        /// <param name="target">The target value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Performs the capture original values operation.</summary>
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

        /// <summary>Resets changes.</summary>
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

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors</c>.</returns>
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

        /// <summary>Validates waypoint.</summary>
        /// <returns>The value of <c>GetValidationErrors().Count == 0</c>.</returns>
        public bool ValidateWaypoint()
        {
            return GetValidationErrors().Count == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Sets gff node values.</summary>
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

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
            RaiseEvent(WaypointChanged);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_utw</c>.</returns>
        public clsUTW BuildResource()
        {
            ApplyChanges();

            return _utw;
        }

        #endregion

        #region File Configuration System

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: An editing file path is required..</exception>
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

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(filePath);

            SetDirectEditMode(true);
        }

        /// <summary>Clears editing file path.</summary>
        public void ClearEditingFilePath()
        {
            _isDirectEdit = false;
            _editingFilePath = string.Empty;

            RaiseEvent(WaypointChanged);
        }

        #endregion

        #region Saving System

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No output file path has been specified..</exception>
        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No output file path has been specified.");
            }

            Save(_editingFilePath);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(
            string filePath)
        {
            Save(filePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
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

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(
            string filePath)
        {
            Save(filePath, false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(filePath, overwrite);
        }

        /// <summary>Saves to directory.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>_editingFilePath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output directory is required..</exception>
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

        /// <summary>Validates output path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>fullPath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required.; The output file must use the UTW extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output path is a directory.; The output file already exists..</exception>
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

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Waypoint Editor - KotOR &quot; + (IsKotor1 ? &quot;I&quot; : &quot;II&quot;)</c>.</returns>
        public string GetEditorTitle()
        {
            return "Waypoint Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Waypoint Editor - &quot; + (name ?? string.Empty)</c>.</returns>
        public string GetEditorTitle(
            string name)
        {
            return "Waypoint Editor - " +
                (name ?? string.Empty);
        }

        /// <summary>Gets waypoint information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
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

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_utw.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _utw.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetInformation(),
                Encoding.UTF8);
        }

        /// <summary>Exports gff information.</summary>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public void ExportGFFInformation(
            string outputPath)
        {
            File.WriteAllText(
                outputPath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Event System

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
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