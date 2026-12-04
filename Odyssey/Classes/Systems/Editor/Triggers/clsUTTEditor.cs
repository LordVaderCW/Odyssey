using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Triggers
{
    public sealed class clsUTTEditor
    {
        #region Constants

        public const string ResourceExtension = ".utt";
        public const string FactionTableName = "repute";
        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;
        public const int MaximumKotor2TrapType = 26;

        #endregion

        #region Backing Fields

        private readonly clsUTT _utt;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly List<string> _factions =
            new List<string>();

        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        private Func<string, byte[]> _resourceLoader;

        private string _gameDirectory = string.Empty;
        private string _editingFilePath = string.Empty;

        private bool _useOverrideFiles = true;
        private bool _isDirectEdit;
        private bool _factionsLoaded;
        private bool _nameModified;

        private int _nameLang = DefaultLanguageID;

        #endregion

        #region Events

        public event EventHandler TriggerChanged;

        public event EventHandler TriggerLoaded;

        public event EventHandler TriggerSaved;

        public event EventHandler FactionsLoaded;

        public event EventHandler ChangesApplied;

        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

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

        public clsUTT UTT
        {
            get { return _utt; }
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
                return HasEditingPath
                    ? Path.GetDirectoryName(
                        _editingFilePath)
                    : string.Empty;
            }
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

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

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

        public bool IsValid
        {
            get { return ValidateTrigger(); }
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

        #region General Trigger Properties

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

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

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

        public int TypeID
        {
            get { return (int)Type; }

            set
            {
                Type = (TriggerType)value;
            }
        }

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

        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        public int LanguageID
        {
            get { return _nameLang; }
            set { SetLanguageID(value); }
        }

        #endregion

        #region Script Properties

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

        public bool IsGenericTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Generic;
            }
        }

        public bool IsTransitionTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Transition;
            }
        }

        public bool IsTrapTrigger
        {
            get
            {
                return Type ==
                    TriggerType.Trap;
            }
        }

        public bool TrapSettingsEnabled
        {
            get { return IsTrapTrigger; }
        }

        public bool IsActiveTrap
        {
            get
            {
                return IsTrapTrigger &&
                    TrapFlag;
            }
        }

        public bool HasKey
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    KeyName);
            }
        }

        public bool HasName
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    LocalizedName);
            }
        }

        public bool HasTag
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Tag);
            }
        }

        public bool HasTemplateResRef
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    TemplateResRef);
            }
        }

        public bool HasComment
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Comment);
            }
        }

        public int MaximumTrapType
        {
            get
            {
                return IsKotor2
                    ? MaximumKotor2TrapType
                    : byte.MaxValue;
            }
        }

        public int AssignedScriptCount
        {
            get
            {
                return GetAssignedScripts().Count;
            }
        }

        public bool HasScripts
        {
            get
            {
                return AssignedScriptCount > 0;
            }
        }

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

        public bool HasFactionTable
        {
            get { return _factionsLoaded; }
        }

        public int FactionCount
        {
            get { return _factions.Count; }
        }

        public IList<string> Factions
        {
            get
            {
                return _factions.AsReadOnly();
            }
        }

        public bool IsFactionValid
        {
            get
            {
                return !_factionsLoaded ||
                    Faction < (uint)_factions.Count;
            }
        }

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

        private bool ReadBoolean(
            string fieldName)
        {
            return ReadByte(fieldName) != 0;
        }

        #endregion

        #region Setup System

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

        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Resource Loading System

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

        public void ConfigureResourceLoader(
            string gameDirectory,
            Func<string, byte[]> resourceLoader)
        {
            ConfigureResourceLoader(
                gameDirectory,
                resourceLoader,
                true);
        }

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

        public void Clear2DACache()
        {
            _tableCache.Clear();
        }

        public int Cached2DACount
        {
            get { return _tableCache.Count; }
        }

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

        public void LoadFactions()
        {
            LoadFactions(
                ReadCls2DA(
                    FactionTableName));
        }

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

        public void ClearFactions()
        {
            _factions.Clear();

            _factionsLoaded = false;

            RaiseEvent(TriggerChanged);
        }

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

        public bool ContainsFaction(
            string factionName)
        {
            return FindFaction(
                factionName) >= 0;
        }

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

        public void BuildFactionList()
        {
            LoadFactions();
        }

        #endregion

        #region Trigger Type System

        public static TriggerType[] GetTriggerTypes()
        {
            return (TriggerType[])Enum.GetValues(
                typeof(TriggerType));
        }

        public static string[] GetTriggerTypeNames()
        {
            return Enum.GetNames(
                typeof(TriggerType));
        }

        public static bool IsValidTriggerType(
            int typeID)
        {
            return Enum.IsDefined(
                typeof(TriggerType),
                typeID);
        }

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

        public void SetTriggerType(
            int typeID)
        {
            SetTriggerType(
                (TriggerType)typeID);
        }

        public void SetGenericTrigger()
        {
            Type = TriggerType.Generic;
        }

        public void SetTransitionTrigger()
        {
            Type = TriggerType.Transition;
        }

        public void SetTrapTrigger()
        {
            Type = TriggerType.Trap;
        }

        public string GetTriggerTypeName()
        {
            return Type.ToString();
        }

        #endregion

        #region Script System

        public static TriggerScriptEvent[] GetScriptEvents()
        {
            return (TriggerScriptEvent[])Enum.GetValues(
                typeof(TriggerScriptEvent));
        }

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

        public string GetScript(
            TriggerScriptEvent scriptEvent)
        {
            return GetValue<string>(
                GetScriptFieldName(scriptEvent));
        }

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

        public bool HasScript(
            TriggerScriptEvent scriptEvent)
        {
            return !string.IsNullOrWhiteSpace(
                GetScript(scriptEvent));
        }

        public void ClearScript(
            TriggerScriptEvent scriptEvent)
        {
            SetScript(
                scriptEvent,
                string.Empty);
        }

        public void ClearScripts()
        {
            foreach (
                TriggerScriptEvent scriptEvent
                in GetScriptEvents())
            {
                ClearScript(scriptEvent);
            }
        }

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

        public bool IsValidTrapType(
            int trapType)
        {
            return trapType >= 0 &&
                trapType <= MaximumTrapType;
        }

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

        public void EnableTrap()
        {
            Type = TriggerType.Trap;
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

        public void ClearTrapKey()
        {
            KeyName = string.Empty;

            AutoRemoveKey = false;
        }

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

        public void SetTriggerName(
            string name)
        {
            LocalizedName = name;
        }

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

        public void ResetLanguageID()
        {
            SetLanguageID(
                DefaultLanguageID);
        }

        public void ClearComment()
        {
            Comment = string.Empty;
        }

        #endregion

        #region Change Tracking System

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

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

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

        public bool ValidateTrigger()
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

        public bool HasGFFField(
            string fieldName)
        {
            return _utt.VerifyNodeExists(
                fieldName);
        }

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

        public bool HasCompleteTrapFields
        {
            get
            {
                return GetMissingTrapFields().Length == 0;
            }
        }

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

        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
            RaiseEvent(TriggerChanged);
        }

        public clsUTT BuildResource()
        {
            ApplyChanges();

            return _utt;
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

            RaiseEvent(TriggerChanged);
        }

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

        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(
                filePath);

            SetDirectEditMode(true);
        }

        public void ClearEditingFilePath()
        {
            _editingFilePath =
                string.Empty;

            _isDirectEdit = false;

            RaiseEvent(TriggerChanged);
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

            Save(
                _editingFilePath,
                true);
        }

        public void Save(
            string filePath)
        {
            Save(
                filePath,
                true);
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

        public void SaveAs(
            string filePath)
        {
            Save(
                filePath,
                false);
        }

        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(
                filePath,
                overwrite);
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

            string outputPath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(
                outputPath,
                overwrite);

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

        public string GetEditorTitle()
        {
            return "Trigger Editor - KotOR " +
                (IsKotor1 ? "I" : "II");
        }

        public string GetEditorTitle(
            string name)
        {
            return "Trigger Editor - " +
                (name ?? string.Empty);
        }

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

        public string GetGFFInformation()
        {
            return _utt.ToString();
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