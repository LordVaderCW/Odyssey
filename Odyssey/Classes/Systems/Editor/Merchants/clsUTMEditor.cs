// Odyssey SDK: clsUTMEditor.cs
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

namespace Odyssey.Classes.Systems.Editor.Merchants
{
    /// <summary>Provides utm editor functionality in the Odyssey.Classes.Systems.Editor.Merchants namespace.</summary>
    public sealed class clsUTMEditor
    {
        #region Constants

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".utm";
        /// <summary>Stores the resource signature.</summary>
        public const string ResourceSignature = "UTM";

        /// <summary>Stores the maximum res ref length.</summary>
        public const int MaximumResRefLength = 16;
        /// <summary>Stores the default language id.</summary>
        public const int DefaultLanguageID = 0;

        #endregion

        #region Fields

        /// <summary>Stores the utm.</summary>
        private readonly clsUTM _utm;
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

        /// <summary>Stores the inventory.</summary>
        private readonly List<InventoryItem> _inventory =
            new List<InventoryItem>();

        /// <summary>Stores the original inventory.</summary>
        private readonly List<InventoryItem> _originalInventory =
            new List<InventoryItem>();

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;

        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;
        /// <summary>Stores the inventory modified.</summary>
        private bool _inventoryModified;
        /// <summary>Stores the name modified.</summary>
        private bool _nameModified;

        /// <summary>Stores the name lang.</summary>
        private int _nameLang;
        /// <summary>Stores the original name lang.</summary>
        private int _originalNameLang;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the merchant changed.</summary>
        public event EventHandler MerchantChanged;
        /// <summary>Notifies subscribers about the merchant loaded.</summary>
        public event EventHandler MerchantLoaded;
        /// <summary>Notifies subscribers about the merchant saved.</summary>
        public event EventHandler MerchantSaved;

        /// <summary>Notifies subscribers about the inventory changed.</summary>
        public event EventHandler InventoryChanged;
        /// <summary>Notifies subscribers about the pricing changed.</summary>
        public event EventHandler PricingChanged;
        /// <summary>Notifies subscribers about the trade mode changed.</summary>
        public event EventHandler TradeModeChanged;

        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;
        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTMEditor(int kotorVersionIndex)
            : this(
                new clsUTM(kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="utm">The utm value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex)
            : this(
                utm,
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="utm">The utm value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                utm,
                kotorVersionIndex,
                dialogTlk,
                false,
                String.Empty)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="utm">The utm value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                utm,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="utm">The utm value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="isDirectEdit">The is direct edit value.</param>
        /// <param name="editingPath">The editing path value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: utm.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: kotorVersionIndex.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: Direct editing requires a file path..</exception>
        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (utm == null)
                throw new ArgumentNullException("utm");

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

            _utm = utm;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            if (!String.IsNullOrWhiteSpace(editingPath))
                SetEditingFilePath(editingPath);

            Setup();
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTMEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTM(filePath, kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTMEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTM(filePath, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTMEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTM(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public clsUTMEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTM(data, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        /// <summary>Initializes a new instance of <c>clsUTMEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsUTMEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTM(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the utm.</summary>
        public clsUTM UTM
        {
            get { return _utm; }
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
                    ? "KotOR I"
                    : "KotOR II";
            }
        }

        #endregion

        #region Identity Properties

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName
        {
            get
            {
                return GetValue<string>("LocName");
            }
            set
            {
                string text = value ?? String.Empty;

                if (LocalizedName == text)
                    return;

                _nameModified = true;

                SetValue("LocName", text);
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
            set
            {
                SetValue(
                    "Tag",
                    value ?? String.Empty);
            }
        }

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef
        {
            get { return GetValue<string>("ResRef"); }
            set
            {
                SetValue(
                    "ResRef",
                    value ?? String.Empty);
            }
        }

        /// <summary>Gets or sets the resource reference.</summary>
        public string ResourceReference
        {
            get { return ResRef; }
            set { ResRef = value; }
        }

        /// <summary>Gets or sets the id.</summary>
        public int ID
        {
            get { return GetValue<int>("ID"); }
            set { SetValue("ID", value); }
        }

        /// <summary>Gets or sets the comment.</summary>
        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set
            {
                SetValue(
                    "Comment",
                    value ?? String.Empty);
            }
        }

        /// <summary>Gets whether this object has name.</summary>
        public bool HasName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    LocalizedName);
            }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Tag);
            }
        }

        /// <summary>Gets whether this object has resource reference.</summary>
        public bool HasResourceReference
        {
            get
            {
                return !String.IsNullOrWhiteSpace(ResRef);
            }
        }

