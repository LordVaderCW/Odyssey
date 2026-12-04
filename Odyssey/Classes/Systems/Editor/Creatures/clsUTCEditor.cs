// Odyssey SDK: clsUTCEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
    /// <summary>Provides utc editor functionality in the Odyssey.Classes.Systems.Editor.Creatures namespace.</summary>
    public sealed class clsUTCEditor
    {
        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".utc";
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;
        /// <summary>Stores the no sound set.</summary>
        public const int NoSoundSet = 65535;
        /// <summary>Stores the perception range offset.</summary>
        public const int PerceptionRangeOffset = 9;
        /// <summary>Stores the minimum alignment.</summary>
        public const int MinimumAlignment = 0;
        /// <summary>Stores the maximum alignment.</summary>
        public const int MaximumAlignment = 100;
        /// <summary>Stores the skill count.</summary>
        public const int SkillCount = 8;

        /// <summary>Stores the utc.</summary>
        private readonly clsUTC _utc;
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

        /// <summary>Stores the localized languages.</summary>
        private readonly Dictionary<string, int> _localizedLanguages =
            new Dictionary<string, int>(
                StringComparer.Ordinal);

        /// <summary>Stores the original languages.</summary>
        private readonly Dictionary<string, int> _originalLanguages =
            new Dictionary<string, int>(
                StringComparer.Ordinal);

        /// <summary>Stores the tables.</summary>
        private readonly Dictionary<string, cls2DA> _tables =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        /// <summary>Stores the feats.</summary>
        private readonly List<ushort> _feats =
            new List<ushort>();

        /// <summary>Stores the force powers.</summary>
        private readonly Dictionary<int, List<CreatureSpellEntry>>
            _forcePowers =
                new Dictionary<int, List<CreatureSpellEntry>>();

        /// <summary>Stores the inventory.</summary>
        private readonly List<CreatureInventoryEntry> _inventory =
            new List<CreatureInventoryEntry>();

        /// <summary>Stores the equipment.</summary>
        private readonly List<CreatureInventoryEntry> _equipment =
            new List<CreatureInventoryEntry>();

        /// <summary>Stores the resource loader.</summary>
        private Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the feats modified.</summary>
        private bool _featsModified;
        /// <summary>Stores the inventory modified.</summary>
        private bool _inventoryModified;
        /// <summary>Stores the equipment modified.</summary>
        private bool _equipmentModified;

        /// <summary>Stores the modified spell lists.</summary>
        private readonly HashSet<int> _modifiedSpellLists =
            new HashSet<int>();

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;
        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;

        /// <summary>Notifies subscribers about the creature changed.</summary>
        public event EventHandler CreatureChanged;
        /// <summary>Notifies subscribers about the feats changed.</summary>
        public event EventHandler FeatsChanged;
        /// <summary>Notifies subscribers about the force powers changed.</summary>
        public event EventHandler ForcePowersChanged;
        /// <summary>Notifies subscribers about the inventory changed.</summary>
        public event EventHandler InventoryChanged;
        /// <summary>Notifies subscribers about the equipment changed.</summary>
        public event EventHandler EquipmentChanged;
        /// <summary>Notifies subscribers about the creature loaded.</summary>
        public event EventHandler CreatureLoaded;
        /// <summary>Notifies subscribers about the creature saved.</summary>
        public event EventHandler CreatureSaved;
        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;
        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;
        /// <summary>Notifies subscribers about the tables loaded.</summary>
        public event EventHandler TablesLoaded;

        /// <summary>Stores the ability fields.</summary>
        private static readonly string[] AbilityFields =
        {
            "Str",
            "Dex",
            "Con",
            "Int",
            "Wis",
            "Cha"
        };

        /// <summary>Stores the script fields.</summary>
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

        /// <summary>Stores the localized fields.</summary>
        private static readonly string[] LocalizedFields =
        {
            "FirstName",
            "LastName",
            "Description"
        };

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTCEditor(int kotorVersionIndex)
            : this(
                new clsUTC(kotorVersionIndex),
                kotorVersionIndex,
                null)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="utc">The utc value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTCEditor(
            clsUTC utc,
            int kotorVersionIndex)
            : this(utc, kotorVersionIndex, null)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="utc">The utc value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: utc.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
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

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="utc">The utc value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="utc">The utc value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="resourceLoader">The resource loader callback.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTCEditor(
            string filePath,
            int kotorVersionIndex)
            : this(filePath, kotorVersionIndex, null)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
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

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTCEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTC(data, kotorVersionIndex),
                kotorVersionIndex,
                null)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTCEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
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

        /// <summary>Gets the utc.</summary>
        public clsUTC UTC
        {
            get { return _utc; }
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
                return IsKotor1 ? "KotOR I" : "KotOR II";
            }
        }

        /// <summary>Gets whether this object has resource loader.</summary>
        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        /// <summary>Gets whether this object has definition tables.</summary>
        public bool HasDefinitionTables
        {
            get { return _tables.Count > 0; }
        }

        /// <summary>Gets the definition table count.</summary>
        public int DefinitionTableCount
        {
            get { return _tables.Count; }
        }

        #endregion

        #region Editing Properties

        /// <summary>Gets or sets the editing file path.</summary>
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

        /// <summary>Gets the editing file name.</summary>
        public string EditingFileName
        {
            get
            {
                return Path.GetFileName(_editingFilePath);
            }
        }

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrEmpty(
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

        /// <summary>Gets or sets the is direct edit.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

        /// <summary>Gets or sets the is save game mode.</summary>
        public bool IsSaveGameMode
        {
            get { return IsDirectEdit; }
            set { IsDirectEdit = value; }
        }

        /// <summary>Gets whether this object has changes.</summary>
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

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Count == 0;
            }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

        #endregion

        #region Identity Properties

        /// <summary>Gets or sets the first name.</summary>
        public string FirstName
        {
            get { return GetString("FirstName"); }
            set { SetValue("FirstName", value); }
        }

        /// <summary>Gets or sets the last name.</summary>
        public string LastName
        {
            get { return GetString("LastName"); }
            set { SetValue("LastName", value); }
        }

        /// <summary>Gets the full name.</summary>
        public string FullName
        {
            get
            {
                return (FirstName + " " + LastName).Trim();
            }
        }

        /// <summary>Gets the display name.</summary>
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

        /// <summary>Gets or sets the description.</summary>
        public string Description
        {
            get { return GetString("Description"); }
            set { SetValue("Description", value); }
        }

        /// <summary>Gets or sets the tag.</summary>
        public string Tag
        {
            get { return GetString("Tag"); }
            set { SetValue("Tag", value); }
        }

        /// <summary>Gets or sets the template res ref.</summary>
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

        /// <summary>Gets or sets the conversation.</summary>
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

        /// <summary>Gets or sets the deity.</summary>
        public string Deity
        {
            get { return GetString("Deity"); }
            set { SetValue("Deity", value); }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get { return GetString("Comment"); }
            set { SetValue("Comment", value); }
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

        /// <summary>Gets or sets the first name language id.</summary>
        public int FirstNameLanguageID
        {
            get { return GetLanguageID("FirstName"); }

            set
            {
                SetLanguageID("FirstName", value);
            }
        }

        /// <summary>Gets or sets the last name language id.</summary>
        public int LastNameLanguageID
        {
            get { return GetLanguageID("LastName"); }

            set
            {
                SetLanguageID("LastName", value);
            }
        }

        /// <summary>Gets or sets the description language id.</summary>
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

        /// <summary>Gets or sets the appearance id.</summary>
        public int AppearanceID
        {
            get { return GetInteger("Appearance_Type"); }
            set { SetValue("Appearance_Type", value); }
        }

        /// <summary>Gets or sets the gender id.</summary>
        public int GenderID
        {
            get { return GetInteger("Gender"); }
            set { SetValue("Gender", value); }
        }

        /// <summary>Gets or sets the race id.</summary>
        public int RaceID
        {
            get { return GetInteger("Race"); }
            set { SetValue("Race", value); }
        }

        /// <summary>Gets or sets the subrace id.</summary>
        public int SubraceID
        {
            get { return GetInteger("SubraceIndex"); }
            set { SetValue("SubraceIndex", value); }
        }

        /// <summary>Gets or sets the phenotype id.</summary>
        public int PhenotypeID
        {
            get { return GetInteger("Phenotype"); }
            set { SetValue("Phenotype", value); }
        }

        /// <summary>Gets or sets the portrait id.</summary>
        public int PortraitID
        {
            get { return GetInteger("PortraitId"); }
            set { SetValue("PortraitId", value); }
        }

        /// <summary>Gets or sets the body bag id.</summary>
        public int BodyBagID
        {
            get { return GetInteger("BodyBag"); }
            set { SetValue("BodyBag", value); }
        }

        /// <summary>Gets or sets the faction id.</summary>
        public int FactionID
        {
            get { return GetInteger("FactionID"); }
            set { SetValue("FactionID", value); }
        }

        /// <summary>Gets or sets the sound set id.</summary>
        public int SoundSetID
        {
            get { return GetInteger("SoundSetFile"); }
            set { SetValue("SoundSetFile", value); }
        }

        /// <summary>Gets whether this object has sound set.</summary>
        public bool HasSoundSet
        {
            get { return SoundSetID != NoSoundSet; }
        }

        /// <summary>Gets or sets the movement rate id.</summary>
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

        /// <summary>Gets or sets the perception range.</summary>
        public int PerceptionRange
        {
            get { return GetInteger("PerceptionRange"); }
            set { SetValue("PerceptionRange", value); }
        }

        /// <summary>Gets or sets the perception range index.</summary>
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

        /// <summary>Gets or sets the strength.</summary>
        public int Strength
        {
            get { return GetAbility(CreatureAbility.Strength); }
            set { SetAbility(CreatureAbility.Strength, value); }
        }

        /// <summary>Gets or sets the dexterity.</summary>
        public int Dexterity
        {
            get { return GetAbility(CreatureAbility.Dexterity); }
            set { SetAbility(CreatureAbility.Dexterity, value); }
        }

        /// <summary>Gets or sets the constitution.</summary>
        public int Constitution
        {
            get { return GetAbility(CreatureAbility.Constitution); }
            set { SetAbility(CreatureAbility.Constitution, value); }
        }

        /// <summary>Gets or sets the intelligence.</summary>
        public int Intelligence
        {
            get { return GetAbility(CreatureAbility.Intelligence); }
            set { SetAbility(CreatureAbility.Intelligence, value); }
        }

        /// <summary>Gets or sets the wisdom.</summary>
        public int Wisdom
        {
            get { return GetAbility(CreatureAbility.Wisdom); }
            set { SetAbility(CreatureAbility.Wisdom, value); }
        }

        /// <summary>Gets or sets the charisma.</summary>
        public int Charisma
        {
            get { return GetAbility(CreatureAbility.Charisma); }
            set { SetAbility(CreatureAbility.Charisma, value); }
        }

        /// <summary>Gets or sets the fortitude bonus.</summary>
        public int FortitudeBonus
        {
            get { return GetInteger("fortbonus"); }
            set { SetValue("fortbonus", value); }
        }

        /// <summary>Gets or sets the reflex bonus.</summary>
        public int ReflexBonus
        {
            get { return GetInteger("refbonus"); }
            set { SetValue("refbonus", value); }
        }

        /// <summary>Gets or sets the will bonus.</summary>
        public int WillBonus
        {
            get { return GetInteger("willbonus"); }
            set { SetValue("willbonus", value); }
        }

        /// <summary>Gets or sets the natural ac.</summary>
        public int NaturalAC
        {
            get { return GetInteger("NaturalAC"); }
            set { SetValue("NaturalAC", value); }
        }

        /// <summary>Gets or sets the challenge rating.</summary>
        public float ChallengeRating
        {
            get { return GetSingle("ChallengeRating"); }
            set { SetValue("ChallengeRating", value); }
        }

        #endregion

        #region Health and Force Properties

        /// <summary>Gets or sets the base hit points.</summary>
        public int BaseHitPoints
        {
            get { return GetInteger("HitPoints"); }
            set { SetValue("HitPoints", value); }
        }

        /// <summary>Gets or sets the maximum hit points.</summary>
        public int MaximumHitPoints
        {
            get { return GetInteger("MaxHitPoints"); }
            set { SetValue("MaxHitPoints", value); }
        }

        /// <summary>Gets or sets the current hit points.</summary>
        public int CurrentHitPoints
        {
            get { return GetInteger("CurrentHitPoints"); }
            set { SetValue("CurrentHitPoints", value); }
        }

        /// <summary>Gets or sets the force points.</summary>
        public int ForcePoints
        {
            get { return GetInteger("ForcePoints"); }
            set { SetValue("ForcePoints", value); }
        }

        /// <summary>Gets or sets the current force points.</summary>
        public int CurrentForcePoints
        {
            get { return GetInteger("CurrentForce"); }
            set { SetValue("CurrentForce", value); }
        }

        /// <summary>Gets the health percentage.</summary>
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

        /// <summary>Gets the force percentage.</summary>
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

        /// <summary>Gets whether the dead condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDead
        {
            get { return CurrentHitPoints <= 0; }
        }

        #endregion

        #region Alignment Properties

        /// <summary>Gets or sets the alignment.</summary>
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

        /// <summary>Gets whether the light side condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsLightSide
        {
            get { return Alignment > 50; }
        }

        /// <summary>Gets whether the dark side condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDarkSide
        {
            get { return Alignment < 50; }
        }

        /// <summary>Gets whether the neutral condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsNeutral
        {
            get { return Alignment == 50; }
        }

        #endregion

        #region Creature Flags

        /// <summary>Gets or sets the disarmable.</summary>
        public bool Disarmable
        {
            get { return GetBoolean("Disarmable"); }
            set { SetValue("Disarmable", value); }
        }

        /// <summary>Gets or sets the plot.</summary>
        public bool Plot
        {
            get { return GetBoolean("Plot"); }
            set { SetValue("Plot", value); }
        }

        /// <summary>Gets or sets the no permanent death.</summary>
        public bool NoPermanentDeath
        {
            get { return GetBoolean("NoPermDeath"); }
            set { SetValue("NoPermDeath", value); }
        }

        /// <summary>Gets or sets the minimum one hit point.</summary>
        public bool MinimumOneHitPoint
        {
            get { return GetBoolean("Min1HP"); }
            set { SetValue("Min1HP", value); }
        }

        /// <summary>Gets or sets the is player character.</summary>
        public bool IsPlayerCharacter
        {
            get { return GetBoolean("IsPC"); }
            set { SetValue("IsPC", value); }
        }

        #endregion

        #region KotOR II Properties

        /// <summary>Gets the supports kotor2 fields.</summary>
        public bool SupportsKotor2Fields
        {
            get { return IsKotor2; }
        }

        /// <summary>Gets or sets the blind spot.</summary>
        public float BlindSpot
        {
            get { return GetSingle("BlindSpot"); }

            set
            {
                RequireKotor2();
                SetValue("BlindSpot", value);
            }
        }

        /// <summary>Gets or sets the multiplier set.</summary>
        public int MultiplierSet
        {
            get { return GetInteger("MultiplierSet"); }

            set
            {
                RequireKotor2();
                SetValue("MultiplierSet", value);
            }
        }

        /// <summary>Gets or sets the ignore creature path.</summary>
        public bool IgnoreCreaturePath
        {
            get { return GetBoolean("IgnoreCrePath"); }

            set
            {
                RequireKotor2();
                SetValue("IgnoreCrePath", value);
            }
        }

        /// <summary>Gets or sets the is hologram.</summary>
        public bool IsHologram
        {
            get { return GetBoolean("Hologram"); }

            set
            {
                RequireKotor2();
                SetValue("Hologram", value);
            }
        }

        /// <summary>Gets or sets the not reorienting.</summary>
        public bool NotReorienting
        {
            get { return GetBoolean("NotReorienting"); }

            set
            {
                RequireKotor2();
                SetValue("NotReorienting", value);
            }
        }

        /// <summary>Performs the require kotor2 operation.</summary>
        /// <exception cref="NotSupportedException">An explicit check fails: This field is specific to KotOR II..</exception>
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

        /// <summary>Gets the class count.</summary>
        public int ClassCount
        {
            get
            {
                return _utc.GetListItemCount("ClassList");
            }
        }

        /// <summary>Gets whether this object has classes.</summary>
        public bool HasClasses
        {
            get { return ClassCount > 0; }
        }

        /// <summary>Gets or sets the primary class id.</summary>
        public int PrimaryClassID
        {
            get { return GetClassID(0); }
            set { SetClassID(0, value); }
        }

        /// <summary>Gets or sets the primary class level.</summary>
        public int PrimaryClassLevel
        {
            get { return GetClassLevel(0); }
            set { SetClassLevel(0, value); }
        }

        /// <summary>Gets the total class level.</summary>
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

        /// <summary>Gets the feat count.</summary>
        public int FeatCount
        {
            get { return _feats.Count; }
        }

        /// <summary>Gets the force power count.</summary>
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

        /// <summary>Gets the inventory count.</summary>
        public int InventoryCount
        {
            get { return _inventory.Count; }
        }

        /// <summary>Gets the equipment count.</summary>
        public int EquipmentCount
        {
            get { return _equipment.Count; }
        }

        /// <summary>Gets whether this object has feats.</summary>
        public bool HasFeats
        {
            get { return FeatCount > 0; }
        }

        /// <summary>Gets whether this object has force powers.</summary>
        public bool HasForcePowers
        {
            get { return ForcePowerCount > 0; }
        }

        /// <summary>Gets whether this object has inventory.</summary>
        public bool HasInventory
        {
            get { return InventoryCount > 0; }
        }

        /// <summary>Gets whether this object has equipment.</summary>
        public bool HasEquipment
        {
            get { return EquipmentCount > 0; }
        }

        #endregion

        #region Setup and Loading

        /// <summary>Performs the setup operation.</summary>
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

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            Setup();
        }

        /// <summary>Loads field.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="defaultValue">The default value value.</param>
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

        /// <summary>Loads localized field.</summary>
        /// <param name="field">The field value.</param>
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

        /// <summary>Loads feats.</summary>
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

        /// <summary>Loads force powers.</summary>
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

        /// <summary>Loads inventory.</summary>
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

        /// <summary>Loads inventory list.</summary>
        /// <param name="listPath">The list path value.</param>
        /// <param name="equipped">The equipped value.</param>
        /// <param name="destination">The destination value.</param>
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

        /// <summary>Gets value.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>_values.TryGetValue(field, out value) ? value : null</c>.</returns>
        private object GetValue(string field)
        {
            object value;

            return _values.TryGetValue(field, out value)
                ? value
                : null;
        }

        /// <summary>Gets string.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>Convert.ToString( GetValue(field), CultureInfo.InvariantCulture)</c>.</returns>
        private string GetString(string field)
        {
            return Convert.ToString(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Gets integer.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>Convert.ToInt32( GetValue(field), CultureInfo.InvariantCulture)</c>.</returns>
        private int GetInteger(string field)
        {
            return Convert.ToInt32(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Gets single.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>Convert.ToSingle( GetValue(field), CultureInfo.InvariantCulture)</c>.</returns>
        private float GetSingle(string field)
        {
            return Convert.ToSingle(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Gets boolean.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>Convert.ToBoolean( GetValue(field), CultureInfo.InvariantCulture)</c>.</returns>
        private bool GetBoolean(string field)
        {
            return Convert.ToBoolean(
                GetValue(field),
                CultureInfo.InvariantCulture);
        }

        /// <summary>Sets value.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Gets field value.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>GetValue(field)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A field name is required..</exception>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Evaluates the HasResourceField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>_utc.VerifyNodeExists(field)</c>.</returns>
        public bool HasResourceField(string field)
        {
            return _utc.VerifyNodeExists(field);
        }

        /// <summary>Evaluates the HasEditableField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>_values.ContainsKey(field)</c>.</returns>
        public bool HasEditableField(string field)
        {
            return _values.ContainsKey(field);
        }

        /// <summary>Gets editable fields.</summary>
        /// <returns>The resulting <c>IDictionary&lt;string, object&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public IDictionary<string, object> GetEditableFields()
        {
            return new Dictionary<string, object>(
                _values,
                StringComparer.Ordinal);
        }

        #endregion

        #region Localized Strings

        /// <summary>Gets language id.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int GetLanguageID(string field)
        {
            int languageID;

            return _localizedLanguages.TryGetValue(
                field,
                out languageID)
                ? languageID
                : DefaultLanguageID;
        }

        /// <summary>Sets language id.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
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

        /// <summary>Sets creature name.</summary>
        /// <param name="firstName">The first name value.</param>
        /// <param name="lastName">The last name value.</param>
        public void SetCreatureName(
            string firstName,
            string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        /// <summary>Sets creature name.</summary>
        /// <param name="firstName">The first name value.</param>
        /// <param name="lastName">The last name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetCreatureName(
            string firstName,
            string lastName,
            int languageID)
        {
            FirstNameLanguageID = languageID;
            LastNameLanguageID = languageID;

            SetCreatureName(firstName, lastName);
        }

        /// <summary>Sets description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetDescription(
            string description,
            int languageID)
        {
            DescriptionLanguageID = languageID;
            Description = description;
        }

        #endregion

        #region Ability Management

        /// <summary>Gets ability field.</summary>
        /// <param name="ability">The ability value.</param>
        /// <returns>The value of <c>AbilityFields[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: ability.</exception>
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

        /// <summary>Gets ability.</summary>
        /// <param name="ability">The ability value.</param>
        /// <returns>The value of <c>GetInteger(GetAbilityField(ability))</c>.</returns>
        public int GetAbility(CreatureAbility ability)
        {
            return GetInteger(GetAbilityField(ability));
        }

        /// <summary>Sets ability.</summary>
        /// <param name="ability">The ability value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: value.</exception>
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

        /// <summary>Gets ability modifier.</summary>
        /// <param name="ability">The ability value.</param>
        /// <returns>The value of <c>(int)Math.Floor( (GetAbility(ability) - 10) / 2.0)</c>.</returns>
        public int GetAbilityModifier(
            CreatureAbility ability)
        {
            return (int)Math.Floor(
                (GetAbility(ability) - 10) / 2.0);
        }

        /// <summary>Configures abilities.</summary>
        /// <param name="strength">The strength value.</param>
        /// <param name="dexterity">The dexterity value.</param>
        /// <param name="constitution">The constitution value.</param>
        /// <param name="intelligence">The intelligence value.</param>
        /// <param name="wisdom">The wisdom value.</param>
        /// <param name="charisma">The charisma value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: Ability values must fit a GFF BYTE..</exception>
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

        /// <summary>Resets abilities.</summary>
        /// <param name="value">The value value.</param>
        public void ResetAbilities(int value)
        {
            ConfigureAbilities(
                value, value, value,
                value, value, value);
        }

        /// <summary>Gets abilities.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Gets skill path.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>&quot;SkillList(&quot; + index + &quot;).Rank&quot;</c>.</returns>
        private static string GetSkillPath(int index)
        {
            return "SkillList(" + index + ").Rank";
        }

        /// <summary>Validates skill.</summary>
        /// <param name="skill">The skill value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: skill.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The creature does not contain this skill..</exception>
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

        /// <summary>Gets skill rank.</summary>
        /// <param name="skill">The skill value.</param>
        /// <returns>The value of <c>GetInteger( GetSkillPath((int)skill))</c>.</returns>
        public int GetSkillRank(CreatureSkill skill)
        {
            ValidateSkill(skill);

            return GetInteger(
                GetSkillPath((int)skill));
        }

        /// <summary>Sets skill rank.</summary>
        /// <param name="skill">The skill value.</param>
        /// <param name="rank">The rank value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: rank.</exception>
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

        /// <summary>Clears skills.</summary>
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

        /// <summary>Gets skills.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Configures hit points.</summary>
        /// <param name="baseHitPoints">The base hit points value.</param>
        /// <param name="maximumHitPoints">The maximum hit points value.</param>
        /// <param name="currentHitPoints">The current hit points value.</param>
        public void ConfigureHitPoints(
            int baseHitPoints,
            int maximumHitPoints,
            int currentHitPoints)
        {
            BaseHitPoints = baseHitPoints;
            MaximumHitPoints = maximumHitPoints;
            CurrentHitPoints = currentHitPoints;
        }

        /// <summary>Configures force points.</summary>
        /// <param name="maximumForce">The maximum force value.</param>
        /// <param name="currentForce">The current force value.</param>
        public void ConfigureForcePoints(
            int maximumForce,
            int currentForce)
        {
            ForcePoints = maximumForce;
            CurrentForcePoints = currentForce;
        }

        /// <summary>Performs the restore health operation.</summary>
        public void RestoreHealth()
        {
            CurrentHitPoints = MaximumHitPoints;
        }

        /// <summary>Performs the restore force operation.</summary>
        public void RestoreForce()
        {
            CurrentForcePoints = ForcePoints;
        }

        /// <summary>Performs the restore health and force operation.</summary>
        public void RestoreHealthAndForce()
        {
            RestoreHealth();
            RestoreForce();
        }

        /// <summary>Sets light side alignment.</summary>
        public void SetLightSideAlignment()
        {
            Alignment = MaximumAlignment;
        }

        /// <summary>Sets dark side alignment.</summary>
        public void SetDarkSideAlignment()
        {
            Alignment = MinimumAlignment;
        }

        /// <summary>Sets neutral alignment.</summary>
        public void SetNeutralAlignment()
        {
            Alignment = 50;
        }

        /// <summary>Clears sound set.</summary>
        public void ClearSoundSet()
        {
            SoundSetID = NoSoundSet;
        }

        #endregion

        #region Class Management

        /// <summary>Gets class path.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>&quot;ClassList(&quot; + index + &quot;)&quot;</c>.</returns>
        private static string GetClassPath(int index)
        {
            return "ClassList(" + index + ")";
        }

        /// <summary>Validates class index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateClassIndex(int index)
        {
            if (index < 0 || index >= ClassCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Gets class id.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetInteger( GetClassPath(index) + &quot;.Class&quot;)</c>.</returns>
        public int GetClassID(int index)
        {
            ValidateClassIndex(index);

            return GetInteger(
                GetClassPath(index) + ".Class");
        }

        /// <summary>Sets class id.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="classID">The class id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: classID.</exception>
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

        /// <summary>Gets class level.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetInteger( GetClassPath(index) + &quot;.ClassLevel&quot;)</c>.</returns>
        public int GetClassLevel(int index)
        {
            ValidateClassIndex(index);

            return GetInteger(
                GetClassPath(index) + ".ClassLevel");
        }

        /// <summary>Sets class level.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="level">The level value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: level.</exception>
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

        /// <summary>Configures class.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="classID">The class id value.</param>
        /// <param name="level">The level value.</param>
        public void ConfigureClass(
            int index,
            int classID,
            int level)
        {
            SetClassID(index, classID);
            SetClassLevel(index, level);
        }

        /// <summary>Finds class index.</summary>
        /// <param name="classID">The class id value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the HasClass predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="classID">The class id value.</param>
        /// <returns>The value of <c>FindClassIndex(classID) &gt;= 0</c>.</returns>
        public bool HasClass(int classID)
        {
            return FindClassIndex(classID) >= 0;
        }

        #endregion

        #region Script Management

        /// <summary>Gets script field.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>ScriptFields[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: scriptEvent.</exception>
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

        /// <summary>Gets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>GetString( GetScriptField(scriptEvent))</c>.</returns>
        public string GetScript(
            CreatureScriptEvent scriptEvent)
        {
            return GetString(
                GetScriptField(scriptEvent));
        }

        /// <summary>Sets script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <param name="resourceReference">The resource reference value.</param>
        public void SetScript(
            CreatureScriptEvent scriptEvent,
            string resourceReference)
        {
            SetValue(
                GetScriptField(scriptEvent),
                NormalizeResRef(resourceReference, true));
        }

        /// <summary>Evaluates the HasScript predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        /// <returns>The value of <c>!String.IsNullOrEmpty( GetScript(scriptEvent))</c>.</returns>
        public bool HasScript(
            CreatureScriptEvent scriptEvent)
        {
            return !String.IsNullOrEmpty(
                GetScript(scriptEvent));
        }

        /// <summary>Clears script.</summary>
        /// <param name="scriptEvent">The script event value.</param>
        public void ClearScript(
            CreatureScriptEvent scriptEvent)
        {
            SetScript(scriptEvent, String.Empty);
        }

        /// <summary>Clears scripts.</summary>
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

        /// <summary>Gets scripts.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Sets resource loader.</summary>
        /// <param name="resourceLoader">The resource loader callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceLoader.</exception>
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

        /// <summary>Reads cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No 2DA resource loader has been configured..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: Unable to load the requested 2DA..</exception>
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

        /// <summary>Loads definition tables.</summary>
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

        /// <summary>Clears definition tables.</summary>
        public void ClearDefinitionTables()
        {
            _tables.Clear();
        }

        /// <summary>Reloads definition tables.</summary>
        public void ReloadDefinitionTables()
        {
            ClearDefinitionTables();
            LoadDefinitionTables();
        }

        /// <summary>Evaluates the IsDefinitionTableLoaded predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>_tables.ContainsKey(tableName)</c>.</returns>
        public bool IsDefinitionTableLoaded(
            string tableName)
        {
            return _tables.ContainsKey(tableName);
        }

        /// <summary>Gets loaded definition tables.</summary>
        /// <returns>The value of <c>names.ToArray()</c>.</returns>
        public string[] GetLoadedDefinitionTables()
        {
            List<string> names =
                new List<string>(_tables.Keys);

            names.Sort(StringComparer.OrdinalIgnoreCase);

            return names.ToArray();
        }

        /// <summary>Resolves table name.</summary>
        /// <param name="rawValue">The raw value value.</param>
        /// <param name="localize">The localize value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets table options.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="localize">The localize value.</param>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets appearances.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;appearance&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetAppearances()
        {
            return GetTableOptions(
                "appearance", "label", false);
        }

        /// <summary>Gets factions.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;repute&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetFactions()
        {
            return GetTableOptions(
                "repute", "label", false);
        }

        /// <summary>Gets body bags.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;bodybag&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetBodyBags()
        {
            return GetTableOptions(
                "bodybag", "label", false);
        }

        /// <summary>Gets genders.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;gender&quot;, &quot;name&quot;, true)</c>.</returns>
        public IList<CreatureTableOption> GetGenders()
        {
            return GetTableOptions(
                "gender", "name", true);
        }

        /// <summary>Gets races.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;racialtypes&quot;, &quot;name&quot;, true)</c>.</returns>
        public IList<CreatureTableOption> GetRaces()
        {
            return GetTableOptions(
                "racialtypes", "name", true);
        }

        /// <summary>Gets subraces.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;subrace&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetSubraces()
        {
            return GetTableOptions(
                "subrace", "label", false);
        }

        /// <summary>Gets phenotypes.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;phenotype&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetPhenotypes()
        {
            return GetTableOptions(
                "phenotype", "label", false);
        }

        /// <summary>Gets movement rates.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;creaturespeed&quot;, &quot;label&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetMovementRates()
        {
            return GetTableOptions(
                "creaturespeed", "label", false);
        }

        /// <summary>Gets classes.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;classes&quot;, &quot;name&quot;, true)</c>.</returns>
        public IList<CreatureTableOption> GetClasses()
        {
            return GetTableOptions(
                "classes", "name", true);
        }

        /// <summary>Gets sound sets.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;soundset&quot;, &quot;label&quot;, true)</c>.</returns>
        public IList<CreatureTableOption> GetSoundSets()
        {
            return GetTableOptions(
                "soundset", "label", true);
        }

        /// <summary>Gets portraits.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;portraits&quot;, &quot;baseresref&quot;, false)</c>.</returns>
        public IList<CreatureTableOption> GetPortraits()
        {
            return GetTableOptions(
                "portraits", "baseresref", false);
        }

        /// <summary>Gets available feats.</summary>
        /// <returns>The value of <c>GetTableOptions( &quot;feat&quot;, &quot;name&quot;, true)</c>.</returns>
        public IList<CreatureTableOption> GetAvailableFeats()
        {
            return GetTableOptions(
                "feat", "name", true);
        }

        /// <summary>Gets table option name.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <param name="columnName">The column name value.</param>
        /// <param name="id">The id value.</param>
        /// <param name="localize">The localize value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets appearance name.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetAppearanceName()
        {
            return GetTableOptionName(
                "appearance",
                "label",
                AppearanceID,
                false);
        }

        /// <summary>Gets faction name.</summary>
        /// <returns>The value of <c>GetTableOptionName( &quot;repute&quot;, &quot;label&quot;, FactionID, false)</c>.</returns>
        public string GetFactionName()
        {
            return GetTableOptionName(
                "repute",
                "label",
                FactionID,
                false);
        }

        /// <summary>Gets class name.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetClassName(int index)
        {
            return GetTableOptionName(
                "classes",
                "name",
                GetClassID(index),
                true);
        }

        /// <summary>Gets portrait res ref.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets feats.</summary>
        /// <returns>The value of <c>new List&lt;ushort&gt;( _feats).AsReadOnly()</c>.</returns>
        public IList<ushort> GetFeats()
        {
            return new List<ushort>(
                _feats).AsReadOnly();
        }

        /// <summary>Evaluates the HasFeat predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="featID">The feat id value.</param>
        /// <returns>The value of <c>_feats.Contains(featID)</c>.</returns>
        public bool HasFeat(ushort featID)
        {
            return _feats.Contains(featID);
        }

        /// <summary>Adds feat.</summary>
        /// <param name="featID">The feat id value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Removes feat.</summary>
        /// <param name="featID">The feat id value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Clears feats.</summary>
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

        /// <summary>Adds feats.</summary>
        /// <param name="featIDs">The feat i ds value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: featIDs.</exception>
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

        /// <summary>Selects all feats.</summary>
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

        /// <summary>Gets feat name.</summary>
        /// <param name="featID">The feat id value.</param>
        /// <returns>The value of <c>GetTableOptionName( &quot;feat&quot;, &quot;name&quot;, featID, true)</c>.</returns>
        public string GetFeatName(ushort featID)
        {
            return GetTableOptionName(
                "feat",
                "name",
                featID,
                true);
        }

        /// <summary>Gets feat summary.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Evaluates the IsForcePowerUserType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="userType">The user type value.</param>
        /// <returns>The value of <c>userType == 1 || userType == -2 || userType == 6</c>.</returns>
        public static bool IsForcePowerUserType(
            int userType)
        {
            return userType == 1 ||
                   userType == -2 ||
                   userType == 6;
        }

        /// <summary>Evaluates the IsSpecialAbilityUserType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="userType">The user type value.</param>
        /// <returns>The value of <c>userType == 2</c>.</returns>
        public static bool IsSpecialAbilityUserType(
            int userType)
        {
            return userType == 2;
        }

        /// <summary>Gets spell options.</summary>
        /// <param name="specialAbilities">The special abilities value.</param>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets available force powers.</summary>
        /// <returns>The value of <c>GetSpellOptions(false)</c>.</returns>
        public IList<CreatureTableOption>
            GetAvailableForcePowers()
        {
            return GetSpellOptions(false);
        }

        /// <summary>Gets available special abilities.</summary>
        /// <returns>The value of <c>GetSpellOptions(true)</c>.</returns>
        public IList<CreatureTableOption>
            GetAvailableSpecialAbilities()
        {
            return GetSpellOptions(true);
        }

        /// <summary>Gets spell name.</summary>
        /// <param name="spellID">The spell id value.</param>
        /// <returns>The value of <c>GetTableOptionName( &quot;spells&quot;, &quot;name&quot;, spellID, true)</c>.</returns>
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

        /// <summary>Gets spell list.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <returns>The value of <c>entries</c>.</returns>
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

        /// <summary>Gets force powers.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets force powers.</summary>
        /// <returns>The value of <c>GetForcePowers(0)</c>.</returns>
        public IList<CreatureSpellEntry> GetForcePowers()
        {
            return GetForcePowers(0);
        }

        /// <summary>Gets force power count.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <returns>The value of <c>GetSpellList(classIndex).Count</c>.</returns>
        public int GetForcePowerCount(int classIndex)
        {
            return GetSpellList(classIndex).Count;
        }

        /// <summary>Evaluates the HasForcePower predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <param name="spellID">The spell id value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Adds force power.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <param name="spellID">The spell id value.</param>
        /// <returns>The value of <c>AddForcePower( classIndex, new CreatureSpellEntry(spellID))</c>.</returns>
        public bool AddForcePower(
            int classIndex,
            ushort spellID)
        {
            return AddForcePower(
                classIndex,
                new CreatureSpellEntry(spellID));
        }

        /// <summary>Adds force power.</summary>
        /// <param name="spellID">The spell id value.</param>
        /// <returns>The value of <c>AddForcePower(0, spellID)</c>.</returns>
        public bool AddForcePower(ushort spellID)
        {
            return AddForcePower(0, spellID);
        }

        /// <summary>Adds force power.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <param name="entry">The entry value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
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

        /// <summary>Removes force power.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <param name="spellID">The spell id value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Sets force power metadata.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <param name="spellID">The spell id value.</param>
        /// <param name="metaMagic">The meta magic value.</param>
        /// <param name="flags">The flags value.</param>
        /// <exception cref="KeyNotFoundException">An explicit check fails: The creature does not know this spell..</exception>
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

        /// <summary>Clears force powers.</summary>
        /// <param name="classIndex">The class index value.</param>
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

        /// <summary>Clears force powers.</summary>
        public void ClearForcePowers()
        {
            ClearForcePowers(0);
        }

        /// <summary>Selects all force powers.</summary>
        /// <param name="classIndex">The class index value.</param>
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

        /// <summary>Gets force power summary.</summary>
        /// <param name="classIndex">The class index value.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Performs the mark spell list modified operation.</summary>
        /// <param name="classIndex">The class index value.</param>
        private void MarkSpellListModified(int classIndex)
        {
            _modifiedSpellLists.Add(classIndex);

            RaiseEvent(ForcePowersChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Inventory Management

        /// <summary>Copies inventory list.</summary>
        /// <param name="entries">The entries value.</param>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets inventory.</summary>
        /// <returns>The value of <c>CopyInventoryList(_inventory)</c>.</returns>
        public IList<CreatureInventoryEntry> GetInventory()
        {
            return CopyInventoryList(_inventory);
        }

        /// <summary>Gets equipment.</summary>
        /// <returns>The value of <c>CopyInventoryList(_equipment)</c>.</returns>
        public IList<CreatureInventoryEntry> GetEquipment()
        {
            return CopyInventoryList(_equipment);
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="dropable">The dropable value.</param>
        public void AddInventoryItem(
            string resourceReference,
            bool dropable)
        {
            AddInventoryItem(
                resourceReference,
                1,
                dropable);
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="dropable">The dropable value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The inventory exceeds repository limits..</exception>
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

        /// <summary>Adds inventory item.</summary>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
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

        /// <summary>Performs the count inventory items operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>count</c>.</returns>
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

        /// <summary>Evaluates the ContainsInventoryItem predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The value of <c>CountInventoryItems( resourceReference) &gt; 0</c>.</returns>
        public bool ContainsInventoryItem(
            string resourceReference)
        {
            return CountInventoryItems(
                resourceReference) > 0;
        }

        /// <summary>Removes inventory item at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveInventoryItemAt(int index)
        {
            _inventory.RemoveAt(index);

            MarkInventoryModified();
        }

        /// <summary>Removes inventory items.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Clears inventory.</summary>
        public void ClearInventory()
        {
            if (_inventory.Count == 0)
            {
                return;
            }

            _inventory.Clear();

            MarkInventoryModified();
        }

        /// <summary>Sets inventory item dropable.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="dropable">The dropable value.</param>
        public void SetInventoryItemDropable(
            int index,
            bool dropable)
        {
            _inventory[index].Dropable = dropable;

            MarkInventoryModified();
        }

        /// <summary>Performs the reindex inventory operation.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The inventory exceeds repository limits..</exception>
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

        /// <summary>Performs the mark inventory modified operation.</summary>
        private void MarkInventoryModified()
        {
            _inventoryModified = true;

            RaiseEvent(InventoryChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Equipment Management

        /// <summary>Gets equipped item.</summary>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <returns>The resulting <c>CreatureInventoryEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Evaluates the IsEquipmentSlotOccupied predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <returns>The value of <c>GetEquippedItem(equipmentSlot) != null</c>.</returns>
        public bool IsEquipmentSlotOccupied(
            int equipmentSlot)
        {
            return GetEquippedItem(equipmentSlot) != null;
        }

        /// <summary>Performs the equip item operation.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <param name="dropable">The dropable value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: equipmentSlot.</exception>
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

        /// <summary>Performs the unequip item operation.</summary>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <returns>The value of <c>UnequipItem(equipmentSlot, false)</c>.</returns>
        public bool UnequipItem(int equipmentSlot)
        {
            return UnequipItem(equipmentSlot, false);
        }

        /// <summary>Performs the unequip item operation.</summary>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <param name="moveToInventory">The move to inventory value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Clears equipment.</summary>
        public void ClearEquipment()
        {
            if (_equipment.Count == 0)
            {
                return;
            }

            _equipment.Clear();

            MarkEquipmentModified();
        }

        /// <summary>Sets equipment dropable.</summary>
        /// <param name="equipmentSlot">The equipment slot value.</param>
        /// <param name="dropable">The dropable value.</param>
        /// <exception cref="KeyNotFoundException">An explicit check fails: The equipment slot is empty..</exception>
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

        /// <summary>Performs the mark equipment modified operation.</summary>
        private void MarkEquipmentModified()
        {
            _equipmentModified = true;

            RaiseEvent(EquipmentChanged);
            RaiseEvent(CreatureChanged);
        }

        #endregion

        #region Change Tracking

        /// <summary>Performs the capture original values operation.</summary>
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

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>result.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets original field value.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>_originalValues.TryGetValue( field, out value) ? value : null</c>.</returns>
        public object GetOriginalFieldValue(string field)
        {
            object value;

            return _originalValues.TryGetValue(
                field,
                out value)
                ? value
                : null;
        }

        /// <summary>Resets field.</summary>
        /// <param name="field">The field value.</param>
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

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            Setup();

            RaiseEvent(ChangesReset);
            RaiseEvent(CreatureChanged);
        }

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Normalizes res ref.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="allowEmpty">The allow empty value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid resource reference..</exception>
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

        /// <summary>Validates table index.</summary>
        /// <param name="errors">The errors value.</param>
        /// <param name="tableName">The table name value.</param>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="id">The id value.</param>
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

        /// <summary>Validates integer range.</summary>
        /// <param name="errors">The errors value.</param>
        /// <param name="field">The field value.</param>
        /// <param name="minimum">The minimum value.</param>
        /// <param name="maximum">The maximum value.</param>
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

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.AsReadOnly()</c>.</returns>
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

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings.AsReadOnly()</c>.</returns>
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

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Gets validation information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Checks list.</summary>
        /// <param name="parentPath">The parent path value.</param>
        /// <param name="fieldName">The field name value.</param>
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

        /// <summary>Writes localized field.</summary>
        /// <param name="field">The field value.</param>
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

        /// <summary>Evaluates the IsLocalizedField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="field">The field value.</param>
        /// <returns>The value of <c>Array.IndexOf( LocalizedFields, field) &gt;= 0</c>.</returns>
        private bool IsLocalizedField(string field)
        {
            return Array.IndexOf(
                LocalizedFields,
                field) >= 0;
        }

        /// <summary>Writes scalar field.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="value">The value value.</param>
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

        /// <summary>Writes missing field.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Writes feat list.</summary>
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

        /// <summary>Writes force power lists.</summary>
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

        /// <summary>Writes inventory list.</summary>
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

        /// <summary>Writes equipment list.</summary>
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

        /// <summary>Sets gff node values.</summary>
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

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();
            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_utc</c>.</returns>
        public clsUTC BuildResource()
        {
            ApplyChanges();

            return _utc;
        }

        #endregion

        #region File Saving

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="editingPath">The editing path value.</param>
        public void SetDirectEditMode(
            string editingPath)
        {
            EditingFilePath = editingPath;
            IsDirectEdit = true;
        }

        /// <summary>Clears editing file path.</summary>
        public void ClearEditingFilePath()
        {
            EditingFilePath = String.Empty;
            IsDirectEdit = false;
        }

        /// <summary>Saves the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No editing file path has been assigned..</exception>
        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No editing file path has been assigned.");
            }

            Save(EditingFilePath, true);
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
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required.; The output file must use the UTC extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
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
        /// <returns>The value of <c>path</c>.</returns>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: A valid template ResRef is required..</exception>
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

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Creature Editor - &quot; + GameName</c>.</returns>
        public string GetEditorTitle()
        {
            return "Creature Editor - " + GameName;
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Creature Editor - &quot; + name</c>.</returns>
        public string GetEditorTitle(string name)
        {
            return "Creature Editor - " + name;
        }

        /// <summary>Gets ability information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets class information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets inventory information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets script information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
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

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_utc.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _utc.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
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
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion

        #region Events

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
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