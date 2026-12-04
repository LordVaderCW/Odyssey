// Odyssey SDK: clsUTDEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Doors
{
    /// <summary>Provides utd editor functionality in the Odyssey.Classes.Systems.Editor.Doors namespace.</summary>
    public sealed class clsUTDEditor
    {
        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = "utd";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTD";

        /// <summary>Stores the kotor1.</summary>
        public const int Kotor1 = 0;
        /// <summary>Stores the kotor2.</summary>
        public const int Kotor2 = 1;
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;

        /// <summary>Stores the utd.</summary>
        private readonly clsUTD _utd;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;
        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;
        /// <summary>Stores the resource loader.</summary>
        private readonly Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the values.</summary>
        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.OrdinalIgnoreCase
            );

        /// <summary>Stores the original values.</summary>
        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.OrdinalIgnoreCase
            );

        /// <summary>Stores the table cache.</summary>
        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase
            );

        /// <summary>Stores the door types.</summary>
        private readonly List<string> _doorTypes =
            new List<string>();

        /// <summary>Stores the factions.</summary>
        private readonly List<string> _factions =
            new List<string>();

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;

        /// <summary>Stores the localized name.</summary>
        private string _localizedName;
        /// <summary>Stores the description.</summary>
        private string _description;

        /// <summary>Stores the original localized name.</summary>
        private string _originalLocalizedName;
        /// <summary>Stores the original description.</summary>
        private string _originalDescription;

        /// <summary>Stores the name language.</summary>
        private int _nameLanguage;
        /// <summary>Stores the description language.</summary>
        private int _descriptionLanguage;

        /// <summary>Stores the original name language.</summary>
        private int _originalNameLanguage;
        /// <summary>Stores the original description language.</summary>
        private int _originalDescriptionLanguage;

        /// <summary>Stores the script fields.</summary>
        private static readonly string[] ScriptFields =
        {
            "OnClick",
            "OnClosed",
            "OnDamaged",
            "OnDeath",
            "OnDisarm",
            "OnFailToOpen",
            "OnHeartbeat",
            "OnLock",
            "OnMeleeAttacked",
            "OnOpen",
            "OnSpellCastAt",
            "OnTrapTriggered",
            "OnUnlock",
            "OnUserDefined"
        };

        /// <summary>Notifies subscribers about the changed.</summary>
        public event EventHandler Changed;
        /// <summary>Notifies subscribers about the saved.</summary>
        public event EventHandler Saved;
        /// <summary>Notifies subscribers about the reloaded.</summary>
        public event EventHandler Reloaded;
        /// <summary>Notifies subscribers about the tables loaded.</summary>
        public event EventHandler TablesLoaded;

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="utd">The utd value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTDEditor(
            clsUTD utd,
            int kotorVersionIndex)
            : this(
                utd,
                kotorVersionIndex,
                null,
                null,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="utd">The utd value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTDEditor(
            clsUTD utd,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                utd,
                kotorVersionIndex,
                dialogTlk,
                null,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="utd">The utd value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        public clsUTDEditor(
            clsUTD utd,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            Func<string, byte[]> resourceLoader)
            : this(
                utd,
                kotorVersionIndex,
                dialogTlk,
                resourceLoader,
                false,
                string.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="utd">The utd value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingFilePath">The editing file path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: utd.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a valid file path..</exception>
        public clsUTDEditor(
            clsUTD utd,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            Func<string, byte[]> resourceLoader,
            bool isDirectEdit,
            string editingFilePath)
        {
            if (utd == null)
            {
                throw new ArgumentNullException("utd");
            }

            if (kotorVersionIndex != Kotor1 &&
                kotorVersionIndex != Kotor2)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex"
                );
            }

            if (isDirectEdit &&
                string.IsNullOrWhiteSpace(editingFilePath))
            {
                throw new ArgumentException(
                    "Direct editing requires a valid file path.",
                    "editingFilePath"
                );
            }

            _utd = utd;
            _kotorVersionIndex = kotorVersionIndex;
            _dialogTlk = dialogTlk;
            _resourceLoader = resourceLoader;
            _isDirectEdit = isDirectEdit;

            _editingFilePath =
                string.IsNullOrWhiteSpace(editingFilePath)
                ? string.Empty
                : Path.GetFullPath(editingFilePath);

            Setup();
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTDEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTD(filePath, kotorVersionIndex),
                kotorVersionIndex,
                null,
                null,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTDEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTD(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTDEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTDEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTD(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the utd.</summary>
        public clsUTD UTD
        {
            get { return _utd; }
        }

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _kotorVersionIndex == Kotor1; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _kotorVersionIndex == Kotor2; }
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

        /// <summary>Gets whether this object has resource loader.</summary>
        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        /// <summary>Gets whether the direct edit condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        /// <summary>Gets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        /// <summary>Gets whether this object has editing file path.</summary>
        public bool HasEditingFilePath
        {
            get
            {
                return !string.IsNullOrEmpty(
                    _editingFilePath
                );
            }
        }

        /// <summary>Gets the game name.</summary>
        public string GameName
        {
            get
            {
                return IsKotor1
                    ? "KotOR I"
                    : "KotOR II";
            }
        }

        #endregion

        #region General Properties

        /// <summary>Gets or sets the template res ref.</summary>
        public string TemplateResRef
        {
            get { return GetString("TemplateResRef"); }
            set { SetValue("TemplateResRef", value); }
        }

        /// <summary>Gets or sets the tag.</summary>
        public string Tag
        {
            get { return GetString("Tag"); }
            set { SetValue("Tag", value); }
        }

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName
        {
            get { return _localizedName; }

            set
            {
                string text = value ?? string.Empty;

                if (_localizedName == text)
                {
                    return;
                }

                _localizedName = text;
                RaiseChanged();
            }
        }

        /// <summary>Gets or sets the description.</summary>
        public string Description
        {
            get { return _description; }

            set
            {
                string text = NormalizeLineEndings(value);

                if (_description == text)
                {
                    return;
                }

                _description = text;
                RaiseChanged();
            }
        }

        /// <summary>Gets or sets the name language.</summary>
        public int NameLanguage
        {
            get { return _nameLanguage; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value"
                    );
                }

                if (_nameLanguage == value)
                {
                    return;
                }

                _nameLanguage = value;
                RaiseChanged();
            }
        }

        /// <summary>Gets or sets the description language.</summary>
        public int DescriptionLanguage
        {
            get { return _descriptionLanguage; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "value"
                    );
                }

                if (_descriptionLanguage == value)
                {
                    return;
                }

                _descriptionLanguage = value;
                RaiseChanged();
            }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get { return GetString("Comment"); }
            set { SetValue("Comment", value); }
        }

        #endregion

        #region Appearance Properties

        /// <summary>Gets or sets the generic type.</summary>
        public int GenericType
        {
            get { return GetInteger("GenericType"); }
            set { SetValue("GenericType", value); }
        }

        /// <summary>Gets or sets the door type.</summary>
        public int DoorType
        {
            get { return GenericType; }
            set { GenericType = value; }
        }

        /// <summary>Gets or sets the faction.</summary>
        public int Faction
        {
            get { return GetInteger("Faction"); }
            set { SetValue("Faction", value); }
        }

        /// <summary>Gets or sets the is static.</summary>
        public bool IsStatic
        {
            get { return GetBoolean("Static"); }
            set { SetValue("Static", value); }
        }

        /// <summary>Gets or sets the animation state.</summary>
        public int AnimationState
        {
            get { return GetInteger("AnimationState"); }
            set { SetValue("AnimationState", value); }
        }

        /// <summary>Gets the door type name.</summary>
        public string DoorTypeName
        {
            get
            {
                return GetOptionName(
                    _doorTypes,
                    GenericType
                );
            }
        }

        /// <summary>Gets the faction name.</summary>
        public string FactionName
        {
            get
            {
                return GetOptionName(
                    _factions,
                    Faction
                );
            }
        }

        /// <summary>Gets the door types.</summary>
        public ReadOnlyCollection<string> DoorTypes
        {
            get { return _doorTypes.AsReadOnly(); }
        }

        /// <summary>Gets the factions.</summary>
        public ReadOnlyCollection<string> Factions
        {
            get { return _factions.AsReadOnly(); }
        }

        /// <summary>Gets the door type count.</summary>
        public int DoorTypeCount
        {
            get { return _doorTypes.Count; }
        }

        /// <summary>Gets the faction count.</summary>
        public int FactionCount
        {
            get { return _factions.Count; }
        }

        /// <summary>Gets whether this object has door types.</summary>
        public bool HasDoorTypes
        {
            get { return _doorTypes.Count > 0; }
        }

        /// <summary>Gets whether this object has factions.</summary>
        public bool HasFactions
        {
            get { return _factions.Count > 0; }
        }

        #endregion

        #region Durability Properties

        /// <summary>Gets or sets the hardness.</summary>
        public int Hardness
        {
            get { return GetInteger("Hardness"); }
            set { SetValue("Hardness", value); }
        }

        /// <summary>Gets or sets the hit points.</summary>
        public int HitPoints
        {
            get { return GetInteger("HP"); }
            set { SetValue("HP", value); }
        }

        /// <summary>Gets or sets the hp.</summary>
        public int HP
        {
            get { return HitPoints; }
            set { HitPoints = value; }
        }

        /// <summary>Gets or sets the fortitude.</summary>
        public int Fortitude
        {
            get { return GetInteger("Fort"); }
            set { SetValue("Fort", value); }
        }

        /// <summary>Gets or sets the reflex.</summary>
        public int Reflex
        {
            get { return GetInteger("Ref"); }
            set { SetValue("Ref", value); }
        }

        /// <summary>Gets or sets the will.</summary>
        public int Will
        {
            get { return GetInteger("Will"); }
            set { SetValue("Will", value); }
        }

        #endregion

        #region Locking Properties

        /// <summary>Gets or sets the locked.</summary>
        public bool Locked
        {
            get { return GetBoolean("Locked"); }
            set { SetValue("Locked", value); }
        }

        /// <summary>Gets or sets the lockable.</summary>
        public bool Lockable
        {
            get { return GetBoolean("Lockable"); }
            set { SetValue("Lockable", value); }
        }

        /// <summary>Gets or sets the auto remove key.</summary>
        public bool AutoRemoveKey
        {
            get { return GetBoolean("AutoRemoveKey"); }
            set { SetValue("AutoRemoveKey", value); }
        }

        /// <summary>Gets or sets the key required.</summary>
        public bool KeyRequired
        {
            get { return GetBoolean("KeyRequired"); }
            set { SetValue("KeyRequired", value); }
        }

        /// <summary>Gets or sets the key name.</summary>
        public string KeyName
        {
            get { return GetString("KeyName"); }
            set { SetValue("KeyName", value); }
        }

        /// <summary>Gets or sets the open lock dc.</summary>
        public int OpenLockDC
        {
            get { return GetInteger("OpenLockDC"); }
            set { SetValue("OpenLockDC", value); }
        }

        /// <summary>Gets or sets the close lock dc.</summary>
        public int CloseLockDC
        {
            get { return GetInteger("CloseLockDC"); }
            set { SetValue("CloseLockDC", value); }
        }

        /// <summary>Gets whether this object has key.</summary>
        public bool HasKey
        {
            get
            {
                return !string.IsNullOrWhiteSpace(KeyName);
            }
        }

        /// <summary>Gets whether this object has locking configuration.</summary>
        public bool HasLockingConfiguration
        {
            get { return Locked || Lockable; }
        }

        /// <summary>Gets the can configure open lock.</summary>
        public bool CanConfigureOpenLock
        {
            get { return Locked || Lockable; }
        }

        /// <summary>Gets the can configure close lock.</summary>
        public bool CanConfigureCloseLock
        {
            get { return Lockable; }
        }

        /// <summary>Gets the can configure key.</summary>
        public bool CanConfigureKey
        {
            get { return Locked || Lockable; }
        }

        #endregion

        #region KotOR II Properties

        /// <summary>Gets the supports open state.</summary>
        public bool SupportsOpenState
        {
            get { return IsKotor2; }
        }

        /// <summary>Gets the supports not blastable.</summary>
        public bool SupportsNotBlastable
        {
            get { return IsKotor2; }
        }

        /// <summary>Gets or sets the open state.</summary>
        public DoorOpenState OpenState
        {
            get
            {
                EnsureKotor2();

                return (DoorOpenState)GetInteger(
                    "OpenState"
                );
            }

            set
            {
                EnsureKotor2();

                if (!Enum.IsDefined(
                    typeof(DoorOpenState),
                    value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value"
                    );
                }

                SetValue("OpenState", (int)value);
            }
        }

        /// <summary>Gets or sets the not blastable.</summary>
        public bool NotBlastable
        {
            get
            {
                EnsureKotor2();
                return GetBoolean("NotBlastable");
            }

            set
            {
                EnsureKotor2();
                SetValue("NotBlastable", value);
            }
        }

        /// <summary>Gets whether the open condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsOpen
        {
            get
            {
                return IsKotor2 &&
                       OpenState == DoorOpenState.Open;
            }
        }

        /// <summary>Gets whether the blastable condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsBlastable
        {
            get
            {
                return !IsKotor2 || !NotBlastable;
            }
        }

        #endregion

        #region Conversation Properties

        /// <summary>Gets or sets the conversation.</summary>
        public string Conversation
        {
            get { return GetString("Conversation"); }
            set { SetValue("Conversation", value); }
        }

        /// <summary>Gets or sets the interruptable.</summary>
        public bool Interruptable
        {
            get { return GetBoolean("Interruptable"); }
            set { SetValue("Interruptable", value); }
        }

        /// <summary>Gets or sets the not interruptable.</summary>
        public bool NotInterruptable
        {
            get { return !Interruptable; }
            set { Interruptable = !value; }
        }

        /// <summary>Gets whether this object has conversation.</summary>
        public bool HasConversation
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Conversation
                );
            }
        }

        #endregion

        #region Script Properties

        /// <summary>Gets or sets the on click.</summary>
        public string OnClick
        {
            get { return GetScript(DoorScriptEvent.OnClick); }
            set { SetScript(DoorScriptEvent.OnClick, value); }
        }

        /// <summary>Gets or sets the on closed.</summary>
        public string OnClosed
        {
            get { return GetScript(DoorScriptEvent.OnClosed); }
            set { SetScript(DoorScriptEvent.OnClosed, value); }
        }

        /// <summary>Gets or sets the on damaged.</summary>
        public string OnDamaged
        {
            get { return GetScript(DoorScriptEvent.OnDamaged); }
            set { SetScript(DoorScriptEvent.OnDamaged, value); }
        }

        /// <summary>Gets or sets the on death.</summary>
        public string OnDeath
        {
            get { return GetScript(DoorScriptEvent.OnDeath); }
            set { SetScript(DoorScriptEvent.OnDeath, value); }
        }

        /// <summary>Gets or sets the on disarm.</summary>
        public string OnDisarm
        {
            get { return GetScript(DoorScriptEvent.OnDisarm); }
            set { SetScript(DoorScriptEvent.OnDisarm, value); }
        }

        /// <summary>Gets or sets the on fail to open.</summary>
        public string OnFailToOpen
        {
            get { return GetScript(DoorScriptEvent.OnFailToOpen); }
            set { SetScript(DoorScriptEvent.OnFailToOpen, value); }
        }

        /// <summary>Gets or sets the on heartbeat.</summary>
        public string OnHeartbeat
        {
            get { return GetScript(DoorScriptEvent.OnHeartbeat); }
            set { SetScript(DoorScriptEvent.OnHeartbeat, value); }
        }

        /// <summary>Gets or sets the on lock.</summary>
        public string OnLock
        {
            get { return GetScript(DoorScriptEvent.OnLock); }
            set { SetScript(DoorScriptEvent.OnLock, value); }
        }

        /// <summary>Gets or sets the on melee attacked.</summary>
        public string OnMeleeAttacked
        {
            get { return GetScript(DoorScriptEvent.OnMeleeAttacked); }
            set { SetScript(DoorScriptEvent.OnMeleeAttacked, value); }
        }

        /// <summary>Gets or sets the on open.</summary>
        public string OnOpen
        {
            get { return GetScript(DoorScriptEvent.OnOpen); }
            set { SetScript(DoorScriptEvent.OnOpen, value); }
        }

        /// <summary>Gets or sets the on spell cast at.</summary>
        public string OnSpellCastAt
        {
            get { return GetScript(DoorScriptEvent.OnSpellCastAt); }
            set { SetScript(DoorScriptEvent.OnSpellCastAt, value); }
        }

        /// <summary>Gets or sets the on trap triggered.</summary>
        public string OnTrapTriggered
        {
            get { return GetScript(DoorScriptEvent.OnTrapTriggered); }
            set { SetScript(DoorScriptEvent.OnTrapTriggered, value); }
        }

        /// <summary>Gets or sets the on unlock.</summary>
        public string OnUnlock
        {
            get { return GetScript(DoorScriptEvent.OnUnlock); }
            set { SetScript(DoorScriptEvent.OnUnlock, value); }
        }

        /// <summary>Gets or sets the on user defined.</summary>
        public string OnUserDefined
        {
            get { return GetScript(DoorScriptEvent.OnUserDefined); }
            set { SetScript(DoorScriptEvent.OnUserDefined, value); }
        }

        /// <summary>Gets the assigned script count.</summary>
        public int AssignedScriptCount
        {
            get
            {
                int count = 0;

                foreach (string field in ScriptFields)
                {
                    if (!string.IsNullOrWhiteSpace(
                        GetString(field)))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets whether this object has scripts.</summary>
        public bool HasScripts
        {
            get { return AssignedScriptCount > 0; }
        }

        #endregion

        #region Change Tracking

        /// <summary>Gets whether the modified condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsModified
        {
            get
            {
                if (_localizedName != _originalLocalizedName ||
                    _description != _originalDescription ||
                    _nameLanguage != _originalNameLanguage ||
                    _descriptionLanguage !=
                        _originalDescriptionLanguage)
                {
                    return true;
                }

                foreach (
                    KeyValuePair<string, object> entry
                    in _values)
                {
                    if (IsFieldModified(entry.Key))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsFieldModified(string fieldName)
        {
            object current;
            object original;

            bool hasCurrent = _values.TryGetValue(
                fieldName,
                out current
            );

            bool hasOriginal = _originalValues.TryGetValue(
                fieldName,
                out original
            );

            if (hasCurrent != hasOriginal)
            {
                return true;
            }

            return !object.Equals(current, original);
        }

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetModifiedFields()
        {
            List<string> fields = new List<string>();

            foreach (string field in _values.Keys)
            {
                if (IsFieldModified(field))
                {
                    fields.Add(field);
                }
            }

            if (_localizedName != _originalLocalizedName ||
                _nameLanguage != _originalNameLanguage)
            {
                fields.Add("LocName");
            }

            if (_description != _originalDescription ||
                _descriptionLanguage !=
                    _originalDescriptionLanguage)
            {
                fields.Add("Description");
            }

            fields.Sort(StringComparer.OrdinalIgnoreCase);

            return fields.ToArray();
        }

        /// <summary>Performs the accept changes operation.</summary>
        public void AcceptChanges()
        {
            _originalValues.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value
                );
            }

            _originalLocalizedName = _localizedName;
            _originalDescription = _description;

            _originalNameLanguage = _nameLanguage;
            _originalDescriptionLanguage =
                _descriptionLanguage;
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            _values.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _originalValues)
            {
                _values.Add(entry.Key, entry.Value);
            }

            _localizedName = _originalLocalizedName;
            _description = _originalDescription;

            _nameLanguage = _originalNameLanguage;
            _descriptionLanguage =
                _originalDescriptionLanguage;

            RaiseChanged();
        }

        #endregion

        #region Initialization

        /// <summary>Performs the setup operation.</summary>
        public void Setup()
        {
            LoadResourceValues();

            if (HasResourceLoader)
            {
                BuildDoorTypesAndFactions();
            }

            AcceptChanges();
        }

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            LoadResourceValues();
            AcceptChanges();

            EventHandler handler = Reloaded;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Loads resource values.</summary>
        private void LoadResourceValues()
        {
            _values.Clear();

            LoadString("TemplateResRef");
            LoadString("Tag");
            LoadString("Comment");

            LoadInteger("GenericType");
            LoadInteger("Faction");
            LoadInteger("AnimationState");

            LoadInteger("Hardness");
            LoadInteger("HP");
            LoadInteger("Fort");
            LoadInteger("Ref");
            LoadInteger("Will");

            LoadBoolean("Static");
            LoadBoolean("Locked");
            LoadBoolean("Lockable");
            LoadBoolean("AutoRemoveKey");
            LoadBoolean("KeyRequired");

            LoadString("KeyName");

            LoadInteger("OpenLockDC");
            LoadInteger("CloseLockDC");

            LoadString("Conversation");
            LoadBoolean("Interruptable");

            if (IsKotor2)
            {
                LoadInteger("OpenState");
                LoadBoolean("NotBlastable");
            }

            foreach (string field in ScriptFields)
            {
                LoadString(field);
            }

            _localizedName = ReadLocalizedString(
                "LocName"
            );

            _description = NormalizeLineEndings(
                ReadLocalizedString("Description")
            );

            _nameLanguage = ReadLanguageID("LocName");

            _descriptionLanguage = ReadLanguageID(
                "Description"
            );
        }

        #endregion

        #region 2DA Resource Management

        /// <summary>Gets the cached table count.</summary>
        public int CachedTableCount
        {
            get { return _tableCache.Count; }
        }

        /// <summary>Reads cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No 2DA resource loader has been configured..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The requested 2DA resource was not found..</exception>
        public cls2DA ReadCls2DA(string tableName)
        {
            if (_resourceLoader == null)
            {
                throw new InvalidOperationException(
                    "No 2DA resource loader has been configured."
                );
            }

            string normalizedName =
                NormalizeTableName(tableName);

            byte[] data = _resourceLoader(
                normalizedName
            );

            if (data == null || data.Length == 0)
            {
                throw new FileNotFoundException(
                    "The requested 2DA resource was not found.",
                    normalizedName + ".2da"
                );
            }

            return new cls2DA(data);
        }

        /// <summary>Gets cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>table</c>.</returns>
        public cls2DA GetCls2DA(string tableName)
        {
            string normalizedName =
                NormalizeTableName(tableName);

            cls2DA table;

            if (!_tableCache.TryGetValue(
                normalizedName,
                out table))
            {
                table = ReadCls2DA(normalizedName);

                _tableCache.Add(
                    normalizedName,
                    table
                );
            }

            return table;
        }

        /// <summary>Evaluates the IsTableCached predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>_tableCache.ContainsKey( NormalizeTableName(tableName) )</c>.</returns>
        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName)
            );
        }

        /// <summary>Gets cached table names.</summary>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
        public string[] GetCachedTableNames()
        {
            List<string> names = new List<string>(
                _tableCache.Keys
            );

            names.Sort(
                StringComparer.OrdinalIgnoreCase
            );

            return names.ToArray();
        }

        /// <summary>Clears table cache.</summary>
        public void ClearTableCache()
        {
            _tableCache.Clear();
        }

        /// <summary>Performs the reload2 d as operation.</summary>
        public void Reload2DAs()
        {
            ClearTableCache();
            BuildDoorTypesAndFactions();
        }

        /// <summary>Builds door types and factions.</summary>
        public void BuildDoorTypesAndFactions()
        {
            List<string> doorTypes = ReadTableOptions(
                GetCls2DA("genericdoors"),
                "label"
            );

            List<string> factions = ReadTableOptions(
                GetCls2DA("repute"),
                "label"
            );

            _doorTypes.Clear();
            _doorTypes.AddRange(doorTypes);

            _factions.Clear();
            _factions.AddRange(factions);

            EventHandler handler = TablesLoaded;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Reads table options.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        private static List<string> ReadTableOptions(
            cls2DA table,
            string columnName)
        {
            List<string> result =
                new List<string>();

            for (int i = 0; i < table.RowCount; i++)
            {
                string value = Convert.ToString(
                    table.GetIndiceData(i, columnName),
                    CultureInfo.InvariantCulture
                );

                result.Add(value ?? string.Empty);
            }

            return result;
        }

        /// <summary>Normalizes table name.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>name.ToLowerInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A valid 2DA resource name is required.; Invalid 2DA resource name..</exception>
        public static string NormalizeTableName(
            string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
            {
                throw new ArgumentException(
                    "A valid 2DA resource name is required.",
                    "tableName"
                );
            }

            string name = tableName.Trim();

            if (name.EndsWith(
                ".2da",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(
                    0,
                    name.Length - 4
                );
            }

            if (name.Length == 0 ||
                name.IndexOf('/') >= 0 ||
                name.IndexOf('\\') >= 0 ||
                name.IndexOf('.') >= 0 ||
                name.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "Invalid 2DA resource name.",
                    "tableName"
                );
            }

            return name.ToLowerInvariant();
        }

        #endregion

        #region Door Type Management

        /// <summary>Evaluates the IsValidDoorType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; _doorTypes.Count</c>.</returns>
        public bool IsValidDoorType(int index)
        {
            return index >= 0 &&
                   index < _doorTypes.Count;
        }

        /// <summary>Gets door type name.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetOptionName( _doorTypes, index )</c>.</returns>
        public string GetDoorTypeName(int index)
        {
            return GetOptionName(
                _doorTypes,
                index
            );
        }

        /// <summary>Selects door type.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void SelectDoorType(int index)
        {
            if (!IsValidDoorType(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index"
                );
            }

            GenericType = index;
        }

        /// <summary>Selects door type.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The requested door type was not found..</exception>
        public void SelectDoorType(string name)
        {
            int index = FindOption(
                _doorTypes,
                name
            );

            if (index < 0)
            {
                throw new ArgumentException(
                    "The requested door type was not found.",
                    "name"
                );
            }

            GenericType = index;
        }

        /// <summary>Performs the search door types operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>SearchOptions( _doorTypes, searchText )</c>.</returns>
        public string[] SearchDoorTypes(string searchText)
        {
            return SearchOptions(
                _doorTypes,
                searchText
            );
        }

        #endregion

        #region Faction Management

        /// <summary>Evaluates the IsValidFaction predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; _factions.Count</c>.</returns>
        public bool IsValidFaction(int index)
        {
            return index >= 0 &&
                   index < _factions.Count;
        }

        /// <summary>Gets faction name.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetOptionName( _factions, index )</c>.</returns>
        public string GetFactionName(int index)
        {
            return GetOptionName(
                _factions,
                index
            );
        }

        /// <summary>Selects faction.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void SelectFaction(int index)
        {
            if (!IsValidFaction(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index"
                );
            }

            Faction = index;
        }

        /// <summary>Selects faction.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The requested faction was not found..</exception>
        public void SelectFaction(string name)
        {
            int index = FindOption(
                _factions,
                name
            );

            if (index < 0)
            {
                throw new ArgumentException(
                    "The requested faction was not found.",
                    "name"
                );
            }

            Faction = index;
        }

        /// <summary>Performs the search factions operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>SearchOptions( _factions, searchText )</c>.</returns>
        public string[] SearchFactions(string searchText)
        {
            return SearchOptions(
                _factions,
                searchText
            );
        }

        #endregion

        #region Door Configuration

        /// <summary>Configures durability.</summary>
        /// <param name="hitPoints">The hit points value.</param>
        /// <param name="hardness">The hardness value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: hitPoints; hardness.</exception>
        public void ConfigureDurability(
            int hitPoints,
            int hardness)
        {
            if (hitPoints < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "hitPoints"
                );
            }

            if (hardness < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "hardness"
                );
            }

            HitPoints = hitPoints;
            Hardness = hardness;
        }

        /// <summary>Configures saving throws.</summary>
        /// <param name="fortitude">The fortitude value.</param>
        /// <param name="reflex">The reflex value.</param>
        /// <param name="will">The will value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Saving throws cannot be negative..</exception>
        public void ConfigureSavingThrows(
            int fortitude,
            int reflex,
            int will)
        {
            if (fortitude < 0 ||
                reflex < 0 ||
                will < 0)
            {
                throw new ArgumentException(
                    "Saving throws cannot be negative."
                );
            }

            Fortitude = fortitude;
            Reflex = reflex;
            Will = will;
        }

        /// <summary>Configures lock.</summary>
        /// <param name="locked">The locked value.</param>
        /// <param name="lockable">The lockable value.</param>
        /// <param name="openLockDC">The open lock dc value.</param>
        /// <param name="closeLockDC">The close lock dc value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Lock difficulty cannot be negative..</exception>
        public void ConfigureLock(
            bool locked,
            bool lockable,
            int openLockDC,
            int closeLockDC)
        {
            if (openLockDC < 0 ||
                closeLockDC < 0)
            {
                throw new ArgumentException(
                    "Lock difficulty cannot be negative."
                );
            }

            Locked = locked;
            Lockable = lockable;

            OpenLockDC = openLockDC;
            CloseLockDC = closeLockDC;
        }

        /// <summary>Configures key.</summary>
        /// <param name="keyName">The key name value.</param>
        /// <param name="keyRequired">The key required value.</param>
        /// <param name="autoRemoveKey">The auto remove key value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A required key must have a valid tag..</exception>
        public void ConfigureKey(
            string keyName,
            bool keyRequired,
            bool autoRemoveKey)
        {
            if (keyRequired &&
                string.IsNullOrWhiteSpace(keyName))
            {
                throw new ArgumentException(
                    "A required key must have a valid tag.",
                    "keyName"
                );
            }

            KeyName = keyName;
            KeyRequired = keyRequired;
            AutoRemoveKey = autoRemoveKey;
        }

        /// <summary>Clears key.</summary>
        public void ClearKey()
        {
            KeyName = string.Empty;
            KeyRequired = false;
            AutoRemoveKey = false;
        }

        /// <summary>Performs the lock door operation.</summary>
        public void LockDoor()
        {
            Locked = true;
        }

        /// <summary>Performs the unlock door operation.</summary>
        public void UnlockDoor()
        {
            Locked = false;
        }

        /// <summary>Performs the disable locking operation.</summary>
        public void DisableLocking()
        {
            Locked = false;
            Lockable = false;

            OpenLockDC = 0;
            CloseLockDC = 0;

            ClearKey();
        }

        /// <summary>Opens door.</summary>
        public void OpenDoor()
        {
            EnsureKotor2();
            OpenState = DoorOpenState.Open;
        }

        /// <summary>Closes door.</summary>
        public void CloseDoor()
        {
            EnsureKotor2();
            OpenState = DoorOpenState.Closed;
        }

        /// <summary>Configures conversation.</summary>
        /// <param name="conversation">The conversation value.</param>
        /// <param name="interruptable">The interruptable value.</param>
        public void ConfigureConversation(
            string conversation,
            bool interruptable)
        {
            Conversation = NormalizeResRef(
                conversation,
                ".dlg"
            );

            Interruptable = interruptable;
        }

        /// <summary>Clears conversation.</summary>
        public void ClearConversation()
        {
            Conversation = string.Empty;
        }

        #endregion

        #region Script Management

        /// <summary>Gets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>GetString( GetScriptFieldName(scriptEvent) )</c>.</returns>
        public string GetScript(DoorScriptEvent scriptEvent)
        {
            return GetString(
                GetScriptFieldName(scriptEvent)
            );
        }

        /// <summary>Sets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="scriptResRef">The resource reference (ResRef), without a directory or file extension.</param>
        public void SetScript(
            DoorScriptEvent scriptEvent,
            string scriptResRef)
        {
            string fieldName = GetScriptFieldName(
                scriptEvent
            );

            string normalized = NormalizeResRef(
                scriptResRef,
                ".nss",
                ".ncs"
            );

            SetValue(fieldName, normalized);
        }

        /// <summary>Evaluates the HasScript predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>!string.IsNullOrWhiteSpace( GetScript(scriptEvent) )</c>.</returns>
        public bool HasScript(DoorScriptEvent scriptEvent)
        {
            return !string.IsNullOrWhiteSpace(
                GetScript(scriptEvent)
            );
        }

        /// <summary>Clears script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        public void ClearScript(
            DoorScriptEvent scriptEvent)
        {
            SetScript(
                scriptEvent,
                string.Empty
            );
        }

        /// <summary>Clears scripts.</summary>
        public void ClearScripts()
        {
            foreach (string field in ScriptFields)
            {
                SetValue(field, string.Empty);
            }
        }

        /// <summary>Gets scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<DoorScriptEvent, string>
            GetScripts()
        {
            Dictionary<DoorScriptEvent, string> scripts =
                new Dictionary<DoorScriptEvent, string>();

            foreach (
                DoorScriptEvent scriptEvent
                in Enum.GetValues(typeof(DoorScriptEvent)))
            {
                scripts.Add(
                    scriptEvent,
                    GetScript(scriptEvent)
                );
            }

            return scripts;
        }

        /// <summary>Gets assigned scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<DoorScriptEvent, string>
            GetAssignedScripts()
        {
            Dictionary<DoorScriptEvent, string> scripts =
                new Dictionary<DoorScriptEvent, string>();

            foreach (
                DoorScriptEvent scriptEvent
                in Enum.GetValues(typeof(DoorScriptEvent)))
            {
                string script = GetScript(scriptEvent);

                if (!string.IsNullOrWhiteSpace(script))
                {
                    scripts.Add(scriptEvent, script);
                }
            }

            return scripts;
        }

        /// <summary>Gets script field name.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>ScriptFields[(int)scriptEvent]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: scriptEvent.</exception>
        public static string GetScriptFieldName(
            DoorScriptEvent scriptEvent)
        {
            if (!Enum.IsDefined(
                typeof(DoorScriptEvent),
                scriptEvent))
            {
                throw new ArgumentOutOfRangeException(
                    "scriptEvent"
                );
            }

            return ScriptFields[(int)scriptEvent];
        }

        /// <summary>Gets script events.</summary>
        /// <returns>The value of <c>(DoorScriptEvent[])Enum.GetValues( typeof(DoorScriptEvent) )</c>.</returns>
        public static DoorScriptEvent[] GetScriptEvents()
        {
            return (DoorScriptEvent[])Enum.GetValues(
                typeof(DoorScriptEvent)
            );
        }

        #endregion

        #region Localized String Management

        /// <summary>Sets localized name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetLocalizedName(
            string name,
            int languageID)
        {
            NameLanguage = languageID;
            LocalizedName = name;
        }

        /// <summary>Sets description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetDescription(
            string description,
            int languageID)
        {
            DescriptionLanguage = languageID;
            Description = description;
        }

        /// <summary>Reads localized string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadLocalizedString(
            string fieldName)
        {
            GFFExoLocString localized =
                _utd.GetNodeValue(fieldName)
                as GFFExoLocString;

            if (localized == null)
            {
                return string.Empty;
            }

            if (localized.StringRef != -1 &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    localized.StringRef
                ) ?? string.Empty;
            }

            if (localized.StringCount > 0 &&
                localized.subStringArr != null &&
                localized.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    (GFFExoLocSubString)
                    localized.subStringArr[0];

                return substring.value ?? string.Empty;
            }

            return string.Empty;
        }

        /// <summary>Reads language id.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int ReadLanguageID(string fieldName)
        {
            GFFExoLocString localized =
                _utd.GetNodeValue(fieldName)
                as GFFExoLocString;

            if (localized == null ||
                localized.StringCount == 0 ||
                localized.subStringArr == null ||
                localized.subStringArr.Length == 0)
            {
                return 0;
            }

            GFFExoLocSubString substring =
                (GFFExoLocSubString)
                localized.subStringArr[0];

            return Math.Max(0, substring.StringID);
        }

        /// <summary>Writes localized string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="text">The text value.</param>
        /// <param name="languageID">The language id value.</param>
        private void WriteLocalizedString(
            string fieldName,
            string text,
            int languageID)
        {
            if (!_utd.VerifyNodeExists(fieldName))
            {
                _utd.AddFieldToStruct(
                    string.Empty,
                    fieldName,
                    12,
                    new GFFExoLocString(
                        text ?? string.Empty,
                        languageID
                    )
                );

                return;
            }

            _utd.SetCExoLocStringNodeValue(
                fieldName,
                text ?? string.Empty,
                languageID
            );
        }

        #endregion

        #region Validation

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (!IsValidResRef(
                TemplateResRef,
                false))
            {
                errors.Add(
                    "TemplateResRef is invalid."
                );
            }

            if (!IsValidResRef(
                Conversation,
                true))
            {
                errors.Add(
                    "Conversation resource reference is invalid."
                );
            }

            if (GenericType < 0)
            {
                errors.Add(
                    "Door type cannot be negative."
                );
            }
            else if (HasDoorTypes &&
                     !IsValidDoorType(GenericType))
            {
                errors.Add(
                    "Door type exceeds the genericdoors.2da row count."
                );
            }

            if (Faction < 0)
            {
                errors.Add(
                    "Faction cannot be negative."
                );
            }
            else if (HasFactions &&
                     !IsValidFaction(Faction))
            {
                errors.Add(
                    "Faction exceeds the repute.2da row count."
                );
            }

            ValidateNonNegative(
                errors,
                "Hardness",
                Hardness
            );

            ValidateNonNegative(
                errors,
                "HitPoints",
                HitPoints
            );

            ValidateNonNegative(
                errors,
                "Fortitude",
                Fortitude
            );

            ValidateNonNegative(
                errors,
                "Reflex",
                Reflex
            );

            ValidateNonNegative(
                errors,
                "Will",
                Will
            );

            ValidateNonNegative(
                errors,
                "OpenLockDC",
                OpenLockDC
            );

            ValidateNonNegative(
                errors,
                "CloseLockDC",
                CloseLockDC
            );

            ValidateNonNegative(
                errors,
                "AnimationState",
                AnimationState
            );

            if (KeyRequired && !HasKey)
            {
                errors.Add(
                    "A key is required but no key tag is assigned."
                );
            }

            if (IsKotor2 &&
                !Enum.IsDefined(
                    typeof(DoorOpenState),
                    OpenState))
            {
                errors.Add(
                    "The KotOR II door open state is invalid."
                );
            }

            foreach (string field in ScriptFields)
            {
                if (!IsValidResRef(
                    GetString(field),
                    true))
                {
                    errors.Add(
                        field +
                        " contains an invalid script reference."
                    );
                }
            }

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                if (!IsFieldModified(entry.Key))
                {
                    continue;
                }

                if (!_utd.VerifyNodeExists(entry.Key))
                {
                    if (!string.Equals(
                        entry.Key,
                        "Static",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        errors.Add(
                            "The UTD resource does not contain field: " +
                            entry.Key
                        );
                    }

                    continue;
                }

                object original = _utd.GetNodeValue(
                    entry.Key
                );

                try
                {
                    ConvertToExistingType(
                        entry.Value,
                        original
                    );
                }
                catch (OverflowException)
                {
                    errors.Add(
                        entry.Key +
                        " exceeds its GFF numeric range."
                    );
                }
                catch (FormatException)
                {
                    errors.Add(
                        entry.Key +
                        " contains an invalid value."
                    );
                }
                catch (InvalidCastException)
                {
                    errors.Add(
                        entry.Key +
                        " has an incompatible value type."
                    );
                }
            }

            return errors.ToArray();
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidDataException(
                    string.Join(
                        Environment.NewLine,
                        errors
                    )
                );
            }
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetValidationInformation()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length == 0)
            {
                return "The UTD resource is valid.";
            }

            return string.Join(
                Environment.NewLine,
                errors
            );
        }

        /// <summary>Validates non negative.</summary>
        /// <param name="errors">The errors value.</param>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private static void ValidateNonNegative(
            List<string> errors,
            string fieldName,
            int value)
        {
            if (value < 0)
            {
                errors.Add(
                    fieldName +
                    " cannot be negative."
                );
            }
        }

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(
            string value,
            bool allowEmpty)
        {
            if (string.IsNullOrEmpty(value))
            {
                return allowEmpty;
            }

            if (value.Length > MaximumResRefLength)
            {
                return false;
            }

            foreach (char character in value)
            {
                bool valid =
                    (character >= 'a' &&
                     character <= 'z') ||
                    (character >= 'A' &&
                     character <= 'Z') ||
                    (character >= '0' &&
                     character <= '9') ||
                    character == '_' ||
                    character == '-';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region GFF Synchronization

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            Validate();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                if (!IsFieldModified(entry.Key))
                {
                    continue;
                }

                if (_utd.VerifyNodeExists(entry.Key))
                {
                    object original = _utd.GetNodeValue(
                        entry.Key
                    );

                    object converted =
                        ConvertToExistingType(
                            entry.Value,
                            original
                        );

                    _utd.SetNodeValue(
                        entry.Key,
                        converted
                    );
                }
                else if (string.Equals(
                    entry.Key,
                    "Static",
                    StringComparison.OrdinalIgnoreCase))
                {
                    _utd.AddFieldToStruct(
                        string.Empty,
                        "Static",
                        0,
                        Convert.ToByte(entry.Value)
                    );
                }
            }

            if (_localizedName != _originalLocalizedName ||
                _nameLanguage != _originalNameLanguage)
            {
                WriteLocalizedString(
                    "LocName",
                    _localizedName,
                    _nameLanguage
                );
            }

            if (_description != _originalDescription ||
                _descriptionLanguage !=
                    _originalDescriptionLanguage)
            {
                WriteLocalizedString(
                    "Description",
                    NormalizeLineEndings(_description),
                    _descriptionLanguage
                );
            }
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_utd</c>.</returns>
        public clsUTD BuildResource()
        {
            ApplyChanges();
            return _utd;
        }

        /// <summary>Evaluates the HasField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool HasField(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                return false;
            }

            return _utd.VerifyNodeExists(fieldName);
        }

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public object GetOriginalFieldValue(
            string fieldName)
        {
            object value;

            if (_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                return value;
            }

            return null;
        }

        #endregion

        #region File Management

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="directEdit">The direct edit value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A valid editing file path is required..</exception>
        public void SetEditingFilePath(
            string filePath,
            bool directEdit)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A valid editing file path is required.",
                    "filePath"
                );
            }

            _editingFilePath = Path.GetFullPath(
                filePath
            );

            _isDirectEdit = directEdit;
        }

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No editing file path has been assigned..</exception>
        public void Save()
        {
            if (!HasEditingFilePath)
            {
                throw new InvalidOperationException(
                    "No editing file path has been assigned."
                );
            }

            SaveAs(_editingFilePath);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(string filePath)
        {
            SaveAs(filePath);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A valid output file path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void SaveAs(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A valid output file path is required.",
                    "filePath"
                );
            }

            string destination = Path.GetFullPath(
                filePath
            );

            string directory = Path.GetDirectoryName(
                destination
            );

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory
                );
            }

            ApplyChanges();

            string temporaryFile = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".utd"
            );

            try
            {
                _utd.WriteFile(
                    temporaryFile,
                    ResourceSignature
                );

                if (File.Exists(destination))
                {
                    File.Replace(
                        temporaryFile,
                        destination,
                        null
                    );
                }
                else
                {
                    File.Move(
                        temporaryFile,
                        destination
                    );
                }
            }
            finally
            {
                if (File.Exists(temporaryFile))
                {
                    File.Delete(temporaryFile);
                }
            }

            _editingFilePath = destination;

            AcceptChanges();

            EventHandler handler = Saved;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

        #region Information

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder information =
                new StringBuilder();

            information.AppendLine("UTD Door Resource");
            information.AppendLine("-----------------");

            information.AppendLine(
                "Game: " + GameName
            );

            information.AppendLine(
                "Name: " + LocalizedName
            );

            information.AppendLine(
                "Tag: " + Tag
            );

            information.AppendLine(
                "Template: " + TemplateResRef
            );

            information.AppendLine(
                "Door Type: " + GenericType
            );

            information.AppendLine(
                "Door Type Name: " + DoorTypeName
            );

            information.AppendLine(
                "Faction: " + Faction
            );

            information.AppendLine(
                "Faction Name: " + FactionName
            );

            information.AppendLine(
                "Hit Points: " + HitPoints
            );

            information.AppendLine(
                "Hardness: " + Hardness
            );

            information.AppendLine(
                "Fortitude: " + Fortitude
            );

            information.AppendLine(
                "Reflex: " + Reflex
            );

            information.AppendLine(
                "Will: " + Will
            );

            information.AppendLine(
                "Static: " + IsStatic
            );

            information.AppendLine(
                "Locked: " + Locked
            );

            information.AppendLine(
                "Lockable: " + Lockable
            );

            information.AppendLine(
                "Open Lock DC: " + OpenLockDC
            );

            information.AppendLine(
                "Close Lock DC: " + CloseLockDC
            );

            information.AppendLine(
                "Key Required: " + KeyRequired
            );

            information.AppendLine(
                "Key Name: " + KeyName
            );

            information.AppendLine(
                "Auto Remove Key: " + AutoRemoveKey
            );

            information.AppendLine(
                "Conversation: " + Conversation
            );

            information.AppendLine(
                "Interruptable: " + Interruptable
            );

            information.AppendLine(
                "Animation State: " + AnimationState
            );

            if (IsKotor2)
            {
                information.AppendLine(
                    "Open State: " + OpenState
                );

                information.AppendLine(
                    "Not Blastable: " + NotBlastable
                );
            }

            information.AppendLine(
                "Assigned Scripts: " +
                AssignedScriptCount
            );

            information.AppendLine(
                "Modified: " + IsModified
            );

            information.AppendLine(
                "Valid: " + IsValid
            );

            information.AppendLine();
            information.AppendLine("Scripts:");

            foreach (
                KeyValuePair<DoorScriptEvent, string> entry
                in GetAssignedScripts())
            {
                information.AppendLine(
                    entry.Key + ": " + entry.Value
                );
            }

            information.AppendLine();
            information.AppendLine("Description:");
            information.AppendLine(Description);

            information.AppendLine();
            information.AppendLine("Comment:");
            information.AppendLine(Comment);

            return information.ToString();
        }

        /// <summary>Gets debug information.</summary>
        /// <returns>The value of <c>_utd.ToString()</c>.</returns>
        public string GetDebugInformation()
        {
            return _utd.ToString();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Internal Value Management

        /// <summary>Loads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        private void LoadString(string fieldName)
        {
            _values[fieldName] = Convert.ToString(
                _utd.GetNodeValue(fieldName),
                CultureInfo.InvariantCulture
            ) ?? string.Empty;
        }

        /// <summary>Loads integer.</summary>
        /// <param name="fieldName">The field name value.</param>
        private void LoadInteger(string fieldName)
        {
            object value = _utd.GetNodeValue(
                fieldName
            );

            _values[fieldName] =
                value == null
                ? 0
                : Convert.ToInt32(
                    value,
                    CultureInfo.InvariantCulture
                );
        }

        /// <summary>Loads boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        private void LoadBoolean(string fieldName)
        {
            object value = _utd.GetNodeValue(
                fieldName
            );

            _values[fieldName] =
                value != null &&
                Convert.ToBoolean(
                    value,
                    CultureInfo.InvariantCulture
                );
        }

        /// <summary>Gets string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string GetString(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                return string.Empty;
            }

            return Convert.ToString(
                value,
                CultureInfo.InvariantCulture
            ) ?? string.Empty;
        }

        /// <summary>Gets integer.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int GetInteger(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                return 0;
            }

            return Convert.ToInt32(
                value,
                CultureInfo.InvariantCulture
            );
        }

        /// <summary>Gets boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool GetBoolean(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                return false;
            }

            return Convert.ToBoolean(
                value,
                CultureInfo.InvariantCulture
            );
        }

        /// <summary>Sets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private void SetValue(
            string fieldName,
            object value)
        {
            object current;

            if (value == null)
            {
                value = string.Empty;
            }

            if (_values.TryGetValue(
                fieldName,
                out current) &&
                object.Equals(current, value))
            {
                return;
            }

            _values[fieldName] = value;

            RaiseChanged();
        }

        /// <summary>Converts to existing type.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="original">The original value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static object ConvertToExistingType(
            object value,
            object original)
        {
            if (original == null)
            {
                return value;
            }

            Type targetType = original.GetType();

            if (targetType == typeof(char))
            {
                return (char)Convert.ToByte(
                    value,
                    CultureInfo.InvariantCulture
                );
            }

            if (targetType.IsInstanceOfType(value))
            {
                return value;
            }

            return Convert.ChangeType(
                value,
                targetType,
                CultureInfo.InvariantCulture
            );
        }

        #endregion

        #region Internal Helpers

        /// <summary>Checks kotor2.</summary>
        /// <exception cref="NotSupportedException">An explicit check fails: This door property is specific to KotOR II..</exception>
        private void EnsureKotor2()
        {
            if (!IsKotor2)
            {
                throw new NotSupportedException(
                    "This door property is specific to KotOR II."
                );
            }
        }

        /// <summary>Performs the raise changed operation.</summary>
        private void RaiseChanged()
        {
            EventHandler handler = Changed;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Normalizes line endings.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>(value ?? string.Empty) .Replace(&quot;&#92;r&#92;n&quot;, &quot;&#92;n&quot;) .Replace(&quot;&#92;r&quot;, &quot;&#92;n&quot;)</c>.</returns>
        private static string NormalizeLineEndings(
            string value)
        {
            return (value ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        /// <summary>Normalizes res ref.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="extensions">The extensions value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid resource reference..</exception>
        private static string NormalizeResRef(
            string value,
            params string[] extensions)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            string result = value.Trim();

            foreach (string extension in extensions)
            {
                if (result.EndsWith(
                    extension,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result = result.Substring(
                        0,
                        result.Length - extension.Length
                    );

                    break;
                }
            }

            if (!IsValidResRef(result, false))
            {
                throw new ArgumentException(
                    "Invalid resource reference.",
                    "value"
                );
            }

            return result;
        }

        /// <summary>Gets option name.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string GetOptionName(
            List<string> options,
            int index)
        {
            if (index < 0 || index >= options.Count)
            {
                return string.Empty;
            }

            return options[index];
        }

        /// <summary>Finds option.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static int FindOption(
            List<string> options,
            string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return -1;
            }

            for (int i = 0; i < options.Count; i++)
            {
                if (string.Equals(
                    options[i],
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Performs the search options operation.</summary>
        /// <param name="options">The options value.</param>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        private static string[] SearchOptions(
            List<string> options,
            string searchText)
        {
            List<string> results =
                new List<string>();

            string search =
                searchText ?? string.Empty;

            foreach (string option in options)
            {
                if (option.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(option);
                }
            }

            return results.ToArray();
        }

        #endregion
    }
}