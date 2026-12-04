// Odyssey SDK: clsUTPEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.


using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.ItemSystem.Inventory;
using Odyssey.Classes.Systems.Editor.Inventory;

namespace Odyssey.Classes.Systems.Editor.Placeables
{
    /// <summary>Provides utp editor functionality in the Odyssey.Classes.Systems.Editor.Placeables namespace.</summary>
    public sealed class clsUTPEditor
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".utp";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTP";
        /// <summary>Stores the appearance table name.</summary>
        public const string AppearanceTableName = "placeables";
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        #endregion

        #region Fields

        /// <summary>Stores the utp.</summary>
        private readonly clsUTP _utp;
        /// <summary>Stores the dialog tlk.</summary>
        private readonly clsDialogTlk _dialogTlk;
        /// <summary>Stores the kotor version index.</summary>
        private readonly int _kotorVersionIndex;

        /// <summary>Stores the values.</summary>
        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(StringComparer.Ordinal);

        /// <summary>Stores the original values.</summary>
        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(StringComparer.Ordinal);

        /// <summary>Stores the appearances.</summary>
        private readonly List<PlaceableAppearanceEntry> _appearances =
            new List<PlaceableAppearanceEntry>();

        /// <summary>Stores the inventory.</summary>
        private readonly List<InventoryItem> _inventory =
            new List<InventoryItem>();

        /// <summary>Stores the original inventory.</summary>
        private readonly List<InventoryItem> _originalInventory =
            new List<InventoryItem>();

        /// <summary>Stores the table cache.</summary>
        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        /// <summary>Stores the resource loader.</summary>
        private Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the game directory.</summary>
        private string _gameDirectory = String.Empty;
        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;

