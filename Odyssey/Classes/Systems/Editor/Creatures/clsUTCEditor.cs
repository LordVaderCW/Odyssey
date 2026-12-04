using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;

namespace Odyssey.Classes.Systems.Editor.Creatures
{
    public sealed class clsUTCEditor
    {
        public const string ResourceExtension = ".utc";
        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;
        public const int NoSoundSet = 65535;
        public const int PerceptionRangeOffset = 9;
        public const int MinimumAlignment = 0;
        public const int MaximumAlignment = 100;
        public const int SkillCount = 8;

        private readonly clsUTC _utc;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, int> _localizedLanguages =
            new Dictionary<string, int>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, int> _originalLanguages =
            new Dictionary<string, int>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, cls2DA> _tables =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        private readonly List<ushort> _feats =
            new List<ushort>();

        private readonly Dictionary<int, List<CreatureSpellEntry>>
            _forcePowers =
                new Dictionary<int, List<CreatureSpellEntry>>();

        private readonly List<CreatureInventoryEntry> _inventory =
            new List<CreatureInventoryEntry>();

        private readonly List<CreatureInventoryEntry> _equipment =
            new List<CreatureInventoryEntry>();

        private Func<string, byte[]> _resourceLoader;

        private bool _featsModified;
        private bool _inventoryModified;
        private bool _equipmentModified;

        private readonly HashSet<int> _modifiedSpellLists =
            new HashSet<int>();

        private string _editingFilePath = String.Empty;
        private bool _isDirectEdit;

        public event EventHandler CreatureChanged;
        public event EventHandler FeatsChanged;
        public event EventHandler ForcePowersChanged;
        public event EventHandler InventoryChanged;
        public event EventHandler EquipmentChanged;
        public event EventHandler CreatureLoaded;
        public event EventHandler CreatureSaved;
        public event EventHandler ChangesApplied;
        public event EventHandler ChangesReset;
        public event EventHandler TablesLoaded;

        private static readonly string[] AbilityFields =
        {
            "Str",
            "Dex",
            "Con",
            "Int",
            "Wis",
            "Cha"
        };

        private static readonly string[] ScriptFields =
        {
            "ScriptAttacked",
            "ScriptOnBlocked",
            "ScriptDamaged",
            "ScriptDeath",
            "ScriptDialogue",
            "ScriptDisturbed",
            "ScriptEndDialogu",
            "ScriptEndRound",
            "ScriptHeartbeat",
            "ScriptOnNotice",
            "ScriptRested",
            "ScriptSpawn",
            "ScriptSpellAt",
            "ScriptUserDefine"
        };

        private static readonly string[] LocalizedFields =
        {
            "FirstName",
            "LastName",
            "Description"
        };

        #region Constructors

        public clsUTCEditor(int kotorVersionIndex)
            : this(
                new clsUTC(kotorVersionIndex),
                kotorVersionIndex,
                null)
        {
        }

        public clsUTCEditor(
            clsUTC utc,
            int kotorVersionIndex)
            : this(utc, kotorVersionIndex, null)
        {
        }

        public clsUTCEditor(
            clsUTC utc,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
        {
            if (utc == null)
            {
                throw new ArgumentNullException("utc");
            }

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            _utc = utc;
            _kotorVersionIndex = kotorVersionIndex;
            _dialogTlk = dialogTlk;

            Setup();
        }

        public clsUTCEditor(
            clsUTC utc,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(utc, kotorVersionIndex, null)
        {
            IsDirectEdit = isDirectEdit;
            EditingFilePath = editingPath;
        }

        public clsUTCEditor(
            clsUTC utc,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            Func<string, byte[]> resourceLoader)
            : this(utc, kotorVersionIndex, dialogTlk)
        {
            SetResourceLoader(resourceLoader);
            LoadDefinitionTables();
        }

        public clsUTCEditor(
            string filePath,
            int kotorVersionIndex)
            : this(filePath, kotorVersionIndex, null)
        {
        }

        public clsUTCEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTC(filePath, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
            EditingFilePath = filePath;
            IsDirectEdit = true;
        }

        public clsUTCEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTC(data, kotorVersionIndex),
                kotorVersionIndex,
                null)
        {
        }

        public clsUTCEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTC(stream, kotorVersionIndex),
                kotorVersionIndex,
                null)
        {
        }

        #endregion

        #region Resource Properties

        public clsUTC UTC
        {
            get { return _utc; }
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
                return IsKotor1 ? "KotOR I" : "KotOR II";
            }
        }

        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        public bool HasDefinitionTables
        {
            get { return _tables.Count > 0; }
        }

        public int DefinitionTableCount
        {
            get { return _tables.Count; }
        }

        #endregion

        #region Editing Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }

