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
    public sealed class clsUTDEditor
    {
        public const string ResourceExtension = "utd";
        public const string ResourceSignature = "UTD";

        public const int Kotor1 = 0;
        public const int Kotor2 = 1;
        public const int MaximumResRefLength = 16;

        private readonly clsUTD _utd;
        private readonly int _kotorVersionIndex;
        private readonly clsDialogTlk _dialogTlk;
        private readonly Func<string, byte[]> _resourceLoader;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.OrdinalIgnoreCase
            );

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.OrdinalIgnoreCase
            );

        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase
            );

        private readonly List<string> _doorTypes =
            new List<string>();

        private readonly List<string> _factions =
            new List<string>();

        private string _editingFilePath;
        private bool _isDirectEdit;

        private string _localizedName;
        private string _description;

        private string _originalLocalizedName;
        private string _originalDescription;

        private int _nameLanguage;
        private int _descriptionLanguage;

        private int _originalNameLanguage;
        private int _originalDescriptionLanguage;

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

        public event EventHandler Changed;
        public event EventHandler Saved;
        public event EventHandler Reloaded;
        public event EventHandler TablesLoaded;

        #region Constructors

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

        public clsUTDEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTD(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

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

        public clsUTD UTD
        {
            get { return _utd; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == Kotor1; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == Kotor2; }
        }

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public bool HasEditingFilePath
        {
            get
            {
                return !string.IsNullOrEmpty(
                    _editingFilePath
                );
            }
        }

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

        public string TemplateResRef
        {
            get { return GetString("TemplateResRef"); }
            set { SetValue("TemplateResRef", value); }
        }

        public string Tag
        {
            get { return GetString("Tag"); }
            set { SetValue("Tag", value); }
        }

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

        public string Comment
        {
            get { return GetString("Comment"); }
            set { SetValue("Comment", value); }
        }

        #endregion

        #region Appearance Properties

        public int GenericType
        {
            get { return GetInteger("GenericType"); }
            set { SetValue("GenericType", value); }
        }

        public int DoorType
        {
            get { return GenericType; }
            set { GenericType = value; }
        }

        public int Faction
        {
            get { return GetInteger("Faction"); }
            set { SetValue("Faction", value); }
        }

        public bool IsStatic
        {
            get { return GetBoolean("Static"); }
            set { SetValue("Static", value); }
        }

        public int AnimationState
        {
            get { return GetInteger("AnimationState"); }
            set { SetValue("AnimationState", value); }
        }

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

        public ReadOnlyCollection<string> DoorTypes
        {
            get { return _doorTypes.AsReadOnly(); }
        }

        public ReadOnlyCollection<string> Factions
        {
            get { return _factions.AsReadOnly(); }
        }

        public int DoorTypeCount
        {
            get { return _doorTypes.Count; }
        }

        public int FactionCount
        {
            get { return _factions.Count; }
        }

        public bool HasDoorTypes
        {
            get { return _doorTypes.Count > 0; }
        }

        public bool HasFactions
        {
            get { return _factions.Count > 0; }
        }

        #endregion

        #region Durability Properties

        public int Hardness
        {
            get { return GetInteger("Hardness"); }
            set { SetValue("Hardness", value); }
        }

        public int HitPoints
        {
            get { return GetInteger("HP"); }
            set { SetValue("HP", value); }
        }

        public int HP
        {
            get { return HitPoints; }
            set { HitPoints = value; }
        }

        public int Fortitude
        {
            get { return GetInteger("Fort"); }
            set { SetValue("Fort", value); }
        }

        public int Reflex
        {
            get { return GetInteger("Ref"); }
            set { SetValue("Ref", value); }
        }

        public int Will
        {
            get { return GetInteger("Will"); }
            set { SetValue("Will", value); }
        }

        #endregion

        #region Locking Properties

        public bool Locked
        {
            get { return GetBoolean("Locked"); }
            set { SetValue("Locked", value); }
        }

        public bool Lockable
        {
            get { return GetBoolean("Lockable"); }
            set { SetValue("Lockable", value); }
        }

        public bool AutoRemoveKey
        {
            get { return GetBoolean("AutoRemoveKey"); }
            set { SetValue("AutoRemoveKey", value); }
        }

        public bool KeyRequired
        {
            get { return GetBoolean("KeyRequired"); }
            set { SetValue("KeyRequired", value); }
        }

        public string KeyName
        {
            get { return GetString("KeyName"); }
            set { SetValue("KeyName", value); }
        }

        public int OpenLockDC
        {
            get { return GetInteger("OpenLockDC"); }
            set { SetValue("OpenLockDC", value); }
        }

        public int CloseLockDC
        {
            get { return GetInteger("CloseLockDC"); }
            set { SetValue("CloseLockDC", value); }
        }

        public bool HasKey
        {
            get
            {
                return !string.IsNullOrWhiteSpace(KeyName);
            }
        }

        public bool HasLockingConfiguration
        {
            get { return Locked || Lockable; }
        }

        public bool CanConfigureOpenLock
        {
            get { return Locked || Lockable; }
        }

        public bool CanConfigureCloseLock
        {
            get { return Lockable; }
        }

        public bool CanConfigureKey
        {
            get { return Locked || Lockable; }
        }

        #endregion

        #region KotOR II Properties

        public bool SupportsOpenState
        {
            get { return IsKotor2; }
        }

        public bool SupportsNotBlastable
        {
            get { return IsKotor2; }
        }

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

        public bool IsOpen
        {
            get
            {
                return IsKotor2 &&
                       OpenState == DoorOpenState.Open;
            }
        }

        public bool IsBlastable
        {
            get
            {
                return !IsKotor2 || !NotBlastable;
            }
        }

        #endregion

        #region Conversation Properties

        public string Conversation
        {
            get { return GetString("Conversation"); }
            set { SetValue("Conversation", value); }
        }

        public bool Interruptable
        {
            get { return GetBoolean("Interruptable"); }
            set { SetValue("Interruptable", value); }
        }

        public bool NotInterruptable
        {
            get { return !Interruptable; }
            set { Interruptable = !value; }
        }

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

        public string OnClick
        {
            get { return GetScript(DoorScriptEvent.OnClick); }
            set { SetScript(DoorScriptEvent.OnClick, value); }
        }

        public string OnClosed
        {
            get { return GetScript(DoorScriptEvent.OnClosed); }
            set { SetScript(DoorScriptEvent.OnClosed, value); }
        }

        public string OnDamaged
        {
            get { return GetScript(DoorScriptEvent.OnDamaged); }
            set { SetScript(DoorScriptEvent.OnDamaged, value); }
        }

        public string OnDeath
        {
            get { return GetScript(DoorScriptEvent.OnDeath); }
            set { SetScript(DoorScriptEvent.OnDeath, value); }
        }

        public string OnDisarm
        {
            get { return GetScript(DoorScriptEvent.OnDisarm); }
            set { SetScript(DoorScriptEvent.OnDisarm, value); }
        }

        public string OnFailToOpen
        {
            get { return GetScript(DoorScriptEvent.OnFailToOpen); }
            set { SetScript(DoorScriptEvent.OnFailToOpen, value); }
        }

        public string OnHeartbeat
        {
            get { return GetScript(DoorScriptEvent.OnHeartbeat); }
            set { SetScript(DoorScriptEvent.OnHeartbeat, value); }
        }

        public string OnLock
        {
            get { return GetScript(DoorScriptEvent.OnLock); }
            set { SetScript(DoorScriptEvent.OnLock, value); }
        }

        public string OnMeleeAttacked
        {
            get { return GetScript(DoorScriptEvent.OnMeleeAttacked); }
            set { SetScript(DoorScriptEvent.OnMeleeAttacked, value); }
        }

        public string OnOpen
        {
            get { return GetScript(DoorScriptEvent.OnOpen); }
            set { SetScript(DoorScriptEvent.OnOpen, value); }
        }

        public string OnSpellCastAt
        {
            get { return GetScript(DoorScriptEvent.OnSpellCastAt); }
            set { SetScript(DoorScriptEvent.OnSpellCastAt, value); }
        }

        public string OnTrapTriggered
        {
            get { return GetScript(DoorScriptEvent.OnTrapTriggered); }
            set { SetScript(DoorScriptEvent.OnTrapTriggered, value); }
        }

        public string OnUnlock
        {
            get { return GetScript(DoorScriptEvent.OnUnlock); }
            set { SetScript(DoorScriptEvent.OnUnlock, value); }
        }

        public string OnUserDefined
        {
            get { return GetScript(DoorScriptEvent.OnUserDefined); }
            set { SetScript(DoorScriptEvent.OnUserDefined, value); }
        }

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

        public bool HasScripts
        {
            get { return AssignedScriptCount > 0; }
        }

        #endregion

        #region Change Tracking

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

        public void Setup()
        {
            LoadResourceValues();

            if (HasResourceLoader)
            {
                BuildDoorTypesAndFactions();
            }

            AcceptChanges();
        }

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

        public int CachedTableCount
        {
            get { return _tableCache.Count; }
        }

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

        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName)
            );
        }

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

        public void ClearTableCache()
        {
            _tableCache.Clear();
        }

        public void Reload2DAs()
        {
            ClearTableCache();
            BuildDoorTypesAndFactions();
        }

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

        public bool IsValidDoorType(int index)
        {
            return index >= 0 &&
                   index < _doorTypes.Count;
        }

        public string GetDoorTypeName(int index)
        {
            return GetOptionName(
                _doorTypes,
                index
            );
        }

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

        public string[] SearchDoorTypes(string searchText)
        {
            return SearchOptions(
                _doorTypes,
                searchText
            );
        }

        #endregion

        #region Faction Management

        public bool IsValidFaction(int index)
        {
            return index >= 0 &&
                   index < _factions.Count;
        }

        public string GetFactionName(int index)
        {
            return GetOptionName(
                _factions,
                index
            );
        }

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

        public string[] SearchFactions(string searchText)
        {
            return SearchOptions(
                _factions,
                searchText
            );
        }

        #endregion

        #region Door Configuration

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

        public void ClearKey()
        {
            KeyName = string.Empty;
            KeyRequired = false;
            AutoRemoveKey = false;
        }

        public void LockDoor()
        {
            Locked = true;
        }

        public void UnlockDoor()
        {
            Locked = false;
        }

        public void DisableLocking()
        {
            Locked = false;
            Lockable = false;

            OpenLockDC = 0;
            CloseLockDC = 0;

            ClearKey();
        }

        public void OpenDoor()
        {
            EnsureKotor2();
            OpenState = DoorOpenState.Open;
        }

        public void CloseDoor()
        {
            EnsureKotor2();
            OpenState = DoorOpenState.Closed;
        }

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

        public void ClearConversation()
        {
            Conversation = string.Empty;
        }

        #endregion

        #region Script Management

        public string GetScript(DoorScriptEvent scriptEvent)
        {
            return GetString(
                GetScriptFieldName(scriptEvent)
            );
        }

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

        public bool HasScript(DoorScriptEvent scriptEvent)
        {
            return !string.IsNullOrWhiteSpace(
                GetScript(scriptEvent)
            );
        }

        public void ClearScript(
            DoorScriptEvent scriptEvent)
        {
            SetScript(
                scriptEvent,
                string.Empty
            );
        }

        public void ClearScripts()
        {
            foreach (string field in ScriptFields)
            {
                SetValue(field, string.Empty);
            }
        }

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

        public static DoorScriptEvent[] GetScriptEvents()
        {
            return (DoorScriptEvent[])Enum.GetValues(
                typeof(DoorScriptEvent)
            );
        }

        #endregion

        #region Localized String Management

        public void SetLocalizedName(
            string name,
            int languageID)
        {
            NameLanguage = languageID;
            LocalizedName = name;
        }

        public void SetDescription(
            string description,
            int languageID)
        {
            DescriptionLanguage = languageID;
            Description = description;
        }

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

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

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

        public clsUTD BuildResource()
        {
            ApplyChanges();
            return _utd;
        }

        public bool HasField(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                return false;
            }

            return _utd.VerifyNodeExists(fieldName);
        }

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

        public void Save(string filePath)
        {
            SaveAs(filePath);
        }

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

        public string GetDebugInformation()
        {
            return _utd.ToString();
        }

        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Internal Value Management

        private void LoadString(string fieldName)
        {
            _values[fieldName] = Convert.ToString(
                _utd.GetNodeValue(fieldName),
                CultureInfo.InvariantCulture
            ) ?? string.Empty;
        }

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

        private void EnsureKotor2()
        {
            if (!IsKotor2)
            {
                throw new NotSupportedException(
                    "This door property is specific to KotOR II."
                );
            }
        }

        private void RaiseChanged()
        {
            EventHandler handler = Changed;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private static string NormalizeLineEndings(
            string value)
        {
            return (value ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }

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