        /// <summary>Stores the use override files.</summary>
        private bool _useOverrideFiles = true;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;
        /// <summary>Stores the appearances loaded.</summary>
        private bool _appearancesLoaded;
        /// <summary>Stores the inventory modified.</summary>
        private bool _inventoryModified;
        /// <summary>Stores the name modified.</summary>
        private bool _nameModified;
        /// <summary>Stores the description modified.</summary>
        private bool _descriptionModified;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang;
        /// <summary>Stores the description lang.</summary>
        private int _descriptionLang;
        /// <summary>Stores the original name lang.</summary>
        private int _originalNameLang;
        /// <summary>Stores the original description lang.</summary>
        private int _originalDescriptionLang;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the placeable changed.</summary>
        public event EventHandler PlaceableChanged;
        /// <summary>Notifies subscribers about the placeable loaded.</summary>
        public event EventHandler PlaceableLoaded;
        /// <summary>Notifies subscribers about the placeable saved.</summary>
        public event EventHandler PlaceableSaved;
        /// <summary>Notifies subscribers about the inventory changed.</summary>
        public event EventHandler InventoryChanged;
        /// <summary>Notifies subscribers about the appearances loaded.</summary>
        public event EventHandler AppearancesLoaded;
        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;
        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTPEditor(int kotorVersionIndex)
            : this(new clsUTP(kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="utp">The utp value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex)
            : this(utp, kotorVersionIndex, null, false, String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="utp">The utp value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(utp, kotorVersionIndex,
                   dialogTlk, false, String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="utp">The utp value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(utp, kotorVersionIndex,
                   null, isDirectEdit, editingPath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="utp">The utp value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: utp.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (utp == null)
                throw new ArgumentNullException("utp");

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (isDirectEdit &&
                String.IsNullOrWhiteSpace(editingPath))
            {
                throw new ArgumentException(
                    "Direct editing requires a file path.",
                    "editingPath");
            }

            _utp = utp;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            if (!String.IsNullOrWhiteSpace(editingPath))
                _editingFilePath = Path.GetFullPath(editingPath);

            Setup();
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTPEditor(
            string filePath,
            int kotorVersionIndex)
            : this(new clsUTP(filePath, kotorVersionIndex),
                   kotorVersionIndex, null, true, filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTPEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(new clsUTP(filePath, kotorVersionIndex),
                   kotorVersionIndex, dialogTlk, true, filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTPEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(new clsUTP(data, kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTPEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(new clsUTP(data, kotorVersionIndex),
                   kotorVersionIndex, dialogTlk)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTPEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTPEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(new clsUTP(stream, kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the utp.</summary>
        public clsUTP UTP
        {
            get { return _utp; }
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
            get { return IsKotor1 ? "KotOR I" : "KotOR II"; }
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

        #region File Properties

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
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        /// <summary>Gets the editing directory.</summary>
        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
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

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return GetValidationErrors().Length == 0; }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

        /// <summary>Gets the suggested file name.</summary>
        public string SuggestedFileName
        {
            get
            {
                return IsValidResRef(TemplateResRef, false)
                    ? TemplateResRef + ResourceExtension
                    : "placeable.utp";
            }
        }

        #endregion

        #region Identity Properties

        /// <summary>Gets or sets the template res ref.</summary>
        public string TemplateResRef
        {
            get { return GetValue<string>("TemplateResRef"); }
            set { SetValue("TemplateResRef", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName
        {
            get { return GetValue<string>("LocName"); }
            set
            {
                string text = value ?? String.Empty;

                if (LocalizedName != text)
                {
                    _nameModified = true;
                    SetValue("LocName", text);
                }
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
            get { return GetValue<string>("Tag"); }
            set { SetValue("Tag", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the description.</summary>
        public string Description
        {
            get { return GetValue<string>("Description"); }
            set
            {
                string text = NormalizeDescription(value);

                if (Description != text)
                {
                    _descriptionModified = true;
                    SetValue("Description", text);
                }
            }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set { SetValue("Comment", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the conversation.</summary>
        public string Conversation
        {
            get { return GetValue<string>("Conversation"); }
            set { SetValue("Conversation", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the faction.</summary>
        public uint Faction
        {
            get { return GetValue<uint>("Faction"); }
            set { SetValue("Faction", value); }
        }

        /// <summary>Gets or sets the animation state.</summary>
        public int AnimationState
        {
            get { return GetValue<int>("AnimationState"); }
            set { SetValue("AnimationState", value); }
        }

        /// <summary>Gets or sets the type.</summary>
        public int Type
        {
            get { return GetValue<int>("Type"); }
            set { SetValue("Type", value); }
        }

        /// <summary>Gets or sets the interruptible.</summary>
        public bool Interruptible
        {
            get { return GetValue<bool>("Interruptable"); }
            set { SetValue("Interruptable", value); }
        }

        /// <summary>Gets or sets the interruptable.</summary>
        public bool Interruptable
        {
            get { return Interruptible; }
            set { Interruptible = value; }
        }

        /// <summary>Gets or sets the party interact.</summary>
        public bool PartyInteract
        {
            get { return GetValue<bool>("PartyInteract"); }
            set { SetValue("PartyInteract", value); }
        }

        /// <summary>Gets or sets the usable.</summary>
        public bool Usable
        {
            get { return GetValue<bool>("Useable"); }
            set { SetValue("Useable", value); }
        }

        /// <summary>Gets or sets the useable.</summary>
        public bool Useable
        {
            get { return Usable; }
            set { Usable = value; }
        }

        /// <summary>Gets whether this object has name.</summary>
        public bool HasName
        {
            get { return !String.IsNullOrWhiteSpace(Name); }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get { return !String.IsNullOrWhiteSpace(Tag); }
        }

        /// <summary>Gets whether this object has description.</summary>
        public bool HasDescription
        {
            get { return !String.IsNullOrWhiteSpace(Description); }
        }

        /// <summary>Gets whether this object has conversation.</summary>
        public bool HasConversation
        {
            get { return !String.IsNullOrWhiteSpace(Conversation); }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                if (HasName)
                    return Name;

                if (HasTag)
                    return Tag;

                return TemplateResRef;
            }
        }

        #endregion

        #region Appearance Properties

        /// <summary>Gets or sets the appearance id.</summary>
        public int AppearanceID
        {
            get { return GetValue<int>("Appearance"); }
            set { SetValue("Appearance", value); }
        }

        /// <summary>Gets or sets the appearance.</summary>
        public int Appearance
        {
            get { return AppearanceID; }
            set { AppearanceID = value; }
        }

        /// <summary>Gets the appearance count.</summary>
        public int AppearanceCount
        {
            get { return _appearances.Count; }
        }

        /// <summary>Gets whether this object has appearance table.</summary>
        public bool HasAppearanceTable
        {
            get { return _appearancesLoaded; }
        }

        /// <summary>Gets the appearances.</summary>
        public IList<PlaceableAppearanceEntry> Appearances
        {
            get { return _appearances.AsReadOnly(); }
        }

        /// <summary>Gets whether the appearance valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsAppearanceValid
        {
            get
            {
                if (AppearanceID < 0 ||
                    AppearanceID > UInt16.MaxValue)
                    return false;

                return !_appearancesLoaded ||
                       AppearanceID < _appearances.Count;
            }
        }

        /// <summary>Gets the combo box setting error.</summary>
        public bool ComboBoxSettingError
        {
            get { return !IsAppearanceValid; }
        }

        /// <summary>Gets the selected appearance.</summary>
        public PlaceableAppearanceEntry SelectedAppearance
        {
            get
            {
                if (AppearanceID < 0 ||
                    AppearanceID >= _appearances.Count)
                    return null;

                return _appearances[AppearanceID];
            }
        }

        /// <summary>Gets the appearance name.</summary>
        public string AppearanceName
        {
            get
            {
                PlaceableAppearanceEntry entry =
                    SelectedAppearance;

                return entry != null
                    ? entry.Label
                    : String.Empty;
            }
        }

        #endregion

        #region Durability Properties

        /// <summary>Gets or sets the plot.</summary>
        public bool Plot
        {
            get { return GetValue<bool>("Plot"); }
            set { SetValue("Plot", value); }
        }

        /// <summary>Gets or sets the static.</summary>
        public bool Static
        {
            get { return GetValue<bool>("Static"); }
            set { SetValue("Static", value); }
        }

        /// <summary>Gets or sets the minimum one hit point.</summary>
        public bool MinimumOneHitPoint
        {
            get { return GetValue<bool>("Min1HP"); }
            set { SetValue("Min1HP", value); }
        }

        /// <summary>Gets or sets the min1 hp.</summary>
        public bool Min1HP
        {
            get { return MinimumOneHitPoint; }
            set { MinimumOneHitPoint = value; }
        }

        /// <summary>Gets or sets the hardness.</summary>
        public int Hardness
        {
            get { return GetValue<int>("Hardness"); }
            set { SetValue("Hardness", value); }
        }

        /// <summary>Gets or sets the hit points.</summary>
        public int HitPoints
        {
            get { return GetValue<int>("HP"); }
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
            get { return GetValue<int>("Fort"); }
            set { SetValue("Fort", value); }
        }

        /// <summary>Gets or sets the reflex.</summary>
        public int Reflex
        {
            get { return GetValue<int>("Ref"); }
            set { SetValue("Ref", value); }
        }

        /// <summary>Gets or sets the will.</summary>
        public int Will
        {
            get { return GetValue<int>("Will"); }
            set { SetValue("Will", value); }
        }

        /// <summary>Gets the supports static.</summary>
        public bool SupportsStatic
        {
            get { return _utp.VerifyNodeExists("Static"); }
        }

        /// <summary>Gets the supports minimum one hit point.</summary>
        public bool SupportsMinimumOneHitPoint
        {
            get { return _utp.VerifyNodeExists("Min1HP"); }
        }

        /// <summary>Gets whether the plot protected condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlotProtected
        {
            get { return Plot; }
        }

        #endregion

        #region Lock Properties

        /// <summary>Gets or sets the locked.</summary>
        public bool Locked
        {
            get { return GetValue<bool>("Locked"); }
            set { SetValue("Locked", value); }
        }

        /// <summary>Gets or sets the lockable.</summary>
        public bool Lockable
        {
            get { return GetValue<bool>("Lockable"); }
            set { SetValue("Lockable", value); }
        }

        /// <summary>Gets or sets the auto remove key.</summary>
        public bool AutoRemoveKey
        {
            get { return GetValue<bool>("AutoRemoveKey"); }
            set { SetValue("AutoRemoveKey", value); }
        }

        /// <summary>Gets or sets the key required.</summary>
        public bool KeyRequired
        {
            get { return GetValue<bool>("KeyRequired"); }
            set { SetValue("KeyRequired", value); }
        }

        /// <summary>Gets or sets the open lock dc.</summary>
        public int OpenLockDC
        {
            get { return GetValue<int>("OpenLockDC"); }
            set { SetValue("OpenLockDC", value); }
        }

        /// <summary>Gets or sets the close lock dc.</summary>
        public int CloseLockDC
        {
            get { return GetValue<int>("CloseLockDC"); }
            set { SetValue("CloseLockDC", value); }
        }

        /// <summary>Gets or sets the key name.</summary>
        public string KeyName
        {
            get { return GetValue<string>("KeyName"); }
            set { SetValue("KeyName", value ?? String.Empty); }
        }

        /// <summary>Gets the lock settings enabled.</summary>
        public bool LockSettingsEnabled
        {
            get { return Locked || Lockable; }
        }

        /// <summary>Gets the open lock settings enabled.</summary>
        public bool OpenLockSettingsEnabled
        {
            get { return Locked || Lockable; }
        }

        /// <summary>Gets the close lock settings enabled.</summary>
        public bool CloseLockSettingsEnabled
        {
            get { return Lockable; }
        }

        /// <summary>Gets whether this object has key.</summary>
        public bool HasKey
        {
            get { return !String.IsNullOrWhiteSpace(KeyName); }
        }

        #endregion

        #region Trap Properties

        /// <summary>Gets or sets the trap detectable.</summary>
        public bool TrapDetectable
        {
            get { return GetValue<bool>("TrapDetectable"); }
            set { SetValue("TrapDetectable", value); }
        }

        /// <summary>Gets or sets the trap detect dc.</summary>
        public int TrapDetectDC
        {
            get { return GetValue<int>("TrapDetectDC"); }
            set { SetValue("TrapDetectDC", value); }
        }

        /// <summary>Gets or sets the trap disarmable.</summary>
        public bool TrapDisarmable
        {
            get { return GetValue<bool>("TrapDisarmable"); }
            set { SetValue("TrapDisarmable", value); }
        }

        /// <summary>Gets or sets the disarm dc.</summary>
        public int DisarmDC
        {
            get { return GetValue<int>("DisarmDC"); }
            set { SetValue("DisarmDC", value); }
        }

        /// <summary>Gets or sets the trap flag.</summary>
        public bool TrapFlag
        {
            get { return GetValue<bool>("TrapFlag"); }
            set { SetValue("TrapFlag", value); }
        }

        /// <summary>Gets or sets the trap one shot.</summary>
        public bool TrapOneShot
        {
            get { return GetValue<bool>("TrapOneShot"); }
            set { SetValue("TrapOneShot", value); }
        }

        /// <summary>Gets or sets the trap type.</summary>
        public int TrapType
        {
            get { return GetValue<int>("TrapType"); }
            set { SetValue("TrapType", value); }
        }

        /// <summary>Gets whether the trapped condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTrapped
        {
            get { return TrapFlag; }
        }

        /// <summary>Gets the trap settings enabled.</summary>
        public bool TrapSettingsEnabled
        {
            get { return TrapFlag; }
        }

        #endregion

        #region Script Properties

        /// <summary>Gets or sets the on closed.</summary>
        public string OnClosed
        {
            get { return GetScript(PlaceableScriptEvent.OnClosed); }
            set { SetScript(PlaceableScriptEvent.OnClosed, value); }
        }

        /// <summary>Gets or sets the on damaged.</summary>
        public string OnDamaged
        {
            get { return GetScript(PlaceableScriptEvent.OnDamaged); }
            set { SetScript(PlaceableScriptEvent.OnDamaged, value); }
        }

        /// <summary>Gets or sets the on death.</summary>
        public string OnDeath
        {
            get { return GetScript(PlaceableScriptEvent.OnDeath); }
            set { SetScript(PlaceableScriptEvent.OnDeath, value); }
        }

        /// <summary>Gets or sets the on disarm.</summary>
        public string OnDisarm
        {
            get { return GetScript(PlaceableScriptEvent.OnDisarm); }
            set { SetScript(PlaceableScriptEvent.OnDisarm, value); }
        }

        /// <summary>Gets or sets the on end dialogue.</summary>
        public string OnEndDialogue
        {
            get { return GetScript(PlaceableScriptEvent.OnEndDialogue); }
            set { SetScript(PlaceableScriptEvent.OnEndDialogue, value); }
        }

        /// <summary>Gets or sets the on heartbeat.</summary>
        public string OnHeartbeat
        {
            get { return GetScript(PlaceableScriptEvent.OnHeartbeat); }
            set { SetScript(PlaceableScriptEvent.OnHeartbeat, value); }
        }

        /// <summary>Gets or sets the on inv disturbed.</summary>
        public string OnInvDisturbed
        {
            get { return GetScript(PlaceableScriptEvent.OnInvDisturbed); }
            set { SetScript(PlaceableScriptEvent.OnInvDisturbed, value); }
        }

        /// <summary>Gets or sets the on lock.</summary>
        public string OnLock
        {
            get { return GetScript(PlaceableScriptEvent.OnLock); }
            set { SetScript(PlaceableScriptEvent.OnLock, value); }
        }

        /// <summary>Gets or sets the on melee attacked.</summary>
        public string OnMeleeAttacked
        {
            get { return GetScript(PlaceableScriptEvent.OnMeleeAttacked); }
            set { SetScript(PlaceableScriptEvent.OnMeleeAttacked, value); }
        }

        /// <summary>Gets or sets the on open.</summary>
        public string OnOpen
        {
            get { return GetScript(PlaceableScriptEvent.OnOpen); }
            set { SetScript(PlaceableScriptEvent.OnOpen, value); }
        }

        /// <summary>Gets or sets the on spell cast at.</summary>
        public string OnSpellCastAt
        {
            get { return GetScript(PlaceableScriptEvent.OnSpellCastAt); }
            set { SetScript(PlaceableScriptEvent.OnSpellCastAt, value); }
        }

        /// <summary>Gets or sets the on trap triggered.</summary>
        public string OnTrapTriggered
        {
            get { return GetScript(PlaceableScriptEvent.OnTrapTriggered); }
            set { SetScript(PlaceableScriptEvent.OnTrapTriggered, value); }
        }

        /// <summary>Gets or sets the on unlock.</summary>
        public string OnUnlock
        {
            get { return GetScript(PlaceableScriptEvent.OnUnlock); }
            set { SetScript(PlaceableScriptEvent.OnUnlock, value); }
        }

        /// <summary>Gets or sets the on used.</summary>
        public string OnUsed
        {
            get { return GetScript(PlaceableScriptEvent.OnUsed); }
            set { SetScript(PlaceableScriptEvent.OnUsed, value); }
        }

        /// <summary>Gets or sets the on user defined.</summary>
        public string OnUserDefined
        {
            get { return GetScript(PlaceableScriptEvent.OnUserDefined); }
            set { SetScript(PlaceableScriptEvent.OnUserDefined, value); }
        }

        /// <summary>Gets the assigned script count.</summary>
        public int AssignedScriptCount
        {
            get { return GetAssignedScripts().Count; }
        }

        /// <summary>Gets whether this object has scripts.</summary>
        public bool HasScripts
        {
            get { return AssignedScriptCount > 0; }
        }

        #endregion

        #region Inventory Properties

        /// <summary>Gets or sets the has inventory.</summary>
        public bool HasInventory
        {
            get { return GetValue<bool>("HasInventory"); }
            set { SetValue("HasInventory", value); }
        }

        /// <summary>Gets whether this object has inventory items.</summary>
        public bool HasInventoryItems
        {
            get { return _inventory.Count > 0; }
        }

        /// <summary>Gets whether this object has inventory list.</summary>
        public bool HasInventoryList
        {
            get { return _utp.VerifyNodeExists("ItemList"); }
        }

        /// <summary>Gets the inventory entry count.</summary>
        public int InventoryEntryCount
        {
            get { return _inventory.Count; }
        }

        /// <summary>Gets the inventory item count.</summary>
        public int InventoryItemCount
        {
            get
            {
                int count = 0;

                foreach (InventoryItem item in _inventory)
                    count = checked(count + item.Quantity);

                return count;
            }
        }

        /// <summary>Gets the inventory modified.</summary>
        public bool InventoryModified
        {
            get { return _inventoryModified; }
        }

        /// <summary>Gets the inventory.</summary>
        public IList<InventoryItem> Inventory
        {
            get { return GetInventoryItems().AsReadOnly(); }
        }

        #endregion

        #region Localization Properties

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        /// <summary>Gets or sets the description lang.</summary>
        public int DescriptionLang
        {
            get { return _descriptionLang; }
            set { SetDescriptionLanguage(value); }
        }

        /// <summary>Gets or sets the name language id.</summary>
        public int NameLanguageID
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        /// <summary>Gets or sets the description language id.</summary>
        public int DescriptionLanguageID
        {
            get { return _descriptionLang; }
            set { SetDescriptionLanguage(value); }
        }

        #endregion

        #region Change Tracking Properties

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get
            {
                return _inventoryModified ||
                       _nameModified ||
                       _descriptionModified ||
                       _nameLang != _originalNameLang ||
                       _descriptionLang != _originalDescriptionLang ||
                       GetModifiedFields().Length > 0;
            }
        }

        #endregion

        #region Internal Value Management

        /// <summary>Gets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <typeparam name="T">The type used for T.</typeparam>
        /// <returns>The resulting <c>T</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private T GetValue<T>(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(fieldName, out value))
                return default(T);

            if (value == null)
                return default(T);

            return (T)value;
        }

        /// <summary>Sets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private void SetValue(string fieldName, object value)
        {
            object currentValue;

            if (_values.TryGetValue(fieldName, out currentValue))
            {
                if (Object.Equals(currentValue, value))
                    return;
            }

            _values[fieldName] = value;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Reads node.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_utp.VerifyNodeExists(fieldName) ? _utp.GetNodeValue(fieldName) : null</c>.</returns>
        private object ReadNode(string fieldName)
        {
            return _utp.VerifyNodeExists(fieldName)
                ? _utp.GetNodeValue(fieldName)
                : null;
        }

        /// <summary>Reads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value != null ? Convert.ToString(value, CultureInfo.InvariantCulture) : String.Empty</c>.</returns>
        private string ReadString(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToString(value, CultureInfo.InvariantCulture)
                : String.Empty;
        }

        /// <summary>Reads integer.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value != null ? Convert.ToInt32(value, CultureInfo.InvariantCulture) : 0</c>.</returns>
        private int ReadInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToInt32(value, CultureInfo.InvariantCulture)
                : 0;
        }

        /// <summary>Reads unsigned integer.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value != null ? Convert.ToUInt32(value, CultureInfo.InvariantCulture) : 0U</c>.</returns>
        private uint ReadUnsignedInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToUInt32(value, CultureInfo.InvariantCulture)
                : 0U;
        }

        /// <summary>Reads boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool ReadBoolean(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null &&
                   Convert.ToBoolean(
                       value,
                       CultureInfo.InvariantCulture);
        }

        /// <summary>Reads localized string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadLocalizedString(string fieldName)
        {
            GFFExoLocString value =
                ReadNode(fieldName) as GFFExoLocString;

            if (value == null)
                return String.Empty;

            if (value.StringRef != -1 &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    Convert.ToInt32(value.StringRef))
                    ?? String.Empty;
            }

            if (value.subStringArr != null &&
                value.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    value.subStringArr[0] as GFFExoLocSubString;

                if (substring != null)
                    return substring.value ?? String.Empty;
            }

            return String.Empty;
        }

        /// <summary>Reads language id.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int ReadLanguageID(string fieldName)
        {
            GFFExoLocString value =
                ReadNode(fieldName) as GFFExoLocString;

            if (value != null &&
                value.subStringArr != null &&
                value.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    value.subStringArr[0] as GFFExoLocSubString;

                if (substring != null)
                    return Convert.ToInt32(substring.StringID);
            }

            return DefaultLanguageID;
        }

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Setup System

        /// <summary>Performs the setup operation.</summary>
        public void Setup()
        {
            _values.Clear();

            _values["TemplateResRef"] = ReadString("TemplateResRef");
            _values["LocName"] = ReadLocalizedString("LocName");
            _values["Tag"] = ReadString("Tag");
            _values["Description"] =
                NormalizeDescription(ReadLocalizedString("Description"));

            _values["Comment"] = ReadString("Comment");
            _values["Conversation"] = ReadString("Conversation");
            _values["Faction"] = ReadUnsignedInteger("Faction");
            _values["AnimationState"] = ReadInteger("AnimationState");
            _values["Type"] = ReadInteger("Type");
            _values["Appearance"] = ReadInteger("Appearance");

            _values["Plot"] = ReadBoolean("Plot");
            _values["Static"] = ReadBoolean("Static");
            _values["Min1HP"] = ReadBoolean("Min1HP");

            _values["Hardness"] = ReadInteger("Hardness");
            _values["HP"] = ReadInteger("HP");
            _values["Fort"] = ReadInteger("Fort");
            _values["Ref"] = ReadInteger("Ref");
            _values["Will"] = ReadInteger("Will");

            _values["Locked"] = ReadBoolean("Locked");
            _values["Lockable"] = ReadBoolean("Lockable");
            _values["AutoRemoveKey"] = ReadBoolean("AutoRemoveKey");
            _values["KeyRequired"] = ReadBoolean("KeyRequired");
            _values["OpenLockDC"] = ReadInteger("OpenLockDC");
            _values["CloseLockDC"] = ReadInteger("CloseLockDC");
            _values["KeyName"] = ReadString("KeyName");

            _values["Interruptable"] = ReadBoolean("Interruptable");
            _values["HasInventory"] = ReadBoolean("HasInventory");
            _values["PartyInteract"] = ReadBoolean("PartyInteract");
            _values["Useable"] = ReadBoolean("Useable");

            _values["TrapDetectable"] = ReadBoolean("TrapDetectable");
            _values["TrapDetectDC"] = ReadInteger("TrapDetectDC");
            _values["TrapDisarmable"] = ReadBoolean("TrapDisarmable");
            _values["DisarmDC"] = ReadInteger("DisarmDC");
            _values["TrapFlag"] = ReadBoolean("TrapFlag");
            _values["TrapOneShot"] = ReadBoolean("TrapOneShot");
            _values["TrapType"] = ReadInteger("TrapType");

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                string fieldName = GetScriptFieldName(scriptEvent);

                _values[fieldName] = ReadString(fieldName);
            }

            _nameLang = ReadLanguageID("LocName");
            _descriptionLang = ReadLanguageID("Description");

            LoadInventoryFromResource();
            CaptureOriginalValues();

            RaiseEvent(PlaceableLoaded);
        }

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Identity System

        /// <summary>Sets placeable identity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="tag">The tag value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid resource reference..</exception>
        public void SetPlaceableIdentity(
            string resourceReference,
            string name,
            string tag)
        {
            if (!IsValidResRef(resourceReference, false))
                throw new ArgumentException(
                    "Invalid resource reference.",
                    "resourceReference");

            TemplateResRef = resourceReference;
            LocalizedName = name;
            Tag = tag;
        }

        /// <summary>Sets placeable name.</summary>
        /// <param name="name">The name value.</param>
        public void SetPlaceableName(string name)
        {
            LocalizedName = name;
        }

        /// <summary>Sets placeable name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetPlaceableName(
            string name,
            int languageID)
        {
            SetNameLanguage(languageID);

            _nameModified = true;

            LocalizedName = name;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Sets description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetDescription(
            string description,
            int languageID)
        {
            SetDescriptionLanguage(languageID);

            _descriptionModified = true;

            Description = description;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Sets conversation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid conversation resource reference..</exception>
        public void SetConversation(string resourceReference)
        {
            if (!IsValidResRef(resourceReference, true))
                throw new ArgumentException(
                    "Invalid conversation resource reference.",
                    "resourceReference");

            Conversation = resourceReference;
        }

        /// <summary>Clears conversation.</summary>
        public void ClearConversation()
        {
            Conversation = String.Empty;
        }

        /// <summary>Clears description.</summary>
        public void ClearDescription()
        {
            Description = String.Empty;
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = String.Empty;
        }

        /// <summary>Sets interaction.</summary>
        /// <param name="usable">The usable value.</param>
        /// <param name="partyInteract">The party interact value.</param>
        /// <param name="interruptible">The interruptible value.</param>
        public void SetInteraction(
            bool usable,
            bool partyInteract,
            bool interruptible)
        {
            Usable = usable;
            PartyInteract = partyInteract;
            Interruptible = interruptible;
        }

        #endregion

        #region Resource Loading System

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

        /// <summary>Configures resource loader.</summary>
        /// <param name="gameDirectory">The root directory of the selected game installation.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <param name="useOverrideFiles">The use override files value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceLoader.</exception>
        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader,
            bool useOverrideFiles)
        {
            if (resourceLoader == null)
                throw new ArgumentNullException("resourceLoader");

            _gameDirectory =
                String.IsNullOrWhiteSpace(gameDirectory)
                ? String.Empty
                : Path.GetFullPath(gameDirectory);

            _resourceLoader = resourceLoader;
            _useOverrideFiles = useOverrideFiles;

            Clear2DACache();
            ClearAppearances();
        }

        /// <summary>Reads cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: tableName.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid 2DA resource name..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Could not load the requested 2DA resource..</exception>
        public cls2DA ReadCls2DA(string tableName)
        {
            if (String.IsNullOrWhiteSpace(tableName))
                throw new ArgumentNullException("tableName");

            if (tableName.EndsWith(
                ".2da",
                StringComparison.OrdinalIgnoreCase))
            {
                tableName = tableName.Substring(
                    0,
                    tableName.Length - 4);
            }

            if (!IsValidResRef(tableName, false))
                throw new ArgumentException(
                    "Invalid 2DA resource name.",
                    "tableName");

            cls2DA cachedTable;

            if (_tableCache.TryGetValue(
                tableName,
                out cachedTable))
            {
                return cachedTable;
            }

            byte[] data = null;

            if (_useOverrideFiles &&
                !String.IsNullOrEmpty(_gameDirectory))
            {
                string overridePath = Path.Combine(
                    _gameDirectory,
                    "override",
                    tableName + ".2da");

                if (File.Exists(overridePath))
                    data = File.ReadAllBytes(overridePath);
            }

            if (data == null && _resourceLoader != null)
                data = _resourceLoader(tableName);

            if (data == null || data.Length == 0)
                throw new FileNotFoundException(
                    "Could not load the requested 2DA resource.",
                    tableName + ".2da");

            cls2DA table = new cls2DA(data);

            _tableCache.Add(tableName, table);

            return table;
        }

        /// <summary>Attempts to read cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="table">Receives table when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryReadCls2DA(
            string tableName,
            out cls2DA table)
        {
            try
            {
                table = ReadCls2DA(tableName);
                return true;
            }
            catch (IOException)
            {
                table = null;
                return false;
            }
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
            string[] names = new string[_tableCache.Count];

            _tableCache.Keys.CopyTo(names, 0);

            Array.Sort(names, StringComparer.OrdinalIgnoreCase);

            return names;
        }

        /// <summary>Performs the clear2 da cache operation.</summary>
        public void Clear2DACache()
        {
            _tableCache.Clear();
        }

        #endregion

        #region Appearance System

        /// <summary>Loads appearances.</summary>
        public void LoadAppearances()
        {
            LoadAppearances(
                ReadCls2DA(AppearanceTableName));
        }

        /// <summary>Loads appearances.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public void LoadAppearances(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            LoadAppearances(new cls2DA(data));
        }

        /// <summary>Loads appearances.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public void LoadAppearances(cls2DA table)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            List<PlaceableAppearanceEntry> entries =
                new List<PlaceableAppearanceEntry>();

            for (int i = 0; i < table.RowCount; i++)
            {
                string label = Convert.ToString(
                    table.GetIndiceData(i, "label"),
                    CultureInfo.InvariantCulture);

                entries.Add(
                    new PlaceableAppearanceEntry(i, label));
            }

            _appearances.Clear();
            _appearances.AddRange(entries);
            _appearancesLoaded = true;

            RaiseEvent(AppearancesLoaded);
        }

        /// <summary>Clears appearances.</summary>
        public void ClearAppearances()
        {
            _appearances.Clear();
            _appearancesLoaded = false;
        }

        /// <summary>Gets appearance.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>_appearances[id]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public PlaceableAppearanceEntry GetAppearance(int id)
        {
            if (id < 0 || id >= _appearances.Count)
                throw new ArgumentOutOfRangeException("id");

            return _appearances[id];
        }

        /// <summary>Gets appearance name.</summary>
        /// <param name="id">The id value.</param>
        /// <returns>The value of <c>GetAppearance(id).Label</c>.</returns>
        public string GetAppearanceName(int id)
        {
            return GetAppearance(id).Label;
        }

        /// <summary>Finds appearance.</summary>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>PlaceableAppearanceEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public PlaceableAppearanceEntry FindAppearance(string label)
        {
            foreach (PlaceableAppearanceEntry entry in _appearances)
            {
                if (String.Equals(
                    entry.Label,
                    label,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        /// <summary>Performs the search appearances operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public PlaceableAppearanceEntry[] SearchAppearances(
            string searchText)
        {
            if (searchText == null)
                searchText = String.Empty;

            List<PlaceableAppearanceEntry> results =
                new List<PlaceableAppearanceEntry>();

            foreach (PlaceableAppearanceEntry entry in _appearances)
            {
                if (entry.Label.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(entry);
                }
            }

            return results.ToArray();
        }

        /// <summary>Gets appearance names.</summary>
        /// <returns>The value of <c>names</c>.</returns>
        public string[] GetAppearanceNames()
        {
            string[] names = new string[_appearances.Count];

            for (int i = 0; i < _appearances.Count; i++)
                names[i] = _appearances[i].Label;

            return names;
        }

        /// <summary>Sets appearance.</summary>
        /// <param name="id">The id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public void SetAppearance(int id)
        {
            if (id < 0 || id > UInt16.MaxValue)
                throw new ArgumentOutOfRangeException("id");

            if (_appearancesLoaded &&
                id >= _appearances.Count)
            {
                throw new ArgumentOutOfRangeException("id");
            }

            AppearanceID = id;
        }

        /// <summary>Sets appearance.</summary>
        /// <param name="label">The label value.</param>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public void SetAppearance(string label)
        {
            PlaceableAppearanceEntry entry =
                FindAppearance(label);

            if (entry == null)
                throw new KeyNotFoundException(
                    "Appearance not found: " + label);

            SetAppearance(entry.ID);
        }

        /// <summary>Attempts to set appearance.</summary>
        /// <param name="label">The label value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetAppearance(string label)
        {
            PlaceableAppearanceEntry entry =
                FindAppearance(label);

            if (entry == null)
                return false;

            SetAppearance(entry.ID);

            return true;
        }

        #endregion

        #region Durability System

        /// <summary>Configures durability.</summary>
        /// <param name="hitPoints">The hit points value.</param>
        /// <param name="hardness">The hardness value.</param>
        /// <param name="plot">The plot value.</param>
        /// <param name="minimumOneHitPoint">The minimum one hit point value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: This resource does not contain Min1HP..</exception>
        public void ConfigureDurability(
            int hitPoints,
            int hardness,
            bool plot,
            bool minimumOneHitPoint)
        {
            ValidateRange(
                hitPoints, 0, Int16.MaxValue, "hitPoints");

            ValidateRange(
                hardness, 0, Byte.MaxValue, "hardness");

            if (minimumOneHitPoint &&
                !SupportsMinimumOneHitPoint)
            {
                throw new InvalidOperationException(
                    "This resource does not contain Min1HP.");
            }

            HitPoints = hitPoints;
            Hardness = hardness;
            Plot = plot;
            MinimumOneHitPoint = minimumOneHitPoint;
        }

        /// <summary>Sets saving throws.</summary>
        /// <param name="fortitude">The fortitude value.</param>
        /// <param name="reflex">The reflex value.</param>
        /// <param name="will">The will value.</param>
        public void SetSavingThrows(
            int fortitude,
            int reflex,
            int will)
        {
            ValidateRange(fortitude, 0, Byte.MaxValue, "fortitude");
            ValidateRange(reflex, 0, Byte.MaxValue, "reflex");
            ValidateRange(will, 0, Byte.MaxValue, "will");

            Fortitude = fortitude;
            Reflex = reflex;
            Will = will;
        }

        /// <summary>Performs the enable plot protection operation.</summary>
        public void EnablePlotProtection()
        {
            Plot = true;
        }

        /// <summary>Performs the disable plot protection operation.</summary>
        public void DisablePlotProtection()
        {
            Plot = false;
        }

        /// <summary>Sets static state.</summary>
        /// <param name="value">The value value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: This resource does not contain Static..</exception>
        public void SetStaticState(bool value)
        {
            if (!SupportsStatic)
                throw new InvalidOperationException(
                    "This resource does not contain Static.");

            Static = value;
        }

        /// <summary>Resets saving throws.</summary>
        public void ResetSavingThrows()
        {
            SetSavingThrows(0, 0, 0);
        }

        #endregion

        #region Lock System

        /// <summary>Configures lock.</summary>
        /// <param name="locked">The locked value.</param>
        /// <param name="lockable">The lockable value.</param>
        /// <param name="openLockDC">The open lock dc value.</param>
        /// <param name="closeLockDC">The close lock dc value.</param>
        public void ConfigureLock(
            bool locked,
            bool lockable,
            int openLockDC,
            int closeLockDC)
        {
            ValidateRange(
                openLockDC, 0, Byte.MaxValue, "openLockDC");

            ValidateRange(
                closeLockDC, 0, Byte.MaxValue, "closeLockDC");

            Locked = locked;
            Lockable = lockable;
            OpenLockDC = openLockDC;
            CloseLockDC = closeLockDC;
        }

        /// <summary>Performs the lock operation.</summary>
        public void Lock()
        {
            Locked = true;
        }

        /// <summary>Performs the unlock operation.</summary>
        public void Unlock()
        {
            Locked = false;
        }

        /// <summary>Performs the enable locking operation.</summary>
        public void EnableLocking()
        {
            Lockable = true;
        }

        /// <summary>Performs the disable locking operation.</summary>
        public void DisableLocking()
        {
            Lockable = false;
            Locked = false;
        }

        /// <summary>Configures key.</summary>
        /// <param name="keyName">The key name value.</param>
        /// <param name="required">The required value.</param>
        /// <param name="autoRemove">The auto remove value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A key tag must be specified..</exception>
        public void ConfigureKey(
            string keyName,
            bool required,
            bool autoRemove)
        {
            if ((required || autoRemove) &&
                String.IsNullOrWhiteSpace(keyName))
            {
                throw new ArgumentException(
                    "A key tag must be specified.",
                    "keyName");
            }

            KeyName = keyName;
            KeyRequired = required;
            AutoRemoveKey = autoRemove;
        }

        /// <summary>Clears key.</summary>
        public void ClearKey()
        {
            KeyName = String.Empty;
            KeyRequired = false;
            AutoRemoveKey = false;
        }

        /// <summary>Resets lock settings.</summary>
        public void ResetLockSettings()
        {
            Locked = false;
            Lockable = false;
            OpenLockDC = 0;
            CloseLockDC = 0;

            ClearKey();
        }

        #endregion

        #region Trap System

        /// <summary>Performs the enable trap operation.</summary>
        public void EnableTrap()
        {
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
        public void ConfigureTrap(
            int trapType,
            bool detectable,
            int detectionDC,
            bool disarmable,
            int disarmDC,
            bool oneShot)
        {
            ValidateRange(
                trapType, 0, Byte.MaxValue, "trapType");

            ValidateRange(
                detectionDC, 0, Byte.MaxValue, "detectionDC");

            ValidateRange(
                disarmDC, 0, Byte.MaxValue, "disarmDC");

            TrapType = trapType;
            TrapDetectable = detectable;
            TrapDetectDC = detectionDC;
            TrapDisarmable = disarmable;
            DisarmDC = disarmDC;
            TrapOneShot = oneShot;
            TrapFlag = true;
        }

        /// <summary>Configures trap detection.</summary>
        /// <param name="detectable">The detectable value.</param>
        /// <param name="difficultyClass">The difficulty class value.</param>
        public void ConfigureTrapDetection(
            bool detectable,
            int difficultyClass)
        {
            ValidateRange(
                difficultyClass,
                0,
                Byte.MaxValue,
                "difficultyClass");

            TrapDetectable = detectable;
            TrapDetectDC = difficultyClass;
        }

        /// <summary>Configures trap disarming.</summary>
        /// <param name="disarmable">The disarmable value.</param>
        /// <param name="difficultyClass">The difficulty class value.</param>
        public void ConfigureTrapDisarming(
            bool disarmable,
            int difficultyClass)
        {
            ValidateRange(
                difficultyClass,
                0,
                Byte.MaxValue,
                "difficultyClass");

            TrapDisarmable = disarmable;
            DisarmDC = difficultyClass;
        }

        /// <summary>Resets trap settings.</summary>
        public void ResetTrapSettings()
        {
            TrapFlag = false;
            TrapType = 0;
            TrapDetectable = false;
            TrapDetectDC = 0;
            TrapDisarmable = false;
            DisarmDC = 0;
            TrapOneShot = false;
        }

        #endregion

        #region Script System

        /// <summary>Gets supported script events.</summary>
        /// <returns>The value of <c>(PlaceableScriptEvent[])Enum.GetValues( typeof(PlaceableScriptEvent))</c>.</returns>
        public static PlaceableScriptEvent[] GetSupportedScriptEvents()
        {
            return (PlaceableScriptEvent[])Enum.GetValues(
                typeof(PlaceableScriptEvent));
        }

        /// <summary>Gets script field name.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>scriptEvent.ToString()</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: scriptEvent.</exception>
        public static string GetScriptFieldName(
            PlaceableScriptEvent scriptEvent)
        {
            if (!Enum.IsDefined(
                typeof(PlaceableScriptEvent),
                scriptEvent))
            {
                throw new ArgumentOutOfRangeException(
                    "scriptEvent");
            }

            return scriptEvent.ToString();
        }

        /// <summary>Parses script event.</summary>
        /// <param name="eventName">The event name value.</param>
        /// <returns>The value of <c>scriptEvent</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unsupported placeable script event..</exception>
        public static PlaceableScriptEvent ParseScriptEvent(
            string eventName)
        {
            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                if (String.Equals(
                    scriptEvent.ToString(),
                    eventName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return scriptEvent;
                }
            }

            throw new ArgumentException(
                "Unsupported placeable script event.",
                "eventName");
        }

        /// <summary>Gets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>GetValue&lt;string&gt;( GetScriptFieldName(scriptEvent))</c>.</returns>
        public string GetScript(
            PlaceableScriptEvent scriptEvent)
        {
            return GetValue<string>(
                GetScriptFieldName(scriptEvent));
        }

        /// <summary>Gets script.</summary>
        /// <param name="eventName">The event name value.</param>
        /// <returns>The value of <c>GetScript(ParseScriptEvent(eventName))</c>.</returns>
        public string GetScript(string eventName)
        {
            return GetScript(ParseScriptEvent(eventName));
        }

        /// <summary>Sets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid script resource reference..</exception>
        public void SetScript(
            PlaceableScriptEvent scriptEvent,
            string resourceReference)
        {
            resourceReference =
                resourceReference ?? String.Empty;

            if (!IsValidResRef(resourceReference, true))
                throw new ArgumentException(
                    "Invalid script resource reference.",
                    "resourceReference");

            SetValue(
                GetScriptFieldName(scriptEvent),
                resourceReference);
        }

        /// <summary>Sets script.</summary>
        /// <param name="eventName">The event name value.</param>
        /// <param name="resourceReference">The resource reference value.</param>
        public void SetScript(
            string eventName,
            string resourceReference)
        {
            SetScript(
                ParseScriptEvent(eventName),
                resourceReference);
        }

        /// <summary>Evaluates the HasScript predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>!String.IsNullOrWhiteSpace( GetScript(scriptEvent))</c>.</returns>
        public bool HasScript(
            PlaceableScriptEvent scriptEvent)
        {
            return !String.IsNullOrWhiteSpace(
                GetScript(scriptEvent));
        }

        /// <summary>Clears script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        public void ClearScript(
            PlaceableScriptEvent scriptEvent)
        {
            SetScript(scriptEvent, String.Empty);
        }

        /// <summary>Clears all scripts.</summary>
        public void ClearAllScripts()
        {
            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                ClearScript(scriptEvent);
            }
        }

        /// <summary>Gets scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<string, string> GetScripts()
        {
            Dictionary<string, string> scripts =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                scripts.Add(
                    GetScriptFieldName(scriptEvent),
                    GetScript(scriptEvent));
            }

            return scripts;
        }

        /// <summary>Gets assigned scripts.</summary>
        /// <returns>The value of <c>scripts</c>.</returns>
        public Dictionary<string, string> GetAssignedScripts()
        {
            Dictionary<string, string> scripts =
                new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                if (HasScript(scriptEvent))
                {
                    scripts.Add(
                        GetScriptFieldName(scriptEvent),
                        GetScript(scriptEvent));
                }
            }

            return scripts;
        }

        /// <summary>Gets assigned script references.</summary>
        /// <returns>The value of <c>results</c>.</returns>
        public string[] GetAssignedScriptReferences()
        {
            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string script in GetAssignedScripts().Values)
                references.Add(script);

            string[] results = new string[references.Count];

            references.CopyTo(results);

            Array.Sort(results, StringComparer.OrdinalIgnoreCase);

            return results;
        }

        /// <summary>Copies scripts from.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void CopyScriptsFrom(clsUTPEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                SetScript(
                    scriptEvent,
                    source.GetScript(scriptEvent));
            }
        }

        /// <summary>Gets script file name.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid script resource reference..</exception>
        public string GetScriptFileName(
            PlaceableScriptEvent scriptEvent,
            bool compiled)
        {
            string script = GetScript(scriptEvent);

            if (String.IsNullOrEmpty(script))
                return String.Empty;

            if (!IsValidResRef(script, false))
                throw new InvalidDataException(
                    "Invalid script resource reference.");

            return script + (compiled ? ".ncs" : ".nss");
        }

        /// <summary>Gets script file path.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetScriptFilePath(
            PlaceableScriptEvent scriptEvent,
            string directory,
            bool compiled)
        {
            string fileName =
                GetScriptFileName(scriptEvent, compiled);

            if (String.IsNullOrEmpty(fileName))
                return String.Empty;

            return Path.Combine(directory, fileName);
        }

        /// <summary>Performs the script file exists operation.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ScriptFileExists(
            PlaceableScriptEvent scriptEvent,
            string directory,
            bool compiled)
        {
            return File.Exists(
                GetScriptFilePath(
                    scriptEvent,
                    directory,
                    compiled));
        }

        #endregion

        #region Inventory System

        /// <summary>Copies inventory item.</summary>
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>item.Clone()</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
        private static InventoryItem CopyInventoryItem(
            InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return item.Clone();
        }

        /// <summary>Loads inventory from resource.</summary>
        private void LoadInventoryFromResource()
        {
            _inventory.Clear();

            if (!_utp.VerifyNodeExists("ItemList"))
                return;

            int count = _utp.GetListItemCount("ItemList");

            for (int i = 0; i < count; i++)
            {
                string path = String.Format(
                    CultureInfo.InvariantCulture,
                    "ItemList({0}).",
                    i);

                string resourceReference =
                    ReadString(path + "InventoryRes");

                bool droppable =
                    !_utp.VerifyNodeExists(path + "Dropable") ||
                    ReadBoolean(path + "Dropable");

                AddInventoryItemInternal(
                    resourceReference,
                    1,
                    droppable);
            }
        }

        /// <summary>Adds inventory item internal.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="droppable">The droppable value.</param>
        private void AddInventoryItemInternal(
            string resourceReference,
            int quantity,
            bool droppable)
        {
            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    item.Quantity =
                        checked(item.Quantity + quantity);

                    return;
                }
            }

            InventoryItem newItem = new InventoryItem();

            newItem.ResRef = resourceReference;
            newItem.Quantity = quantity;
            newItem.Droppable = droppable;

            _inventory.Add(newItem);
        }

        /// <summary>Performs the notify inventory changed operation.</summary>
        private void NotifyInventoryChanged()
        {
            _inventoryModified = true;

            RaiseEvent(InventoryChanged);
            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Gets inventory items.</summary>
        /// <returns>The value of <c>items</c>.</returns>
        public List<InventoryItem> GetInventoryItems()
        {
            List<InventoryItem> items =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
                items.Add(CopyInventoryItem(item));

            return items;
        }

        /// <summary>Gets inventory item.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>CopyInventoryItem(_inventory[index])</c>.</returns>
        public InventoryItem GetInventoryItem(int index)
        {
            return CopyInventoryItem(_inventory[index]);
        }

        /// <summary>Finds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="droppable">The droppable value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindInventoryItem(
            string resourceReference,
            bool droppable)
        {
            for (int i = 0; i < _inventory.Count; i++)
            {
                InventoryItem item = _inventory[i];

                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Evaluates the ContainsInventoryItem predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ContainsInventoryItem(
            string resourceReference)
        {
            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Gets inventory quantity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>quantity</c>.</returns>
        public int GetInventoryQuantity(
            string resourceReference)
        {
            int quantity = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    quantity = checked(
                        quantity + item.Quantity);
                }
            }

            return quantity;
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        public void AddInventoryItem(
            string resourceReference)
        {
            AddInventoryItem(
                resourceReference,
                1,
                true);
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="droppable">The droppable value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid inventory resource reference..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The inventory exceeds the supported position range..</exception>
        public void AddInventoryItem(
            string resourceReference,
            int quantity,
            bool droppable)
        {
            if (!IsValidResRef(resourceReference, false))
                throw new ArgumentException(
                    "Invalid inventory resource reference.",
                    "resourceReference");

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException("quantity");

            if ((long)InventoryItemCount + quantity >
                UInt16.MaxValue + 1L)
            {
                throw new InvalidOperationException(
                    "The inventory exceeds the supported position range.");
            }

            AddInventoryItemInternal(
                resourceReference,
                quantity,
                droppable);

            HasInventory = true;

            NotifyInventoryChanged();
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="item">The item value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
        public void AddInventoryItem(InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            AddInventoryItem(
                item.ResRef,
                item.Quantity,
                item.Droppable);
        }

        /// <summary>Sets inventory quantity.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The inventory exceeds the supported position range..</exception>
        public void SetInventoryQuantity(
            int index,
            int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException("quantity");

            InventoryItem item = _inventory[index];

            long total =
                (long)InventoryItemCount -
                item.Quantity +
                quantity;

            if (total > UInt16.MaxValue + 1L)
                throw new InvalidOperationException(
                    "The inventory exceeds the supported position range.");

            if (item.Quantity == quantity)
                return;

            item.Quantity = quantity;

            NotifyInventoryChanged();
        }

        /// <summary>Sets inventory item droppable.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="droppable">The droppable value.</param>
        public void SetInventoryItemDroppable(
            int index,
            bool droppable)
        {
            if (_inventory[index].Droppable == droppable)
                return;

            _inventory[index].Droppable = droppable;

            NotifyInventoryChanged();
        }

        /// <summary>Removes inventory item at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveInventoryItemAt(int index)
        {
            _inventory.RemoveAt(index);

            NotifyInventoryChanged();
        }

        /// <summary>Removes inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="droppable">The droppable value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveInventoryItem(
            string resourceReference,
            bool droppable)
        {
            int index = FindInventoryItem(
                resourceReference,
                droppable);

            if (index < 0)
                return false;

            RemoveInventoryItemAt(index);

            return true;
        }

        /// <summary>Removes inventory items.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int RemoveInventoryItems(
            string resourceReference)
        {
            int removed = _inventory.RemoveAll(
                delegate(InventoryItem item)
                {
                    return String.Equals(
                        item.ResRef,
                        resourceReference,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (removed > 0)
                NotifyInventoryChanged();

            return removed;
        }

        /// <summary>Moves inventory item.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: sourceIndex; destinationIndex.</exception>
        public void MoveInventoryItem(
            int sourceIndex,
            int destinationIndex)
        {
            if (sourceIndex < 0 ||
                sourceIndex >= _inventory.Count)
                throw new ArgumentOutOfRangeException("sourceIndex");

            if (destinationIndex < 0 ||
                destinationIndex >= _inventory.Count)
                throw new ArgumentOutOfRangeException("destinationIndex");

            if (sourceIndex == destinationIndex)
                return;

            InventoryItem item = _inventory[sourceIndex];

            _inventory.RemoveAt(sourceIndex);
            _inventory.Insert(destinationIndex, item);

            NotifyInventoryChanged();
        }

        /// <summary>Clears inventory.</summary>
        public void ClearInventory()
        {
            if (_inventory.Count == 0)
                return;

            _inventory.Clear();

            NotifyInventoryChanged();
        }

        /// <summary>Performs the enable inventory operation.</summary>
        public void EnableInventory()
        {
            HasInventory = true;
        }

        /// <summary>Performs the disable inventory operation.</summary>
        /// <param name="clearItems">The clear items value.</param>
        public void DisableInventory(bool clearItems)
        {
            if (clearItems)
                ClearInventory();

            HasInventory = false;
        }

        /// <summary>Sets inventory items.</summary>
        /// <param name="items">The items value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: items.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The inventory contains an invalid item.; The inventory exceeds the supported position range..</exception>
        public void SetInventoryItems(
            IEnumerable<InventoryItem> items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            List<InventoryItem> replacement =
                new List<InventoryItem>();

            long total = 0;

            foreach (InventoryItem item in items)
            {
                if (item == null ||
                    !IsValidResRef(item.ResRef, false) ||
                    item.Quantity <= 0)
                {
                    throw new ArgumentException(
                        "The inventory contains an invalid item.",
                        "items");
                }

                total += item.Quantity;

                if (total > UInt16.MaxValue + 1L)
                    throw new ArgumentException(
                        "The inventory exceeds the supported position range.",
                        "items");

                replacement.Add(CopyInventoryItem(item));
            }

            _inventory.Clear();
            _inventory.AddRange(replacement);

            if (_inventory.Count > 0)
                HasInventory = true;

            NotifyInventoryChanged();
        }

        /// <summary>Copies inventory from.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void CopyInventoryFrom(clsUTPEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            SetInventoryItems(source.GetInventoryItems());
            HasInventory = source.HasInventory;
        }

        /// <summary>Resets inventory.</summary>
        public void ResetInventory()
        {
            _inventory.Clear();

            foreach (InventoryItem item in _originalInventory)
                _inventory.Add(CopyInventoryItem(item));

            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(PlaceableChanged);
        }

        #endregion

        #region Inventory Editor Integration

        /// <summary>Creates inventory editor.</summary>
        /// <returns>The value of <c>editor</c>.</returns>
        public clsInventoryEditor CreateInventoryEditor()
        {
            clsInventoryEditor editor =
                new clsInventoryEditor(_kotorVersionIndex);

            editor.ConfigureForPlaceableEditorUse();

            foreach (InventoryItem item in _inventory)
            {
                for (int i = 0; i < item.Quantity; i++)
                {
                    editor.AddPackItem(
                        item.ResRef,
                        item.Droppable);
                }
            }

            return editor;
        }

        /// <summary>Applies inventory editor.</summary>
        /// <param name="editor">The editor value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: editor.</exception>
        public void ApplyInventoryEditor(
            clsInventoryEditor editor)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");

            List<InventoryItem> items =
                new List<InventoryItem>();

            foreach (InventoryItem item
                     in editor.GetPackItemsList())
            {
                items.Add(CopyInventoryItem(item));
            }

            SetInventoryItems(items);
        }

        #endregion

        #region Localization System

        /// <summary>Normalizes description.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeDescription(string value)
        {
            if (value == null)
                return String.Empty;

            return value
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        /// <summary>Gets windows description.</summary>
        /// <returns>The value of <c>Description.Replace(&quot;&#92;n&quot;, &quot;&#92;r&#92;n&quot;)</c>.</returns>
        public string GetWindowsDescription()
        {
            return Description.Replace("\n", "\r\n");
        }

        /// <summary>Sets name language.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        public void SetNameLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException("languageID");

            if (_nameLang == languageID)
                return;

            _nameLang = languageID;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Sets description language.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        public void SetDescriptionLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException("languageID");

            if (_descriptionLang == languageID)
                return;

            _descriptionLang = languageID;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Resets name language.</summary>
        public void ResetNameLanguage()
        {
            SetNameLanguage(_originalNameLang);
        }

        /// <summary>Resets description language.</summary>
        public void ResetDescriptionLanguage()
        {
            SetDescriptionLanguage(_originalDescriptionLang);
        }

        #endregion

        #region Change Tracking System

        /// <summary>Performs the capture original values operation.</summary>
        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (KeyValuePair<string, object> entry in _values)
                _originalValues.Add(entry.Key, entry.Value);

            _originalInventory.Clear();

            foreach (InventoryItem item in _inventory)
                _originalInventory.Add(CopyInventoryItem(item));

            _originalNameLang = _nameLang;
            _originalDescriptionLang = _descriptionLang;

            _nameModified = false;
            _descriptionModified = false;
            _inventoryModified = false;
        }

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsFieldModified(string fieldName)
        {
            if (fieldName == "ItemList")
                return _inventoryModified;

            if (fieldName == "LocName" && _nameModified)
                return true;

            if (fieldName == "Description" &&
                _descriptionModified)
                return true;

            object originalValue;
            object currentValue;

            if (!_originalValues.TryGetValue(
                fieldName,
                out originalValue))
                return false;

            if (!_values.TryGetValue(
                fieldName,
                out currentValue))
                return false;

            return !Object.Equals(
                originalValue,
                currentValue);
        }

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetModifiedFields()
        {
            List<string> fields = new List<string>();

            foreach (string fieldName in _values.Keys)
            {
                if (IsFieldModified(fieldName))
                    fields.Add(fieldName);
            }

            if (_inventoryModified)
                fields.Add("ItemList");

            if (_nameLang != _originalNameLang)
                fields.Add("NameLanguageID");

            if (_descriptionLang != _originalDescriptionLang)
                fields.Add("DescriptionLanguageID");

            fields.Sort(StringComparer.Ordinal);

            return fields.ToArray();
        }

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public object GetOriginalFieldValue(string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                throw new KeyNotFoundException(fieldName);
            }

            return value;
        }

        /// <summary>Resets field.</summary>
        /// <param name="fieldName">The field name value.</param>
        public void ResetField(string fieldName)
        {
            if (fieldName == "ItemList")
            {
                ResetInventory();
                return;
            }

            if (fieldName == "NameLanguageID")
            {
                ResetNameLanguage();
                return;
            }

            if (fieldName == "DescriptionLanguageID")
            {
                ResetDescriptionLanguage();
                return;
            }

            object originalValue =
                GetOriginalFieldValue(fieldName);

            _values[fieldName] = originalValue;

            if (fieldName == "LocName")
                _nameModified = false;

            if (fieldName == "Description")
                _descriptionModified = false;

            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            _values.Clear();

            foreach (KeyValuePair<string, object> entry
                     in _originalValues)
            {
                _values.Add(entry.Key, entry.Value);
            }

            _inventory.Clear();

            foreach (InventoryItem item in _originalInventory)
                _inventory.Add(CopyInventoryItem(item));

            _nameLang = _originalNameLang;
            _descriptionLang = _originalDescriptionLang;

            _nameModified = false;
            _descriptionModified = false;
            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(ChangesReset);
            RaiseEvent(PlaceableChanged);
        }

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(
            string value,
            bool allowEmpty)
        {
            if (String.IsNullOrEmpty(value))
                return allowEmpty;

            if (value.Length > MaximumResRefLength)
                return false;

            foreach (char character in value)
            {
                bool valid =
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!valid)
                    return false;
            }

            return true;
        }

        /// <summary>Validates range.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="minimum">The minimum value.</param>
        /// <param name="maximum">The maximum value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidateRange(
            int value,
            int minimum,
            int maximum,
            string parameterName)
        {
            if (value < minimum || value > maximum)
                throw new ArgumentOutOfRangeException(
                    parameterName);
        }

        /// <summary>Validates existing field type.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="errors">The errors value.</param>
        private void ValidateExistingFieldType(
            string fieldName,
            List<string> errors)
        {
            object original = ReadNode(fieldName);

            if (original == null)
                return;

            try
            {
                Convert.ChangeType(
                    _values[fieldName],
                    original.GetType(),
                    CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                errors.Add(
                    fieldName +
                    " exceeds the original GFF field range.");
            }
            catch (InvalidCastException)
            {
                errors.Add(
                    fieldName +
                    " is incompatible with its original GFF field type.");
            }
            catch (FormatException)
            {
                errors.Add(
                    fieldName +
                    " contains an invalid value.");
            }
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (!IsValidResRef(TemplateResRef, false))
                errors.Add("TemplateResRef is invalid.");

            if (!IsValidResRef(Conversation, true))
                errors.Add("Conversation resource reference is invalid.");

            if (!IsAppearanceValid)
                errors.Add("Appearance ID is outside the valid range.");

            if (HitPoints < 0)
                errors.Add("Hit points cannot be negative.");

            if (Hardness < 0)
                errors.Add("Hardness cannot be negative.");

            if (Fortitude < 0 || Reflex < 0 || Will < 0)
                errors.Add("Saving throws cannot be negative.");

            if (OpenLockDC < 0 || CloseLockDC < 0)
                errors.Add("Lock difficulty classes cannot be negative.");

            if (TrapDetectDC < 0 || DisarmDC < 0)
                errors.Add("Trap difficulty classes cannot be negative.");

            if (TrapType < 0 || TrapType > Byte.MaxValue)
                errors.Add("Trap type is outside the BYTE range.");

            if (KeyRequired && !HasKey)
                errors.Add("A required key has no key tag.");

            if (AutoRemoveKey && !HasKey)
                errors.Add("Automatic key removal requires a key tag.");

            if (IsFieldModified("Static") && !SupportsStatic)
                errors.Add("The resource does not support Static.");

            if (IsFieldModified("Min1HP") &&
                !SupportsMinimumOneHitPoint)
            {
                errors.Add("The resource does not support Min1HP.");
            }

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                if (!IsValidResRef(
                    GetScript(scriptEvent),
                    true))
                {
                    errors.Add(
                        GetScriptFieldName(scriptEvent) +
                        " contains an invalid resource reference.");
                }
            }

            long inventoryCount = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (!IsValidResRef(item.ResRef, false))
                    errors.Add("Invalid inventory resource reference.");

                if (item.Quantity <= 0)
                    errors.Add("Invalid inventory item quantity.");

                inventoryCount += item.Quantity;
            }

            if (inventoryCount > UInt16.MaxValue + 1L)
                errors.Add("Inventory position range exceeded.");

            foreach (string fieldName in _values.Keys)
            {
                if (fieldName == "LocName" ||
                    fieldName == "Description")
                    continue;

                if (!IsFieldModified(fieldName))
                    continue;

                if (!_utp.VerifyNodeExists(fieldName))
                {
                    errors.Add(
                        "Missing GFF field: " + fieldName);

                    continue;
                }

                ValidateExistingFieldType(fieldName, errors);
            }

            if (_nameModified &&
                !_utp.VerifyNodeExists("LocName"))
            {
                errors.Add("Missing localized name field.");
            }

            if (_descriptionModified &&
                !_utp.VerifyNodeExists("Description"))
            {
                errors.Add("Missing localized description field.");
            }

            return errors.ToArray();
        }

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings.ToArray()</c>.</returns>
        public string[] GetValidationWarnings()
        {
            List<string> warnings = new List<string>();

            if (!HasAppearanceTable)
                warnings.Add("The placeables.2da table is not loaded.");

            if (!HasTag)
                warnings.Add("The placeable does not have a tag.");

            if (!HasInventory && HasInventoryItems)
                warnings.Add("Inventory items exist but HasInventory is disabled.");

            if (Locked && !Lockable)
                warnings.Add("The placeable is locked but is not lockable.");

            if (TrapFlag && !TrapDetectable && !TrapDisarmable)
                warnings.Add("The trap is neither detectable nor disarmable.");

            if (!HasTalkTable)
                warnings.Add("Talk table references cannot be resolved.");

            return warnings.ToArray();
        }

        /// <summary>Validates placeable.</summary>
        /// <returns>The value of <c>GetValidationErrors().Length == 0</c>.</returns>
        public bool ValidatePlaceable()
        {
            return GetValidationErrors().Length == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(Environment.NewLine, errors));
            }
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetValidationInformation()
        {
            StringBuilder builder = new StringBuilder();

            string[] errors = GetValidationErrors();
            string[] warnings = GetValidationWarnings();

            builder.AppendLine(
                errors.Length == 0
                ? "Validation successful."
                : "Validation failed.");

            foreach (string error in errors)
                builder.AppendLine("ERROR: " + error);

            foreach (string warning in warnings)
                builder.AppendLine("WARNING: " + warning);

            return builder.ToString();
        }

        #endregion

        #region GFF Serialization System

        /// <summary>Evaluates the HasGFFField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_utp.VerifyNodeExists(fieldName)</c>.</returns>
        public bool HasGFFField(string fieldName)
        {
            return _utp.VerifyNodeExists(fieldName);
        }

        /// <summary>Writes modified field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private void WriteModifiedField(string fieldName)
        {
            if (!IsFieldModified(fieldName))
                return;

            if (!_utp.VerifyNodeExists(fieldName))
                throw new InvalidOperationException(
                    "Missing GFF field: " + fieldName);

            object value = _values[fieldName];
            object originalValue = _utp.GetNodeValue(fieldName);

            if (originalValue != null)
            {
                value = Convert.ChangeType(
                    value,
                    originalValue.GetType(),
                    CultureInfo.InvariantCulture);
            }

            _utp.SetNodeValue(fieldName, value);
        }

        /// <summary>Builds inventory structures.</summary>
        /// <returns>The value of <c>structures</c>.</returns>
        private List<GFF_Struct> BuildInventoryStructures()
        {
            List<GFF_Struct> structures =
                new List<GFF_Struct>();

            int position = 0;

            foreach (InventoryItem item in _inventory)
            {
                for (int i = 0; i < item.Quantity; i++)
                {
                    GFF_Struct structure = new GFF_Struct();

                    structure.type = position;
                    structure.fieldCount = 4;
                    structure.fields = new GFF_Field[4];

                    structure.fields[0] = new GFF_Field(
                        GFFField.GFF_CResRef,
                        "InventoryRes",
                        item.ResRef);

                    structure.fields[1] = new GFF_Field(
                        GFFField.GFF_word,
                        "Repos_PosX",
                        checked((ushort)position));

                    structure.fields[2] = new GFF_Field(
                        GFFField.GFF_word,
                        "Repos_PosY",
                        (ushort)0);

                    structure.fields[3] = new GFF_Field(
                        GFFField.GFF_byte,
                        "Dropable",
                        item.Droppable ? (byte)1 : (byte)0);

                    structures.Add(structure);

                    position++;
                }
            }

            return structures;
        }

        /// <summary>Writes inventory.</summary>
        private void WriteInventory()
        {
            if (!_inventoryModified)
                return;

            List<GFF_Struct> structures =
                BuildInventoryStructures();

            if (!_utp.VerifyNodeExists("ItemList"))
            {
                if (structures.Count == 0)
                    return;

                _utp.CreateList(String.Empty, "ItemList");
            }
            else
            {
                _utp.ClearListElements("ItemList");
            }

            foreach (GFF_Struct structure in structures)
            {
                _utp.AddListElement(
                    "ItemList",
                    structure);
            }
        }

        /// <summary>Sets gff node values.</summary>
        private void SetGFFNodeValues()
        {
            Validate();

            foreach (string fieldName in _values.Keys)
            {
                if (fieldName == "LocName" ||
                    fieldName == "Description")
                    continue;

                WriteModifiedField(fieldName);
            }

            if (_nameModified)
            {
                _utp.SetCExoLocStringNodeValue(
                    "LocName",
                    LocalizedName,
                    _nameLang);
            }

            if (_descriptionModified)
            {
                _utp.SetCExoLocStringNodeValue(
                    "Description",
                    NormalizeDescription(Description),
                    _descriptionLang);
            }

            WriteInventory();
        }

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();
            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_utp</c>.</returns>
        public clsUTP BuildResource()
        {
            ApplyChanges();

            return _utp;
        }

        #endregion

        #region File Management System

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filePath.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The file must have a .utp extension..</exception>
        public void SetEditingFilePath(string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utp extension.",
                    "filePath");
            }

            _editingFilePath = fullPath;
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Direct editing requires a file path..</exception>
        public void SetDirectEditMode(bool enabled)
        {
            if (enabled && !HasEditingPath)
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");

            _isDirectEdit = enabled;
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        /// <summary>Clears editing file path.</summary>
        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;
            _isDirectEdit = false;
        }

        #endregion

        #region Saving System

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No editing file path has been specified..</exception>
        public void Save()
        {
            if (!HasEditingPath)
                throw new InvalidOperationException(
                    "No editing file path has been specified.");

            Save(_editingFilePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(string filePath)
        {
            Save(filePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filePath.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The file must have a .utp extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The destination file already exists..</exception>
        public void Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utp extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(directory);

            if (File.Exists(fullPath) && !overwrite)
                throw new IOException(
                    "The destination file already exists.");

            Validate();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") +
                ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _utp.WriteFile(
                    temporaryPath,
                    ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                        throw new IOException(
                            "The destination file already exists.");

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

                _editingFilePath = fullPath;

                CaptureOriginalValues();
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }

            RaiseEvent(PlaceableSaved);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(string filePath)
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
        /// <returns>The value of <c>filePath</c>.</returns>
        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            string filePath = Path.Combine(
                directory,
                SuggestedFileName);

            Save(filePath, overwrite);

            return filePath;
        }

        #endregion

        #region Information System

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Placeable Editor - &quot; + GameName</c>.</returns>
        public string GetEditorTitle()
        {
            return "Placeable Editor - " + GameName;
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Placeable Editor - &quot; + name</c>.</returns>
        public string GetEditorTitle(string name)
        {
            return "Placeable Editor - " + name;
        }

        /// <summary>Gets appearance information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetAppearanceInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Appearance ID: " + AppearanceID);
            builder.AppendLine("Appearance: " + AppearanceName);
            builder.AppendLine("Appearance Count: " + AppearanceCount);
            builder.AppendLine("Valid: " + IsAppearanceValid);

            return builder.ToString();
        }

        /// <summary>Gets durability information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetDurabilityInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Hit Points: " + HitPoints);
            builder.AppendLine("Hardness: " + Hardness);
            builder.AppendLine("Plot: " + Plot);
            builder.AppendLine("Static: " + Static);
            builder.AppendLine("Minimum One HP: " + MinimumOneHitPoint);
            builder.AppendLine("Fortitude: " + Fortitude);
            builder.AppendLine("Reflex: " + Reflex);
            builder.AppendLine("Will: " + Will);

            return builder.ToString();
        }

        /// <summary>Gets lock information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetLockInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Locked: " + Locked);
            builder.AppendLine("Lockable: " + Lockable);
            builder.AppendLine("Open Lock DC: " + OpenLockDC);
            builder.AppendLine("Close Lock DC: " + CloseLockDC);
            builder.AppendLine("Key Required: " + KeyRequired);
            builder.AppendLine("Key Tag: " + KeyName);
            builder.AppendLine("Auto Remove Key: " + AutoRemoveKey);

            return builder.ToString();
        }

        /// <summary>Gets trap information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetTrapInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Trapped: " + TrapFlag);
            builder.AppendLine("Trap Type: " + TrapType);
            builder.AppendLine("Detectable: " + TrapDetectable);
            builder.AppendLine("Detection DC: " + TrapDetectDC);
            builder.AppendLine("Disarmable: " + TrapDisarmable);
            builder.AppendLine("Disarm DC: " + DisarmDC);
            builder.AppendLine("One Shot: " + TrapOneShot);

            return builder.ToString();
        }

        /// <summary>Gets script information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetScriptInformation()
        {
            StringBuilder builder = new StringBuilder();

            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                builder.AppendLine(
                    GetScriptFieldName(scriptEvent) +
                    ": " +
                    GetScript(scriptEvent));
            }

            return builder.ToString();
        }

        /// <summary>Gets inventory information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInventoryInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Has Inventory: " + HasInventory);
            builder.AppendLine("Inventory Entries: " + InventoryEntryCount);
            builder.AppendLine("Total Items: " + InventoryItemCount);

            foreach (InventoryItem item in _inventory)
            {
                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "{0} x{1} | Droppable: {2}",
                    item.ResRef,
                    item.Quantity,
                    item.Droppable);

                builder.AppendLine();
            }

