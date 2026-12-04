// Odyssey SDK: clsUTIEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.ItemProperties;

namespace Odyssey.Classes.Systems.Editor.Items
{
    /// <summary>Provides uti editor functionality in the Odyssey.Classes.Systems.Editor.Items namespace.</summary>
    public sealed class clsUTIEditor
    {
        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".uti";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTI";
        /// <summary>Stores the properties list name.</summary>
        public const string PropertiesListName = "PropertiesList";
        /// <summary>Stores the xml data set name.</summary>
        public const string XMLDataSetName = "Kotor_ItemProperties_File";
        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        #region Fields

        /// <summary>Stores the uti.</summary>
        private readonly clsUTI _uti;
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

        /// <summary>Stores the properties.</summary>
        private readonly List<UTIItemProperty> _properties =
            new List<UTIItemProperty>();

        /// <summary>Stores the original properties.</summary>
        private readonly List<UTIItemProperty> _originalProperties =
            new List<UTIItemProperty>();

        /// <summary>Stores the table cache.</summary>
        private readonly Dictionary<string, cls2DA> _tableCache =
            new Dictionary<string, cls2DA>(
                StringComparer.OrdinalIgnoreCase);

        /// <summary>Stores the override files.</summary>
        private readonly List<string> _overrideFiles =
            new List<string>();

        /// <summary>Stores the base item names.</summary>
        private readonly List<string> _baseItemNames =
            new List<string>();

        /// <summary>Stores the resource loader.</summary>
        private Func<string, byte[]> _resourceLoader;

        /// <summary>Stores the game directory.</summary>
        private string _gameDirectory = String.Empty;
        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;

        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;
        /// <summary>Stores the use override files.</summary>
        private bool _useOverrideFiles = true;
        /// <summary>Stores the base items loaded.</summary>
        private bool _baseItemsLoaded;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang;
        /// <summary>Stores the unident desc lang.</summary>
        private int _unidentDescLang;
        /// <summary>Stores the ident desc lang.</summary>
        private int _identDescLang;

        /// <summary>Stores the original name lang.</summary>
        private int _originalNameLang;
        /// <summary>Stores the original unident desc lang.</summary>
        private int _originalUnidentDescLang;
        /// <summary>Stores the original ident desc lang.</summary>
        private int _originalIdentDescLang;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the item changed.</summary>
        public event EventHandler ItemChanged;
        /// <summary>Notifies subscribers about the item loaded.</summary>
        public event EventHandler ItemLoaded;
        /// <summary>Notifies subscribers about the item saved.</summary>
        public event EventHandler ItemSaved;

