// Odyssey SDK: clsUTTEditor.cs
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

namespace Odyssey.Classes.Systems.Editor.Triggers
{
    /// <summary>Provides utt editor functionality in the Odyssey.Classes.Systems.Editor.Triggers namespace.</summary>
    public sealed class clsUTTEditor
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".utt";
        /// <summary>Stores the faction table name.</summary>
        public const string FactionTableName = "repute";
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;
        /// <summary>Stores the maximum kotor2 trap type.</summary>
        public const int MaximumKotor2TrapType = 26;

        #endregion

        #region Backing Fields

        /// <summary>Stores the utt.</summary>
        private readonly clsUTT _utt;
        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;

        /// <summary>Stores the values.</summary>
        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        /// <summary>Stores the original values.</summary>
        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        /// <summary>Stores the factions.</summary>
        private readonly List<string> _factions =
            new List<string>();

        /// <summary>Stores the table cache.</summary>
        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        /// <summary>Stores the resource loader.</summary>
        private Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the game directory.</summary>
        private string _gameDirectory = string.Empty;
        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = string.Empty;

        /// <summary>Stores the use override files.</summary>
        private bool _useOverrideFiles = true;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;
        /// <summary>Stores the factions loaded.</summary>
        private bool _factionsLoaded;
        /// <summary>Stores the name modified.</summary>
        private bool _nameModified;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang = DefaultLanguageID;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the trigger changed.</summary>
        public event EventHandler TriggerChanged;

        /// <summary>Notifies subscribers about the trigger loaded.</summary>
        public event EventHandler TriggerLoaded;

        /// <summary>Notifies subscribers about the trigger saved.</summary>
        public event EventHandler TriggerSaved;