            set
            {
                _editingFilePath =
                    String.IsNullOrWhiteSpace(value)
                    ? String.Empty
                    : Path.GetFullPath(value);
            }
        }

        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(_editingFilePath);
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrEmpty(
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
            set { _isDirectEdit = value; }
        }

        public bool IsSaveGameMode
        {
            get { return IsDirectEdit; }
            set { IsDirectEdit = value; }
        }

        public bool HasChanges
        {
            get
            {
                return GetModifiedFields().Count > 0 ||
                       _featsModified ||
                       _inventoryModified ||
                       _equipmentModified ||
                       _modifiedSpellLists.Count > 0;
            }
        }

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Count == 0;
            }
        }

        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

        #endregion

        #region Identity Properties

        public string FirstName
        {
            get { return GetString("FirstName"); }
            set { SetValue("FirstName", value); }
        }

        public string LastName
        {
            get { return GetString("LastName"); }
            set { SetValue("LastName", value); }
        }

        public string FullName
        {
            get
            {
                return (FirstName + " " + LastName).Trim();
            }
        }

        public string DisplayName
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(FullName))
                {
                    return FullName;
                }

                if (!String.IsNullOrWhiteSpace(Tag))
                {
                    return Tag;
                }

                return TemplateResRef;
            }
        }

        public string Description
        {
            get { return GetString("Description"); }
            set { SetValue("Description", value); }
        }

        public string Tag
        {
            get { return GetString("Tag"); }
            set { SetValue("Tag", value); }
        }

        public string TemplateResRef
        {
            get { return GetString("TemplateResRef"); }

            set
            {
                SetValue(
                    "TemplateResRef",
                    NormalizeResRef(value, true));
            }
        }

        public string Conversation
        {
            get { return GetString("Conversation"); }

            set
            {
                SetValue(
                    "Conversation",
                    NormalizeResRef(value, true));
            }
        }

        public string Deity
        {
            get { return GetString("Deity"); }
            set { SetValue("Deity", value); }
        }

        public string Comment
        {
            get { return GetString("Comment"); }
            set { SetValue("Comment", value); }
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

        public int FirstNameLanguageID
        {
            get { return GetLanguageID("FirstName"); }

            set
            {
                SetLanguageID("FirstName", value);
            }
        }

        public int LastNameLanguageID
        {
            get { return GetLanguageID("LastName"); }

            set
            {
                SetLanguageID("LastName", value);
            }
        }

        public int DescriptionLanguageID
        {
            get { return GetLanguageID("Description"); }

            set
            {
                SetLanguageID("Description", value);
            }
        }

        #endregion

        #region Appearance Properties

        public int AppearanceID
        {
            get { return GetInteger("Appearance_Type"); }
            set { SetValue("Appearance_Type", value); }
        }

        public int GenderID
        {
            get { return GetInteger("Gender"); }
            set { SetValue("Gender", value); }
        }

        public int RaceID
        {
            get { return GetInteger("Race"); }
            set { SetValue("Race", value); }
        }

        public int SubraceID
        {
            get { return GetInteger("SubraceIndex"); }
            set { SetValue("SubraceIndex", value); }
        }

        public int PhenotypeID
        {
            get { return GetInteger("Phenotype"); }
            set { SetValue("Phenotype", value); }
        }

        public int PortraitID
        {
            get { return GetInteger("PortraitId"); }
            set { SetValue("PortraitId", value); }
        }

        public int BodyBagID
        {
            get { return GetInteger("BodyBag"); }
            set { SetValue("BodyBag", value); }
        }

        public int FactionID
        {
            get { return GetInteger("FactionID"); }
            set { SetValue("FactionID", value); }
        }

        public int SoundSetID
        {
            get { return GetInteger("SoundSetFile"); }
            set { SetValue("SoundSetFile", value); }
        }

        public bool HasSoundSet
        {
            get { return SoundSetID != NoSoundSet; }
        }

        public int MovementRateID
        {
            get
            {
                if (_values.ContainsKey("MovementRate"))
                {
                    return GetInteger("MovementRate");
                }

                return GetInteger("WalkRate");
            }

            set
            {
                bool found = false;

                if (_values.ContainsKey("WalkRate"))
                {
                    SetValue("WalkRate", value);
                    found = true;
                }

                if (_values.ContainsKey("MovementRate"))
                {
                    SetValue("MovementRate", value);
                    found = true;
                }

                if (!found)
                {
                    SetValue("WalkRate", value);
                }
            }
        }

        public int PerceptionRange
        {
            get { return GetInteger("PerceptionRange"); }
            set { SetValue("PerceptionRange", value); }
        }

        public int PerceptionRangeIndex
        {
            get
            {
                return PerceptionRange -
                       PerceptionRangeOffset;
            }

            set
            {
                PerceptionRange = checked(
                    value + PerceptionRangeOffset);
            }
        }

        #endregion

        #region Attribute Properties

        public int Strength
        {
            get { return GetAbility(CreatureAbility.Strength); }
            set { SetAbility(CreatureAbility.Strength, value); }
        }

        public int Dexterity
        {
            get { return GetAbility(CreatureAbility.Dexterity); }
            set { SetAbility(CreatureAbility.Dexterity, value); }
        }

        public int Constitution
        {
            get { return GetAbility(CreatureAbility.Constitution); }
            set { SetAbility(CreatureAbility.Constitution, value); }
        }

        public int Intelligence
        {
            get { return GetAbility(CreatureAbility.Intelligence); }
            set { SetAbility(CreatureAbility.Intelligence, value); }
        }

        public int Wisdom
        {
            get { return GetAbility(CreatureAbility.Wisdom); }
            set { SetAbility(CreatureAbility.Wisdom, value); }
        }

        public int Charisma
        {
            get { return GetAbility(CreatureAbility.Charisma); }
            set { SetAbility(CreatureAbility.Charisma, value); }
        }

        public int FortitudeBonus
        {
            get { return GetInteger("fortbonus"); }
            set { SetValue("fortbonus", value); }
        }

        public int ReflexBonus
        {
            get { return GetInteger("refbonus"); }
            set { SetValue("refbonus", value); }
        }

        public int WillBonus
        {
            get { return GetInteger("willbonus"); }
            set { SetValue("willbonus", value); }
        }

        public int NaturalAC
        {
            get { return GetInteger("NaturalAC"); }
            set { SetValue("NaturalAC", value); }
        }

        public float ChallengeRating
        {
            get { return GetSingle("ChallengeRating"); }
            set { SetValue("ChallengeRating", value); }
        }

        #endregion

        #region Health and Force Properties

        public int BaseHitPoints
        {
            get { return GetInteger("HitPoints"); }
            set { SetValue("HitPoints", value); }
        }

        public int MaximumHitPoints
        {
            get { return GetInteger("MaxHitPoints"); }
            set { SetValue("MaxHitPoints", value); }
        }

        public int CurrentHitPoints
        {
            get { return GetInteger("CurrentHitPoints"); }
            set { SetValue("CurrentHitPoints", value); }
        }

        public int ForcePoints
        {
            get { return GetInteger("ForcePoints"); }
            set { SetValue("ForcePoints", value); }
        }

        public int CurrentForcePoints
        {
            get { return GetInteger("CurrentForce"); }
            set { SetValue("CurrentForce", value); }
        }

        public double HealthPercentage
        {
            get
            {
                if (MaximumHitPoints <= 0)
                {
                    return 0.0;
                }

                return Math.Max(
                    0.0,
                    Math.Min(
                        100.0,
                        CurrentHitPoints * 100.0 /
                        MaximumHitPoints));
            }
        }

        public double ForcePercentage
        {
            get
            {
                if (ForcePoints <= 0)
                {
                    return 0.0;
                }

                return Math.Max(
                    0.0,
                    Math.Min(
                        100.0,
                        CurrentForcePoints * 100.0 /
                        ForcePoints));
            }
        }

        public bool IsDead
        {
            get { return CurrentHitPoints <= 0; }
        }

        #endregion

        #region Alignment Properties

        public int Alignment
        {
            get { return GetInteger("GoodEvil"); }

            set
            {
                if (value < MinimumAlignment ||
                    value > MaximumAlignment)
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                SetValue("GoodEvil", value);
            }
        }

        public bool IsLightSide
        {
            get { return Alignment > 50; }
        }

        public bool IsDarkSide
        {
            get { return Alignment < 50; }
        }

        public bool IsNeutral
        {
            get { return Alignment == 50; }
        }

        #endregion

        #region Creature Flags

        public bool Disarmable
        {
            get { return GetBoolean("Disarmable"); }
            set { SetValue("Disarmable", value); }
        }

        public bool Plot
        {
            get { return GetBoolean("Plot"); }
            set { SetValue("Plot", value); }
        }

        public bool NoPermanentDeath
        {
            get { return GetBoolean("NoPermDeath"); }
            set { SetValue("NoPermDeath", value); }
        }

        public bool MinimumOneHitPoint
        {
            get { return GetBoolean("Min1HP"); }
            set { SetValue("Min1HP", value); }
        }

        public bool IsPlayerCharacter
        {
            get { return GetBoolean("IsPC"); }
            set { SetValue("IsPC", value); }
        }

        #endregion

        #region KotOR II Properties

        public bool SupportsKotor2Fields
        {
            get { return IsKotor2; }
        }

        public float BlindSpot
        {
            get { return GetSingle("BlindSpot"); }

            set
            {
                RequireKotor2();
                SetValue("BlindSpot", value);
            }
        }

        public int MultiplierSet
        {
            get { return GetInteger("MultiplierSet"); }

            set
            {
                RequireKotor2();
                SetValue("MultiplierSet", value);
            }
        }

        public bool IgnoreCreaturePath
        {
            get { return GetBoolean("IgnoreCrePath"); }

            set
            {
                RequireKotor2();
                SetValue("IgnoreCrePath", value);
            }
        }

        public bool IsHologram
        {
            get { return GetBoolean("Hologram"); }

            set
            {
                RequireKotor2();
                SetValue("Hologram", value);
            }
        }

        public bool NotReorienting
        {
            get { return GetBoolean("NotReorienting"); }

            set
            {
                RequireKotor2();
                SetValue("NotReorienting", value);
            }
        }

        private void RequireKotor2()
        {
            if (!IsKotor2)
            {
                throw new NotSupportedException(
                    "This field is specific to KotOR II.");
            }
        }

        #endregion

        #region Class Properties

        public int ClassCount
        {
            get
            {
                return _utc.GetListItemCount("ClassList");
            }
        }

        public bool HasClasses
        {
            get { return ClassCount > 0; }
        }

        public int PrimaryClassID
        {
            get { return GetClassID(0); }
            set { SetClassID(0, value); }
        }

        public int PrimaryClassLevel
        {
            get { return GetClassLevel(0); }
            set { SetClassLevel(0, value); }
        }

        public int TotalClassLevel
        {
            get
            {
                int level = 0;

                for (int i = 0; i < ClassCount; i++)
                {
                    level += GetClassLevel(i);
                }

                return level;
            }
        }

        #endregion

        #region Collection Properties

        public int FeatCount
        {
            get { return _feats.Count; }
        }

        public int ForcePowerCount
        {
            get
            {
                int count = 0;

                foreach (
                    List<CreatureSpellEntry> entries
                    in _forcePowers.Values)
                {
                    count += entries.Count;
                }

                return count;
            }
        }

        public int InventoryCount
        {
            get { return _inventory.Count; }
        }

        public int EquipmentCount
        {
            get { return _equipment.Count; }
        }

        public bool HasFeats
        {
            get { return FeatCount > 0; }
        }

        public bool HasForcePowers
        {
            get { return ForcePowerCount > 0; }
        }

        public bool HasInventory
        {
            get { return InventoryCount > 0; }
        }

        public bool HasEquipment
        {
            get { return EquipmentCount > 0; }
        }

        #endregion

        #region Setup and Loading

        public void Setup()
        {
            _values.Clear();
            _localizedLanguages.Clear();

            LoadLocalizedField("FirstName");
            LoadLocalizedField("LastName");
            LoadLocalizedField("Description");

            string[] stringFields =
            {
                "Tag",
                "TemplateResRef",
                "Conversation",
                "Deity",
                "Comment"
            };

            foreach (string field in stringFields)
            {
                LoadField(field, String.Empty);
            }

            string[] integerFields =
            {
                "Str", "Dex", "Con",
                "Int", "Wis", "Cha",
                "fortbonus", "refbonus", "willbonus",
                "NaturalAC",
                "HitPoints", "MaxHitPoints",
                "CurrentHitPoints",
                "ForcePoints", "CurrentForce",
                "Appearance_Type", "Gender",
                "Race", "SubraceIndex",
                "Phenotype", "PortraitId",
                "BodyBag", "FactionID"
            };

            foreach (string field in integerFields)
            {
                LoadField(field, 0);
            }

            LoadField("GoodEvil", 50);
            LoadField("SoundSetFile", NoSoundSet);
            LoadField("ChallengeRating", 0.0F);
            LoadField("PerceptionRange", PerceptionRangeOffset);

            if (_utc.VerifyNodeExists("WalkRate"))
            {
                LoadField("WalkRate", 0);
            }

            if (_utc.VerifyNodeExists("MovementRate"))
            {
                LoadField("MovementRate", 0);
            }

            string[] booleanFields =
            {
                "Interruptable",
                "Disarmable",
                "Plot",
                "NoPermDeath",
                "Min1HP",
                "IsPC"
            };

            foreach (string field in booleanFields)
            {
                LoadField(field, false);
            }

            foreach (string field in ScriptFields)
            {
                LoadField(field, String.Empty);
            }

            for (int i = 0; i < ClassCount; i++)
            {
                LoadField(
                    GetClassPath(i) + ".Class",
                    0);

                LoadField(
                    GetClassPath(i) + ".ClassLevel",
                    0);
            }

            int skillCount = Math.Min(
                SkillCount,
                _utc.GetListItemCount("SkillList"));

            for (int i = 0; i < skillCount; i++)
            {
                LoadField(GetSkillPath(i), 0);
            }

            if (IsKotor2)
            {
                LoadField("BlindSpot", 0.0F);
                LoadField("MultiplierSet", 0);
                LoadField("IgnoreCrePath", false);
                LoadField("Hologram", false);
                LoadField("NotReorienting", false);
            }

            LoadFeats();
            LoadForcePowers();
            LoadInventory();

            CaptureOriginalValues();

            RaiseEvent(CreatureLoaded);
        }

        public void Reload()
        {
            Setup();
        }

        private void LoadField(
            string field,
            object defaultValue)
        {
            object value = _utc.VerifyNodeExists(field)
                ? _utc.GetNodeValue(field)
                : null;

            if (value == null)
            {
                value = defaultValue;
            }

            _values[field] = Convert.ChangeType(
                value,
                defaultValue.GetType(),
                CultureInfo.InvariantCulture);
        }

        private void LoadLocalizedField(string field)
        {
            string value = String.Empty;
            int languageID = DefaultLanguageID;

            if (_utc.VerifyNodeExists(field))
            {
                value = _utc.GetCExoLocStringNodeValue(
                    field,
                    _dialogTlk);

                object language =
                    _utc.GetCExoLocStringLanguage(field);

                if (language != null)
                {
                    languageID = Math.Max(
                        0,
                        Convert.ToInt32(language));
                }
            }

            _values[field] = value ?? String.Empty;
            _localizedLanguages[field] = languageID;
        }

        private void LoadFeats()
        {
            _feats.Clear();

            int count = _utc.GetListItemCount("FeatList");

            for (int i = 0; i < count; i++)
            {
                string path = "FeatList(" + i + ").Feat";

                _feats.Add(
                    Convert.ToUInt16(
                        _utc.GetNodeValue(path)));
            }
        }

        private void LoadForcePowers()
        {
            _forcePowers.Clear();

            for (int classIndex = 0;
                 classIndex < ClassCount;
                 classIndex++)
            {
                List<CreatureSpellEntry> entries =
                    new List<CreatureSpellEntry>();

                string listPath =
                    GetClassPath(classIndex) +
                    ".KnownList0";

                int count =
                    _utc.GetListItemCount(listPath);

                for (int i = 0; i < count; i++)
                {
                    string path =
                        listPath + "(" + i + ")";

                    entries.Add(
                        new CreatureSpellEntry(
                            Convert.ToUInt16(
                                _utc.GetNodeValue(
                                    path + ".Spell")),
                            Convert.ToByte(
                                _utc.GetNodeValue(
                                    path + ".SpellMetaMagic")),
                            Convert.ToByte(
                                _utc.GetNodeValue(
                                    path + ".SpellFlags"))));
                }

                _forcePowers[classIndex] = entries;
            }
        }

        private void LoadInventory()
        {
            _inventory.Clear();
            _equipment.Clear();

            LoadInventoryList(
                "ItemList",
                false,
                _inventory);

            LoadInventoryList(
                "Equip_ItemList",
                true,
                _equipment);
        }

        private void LoadInventoryList(
            string listPath,
            bool equipped,
            List<CreatureInventoryEntry> destination)
        {
            int count =
                _utc.GetListItemCount(listPath);

            for (int i = 0; i < count; i++)
            {
                string path =
                    listPath + "(" + i + ")";

                CreatureInventoryEntry entry =
                    new CreatureInventoryEntry();

                entry.IsEquipped = equipped;

                entry.StructureType =
                    _utc.GetStructFieldType(path);

                entry.ResRef = Convert.ToString(
                    _utc.GetNodeValue(
                        path + (equipped
                            ? ".EquippedRes"
                            : ".InventoryRes")));

                entry.Dropable =
                    !_utc.VerifyNodeExists(
                        path + ".Dropable") ||
                    Convert.ToBoolean(
                        _utc.GetNodeValue(
                            path + ".Dropable"));

                if (!equipped)
                {
                    entry.RepositoryPositionX =
                        Convert.ToUInt16(
                            _utc.GetNodeValue(
                                path + ".Repos_PosX"));

                    entry.RepositoryPositionY =
                        Convert.ToUInt16(
                            _utc.GetNodeValue(
                                path + ".Repos_PosY"));
                }

                destination.Add(entry);
            }
        }

        #endregion

        #region Field Access

        private object GetValue(string field)
        {
            object value;

            return _values.TryGetValue(field, out value)
                ? value
                : null;
        }

        private string GetString(string field)
        {
            return Convert.ToString(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        private int GetInteger(string field)
        {
            return Convert.ToInt32(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        private float GetSingle(string field)
        {
            return Convert.ToSingle(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        private bool GetBoolean(string field)
        {
            return Convert.ToBoolean(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        private void SetValue(
            string field,
            object value)
        {
            if (value == null)
            {
                value = String.Empty;
            }

            object previous;

            if (_values.TryGetValue(field, out previous) &&
                Object.Equals(previous, value))
            {
                return;
            }

            _values[field] = value;

            RaiseEvent(CreatureChanged);
        }

        public object GetFieldValue(string field)
        {
            if (String.IsNullOrWhiteSpace(field))
            {
                throw new ArgumentException(
                    "A field name is required.",
                    "field");
            }

            if (!_values.ContainsKey(field))
            {
                throw new KeyNotFoundException(field);
            }

            return GetValue(field);
        }

        public bool HasResourceField(string field)
        {
            return _utc.VerifyNodeExists(field);
        }

        public bool HasEditableField(string field)
        {
            return _values.ContainsKey(field);
        }

        public IDictionary<string, object> GetEditableFields()
        {
            return new Dictionary<string, object>(
                _values,
                StringComparer.Ordinal);
        }

        #endregion

        #region Localized Strings

        private int GetLanguageID(string field)
        {
            int languageID;

            return _localizedLanguages.TryGetValue(
                field,
                out languageID)
                ? languageID
                : DefaultLanguageID;
        }

        private void SetLanguageID(
            string field,
            int languageID)
        {
            if (languageID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "languageID");
            }

            if (GetLanguageID(field) == languageID)
            {
                return;
            }

            _localizedLanguages[field] = languageID;

            RaiseEvent(CreatureChanged);
        }

        public void SetCreatureName(
            string firstName,
            string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public void SetCreatureName(
            string firstName,
            string lastName,
            int languageID)
        {
            FirstNameLanguageID = languageID;
            LastNameLanguageID = languageID;

            SetCreatureName(firstName, lastName);
        }

        public void SetDescription(
            string description,
            int languageID)
        {
            DescriptionLanguageID = languageID;
            Description = description;
        }

        #endregion

        #region Ability Management

        private static string GetAbilityField(
            CreatureAbility ability)
        {
            int index = (int)ability;

            if (index < 0 ||
                index >= AbilityFields.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "ability");
            }

            return AbilityFields[index];
        }

        public int GetAbility(CreatureAbility ability)
        {
            return GetInteger(GetAbilityField(ability));
        }

        public void SetAbility(
            CreatureAbility ability,
            int value)
        {
            if (value < 0 || value > Byte.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "value");
            }

            SetValue(GetAbilityField(ability), value);
        }

        public int GetAbilityModifier(
            CreatureAbility ability)
        {
            return (int)Math.Floor(
                (GetAbility(ability) - 10) / 2.0);
        }

        public void ConfigureAbilities(
            int strength,
            int dexterity,
            int constitution,
            int intelligence,
            int wisdom,
            int charisma)
        {
            int[] values =
            {
                strength,
                dexterity,
                constitution,
                intelligence,
                wisdom,
                charisma
            };

            foreach (int value in values)
            {
                if (value < 0 || value > Byte.MaxValue)
                {
                    throw new ArgumentOutOfRangeException(
                        "Ability values must fit a GFF BYTE.");
                }
            }

            Strength = strength;
            Dexterity = dexterity;
            Constitution = constitution;
            Intelligence = intelligence;
            Wisdom = wisdom;
            Charisma = charisma;
        }

        public void ResetAbilities(int value)
        {
            ConfigureAbilities(
                value, value, value,
                value, value, value);
        }

        public IDictionary<CreatureAbility, int> GetAbilities()
        {
            Dictionary<CreatureAbility, int> result =
                new Dictionary<CreatureAbility, int>();

            foreach (
                CreatureAbility ability
                in Enum.GetValues(typeof(CreatureAbility)))
            {
                result.Add(ability, GetAbility(ability));
            }

            return result;
        }

        #endregion

        #region Skill Management

        private static string GetSkillPath(int index)
        {
            return "SkillList(" + index + ").Rank";
        }

        private void ValidateSkill(CreatureSkill skill)
        {
            int index = (int)skill;

            if (index < 0 || index >= SkillCount)
            {
                throw new ArgumentOutOfRangeException(
                    "skill");
            }

            if (!_values.ContainsKey(GetSkillPath(index)))
            {
                throw new InvalidOperationException(
                    "The creature does not contain this skill.");
            }
        }

        public int GetSkillRank(CreatureSkill skill)
        {
            ValidateSkill(skill);

            return GetInteger(
                GetSkillPath((int)skill));
        }

        public void SetSkillRank(
            CreatureSkill skill,
            int rank)
        {
            ValidateSkill(skill);

            if (rank < 0 || rank > Byte.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "rank");
            }

            SetValue(
                GetSkillPath((int)skill),
                rank);
        }

        public void ClearSkills()
        {
            for (int i = 0; i < SkillCount; i++)
            {
                if (_values.ContainsKey(GetSkillPath(i)))
                {
                    SetSkillRank((CreatureSkill)i, 0);
                }
            }
        }

        public IDictionary<CreatureSkill, int> GetSkills()
        {
            Dictionary<CreatureSkill, int> result =
                new Dictionary<CreatureSkill, int>();

            for (int i = 0; i < SkillCount; i++)
            {
                if (_values.ContainsKey(GetSkillPath(i)))
                {
                    result.Add(
                        (CreatureSkill)i,
                        GetSkillRank((CreatureSkill)i));
                }
            }

            return result;
        }

        #endregion

        #region Health and Alignment Management

        public void ConfigureHitPoints(
            int baseHitPoints,
            int maximumHitPoints,
            int currentHitPoints)
        {
            BaseHitPoints = baseHitPoints;
            MaximumHitPoints = maximumHitPoints;
            CurrentHitPoints = currentHitPoints;
        }

        public void ConfigureForcePoints(
            int maximumForce,
            int currentForce)
        {
            ForcePoints = maximumForce;
            CurrentForcePoints = currentForce;
        }

        public void RestoreHealth()
        {
            CurrentHitPoints = MaximumHitPoints;
        }

        public void RestoreForce()
        {
            CurrentForcePoints = ForcePoints;
        }

        public void RestoreHealthAndForce()
        {
            RestoreHealth();
            RestoreForce();
        }

        public void SetLightSideAlignment()
        {
            Alignment = MaximumAlignment;
        }

        public void SetDarkSideAlignment()
        {
            Alignment = MinimumAlignment;
        }

        public void SetNeutralAlignment()
        {
            Alignment = 50;
        }

        public void ClearSoundSet()
        {
            SoundSetID = NoSoundSet;
        }

        #endregion

        #region Class Management

        private static string GetClassPath(int index)
        {
            return "ClassList(" + index + ")";
        }

        private void ValidateClassIndex(int index)
        {
            if (index < 0 || index >= ClassCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        public int GetClassID(int index)
        {
            ValidateClassIndex(index);

            return GetInteger(
                GetClassPath(index) + ".Class");
        }

        public void SetClassID(
            int index,
            int classID)
        {
            ValidateClassIndex(index);

            if (classID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "classID");
            }

            SetValue(
                GetClassPath(index) + ".Class",
                classID);
        }

        public int GetClassLevel(int index)
        {
            ValidateClassIndex(index);

            return GetInteger(
                GetClassPath(index) + ".ClassLevel");
        }

        public void SetClassLevel(
            int index,
            int level)
        {
            ValidateClassIndex(index);

            if (level < 0 || level > Int16.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    "level");
            }

            SetValue(
                GetClassPath(index) + ".ClassLevel",
                level);
        }

        public void ConfigureClass(
            int index,
            int classID,
            int level)
        {
            SetClassID(index, classID);
            SetClassLevel(index, level);
        }

        public int FindClassIndex(int classID)
        {
            for (int i = 0; i < ClassCount; i++)
            {
                if (GetClassID(i) == classID)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool HasClass(int classID)
        {
            return FindClassIndex(classID) >= 0;
        }

        #endregion

        #region Script Management

        private static string GetScriptField(
            CreatureScriptEvent scriptEvent)
        {
            int index = (int)scriptEvent;

            if (index < 0 ||
                index >= ScriptFields.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "scriptEvent");
            }

            return ScriptFields[index];
        }

        public string GetScript(
            CreatureScriptEvent scriptEvent)
        {
            return GetString(
                GetScriptField(scriptEvent));
        }

        public void SetScript(
            CreatureScriptEvent scriptEvent,
            string resourceReference)
        {
            SetValue(
                GetScriptField(scriptEvent),
                NormalizeResRef(resourceReference, true));
        }

        public bool HasScript(
            CreatureScriptEvent scriptEvent)
        {
            return !String.IsNullOrEmpty(
                GetScript(scriptEvent));
        }

        public void ClearScript(
            CreatureScriptEvent scriptEvent)
        {
            SetScript(scriptEvent, String.Empty);
        }

        public void ClearScripts()
        {
            foreach (
                CreatureScriptEvent scriptEvent
                in Enum.GetValues(
                    typeof(CreatureScriptEvent)))
            {
                ClearScript(scriptEvent);
            }
        }

        public IDictionary<CreatureScriptEvent, string>
            GetScripts()
        {
            Dictionary<CreatureScriptEvent, string> result =
                new Dictionary<CreatureScriptEvent, string>();

            foreach (
                CreatureScriptEvent scriptEvent
                in Enum.GetValues(
                    typeof(CreatureScriptEvent)))
            {
                result.Add(
                    scriptEvent,
                    GetScript(scriptEvent));
            }

            return result;
        }

        #endregion

        #region 2DA Resource Management

        public void SetResourceLoader(
            Func<string, byte[]> resourceLoader)
        {
            if (resourceLoader == null)
            {
                throw new ArgumentNullException(
                    "resourceLoader");
            }

            _resourceLoader = resourceLoader;
            _tables.Clear();
        }

        public cls2DA ReadCls2DA(string tableName)
        {
            tableName = NormalizeResRef(
                tableName,
                false);

            cls2DA table;

            if (_tables.TryGetValue(tableName, out table))
            {
                return table;
            }

            if (_resourceLoader == null)
            {
                throw new InvalidOperationException(
                    "No 2DA resource loader has been configured.");
            }

            byte[] data = _resourceLoader(tableName);

            if (data == null || data.Length == 0)
            {
                throw new FileNotFoundException(
                    "Unable to load the requested 2DA.",
                    tableName + ".2da");
            }

            table = new cls2DA(data);

            _tables.Add(tableName, table);

            return table;
        }

        public void LoadDefinitionTables()
        {
            string[] names =
            {
                "appearance",
                "repute",
                "bodybag",
                "gender",
                "racialtypes",
                "phenotype",
                "creaturespeed",
                "classes",
                "subrace",
                "soundset",
                "portraits",
                "feat",
                "spells"
            };

            foreach (string name in names)
            {
                ReadCls2DA(name);
            }

            RaiseEvent(TablesLoaded);
        }

        public void ClearDefinitionTables()
        {
            _tables.Clear();
        }

        public void ReloadDefinitionTables()
        {
            ClearDefinitionTables();
            LoadDefinitionTables();
        }

        public bool IsDefinitionTableLoaded(
            string tableName)
        {
            return _tables.ContainsKey(tableName);
        }

        public string[] GetLoadedDefinitionTables()
        {
            List<string> names =
                new List<string>(_tables.Keys);

            names.Sort(StringComparer.OrdinalIgnoreCase);

            return names.ToArray();
        }

        private string ResolveTableName(
            string rawValue,
            bool localize)
        {
            int stringRef;

            if (localize &&
                _dialogTlk != null &&
                Int32.TryParse(
                    rawValue,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out stringRef) &&
                stringRef >= 0)
            {
                return _dialogTlk.GetString(stringRef)
                    ?? rawValue;
            }

            return rawValue;
        }

        public IList<CreatureTableOption> GetTableOptions(
            string tableName,
            string columnName,
            bool localize)
        {
            cls2DA table = ReadCls2DA(tableName);

            List<CreatureTableOption> result =
                new List<CreatureTableOption>();

            for (int i = 0; i < table.RowCount; i++)
            {
                string raw = Convert.ToString(
                    table.GetIndiceData(i, columnName),
                    CultureInfo.InvariantCulture);

                result.Add(
                    new CreatureTableOption(
                        i,
                        ResolveTableName(raw, localize),
                        raw));
            }

            return result.AsReadOnly();
        }

        public IList<CreatureTableOption> GetAppearances()
        {
            return GetTableOptions(
                "appearance", "label", false);
        }

        public IList<CreatureTableOption> GetFactions()
        {
            return GetTableOptions(
                "repute", "label", false);
        }

        public IList<CreatureTableOption> GetBodyBags()
        {
            return GetTableOptions(
                "bodybag", "label", false);
        }

        public IList<CreatureTableOption> GetGenders()
        {
            return GetTableOptions(
                "gender", "name", true);
        }

        public IList<CreatureTableOption> GetRaces()
        {
            return GetTableOptions(
                "racialtypes", "name", true);
        }

        public IList<CreatureTableOption> GetSubraces()
        {
            return GetTableOptions(
                "subrace", "label", false);
        }

        public IList<CreatureTableOption> GetPhenotypes()
        {
            return GetTableOptions(
                "phenotype", "label", false);
        }

        public IList<CreatureTableOption> GetMovementRates()
        {
            return GetTableOptions(
                "creaturespeed", "label", false);
        }

        public IList<CreatureTableOption> GetClasses()
        {
            return GetTableOptions(
                "classes", "name", true);
        }

        public IList<CreatureTableOption> GetSoundSets()
        {
            return GetTableOptions(
                "soundset", "label", true);
        }

        public IList<CreatureTableOption> GetPortraits()
        {
            return GetTableOptions(
                "portraits", "baseresref", false);
        }

        public IList<CreatureTableOption> GetAvailableFeats()
        {
            return GetTableOptions(
                "feat", "name", true);
        }

        public string GetTableOptionName(
            string tableName,
            string columnName,
            int id,
            bool localize)
        {
            cls2DA table = ReadCls2DA(tableName);

            if (id < 0 || id >= table.RowCount)
            {
                return "Unknown (" + id + ")";
            }

            string raw = Convert.ToString(
                table.GetIndiceData(id, columnName),
                CultureInfo.InvariantCulture);

            return ResolveTableName(raw, localize);
        }

        public string GetAppearanceName()
        {
            return GetTableOptionName(
                "appearance",
                "label",
                AppearanceID,
                false);
        }

        public string GetFactionName()
        {
            return GetTableOptionName(
                "repute",
                "label",
                FactionID,
                false);
        }

        public string GetClassName(int index)
        {
            return GetTableOptionName(
                "classes",
                "name",
                GetClassID(index),
                true);
        }

        public string GetPortraitResRef()
        {
            return GetTableOptionName(
                "portraits",
                "baseresref",
                PortraitID,
                false);
        }

        #endregion

        #region Feat Management

        public IList<ushort> GetFeats()
        {
            return new List<ushort>(
                _feats).AsReadOnly();
        }

        public bool HasFeat(ushort featID)
        {
            return _feats.Contains(featID);
        }

        public bool AddFeat(ushort featID)
        {
            if (HasFeat(featID))
            {
                return false;
            }

            _feats.Add(featID);
            _featsModified = true;

            RaiseEvent(FeatsChanged);
            RaiseEvent(CreatureChanged);

            return true;
        }

        public bool RemoveFeat(ushort featID)
        {
            bool removed = false;

            while (_feats.Remove(featID))
            {
                removed = true;
            }

            if (!removed)
            {
                return false;
            }

            _featsModified = true;

            RaiseEvent(FeatsChanged);
            RaiseEvent(CreatureChanged);

            return true;
        }

        public void ClearFeats()
        {
            if (_feats.Count == 0)
            {
                return;
            }

            _feats.Clear();
            _featsModified = true;

            RaiseEvent(FeatsChanged);
            RaiseEvent(CreatureChanged);
        }

        public void AddFeats(IEnumerable<ushort> featIDs)
        {
            if (featIDs == null)
            {
                throw new ArgumentNullException("featIDs");
            }

            foreach (ushort id in featIDs)
            {
                AddFeat(id);
            }
        }

        public void SelectAllFeats()
        {
            foreach (
                CreatureTableOption option
                in GetAvailableFeats())
            {
                if (!option.IsUndefined &&
                    option.ID <= UInt16.MaxValue)
                {
                    AddFeat((ushort)option.ID);
                }
            }
        }

        public string GetFeatName(ushort featID)
        {
            return GetTableOptionName(
                "feat",
                "name",
                featID,
                true);
        }

        public string GetFeatSummary()
        {
            StringBuilder builder = new StringBuilder();

            foreach (ushort featID in _feats)
            {
                builder.AppendLine(
                    HasResourceLoader
                        ? GetFeatName(featID)
                        : featID.ToString());
            }

            return builder.ToString();
        }

        #endregion

        #region Force Power Definitions

        public static bool IsForcePowerUserType(
            int userType)
        {
            return userType == 1 ||
                   userType == -2 ||
                   userType == 6;
        }

        public static bool IsSpecialAbilityUserType(
            int userType)
        {
            return userType == 2;
        }

        private IList<CreatureTableOption> GetSpellOptions(
            bool specialAbilities)
        {
            cls2DA spells = ReadCls2DA("spells");

            List<CreatureTableOption> result =
                new List<CreatureTableOption>();

            for (int i = 0; i < spells.RowCount; i++)
            {
                int userType;

                string rawType = Convert.ToString(
                    spells.GetIndiceData(i, "usertype"),
                    CultureInfo.InvariantCulture);

                if (!Int32.TryParse(
                    rawType,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out userType))
                {
                    continue;
                }

                bool accepted = specialAbilities
                    ? IsSpecialAbilityUserType(userType)
                    : IsForcePowerUserType(userType);

                if (!accepted)
                {
                    continue;
                }

                string rawName = Convert.ToString(
                    spells.GetIndiceData(i, "name"),
                    CultureInfo.InvariantCulture);

                if (String.IsNullOrWhiteSpace(rawName) ||
                    rawName == "****")
                {
                    continue;
                }

                result.Add(
                    new CreatureTableOption(
                        i,
                        ResolveTableName(rawName, true),
                        rawName));
            }

            return result.AsReadOnly();
        }

        public IList<CreatureTableOption>
            GetAvailableForcePowers()
        {
            return GetSpellOptions(false);
        }

        public IList<CreatureTableOption>
            GetAvailableSpecialAbilities()
        {
            return GetSpellOptions(true);
        }

        public string GetSpellName(ushort spellID)
        {
            return GetTableOptionName(
                "spells",
                "name",
                spellID,
                true);
        }

        #endregion

        #region Force Power Management

        private List<CreatureSpellEntry> GetSpellList(
            int classIndex)
        {
            ValidateClassIndex(classIndex);

            List<CreatureSpellEntry> entries;

            if (!_forcePowers.TryGetValue(
                classIndex,
                out entries))
            {
                entries = new List<CreatureSpellEntry>();

                _forcePowers.Add(classIndex, entries);
            }

            return entries;
        }

        public IList<CreatureSpellEntry> GetForcePowers(
            int classIndex)
        {
            List<CreatureSpellEntry> result =
                new List<CreatureSpellEntry>();

            foreach (
                CreatureSpellEntry entry
                in GetSpellList(classIndex))
            {
                result.Add(entry.Clone());
            }

            return result.AsReadOnly();
        }

        public IList<CreatureSpellEntry> GetForcePowers()
        {
            return GetForcePowers(0);
        }

        public int GetForcePowerCount(int classIndex)
        {
            return GetSpellList(classIndex).Count;
        }

        public bool HasForcePower(
            int classIndex,
            ushort spellID)
        {
            foreach (
                CreatureSpellEntry entry
                in GetSpellList(classIndex))
            {
                if (entry.SpellID == spellID)
                {
                    return true;
                }
            }

            return false;
        }

        public bool AddForcePower(
            int classIndex,
            ushort spellID)
        {
            return AddForcePower(
                classIndex,
                new CreatureSpellEntry(spellID));
        }

        public bool AddForcePower(ushort spellID)
        {
            return AddForcePower(0, spellID);
        }

        public bool AddForcePower(
            int classIndex,
            CreatureSpellEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            if (HasForcePower(
                classIndex,
                entry.SpellID))
            {
                return false;
            }

            GetSpellList(classIndex).Add(entry.Clone());

            MarkSpellListModified(classIndex);

            return true;
        }

        public bool RemoveForcePower(
            int classIndex,
            ushort spellID)
        {
            int removed = GetSpellList(classIndex)
                .RemoveAll(
                    delegate(CreatureSpellEntry entry)
                    {
                        return entry.SpellID == spellID;
                    });

            if (removed == 0)
            {
                return false;
            }

            MarkSpellListModified(classIndex);

            return true;
        }

        public void SetForcePowerMetadata(
            int classIndex,
            ushort spellID,
            byte metaMagic,
            byte flags)
        {
            foreach (
                CreatureSpellEntry entry
                in GetSpellList(classIndex))
            {
                if (entry.SpellID == spellID)
                {
                    entry.SpellMetaMagic = metaMagic;
                    entry.SpellFlags = flags;

                    MarkSpellListModified(classIndex);
                    return;
                }
            }

            throw new KeyNotFoundException(
                "The creature does not know this spell.");
        }

        public void ClearForcePowers(int classIndex)
        {
            List<CreatureSpellEntry> entries =
                GetSpellList(classIndex);

            if (entries.Count == 0)
            {
                return;
            }

            entries.Clear();

            MarkSpellListModified(classIndex);
        }

        public void ClearForcePowers()
        {
            ClearForcePowers(0);
        }

        public void SelectAllForcePowers(int classIndex)
        {
            foreach (
                CreatureTableOption option
                in GetAvailableForcePowers())
            {
                if (option.ID <= UInt16.MaxValue)
                {
                    AddForcePower(
                        classIndex,
                        (ushort)option.ID);
                }
            }
        }

        public string GetForcePowerSummary(int classIndex)
        {
            StringBuilder builder = new StringBuilder();

            foreach (
                CreatureSpellEntry entry
                in GetSpellList(classIndex))
            {
                builder.AppendLine(
                    HasResourceLoader
                        ? GetSpellName(entry.SpellID)
                        : entry.SpellID.ToString());
            }

            return builder.ToString();
        }

        private void MarkSpellListModified(int classIndex)
        {
            _modifiedSpellLists.Add(classIndex);

            RaiseEvent(ForcePowersChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Inventory Management

        private static IList<CreatureInventoryEntry>
            CopyInventoryList(
                IEnumerable<CreatureInventoryEntry> entries)
        {
            List<CreatureInventoryEntry> result =
                new List<CreatureInventoryEntry>();

            foreach (CreatureInventoryEntry entry in entries)
            {
                result.Add(entry.Clone());
            }

            return result.AsReadOnly();
        }

        public IList<CreatureInventoryEntry> GetInventory()
        {
            return CopyInventoryList(_inventory);
        }

        public IList<CreatureInventoryEntry> GetEquipment()
        {
            return CopyInventoryList(_equipment);
        }

        public void AddInventoryItem(
            string resourceReference,
            bool dropable)
        {
            AddInventoryItem(
                resourceReference,
                1,
                dropable);
        }

        public void AddInventoryItem(
            string resourceReference,
            int quantity,
            bool dropable)
        {
            resourceReference = NormalizeResRef(
                resourceReference,
                false);

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "quantity");
            }

            if ((long)_inventory.Count + quantity >
                UInt16.MaxValue + 1L)
            {
                throw new InvalidOperationException(
                    "The inventory exceeds repository limits.");
            }

            for (int i = 0; i < quantity; i++)
            {
                int position = _inventory.Count;

                _inventory.Add(
                    new CreatureInventoryEntry(
                        resourceReference,
                        dropable)
                    {
                        IsEquipped = false,
                        StructureType = position,
                        RepositoryPositionX =
                            (ushort)position,
                        RepositoryPositionY = 0
                    });
            }

            MarkInventoryModified();
        }

        public void AddInventoryItem(
            CreatureInventoryEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }

            CreatureInventoryEntry copy = entry.Clone();

            copy.ResRef = NormalizeResRef(
                copy.ResRef,
                false);

            copy.IsEquipped = false;

            _inventory.Add(copy);

            MarkInventoryModified();
        }

        public int CountInventoryItems(
            string resourceReference)
        {
            resourceReference = NormalizeResRef(
                resourceReference,
                false);

            int count = 0;

            foreach (
                CreatureInventoryEntry entry
                in _inventory)
            {
                if (String.Equals(
                    entry.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        public bool ContainsInventoryItem(
            string resourceReference)
        {
            return CountInventoryItems(
                resourceReference) > 0;
        }

        public void RemoveInventoryItemAt(int index)
        {
            _inventory.RemoveAt(index);

            MarkInventoryModified();
        }

        public int RemoveInventoryItems(
            string resourceReference)
        {
            resourceReference = NormalizeResRef(
                resourceReference,
                false);

            int removed = _inventory.RemoveAll(
                delegate(CreatureInventoryEntry entry)
                {
                    return String.Equals(
                        entry.ResRef,
                        resourceReference,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (removed > 0)
            {
                MarkInventoryModified();
            }

            return removed;
        }

        public void ClearInventory()
        {
            if (_inventory.Count == 0)
            {
                return;
            }

            _inventory.Clear();

            MarkInventoryModified();
        }

        public void SetInventoryItemDropable(
            int index,
            bool dropable)
        {
            _inventory[index].Dropable = dropable;

            MarkInventoryModified();
        }

        public void ReindexInventory()
        {
            if (_inventory.Count > UInt16.MaxValue + 1L)
            {
                throw new InvalidOperationException(
                    "The inventory exceeds repository limits.");
            }

            for (int i = 0; i < _inventory.Count; i++)
            {
                _inventory[i].StructureType = i;
                _inventory[i].RepositoryPositionX = (ushort)i;
                _inventory[i].RepositoryPositionY = 0;
            }

            MarkInventoryModified();
        }

        private void MarkInventoryModified()
        {
            _inventoryModified = true;

            RaiseEvent(InventoryChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Equipment Management

        public CreatureInventoryEntry GetEquippedItem(
            int equipmentSlot)
        {
            foreach (
                CreatureInventoryEntry entry
                in _equipment)
            {
                if (entry.EquipmentSlot == equipmentSlot)
                {
                    return entry.Clone();
                }
            }

            return null;
        }

        public bool IsEquipmentSlotOccupied(
            int equipmentSlot)
        {
            return GetEquippedItem(equipmentSlot) != null;
        }

        public void EquipItem(
            string resourceReference,
            int equipmentSlot,
            bool dropable)
        {
            if (equipmentSlot <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "equipmentSlot");
            }

            resourceReference = NormalizeResRef(
                resourceReference,
                false);

            _equipment.RemoveAll(
                delegate(CreatureInventoryEntry entry)
                {
                    return entry.EquipmentSlot ==
                           equipmentSlot;
                });

            _equipment.Add(
                new CreatureInventoryEntry(
                    resourceReference,
                    dropable)
                {
                    IsEquipped = true,
                    StructureType = equipmentSlot
                });

            MarkEquipmentModified();
        }

        public bool UnequipItem(int equipmentSlot)
        {
            return UnequipItem(equipmentSlot, false);
        }

        public bool UnequipItem(
            int equipmentSlot,
            bool moveToInventory)
        {
            CreatureInventoryEntry entry =
                GetEquippedItem(equipmentSlot);

            if (entry == null)
            {
                return false;
            }

            if (moveToInventory)
            {
                AddInventoryItem(
                    entry.ResRef,
                    entry.Dropable);
            }

            _equipment.RemoveAll(
                delegate(CreatureInventoryEntry item)
                {
                    return item.EquipmentSlot ==
                           equipmentSlot;
                });

            MarkEquipmentModified();

            return true;
        }

        public void ClearEquipment()
        {
            if (_equipment.Count == 0)
            {
                return;
            }

            _equipment.Clear();

            MarkEquipmentModified();
        }

        public void SetEquipmentDropable(
            int equipmentSlot,
            bool dropable)
        {
            foreach (
                CreatureInventoryEntry entry
                in _equipment)
            {
                if (entry.EquipmentSlot == equipmentSlot)
                {
                    entry.Dropable = dropable;

                    MarkEquipmentModified();
                    return;
                }
            }

            throw new KeyNotFoundException(
                "The equipment slot is empty.");
        }

        private void MarkEquipmentModified()
        {
            _equipmentModified = true;

            RaiseEvent(EquipmentChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Change Tracking

        private void CaptureOriginalValues()
        {
            _originalValues.Clear();
            _originalLanguages.Clear();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value);
            }

            foreach (
                KeyValuePair<string, int> entry
                in _localizedLanguages)
            {
                _originalLanguages.Add(
                    entry.Key,
                    entry.Value);
            }

            _featsModified = false;
            _inventoryModified = false;
            _equipmentModified = false;

            _modifiedSpellLists.Clear();
        }

        public bool IsFieldModified(string field)
        {
            object current;
            object original;

            bool hasCurrent =
                _values.TryGetValue(field, out current);

            bool hasOriginal =
                _originalValues.TryGetValue(
                    field,
                    out original);

            if (hasCurrent != hasOriginal ||
                !Object.Equals(current, original))
            {
                return true;
            }

            int currentLanguage;
            int originalLanguage;

            if (_localizedLanguages.TryGetValue(
                field,
                out currentLanguage))
            {
                if (!_originalLanguages.TryGetValue(
                    field,
                    out originalLanguage))
                {
                    return true;
                }

                return currentLanguage != originalLanguage;
            }

            return false;
        }

        public IList<string> GetModifiedFields()
        {
            List<string> result = new List<string>();

            foreach (string field in _values.Keys)
            {
                if (IsFieldModified(field))
                {
                    result.Add(field);
                }
            }

            result.Sort(StringComparer.Ordinal);

            return result.AsReadOnly();
        }

        public object GetOriginalFieldValue(string field)
        {
            object value;

            return _originalValues.TryGetValue(
                field,
                out value)
                ? value
                : null;
        }

        public void ResetField(string field)
        {
            object value;

            if (_originalValues.TryGetValue(
                field,
                out value))
            {
                _values[field] = value;
            }
            else
            {
                _values.Remove(field);
            }

            int languageID;

            if (_originalLanguages.TryGetValue(
                field,
                out languageID))
            {
                _localizedLanguages[field] = languageID;
            }

            RaiseEvent(CreatureChanged);
        }

        public void ResetChanges()
        {
            Setup();

            RaiseEvent(ChangesReset);
            RaiseEvent(CreatureChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation

        public static bool IsValidResRef(
            string value,
            bool allowEmpty)
        {
            if (String.IsNullOrEmpty(value))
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
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        private static string NormalizeResRef(
            string value,
            bool allowEmpty)
        {
            value = (value ?? String.Empty).Trim();

            if (!IsValidResRef(value, allowEmpty))
            {
                throw new ArgumentException(
                    "Invalid resource reference.",
                    "value");
            }

            return value;
        }

        private void ValidateTableIndex(
            List<string> errors,
            string tableName,
            string fieldName,
            int id)
        {
            cls2DA table;

            if (!_tables.TryGetValue(
                tableName,
                out table))
            {
                return;
            }

            if (id < 0 || id >= table.RowCount)
            {
                errors.Add(
                    fieldName +
                    " contains an invalid 2DA row index: " +
                    id);
            }
        }

        private void ValidateIntegerRange(
            List<string> errors,
            string field,
            int minimum,
            int maximum)
        {
            int value = GetInteger(field);

            if (value < minimum || value > maximum)
            {
                errors.Add(
                    field + " must be between " +
                    minimum + " and " + maximum + ".");
            }
        }

        public IList<string> GetValidationErrors()
        {
            List<string> errors = new List<string>();

            ValidateIntegerRange(
                errors, "GoodEvil", 0, 100);

            foreach (string field in AbilityFields)
            {
                ValidateIntegerRange(
                    errors, field, 0, Byte.MaxValue);
            }

            string[] byteFields =
            {
                "Gender",
                "Race",
                "SubraceIndex",
                "Phenotype",
                "BodyBag",
                "NaturalAC",
                "PerceptionRange"
            };

            foreach (string field in byteFields)
            {
                ValidateIntegerRange(
                    errors, field, 0, Byte.MaxValue);
            }

            string[] wordFields =
            {
                "Appearance_Type",
                "PortraitId",
                "FactionID",
                "SoundSetFile"
            };

            foreach (string field in wordFields)
            {
                ValidateIntegerRange(
                    errors, field, 0, UInt16.MaxValue);
            }

            string[] shortFields =
            {
                "HitPoints",
                "MaxHitPoints",
                "CurrentHitPoints",
                "ForcePoints",
                "CurrentForce"
            };

            foreach (string field in shortFields)
            {
                ValidateIntegerRange(
                    errors,
                    field,
                    Int16.MinValue,
                    Int16.MaxValue);
            }

            if (Single.IsNaN(ChallengeRating) ||
                Single.IsInfinity(ChallengeRating) ||
                ChallengeRating < 0)
            {
                errors.Add("Invalid challenge rating.");
            }

            if (MaximumHitPoints < 0)
            {
                errors.Add(
                    "Maximum hit points cannot be negative.");
            }

            if (ForcePoints < 0)
            {
                errors.Add(
                    "Force points cannot be negative.");
            }

            if (!IsValidResRef(TemplateResRef, true))
            {
                errors.Add("Invalid template ResRef.");
            }

            if (!IsValidResRef(Conversation, true))
            {
                errors.Add("Invalid conversation ResRef.");
            }

            foreach (string field in ScriptFields)
            {
                if (!IsValidResRef(GetString(field), true))
                {
                    errors.Add(
                        "Invalid script ResRef: " + field);
                }
            }

            ValidateTableIndex(
                errors,
                "appearance",
                "Appearance",
                AppearanceID);

            ValidateTableIndex(
                errors,
                "repute",
                "Faction",
                FactionID);

            ValidateTableIndex(
                errors,
                "gender",
                "Gender",
                GenderID);

            ValidateTableIndex(
                errors,
                "racialtypes",
                "Race",
                RaceID);

            ValidateTableIndex(
                errors,
                "subrace",
                "Subrace",
                SubraceID);

            ValidateTableIndex(
                errors,
                "phenotype",
                "Phenotype",
                PhenotypeID);

            ValidateTableIndex(
                errors,
                "bodybag",
                "Body bag",
                BodyBagID);

            ValidateTableIndex(
                errors,
                "portraits",
                "Portrait",
                PortraitID);

            ValidateTableIndex(
                errors,
                "creaturespeed",
                "Movement rate",
                MovementRateID);

            if (HasSoundSet)
            {
                ValidateTableIndex(
                    errors,
                    "soundset",
                    "Sound set",
                    SoundSetID);
            }

            for (int i = 0; i < ClassCount; i++)
            {
                ValidateTableIndex(
                    errors,
                    "classes",
                    "Class " + i,
                    GetClassID(i));
            }

            foreach (
                CreatureInventoryEntry entry
                in _inventory)
            {
                if (!IsValidResRef(entry.ResRef, false))
                {
                    errors.Add(
                        "Invalid inventory item: " +
                        entry.ResRef);
                }
            }

            HashSet<int> occupiedSlots =
                new HashSet<int>();

            foreach (
                CreatureInventoryEntry entry
                in _equipment)
            {
                if (!IsValidResRef(entry.ResRef, false))
                {
                    errors.Add(
                        "Invalid equipment item: " +
                        entry.ResRef);
                }

                if (entry.EquipmentSlot <= 0)
                {
                    errors.Add(
                        "Invalid equipment slot.");
                }

                if (!occupiedSlots.Add(entry.EquipmentSlot))
                {
                    errors.Add(
                        "Duplicate equipment slot: " +
                        entry.EquipmentSlot);
                }
            }

            if (IsKotor2)
            {
                if (Single.IsNaN(BlindSpot) ||
                    Single.IsInfinity(BlindSpot))
                {
                    errors.Add("Invalid blind spot value.");
                }

                ValidateIntegerRange(
                    errors,
                    "MultiplierSet",
                    0,
                    Byte.MaxValue);
            }

            return errors.AsReadOnly();
        }

        public IList<string> GetValidationWarnings()
        {
            List<string> warnings = new List<string>();

            if (String.IsNullOrWhiteSpace(FullName))
            {
                warnings.Add("The creature has no name.");
            }

            if (String.IsNullOrWhiteSpace(Tag))
            {
                warnings.Add("The creature has no tag.");
            }

            if (String.IsNullOrWhiteSpace(TemplateResRef))
            {
                warnings.Add(
                    "The creature has no template ResRef.");
            }

            if (!HasClasses)
            {
                warnings.Add(
                    "The creature has no class entries.");
            }

            if (CurrentHitPoints > MaximumHitPoints)
            {
                warnings.Add(
                    "Current hit points exceed maximum hit points.");
            }

            if (CurrentForcePoints > ForcePoints)
            {
                warnings.Add(
                    "Current Force points exceed maximum Force points.");
            }

            if (!HasDefinitionTables)
            {
                warnings.Add(
                    "2DA definition indices have not been verified.");
            }

            return warnings.AsReadOnly();
        }

        public void Validate()
        {
            IList<string> errors = GetValidationErrors();

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        public string GetValidationInformation()
        {
            StringBuilder builder = new StringBuilder();

            foreach (string error in GetValidationErrors())
            {
                builder.AppendLine("ERROR: " + error);
            }

            foreach (
                string warning
                in GetValidationWarnings())
            {
                builder.AppendLine("WARNING: " + warning);
            }

            if (builder.Length == 0)
            {
                builder.AppendLine(
                    "No validation issues detected.");
            }

            return builder.ToString();
        }

        #endregion

        #region GFF Serialization

        private void EnsureList(
            string parentPath,
            string fieldName)
        {
            string path =
                String.IsNullOrEmpty(parentPath)
                ? fieldName
                : parentPath + "." + fieldName;

            if (!_utc.VerifyNodeExists(path))
            {
                _utc.CreateList(parentPath, fieldName);
            }
        }

        private void WriteLocalizedField(string field)
        {
            if (!IsFieldModified(field))
            {
                return;
            }

            string value = GetString(field);
            int languageID = GetLanguageID(field);

            if (field == "Description")
            {
                value = value.Replace("\r\n", "\n")
                             .Replace("\r", "\n");
            }

            if (!_utc.VerifyNodeExists(field))
            {
                _utc.AddFieldToStruct(
                    String.Empty,
                    field,
                    (int)GFFField.GFF_CExoLocString,
                    new GFFExoLocString(
                        value,
                        languageID));
            }
            else
            {
                _utc.SetCExoLocStringNodeValue(
                    field,
                    value,
                    languageID);
            }
        }

        private bool IsLocalizedField(string field)
        {
            return Array.IndexOf(
                LocalizedFields,
                field) >= 0;
        }

        private void WriteScalarField(
            string field,
            object value)
        {
            if (!IsFieldModified(field))
            {
                return;
            }

            if (IsLocalizedField(field))
            {
                WriteLocalizedField(field);
                return;
            }

            if (_utc.VerifyNodeExists(field))
            {
                object original =
                    _utc.GetNodeValue(field);

                if (value is bool)
                {
                    value = (byte)(
                        (bool)value ? 1 : 0);
                }
                else if (original != null &&
                         !(value is string) &&
                         !(original is bool))
                {
                    value = Convert.ChangeType(
                        value,
                        original.GetType(),
                        CultureInfo.InvariantCulture);
                }

                _utc.SetNodeValue(field, value);
                return;
            }

            WriteMissingField(field, value);
        }

        private void WriteMissingField(
            string field,
            object value)
        {
            if (field.IndexOf('.') >= 0 ||
                field.IndexOf('(') >= 0)
            {
                throw new InvalidOperationException(
                    "Cannot create a missing nested field: " +
                    field);
            }

            GFFField type;

            if (value is bool)
            {
                type = GFFField.GFF_byte;
                value = (byte)((bool)value ? 1 : 0);
            }
            else if (value is float)
            {
                type = GFFField.GFF_float;
            }
            else if (value is string)
            {
                bool resRef =
                    field == "TemplateResRef" ||
                    field == "Conversation" ||
                    Array.IndexOf(ScriptFields, field) >= 0;

                type = resRef
                    ? GFFField.GFF_CResRef
                    : GFFField.GFF_CExoString;
            }
            else
            {
                switch (field)
                {
                    case "Appearance_Type":
                    case "PortraitId":
                    case "FactionID":
                    case "SoundSetFile":

                        type = GFFField.GFF_word;
                        value = Convert.ToUInt16(value);
                        break;

                    case "HitPoints":
                    case "MaxHitPoints":
                    case "CurrentHitPoints":
                    case "ForcePoints":
                    case "CurrentForce":

                        type = GFFField.GFF_short;
                        value = Convert.ToInt16(value);
                        break;

                    case "WalkRate":
                    case "MovementRate":

                        type = GFFField.GFF_int;
                        value = Convert.ToInt32(value);
                        break;

                    default:

                        type = GFFField.GFF_byte;
                        value = Convert.ToByte(value);
                        break;
                }
            }

            _utc.AddFieldToStruct(
                String.Empty,
                field,
                (int)type,
                value);
        }

        private void WriteFeatList()
        {
            if (!_featsModified)
            {
                return;
            }

            EnsureList(String.Empty, "FeatList");

            _utc.ClearListElements("FeatList");

            foreach (ushort featID in _feats)
            {
                GFF_Struct structure =
                    new GFF_Struct(1, 1);

                structure.fields[0] =
                    new GFF_Field(
                        GFFField.GFF_word,
                        "Feat",
                        featID);

                _utc.AddListElement(
                    "FeatList",
                    structure);
            }
        }

        private void WriteForcePowerLists()
        {
            foreach (int classIndex in _modifiedSpellLists)
            {
                string parentPath =
                    GetClassPath(classIndex);

                string listPath =
                    parentPath + ".KnownList0";

                EnsureList(parentPath, "KnownList0");

                _utc.ClearListElements(listPath);

                foreach (
                    CreatureSpellEntry entry
                    in GetSpellList(classIndex))
                {
                    GFF_Struct structure =
                        new GFF_Struct(3, 3);

                    structure.fields[0] =
                        new GFF_Field(
                            GFFField.GFF_word,
                            "Spell",
                            entry.SpellID);

                    structure.fields[1] =
                        new GFF_Field(
                            GFFField.GFF_byte,
                            "SpellMetaMagic",
                            entry.SpellMetaMagic);

                    structure.fields[2] =
                        new GFF_Field(
                            GFFField.GFF_byte,
                            "SpellFlags",
                            entry.SpellFlags);

                    _utc.AddListElement(
                        listPath,
                        structure);
                }
            }
        }

        private void WriteInventoryList()
        {
            if (!_inventoryModified)
            {
                return;
            }

            EnsureList(String.Empty, "ItemList");

            _utc.ClearListElements("ItemList");

            foreach (
                CreatureInventoryEntry entry
                in _inventory)
            {
                GFF_Struct structure =
                    new GFF_Struct(
                        4,
                        entry.StructureType);

                structure.fields[0] =
                    new GFF_Field(
                        GFFField.GFF_CResRef,
                        "InventoryRes",
                        entry.ResRef);

                structure.fields[1] =
                    new GFF_Field(
                        GFFField.GFF_word,
                        "Repos_PosX",
                        entry.RepositoryPositionX);

                structure.fields[2] =
                    new GFF_Field(
                        GFFField.GFF_word,
                        "Repos_PosY",
                        entry.RepositoryPositionY);

                structure.fields[3] =
                    new GFF_Field(
                        GFFField.GFF_byte,
                        "Dropable",
                        (byte)(entry.Dropable ? 1 : 0));

                _utc.AddListElement(
                    "ItemList",
                    structure);
            }
        }

        private void WriteEquipmentList()
        {
            if (!_equipmentModified)
            {
                return;
            }

            EnsureList(
                String.Empty,
                "Equip_ItemList");

            _utc.ClearListElements("Equip_ItemList");

            foreach (
                CreatureInventoryEntry entry
                in _equipment)
            {
                GFF_Struct structure =
                    new GFF_Struct(
                        2,
                        entry.EquipmentSlot);

                structure.fields[0] =
                    new GFF_Field(
                        GFFField.GFF_CResRef,
                        "EquippedRes",
                        entry.ResRef);

                structure.fields[1] =
                    new GFF_Field(
                        GFFField.GFF_byte,
                        "Dropable",
                        (byte)(entry.Dropable ? 1 : 0));

                _utc.AddListElement(
                    "Equip_ItemList",
                    structure);
            }
        }

        public void SetGFFNodeValues()
        {
            Validate();

            foreach (
                KeyValuePair<string, object> entry
                in _values)
            {
                WriteScalarField(
                    entry.Key,
                    entry.Value);
            }

            WriteFeatList();
            WriteForcePowerLists();
            WriteInventoryList();
            WriteEquipmentList();
        }

        public void ApplyChanges()
        {
            SetGFFNodeValues();
            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        public clsUTC BuildResource()
        {
            ApplyChanges();

            return _utc;
        }

        #endregion

        #region File Saving

        public void SetDirectEditMode(
            string editingPath)
        {
            EditingFilePath = editingPath;
            IsDirectEdit = true;
        }

        public void ClearEditingFilePath()
        {
            EditingFilePath = String.Empty;
            IsDirectEdit = false;
        }

        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No editing file path has been assigned.");
            }

            Save(EditingFilePath, true);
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
            {
                throw new ArgumentException(
                    "A file path is required.",
                    "filePath");
            }

            filePath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(filePath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The output file must use the UTC extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (File.Exists(filePath) && !overwrite)
            {
                throw new IOException(
                    "The output file already exists.");
            }

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") +
                ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _utc.WriteFile(
                    temporaryPath,
                    "UTC");

                if (File.Exists(filePath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The output file already exists.");
                    }

                    File.Replace(
                        temporaryPath,
                        filePath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        filePath);
                }

                EditingFilePath = filePath;

                CaptureOriginalValues();

                RaiseEvent(CreatureSaved);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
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
            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (!IsValidResRef(TemplateResRef, false))
            {
                throw new InvalidOperationException(
                    "A valid template ResRef is required.");
            }

            string path = Path.Combine(
                directory,
                TemplateResRef + ResourceExtension);

            Save(path, overwrite);

            return path;
        }

        #endregion

        #region Information

        public string GetEditorTitle()
        {
            return "Creature Editor - " + GameName;
        }

        public string GetEditorTitle(string name)
        {
            return "Creature Editor - " + name;
        }

        public string GetAbilityInformation()
        {
            StringBuilder builder = new StringBuilder();

            foreach (
                CreatureAbility ability
                in Enum.GetValues(typeof(CreatureAbility)))
            {
                builder.AppendLine(
                    String.Format(
                        "{0}: {1} (Modifier: {2})",
                        ability,
                        GetAbility(ability),
                        GetAbilityModifier(ability)));
            }

            return builder.ToString();
        }

        public string GetClassInformation()
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < ClassCount; i++)
            {
                builder.AppendLine(
                    String.Format(
                        "{0}: Level {1}",
                        HasResourceLoader
                            ? GetClassName(i)
                            : GetClassID(i).ToString(),
                        GetClassLevel(i)));
            }

            builder.AppendLine(
                "Total level: " + TotalClassLevel);

            return builder.ToString();
        }

        public string GetInventoryInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine(
                "Inventory items: " + InventoryCount);

            foreach (
                CreatureInventoryEntry entry
                in _inventory)
            {
                builder.AppendLine(
                    String.Format(
                        "{0} - Dropable: {1}",
                        entry.ResRef,
                        entry.Dropable));
            }

            builder.AppendLine();
            builder.AppendLine(
                "Equipped items: " + EquipmentCount);

            foreach (
                CreatureInventoryEntry entry
                in _equipment)
            {
                builder.AppendLine(
                    String.Format(
                        "Slot {0}: {1}",
                        entry.EquipmentSlot,
                        entry.ResRef));
            }

            return builder.ToString();
        }

        public string GetScriptInformation()
        {
            StringBuilder builder = new StringBuilder();

            foreach (
                KeyValuePair<CreatureScriptEvent, string> entry
                in GetScripts())
            {
                builder.AppendLine(
                    entry.Key + ": " + entry.Value);
            }

            return builder.ToString();
        }

        public string GetInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine(GetEditorTitle());
            builder.AppendLine();

            builder.AppendLine("Name: " + FullName);
            builder.AppendLine("Tag: " + Tag);
            builder.AppendLine("Template: " + TemplateResRef);
            builder.AppendLine("Conversation: " + Conversation);
            builder.AppendLine("Alignment: " + Alignment);
            builder.AppendLine("Appearance: " + AppearanceID);
            builder.AppendLine("Faction: " + FactionID);

            builder.AppendLine(
                "Hit points: " +
                CurrentHitPoints + "/" +
                MaximumHitPoints);

            builder.AppendLine(
                "Force points: " +
                CurrentForcePoints + "/" +
                ForcePoints);

            builder.AppendLine(
                "Challenge rating: " +
                ChallengeRating.ToString(
                    CultureInfo.InvariantCulture));

            builder.AppendLine("Feats: " + FeatCount);
            builder.AppendLine("Force powers: " + ForcePowerCount);
            builder.AppendLine("Inventory: " + InventoryCount);
            builder.AppendLine("Equipment: " + EquipmentCount);
            builder.AppendLine("Modified: " + HasChanges);

            builder.AppendLine();
            builder.AppendLine(GetAbilityInformation());

            builder.AppendLine(GetClassInformation());

            return builder.ToString();
        }

        public string GetGFFInformation()
        {
            return _utc.ToString();
        }

        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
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
            return GetInformation();
        }

        #endregion

        #region Events

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion
    }
}