        /// <summary>Notifies subscribers about the properties changed.</summary>
        public event EventHandler PropertiesChanged;
        /// <summary>Notifies subscribers about the base items loaded.</summary>
        public event EventHandler BaseItemsLoaded;

        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;
        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTIEditor(int kotorVersionIndex)
            : this(
                new clsUTI(kotorVersionIndex),
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="uti">The uti value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex)
            : this(
                uti,
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="uti">The uti value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                uti,
                kotorVersionIndex,
                dialogTlk,
                false,
                String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="uti">The uti value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                uti,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="uti">The uti value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: uti.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
        public clsUTIEditor(
            clsUTI uti,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (uti == null)
                throw new ArgumentNullException("uti");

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

            _uti = uti;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            if (!String.IsNullOrWhiteSpace(editingPath))
                _editingFilePath = Path.GetFullPath(editingPath);

            Setup();
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTIEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTI(filePath, kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTIEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTI(filePath, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTIEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTI(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTIEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTI(data, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTIEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTIEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTI(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the uti.</summary>
        public clsUTI UTI
        {
            get { return _uti; }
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

        /// <summary>Gets whether this object has resource loader.</summary>
        public bool HasResourceLoader
        {
            get { return _resourceLoader != null; }
        }

        /// <summary>Gets or sets the use override files.</summary>
        public bool UseOverrideFiles
        {
            get { return _useOverrideFiles; }

            set
            {
                if (_useOverrideFiles == value)
                    return;

                _useOverrideFiles = value;
                Clear2DACache();
            }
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

        /// <summary>Gets the suggested file name.</summary>
        public string SuggestedFileName
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(TemplateResRef))
                    return TemplateResRef + ResourceExtension;

                return "item" + ResourceExtension;
            }
        }

        #endregion

        #region Item Properties

        /// <summary>Gets or sets the template res ref.</summary>
        public string TemplateResRef
        {
            get { return GetValue<string>("TemplateResRef"); }
            set { SetValue("TemplateResRef", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the tag.</summary>
        public string Tag
        {
            get { return GetValue<string>("Tag"); }
            set { SetValue("Tag", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName
        {
            get { return GetValue<string>("LocalizedName"); }
            set { SetValue("LocalizedName", value ?? String.Empty); }
        }

        /// <summary>Gets or sets the name.</summary>
        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        /// <summary>Gets or sets the base item.</summary>
        public int BaseItem
        {
            get { return GetValue<int>("BaseItem"); }
            set { SetValue("BaseItem", value); }
        }

        /// <summary>Gets or sets the base item id.</summary>
        public int BaseItemID
        {
            get { return BaseItem; }
            set { BaseItem = value; }
        }

        /// <summary>Gets or sets the cost.</summary>
        public uint Cost
        {
            get { return GetValue<uint>("Cost"); }
            set { SetValue("Cost", value); }
        }

        /// <summary>Gets or sets the additional cost.</summary>
        public uint AdditionalCost
        {
            get { return GetValue<uint>("AddCost"); }
            set { SetValue("AddCost", value); }
        }

        /// <summary>Gets or sets the add cost.</summary>
        public uint AddCost
        {
            get { return AdditionalCost; }
            set { AdditionalCost = value; }
        }

        /// <summary>Gets the total cost.</summary>
        public ulong TotalCost
        {
            get
            {
                return (ulong)Cost + (ulong)AdditionalCost;
            }
        }

        /// <summary>Gets or sets the model variation.</summary>
        public byte ModelVariation
        {
            get { return GetValue<byte>("ModelVariation"); }
            set { SetValue("ModelVariation", value); }
        }

        /// <summary>Gets or sets the texture variation.</summary>
        public byte TextureVariation
        {
            get { return GetValue<byte>("TextureVar"); }
            set { SetValue("TextureVar", value); }
        }

        /// <summary>Gets or sets the body variation.</summary>
        public byte BodyVariation
        {
            get { return GetValue<byte>("BodyVariation"); }
            set { SetValue("BodyVariation", value); }
        }

        /// <summary>Gets or sets the upgrade level.</summary>
        public byte UpgradeLevel
        {
            get { return GetValue<byte>("UpgradeLevel"); }
            set { SetValue("UpgradeLevel", value); }
        }

        /// <summary>Gets or sets the charges.</summary>
        public byte Charges
        {
            get { return GetValue<byte>("Charges"); }
            set { SetValue("Charges", value); }
        }

        /// <summary>Gets or sets the stack size.</summary>
        public ushort StackSize
        {
            get { return GetValue<ushort>("StackSize"); }
            set { SetValue("StackSize", value); }
        }

        /// <summary>Gets or sets the palette id.</summary>
        public byte PaletteID
        {
            get { return GetValue<byte>("PaletteID"); }
            set { SetValue("PaletteID", value); }
        }

        /// <summary>Gets or sets the plot.</summary>
        public bool Plot
        {
            get { return GetValue<bool>("Plot"); }
            set { SetValue("Plot", value); }
        }

        /// <summary>Gets or sets the is plot item.</summary>
        public bool IsPlotItem
        {
            get { return Plot; }
            set { Plot = value; }
        }

        /// <summary>Gets or sets the stolen.</summary>
        public bool Stolen
        {
            get { return GetValue<bool>("Stolen"); }
            set { SetValue("Stolen", value); }
        }

        /// <summary>Gets or sets the is stolen.</summary>
        public bool IsStolen
        {
            get { return Stolen; }
            set { Stolen = value; }
        }

        /// <summary>Gets or sets the identified.</summary>
        public bool Identified
        {
            get { return GetValue<bool>("Identified"); }
            set { SetValue("Identified", value); }
        }

        /// <summary>Gets or sets the is identified.</summary>
        public bool IsIdentified
        {
            get { return Identified; }
            set { Identified = value; }
        }

        /// <summary>Gets or sets the description.</summary>
        public string Description
        {
            get { return GetValue<string>("Description"); }

            set
            {
                SetValue(
                    "Description",
                    NormalizeDescription(value));
            }
        }

        /// <summary>Gets or sets the unidentified description.</summary>
        public string UnidentifiedDescription
        {
            get { return Description; }
            set { Description = value; }
        }

        /// <summary>Gets or sets the identified description.</summary>
        public string IdentifiedDescription
        {
            get { return GetValue<string>("DescIdentified"); }

            set
            {
                SetValue(
                    "DescIdentified",
                    NormalizeDescription(value));
            }
        }

        /// <summary>Gets the active description.</summary>
        public string ActiveDescription
        {
            get
            {
                return Identified
                    ? IdentifiedDescription
                    : UnidentifiedDescription;
            }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set { SetValue("Comment", value ?? String.Empty); }
        }

        #endregion

        #region Optional Field Properties

        /// <summary>Gets whether this object has model variation.</summary>
        public bool HasModelVariation
        {
            get { return HasGFFField("ModelVariation"); }
        }

        /// <summary>Gets whether this object has texture variation.</summary>
        public bool HasTextureVariation
        {
            get { return HasGFFField("TextureVar"); }
        }

        /// <summary>Gets whether this object has body variation.</summary>
        public bool HasBodyVariation
        {
            get { return HasGFFField("BodyVariation"); }
        }

        /// <summary>Gets whether this object has upgrade level.</summary>
        public bool HasUpgradeLevel
        {
            get { return HasGFFField("UpgradeLevel"); }
        }

        /// <summary>Gets whether this object has properties list.</summary>
        public bool HasPropertiesList
        {
            get { return HasGFFField(PropertiesListName); }
        }

        /// <summary>Gets whether this object has name.</summary>
        public bool HasName
        {
            get { return !String.IsNullOrWhiteSpace(LocalizedName); }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get { return !String.IsNullOrWhiteSpace(Tag); }
        }

        /// <summary>Gets whether this object has charges.</summary>
        public bool HasCharges
        {
            get { return Charges > 0; }
        }

        /// <summary>Gets whether the stacked condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsStacked
        {
            get { return StackSize > 1; }
        }

        /// <summary>Gets whether this object has description.</summary>
        public bool HasDescription
        {
            get { return !String.IsNullOrWhiteSpace(Description); }
        }

        /// <summary>Gets whether this object has identified description.</summary>
        public bool HasIdentifiedDescription
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    IdentifiedDescription);
            }
        }

        /// <summary>Gets the display name.</summary>
        public string DisplayName
        {
            get
            {
                if (HasName)
                    return LocalizedName;

                if (HasTag)
                    return Tag;

                return TemplateResRef;
            }
        }

        #endregion

        #region Language Properties

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }
            set { SetLanguage(ref _nameLang, value); }
        }

        /// <summary>Gets or sets the unident desc lang.</summary>
        public int UnidentDescLang
        {
            get { return _unidentDescLang; }
            set { SetLanguage(ref _unidentDescLang, value); }
        }

        /// <summary>Gets or sets the ident desc lang.</summary>
        public int IdentDescLang
        {
            get { return _identDescLang; }
            set { SetLanguage(ref _identDescLang, value); }
        }

        /// <summary>Sets language.</summary>
        /// <param name="field">The field value.</param>
        /// <param name="value">The value value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: value.</exception>
        private void SetLanguage(ref int field, int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException("value");

            if (field == value)
                return;

            field = value;

            RaiseEvent(ItemChanged);
        }

        #endregion

        #region Internal Value System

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

            RaiseEvent(ItemChanged);
        }

        /// <summary>Reads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>Convert.ToString( _uti.GetNodeValue(fieldName), CultureInfo.InvariantCulture) ?? String.Empty</c>.</returns>
        private string ReadString(string fieldName)
        {
            return Convert.ToString(
                _uti.GetNodeValue(fieldName),
                CultureInfo.InvariantCulture) ?? String.Empty;
        }

        /// <summary>Reads int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The value of <c>value == null ? defaultValue : Convert.ToInt32(value, CultureInfo.InvariantCulture)</c>.</returns>
        private int ReadInt32(string fieldName, int defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        /// <summary>Reads u int32.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The value of <c>value == null ? defaultValue : Convert.ToUInt32(value, CultureInfo.InvariantCulture)</c>.</returns>
        private uint ReadUInt32(string fieldName, uint defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToUInt32(value, CultureInfo.InvariantCulture);
        }

        /// <summary>Reads u int16.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The value of <c>value == null ? defaultValue : Convert.ToUInt16(value, CultureInfo.InvariantCulture)</c>.</returns>
        private ushort ReadUInt16(
            string fieldName,
            ushort defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        /// <summary>Reads byte.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The value of <c>value == null ? defaultValue : Convert.ToByte(value, CultureInfo.InvariantCulture)</c>.</returns>
        private byte ReadByte(string fieldName, byte defaultValue)
        {
            object value = _uti.GetNodeValue(fieldName);

            return value == null
                ? defaultValue
                : Convert.ToByte(value, CultureInfo.InvariantCulture);
        }

        /// <summary>Reads boolean.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private bool ReadBoolean(string fieldName)
        {
            object value = _uti.GetNodeValue(fieldName);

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
            GFFExoLocString localized =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (localized == null)
                return String.Empty;

            if (localized.StringRef != -1 &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    localized.StringRef) ?? String.Empty;
            }

            if (localized.subStringArr != null &&
                localized.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    localized.subStringArr[0] as GFFExoLocSubString;

                if (substring != null)
                    return substring.value ?? String.Empty;
            }

            return String.Empty;
        }

        /// <summary>Reads language.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int ReadLanguage(string fieldName)
        {
            GFFExoLocString localized =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (localized == null ||
                localized.subStringArr == null ||
                localized.subStringArr.Length == 0)
            {
                return DefaultLanguageID;
            }

            GFFExoLocSubString substring =
                localized.subStringArr[0] as GFFExoLocSubString;

            return substring == null
                ? DefaultLanguageID
                : Math.Max(0, substring.StringID);
        }

        /// <summary>Normalizes description.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string NormalizeDescription(string value)
        {
            if (value == null)
                return String.Empty;

            return value.Replace("\r\n", "\n").Replace("\r", "\n");
        }

        #endregion

        #region Setup System

        /// <summary>Performs the setup operation.</summary>
        public void Setup()
        {
            _values.Clear();

            _values.Add("TemplateResRef", ReadString("TemplateResRef"));
            _values.Add("Tag", ReadString("Tag"));
            _values.Add("BaseItem", ReadInt32("BaseItem", 0));

            _values.Add("Cost", ReadUInt32("Cost", 0));
            _values.Add("AddCost", ReadUInt32("AddCost", 0));

            _values.Add("ModelVariation", ReadByte("ModelVariation", 0));
            _values.Add("TextureVar", ReadByte("TextureVar", 0));
            _values.Add("BodyVariation", ReadByte("BodyVariation", 0));
            _values.Add("UpgradeLevel", ReadByte("UpgradeLevel", 0));

            _values.Add("Charges", ReadByte("Charges", 0));
            _values.Add("StackSize", ReadUInt16("StackSize", 1));
            _values.Add("PaletteID", ReadByte("PaletteID", 0));

            _values.Add("Plot", ReadBoolean("Plot"));
            _values.Add("Stolen", ReadBoolean("Stolen"));
            _values.Add("Identified", ReadBoolean("Identified"));

            _values.Add(
                "LocalizedName",
                ReadLocalizedString("LocalizedName"));

            _values.Add(
                "Description",
                NormalizeDescription(
                    ReadLocalizedString("Description")));

            _values.Add(
                "DescIdentified",
                NormalizeDescription(
                    ReadLocalizedString("DescIdentified")));

            _values.Add("Comment", ReadString("Comment"));

            _nameLang = ReadLanguage("LocalizedName");
            _unidentDescLang = ReadLanguage("Description");
            _identDescLang = ReadLanguage("DescIdentified");

            ReadProperties();

            CaptureOriginalValues();

            RaiseEvent(ItemLoaded);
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

            _gameDirectory = String.IsNullOrWhiteSpace(gameDirectory)
                ? String.Empty
                : Path.GetFullPath(gameDirectory);

            _resourceLoader = resourceLoader;
            _useOverrideFiles = useOverrideFiles;

            Clear2DACache();
        }

        /// <summary>Normalizes table name.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>name.ToLowerInvariant()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A 2DA name is required.; Invalid 2DA resource name..</exception>
        public static string NormalizeTableName(string tableName)
        {
            if (String.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("A 2DA name is required.");

            string name = tableName.Trim();

            if (name.EndsWith(
                ".2da",
                StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - 4);
            }

            if (!IsValidResRef(name))
                throw new ArgumentException("Invalid 2DA resource name.");

            return name.ToLowerInvariant();
        }

        /// <summary>Performs the read2 da data operation.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>byte[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No 2DA resource loader has been configured..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The requested 2DA resource could not be loaded..</exception>
        public byte[] Read2DAData(string tableName)
        {
            string name = NormalizeTableName(tableName);

            if (_useOverrideFiles &&
                !String.IsNullOrEmpty(_gameDirectory))
            {
                string overridePath = Path.Combine(
                    _gameDirectory,
                    "override",
                    name + ".2da");

                if (File.Exists(overridePath))
                {
                    byte[] data = File.ReadAllBytes(overridePath);

                    if (!_overrideFiles.Contains(overridePath))
                        _overrideFiles.Add(overridePath);

                    return data;
                }
            }

            if (_resourceLoader == null)
            {
                throw new InvalidOperationException(
                    "No 2DA resource loader has been configured.");
            }

            byte[] result = _resourceLoader(name);

            if (result == null || result.Length == 0)
            {
                throw new FileNotFoundException(
                    "The requested 2DA resource could not be loaded.",
                    name + ".2da");
            }

            return result;
        }

        /// <summary>Reads cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public cls2DA ReadCls2DA(string tableName)
        {
            return new cls2DA(Read2DAData(tableName));
        }

        /// <summary>Gets cls2 da.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The resulting <c>cls2DA</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public cls2DA GetCls2DA(string tableName)
        {
            string name = NormalizeTableName(tableName);

            cls2DA table;

            if (_tableCache.TryGetValue(name, out table))
                return table;

            table = ReadCls2DA(name);

            _tableCache.Add(name, table);

            return table;
        }

        /// <summary>Performs the load2 d as operation.</summary>
        public void Load2DAs()
        {
            GetCls2DA("itempropdef");
            GetCls2DA("iprp_costtable");
            GetCls2DA("iprp_paramtable");
        }

        /// <summary>Performs the clear2 da cache operation.</summary>
        public void Clear2DACache()
        {
            _tableCache.Clear();
            _overrideFiles.Clear();
            _baseItemNames.Clear();

            _baseItemsLoaded = false;
        }

        /// <summary>Gets the cached2 da count.</summary>
        public int Cached2DACount
        {
            get { return _tableCache.Count; }
        }

        /// <summary>Evaluates the IsTableCached predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="tableName">The table name value.</param>
        /// <returns>The value of <c>_tableCache.ContainsKey( NormalizeTableName(tableName))</c>.</returns>
        public bool IsTableCached(string tableName)
        {
            return _tableCache.ContainsKey(
                NormalizeTableName(tableName));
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

        /// <summary>Gets whether this object has override files.</summary>
        public bool HasOverrideFiles
        {
            get { return _overrideFiles.Count > 0; }
        }

        /// <summary>Gets override files.</summary>
        /// <returns>The value of <c>_overrideFiles.ToArray()</c>.</returns>
        public string[] GetOverrideFiles()
        {
            return _overrideFiles.ToArray();
        }

        #endregion

        #region Base Item System

        /// <summary>Gets whether this object has base item table.</summary>
        public bool HasBaseItemTable
        {
            get { return _baseItemsLoaded; }
        }

        /// <summary>Gets the base item count.</summary>
        public int BaseItemCount
        {
            get { return _baseItemNames.Count; }
        }

        /// <summary>Gets the base items.</summary>
        public IList<string> BaseItems
        {
            get { return _baseItemNames.AsReadOnly(); }
        }

        /// <summary>Gets the base item name.</summary>
        public string BaseItemName
        {
            get
            {
                if (BaseItem < 0 ||
                    BaseItem >= _baseItemNames.Count)
                {
                    return "Base Item " + BaseItem.ToString();
                }

                return _baseItemNames[BaseItem];
            }
        }

        /// <summary>Gets whether the base item valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsBaseItemValid
        {
            get
            {
                if (BaseItem < 0)
                    return false;

                return !_baseItemsLoaded ||
                       BaseItem < _baseItemNames.Count;
            }
        }

        /// <summary>Loads base items.</summary>
        public void LoadBaseItems()
        {
            LoadBaseItems(GetCls2DA("baseitems"));
        }

        /// <summary>Loads base items.</summary>
        /// <param name="data">The data bytes.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        public void LoadBaseItems(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            LoadBaseItems(new cls2DA(data));
        }

        /// <summary>Loads base items.</summary>
        /// <param name="table">The table value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        public void LoadBaseItems(cls2DA table)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            List<string> names = new List<string>();

            for (int i = 0; i < table.RowCount; i++)
            {
                string name = ReadTableCell(table, i, "name");

                if (IsUndefined(name))
                    name = ReadTableCell(table, i, "label");

                name = ResolveDisplayName(name);

                if (IsUndefined(name))
                    name = "Base Item " + i.ToString();

                names.Add(name);
            }

            _baseItemNames.Clear();
            _baseItemNames.AddRange(names);

            _baseItemsLoaded = true;

            RaiseEvent(BaseItemsLoaded);
        }

        /// <summary>Gets base item name.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_baseItemNames[index]</c>.</returns>
        public string GetBaseItemName(int index)
        {
            return _baseItemNames[index];
        }

        /// <summary>Finds base item.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindBaseItem(string name)
        {
            for (int i = 0; i < _baseItemNames.Count; i++)
            {
                if (String.Equals(
                    _baseItemNames[i],
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Sets base item.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void SetBaseItem(int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException("index");

            if (_baseItemsLoaded &&
                index >= _baseItemNames.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            BaseItem = index;
        }

        /// <summary>Sets base item.</summary>
        /// <param name="name">The name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown base item..</exception>
        public void SetBaseItem(string name)
        {
            int index = FindBaseItem(name);

            if (index < 0)
                throw new ArgumentException("Unknown base item.", "name");

            SetBaseItem(index);
        }

        /// <summary>Attempts to set base item.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetBaseItem(string name)
        {
            int index = FindBaseItem(name);

            if (index < 0)
                return false;

            SetBaseItem(index);

            return true;
        }

        /// <summary>Performs the search base items operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public string[] SearchBaseItems(string searchText)
        {
            List<string> results = new List<string>();

            searchText = searchText ?? String.Empty;

            foreach (string name in _baseItemNames)
            {
                if (name.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(name);
                }
            }

            return results.ToArray();
        }

        #endregion

        #region Item Property Collection

        /// <summary>Gets the property count.</summary>
        public int PropertyCount
        {
            get { return _properties.Count; }
        }

        /// <summary>Gets whether this object has properties.</summary>
        public bool HasProperties
        {
            get { return _properties.Count > 0; }
        }

        /// <summary>Gets the properties.</summary>
        public IList<UTIItemProperty> Properties
        {
            get
            {
                List<UTIItemProperty> copies =
                    new List<UTIItemProperty>();

                foreach (UTIItemProperty property in _properties)
                    copies.Add(property.Clone());

                return copies.AsReadOnly();
            }
        }

        /// <summary>Gets the upgraded property count.</summary>
        public int UpgradedPropertyCount
        {
            get
            {
                int count = 0;

                foreach (UTIItemProperty property in _properties)
                {
                    if (property.HasUpgrade)
                        count++;
                }

                return count;
            }
        }

        /// <summary>Gets whether this object has upgraded properties.</summary>
        public bool HasUpgradedProperties
        {
            get { return UpgradedPropertyCount > 0; }
        }

        /// <summary>Performs the notify properties changed operation.</summary>
        private void NotifyPropertiesChanged()
        {
            RaiseEvent(PropertiesChanged);
            RaiseEvent(ItemChanged);
        }

        /// <summary>Reads properties.</summary>
        private void ReadProperties()
        {
            _properties.Clear();

            if (!_uti.VerifyNodeExists(PropertiesListName))
                return;

            int count = _uti.GetListItemCount(PropertiesListName);

            for (int i = 0; i < count; i++)
            {
                string path = PropertiesListName +
                    "(" + i.ToString(CultureInfo.InvariantCulture) + ").";

                UTIItemProperty property = new UTIItemProperty();

                property.PropertyID =
                    ReadInt32(path + "PropertyName", -1);

                property.SubtypeID =
                    ReadInt32(path + "Subtype", 0);

                property.CostTableID =
                    ReadInt32(path + "CostTable", 0);

                property.CostValueID =
                    ReadInt32(path + "CostValue", 0);

                property.Param1ID =
                    ReadInt32(path + "Param1", 255);

                property.Param1ValueID =
                    ReadInt32(path + "Param1Value", 0);

                property.Param2ID =
                    ReadInt32(path + "Param2", -1);

                property.Param2ValueID =
                    ReadInt32(path + "Param2Value", -1);

                property.UpgradeID =
                    ReadInt32(path + "UpgradeType", -1);

                property.ChanceAppear =
                    ReadInt32(path + "ChanceAppear", 100);

                _properties.Add(property);
            }
        }

        /// <summary>Gets property.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_properties[index].Clone()</c>.</returns>
        public UTIItemProperty GetProperty(int index)
        {
            return _properties[index].Clone();
        }

        /// <summary>Adds property.</summary>
        /// <param name="property">The property value.</param>
        /// <returns>The value of <c>_properties.Count - 1</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: property.</exception>
        public int AddProperty(UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties.Add(property.Clone());

            NotifyPropertiesChanged();

            return _properties.Count - 1;
        }

        /// <summary>Adds property.</summary>
        /// <param name="selection">The selection value.</param>
        /// <returns>The value of <c>AddProperty( new UTIItemProperty(selection))</c>.</returns>
        public int AddProperty(ItemPropertySelection selection)
        {
            return AddProperty(
                new UTIItemProperty(selection));
        }

        /// <summary>Adds property.</summary>
        /// <param name="selection">The selection value.</param>
        /// <param name="chanceAppear">The chance appear value.</param>
        /// <returns>The value of <c>AddProperty( new UTIItemProperty(selection, chanceAppear))</c>.</returns>
        public int AddProperty(
            ItemPropertySelection selection,
            int chanceAppear)
        {
            return AddProperty(
                new UTIItemProperty(selection, chanceAppear));
        }

        /// <summary>Adds property.</summary>
        /// <param name="editor">The editor value.</param>
        /// <param name="chanceAppear">The chance appear value.</param>
        /// <returns>The value of <c>AddProperty(property)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: editor.</exception>
        public int AddProperty(
            clsItemPropertyEditor editor,
            int chanceAppear)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");

            UTIItemProperty property = new UTIItemProperty(
                editor.BuildSelection(),
                chanceAppear);

            property.CostValueID = editor.CostValue;

            return AddProperty(property);
        }

        /// <summary>Adds property.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <param name="subtypeID">The subtype id value.</param>
        /// <param name="costTableID">The cost table id value.</param>
        /// <param name="costValueID">The cost value id value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int AddProperty(
            int propertyID,
            int subtypeID,
            int costTableID,
            int costValueID)
        {
            return AddProperty(
                new UTIItemProperty(
                    propertyID,
                    subtypeID,
                    costTableID,
                    costValueID));
        }

        /// <summary>Inserts property.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="property">The property value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: property.</exception>
        public void InsertProperty(
            int index,
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties.Insert(index, property.Clone());

            NotifyPropertiesChanged();
        }

        /// <summary>Updates property.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="property">The property value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: property.</exception>
        public void UpdateProperty(
            int index,
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Validate();

            _properties[index] = property.Clone();

            NotifyPropertiesChanged();
        }

        /// <summary>Updates property.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="selection">The selection value.</param>
        /// <param name="chanceAppear">The chance appear value.</param>
        public void UpdateProperty(
            int index,
            ItemPropertySelection selection,
            int chanceAppear)
        {
            UpdateProperty(
                index,
                new UTIItemProperty(selection, chanceAppear));
        }

        /// <summary>Removes property.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveProperty(int index)
        {
            _properties.RemoveAt(index);

            NotifyPropertiesChanged();
        }

        /// <summary>Removes properties by id.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int RemovePropertiesByID(int propertyID)
        {
            int removed = _properties.RemoveAll(
                delegate(UTIItemProperty property)
                {
                    return property.PropertyID == propertyID;
                });

            if (removed > 0)
                NotifyPropertiesChanged();

            return removed;
        }

        /// <summary>Clears properties.</summary>
        public void ClearProperties()
        {
            if (_properties.Count == 0)
                return;

            _properties.Clear();

            NotifyPropertiesChanged();
        }

        /// <summary>Performs the duplicate property operation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>AddProperty(_properties[index])</c>.</returns>
        public int DuplicateProperty(int index)
        {
            return AddProperty(_properties[index]);
        }

        /// <summary>Moves property.</summary>
        /// <param name="oldIndex">The old index value.</param>
        /// <param name="newIndex">The new index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: oldIndex; newIndex.</exception>
        public void MoveProperty(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex >= _properties.Count)
                throw new ArgumentOutOfRangeException("oldIndex");

            if (newIndex < 0 || newIndex >= _properties.Count)
                throw new ArgumentOutOfRangeException("newIndex");

            if (oldIndex == newIndex)
                return;

            UTIItemProperty property = _properties[oldIndex];

            _properties.RemoveAt(oldIndex);
            _properties.Insert(newIndex, property);

            NotifyPropertiesChanged();
        }

        /// <summary>Moves property up.</summary>
        /// <param name="index">The index value.</param>
        public void MovePropertyUp(int index)
        {
            if (index > 0)
                MoveProperty(index, index - 1);
        }

        /// <summary>Moves property down.</summary>
        /// <param name="index">The index value.</param>
        public void MovePropertyDown(int index)
        {
            if (index < _properties.Count - 1)
                MoveProperty(index, index + 1);
        }

        /// <summary>Finds property.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int FindProperty(int propertyID)
        {
            for (int i = 0; i < _properties.Count; i++)
            {
                if (_properties[i].PropertyID == propertyID)
                    return i;
            }

            return -1;
        }

        /// <summary>Evaluates the ContainsProperty predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <returns>The value of <c>FindProperty(propertyID) &gt;= 0</c>.</returns>
        public bool ContainsProperty(int propertyID)
        {
            return FindProperty(propertyID) >= 0;
        }

        /// <summary>Finds properties.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public UTIItemProperty[] FindProperties(int propertyID)
        {
            List<UTIItemProperty> results =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
            {
                if (property.PropertyID == propertyID)
                    results.Add(property.Clone());
            }

            return results.ToArray();
        }

        /// <summary>Gets upgraded properties.</summary>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public UTIItemProperty[] GetUpgradedProperties()
        {
            List<UTIItemProperty> results =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
            {
                if (property.HasUpgrade)
                    results.Add(property.Clone());
            }

            return results.ToArray();
        }

        /// <summary>Sets property chance.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="chance">The chance value.</param>
        public void SetPropertyChance(int index, int chance)
        {
            _properties[index].SetChance(chance);

            NotifyPropertiesChanged();
        }

        /// <summary>Sets property upgrade.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="upgradeID">The upgrade id value.</param>
        public void SetPropertyUpgrade(int index, int upgradeID)
        {
            _properties[index].SetUpgrade(upgradeID);

            NotifyPropertiesChanged();
        }

        /// <summary>Clears property upgrade.</summary>
        /// <param name="index">The index value.</param>
        public void ClearPropertyUpgrade(int index)
        {
            _properties[index].ClearUpgrade();

            NotifyPropertiesChanged();
        }

        /// <summary>Sets property param1.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        public void SetPropertyParam1(
            int index,
            int parameterID,
            int valueID)
        {
            _properties[index].SetParam1(parameterID, valueID);

            NotifyPropertiesChanged();
        }

        /// <summary>Sets property param2.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        public void SetPropertyParam2(
            int index,
            int parameterID,
            int valueID)
        {
            _properties[index].SetParam2(parameterID, valueID);

            NotifyPropertiesChanged();
        }

        /// <summary>Clears property parameters.</summary>
        /// <param name="index">The index value.</param>
        public void ClearPropertyParameters(int index)
        {
            _properties[index].ClearParameters();

            NotifyPropertiesChanged();
        }

        #endregion

        #region Property Definition System

        /// <summary>Creates property editor.</summary>
        /// <returns>The resulting <c>clsItemPropertyEditor</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public clsItemPropertyEditor CreatePropertyEditor()
        {
            return new clsItemPropertyEditor(
                _kotorVersionIndex,
                delegate(string tableName)
                {
                    return Read2DAData(tableName);
                },
                _dialogTlk);
        }

        /// <summary>Creates property editor.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>editor</c>.</returns>
        public clsItemPropertyEditor CreatePropertyEditor(int index)
        {
            clsItemPropertyEditor editor = CreatePropertyEditor();

            editor.LoadSelection(
                _properties[index].GetSelection());

            return editor;
        }

        /// <summary>Evaluates the IsUndefined predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static bool IsUndefined(string value)
        {
            return String.IsNullOrWhiteSpace(value) ||
                   String.Equals(
                       value.Trim(),
                       "****",
                       StringComparison.Ordinal);
        }

        /// <summary>Reads table cell.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="row">The row value.</param>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string ReadTableCell(
            cls2DA table,
            int row,
            string column)
        {
            if (table == null ||
                row < 0 ||
                row >= table.RowCount)
            {
                return String.Empty;
            }

            return table.GetIndiceData(row, column) ?? String.Empty;
        }

        /// <summary>Resolves display name.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ResolveDisplayName(string value)
        {
            if (IsUndefined(value))
                return String.Empty;

            int stringRef;

            if (Int32.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out stringRef))
            {
                if (_dialogTlk != null && stringRef >= 0)
                {
                    return _dialogTlk.GetString(stringRef)
                        ?? String.Empty;
                }
            }

            return value;
        }

        /// <summary>Resolves parameter.</summary>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        /// <param name="parameterName">Receives parameter name when the operation returns; inspect the result before using this value.</param>
        /// <param name="valueName">Receives value name when the operation returns; inspect the result before using this value.</param>
        private void ResolveParameter(
            int parameterID,
            int valueID,
            out string parameterName,
            out string valueName)
        {
            parameterName = "n/a";
            valueName = "n/a";

            if (parameterID < 0 || parameterID == 255)
                return;

            cls2DA parameterTable = GetCls2DA("iprp_paramtable");

            parameterName = ResolveDisplayName(
                ReadTableCell(
                    parameterTable,
                    parameterID,
                    "name"));

            string tableName = ReadTableCell(
                parameterTable,
                parameterID,
                "tableresref");

            if (IsUndefined(tableName) || valueID < 0)
                return;

            valueName = ResolveDisplayName(
                ReadTableCell(
                    GetCls2DA(tableName),
                    valueID,
                    "name"));
        }

        /// <summary>Resolves property names.</summary>
        /// <param name="property">The property value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: property.</exception>
        public UTIItemProperty ResolvePropertyNames(
            UTIItemProperty property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            UTIItemProperty result = property.Clone();

            cls2DA definitions = GetCls2DA("itempropdef");

            result.PropertyName = ResolveDisplayName(
                ReadTableCell(
                    definitions,
                    result.PropertyID,
                    "name"));

            string subtypeTable = ReadTableCell(
                definitions,
                result.PropertyID,
                "subtyperesref");

            result.SubtypeName = String.Empty;

            if (!IsUndefined(subtypeTable))
            {
                string column = String.Equals(
                    subtypeTable,
                    "appearance",
                    StringComparison.OrdinalIgnoreCase)
                    ? "label"
                    : "name";

                string subtypeName = ReadTableCell(
                    GetCls2DA(subtypeTable),
                    result.SubtypeID,
                    column);

                result.SubtypeName = column == "label"
                    ? subtypeName
                    : ResolveDisplayName(subtypeName);
            }

            cls2DA costTable = GetCls2DA("iprp_costtable");

            result.CostTableName = ReadTableCell(
                costTable,
                result.CostTableID,
                "label");

            string costValueTable = ReadTableCell(
                costTable,
                result.CostTableID,
                "name");

            result.CostValueName = "n/a";

            if (!IsUndefined(costValueTable) &&
                !String.Equals(
                    costValueTable,
                    "IPRP_BASE1",
                    StringComparison.OrdinalIgnoreCase))
            {
                result.CostValueName = ResolveDisplayName(
                    ReadTableCell(
                        GetCls2DA(costValueTable),
                        result.CostValueID,
                        "name"));
            }

            string parameterName;
            string parameterValueName;

            ResolveParameter(
                result.Param1ID,
                result.Param1ValueID,
                out parameterName,
                out parameterValueName);

            result.Param1Name = parameterName;
            result.Param1ValueName = parameterValueName;

            ResolveParameter(
                result.Param2ID,
                result.Param2ValueID,
                out parameterName,
                out parameterValueName);

            result.Param2Name = parameterName;
            result.Param2ValueName = parameterValueName;

            result.UpgradeName = "n/a";

            if (result.HasUpgrade)
            {
                result.UpgradeName = ReadTableCell(
                    GetCls2DA("upgrade"),
                    result.UpgradeID,
                    "label").Replace("_", " ");
            }

            return result;
        }

        /// <summary>Refreshes property names.</summary>
        public void RefreshPropertyNames()
        {
            List<UTIItemProperty> resolved =
                new List<UTIItemProperty>();

            foreach (UTIItemProperty property in _properties)
                resolved.Add(ResolvePropertyNames(property));

            _properties.Clear();
            _properties.AddRange(resolved);

            RaiseEvent(PropertiesChanged);
        }

        /// <summary>Refreshes property names.</summary>
        /// <param name="index">The index value.</param>
        public void RefreshPropertyNames(int index)
        {
            _properties[index] =
                ResolvePropertyNames(_properties[index]);

            RaiseEvent(PropertiesChanged);
        }

        #endregion

        #region Item Configuration System

        /// <summary>Sets item identity.</summary>
        /// <param name="templateResRef">The template res ref value.</param>
        /// <param name="tag">The tag value.</param>
        /// <param name="localizedName">The localized name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid resource reference..</exception>
        public void SetItemIdentity(
            string templateResRef,
            string tag,
            string localizedName)
        {
            if (!IsValidResRef(templateResRef))
                throw new ArgumentException("Invalid resource reference.");

            TemplateResRef = templateResRef;
            Tag = tag;
            LocalizedName = localizedName;
        }

        /// <summary>Sets item name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetItemName(string name, int languageID)
        {
            NameLang = languageID;
            LocalizedName = name;
        }

        /// <summary>Sets descriptions.</summary>
        /// <param name="unidentifiedDescription">The unidentified description value.</param>
        /// <param name="identifiedDescription">The identified description value.</param>
        public void SetDescriptions(
            string unidentifiedDescription,
            string identifiedDescription)
        {
            UnidentifiedDescription = unidentifiedDescription;
            IdentifiedDescription = identifiedDescription;
        }

        /// <summary>Sets unidentified description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetUnidentifiedDescription(
            string description,
            int languageID)
        {
            UnidentDescLang = languageID;
            UnidentifiedDescription = description;
        }

        /// <summary>Sets identified description.</summary>
        /// <param name="description">The description value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetIdentifiedDescription(
            string description,
            int languageID)
        {
            IdentDescLang = languageID;
            IdentifiedDescription = description;
        }

        /// <summary>Sets costs.</summary>
        /// <param name="cost">The cost value.</param>
        /// <param name="additionalCost">The additional cost value.</param>
        public void SetCosts(uint cost, uint additionalCost)
        {
            Cost = cost;
            AdditionalCost = additionalCost;
        }

        /// <summary>Sets variations.</summary>
        /// <param name="model">The model value.</param>
        /// <param name="texture">The texture value.</param>
        /// <param name="body">The body value.</param>
        public void SetVariations(
            byte model,
            byte texture,
            byte body)
        {
            ModelVariation = model;
            TextureVariation = texture;
            BodyVariation = body;
        }

        /// <summary>Performs the identify item operation.</summary>
        public void IdentifyItem()
        {
            Identified = true;
        }

        /// <summary>Performs the unidentify item operation.</summary>
        public void UnidentifyItem()
        {
            Identified = false;
        }

        /// <summary>Sets plot item.</summary>
        /// <param name="value">The value value.</param>
        public void SetPlotItem(bool value)
        {
            Plot = value;
        }

        /// <summary>Sets stolen item.</summary>
        /// <param name="value">The value value.</param>
        public void SetStolenItem(bool value)
        {
            Stolen = value;
        }

        /// <summary>Sets stack size.</summary>
        /// <param name="quantity">The quantity value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public void SetStackSize(int quantity)
        {
            if (quantity < 1 || quantity > UInt16.MaxValue)
                throw new ArgumentOutOfRangeException("quantity");

            StackSize = (ushort)quantity;
        }

        /// <summary>Sets charges.</summary>
        /// <param name="charges">The charges value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: charges.</exception>
        public void SetCharges(int charges)
        {
            if (charges < 0 || charges > Byte.MaxValue)
                throw new ArgumentOutOfRangeException("charges");

            Charges = (byte)charges;
        }

        /// <summary>Clears descriptions.</summary>
        public void ClearDescriptions()
        {
            Description = String.Empty;
            IdentifiedDescription = String.Empty;
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = String.Empty;
        }

        #endregion

        #region DataTable System

        /// <summary>Builds data table.</summary>
        /// <returns>The value of <c>table</c>.</returns>
        public static DataTable BuildDataTable()
        {
            DataTable table = new DataTable("ItemProperties");

            string[] textColumns =
            {
                "Property",
                "Subtype",
                "CostTable",
                "CostValue",
                "Param1",
                "Param1Value",
                "Param2",
                "Param2Value",
                "Upgrade"
            };

            foreach (string column in textColumns)
            {
                DataColumn dataColumn =
                    table.Columns.Add(column, typeof(string));

                dataColumn.DefaultValue = String.Empty;
            }

            table.Columns.Add(
                "% Chance of Appearance",
                typeof(int)).DefaultValue = 100;

            string[] numericColumns =
            {
                "PropertyID",
                "SubtypeID",
                "CostTableID",
                "CostValueID",
                "Param1ID",
                "Param1ValueID",
                "Param2ID",
                "Param2ValueID",
                "UpgradeID"
            };

            foreach (string column in numericColumns)
            {
                table.Columns.Add(
                    column,
                    typeof(int)).DefaultValue = 0;
            }

            table.Columns["Param1ID"].DefaultValue = 255;
            table.Columns["Param2ID"].DefaultValue = -1;
            table.Columns["Param2ValueID"].DefaultValue = -1;
            table.Columns["UpgradeID"].DefaultValue = -1;

            return table;
        }

        /// <summary>Gets properties data table.</summary>
        /// <returns>The value of <c>table</c>.</returns>
        public DataTable GetPropertiesDataTable()
        {
            DataTable table = BuildDataTable();

            foreach (UTIItemProperty property in _properties)
            {
                DataRow row = table.NewRow();

                row["Property"] = property.PropertyName;
                row["Subtype"] = property.SubtypeName;
                row["CostTable"] = property.CostTableName;
                row["CostValue"] = property.CostValueName;

                row["Param1"] = property.Param1Name;
                row["Param1Value"] = property.Param1ValueName;

                row["Param2"] = property.Param2Name;
                row["Param2Value"] = property.Param2ValueName;

                row["Upgrade"] = property.UpgradeName;

                row["% Chance of Appearance"] =
                    property.ChanceAppear;

                row["PropertyID"] = property.PropertyID;
                row["SubtypeID"] = property.SubtypeID;
                row["CostTableID"] = property.CostTableID;
                row["CostValueID"] = property.CostValueID;

                row["Param1ID"] = property.Param1ID;
                row["Param1ValueID"] = property.Param1ValueID;

                row["Param2ID"] = property.Param2ID;
                row["Param2ValueID"] = property.Param2ValueID;

                row["UpgradeID"] = property.UpgradeID;

                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>Reads row integer.</summary>
        /// <param name="row">The row value.</param>
        /// <param name="column">The column value.</param>
        /// <param name="defaultValue">The default value value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private static int ReadRowInteger(
            DataRow row,
            string column,
            int defaultValue)
        {
            if (!row.Table.Columns.Contains(column) ||
                row.IsNull(column))
            {
                return defaultValue;
            }

            string text = Convert.ToString(
                row[column],
                CultureInfo.InvariantCulture);

            if (String.IsNullOrWhiteSpace(text) ||
                String.Equals(
                    text,
                    "n/a",
                    StringComparison.OrdinalIgnoreCase))
            {
                return defaultValue;
            }

            int value;

            if (!Int32.TryParse(
                text,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out value))
            {
                throw new InvalidDataException(
                    "Invalid numeric value in column " + column);
            }

            return value;
        }

        /// <summary>Reads row string.</summary>
        /// <param name="row">The row value.</param>
        /// <param name="column">The column value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static string ReadRowString(
            DataRow row,
            string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row.IsNull(column))
            {
                return String.Empty;
            }

            return Convert.ToString(
                row[column],
                CultureInfo.InvariantCulture);
        }

        /// <summary>Reads property row.</summary>
        /// <param name="row">The row value.</param>
        /// <returns>The value of <c>property</c>.</returns>
        private static UTIItemProperty ReadPropertyRow(DataRow row)
        {
            UTIItemProperty property = new UTIItemProperty();

            property.PropertyID =
                ReadRowInteger(row, "PropertyID", -1);

            property.SubtypeID =
                ReadRowInteger(row, "SubtypeID", 0);

            property.CostTableID =
                ReadRowInteger(row, "CostTableID", 0);

            property.CostValueID =
                ReadRowInteger(row, "CostValueID", 0);

            property.Param1ID =
                ReadRowInteger(row, "Param1ID", 255);

            property.Param1ValueID =
                ReadRowInteger(row, "Param1ValueID", 0);

            property.Param2ID =
                ReadRowInteger(row, "Param2ID", -1);

            property.Param2ValueID =
                ReadRowInteger(row, "Param2ValueID", -1);

            property.UpgradeID =
                ReadRowInteger(row, "UpgradeID", -1);

            property.ChanceAppear =
                ReadRowInteger(row, "% Chance of Appearance", 100);

            property.PropertyName =
                ReadRowString(row, "Property");

            property.SubtypeName =
                ReadRowString(row, "Subtype");

            property.CostTableName =
                ReadRowString(row, "CostTable");

            property.CostValueName =
                ReadRowString(row, "CostValue");

            property.Param1Name =
                ReadRowString(row, "Param1");

            property.Param1ValueName =
                ReadRowString(row, "Param1Value");

            property.Param2Name =
                ReadRowString(row, "Param2");

            property.Param2ValueName =
                ReadRowString(row, "Param2Value");

            property.UpgradeName =
                ReadRowString(row, "Upgrade");

            property.Validate();

            return property;
        }

        /// <summary>Loads properties data table.</summary>
        /// <param name="table">The table value.</param>
        /// <param name="append">The append value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: table.</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: The table does not contain a PropertyID column..</exception>
        public void LoadPropertiesDataTable(
            DataTable table,
            bool append)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            if (!table.Columns.Contains("PropertyID"))
            {
                throw new InvalidDataException(
                    "The table does not contain a PropertyID column.");
            }

            List<UTIItemProperty> imported =
                new List<UTIItemProperty>();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    imported.Add(ReadPropertyRow(row));
            }

            if (!append)
                _properties.Clear();

            _properties.AddRange(imported);

            NotifyPropertiesChanged();
        }