        /// <summary>Notifies subscribers about the factions loaded.</summary>
        public event EventHandler FactionsLoaded;

        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;

        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTTEditor(
            int kotorVersionIndex)
            : this(
                new clsUTT(kotorVersionIndex),
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="trigger">The trigger value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTTEditor(
            clsUTT trigger,
            int kotorVersionIndex)
            : this(
                trigger,
                kotorVersionIndex,
                null,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="trigger">The trigger value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTTEditor(
            clsUTT trigger,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                trigger,
                kotorVersionIndex,
                dialogTlk,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="trigger">The trigger value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        public clsUTTEditor(
            clsUTT trigger,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                trigger,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="trigger">The trigger value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: trigger.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
        public clsUTTEditor(
            clsUTT trigger,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (trigger == null)
            {
                throw new ArgumentNullException(
                    "trigger");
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

            _utt = trigger;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            _editingFilePath =
                string.IsNullOrWhiteSpace(editingPath)
                    ? string.Empty
                    : Path.GetFullPath(editingPath);

            Setup();
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTTEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTT(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTTEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTT(
                    filePath,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTTEditor(
            byte[] resourceData,
            int kotorVersionIndex)
            : this(
                new clsUTT(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="resourceData">The resource data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTTEditor(
            byte[] resourceData,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTT(
                    resourceData,
                    kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTTEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTTEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTT(
                    stream,
                    kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the utt.</summary>
        public clsUTT UTT
        {
            get { return _utt; }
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

        /// <summary>Gets the game directory.</summary>
        public string GameDirectory
        {
            get { return _gameDirectory; }
        }

        /// <summary>Gets the use override files.</summary>
        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }
        }

        /// <summary>Gets whether this object has resource loader.</summary>
        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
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
                return HasEditingPath
                    ? Path.GetDirectoryName(
                        _editingFilePath)
                    : string.Empty;
            }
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

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get
            {
                if (_nameModified)
                {
                    return true;
                }

                foreach (
                    KeyValuePair<string, object> entry
                    in _values)
                {
                    object originalValue;

                    if (!_originalValues.TryGetValue(
                        entry.Key,
                        out originalValue))
                    {
                        return true;
                    }

                    if (!object.Equals(
                        entry.Value,
                        originalValue))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return ValidateTrigger(); }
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

        #region General Trigger Properties

        /// <summary>Gets or sets the template res ref.</summary>
        public string TemplateResRef
        {
            get
            {
                return GetValue<string>(
                    "TemplateResRef");
            }

            set
            {
                SetValue(
                    "TemplateResRef",
                    value ?? string.Empty);
            }
        }

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName
        {
            get
            {
                return GetValue<string>(
                    "LocalizedName");
            }

            set
            {
                string newValue =
                    value ?? string.Empty;

                if (LocalizedName == newValue)
                {
                    return;
                }

                _nameModified = true;

                SetValue(
                    "LocalizedName",
                    newValue);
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
            get
            {
                return GetValue<string>(
                    "Tag");
            }

            set
            {
                SetValue(
                    "Tag",
                    value ?? string.Empty);
            }
        }

        /// <summary>Gets or sets the faction.</summary>
        public uint Faction
        {
            get
            {
                return GetValue<uint>(
                    "Faction");
            }

            set
            {
                SetValue(
                    "Faction",
                    value);
            }
        }

        /// <summary>Gets or sets the type.</summary>
        public TriggerType Type
        {
            get
            {
                return (TriggerType)GetValue<int>(
                    "Type");
            }

            set
            {
                SetValue(
                    "Type",
                    (int)value);
            }
        }

        /// <summary>Gets or sets the type id.</summary>
        public int TypeID
        {
            get { return (int)Type; }

            set
            {
                Type = (TriggerType)value;
            }
        }

        /// <summary>Gets or sets the cursor.</summary>
        public byte Cursor
        {
            get
            {
                return GetValue<byte>(
                    "Cursor");
            }

            set
            {
                SetValue(
                    "Cursor",
                    value);
            }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get
            {
                return GetValue<string>(
                    "Comment");
            }

            set
            {
                SetValue(
                    "Comment",
                    value ?? string.Empty);
            }
        }

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        /// <summary>Gets or sets the language id.</summary>
        public int LanguageID
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        #endregion

        #region Script Properties

        /// <summary>Gets or sets the on click.</summary>
        public string OnClick
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnClick);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnClick,
                    value);
            }
        }

        /// <summary>Gets or sets the on disarm.</summary>
        public string OnDisarm
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnDisarm);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnDisarm,
                    value);
            }
        }

        /// <summary>Gets or sets the on trap triggered.</summary>
        public string OnTrapTriggered
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnTrapTriggered);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnTrapTriggered,
                    value);
            }
        }

        /// <summary>Gets or sets the script heartbeat.</summary>
        public string ScriptHeartbeat
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnHeartbeat);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnHeartbeat,
                    value);
            }
        }

        /// <summary>Gets or sets the script on enter.</summary>
        public string ScriptOnEnter
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnEnter);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnEnter,
                    value);
            }
        }

        /// <summary>Gets or sets the script on exit.</summary>
        public string ScriptOnExit
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnExit);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnExit,
                    value);
            }
        }

        /// <summary>Gets or sets the script user define.</summary>
        public string ScriptUserDefine
        {
            get
            {
                return GetScript(
                    TriggerScriptEvent.OnUserDefined);
            }

            set
            {
                SetScript(
                    TriggerScriptEvent.OnUserDefined,
                    value);
            }
        }

        #endregion

        #region Trap Properties

        /// <summary>Gets or sets the trap detectable.</summary>
        public bool TrapDetectable
        {
            get
            {
                return GetValue<bool>(
                    "TrapDetectable");
            }

            set
            {
                SetValue(
                    "TrapDetectable",
                    value);
            }
        }

        /// <summary>Gets or sets the trap detect dc.</summary>
        public byte TrapDetectDC
        {
            get
            {
                return GetValue<byte>(
                    "TrapDetectDC");
            }

            set
            {
                SetValue(
                    "TrapDetectDC",
                    value);
            }
        }

        /// <summary>Gets or sets the trap disarmable.</summary>
        public bool TrapDisarmable
        {
            get
            {
                return GetValue<bool>(
                    "TrapDisarmable");
            }

            set
            {
                SetValue(
                    "TrapDisarmable",
                    value);
            }
        }

        /// <summary>Gets or sets the disarm dc.</summary>
        public byte DisarmDC
        {
            get
            {
                return GetValue<byte>(
                    "DisarmDC");
            }

            set
            {
                SetValue(
                    "DisarmDC",
                    value);
            }
        }

        /// <summary>Gets or sets the trap flag.</summary>
        public bool TrapFlag
        {
            get
            {
                return GetValue<bool>(
                    "TrapFlag");
            }

            set
            {
                SetValue(
                    "TrapFlag",
                    value);
            }
        }

        /// <summary>Gets or sets the trap one shot.</summary>
        public bool TrapOneShot
        {
            get
            {
                return GetValue<bool>(
                    "TrapOneShot");
            }

            set
            {
                SetValue(
                    "TrapOneShot",
                    value);
            }
        }

        /// <summary>Gets or sets the trap type.</summary>
        public byte TrapType
        {
            get
            {
                return GetValue<byte>(
                    "TrapType");
            }

            set
            {
                SetValue(
                    "TrapType",
                    value);
            }
        }

        /// <summary>Gets or sets the key name.</summary>
        public string KeyName
        {
            get
            {
                return GetValue<string>(
                    "KeyName");
            }

            set
            {
                SetValue(
                    "KeyName",
                    value ?? string.Empty);
            }
        }

        /// <summary>Gets or sets the auto remove key.</summary>
        public bool AutoRemoveKey
        {
            get
            {
                return GetValue<bool>(
                    "AutoRemoveKey");
            }

            set
            {
                SetValue(
                    "AutoRemoveKey",
                    value);
            }
        }

        #endregion

        #region Derived Properties

        /// <summary>Gets whether the generic trigger condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsGenericTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Generic;
            }
        }

        /// <summary>Gets whether the transition trigger condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTransitionTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Transition;
            }
        }

        /// <summary>Gets whether the trap trigger condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTrapTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Trap;
            }
        }

        /// <summary>Gets the trap settings enabled.</summary>
        public bool TrapSettingsEnabled
        {
            get { return IsTrapTrigger; }
        }

        /// <summary>Gets whether the active trap condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsActiveTrap
        {
            get
            {
                return IsTrapTrigger &&
                    TrapFlag;
            }
        }

        /// <summary>Gets whether this object has key.</summary>
        public bool HasKey
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    KeyName);
            }
        }

        /// <summary>Gets whether this object has name.</summary>
        public bool HasName
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    LocalizedName);
            }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Tag);
            }
        }

        /// <summary>Gets whether this object has template res ref.</summary>
        public bool HasTemplateResRef
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    TemplateResRef);
            }
        }

        /// <summary>Gets whether this object has comment.</summary>
        public bool HasComment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Comment);
            }
        }

        /// <summary>Gets the maximum trap type.</summary>
        public int MaximumTrapType
        {
            get
            {
                return IsKotor2
                    ? MaximumKotor2TrapType
                    : byte.MaxValue;
            }
        }

        /// <summary>Gets the assigned script count.</summary>
        public int AssignedScriptCount
        {
            get
            {
                return GetAssignedScripts().Count;
            }
        }

        /// <summary>Gets whether this object has scripts.</summary>
        public bool HasScripts
        {
            get
            {
                return AssignedScriptCount > 0;
            }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                if (HasName)
                {
                    return LocalizedName;
                }

                if (HasTag)
                {
                    return Tag;
                }

                if (HasTemplateResRef)
                {
                    return TemplateResRef;
                }

                return "(Unnamed Trigger)";
            }
        }

        /// <summary>Gets the suggested file name.</summary>
        public string SuggestedFileName
        {
            get
            {
                if (IsValidResRef(
                    TemplateResRef,
                    false))
                {
                    return TemplateResRef +
                        ResourceExtension;
                }

                if (HasEditingPath)
                {
                    return Path.GetFileNameWithoutExtension(
                        _editingFilePath) +
                        ResourceExtension;
                }

                return "trigger" +
                    ResourceExtension;
            }
        }

        #endregion

        #region Faction Properties

        /// <summary>Gets whether this object has faction table.</summary>
        public bool HasFactionTable
        {
            get { return _factionsLoaded; }
        }

        /// <summary>Gets the faction count.</summary>
        public int FactionCount
        {
            get { return _factions.Count; }
        }

        /// <summary>Gets the factions.</summary>
        public IList<string> Factions
        {
            get
            {
                return _factions.AsReadOnly();
            }
        }

        /// <summary>Gets whether the faction valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsFactionValid
        {
            get
            {
                return !_factionsLoaded ||
                    Faction < (uint)_factions.Count;
            }
        }

        /// <summary>Gets the combo box setting error.</summary>
        public bool ComboBoxSettingError
        {
            get
            {
                return !IsFactionValid ||
                    !Enum.IsDefined(
                        typeof(TriggerType),
                        Type);
            }
        }

        /// <summary>Gets the faction name.</summary>
        public string FactionName
        {
            get
            {
                if (!_factionsLoaded ||
                    Faction >= (uint)_factions.Count)
                {
                    return string.Empty;
                }

                return _factions[(int)Faction];
            }
        }

        #endregion

        #region Internal Value System

        /// <summary>Gets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        /// <returns>The value of <c>(T)value</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private T GetValue<T>(
            string fieldName)
        {
            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                throw new InvalidOperationException(
                    "Unknown trigger field: " +
                    fieldName);
            }

            return (T)value;
        }

        /// <summary>Sets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private void SetValue(
            string fieldName,
            object value)
        {
            object existingValue;

            if (_values.TryGetValue(
                fieldName,
                out existingValue))
            {
                if (object.Equals(
                    existingValue,
                    value))
                {
                    return;
                }
            }

            _values[fieldName] = value;

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Reads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadString(
            string fieldName)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                return string.Empty;
            }

            return Convert.ToString(
                _utt.GetNodeValue(fieldName))
                ?? string.Empty;
        }

        /// <summary>Reads localized string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadLocalizedString(
            string fieldName)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                return string.Empty;
            }

            return _utt.GetCExoLocStringNodeValue(
                fieldName,
                _dialogTlk)
                ?? string.Empty;
        }

        /// <summary>Reads byte.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>byte</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private byte ReadByte(
            string fieldName)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                return 0;
            }

            return Convert.ToByte(
                _utt.GetNodeValue(fieldName));
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>uint</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private uint ReadUInt32(
            string fieldName)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                return 0;
            }

            return Convert.ToUInt32(
                _utt.GetNodeValue(fieldName));
        }

        /// <summary>Reads int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int ReadInt32(
            string fieldName)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                return 0;
            }

            return Convert.ToInt32(
                _utt.GetNodeValue(fieldName));
        }

        /// <summary>Reads boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>ReadByte(fieldName) != 0</c>.</returns>
        private bool ReadBoolean(
            string fieldName)
        {
            return ReadByte(fieldName) != 0;
        }

        #endregion

        #region Setup System

        /// <summary>Performs the setup operation.</summary>
        public void Setup()
        {
            _values.Clear();

            _values["TemplateResRef"] =
                ReadString("TemplateResRef");

            _values["LocalizedName"] =
                ReadLocalizedString("LocalizedName");

            _values["Tag"] =
                ReadString("Tag");

            _values["Faction"] =
                ReadUInt32("Faction");

            _values["Type"] =
                ReadInt32("Type");

            _values["Cursor"] =
                ReadByte("Cursor");

            _values["OnClick"] =
                ReadString("OnClick");

            _values["OnDisarm"] =
                ReadString("OnDisarm");

            _values["OnTrapTriggered"] =
                ReadString("OnTrapTriggered");

            _values["ScriptHeartbeat"] =
                ReadString("ScriptHeartbeat");

            _values["ScriptOnEnter"] =
                ReadString("ScriptOnEnter");

            _values["ScriptOnExit"] =
                ReadString("ScriptOnExit");

            _values["ScriptUserDefine"] =
                ReadString("ScriptUserDefine");

            _values["TrapDetectable"] =
                ReadBoolean("TrapDetectable");

            _values["TrapDetectDC"] =
                ReadByte("TrapDetectDC");

            _values["TrapDisarmable"] =
                ReadBoolean("TrapDisarmable");

            _values["DisarmDC"] =
                ReadByte("DisarmDC");

            _values["TrapFlag"] =
                ReadBoolean("TrapFlag");

            _values["TrapOneShot"] =
                ReadBoolean("TrapOneShot");

            _values["TrapType"] =
                ReadByte("TrapType");

            _values["KeyName"] =
                ReadString("KeyName");

            _values["AutoRemoveKey"] =
                ReadBoolean("AutoRemoveKey");

            _values["Comment"] =
                ReadString("Comment");

            CaptureOriginalValues();

            RaiseEvent(TriggerLoaded);
            RaiseEvent(TriggerChanged);
        }

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Resource Loading System

        /// <summary>Configures resource loader.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A game directory is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader,
            bool useOverrideFiles)
        {
            if (string.IsNullOrWhiteSpace(gameDirectory))
            {
                throw new ArgumentException(
                    "A game directory is required.",
                    "gameDirectory");
            }

            string fullPath =
                Path.GetFullPath(gameDirectory);

            if (!Directory.Exists(fullPath))
            {
                throw new DirectoryNotFoundException(
                    fullPath);
            }

            _gameDirectory = fullPath;
            _resourceLoader = resourceLoader;
            _useOverrideFiles = useOverrideFiles;

            Clear2DACache();
            ClearFactions();
        }

        /// <summary>Configures resource loader.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader)
        {
            ConfigureResourceLoader(
                gameDirectory,
                resourceLoader,
                true);
        }

        /// <summary>Reads cls2 da.</summary>
        /// <param name="twoDAName">The two da name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid 2DA resource name..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Unable to locate 2DA resource..</exception>
        public cls2DA ReadCls2DA(
            string twoDAName)
        {
            if (!IsValidResRef(
                twoDAName,
                false))
            {
                throw new ArgumentException(
                    "Invalid 2DA resource name.",
                    "twoDAName");
            }

            cls2DA cachedTable;

            if (_tableCache.TryGetValue(
                twoDAName,
                out cachedTable))
            {
                return cachedTable;
            }

            byte[] data = null;

            if (_useOverrideFiles &&
                !string.IsNullOrEmpty(_gameDirectory))
            {
                string overridePath =
                    Path.Combine(
                        _gameDirectory,
                        "override",
                        twoDAName + ".2da");

                if (File.Exists(overridePath))
                {
                    data = File.ReadAllBytes(
                        overridePath);
                }
            }

            if (data == null &&
                _resourceLoader != null)
            {
                data = _resourceLoader(
                    twoDAName);
            }

            if (data == null ||
                data.Length == 0)
            {
                throw new FileNotFoundException(
                    "Unable to locate 2DA resource.",
                    twoDAName + ".2da");
            }

            cls2DA table =
                new cls2DA(data);

            _tableCache[twoDAName] = table;

            return table;
        }

        /// <summary>Attempts to read cls2 da.</summary>
        /// <param name="twoDAName">The two da name value.</param>
        /// <param name="table">Receives table when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryReadCls2DA(
            string twoDAName,
            out cls2DA table)
        {
            try
            {
                table = ReadCls2DA(
                    twoDAName);

                return true;
            }
            catch (IOException)
            {
                table = null;

                return false;
            }
        }

        /// <summary>Performs the clear2 da cache operation.</summary>
        public void Clear2DACache()
        {
            _tableCache.Clear();
        }

        /// <summary>Gets the cached2 da count.</summary>
        public int Cached2DACount
        {
            get { return _tableCache.Count; }
        }

        /// <summary>Gets cached2 da names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetCached2DANames()
        {
            string[] names =
                new string[_tableCache.Count];

            _tableCache.Keys.CopyTo(
                names,
                0);

            Array.Sort(
                names,
                StringComparer.OrdinalIgnoreCase);

            return names;
        }

        #endregion

        #region 2DA Column System

        /// <summary>Performs the read2 da column operation.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <returns>The value of <c>values</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: A column name is required..</exception>
        public static List<string> Read2DAColumn(
            cls2DA table,
            string columnName,
            clsDialogTlk dialogTlk)
        {
            if (table == null)
            {
                throw new ArgumentNullException(
                    "table");
            }

            if (string.IsNullOrWhiteSpace(columnName))
            {
                throw new ArgumentException(
                    "A column name is required.",
                    "columnName");
            }

            List<string> values =
                new List<string>();

            for (
                int row = 0;
                row <= table.RowsUpperBound;
                row++)
            {
                string value =
                    Convert.ToString(
                        table.GetIndiceData(
                            row,
                            columnName))
                    ?? string.Empty;

                int stringReference;

                if (dialogTlk != null &&
                    int.TryParse(
                        value,
                        out stringReference) &&
                    stringReference >= 0)
                {
                    value =
                        dialogTlk.GetString(
                            stringReference)
                        ?? string.Empty;
                }

                values.Add(value);
            }

            return values;
        }

        /// <summary>Performs the read2 da column operation.</summary>
        /// <param name="twoDAName">The two da name value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="resolveTalkTableReferences">The resolve talk table references value.</param>
        /// <returns>The resulting <c>List&lt;string&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public List<string> Read2DAColumn(
            string twoDAName,
            string columnName,
            bool resolveTalkTableReferences)
        {
            return Read2DAColumn(
                ReadCls2DA(twoDAName),
                columnName,
                resolveTalkTableReferences
                    ? _dialogTlk
                    : null);
        }

        #endregion

        #region Faction System

        /// <summary>Loads factions.</summary>
        public void LoadFactions()
        {
            LoadFactions(
                ReadCls2DA(
                    FactionTableName));
        }

        /// <summary>Loads factions.</summary>
        /// <param name="factionTable">The faction table value.</param>
        public void LoadFactions(
            cls2DA factionTable)
        {
            List<string> factions =
                Read2DAColumn(
                    factionTable,
                    "label",
                    null);

            SetFactions(factions);
        }

        /// <summary>Loads factions.</summary>
        /// <param name="factionTableData">The faction table data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: factionTableData.</exception>
        public void LoadFactions(
            byte[] factionTableData)
        {
            if (factionTableData == null)
            {
                throw new ArgumentNullException(
                    "factionTableData");
            }

            LoadFactions(
                new cls2DA(
                    factionTableData));
        }

        /// <summary>Sets factions.</summary>
        /// <param name="factions">The factions value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: factions.</exception>
        public void SetFactions(
            IEnumerable<string> factions)
        {
            if (factions == null)
            {
                throw new ArgumentNullException(
                    "factions");
            }

            List<string> values =
                new List<string>();

            foreach (string faction in factions)
            {
                values.Add(
                    faction ?? string.Empty);
            }

            _factions.Clear();
            _factions.AddRange(values);

            _factionsLoaded = true;

            RaiseEvent(FactionsLoaded);
            RaiseEvent(TriggerChanged);
        }

        /// <summary>Clears factions.</summary>
        public void ClearFactions()
        {
            _factions.Clear();

            _factionsLoaded = false;

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Gets faction name.</summary>
        /// <param name="factionIndex">The faction index value.</param>
        /// <returns>The value of <c>_factions[factionIndex]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: factionIndex.</exception>
        public string GetFactionName(
            int factionIndex)
        {
            if (factionIndex < 0 ||
                factionIndex >= _factions.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "factionIndex");
            }

            return _factions[factionIndex];
        }

        /// <summary>Finds faction.</summary>
        /// <param name="factionName">The faction name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindFaction(
            string factionName)
        {
            if (string.IsNullOrWhiteSpace(factionName))
            {
                return -1;
            }

            for (
                int index = 0;
                index < _factions.Count;
                index++)
            {
                if (string.Equals(
                    _factions[index],
                    factionName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>Evaluates the ContainsFaction predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="factionName">The faction name value.</param>
        /// <returns>The value of <c>FindFaction( factionName) &gt;= 0</c>.</returns>
        public bool ContainsFaction(
            string factionName)
        {
            return FindFaction(
                factionName) >= 0;
        }

        /// <summary>Sets faction.</summary>
        /// <param name="factionIndex">The faction index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: factionIndex.</exception>
        public void SetFaction(
            int factionIndex)
        {
            if (factionIndex < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "factionIndex");
            }

            if (_factionsLoaded &&
                factionIndex >= _factions.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "factionIndex");
            }

            Faction = (uint)factionIndex;
        }

        /// <summary>Sets faction.</summary>
        /// <param name="factionName">The faction name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The requested faction does not exist..</exception>
        public void SetFaction(
            string factionName)
        {
            int factionIndex =
                FindFaction(factionName);

            if (factionIndex < 0)
            {
                throw new ArgumentException(
                    "The requested faction does not exist.",
                    "factionName");
            }

            SetFaction(factionIndex);
        }

        /// <summary>Attempts to set faction.</summary>
        /// <param name="factionName">The faction name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetFaction(
            string factionName)
        {
            int factionIndex =
                FindFaction(factionName);

            if (factionIndex < 0)
            {
                return false;
            }

            SetFaction(factionIndex);

            return true;
        }

        /// <summary>Builds faction list.</summary>
        public void BuildFactionList()
        {
            LoadFactions();
        }

        #endregion

        #region Trigger Type System

        /// <summary>Gets trigger types.</summary>
        /// <returns>The value of <c>(TriggerType[])Enum.GetValues( typeof(TriggerType))</c>.</returns>
        public static TriggerType[] GetTriggerTypes()
        {
            return (TriggerType[])Enum.GetValues(
                typeof(TriggerType));
        }

        /// <summary>Gets trigger type names.</summary>
        /// <returns>The value of <c>Enum.GetNames( typeof(TriggerType))</c>.</returns>
        public static string[] GetTriggerTypeNames()
        {
            return Enum.GetNames(
                typeof(TriggerType));
        }

        /// <summary>Evaluates the IsValidTriggerType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="typeID">The type id value.</param>
        /// <returns>The value of <c>Enum.IsDefined( typeof(TriggerType), typeID)</c>.</returns>
        public static bool IsValidTriggerType(
            int typeID)
        {
            return Enum.IsDefined(
                typeof(TriggerType),
                typeID);
        }

        /// <summary>Sets trigger type.</summary>
        /// <param name="triggerType">The trigger type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: triggerType.</exception>
        public void SetTriggerType(
            TriggerType triggerType)
        {
            if (!IsValidTriggerType(
                (int)triggerType))
            {
                throw new ArgumentOutOfRangeException(
                    "triggerType");
            }

            Type = triggerType;
        }

        /// <summary>Sets trigger type.</summary>
        /// <param name="typeID">The type id value.</param>
        public void SetTriggerType(
            int typeID)
        {
            SetTriggerType(
                (TriggerType)typeID);
        }

        /// <summary>Sets generic trigger.</summary>
        public void SetGenericTrigger()
        {
            Type = TriggerType.Generic;
        }

        /// <summary>Sets transition trigger.</summary>
        public void SetTransitionTrigger()
        {
            Type = TriggerType.Transition;
        }

        /// <summary>Sets trap trigger.</summary>
        public void SetTrapTrigger()
        {
            Type = TriggerType.Trap;
        }

        /// <summary>Gets trigger type name.</summary>
        /// <returns>The value of <c>Type.ToString()</c>.</returns>
        public string GetTriggerTypeName()
        {
            return Type.ToString();
        }

        #endregion

        #region Script System

        /// <summary>Gets script events.</summary>
        /// <returns>The value of <c>(TriggerScriptEvent[])Enum.GetValues( typeof(TriggerScriptEvent))</c>.</returns>
        public static TriggerScriptEvent[] GetScriptEvents()
        {
            return (TriggerScriptEvent[])Enum.GetValues(
                typeof(TriggerScriptEvent));
        }

        /// <summary>Gets script field name.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: scriptEvent.</exception>
        public static string GetScriptFieldName(
            TriggerScriptEvent scriptEvent)
        {
            switch (scriptEvent)
            {
                case TriggerScriptEvent.OnClick:

                    return "OnClick";

                case TriggerScriptEvent.OnDisarm:

                    return "OnDisarm";

                case TriggerScriptEvent.OnTrapTriggered:

                    return "OnTrapTriggered";

                case TriggerScriptEvent.OnHeartbeat:

                    return "ScriptHeartbeat";

                case TriggerScriptEvent.OnEnter:

                    return "ScriptOnEnter";

                case TriggerScriptEvent.OnExit:

                    return "ScriptOnExit";

                case TriggerScriptEvent.OnUserDefined:

                    return "ScriptUserDefine";

                default:

                    throw new ArgumentOutOfRangeException(
                        "scriptEvent");
            }
        }

        /// <summary>Gets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>GetValue&lt;string&gt;( GetScriptFieldName(scriptEvent))</c>.</returns>
        public string GetScript(
            TriggerScriptEvent scriptEvent)
        {
            return GetValue<string>(
                GetScriptFieldName(scriptEvent));
        }

        /// <summary>Sets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="scriptResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid script resource reference..</exception>
        public void SetScript(
            TriggerScriptEvent scriptEvent,
            string scriptResRef)
        {
            string value =
                scriptResRef ?? string.Empty;

            if (!IsValidResRef(value, true))
            {
                throw new ArgumentException(
                    "Invalid script resource reference.",
                    "scriptResRef");
            }

            SetValue(
                GetScriptFieldName(scriptEvent),
                value);
        }

        /// <summary>Evaluates the HasScript predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>!string.IsNullOrWhiteSpace( GetScript(scriptEvent))</c>.</returns>
        public bool HasScript(
            TriggerScriptEvent scriptEvent)
        {
            return !string.IsNullOrWhiteSpace(
                GetScript(scriptEvent));
        }

        /// <summary>Clears script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        public void ClearScript(
            TriggerScriptEvent scriptEvent)
        {
            SetScript(
                scriptEvent,
                string.Empty);
        }

        /// <summary>Clears scripts.</summary>
        public void ClearScripts()
        {
            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                ClearScript(scriptEvent);
            }
        }

        /// <summary>Gets scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<TriggerScriptEvent, string>
            GetScripts()
        {
            Dictionary<TriggerScriptEvent, string> scripts =
                new Dictionary<TriggerScriptEvent, string>();

            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                scripts.Add(
                    scriptEvent,
                    GetScript(scriptEvent));
            }

            return scripts;
        }

        /// <summary>Gets assigned scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<TriggerScriptEvent, string>
            GetAssignedScripts()
        {
            Dictionary<TriggerScriptEvent, string> scripts =
                new Dictionary<TriggerScriptEvent, string>();

            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                string script =
                    GetScript(scriptEvent);

                if (!string.IsNullOrWhiteSpace(script))
                {
                    scripts.Add(
                        scriptEvent,
                        script);
                }
            }

            return scripts;
        }

        /// <summary>Gets assigned script references.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public string[] GetAssignedScriptReferences()
        {
            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (
                string script
                in GetAssignedScripts().Values)
            {
                references.Add(script);
            }

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            Array.Sort(
                result,
                StringComparer.OrdinalIgnoreCase);

            return result;
        }

        /// <summary>Gets script file name.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetScriptFileName(
            TriggerScriptEvent scriptEvent,
            bool compiled)
        {
            string script =
                GetScript(scriptEvent);

            if (string.IsNullOrWhiteSpace(script))
            {
                return string.Empty;
            }

            return script +
                (compiled ? ".ncs" : ".nss");
        }

        /// <summary>Gets script file path.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A script directory is required..</exception>
        public string GetScriptFilePath(
            TriggerScriptEvent scriptEvent,
            string directory,
            bool compiled)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "A script directory is required.",
                    "directory");
            }

            string fileName =
                GetScriptFileName(
                    scriptEvent,
                    compiled);

            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }

            return Path.Combine(
                directory,
                fileName);
        }

        /// <summary>Performs the script file exists operation.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The value of <c>!string.IsNullOrEmpty(filePath) &amp;&amp; File.Exists(filePath)</c>.</returns>
        public bool ScriptFileExists(
            TriggerScriptEvent scriptEvent,
            string directory,
            bool compiled)
        {
            string filePath =
                GetScriptFilePath(
                    scriptEvent,
                    directory,
                    compiled);

            return !string.IsNullOrEmpty(filePath) &&
                File.Exists(filePath);
        }

        #endregion

        #region Trap Configuration System

        /// <summary>Evaluates the IsValidTrapType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="trapType">The trap type value.</param>
        /// <returns>The value of <c>trapType &gt;= 0 &amp;&amp; trapType &lt;= MaximumTrapType</c>.</returns>
        public bool IsValidTrapType(
            int trapType)
        {
            return trapType >= 0 &&
                trapType <= MaximumTrapType;
        }

        /// <summary>Sets trap type.</summary>
        /// <param name="trapType">The trap type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: trapType.</exception>
        public void SetTrapType(
            int trapType)
        {
            if (!IsValidTrapType(trapType))
            {
                throw new ArgumentOutOfRangeException(
                    "trapType");
            }

            TrapType = (byte)trapType;
        }

        /// <summary>Performs the enable trap operation.</summary>
        public void EnableTrap()
        {
            Type = TriggerType.Trap;
            TrapFlag = true;
        }

        /// <summary>Performs the disable trap operation.</summary>
        public void DisableTrap()
        {
            TrapFlag = false;
        }

        /// <summary>Configures trap.</summary>
        /// <param name="trapType">The trap type value.</param>
        /// <param name="detectable">The detectable value.</param>
        /// <param name="detectionDC">The detection dc value.</param>
        /// <param name="disarmable">The disarmable value.</param>
        /// <param name="disarmDC">The disarm dc value.</param>
        /// <param name="oneShot">The one shot value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: trapType.</exception>
        public void ConfigureTrap(
            int trapType,
            bool detectable,
            int detectionDC,
            bool disarmable,
            int disarmDC,
            bool oneShot)
        {
            if (!IsValidTrapType(trapType))
            {
                throw new ArgumentOutOfRangeException(
                    "trapType");
            }

            ValidateByteRange(
                detectionDC,
                "detectionDC");

            ValidateByteRange(
                disarmDC,
                "disarmDC");

            Type = TriggerType.Trap;

            TrapFlag = true;

            TrapType = (byte)trapType;

            TrapDetectable = detectable;

            TrapDetectDC = (byte)detectionDC;

            TrapDisarmable = disarmable;

            DisarmDC = (byte)disarmDC;

            TrapOneShot = oneShot;
        }

        /// <summary>Configures trap detection.</summary>
        /// <param name="detectable">The detectable value.</param>
        /// <param name="detectionDC">The detection dc value.</param>
        public void ConfigureTrapDetection(
            bool detectable,
            int detectionDC)
        {
            ValidateByteRange(
                detectionDC,
                "detectionDC");

            TrapDetectable = detectable;

            TrapDetectDC =
                (byte)detectionDC;
        }

        /// <summary>Configures trap disarming.</summary>
        /// <param name="disarmable">The disarmable value.</param>
        /// <param name="disarmDC">The disarm dc value.</param>
        public void ConfigureTrapDisarming(
            bool disarmable,
            int disarmDC)
        {
            ValidateByteRange(
                disarmDC,
                "disarmDC");

            TrapDisarmable = disarmable;

            DisarmDC =
                (byte)disarmDC;
        }

        /// <summary>Configures trap key.</summary>
        /// <param name="keyName">The key name value.</param>
        /// <param name="autoRemoveKey">The auto remove key value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Automatic key removal requires a key..</exception>
        public void ConfigureTrapKey(
            string keyName,
            bool autoRemoveKey)
        {
            string value =
                keyName ?? string.Empty;

            if (autoRemoveKey &&
                string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Automatic key removal requires a key.",
                    "keyName");
            }

            KeyName = value;

            AutoRemoveKey = autoRemoveKey;
        }

        /// <summary>Clears trap key.</summary>
        public void ClearTrapKey()
        {
            KeyName = string.Empty;

            AutoRemoveKey = false;
        }

        /// <summary>Resets trap settings.</summary>
        public void ResetTrapSettings()
        {
            TrapFlag = false;
            TrapDetectable = false;
            TrapDetectDC = 0;
            TrapDisarmable = false;
            DisarmDC = 0;
            TrapOneShot = false;
            TrapType = 0;

            ClearTrapKey();
        }

        /// <summary>Validates byte range.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateByteRange(
            int value,
            string parameterName)
        {
            if (value < byte.MinValue ||
                value > byte.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        #endregion

        #region Identity and Language System

        /// <summary>Sets trigger identity.</summary>
        /// <param name="templateResRef">The template res ref value.</param>
        /// <param name="tag">The tag value.</param>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid trigger resource reference..</exception>
        public void SetTriggerIdentity(
            string templateResRef,
            string tag,
            string name)
        {
            if (!IsValidResRef(
                templateResRef,
                false))
            {
                throw new ArgumentException(
                    "Invalid trigger resource reference.",
                    "templateResRef");
            }

            TemplateResRef = templateResRef;
            Tag = tag;
            LocalizedName = name;
        }

        /// <summary>Sets trigger name.</summary>
        /// <param name="name">The name value.</param>
        public void SetTriggerName(
            string name)
        {
            LocalizedName = name;
        }

        /// <summary>Sets trigger name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetTriggerName(
            string name,
            int languageID)
        {
            SetLanguageID(languageID);

            _nameModified = true;

            _values["LocalizedName"] =
                name ?? string.Empty;

            RaiseEvent(TriggerChanged);
        }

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

            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Apply or reset pending localized " +
                    "name changes before changing language.");
            }

            _nameLang = languageID;

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Resets language id.</summary>
        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Change Tracking System

        /// <summary>Performs the capture original values operation.</summary>
        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value);
            }

            _nameModified = false;
        }

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown trigger field..</exception>
        public bool IsFieldModified(
            string fieldName)
        {
            object currentValue;
            object originalValue;

            if (!_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                throw new ArgumentException(
                    "Unknown trigger field.",
                    "fieldName");
            }

            if (fieldName == "LocalizedName" &&
                _nameModified)
            {
                return true;
            }

            if (!_originalValues.TryGetValue(
                fieldName,
                out originalValue))
            {
                return true;
            }

            return !object.Equals(
                currentValue,
                originalValue);
        }

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetModifiedFields()
        {
            List<string> fields =
                new List<string>();

            foreach (string field in _values.Keys)
            {
                if (IsFieldModified(field))
                {
                    fields.Add(field);
                }
            }

            fields.Sort(
                StringComparer.Ordinal);

            return fields.ToArray();
        }

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown trigger field..</exception>
        public object GetOriginalFieldValue(
            string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                throw new ArgumentException(
                    "Unknown trigger field.",
                    "fieldName");
            }

            return value;
        }

        /// <summary>Resets field.</summary>
        /// <param name="fieldName">The field name value.</param>
        public void ResetField(
            string fieldName)
        {
            object value =
                GetOriginalFieldValue(
                    fieldName);

            if (fieldName == "LocalizedName")
            {
                _nameModified = false;
            }

            _values[fieldName] = value;

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            _values.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _originalValues)
            {
                _values.Add(
                    entry.Key,
                    entry.Value);
            }

            _nameModified = false;

            RaiseEvent(ChangesReset);
            RaiseEvent(TriggerChanged);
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
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(
            string resRef,
            bool allowEmpty)
        {
            if (string.IsNullOrEmpty(resRef))
            {
                return allowEmpty;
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

            if (!IsValidResRef(
                TemplateResRef,
                false))
            {
                errors.Add(
                    "TemplateResRef is invalid.");
            }

            if (!IsValidTriggerType(TypeID))
            {
                errors.Add(
                    "The trigger type is invalid.");
            }

            if (!IsFactionValid)
            {
                errors.Add(
                    "The selected faction does not exist " +
                    "in the loaded faction table.");
            }

            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                string script =
                    GetScript(scriptEvent);

                if (!IsValidResRef(
                    script,
                    true))
                {
                    errors.Add(
                        "Invalid script reference: " +
                        GetScriptFieldName(scriptEvent));
                }
            }

            if (IsTrapTrigger)
            {
                if (!IsValidTrapType(TrapType))
                {
                    errors.Add(
                        "The trap type is outside the " +
                        "supported game range.");
                }

                if (AutoRemoveKey &&
                    !HasKey)
                {
                    errors.Add(
                        "AutoRemoveKey requires a key name.");
                }
            }
            else
            {
                foreach (
                    string field
                    in GetTrapFieldNames())
                {
                    if (IsFieldModified(field))
                    {
                        errors.Add(
                            "Trap settings cannot be committed " +
                            "while the trigger type is not Trap: " +
                            field);
                    }
                }
            }

            return errors;
        }

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings</c>.</returns>
        public List<string> GetValidationWarnings()
        {
            List<string> warnings =
                new List<string>();

            if (!_factionsLoaded)
            {
                warnings.Add(
                    "No faction table has been loaded. " +
                    "Faction indices have not been verified.");
            }

            if (IsTrapTrigger &&
                IsKotor1)
            {
                warnings.Add(
                    "The original KotOR I trap-type maximum " +
                    "has not been supplied.");
            }

            if (IsTrapTrigger &&
                !TrapFlag)
            {
                warnings.Add(
                    "The trigger is configured as a trap, " +
                    "but TrapFlag is disabled.");
            }

            if (!IsTrapTrigger &&
                TrapFlag)
            {
                warnings.Add(
                    "An inactive trap flag remains stored " +
                    "in the underlying trigger resource.");
            }

            if (!HasTag)
            {
                warnings.Add(
                    "The trigger has no tag.");
            }

            return warnings;
        }

        /// <summary>Validates trigger.</summary>
        /// <returns>The value of <c>GetValidationErrors().Count == 0</c>.</returns>
        public bool ValidateTrigger()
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
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetValidationInformation()
        {
            StringBuilder information =
                new StringBuilder();

            List<string> errors =
                GetValidationErrors();

            List<string> warnings =
                GetValidationWarnings();

            information.AppendLine(
                "Errors: " + errors.Count);

            foreach (string error in errors)
            {
                information.AppendLine(
                    error);
            }

            information.AppendLine(
                "Warnings: " + warnings.Count);

            foreach (string warning in warnings)
            {
                information.AppendLine(
                    warning);
            }

            return information.ToString();
        }

        #endregion

        #region GFF Field System

        /// <summary>Gets trap field names.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string[] GetTrapFieldNames()
        {
            return new string[]
            {
                "TrapDetectable",
                "TrapDetectDC",
                "TrapDisarmable",
                "DisarmDC",
                "TrapFlag",
                "TrapOneShot",
                "TrapType",
                "KeyName",
                "AutoRemoveKey"
            };
        }

        /// <summary>Evaluates the HasGFFField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_utt.VerifyNodeExists( fieldName)</c>.</returns>
        public bool HasGFFField(
            string fieldName)
        {
            return _utt.VerifyNodeExists(
                fieldName);
        }

        /// <summary>Gets missing trap fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetMissingTrapFields()
        {
            List<string> fields =
                new List<string>();

            foreach (
                string field
                in GetTrapFieldNames())
            {
                if (!HasGFFField(field))
                {
                    fields.Add(field);
                }
            }

            return fields.ToArray();
        }

        /// <summary>Gets whether this object has complete trap fields.</summary>
        public bool HasCompleteTrapFields
        {
            get
            {
                return GetMissingTrapFields().Length == 0;
            }
        }

        /// <summary>Writes field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
        private void WriteField(
            string fieldName,
            int fieldType,
            object value)
        {
            if (!_utt.VerifyNodeExists(fieldName))
            {
                _utt.AddFieldToStruct(
                    string.Empty,
                    fieldName,
                    fieldType,
                    value);

                return;
            }

            _utt.SetNodeValue(
                fieldName,
                value);
        }

        /// <summary>Writes modified field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
        private void WriteModifiedField(
            string fieldName,
            int fieldType,
            object value)
        {
            if (IsFieldModified(fieldName) ||
                !_utt.VerifyNodeExists(fieldName))
            {
                WriteField(
                    fieldName,
                    fieldType,
                    value);
            }
        }

        /// <summary>Writes trap fields.</summary>
        private void WriteTrapFields()
        {
            WriteModifiedField(
                "TrapDetectable",
                0,
                (byte)(TrapDetectable ? 1 : 0));

            WriteModifiedField(
                "TrapDetectDC",
                0,
                TrapDetectDC);

            WriteModifiedField(
                "TrapDisarmable",
                0,
                (byte)(TrapDisarmable ? 1 : 0));

            WriteModifiedField(
                "DisarmDC",
                0,
                DisarmDC);

            WriteModifiedField(
                "TrapFlag",
                0,
                (byte)(TrapFlag ? 1 : 0));

            WriteModifiedField(
                "TrapOneShot",
                0,
                (byte)(TrapOneShot ? 1 : 0));

            WriteModifiedField(
                "TrapType",
                0,
                TrapType);

            WriteModifiedField(
                "KeyName",
                10,
                KeyName);

            WriteModifiedField(
                "AutoRemoveKey",
                0,
                (byte)(AutoRemoveKey ? 1 : 0));
        }

        #endregion

        #region GFF Synchronization System

        /// <summary>Sets gff node values.</summary>
        private void SetGFFNodeValues()
        {
            Validate();

            WriteModifiedField(
                "TemplateResRef",
                11,
                TemplateResRef);

            if (!_utt.VerifyNodeExists(
                "LocalizedName"))
            {
                _utt.AddFieldToStruct(
                    string.Empty,
                    "LocalizedName",
                    12,
                    new GFFExoLocString(
                        LocalizedName,
                        _nameLang));
            }
            else if (_nameModified)
            {
                _utt.SetCExoLocStringNodeValue(
                    "LocalizedName",
                    LocalizedName,
                    _nameLang);
            }

            WriteModifiedField(
                "Tag",
                10,
                Tag);

            WriteModifiedField(
                "Faction",
                4,
                Faction);

            WriteModifiedField(
                "Type",
                5,
                TypeID);

            WriteModifiedField(
                "Cursor",
                0,
                Cursor);

            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                WriteModifiedField(
                    GetScriptFieldName(scriptEvent),
                    11,
                    GetScript(scriptEvent));
            }

            if (IsTrapTrigger)
            {
                WriteTrapFields();
            }

            WriteModifiedField(
                "Comment",
                10,
                Comment);
        }

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
            RaiseEvent(TriggerChanged);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_utt</c>.</returns>
        public clsUTT BuildResource()
        {
            ApplyChanges();

            return _utt;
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

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Direct editing requires a file path..</exception>
        public void SetDirectEditMode(
            bool enabled)
        {
            if (enabled &&
                !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");
            }

            _isDirectEdit = enabled;

            RaiseEvent(TriggerChanged);
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(
                filePath);

            SetDirectEditMode(true);
        }

        /// <summary>Clears editing file path.</summary>
        public void ClearEditingFilePath()
        {
            _editingFilePath =
                string.Empty;

            _isDirectEdit = false;

            RaiseEvent(TriggerChanged);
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

            Save(
                _editingFilePath,
                true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(
            string filePath)
        {
            Save(
                filePath,
                true);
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
                    ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _utt.WriteFile(
                    temporaryPath,
                    clsUTT.ResourceSignature);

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

            RaiseEvent(TriggerSaved);
            RaiseEvent(TriggerChanged);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(
            string filePath)
        {
            Save(
                filePath,
                false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(
                filePath,
                overwrite);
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

            string outputPath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(
                outputPath,
                overwrite);

            return _editingFilePath;
        }

        /// <summary>Validates output path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>fullPath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: An output file path is required.; The output file must use the UTT extension..</exception>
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
                    "The output file must use the UTT extension.",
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
        /// <returns>The value of <c>&quot;Trigger Editor - KotOR &quot; + (IsKotor1 ? &quot;I&quot; : &quot;II&quot;)</c>.</returns>
        public string GetEditorTitle()
        {
            return "Trigger Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Trigger Editor - &quot; + (name ?? string.Empty)</c>.</returns>
        public string GetEditorTitle(
            string name)
        {
            return "Trigger Editor - " +
                (name ?? string.Empty);
        }

        /// <summary>Gets script information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetScriptInformation()
        {
            StringBuilder information =
                new StringBuilder();

            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                string script =
                    GetScript(scriptEvent);

                information.AppendLine(
                    GetScriptFieldName(scriptEvent) +
                    ": " +
                    (string.IsNullOrEmpty(script)
                        ? "(None)"
                        : script));
            }

            return information.ToString();
        }

        /// <summary>Gets trap information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetTrapInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Trap Trigger: " + IsTrapTrigger);

            information.AppendLine(
                "Trap Flag: " + TrapFlag);

            information.AppendLine(
                "Trap Type: " + TrapType);

            information.AppendLine(
                "Detectable: " + TrapDetectable);

            information.AppendLine(
                "Detection DC: " + TrapDetectDC);

            information.AppendLine(
                "Disarmable: " + TrapDisarmable);

            information.AppendLine(
                "Disarm DC: " + DisarmDC);

            information.AppendLine(
                "One Shot: " + TrapOneShot);

            information.AppendLine(
                "Key Name: " + KeyName);

            information.AppendLine(
                "Auto Remove Key: " + AutoRemoveKey);

            return information.ToString();
        }

        /// <summary>Gets faction information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetFactionInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Faction Table Loaded: " +
                HasFactionTable);

            information.AppendLine(
                "Faction Count: " +
                FactionCount);

            information.AppendLine(
                "Selected Faction: " +
                Faction);

            information.AppendLine(
                "Faction Name: " +
                FactionName);

            information.AppendLine(
                "Faction Valid: " +
                IsFactionValid);

            return information.ToString();
        }

        /// <summary>Gets trigger information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetTriggerInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Trigger Name: " + DisplayName);

            information.AppendLine(
                "Template ResRef: " + TemplateResRef);

            information.AppendLine(
                "Tag: " + Tag);

            information.AppendLine(
                "Type: " + Type);

            information.AppendLine(
                "Type ID: " + TypeID);

            information.AppendLine(
                "Cursor: " + Cursor);

            information.AppendLine(
                "Language ID: " + LanguageID);

            information.AppendLine(
                "Comment: " + Comment);

            information.AppendLine();

            information.Append(
                GetFactionInformation());

            information.AppendLine();

            information.Append(
                GetScriptInformation());

            if (IsTrapTrigger)
            {
                information.AppendLine();

                information.Append(
                    GetTrapInformation());
            }

            return information.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine(
                "Odyssey Trigger Editor");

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
                GetTriggerInformation());

            information.AppendLine();

            information.Append(
                GetValidationInformation());

            return information.ToString();
        }

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_utt.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _utt.ToString();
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