            return builder.ToString();
        }

        /// <summary>Gets placeable information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetPlaceableInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("PLACEABLE RESOURCE");
            builder.AppendLine("==================");
            builder.AppendLine("Game: " + GameName);
            builder.AppendLine("Name: " + LocalizedName);
            builder.AppendLine("Tag: " + Tag);
            builder.AppendLine("Template: " + TemplateResRef);
            builder.AppendLine("Faction: " + Faction);
            builder.AppendLine("Type: " + Type);
            builder.AppendLine("Animation State: " + AnimationState);
            builder.AppendLine("Conversation: " + Conversation);
            builder.AppendLine("Interruptible: " + Interruptible);
            builder.AppendLine("Usable: " + Usable);
            builder.AppendLine("Party Interact: " + PartyInteract);
            builder.AppendLine("Name Language: " + NameLang);
            builder.AppendLine("Description Language: " + DescriptionLang);

            builder.AppendLine();
            builder.AppendLine("APPEARANCE");
            builder.AppendLine(GetAppearanceInformation());

            builder.AppendLine("DURABILITY");
            builder.AppendLine(GetDurabilityInformation());

            builder.AppendLine("LOCK SETTINGS");
            builder.AppendLine(GetLockInformation());

            builder.AppendLine("TRAP SETTINGS");
            builder.AppendLine(GetTrapInformation());

            builder.AppendLine("EVENT SCRIPTS");
            builder.AppendLine(GetScriptInformation());

            builder.AppendLine("INVENTORY");
            builder.AppendLine(GetInventoryInformation());

            builder.AppendLine("DESCRIPTION");
            builder.AppendLine(Description);

            builder.AppendLine();
            builder.AppendLine("COMMENT");
            builder.AppendLine(Comment);

            builder.AppendLine();
            builder.AppendLine("VALIDATION");
            builder.AppendLine(GetValidationInformation());

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>GetPlaceableInformation()</c>.</returns>
        public string GetInformation()
        {
            return GetPlaceableInformation();
        }

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_utp.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _utp.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetPlaceableInformation(),
                Encoding.UTF8);
        }

        /// <summary>Exports gff information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportGFFInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetPlaceableInformation()</c>.</returns>
        public override string ToString()
        {
            return GetPlaceableInformation();
        }

        #endregion
    }
}