        /// <summary>Loads properties data table.</summary>
        /// <param name="table">The table value.</param>
        public void LoadPropertiesDataTable(DataTable table)
        {
            LoadPropertiesDataTable(table, false);
        }

        #endregion

        #region XML System

        /// <summary>Saves properties xml.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SavePropertiesXML(string filePath)
        {
            SavePropertiesXML(filePath, true);
        }

        /// <summary>Saves properties xml.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="includeSchema">The include schema value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public void SavePropertiesXML(
            string filePath,
            bool includeSchema)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                dataSet.Tables.Add(GetPropertiesDataTable());

                dataSet.WriteXml(
                    filePath,
                    includeSchema
                        ? XmlWriteMode.WriteSchema
                        : XmlWriteMode.IgnoreSchema);
            }
        }

        /// <summary>Loads properties xml.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void LoadPropertiesXML(string filePath)
        {
            LoadPropertiesXML(filePath, false);
        }

        /// <summary>Loads properties xml.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="append">The append value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        /// <exception cref="InvalidDataException">An explicit check fails: No valid item property table was found..</exception>
        public void LoadPropertiesXML(
            string filePath,
            bool append)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            XmlReaderSettings settings = new XmlReaderSettings();

            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;
            settings.MaxCharactersInDocument = 16777216;

            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                using (XmlReader reader =
                    XmlReader.Create(filePath, settings))
                {
                    dataSet.ReadXml(reader);
                }

                DataTable propertyTable = null;

                foreach (DataTable table in dataSet.Tables)
                {
                    if (table.Columns.Contains("PropertyID"))
                    {
                        propertyTable = table;
                        break;
                    }
                }

                if (propertyTable == null)
                {
                    throw new InvalidDataException(
                        "No valid item property table was found.");
                }

                LoadPropertiesDataTable(propertyTable, append);
            }
        }

        /// <summary>Appends properties xml.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void AppendPropertiesXML(string filePath)
        {
            LoadPropertiesXML(filePath, true);
        }

        /// <summary>Gets properties xml.</summary>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        public string GetPropertiesXML()
        {
            using (DataSet dataSet = new DataSet(XMLDataSetName))
            {
                dataSet.Tables.Add(GetPropertiesDataTable());

                using (StringWriter writer =
                    new StringWriter(CultureInfo.InvariantCulture))
                {
                    dataSet.WriteXml(
                        writer,
                        XmlWriteMode.WriteSchema);

                    return writer.ToString();
                }
            }
        }

        #endregion

        #region Change Tracking System

        /// <summary>Gets whether this object has property changes.</summary>
        public bool HasPropertyChanges
        {
            get
            {
                if (_properties.Count != _originalProperties.Count)
                    return true;

                for (int i = 0; i < _properties.Count; i++)
                {
                    if (!_properties[i].Matches(_originalProperties[i]))
                        return true;
                }

                return false;
            }
        }

        /// <summary>Gets whether this object has language changes.</summary>
        public bool HasLanguageChanges
        {
            get
            {
                return _nameLang != _originalNameLang ||
                       _unidentDescLang != _originalUnidentDescLang ||
                       _identDescLang != _originalIdentDescLang;
            }
        }

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get
            {
                if (HasPropertyChanges || HasLanguageChanges)
                    return true;

                foreach (string fieldName in _values.Keys)
                {
                    if (IsFieldModified(fieldName))
                        return true;
                }

                return false;
            }
        }

        /// <summary>Performs the capture original values operation.</summary>
        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (KeyValuePair<string, object> entry in _values)
                _originalValues.Add(entry.Key, entry.Value);

            _originalProperties.Clear();

            foreach (UTIItemProperty property in _properties)
                _originalProperties.Add(property.Clone());

            _originalNameLang = _nameLang;
            _originalUnidentDescLang = _unidentDescLang;
            _originalIdentDescLang = _identDescLang;
        }

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsFieldModified(string fieldName)
        {
            object current;
            object original;

            if (!_values.TryGetValue(fieldName, out current))
                return false;

            if (!_originalValues.TryGetValue(fieldName, out original))
                return true;

            return !Object.Equals(current, original);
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

            if (HasPropertyChanges)
                fields.Add(PropertiesListName);

            if (HasLanguageChanges)
                fields.Add("LocalizedStringLanguages");

            return fields.ToArray();
        }

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Unknown field..</exception>
        public object GetOriginalFieldValue(string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(fieldName, out value))
                throw new ArgumentException("Unknown field.", "fieldName");

            return value;
        }

        /// <summary>Resets field.</summary>
        /// <param name="fieldName">The field name value.</param>
        public void ResetField(string fieldName)
        {
            SetValue(
                fieldName,
                GetOriginalFieldValue(fieldName));
        }

        /// <summary>Resets properties.</summary>
        public void ResetProperties()
        {
            _properties.Clear();

            foreach (UTIItemProperty property in _originalProperties)
                _properties.Add(property.Clone());

            NotifyPropertiesChanged();
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            _values.Clear();

            foreach (KeyValuePair<string, object> entry in _originalValues)
                _values.Add(entry.Key, entry.Value);

            _properties.Clear();

            foreach (UTIItemProperty property in _originalProperties)
                _properties.Add(property.Clone());

            _nameLang = _originalNameLang;
            _unidentDescLang = _originalUnidentDescLang;
            _identDescLang = _originalIdentDescLang;

            RaiseEvent(PropertiesChanged);
            RaiseEvent(ChangesReset);
            RaiseEvent(ItemChanged);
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
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(string value)
        {
            if (String.IsNullOrWhiteSpace(value) ||
                value.Length > MaximumResRefLength)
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
                    return false;
            }

            return true;
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors</c>.</returns>
        public List<string> GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (!IsValidResRef(TemplateResRef))
                errors.Add("TemplateResRef is invalid.");

            if (!IsBaseItemValid)
                errors.Add("BaseItem is outside the available range.");

            if (StackSize == 0)
                errors.Add("StackSize must be greater than zero.");

            for (int i = 0; i < _properties.Count; i++)
            {
                List<string> propertyErrors =
                    _properties[i].GetValidationErrors();

                foreach (string error in propertyErrors)
                {
                    errors.Add(
                        "Property " + i.ToString() + ": " + error);
                }
            }

            return errors;
        }

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings</c>.</returns>
        public List<string> GetValidationWarnings()
        {
            List<string> warnings = new List<string>();

            if (!HasBaseItemTable)
                warnings.Add("Base item definitions have not been loaded.");

            if (!HasTalkTable)
                warnings.Add("No dialog.tlk has been supplied.");

            if (!HasTag)
                warnings.Add("The item has no tag.");

            if (!HasName)
                warnings.Add("The item has no resolved localized name.");

            if (IsKotor1 && HasUpgradeLevel)
                warnings.Add("UpgradeLevel exists in a KotOR I resource.");

            return warnings;
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return GetValidationErrors().Count == 0; }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get { return HasEditingPath && IsValid; }
        }

        /// <summary>Validates item.</summary>
        /// <returns>The value of <c>IsValid</c>.</returns>
        public bool ValidateItem()
        {
            return IsValid;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            List<string> errors = GetValidationErrors();

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors.ToArray()));
            }
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetValidationInformation()
        {
            StringBuilder builder = new StringBuilder();

            List<string> errors = GetValidationErrors();
            List<string> warnings = GetValidationWarnings();

            builder.AppendLine(
                errors.Count == 0
                    ? "Item validation passed."
                    : "Item validation failed.");

            foreach (string error in errors)
                builder.AppendLine("ERROR: " + error);

            foreach (string warning in warnings)
                builder.AppendLine("WARNING: " + warning);

            return builder.ToString();
        }

        #endregion

        #region GFF System

        /// <summary>Evaluates the HasGFFField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_uti.VerifyNodeExists(fieldName)</c>.</returns>
        public bool HasGFFField(string fieldName)
        {
            return _uti.VerifyNodeExists(fieldName);
        }

        /// <summary>Writes field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
        private void WriteField(
            string fieldName,
            GFFField fieldType,
            object value)
        {
            if (_uti.VerifyNodeExists(fieldName))
            {
                _uti.SetNodeValue(fieldName, value);
            }
            else
            {
                _uti.AddFieldToStruct(
                    String.Empty,
                    fieldName,
                    (int)fieldType,
                    value);
            }
        }

        /// <summary>Writes modified field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="optional">The optional value.</param>
        private void WriteModifiedField(
            string fieldName,
            GFFField fieldType,
            object value,
            bool optional)
        {
            bool exists = HasGFFField(fieldName);

            if (optional && !exists && !IsFieldModified(fieldName))
                return;

            if (!exists || IsFieldModified(fieldName))
                WriteField(fieldName, fieldType, value);
        }

        /// <summary>Writes localized field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        /// <param name="languageID">The language id value.</param>
        /// <param name="languageChanged">The language changed value.</param>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid localized substring..</exception>
        private void WriteLocalizedField(
            string fieldName,
            string value,
            int languageID,
            bool languageChanged)
        {
            if (!HasGFFField(fieldName))
            {
                WriteField(
                    fieldName,
                    GFFField.GFF_CExoLocString,
                    new GFFExoLocString(value, languageID));

                return;
            }

            if (!IsFieldModified(fieldName) && !languageChanged)
                return;

            GFFExoLocString existing =
                _uti.GetNodeValue(fieldName) as GFFExoLocString;

            if (existing == null)
            {
                throw new InvalidDataException(
                    "Invalid localized string field: " + fieldName);
            }

            List<object> substrings = new List<object>();

            if (existing.subStringArr != null)
            {
                foreach (object entry in existing.subStringArr)
                {
                    if (entry != null)
                        substrings.Add(entry);
                }
            }

            GFFExoLocSubString replacement =
                new GFFExoLocSubString();

            replacement.StringID = languageID;
            replacement.value = value ?? String.Empty;

            replacement.StringLength =
                Encoding.GetEncoding(1252).GetByteCount(
                    replacement.value);

            bool replaced = false;

            for (int i = 0; i < substrings.Count; i++)
            {
                GFFExoLocSubString substring =
                    substrings[i] as GFFExoLocSubString;

                if (substring != null &&
                    substring.StringID == languageID)
                {
                    substrings[i] = replacement;
                    replaced = true;
                    break;
                }
            }

            if (!replaced)
                substrings.Add(replacement);

            int size = 8;

            foreach (object entry in substrings)
            {
                GFFExoLocSubString substring =
                    entry as GFFExoLocSubString;

                if (substring == null)
                {
                    throw new InvalidDataException(
                        "Invalid localized substring.");
                }

                size = checked(
                    size + 8 +
                    Encoding.GetEncoding(1252).GetByteCount(
                        substring.value ?? String.Empty));
            }

            existing.StringRef = -1;
            existing.StringCount = substrings.Count;
            existing.subStringArr = substrings.ToArray();
            existing.size = size;

            _uti.SetNodeValue(fieldName, existing);
        }

        /// <summary>Writes properties.</summary>
        private void WriteProperties()
        {
            if (!HasPropertyChanges && HasPropertiesList)
                return;

            List<GFF_Struct> structures = new List<GFF_Struct>();

            foreach (UTIItemProperty property in _properties)
                structures.Add(property.BuildGFFStructure());

            if (!HasPropertiesList)
            {
                _uti.CreateList(
                    String.Empty,
                    PropertiesListName);
            }
            else
            {
                _uti.ClearListElements(PropertiesListName);
            }

            foreach (GFF_Struct structure in structures)
            {
                _uti.AddListElement(
                    PropertiesListName,
                    structure);
            }
        }

        /// <summary>Sets gff node values.</summary>
        private void SetGFFNodeValues()
        {
            Validate();

            WriteModifiedField(
                "TemplateResRef",
                GFFField.GFF_CResRef,
                TemplateResRef,
                false);

            WriteModifiedField(
                "Tag",
                GFFField.GFF_CExoString,
                Tag,
                false);

            WriteModifiedField(
                "BaseItem",
                GFFField.GFF_int,
                BaseItem,
                false);

            WriteModifiedField(
                "Cost",
                GFFField.GFF_dword,
                Cost,
                false);

            WriteModifiedField(
                "AddCost",
                GFFField.GFF_dword,
                AdditionalCost,
                false);

            WriteModifiedField(
                "ModelVariation",
                GFFField.GFF_byte,
                ModelVariation,
                true);

            WriteModifiedField(
                "TextureVar",
                GFFField.GFF_byte,
                TextureVariation,
                true);

            WriteModifiedField(
                "BodyVariation",
                GFFField.GFF_byte,
                BodyVariation,
                true);

            WriteModifiedField(
                "UpgradeLevel",
                GFFField.GFF_byte,
                UpgradeLevel,
                true);

            WriteModifiedField(
                "Charges",
                GFFField.GFF_byte,
                Charges,
                false);

            WriteModifiedField(
                "StackSize",
                GFFField.GFF_word,
                StackSize,
                false);

            WriteModifiedField(
                "PaletteID",
                GFFField.GFF_byte,
                PaletteID,
                false);

            WriteModifiedField(
                "Plot",
                GFFField.GFF_byte,
                (byte)(Plot ? 1 : 0),
                false);

            WriteModifiedField(
                "Stolen",
                GFFField.GFF_byte,
                (byte)(Stolen ? 1 : 0),
                false);

            WriteModifiedField(
                "Identified",
                GFFField.GFF_byte,
                (byte)(Identified ? 1 : 0),
                false);

            WriteModifiedField(
                "Comment",
                GFFField.GFF_CExoString,
                Comment,
                false);

            WriteLocalizedField(
                "LocalizedName",
                LocalizedName,
                _nameLang,
                _nameLang != _originalNameLang);

            WriteLocalizedField(
                "Description",
                Description,
                _unidentDescLang,
                _unidentDescLang != _originalUnidentDescLang);

            WriteLocalizedField(
                "DescIdentified",
                IdentifiedDescription,
                _identDescLang,
                _identDescLang != _originalIdentDescLang);

            WriteProperties();
        }

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>_uti</c>.</returns>
        public clsUTI BuildResource()
        {
            ApplyChanges();

            return _uti;
        }

        #endregion

        #region File Configuration System

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required..</exception>
        public void SetEditingFilePath(string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            _editingFilePath = Path.GetFullPath(filePath);
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Direct editing requires an editing path..</exception>
        public void SetDirectEditMode(bool enabled)
        {
            if (enabled && !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "Direct editing requires an editing path.");
            }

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
            {
                throw new InvalidOperationException(
                    "No editing file path has been specified.");
            }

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
        /// <exception cref="ArgumentException">An explicit check fails: A file path is required.; The output file must use the .uti extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The output file already exists..</exception>
        public void Save(string filePath, bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.");

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The output file must use the .uti extension.");
            }

            string directory = Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(directory);

            if (File.Exists(fullPath) && !overwrite)
                throw new IOException("The output file already exists.");

            Validate();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _uti.WriteFile(
                    temporaryPath,
                    ResourceSignature);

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

                _editingFilePath = fullPath;

                CaptureOriginalValues();
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }

            RaiseEvent(ItemSaved);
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
        public void SaveAs(string filePath, bool overwrite)
        {
            Save(filePath, overwrite);
        }

        /// <summary>Saves to directory.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>Path.GetFullPath(filePath)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A directory is required..</exception>
        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("A directory is required.");

            string filePath = Path.Combine(
                directory,
                SuggestedFileName);

            Save(filePath, overwrite);

            return Path.GetFullPath(filePath);
        }

        #endregion

        #region Information System

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Item Editor - &quot; + GameName</c>.</returns>
        public string GetEditorTitle()
        {
            return "Item Editor - " + GameName;
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Item Editor - &quot; + name</c>.</returns>
        public string GetEditorTitle(string name)
        {
            return "Item Editor - " + name;
        }

        /// <summary>Gets property information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetPropertyInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Item Properties");
            builder.AppendLine(
                "Property Count: " + PropertyCount.ToString());

            for (int i = 0; i < _properties.Count; i++)
            {
                builder.AppendLine();
                builder.AppendLine(
                    "Property Index: " + i.ToString());

                builder.AppendLine(
                    _properties[i].GetInformation());
            }

            return builder.ToString();
        }

        /// <summary>Gets item information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetItemInformation()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Odyssey UTI Item Editor");
            builder.AppendLine("Game: " + GameName);
            builder.AppendLine("Name: " + DisplayName);
            builder.AppendLine("ResRef: " + TemplateResRef);
            builder.AppendLine("Tag: " + Tag);

            builder.AppendLine(
                "Base Item: " + BaseItemName);

            builder.AppendLine(
                "Base Item ID: " + BaseItem.ToString());

            builder.AppendLine("Cost: " + Cost.ToString());

            builder.AppendLine(
                "Additional Cost: " + AdditionalCost.ToString());

            builder.AppendLine(
                "Total Cost: " + TotalCost.ToString());

            builder.AppendLine(
                "Stack Size: " + StackSize.ToString());

            builder.AppendLine(
                "Charges: " + Charges.ToString());

            builder.AppendLine(
                "Model Variation: " + ModelVariation.ToString());

            builder.AppendLine(
                "Texture Variation: " + TextureVariation.ToString());

            builder.AppendLine(
                "Body Variation: " + BodyVariation.ToString());

            builder.AppendLine(
                "Upgrade Level: " + UpgradeLevel.ToString());

            builder.AppendLine(
                "Palette ID: " + PaletteID.ToString());

            builder.AppendLine("Plot: " + Plot.ToString());
            builder.AppendLine("Stolen: " + Stolen.ToString());
            builder.AppendLine("Identified: " + Identified.ToString());

            builder.AppendLine(
                "Properties: " + PropertyCount.ToString());

            builder.AppendLine(
                "Upgraded Properties: " +
                UpgradedPropertyCount.ToString());

            builder.AppendLine(
                "Modified: " + HasChanges.ToString());

            builder.AppendLine(
                "Editing Path: " + EditingFilePath);

            builder.AppendLine();
            builder.AppendLine("Unidentified Description:");
            builder.AppendLine(UnidentifiedDescription);

            builder.AppendLine();
            builder.AppendLine("Identified Description:");
            builder.AppendLine(IdentifiedDescription);

            builder.AppendLine();
            builder.AppendLine("Comment:");
            builder.AppendLine(Comment);

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>GetItemInformation() + Environment.NewLine + GetPropertyInformation()</c>.</returns>
        public string GetInformation()
        {
            return GetItemInformation() +
                   Environment.NewLine +
                   GetPropertyInformation();
        }

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_uti.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _uti.ToString();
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

        /// <summary>Exports property information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportPropertyInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetPropertyInformation(),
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
        /// <returns>The value of <c>GetItemInformation()</c>.</returns>
        public override string ToString()
        {
            return GetItemInformation();
        }

        #endregion
    }
}