        /// <summary>Gets whether this object has comment.</summary>
        public bool HasComment
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Comment);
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

                return ResRef;
            }
        }

        #endregion

        #region Trade Properties

        /// <summary>Gets or sets the buy sell flag.</summary>
        public int BuySellFlag
        {
            get
            {
                return GetValue<int>("BuySellFlag");
            }
            set
            {
                if (BuySellFlag == value)
                    return;

                SetValue("BuySellFlag", value);

                RaiseEvent(TradeModeChanged);
            }
        }

        /// <summary>Gets or sets the trade mode.</summary>
        public MerchantTradeMode TradeMode
        {
            get
            {
                return (MerchantTradeMode)BuySellFlag;
            }
            set
            {
                SetTradeMode(value);
            }
        }

        /// <summary>Gets the can buy.</summary>
        public bool CanBuy
        {
            get
            {
                return
                    (BuySellFlag &
                     (int)MerchantTradeMode.Buy) != 0;
            }
        }

        /// <summary>Gets the can sell.</summary>
        public bool CanSell
        {
            get
            {
                return
                    (BuySellFlag &
                     (int)MerchantTradeMode.Sell) != 0;
            }
        }

        /// <summary>Gets whether the buy only condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsBuyOnly
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.Buy;
            }
        }

        /// <summary>Gets whether the sell only condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSellOnly
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.Sell;
            }
        }

        /// <summary>Gets whether the buy and sell condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsBuyAndSell
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.BuyAndSell;
            }
        }

        /// <summary>Gets whether the trade mode valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTradeModeValid
        {
            get
            {
                return IsValidTradeMode(BuySellFlag);
            }
        }

        /// <summary>Gets the trade mode name.</summary>
        public string TradeModeName
        {
            get
            {
                return GetTradeModeName(TradeMode);
            }
        }

        #endregion

        #region Pricing Properties

        /// <summary>Gets or sets the mark up.</summary>
        public int MarkUp
        {
            get
            {
                return GetValue<int>("MarkUp");
            }
            set
            {
                if (MarkUp == value)
                    return;

                SetValue("MarkUp", value);

                RaiseEvent(PricingChanged);
            }
        }

        /// <summary>Gets or sets the mark down.</summary>
        public int MarkDown
        {
            get
            {
                return GetValue<int>("MarkDown");
            }
            set
            {
                if (MarkDown == value)
                    return;

                SetValue("MarkDown", value);

                RaiseEvent(PricingChanged);
            }
        }

        /// <summary>Gets the mark up multiplier.</summary>
        public decimal MarkUpMultiplier
        {
            get
            {
                return 1M + (MarkUp / 100M);
            }
        }

        /// <summary>Gets the mark down multiplier.</summary>
        public decimal MarkDownMultiplier
        {
            get
            {
                return 1M - (MarkDown / 100M);
            }
        }

        /// <summary>Gets whether this object has mark up.</summary>
        public bool HasMarkUp
        {
            get { return MarkUp != 0; }
        }

        /// <summary>Gets whether this object has mark down.</summary>
        public bool HasMarkDown
        {
            get { return MarkDown != 0; }
        }

        /// <summary>Gets whether this object has default pricing.</summary>
        public bool HasDefaultPricing
        {
            get
            {
                return MarkUp == 0 &&
                       MarkDown == 0;
            }
        }

        #endregion

        #region Script Properties

        /// <summary>Gets or sets the on open store.</summary>
        public string OnOpenStore
        {
            get
            {
                return GetValue<string>("OnOpenStore");
            }
            set
            {
                SetOnOpenStoreScript(value);
            }
        }

        /// <summary>Gets whether this object has on open store script.</summary>
        public bool HasOnOpenStoreScript
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    OnOpenStore);
            }
        }

        #endregion

        #region Inventory Properties

        /// <summary>Gets whether this object has inventory list.</summary>
        public bool HasInventoryList
        {
            get
            {
                return _utm.VerifyNodeExists("ItemList");
            }
        }

        /// <summary>Gets whether this object has inventory items.</summary>
        public bool HasInventoryItems
        {
            get { return _inventory.Count > 0; }
        }

        /// <summary>Gets whether the inventory empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsInventoryEmpty
        {
            get { return _inventory.Count == 0; }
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
                {
                    count = checked(
                        count + item.Quantity);
                }

                return count;
            }
        }

        /// <summary>Gets the droppable item count.</summary>
        public int DroppableItemCount
        {
            get
            {
                int count = 0;

                foreach (InventoryItem item in _inventory)
                {
                    if (item.Droppable)
                    {
                        count = checked(
                            count + item.Quantity);
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the non droppable item count.</summary>
        public int NonDroppableItemCount
        {
            get
            {
                return InventoryItemCount -
                       DroppableItemCount;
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
            get
            {
                return GetInventoryItems().AsReadOnly();
            }
        }

        #endregion

        #region Localization Properties

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        /// <summary>Gets or sets the name language id.</summary>
        public int NameLanguageID
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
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
                return IsValidResRef(ResRef, false)
                    ? ResRef + ResourceExtension
                    : "merchant.utm";
            }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get
            {
                return HasEditingPath && IsValid;
            }
        }

        #endregion

        #region Change Tracking Properties

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get
            {
                return _nameModified ||
                       _inventoryModified ||
                       _nameLang != _originalNameLang ||
                       GetModifiedFields().Length > 0;
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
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

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                return default(T);
            }

            if (value == null)
                return default(T);

            return (T)value;
        }

        /// <summary>Sets value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="value">The value value.</param>
        private void SetValue(
            string fieldName,
            object value)
        {
            object currentValue;

            if (_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                if (Object.Equals(
                    currentValue,
                    value))
                {
                    return;
                }
            }

            _values[fieldName] = value;

            RaiseEvent(MerchantChanged);
        }

        /// <summary>Reads node.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private object ReadNode(string fieldName)
        {
            if (!_utm.VerifyNodeExists(fieldName))
                return null;

            return _utm.GetNodeValue(fieldName);
        }

        /// <summary>Reads string.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private string ReadString(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToString(
                    value,
                    CultureInfo.InvariantCulture)
                : String.Empty;
        }

        /// <summary>Reads integer.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private int ReadInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToInt32(
                    value,
                    CultureInfo.InvariantCulture)
                : 0;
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
        private string ReadLocalizedString(
            string fieldName)
        {
            GFFExoLocString value =
                ReadNode(fieldName) as GFFExoLocString;

            if (value == null)
                return String.Empty;

            long stringReference =
                Convert.ToInt64(value.StringRef);

            if (stringReference >= 0 &&
                stringReference <= Int32.MaxValue &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    (int)stringReference)
                    ?? String.Empty;
            }

            if (value.subStringArr != null &&
                value.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    value.subStringArr[0]
                    as GFFExoLocSubString;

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
                    value.subStringArr[0]
                    as GFFExoLocSubString;

                if (substring != null)
                    return Convert.ToInt32(
                        substring.StringID);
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

            _values["LocName"] =
                ReadLocalizedString("LocName");

            _values["Tag"] =
                ReadString("Tag");

            _values["ResRef"] =
                ReadString("ResRef");

            _values["OnOpenStore"] =
                ReadString("OnOpenStore");

            _values["BuySellFlag"] =
                ReadInteger("BuySellFlag");

            _values["ID"] =
                ReadInteger("ID");

            _values["MarkUp"] =
                ReadInteger("MarkUp");

            _values["MarkDown"] =
                ReadInteger("MarkDown");

            _values["Comment"] =
                ReadString("Comment");

            _nameLang = ReadLanguageID("LocName");

            LoadInventoryFromResource();

            CaptureOriginalValues();

            RaiseEvent(MerchantLoaded);
        }

        /// <summary>Reloads the current object.</summary>
        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Identity System

        /// <summary>Sets merchant identity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="name">The name value.</param>
        /// <param name="tag">The tag value.</param>
        /// <param name="id">The id value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid merchant resource reference..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public void SetMerchantIdentity(
            string resourceReference,
            string name,
            string tag,
            int id)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid merchant resource reference.",
                    "resourceReference");
            }

            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ResRef = resourceReference;
            LocalizedName = name;
            Tag = tag;
            ID = id;
        }

        /// <summary>Sets merchant name.</summary>
        /// <param name="name">The name value.</param>
        public void SetMerchantName(string name)
        {
            LocalizedName = name;
        }

        /// <summary>Sets merchant name.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="languageID">The language id value.</param>
        public void SetMerchantName(
            string name,
            int languageID)
        {
            SetNameLanguage(languageID);

            _nameModified = true;

            LocalizedName = name;

            RaiseEvent(MerchantChanged);
        }

        /// <summary>Sets merchant id.</summary>
        /// <param name="id">The id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: id.</exception>
        public void SetMerchantID(int id)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ID = id;
        }

        /// <summary>Sets resource reference.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid merchant resource reference..</exception>
        public void SetResourceReference(
            string resourceReference)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid merchant resource reference.",
                    "resourceReference");
            }

            ResRef = resourceReference;
        }

        /// <summary>Clears comment.</summary>
        public void ClearComment()
        {
            Comment = String.Empty;
        }

        #endregion

        #region Trade System

        /// <summary>Evaluates the IsValidTradeMode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>value &gt;= 1 &amp;&amp; value &lt;= 3</c>.</returns>
        public static bool IsValidTradeMode(int value)
        {
            return value >= 1 && value <= 3;
        }

        /// <summary>Gets trade modes.</summary>
        /// <returns>The resulting <c>MerchantTradeMode[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static MerchantTradeMode[] GetTradeModes()
        {
            return new MerchantTradeMode[]
            {
                MerchantTradeMode.Buy,
                MerchantTradeMode.Sell,
                MerchantTradeMode.BuyAndSell
            };
        }

        /// <summary>Gets trade mode names.</summary>
        /// <returns>The value of <c>new string[] { &quot;Buy Only&quot;, &quot;Sell Only&quot;, &quot;Buy and Sell&quot; }</c>.</returns>
        public static string[] GetTradeModeNames()
        {
            return new string[]
            {
                "Buy Only",
                "Sell Only",
                "Buy and Sell"
            };
        }

        /// <summary>Gets trade mode name.</summary>
        /// <param name="tradeMode">The trade mode value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string GetTradeModeName(
            MerchantTradeMode tradeMode)
        {
            switch (tradeMode)
            {
                case MerchantTradeMode.Buy:
                    return "Buy Only";

                case MerchantTradeMode.Sell:
                    return "Sell Only";

                case MerchantTradeMode.BuyAndSell:
                    return "Buy and Sell";

                case MerchantTradeMode.None:
                    return "None";

                default:
                    return "Unknown";
            }
        }

        /// <summary>Sets trade mode.</summary>
        /// <param name="tradeMode">The trade mode value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: tradeMode.</exception>
        public void SetTradeMode(
            MerchantTradeMode tradeMode)
        {
            if (!IsValidTradeMode((int)tradeMode))
            {
                throw new ArgumentOutOfRangeException(
                    "tradeMode");
            }

            BuySellFlag = (int)tradeMode;
        }

        /// <summary>Sets trade mode.</summary>
        /// <param name="tradeMode">The trade mode value.</param>
        public void SetTradeMode(int tradeMode)
        {
            SetTradeMode(
                (MerchantTradeMode)tradeMode);
        }

        /// <summary>Sets buy only.</summary>
        public void SetBuyOnly()
        {
            SetTradeMode(MerchantTradeMode.Buy);
        }

        /// <summary>Sets sell only.</summary>
        public void SetSellOnly()
        {
            SetTradeMode(MerchantTradeMode.Sell);
        }

        /// <summary>Sets buy and sell.</summary>
        public void SetBuyAndSell()
        {
            SetTradeMode(
                MerchantTradeMode.BuyAndSell);
        }

        /// <summary>Configures trading.</summary>
        /// <param name="canBuy">The can buy value.</param>
        /// <param name="canSell">The can sell value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: At least one trade operation must be enabled..</exception>
        public void ConfigureTrading(
            bool canBuy,
            bool canSell)
        {
            if (!canBuy && !canSell)
            {
                throw new ArgumentException(
                    "At least one trade operation must be enabled.");
            }

            MerchantTradeMode mode =
                MerchantTradeMode.None;

            if (canBuy)
                mode |= MerchantTradeMode.Buy;

            if (canSell)
                mode |= MerchantTradeMode.Sell;

            SetTradeMode(mode);
        }

        /// <summary>Gets trade mode index.</summary>
        /// <returns>The value of <c>IsTradeModeValid ? BuySellFlag - 1 : -1</c>.</returns>
        public int GetTradeModeIndex()
        {
            return IsTradeModeValid
                ? BuySellFlag - 1
                : -1;
        }

        /// <summary>Sets trade mode index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public void SetTradeModeIndex(int index)
        {
            if (index < 0 || index > 2)
                throw new ArgumentOutOfRangeException("index");

            SetTradeMode(index + 1);
        }

        #endregion

        #region Pricing System

        /// <summary>Configures pricing.</summary>
        /// <param name="markUp">The mark up value.</param>
        /// <param name="markDown">The mark down value.</param>
        public void ConfigurePricing(
            int markUp,
            int markDown)
        {
            ValidatePricingPercentage(
                markUp,
                "markUp");

            ValidatePricingPercentage(
                markDown,
                "markDown");

            MarkUp = markUp;
            MarkDown = markDown;
        }

        /// <summary>Sets mark up.</summary>
        /// <param name="percentage">The percentage value.</param>
        public void SetMarkUp(int percentage)
        {
            ValidatePricingPercentage(
                percentage,
                "percentage");

            MarkUp = percentage;
        }

        /// <summary>Sets mark down.</summary>
        /// <param name="percentage">The percentage value.</param>
        public void SetMarkDown(int percentage)
        {
            ValidatePricingPercentage(
                percentage,
                "percentage");

            MarkDown = percentage;
        }

        /// <summary>Resets pricing.</summary>
        public void ResetPricing()
        {
            ConfigurePricing(0, 0);
        }

        /// <summary>Copies pricing from.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void CopyPricingFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            ConfigurePricing(
                source.MarkUp,
                source.MarkDown);
        }

        /// <summary>Validates pricing percentage.</summary>
        /// <param name="percentage">The percentage value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit validation or operation check in this member fails.</exception>
        private static void ValidatePricingPercentage(
            int percentage,
            string parameterName)
        {
            if (percentage < 0)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        /// <summary>Validates base price.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: basePrice.</exception>
        private static void ValidateBasePrice(
            int basePrice)
        {
            if (basePrice < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "basePrice");
            }
        }

        /// <summary>Converts calculated price.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="OverflowException">An explicit check fails: The calculated price exceeds Int32..</exception>
        private static int ConvertCalculatedPrice(
            decimal value)
        {
            if (value < 0M)
                value = 0M;

            if (value > Int32.MaxValue)
                throw new OverflowException(
                    "The calculated price exceeds Int32.");

            return Decimal.ToInt32(
                Decimal.Round(
                    value,
                    0,
                    MidpointRounding.AwayFromZero));
        }

        /// <summary>Calculates merchant sell price.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>ConvertCalculatedPrice( basePrice * MarkUpMultiplier)</c>.</returns>
        public int CalculateMerchantSellPrice(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            return ConvertCalculatedPrice(
                basePrice * MarkUpMultiplier);
        }

        /// <summary>Calculates merchant buy price.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>ConvertCalculatedPrice( basePrice * MarkDownMultiplier)</c>.</returns>
        public int CalculateMerchantBuyPrice(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            return ConvertCalculatedPrice(
                basePrice * MarkDownMultiplier);
        }

        /// <summary>Calculates player purchase price.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>CalculateMerchantSellPrice( basePrice)</c>.</returns>
        public int CalculatePlayerPurchasePrice(
            int basePrice)
        {
            return CalculateMerchantSellPrice(
                basePrice);
        }

        /// <summary>Calculates player sale price.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>CalculateMerchantBuyPrice( basePrice)</c>.</returns>
        public int CalculatePlayerSalePrice(
            int basePrice)
        {
            return CalculateMerchantBuyPrice(
                basePrice);
        }

        /// <summary>Calculates purchase total.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The value of <c>checked( CalculatePlayerPurchasePrice(basePrice) * quantity)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public int CalculatePurchaseTotal(
            int basePrice,
            int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            return checked(
                CalculatePlayerPurchasePrice(basePrice) *
                quantity);
        }

        /// <summary>Calculates sale total.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The value of <c>checked( CalculatePlayerSalePrice(basePrice) * quantity)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public int CalculateSaleTotal(
            int basePrice,
            int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            return checked(
                CalculatePlayerSalePrice(basePrice) *
                quantity);
        }

        /// <summary>Calculates price difference.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>checked( CalculateMerchantSellPrice(basePrice) - CalculateMerchantBuyPrice(basePrice))</c>.</returns>
        public int CalculatePriceDifference(
            int basePrice)
        {
            return checked(
                CalculateMerchantSellPrice(basePrice) -
                CalculateMerchantBuyPrice(basePrice));
        }

        /// <summary>Calculates price difference percentage.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The resulting <c>decimal</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public decimal CalculatePriceDifferencePercentage(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            if (basePrice == 0)
                return 0M;

            return
                (CalculatePriceDifference(basePrice) /
                 (decimal)basePrice) * 100M;
        }

        /// <summary>Gets price comparison.</summary>
        /// <param name="basePrice">The base price value.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetPriceComparison(
            int basePrice)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Base Price: " + basePrice);

            builder.AppendLine(
                "Mark Up: " + MarkUp + "%");

            builder.AppendLine(
                "Mark Down: " + MarkDown + "%");

            builder.AppendLine(
                "Merchant Selling Price: " +
                CalculateMerchantSellPrice(basePrice));

            builder.AppendLine(
                "Merchant Buying Price: " +
                CalculateMerchantBuyPrice(basePrice));

            builder.AppendLine(
                "Price Difference: " +
                CalculatePriceDifference(basePrice));

            return builder.ToString();
        }

        #endregion

        #region Script System

        /// <summary>Sets on open store script.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid script resource reference..</exception>
        public void SetOnOpenStoreScript(
            string resourceReference)
        {
            resourceReference =
                resourceReference ?? String.Empty;

            if (!IsValidResRef(
                resourceReference,
                true))
            {
                throw new ArgumentException(
                    "Invalid script resource reference.",
                    "resourceReference");
            }

            SetValue(
                "OnOpenStore",
                resourceReference);
        }

        /// <summary>Gets on open store script.</summary>
        /// <returns>The value of <c>OnOpenStore</c>.</returns>
        public string GetOnOpenStoreScript()
        {
            return OnOpenStore;
        }

        /// <summary>Clears on open store script.</summary>
        public void ClearOnOpenStoreScript()
        {
            OnOpenStore = String.Empty;
        }

        /// <summary>Gets assigned script references.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string[] GetAssignedScriptReferences()
        {
            if (!HasOnOpenStoreScript)
                return new string[0];

            return new string[]
            {
                OnOpenStore
            };
        }

        /// <summary>Gets script file name.</summary>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="InvalidDataException">An explicit check fails: Invalid script resource reference..</exception>
        public string GetScriptFileName(bool compiled)
        {
            if (!HasOnOpenStoreScript)
                return String.Empty;

            if (!IsValidResRef(OnOpenStore, false))
            {
                throw new InvalidDataException(
                    "Invalid script resource reference.");
            }

            return OnOpenStore +
                (compiled ? ".ncs" : ".nss");
        }

        /// <summary>Gets script file path.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: directory.</exception>
        public string GetScriptFilePath(
            string directory,
            bool compiled)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentNullException("directory");

            string fileName =
                GetScriptFileName(compiled);

            if (String.IsNullOrEmpty(fileName))
                return String.Empty;

            return Path.Combine(
                directory,
                fileName);
        }

        /// <summary>Performs the script file exists operation.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="compiled">The compiled value.</param>
        /// <returns>The value of <c>File.Exists( GetScriptFilePath( directory, compiled))</c>.</returns>
        public bool ScriptFileExists(
            string directory,
            bool compiled)
        {
            return File.Exists(
                GetScriptFilePath(
                    directory,
                    compiled));
        }

        /// <summary>Copies script from.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void CopyScriptFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            OnOpenStore = source.OnOpenStore;
        }

        #endregion

        #region Inventory Loading System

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

            if (!_utm.VerifyNodeExists("ItemList"))
                return;

            int count =
                _utm.GetListItemCount("ItemList");

            for (int i = 0; i < count; i++)
            {
                string path = String.Format(
                    CultureInfo.InvariantCulture,
                    "ItemList({0}).",
                    i);

                string resourceReference =
                    ReadString(
                        path + "InventoryRes");

                bool droppable =
                    !_utm.VerifyNodeExists(
                        path + "Dropable") ||
                    ReadBoolean(
                        path + "Dropable");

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
                    item.Quantity = checked(
                        item.Quantity + quantity);

                    return;
                }
            }

            InventoryItem newItem =
                new InventoryItem();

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
            RaiseEvent(MerchantChanged);
        }

        #endregion

        #region Inventory Query System

        /// <summary>Gets inventory items.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public List<InventoryItem> GetInventoryItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                result.Add(
                    CopyInventoryItem(item));
            }

            return result;
        }

        /// <summary>Gets inventory item.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>CopyInventoryItem( _inventory[index])</c>.</returns>
        public InventoryItem GetInventoryItem(
            int index)
        {
            return CopyInventoryItem(
                _inventory[index]);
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
                InventoryItem item =
                    _inventory[i];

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

        /// <summary>Gets inventory quantity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="droppable">The droppable value.</param>
        /// <returns>The value of <c>quantity</c>.</returns>
        public int GetInventoryQuantity(
            string resourceReference,
            bool droppable)
        {
            int quantity = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    quantity = checked(
                        quantity + item.Quantity);
                }
            }

            return quantity;
        }

        /// <summary>Performs the search inventory operation.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public InventoryItem[] SearchInventory(
            string searchText)
        {
            searchText =
                searchText ?? String.Empty;

            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (item.ResRef.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(
                        CopyInventoryItem(item));
                }
            }

            return result.ToArray();
        }

        /// <summary>Gets droppable items.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public InventoryItem[] GetDroppableItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (item.Droppable)
                    result.Add(CopyInventoryItem(item));
            }

            return result.ToArray();
        }

        /// <summary>Gets non droppable items.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public InventoryItem[] GetNonDroppableItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (!item.Droppable)
                    result.Add(CopyInventoryItem(item));
            }

            return result.ToArray();
        }

        /// <summary>Gets inventory resource references.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public string[] GetInventoryResourceReferences()
        {
            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (InventoryItem item in _inventory)
                references.Add(item.ResRef);

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            Array.Sort(
                result,
                StringComparer.OrdinalIgnoreCase);

            return result;
        }

        #endregion

        #region Inventory Management System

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
        public void AddInventoryItem(
            string resourceReference,
            int quantity)
        {
            AddInventoryItem(
                resourceReference,
                quantity,
                true);
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <param name="droppable">The droppable value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: Invalid inventory resource reference..</exception>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public void AddInventoryItem(
            string resourceReference,
            int quantity,
            bool droppable)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid inventory resource reference.",
                    "resourceReference");
            }

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            ValidateInventoryCapacity(
                (long)InventoryItemCount + quantity);

            AddInventoryItemInternal(
                resourceReference,
                quantity,
                droppable);

            NotifyInventoryChanged();
        }

        /// <summary>Adds inventory item.</summary>
        /// <param name="item">The item value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: item.</exception>
        public void AddInventoryItem(
            InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            AddInventoryItem(
                item.ResRef,
                item.Quantity,
                item.Droppable);
        }

        /// <summary>Validates inventory capacity.</summary>
        /// <param name="quantity">The quantity value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: Inventory position range exceeded..</exception>
        private static void ValidateInventoryCapacity(
            long quantity)
        {
            if (quantity < 0 ||
                quantity > UInt16.MaxValue + 1L)
            {
                throw new InvalidOperationException(
                    "Inventory position range exceeded.");
            }
        }

        /// <summary>Sets inventory quantity.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public void SetInventoryQuantity(
            int index,
            int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            InventoryItem item =
                _inventory[index];

            long total =
                (long)InventoryItemCount -
                item.Quantity +
                quantity;

            ValidateInventoryCapacity(total);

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
            InventoryItem item =
                _inventory[index];

            if (item.Droppable == droppable)
                return;

            item.Droppable = droppable;

            NotifyInventoryChanged();
        }

        /// <summary>Sets all inventory items droppable.</summary>
        /// <param name="droppable">The droppable value.</param>
        public void SetAllInventoryItemsDroppable(
            bool droppable)
        {
            bool changed = false;

            foreach (InventoryItem item in _inventory)
            {
                if (item.Droppable == droppable)
                    continue;

                item.Droppable = droppable;
                changed = true;
            }

            if (changed)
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

        /// <summary>Removes inventory quantity.</summary>
        /// <param name="resourceReference">The resource reference value.</param>
        /// <param name="quantity">The quantity value.</param>
        /// <returns>The value of <c>totalRemoved</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: quantity.</exception>
        public int RemoveInventoryQuantity(
            string resourceReference,
            int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            int remaining = quantity;

            for (int i = _inventory.Count - 1;
                 i >= 0 && remaining > 0;
                 i--)
            {
                InventoryItem item =
                    _inventory[i];

                if (!String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int removed = Math.Min(
                    remaining,
                    item.Quantity);

                item.Quantity -= removed;
                remaining -= removed;

                if (item.Quantity == 0)
                    _inventory.RemoveAt(i);
            }

            int totalRemoved =
                quantity - remaining;

            if (totalRemoved > 0)
                NotifyInventoryChanged();

            return totalRemoved;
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
            {
                throw new ArgumentOutOfRangeException(
                    "sourceIndex");
            }

            if (destinationIndex < 0 ||
                destinationIndex >= _inventory.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "destinationIndex");
            }

            if (sourceIndex == destinationIndex)
                return;

            InventoryItem item =
                _inventory[sourceIndex];

            _inventory.RemoveAt(sourceIndex);
            _inventory.Insert(destinationIndex, item);

            NotifyInventoryChanged();
        }

        /// <summary>Sorts inventory by resource reference.</summary>
        /// <param name="ascending">The ascending value.</param>
        public void SortInventoryByResourceReference(
            bool ascending)
        {
            _inventory.Sort(
                delegate(
                    InventoryItem first,
                    InventoryItem second)
                {
                    int comparison =
                        StringComparer.OrdinalIgnoreCase.Compare(
                            first.ResRef,
                            second.ResRef);

                    return ascending
                        ? comparison
                        : -comparison;
                });

            NotifyInventoryChanged();
        }

        /// <summary>Sorts inventory by quantity.</summary>
        /// <param name="ascending">The ascending value.</param>
        public void SortInventoryByQuantity(
            bool ascending)
        {
            _inventory.Sort(
                delegate(
                    InventoryItem first,
                    InventoryItem second)
                {
                    int comparison =
                        first.Quantity.CompareTo(
                            second.Quantity);

                    return ascending
                        ? comparison
                        : -comparison;
                });

            NotifyInventoryChanged();
        }

        /// <summary>Performs the consolidate inventory operation.</summary>
        public void ConsolidateInventory()
        {
            List<InventoryItem> items =
                GetInventoryItems();

            _inventory.Clear();

            foreach (InventoryItem item in items)
            {
                AddInventoryItemInternal(
                    item.ResRef,
                    item.Quantity,
                    item.Droppable);
            }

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

        /// <summary>Sets inventory items.</summary>
        /// <param name="items">The items value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: items.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The inventory contains a null item.; Invalid inventory resource reference.; Invalid inventory quantity..</exception>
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
                if (item == null)
                    throw new ArgumentException(
                        "The inventory contains a null item.",
                        "items");

                if (!IsValidResRef(item.ResRef, false))
                    throw new ArgumentException(
                        "Invalid inventory resource reference.",
                        "items");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Invalid inventory quantity.",
                        "items");

                total += item.Quantity;

                ValidateInventoryCapacity(total);

                replacement.Add(
                    CopyInventoryItem(item));
            }

            _inventory.Clear();
            _inventory.AddRange(replacement);

            NotifyInventoryChanged();
        }

        /// <summary>Copies inventory from.</summary>
        /// <param name="source">The source value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: source.</exception>
        public void CopyInventoryFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            SetInventoryItems(
                source.GetInventoryItems());
        }

        /// <summary>Resets inventory.</summary>
        public void ResetInventory()
        {
            _inventory.Clear();

            foreach (InventoryItem item
                     in _originalInventory)
            {
                _inventory.Add(
                    CopyInventoryItem(item));
            }

            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(MerchantChanged);
        }

        #endregion

        #region Inventory Valuation System

        /// <summary>Calculates inventory base value.</summary>
        /// <param name="basePriceResolver">The base price resolver callback.</param>
        /// <returns>The value of <c>total</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: basePriceResolver.</exception>
        public long CalculateInventoryBaseValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                ValidateBasePrice(basePrice);

                total = checked(
                    total +
                    ((long)basePrice * item.Quantity));
            }

            return total;
        }

        /// <summary>Calculates inventory sell value.</summary>
        /// <param name="basePriceResolver">The base price resolver callback.</param>
        /// <returns>The value of <c>total</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: basePriceResolver.</exception>
        public long CalculateInventorySellValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                int sellPrice =
                    CalculateMerchantSellPrice(
                        basePrice);

                total = checked(
                    total +
                    ((long)sellPrice * item.Quantity));
            }

            return total;
        }

        /// <summary>Calculates inventory buy value.</summary>
        /// <param name="basePriceResolver">The base price resolver callback.</param>
        /// <returns>The value of <c>total</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: basePriceResolver.</exception>
        public long CalculateInventoryBuyValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                int buyPrice =
                    CalculateMerchantBuyPrice(
                        basePrice);

                total = checked(
                    total +
                    ((long)buyPrice * item.Quantity));
            }

            return total;
        }

        #endregion

        #region Inventory Editor Integration

        /// <summary>Creates inventory editor.</summary>
        /// <returns>The value of <c>editor</c>.</returns>
        public clsInventoryEditor CreateInventoryEditor()
        {
            clsInventoryEditor editor =
                new clsInventoryEditor(
                    _kotorVersionIndex);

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
                items.Add(
                    CopyInventoryItem(item));
            }

            SetInventoryItems(items);
        }

        #endregion

        #region Localization System

        /// <summary>Sets name language.</summary>
        /// <param name="languageID">The language id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: languageID.</exception>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void SetNameLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException(
                    "languageID");

            if (_nameLang == languageID)
                return;

            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Apply or reset the pending localized name " +
                    "before changing its language.");
            }

            _nameLang = languageID;

            RaiseEvent(MerchantChanged);
        }

        /// <summary>Resets name language.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void ResetNameLanguage()
        {
            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Reset the pending name before resetting " +
                    "its language.");
            }

            SetNameLanguage(_originalNameLang);
        }

        #endregion

        #region Change Tracking System

        /// <summary>Performs the capture original values operation.</summary>
        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (KeyValuePair<string, object> entry
                     in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value);
            }

            _originalInventory.Clear();

            foreach (InventoryItem item in _inventory)
            {
                _originalInventory.Add(
                    CopyInventoryItem(item));
            }

            _originalNameLang = _nameLang;

            _nameModified = false;
            _inventoryModified = false;
        }

        /// <summary>Evaluates the IsFieldModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsFieldModified(string fieldName)
        {
            if (fieldName == "ItemList")
                return _inventoryModified;

            if (fieldName == "NameLanguageID")
                return _nameLang != _originalNameLang;

            if (fieldName == "LocName" && _nameModified)
                return true;

            object originalValue;
            object currentValue;

            if (!_originalValues.TryGetValue(
                fieldName,
                out originalValue))
            {
                return false;
            }

            if (!_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                return false;
            }

            return !Object.Equals(
                originalValue,
                currentValue);
        }

        /// <summary>Gets modified fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetModifiedFields()
        {
            List<string> fields =
                new List<string>();

            foreach (string fieldName in _values.Keys)
            {
                if (IsFieldModified(fieldName))
                    fields.Add(fieldName);
            }

            if (_inventoryModified)
                fields.Add("ItemList");

            if (_nameLang != _originalNameLang)
                fields.Add("NameLanguageID");

            fields.Sort(StringComparer.Ordinal);

            return fields.ToArray();
        }

        /// <summary>Gets original field value.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>value</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit validation or operation check in this member fails.</exception>
        public object GetOriginalFieldValue(
            string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                throw new KeyNotFoundException(
                    fieldName);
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

            object originalValue =
                GetOriginalFieldValue(fieldName);

            _values[fieldName] = originalValue;

            if (fieldName == "LocName")
            {
                _nameModified = false;
                _nameLang = _originalNameLang;
            }

            if (fieldName == "MarkUp" ||
                fieldName == "MarkDown")
            {
                RaiseEvent(PricingChanged);
            }

            if (fieldName == "BuySellFlag")
                RaiseEvent(TradeModeChanged);

            RaiseEvent(MerchantChanged);
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            _values.Clear();

            foreach (KeyValuePair<string, object> entry
                     in _originalValues)
            {
                _values.Add(
                    entry.Key,
                    entry.Value);
            }

            _inventory.Clear();

            foreach (InventoryItem item
                     in _originalInventory)
            {
                _inventory.Add(
                    CopyInventoryItem(item));
            }

            _nameLang = _originalNameLang;

            _nameModified = false;
            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(PricingChanged);
            RaiseEvent(TradeModeChanged);
            RaiseEvent(ChangesReset);
            RaiseEvent(MerchantChanged);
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

        /// <summary>Gets required field names.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string[] GetRequiredFieldNames()
        {
            return new string[]
            {
                "LocName",
                "Tag",
                "ResRef",
                "OnOpenStore",
                "BuySellFlag",
                "ID",
                "MarkUp",
                "MarkDown",
                "Comment"
            };
        }

        /// <summary>Evaluates the HasGFFField predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <returns>The value of <c>_utm.VerifyNodeExists(fieldName)</c>.</returns>
        public bool HasGFFField(string fieldName)
        {
            return _utm.VerifyNodeExists(fieldName);
        }

        /// <summary>Gets missing fields.</summary>
        /// <returns>The value of <c>fields.ToArray()</c>.</returns>
        public string[] GetMissingFields()
        {
            List<string> fields =
                new List<string>();

            foreach (string fieldName
                     in GetRequiredFieldNames())
            {
                if (!HasGFFField(fieldName))
                    fields.Add(fieldName);
            }

            return fields.ToArray();
        }

        /// <summary>Gets whether this object has complete structure.</summary>
        public bool HasCompleteStructure
        {
            get
            {
                return GetMissingFields().Length == 0;
            }
        }

        /// <summary>Validates existing field type.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <param name="errors">The errors value.</param>
        private void ValidateExistingFieldType(
            string fieldName,
            List<string> errors)
        {
            object originalValue =
                ReadNode(fieldName);

            if (originalValue == null)
                return;

            try
            {
                Convert.ChangeType(
                    _values[fieldName],
                    originalValue.GetType(),
                    CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                errors.Add(
                    fieldName +
                    " exceeds its GFF field range.");
            }
            catch (InvalidCastException)
            {
                errors.Add(
                    fieldName +
                    " is incompatible with its GFF field type.");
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
            List<string> errors =
                new List<string>();

            if (!IsValidResRef(ResRef, false))
                errors.Add("Invalid merchant ResRef.");

            if (!IsTradeModeValid)
                errors.Add("Invalid BuySellFlag.");

            if (ID < 0)
                errors.Add("Merchant ID cannot be negative.");

            if (MarkUp < 0)
                errors.Add("MarkUp cannot be negative.");

            if (MarkDown < 0)
                errors.Add("MarkDown cannot be negative.");

            if (_nameLang < 0)
                errors.Add("Invalid name language ID.");

            if (!IsValidResRef(OnOpenStore, true))
                errors.Add("Invalid OnOpenStore script.");

            foreach (string fieldName
                     in GetMissingFields())
            {
                errors.Add(
                    "Missing GFF field: " +
                    fieldName);
            }

            foreach (string fieldName in _values.Keys)
            {
                if (fieldName == "LocName")
                    continue;

                if (!IsFieldModified(fieldName))
                    continue;

                ValidateExistingFieldType(
                    fieldName,
                    errors);
            }

            long inventoryCount = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (!IsValidResRef(
                    item.ResRef,
                    false))
                {
                    errors.Add(
                        "Invalid inventory ResRef: " +
                        item.ResRef);
                }

                if (item.Quantity <= 0)
                {
                    errors.Add(
                        "Invalid inventory quantity: " +
                        item.ResRef);
                }

                inventoryCount += item.Quantity;
            }

            if (inventoryCount >
                UInt16.MaxValue + 1L)
            {
                errors.Add(
                    "Inventory position range exceeded.");
            }

            return errors.ToArray();
        }

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings.ToArray()</c>.</returns>
        public string[] GetValidationWarnings()
        {
            List<string> warnings =
                new List<string>();

            if (!HasName)
                warnings.Add(
                    "The merchant has no resolved name.");

            if (!HasTag)
                warnings.Add(
                    "The merchant has no tag.");

            if (CanSell && IsInventoryEmpty)
                warnings.Add(
                    "The merchant can sell but has no stock.");

            if (MarkDown > 100)
                warnings.Add(
                    "MarkDown exceeds 100 percent.");

            if (!HasTalkTable)
                warnings.Add(
                    "External talk table references cannot be resolved.");

            if (NonDroppableItemCount > 0)
                warnings.Add(
                    "The inventory contains non-droppable items.");

            return warnings.ToArray();
        }

        /// <summary>Validates merchant.</summary>
        /// <returns>The value of <c>GetValidationErrors().Length == 0</c>.</returns>
        public bool ValidateMerchant()
        {
            return GetValidationErrors().Length == 0;
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length > 0)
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
            StringBuilder builder =
                new StringBuilder();

            string[] errors =
                GetValidationErrors();

            string[] warnings =
                GetValidationWarnings();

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

        /// <summary>Writes modified field.</summary>
        /// <param name="fieldName">The field name value.</param>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        private void WriteModifiedField(
            string fieldName)
        {
            if (!IsFieldModified(fieldName))
                return;

            if (!_utm.VerifyNodeExists(fieldName))
            {
                throw new InvalidOperationException(
                    "Missing GFF field: " +
                    fieldName);
            }

            object value =
                _values[fieldName];

            object originalValue =
                _utm.GetNodeValue(fieldName);

            if (originalValue != null)
            {
                value = Convert.ChangeType(
                    value,
                    originalValue.GetType(),
                    CultureInfo.InvariantCulture);
            }

            _utm.SetNodeValue(
                fieldName,
                value);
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
                    GFF_Struct structure =
                        new GFF_Struct();

                    structure.type = position;
                    structure.fieldCount = 4;
                    structure.fields = new GFF_Field[4];

                    structure.fields[0] =
                        new GFF_Field(
                            GFFField.GFF_CResRef,
                            "InventoryRes",
                            item.ResRef);

                    structure.fields[1] =
                        new GFF_Field(
                            GFFField.GFF_word,
                            "Repos_PosX",
                            checked((ushort)position));

                    structure.fields[2] =
                        new GFF_Field(
                            GFFField.GFF_word,
                            "Repos_PosY",
                            (ushort)0);

                    structure.fields[3] =
                        new GFF_Field(
                            GFFField.GFF_byte,
                            "Dropable",
                            item.Droppable
                                ? (byte)1
                                : (byte)0);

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

            if (!_utm.VerifyNodeExists("ItemList"))
            {
                if (structures.Count == 0)
                    return;

                _utm.CreateList(
                    String.Empty,
                    "ItemList");
            }
            else
            {
                _utm.ClearListElements("ItemList");
            }

            foreach (GFF_Struct structure in structures)
            {
                _utm.AddListElement(
                    "ItemList",
                    structure);
            }
        }

        /// <summary>Sets gff node values.</summary>
        private void SetGFFNodeValues()
        {
            Validate();

            WriteModifiedField("Tag");
            WriteModifiedField("ResRef");
            WriteModifiedField("OnOpenStore");
            WriteModifiedField("BuySellFlag");
            WriteModifiedField("ID");

            // Corrects the original VB.NET omission.
            WriteModifiedField("MarkUp");
            WriteModifiedField("MarkDown");

            WriteModifiedField("Comment");

            if (_nameModified)
            {
                _utm.SetCExoLocStringNodeValue(
                    "LocName",
                    LocalizedName,
                    _nameLang);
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
        /// <returns>The value of <c>_utm</c>.</returns>
        public clsUTM BuildResource()
        {
            ApplyChanges();

            return _utm;
        }

        #endregion

        #region File Management System

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filePath.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The file must have a .utm extension..</exception>
        public void SetEditingFilePath(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath =
                Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utm extension.",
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
            {
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");
            }

            _isDirectEdit = enabled;
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(
            string filePath)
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

            Save(
                _editingFilePath,
                true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void Save(string filePath)
        {
            Save(
                filePath,
                true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: filePath.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The file must have a .utm extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The destination file already exists..</exception>
        public void Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath =
                Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utm extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(
                    directory);

            if (File.Exists(fullPath) && !overwrite)
            {
                throw new IOException(
                    "The destination file already exists.");
            }

            Validate();

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _utm.WriteFile(
                    temporaryPath,
                    ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The destination file already exists.");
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

            RaiseEvent(MerchantSaved);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveAs(string filePath)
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
        /// <returns>The value of <c>Path.GetFullPath(filePath)</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: directory.</exception>
        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentNullException("directory");

            string filePath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(
                filePath,
                overwrite);

            return Path.GetFullPath(filePath);
        }

        #endregion

        #region Information System

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;Merchant Editor - &quot; + GameName</c>.</returns>
        public string GetEditorTitle()
        {
            return "Merchant Editor - " + GameName;
        }

        /// <summary>Gets editor title.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>&quot;Merchant Editor - &quot; + name</c>.</returns>
        public string GetEditorTitle(string name)
        {
            return "Merchant Editor - " + name;
        }

        /// <summary>Gets trade information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetTradeInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Trade Mode: " + TradeModeName);

            builder.AppendLine(
                "BuySellFlag: " + BuySellFlag);

            builder.AppendLine(
                "Can Buy: " + CanBuy);

            builder.AppendLine(
                "Can Sell: " + CanSell);

            return builder.ToString();
        }

        /// <summary>Gets pricing information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetPricingInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Mark Up: " + MarkUp + "%");

            builder.AppendLine(
                "Mark Down: " + MarkDown + "%");

            builder.AppendLine(
                "Mark Up Multiplier: " +
                MarkUpMultiplier);

            builder.AppendLine(
                "Mark Down Multiplier: " +
                MarkDownMultiplier);

            return builder.ToString();
        }

        /// <summary>Gets script information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetScriptInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "OnOpenStore: " +
                OnOpenStore);

            builder.AppendLine(
                "Has Script: " +
                HasOnOpenStoreScript);

            return builder.ToString();
        }

        /// <summary>Gets inventory information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInventoryInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Inventory Entries: " +
                InventoryEntryCount);

            builder.AppendLine(
                "Total Items: " +
                InventoryItemCount);

            builder.AppendLine(
                "Droppable Items: " +
                DroppableItemCount);

            builder.AppendLine(
                "Non-Droppable Items: " +
                NonDroppableItemCount);

            builder.AppendLine();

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

        /// <summary>Gets inventory valuation information.</summary>
        /// <param name="basePriceResolver">The base price resolver callback.</param>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInventoryValuationInformation(
            Func<string, int> basePriceResolver)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Inventory Base Value: " +
                CalculateInventoryBaseValue(
                    basePriceResolver));

            builder.AppendLine(
                "Inventory Sell Value: " +
                CalculateInventorySellValue(
                    basePriceResolver));

            builder.AppendLine(
                "Inventory Buy Value: " +
                CalculateInventoryBuyValue(
                    basePriceResolver));

            return builder.ToString();
        }

        /// <summary>Gets merchant information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetMerchantInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine("MERCHANT RESOURCE");
            builder.AppendLine("=================");

            builder.AppendLine(
                "Game: " + GameName);

            builder.AppendLine(
                "Name: " + LocalizedName);

            builder.AppendLine(
                "Tag: " + Tag);

            builder.AppendLine(
                "ResRef: " + ResRef);

            builder.AppendLine(
                "ID: " + ID);

            builder.AppendLine(
                "Language ID: " + NameLang);

            builder.AppendLine();
            builder.AppendLine("TRADE SETTINGS");
            builder.AppendLine(GetTradeInformation());

            builder.AppendLine("PRICING");
            builder.AppendLine(GetPricingInformation());

            builder.AppendLine("EVENT SCRIPTS");
            builder.AppendLine(GetScriptInformation());

            builder.AppendLine("INVENTORY");
            builder.AppendLine(GetInventoryInformation());

            builder.AppendLine("COMMENT");
            builder.AppendLine(Comment);

            builder.AppendLine();
            builder.AppendLine("VALIDATION");
            builder.AppendLine(GetValidationInformation());

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>GetMerchantInformation()</c>.</returns>
        public string GetInformation()
        {
            return GetMerchantInformation();
        }

        /// <summary>Gets gff information.</summary>
        /// <returns>The value of <c>_utm.ToString()</c>.</returns>
        public string GetGFFInformation()
        {
            return _utm.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetMerchantInformation(),
                Encoding.UTF8);
        }

        /// <summary>Exports inventory information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInventoryInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInventoryInformation(),
                Encoding.UTF8);
        }

        /// <summary>Exports gff information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportGFFInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetMerchantInformation()</c>.</returns>
        public override string ToString()
        {
            return GetMerchantInformation();
        }

        #endregion
    }
}
