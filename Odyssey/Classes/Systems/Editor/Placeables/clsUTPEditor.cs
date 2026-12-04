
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
    public sealed class clsUTPEditor
    {
        #region Constants

        public const string ResourceExtension = ".utp";
        public const string ResourceSignature = "UTP";
        public const string AppearanceTableName = "placeables";
        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;

        #endregion

        #region Fields

        private readonly clsUTP _utp;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(StringComparer.Ordinal);

        private readonly List<PlaceableAppearanceEntry> _appearances =
            new List<PlaceableAppearanceEntry>();

        private readonly List<InventoryItem> _inventory =
            new List<InventoryItem>();

        private readonly List<InventoryItem> _originalInventory =
            new List<InventoryItem>();

        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        private Func<string, byte[]> _resourceLoader;

        private string _gameDirectory = String.Empty;
        private string _editingFilePath = String.Empty;

        private bool _useOverrideFiles = true;
        private bool _isDirectEdit;
        private bool _appearancesLoaded;
        private bool _inventoryModified;
        private bool _nameModified;
        private bool _descriptionModified;

        private int _nameLang;
        private int _descriptionLang;
        private int _originalNameLang;
        private int _originalDescriptionLang;

        #endregion

        #region Events

        public event EventHandler PlaceableChanged;
        public event EventHandler PlaceableLoaded;
        public event EventHandler PlaceableSaved;
        public event EventHandler InventoryChanged;
        public event EventHandler AppearancesLoaded;
        public event EventHandler ChangesApplied;
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        public clsUTPEditor(int kotorVersionIndex)
            : this(new clsUTP(kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex)
            : this(utp, kotorVersionIndex, null, false, String.Empty)
        {
        }

        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(utp, kotorVersionIndex,
                   dialogTlk, false, String.Empty)
        {
        }

        public clsUTPEditor(
            clsUTP utp,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(utp, kotorVersionIndex,
                   null, isDirectEdit, editingPath)
        {
        }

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

        public clsUTPEditor(
            string filePath,
            int kotorVersionIndex)
            : this(new clsUTP(filePath, kotorVersionIndex),
                   kotorVersionIndex, null, true, filePath)
        {
        }

        public clsUTPEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(new clsUTP(filePath, kotorVersionIndex),
                   kotorVersionIndex, dialogTlk, true, filePath)
        {
        }

        public clsUTPEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(new clsUTP(data, kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        public clsUTPEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(new clsUTP(data, kotorVersionIndex),
                   kotorVersionIndex, dialogTlk)
        {
        }

        public clsUTPEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(new clsUTP(stream, kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        public clsUTP UTP
        {
            get { return _utp; }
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
            get { return IsKotor1 ? "KotOR I" : "KotOR II"; }
        }

        public string GameDirectory
        {
            get { return _gameDirectory; }
        }

        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }
        }

        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        #endregion

        #region File Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public string EditingFileName
        {
            get
            {
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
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

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        public bool IsValid
        {
            get { return GetValidationErrors().Length == 0; }
        }

        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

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

        public string TemplateResRef
        {
            get { return GetValue<string>("TemplateResRef"); }
            set { SetValue("TemplateResRef", value ?? String.Empty); }
        }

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

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        public string Tag
        {
            get { return GetValue<string>("Tag"); }
            set { SetValue("Tag", value ?? String.Empty); }
        }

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

        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set { SetValue("Comment", value ?? String.Empty); }
        }

        public string Conversation
        {
            get { return GetValue<string>("Conversation"); }
            set { SetValue("Conversation", value ?? String.Empty); }
        }

        public uint Faction
        {
            get { return GetValue<uint>("Faction"); }
            set { SetValue("Faction", value); }
        }

        public int AnimationState
        {
            get { return GetValue<int>("AnimationState"); }
            set { SetValue("AnimationState", value); }
        }

        public int Type
        {
            get { return GetValue<int>("Type"); }
            set { SetValue("Type", value); }
        }

        public bool Interruptible
        {
            get { return GetValue<bool>("Interruptable"); }
            set { SetValue("Interruptable", value); }
        }

        public bool Interruptable
        {
            get { return Interruptible; }
            set { Interruptible = value; }
        }

        public bool PartyInteract
        {
            get { return GetValue<bool>("PartyInteract"); }
            set { SetValue("PartyInteract", value); }
        }

        public bool Usable
        {
            get { return GetValue<bool>("Useable"); }
            set { SetValue("Useable", value); }
        }

        public bool Useable
        {
            get { return Usable; }
            set { Usable = value; }
        }

        public bool HasName
        {
            get { return !String.IsNullOrWhiteSpace(Name); }
        }

        public bool HasTag
        {
            get { return !String.IsNullOrWhiteSpace(Tag); }
        }

        public bool HasDescription
        {
            get { return !String.IsNullOrWhiteSpace(Description); }
        }

        public bool HasConversation
        {
            get { return !String.IsNullOrWhiteSpace(Conversation); }
        }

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

        public int AppearanceID
        {
            get { return GetValue<int>("Appearance"); }
            set { SetValue("Appearance", value); }
        }

        public int Appearance
        {
            get { return AppearanceID; }
            set { AppearanceID = value; }
        }

        public int AppearanceCount
        {
            get { return _appearances.Count; }
        }

        public bool HasAppearanceTable
        {
            get { return _appearancesLoaded; }
        }

        public IList<PlaceableAppearanceEntry> Appearances
        {
            get { return _appearances.AsReadOnly(); }
        }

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

        public bool ComboBoxSettingError
        {
            get { return !IsAppearanceValid; }
        }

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

        public bool Plot
        {
            get { return GetValue<bool>("Plot"); }
            set { SetValue("Plot", value); }
        }

        public bool Static
        {
            get { return GetValue<bool>("Static"); }
            set { SetValue("Static", value); }
        }

        public bool MinimumOneHitPoint
        {
            get { return GetValue<bool>("Min1HP"); }
            set { SetValue("Min1HP", value); }
        }

        public bool Min1HP
        {
            get { return MinimumOneHitPoint; }
            set { MinimumOneHitPoint = value; }
        }

        public int Hardness
        {
            get { return GetValue<int>("Hardness"); }
            set { SetValue("Hardness", value); }
        }

        public int HitPoints
        {
            get { return GetValue<int>("HP"); }
            set { SetValue("HP", value); }
        }

        public int HP
        {
            get { return HitPoints; }
            set { HitPoints = value; }
        }

        public int Fortitude
        {
            get { return GetValue<int>("Fort"); }
            set { SetValue("Fort", value); }
        }

        public int Reflex
        {
            get { return GetValue<int>("Ref"); }
            set { SetValue("Ref", value); }
        }

        public int Will
        {
            get { return GetValue<int>("Will"); }
            set { SetValue("Will", value); }
        }

        public bool SupportsStatic
        {
            get { return _utp.VerifyNodeExists("Static"); }
        }

        public bool SupportsMinimumOneHitPoint
        {
            get { return _utp.VerifyNodeExists("Min1HP"); }
        }

        public bool IsPlotProtected
        {
            get { return Plot; }
        }

        #endregion

        #region Lock Properties

        public bool Locked
        {
            get { return GetValue<bool>("Locked"); }
            set { SetValue("Locked", value); }
        }

        public bool Lockable
        {
            get { return GetValue<bool>("Lockable"); }
            set { SetValue("Lockable", value); }
        }

        public bool AutoRemoveKey
        {
            get { return GetValue<bool>("AutoRemoveKey"); }
            set { SetValue("AutoRemoveKey", value); }
        }

        public bool KeyRequired
        {
            get { return GetValue<bool>("KeyRequired"); }
            set { SetValue("KeyRequired", value); }
        }

        public int OpenLockDC
        {
            get { return GetValue<int>("OpenLockDC"); }
            set { SetValue("OpenLockDC", value); }
        }

        public int CloseLockDC
        {
            get { return GetValue<int>("CloseLockDC"); }
            set { SetValue("CloseLockDC", value); }
        }

        public string KeyName
        {
            get { return GetValue<string>("KeyName"); }
            set { SetValue("KeyName", value ?? String.Empty); }
        }

        public bool LockSettingsEnabled
        {
            get { return Locked || Lockable; }
        }

        public bool OpenLockSettingsEnabled
        {
            get { return Locked || Lockable; }
        }

        public bool CloseLockSettingsEnabled
        {
            get { return Lockable; }
        }

        public bool HasKey
        {
            get { return !String.IsNullOrWhiteSpace(KeyName); }
        }

        #endregion

        #region Trap Properties

        public bool TrapDetectable
        {
            get { return GetValue<bool>("TrapDetectable"); }
            set { SetValue("TrapDetectable", value); }
        }

        public int TrapDetectDC
        {
            get { return GetValue<int>("TrapDetectDC"); }
            set { SetValue("TrapDetectDC", value); }
        }

        public bool TrapDisarmable
        {
            get { return GetValue<bool>("TrapDisarmable"); }
            set { SetValue("TrapDisarmable", value); }
        }

        public int DisarmDC
        {
            get { return GetValue<int>("DisarmDC"); }
            set { SetValue("DisarmDC", value); }
        }

        public bool TrapFlag
        {
            get { return GetValue<bool>("TrapFlag"); }
            set { SetValue("TrapFlag", value); }
        }

        public bool TrapOneShot
        {
            get { return GetValue<bool>("TrapOneShot"); }
            set { SetValue("TrapOneShot", value); }
        }

        public int TrapType
        {
            get { return GetValue<int>("TrapType"); }
            set { SetValue("TrapType", value); }
        }

        public bool IsTrapped
        {
            get { return TrapFlag; }
        }

        public bool TrapSettingsEnabled
        {
            get { return TrapFlag; }
        }

        #endregion

        #region Script Properties

        public string OnClosed
        {
            get { return GetScript(PlaceableScriptEvent.OnClosed); }
            set { SetScript(PlaceableScriptEvent.OnClosed, value); }
        }

        public string OnDamaged
        {
            get { return GetScript(PlaceableScriptEvent.OnDamaged); }
            set { SetScript(PlaceableScriptEvent.OnDamaged, value); }
        }

        public string OnDeath
        {
            get { return GetScript(PlaceableScriptEvent.OnDeath); }
            set { SetScript(PlaceableScriptEvent.OnDeath, value); }
        }

        public string OnDisarm
        {
            get { return GetScript(PlaceableScriptEvent.OnDisarm); }
            set { SetScript(PlaceableScriptEvent.OnDisarm, value); }
        }

        public string OnEndDialogue
        {
            get { return GetScript(PlaceableScriptEvent.OnEndDialogue); }
            set { SetScript(PlaceableScriptEvent.OnEndDialogue, value); }
        }

        public string OnHeartbeat
        {
            get { return GetScript(PlaceableScriptEvent.OnHeartbeat); }
            set { SetScript(PlaceableScriptEvent.OnHeartbeat, value); }
        }

        public string OnInvDisturbed
        {
            get { return GetScript(PlaceableScriptEvent.OnInvDisturbed); }
            set { SetScript(PlaceableScriptEvent.OnInvDisturbed, value); }
        }

        public string OnLock
        {
            get { return GetScript(PlaceableScriptEvent.OnLock); }
            set { SetScript(PlaceableScriptEvent.OnLock, value); }
        }

        public string OnMeleeAttacked
        {
            get { return GetScript(PlaceableScriptEvent.OnMeleeAttacked); }
            set { SetScript(PlaceableScriptEvent.OnMeleeAttacked, value); }
        }

        public string OnOpen
        {
            get { return GetScript(PlaceableScriptEvent.OnOpen); }
            set { SetScript(PlaceableScriptEvent.OnOpen, value); }
        }

        public string OnSpellCastAt
        {
            get { return GetScript(PlaceableScriptEvent.OnSpellCastAt); }
            set { SetScript(PlaceableScriptEvent.OnSpellCastAt, value); }
        }

        public string OnTrapTriggered
        {
            get { return GetScript(PlaceableScriptEvent.OnTrapTriggered); }
            set { SetScript(PlaceableScriptEvent.OnTrapTriggered, value); }
        }

        public string OnUnlock
        {
            get { return GetScript(PlaceableScriptEvent.OnUnlock); }
            set { SetScript(PlaceableScriptEvent.OnUnlock, value); }
        }

        public string OnUsed
        {
            get { return GetScript(PlaceableScriptEvent.OnUsed); }
            set { SetScript(PlaceableScriptEvent.OnUsed, value); }
        }

        public string OnUserDefined
        {
            get { return GetScript(PlaceableScriptEvent.OnUserDefined); }
            set { SetScript(PlaceableScriptEvent.OnUserDefined, value); }
        }

        public int AssignedScriptCount
        {
            get { return GetAssignedScripts().Count; }
        }

        public bool HasScripts
        {
            get { return AssignedScriptCount > 0; }
        }

        #endregion

        #region Inventory Properties

        public bool HasInventory
        {
            get { return GetValue<bool>("HasInventory"); }
            set { SetValue("HasInventory", value); }
        }

        public bool HasInventoryItems
        {
            get { return _inventory.Count > 0; }
        }

        public bool HasInventoryList
        {
            get { return _utp.VerifyNodeExists("ItemList"); }
        }

        public int InventoryEntryCount
        {
            get { return _inventory.Count; }
        }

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

        public bool InventoryModified
        {
            get { return _inventoryModified; }
        }

        public IList<InventoryItem> Inventory
        {
            get { return GetInventoryItems().AsReadOnly(); }
        }

        #endregion

        #region Localization Properties

        public int NameLang
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        public int DescriptionLang
        {
            get { return _descriptionLang; }
            set { SetDescriptionLanguage(value); }
        }

        public int NameLanguageID
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        public int DescriptionLanguageID
        {
            get { return _descriptionLang; }
            set { SetDescriptionLanguage(value); }
        }

        #endregion

        #region Change Tracking Properties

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

        private T GetValue<T>(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(fieldName, out value))
                return default(T);

            if (value == null)
                return default(T);

            return (T)value;
        }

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

        private object ReadNode(string fieldName)
        {
            return _utp.VerifyNodeExists(fieldName)
                ? _utp.GetNodeValue(fieldName)
                : null;
        }

        private string ReadString(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToString(value, CultureInfo.InvariantCulture)
                : String.Empty;
        }

        private int ReadInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToInt32(value, CultureInfo.InvariantCulture)
                : 0;
        }

        private uint ReadUnsignedInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToUInt32(value, CultureInfo.InvariantCulture)
                : 0U;
        }

        private bool ReadBoolean(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null &&
                   Convert.ToBoolean(
                       value,
                       CultureInfo.InvariantCulture);
        }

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

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Setup System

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

        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Identity System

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

        public void SetPlaceableName(string name)
        {
            LocalizedName = name;
        }

        public void SetPlaceableName(
            string name,
            int languageID)
        {
            SetNameLanguage(languageID);

            _nameModified = true;

            LocalizedName = name;

            RaiseEvent(PlaceableChanged);
        }

        public void SetDescription(
            string description,
            int languageID)
        {
            SetDescriptionLanguage(languageID);

            _descriptionModified = true;

            Description = description;

            RaiseEvent(PlaceableChanged);
        }

        public void SetConversation(string resourceReference)
        {
            if (!IsValidResRef(resourceReference, true))
                throw new ArgumentException(
                    "Invalid conversation resource reference.",
                    "resourceReference");

            Conversation = resourceReference;
        }

        public void ClearConversation()
        {
            Conversation = String.Empty;
        }

        public void ClearDescription()
        {
            Description = String.Empty;
        }

        public void ClearComment()
        {
            Comment = String.Empty;
        }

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

        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader)
        {
            ConfigureResourceLoader(
                gameDirectory,
                resourceLoader,
                true);
        }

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

        public int Cached2DACount
        {
            get { return _tableCache.Count; }
        }

        public string[] GetCached2DANames()
        {
            string[] names = new string[_tableCache.Count];

            _tableCache.Keys.CopyTo(names, 0);

            Array.Sort(names, StringComparer.OrdinalIgnoreCase);

            return names;
        }

        public void Clear2DACache()
        {
            _tableCache.Clear();
        }

        #endregion

        #region Appearance System

        public void LoadAppearances()
        {
            LoadAppearances(
                ReadCls2DA(AppearanceTableName));
        }

        public void LoadAppearances(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            LoadAppearances(new cls2DA(data));
        }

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

        public void ClearAppearances()
        {
            _appearances.Clear();
            _appearancesLoaded = false;
        }

        public PlaceableAppearanceEntry GetAppearance(int id)
        {
            if (id < 0 || id >= _appearances.Count)
                throw new ArgumentOutOfRangeException("id");

            return _appearances[id];
        }

        public string GetAppearanceName(int id)
        {
            return GetAppearance(id).Label;
        }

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

        public string[] GetAppearanceNames()
        {
            string[] names = new string[_appearances.Count];

            for (int i = 0; i < _appearances.Count; i++)
                names[i] = _appearances[i].Label;

            return names;
        }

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

        public void SetAppearance(string label)
        {
            PlaceableAppearanceEntry entry =
                FindAppearance(label);

            if (entry == null)
                throw new KeyNotFoundException(
                    "Appearance not found: " + label);

            SetAppearance(entry.ID);
        }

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

        public void EnablePlotProtection()
        {
            Plot = true;
        }

        public void DisablePlotProtection()
        {
            Plot = false;
        }

        public void SetStaticState(bool value)
        {
            if (!SupportsStatic)
                throw new InvalidOperationException(
                    "This resource does not contain Static.");

            Static = value;
        }

        public void ResetSavingThrows()
        {
            SetSavingThrows(0, 0, 0);
        }

        #endregion

        #region Lock System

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

        public void Lock()
        {
            Locked = true;
        }

        public void Unlock()
        {
            Locked = false;
        }

        public void EnableLocking()
        {
            Lockable = true;
        }

        public void DisableLocking()
        {
            Lockable = false;
            Locked = false;
        }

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

        public void ClearKey()
        {
            KeyName = String.Empty;
            KeyRequired = false;
            AutoRemoveKey = false;
        }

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

        public void EnableTrap()
        {
            TrapFlag = true;
        }

        public void DisableTrap()
        {
            TrapFlag = false;
        }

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

        public static PlaceableScriptEvent[] GetSupportedScriptEvents()
        {
            return (PlaceableScriptEvent[])Enum.GetValues(
                typeof(PlaceableScriptEvent));
        }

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

        public string GetScript(
            PlaceableScriptEvent scriptEvent)
        {
            return GetValue<string>(
                GetScriptFieldName(scriptEvent));
        }

        public string GetScript(string eventName)
        {
            return GetScript(ParseScriptEvent(eventName));
        }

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

        public void SetScript(
            string eventName,
            string resourceReference)
        {
            SetScript(
                ParseScriptEvent(eventName),
                resourceReference);
        }

        public bool HasScript(
            PlaceableScriptEvent scriptEvent)
        {
            return !String.IsNullOrWhiteSpace(
                GetScript(scriptEvent));
        }

        public void ClearScript(
            PlaceableScriptEvent scriptEvent)
        {
            SetScript(scriptEvent, String.Empty);
        }

        public void ClearAllScripts()
        {
            foreach (PlaceableScriptEvent scriptEvent
                     in GetSupportedScriptEvents())
            {
                ClearScript(scriptEvent);
            }
        }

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

        private static InventoryItem CopyInventoryItem(
            InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return item.Clone();
        }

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

        private void NotifyInventoryChanged()
        {
            _inventoryModified = true;

            RaiseEvent(InventoryChanged);
            RaiseEvent(PlaceableChanged);
        }

        public List<InventoryItem> GetInventoryItems()
        {
            List<InventoryItem> items =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
                items.Add(CopyInventoryItem(item));

            return items;
        }

        public InventoryItem GetInventoryItem(int index)
        {
            return CopyInventoryItem(_inventory[index]);
        }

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

        public void AddInventoryItem(
            string resourceReference)
        {
            AddInventoryItem(
                resourceReference,
                1,
                true);
        }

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

        public void AddInventoryItem(InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            AddInventoryItem(
                item.ResRef,
                item.Quantity,
                item.Droppable);
        }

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

        public void SetInventoryItemDroppable(
            int index,
            bool droppable)
        {
            if (_inventory[index].Droppable == droppable)
                return;

            _inventory[index].Droppable = droppable;

            NotifyInventoryChanged();
        }

        public void RemoveInventoryItemAt(int index)
        {
            _inventory.RemoveAt(index);

            NotifyInventoryChanged();
        }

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

        public void ClearInventory()
        {
            if (_inventory.Count == 0)
                return;

            _inventory.Clear();

            NotifyInventoryChanged();
        }

        public void EnableInventory()
        {
            HasInventory = true;
        }

        public void DisableInventory(bool clearItems)
        {
            if (clearItems)
                ClearInventory();

            HasInventory = false;
        }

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

        public void CopyInventoryFrom(clsUTPEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            SetInventoryItems(source.GetInventoryItems());
            HasInventory = source.HasInventory;
        }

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

        public static string NormalizeDescription(string value)
        {
            if (value == null)
                return String.Empty;

            return value
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

        public string GetWindowsDescription()
        {
            return Description.Replace("\n", "\r\n");
        }

        public void SetNameLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException("languageID");

            if (_nameLang == languageID)
                return;

            _nameLang = languageID;

            RaiseEvent(PlaceableChanged);
        }

        public void SetDescriptionLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException("languageID");

            if (_descriptionLang == languageID)
                return;

            _descriptionLang = languageID;

            RaiseEvent(PlaceableChanged);
        }

        public void ResetNameLanguage()
        {
            SetNameLanguage(_originalNameLang);
        }

        public void ResetDescriptionLanguage()
        {
            SetDescriptionLanguage(_originalDescriptionLang);
        }

        #endregion

        #region Change Tracking System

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

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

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

        public bool ValidatePlaceable()
        {
            return GetValidationErrors().Length == 0;
        }

        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(Environment.NewLine, errors));
            }
        }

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

        public bool HasGFFField(string fieldName)
        {
            return _utp.VerifyNodeExists(fieldName);
        }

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

        public void ApplyChanges()
        {
            SetGFFNodeValues();
            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        public clsUTP BuildResource()
        {
            ApplyChanges();

            return _utp;
        }

        #endregion

        #region File Management System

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

        public void SetDirectEditMode(bool enabled)
        {
            if (enabled && !HasEditingPath)
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");

            _isDirectEdit = enabled;
        }

        public void SetDirectEditMode(string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;
            _isDirectEdit = false;
        }

        #endregion

        #region Saving System

        public void Save()
        {
            if (!HasEditingPath)
                throw new InvalidOperationException(
                    "No editing file path has been specified.");

            Save(_editingFilePath, true);
        }

        public void Save(string filePath)
        {
            Save(filePath, true);
        }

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

        public void SaveAs(string filePath)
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
            string filePath = Path.Combine(
                directory,
                SuggestedFileName);

            Save(filePath, overwrite);

            return filePath;
        }

        #endregion

        #region Information System

        public string GetEditorTitle()
        {
            return "Placeable Editor - " + GameName;
        }

        public string GetEditorTitle(string name)
        {
            return "Placeable Editor - " + name;
        }

        public string GetAppearanceInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Appearance ID: " + AppearanceID);
            builder.AppendLine("Appearance: " + AppearanceName);
            builder.AppendLine("Appearance Count: " + AppearanceCount);
            builder.AppendLine("Valid: " + IsAppearanceValid);

            return builder.ToString();
        }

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

        public string GetInformation()
        {
            return GetPlaceableInformation();
        }

        public string GetGFFInformation()
        {
            return _utp.ToString();
        }

        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetPlaceableInformation(),
                Encoding.UTF8);
        }

        public void ExportGFFInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetPlaceableInformation();
        }

        #endregion
    }
}
